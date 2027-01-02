using Avalonia.Media.Immutable;
using Avalonia.Metadata;
using Avalonia.Platform;
using Microsoft.ClearScript;
using Microsoft.ClearScript.JavaScript;
using MultiHtmlCraft.Core;
using MultiHtmlCraft.Interfaces;
using Newtonsoft.Json.Serialization;
using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Net.WebSockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Schema;
using static System.Net.Mime.MediaTypeNames;


namespace MultiHtmlCraft.Core
{
    /// <summary>
    /// This class is to support script engines which use DynamicObject. Since it is difficult to support DynamicObject in this project, DynamicMetaObject is used instead.
    /// Defensive: avoid throwing exceptions back into ClearScript by returning safe fallbacks.
    /// </summary>
    public class CHtmlClearScriptDynamicMetaObject<T> : DynamicMetaObject
    {

        private static readonly ConcurrentDictionary<(Type, string, Type[] parameterTypes), MethodInfo> ClearScriptMetaObjectMethodCache = new();
        private static readonly ConcurrentDictionary<(Type, string), PropertyInfo> ClearScriptMetaObjectPropertyCache = new();


        // Method to get MethodInfo from cache or add it if not present
        private static MethodInfo? GetCachedMethod(Type type, string methodName, Type[] parameterTypes)
        {
            var key = (type, methodName, parameterTypes);
            return ClearScriptMetaObjectMethodCache.GetOrAdd(key, _ => type.GetMethod(methodName, parameterTypes));
        }

        // Return nullable PropertyInfo to avoid throwing when property is not found
        private static PropertyInfo? GetCachedProperty(Type type, string propertyName)
        {
            var key = (type, propertyName);
            return ClearScriptMetaObjectPropertyCache.GetOrAdd(key, _ => GetPropertyIgnoreCaseSafe(type, propertyName));
        }

        public CHtmlClearScriptDynamicMetaObject(System.Linq.Expressions.Expression expression, object value)
            : base(expression, BindingRestrictions.Empty, value)
        {
        }

        // Safe case-insensitive property lookup to avoid AmbiguousMatchException from Type.GetProperty
        private static PropertyInfo? GetPropertyIgnoreCaseSafe(Type t, string name)
        {
            try
            {
                // Try standard lookup first
                var p = t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (p != null) return p;
            }
            catch (AmbiguousMatchException)
            {
                // fall through to manual resolution
            }

            try
            {
                return t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .FirstOrDefault(pi => string.Equals(pi.Name, name, StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return null;
            }
        }

        // Safe method lookup to avoid AmbiguousMatchException from Type.GetMethod
        private static MethodInfo? GetMethodIgnoreAmbiguous(Type t, string name, BindingFlags flags, int? paramCount = null)
        {
            try
            {
                var m = t.GetMethod(name, flags);
                if (m != null) return m;
            }
            catch (AmbiguousMatchException)
            {
                // fall through
            }

            try
            {
                return t.GetMethods(flags)
                    .Where(mi => string.Equals(mi.Name, name, StringComparison.OrdinalIgnoreCase)
                        && (!paramCount.HasValue || mi.GetParameters().Length == paramCount.Value))
                    .FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }


        // Helper: safely unwrap DynamicMetaObject wrappers or common script wrappers, return original if nothing to unwrap
        private static object? UnwrapValue(object? v)
        {
            if (v is null) return null;

            object? current = v;
            for (int i = 0; i < 6 && current != null; i++)
            {
                // Unwrap ClearScript/DynamicMetaObject wrapper
                if (current is DynamicMetaObject dmo)
                {
                    try { current = dmo.Value; continue; } catch { break; }
                }

                var t = current.GetType();

                // Try common wrapper property names (use safe lookup to avoid AmbiguousMatch)
                var tryProps = new[] { "Target", "UnderlyingObject", "Value", "WrappedObject", "Underlying" };
                bool unwrapped = false;
                foreach (var pn in tryProps)
                {
                    try
                    {
                        var p = GetPropertyIgnoreCaseSafe(t, pn);
                        if (p != null)
                        {
                            try
                            {
                                var extracted = p.GetValue(current);
                                if (extracted != null)
                                {
                                    current = extracted;
                                    unwrapped = true;
                                    break;
                                }
                            }
                            catch { }
                        }
                    }
                    catch { }
                }
                if (unwrapped) continue;

                // Special-case NiL.JS or ClearScript wrapper types: try common unwrapping methods/properties
                if (t.FullName != null && (t.FullName.StartsWith("NiL.JS") || t.FullName.Contains("ClearScript") || t.FullName.Contains("ScriptObject")))
                {
                    // common methods to extract host object
                    var tryMethodNames = new[] { "ToObject", "ToHostObject", "Unwrap", "GetUnderlyingObject", "GetHostObject", "GetHostItem" };
                    foreach (var mn in tryMethodNames)
                    {
                        try
                        {
                            var mm = GetMethodIgnoreAmbiguous(t, mn, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, 0);
                            if (mm != null)
                            {
                                try { var res = mm.Invoke(current, null); if (res != null) { current = res; goto CONTINUE_UNWRAP; } } catch { }
                            }
                        }
                        catch { }
                    }

                    // try properties
                    var tryPropNames = new[] { "value", "Value", "Underlying", "UnderlyingObject", "Target", "HostObject", "HostTarget", "WrappedObject" };
                    foreach (var pn in tryPropNames)
                    {
                        try
                        {
                            var p = GetPropertyIgnoreCaseSafe(t, pn);
                            if (p != null)
                            {
                                try { var ex = p.GetValue(current); if (ex != null) { current = ex; goto CONTINUE_UNWRAP; } } catch { }
                            }
                        }
                        catch { }
                    }

                    // try indexer/property "GetProperty" or "Get"
                    try
                    {
                        var getProp = GetMethodIgnoreAmbiguous(t, "GetProperty", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, 1);
                        if (getProp != null)
                        {
                            try { var ex = getProp.Invoke(current, new object[] { "value" }); if (ex != null) { current = ex; goto CONTINUE_UNWRAP; } } catch { }
                        }
                    }
                    catch { }
                }

            CONTINUE_UNWRAP:;

                break; // nothing more to unwrap
            }

            return current;
        }

        public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args)
        {
            // Log entry for diagnostics: show which member is being invoked and target type
            try
            {

                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                {
                    commonLog.LogEntry("[BindInvokeMember] binder.Name={0}, TargetType={1}", binder?.Name, this.Value?.GetType().FullName);
                }



                // Directly handle document.createElement/getElementById invocations to avoid ClearScript treating members as non-callable
                if (this.Value is CHtmlDocument docTarget && (string.Equals(binder.Name, "getElementById", StringComparison.OrdinalIgnoreCase) || string.Equals(binder.Name, "createElement", StringComparison.OrdinalIgnoreCase)))
                {
                    try
                    {
                        var arg0 = args != null && args.Length > 0 ? UnwrapValue(args[0].Value) ?? args[0].Value : null;
                        var s = arg0?.ToString();
                        if (string.IsNullOrEmpty(s)) return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        object result = null!;
                        if (string.Equals(binder.Name, "getElementById", StringComparison.OrdinalIgnoreCase)) result = docTarget.getElementById(s);
                        else result = docTarget.createElement(s);
                        return new DynamicMetaObject(Expression.Constant(result, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                    }
                    catch { return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); }
                }

                // Also handle direct invocation of document.addEventListener/removeEventListener (InvokeMember path)
                if (this.Value is CHtmlDocument docInvoke && (string.Equals(binder.Name, "addEventListener", StringComparison.OrdinalIgnoreCase) || string.Equals(binder.Name, "removeEventListener", StringComparison.OrdinalIgnoreCase)))
                {
                    try
                    {
                        var unwrappedArgs = args?.Select(a => UnwrapValue(a?.Value) ?? a?.Value).ToArray() ?? System.Array.Empty<object?>();
                        var name = unwrappedArgs.Length > 0 ? unwrappedArgs[0]?.ToString() ?? string.Empty : string.Empty;
                        var handler = unwrappedArgs.Length > 1 ? unwrappedArgs[1] : null;
                        var options = unwrappedArgs.Length > 2 ? unwrappedArgs[2] : null;
                        if (!string.IsNullOrEmpty(name))
                        {
                            if (string.Equals(binder.Name, "addEventListener", StringComparison.OrdinalIgnoreCase))
                            {
                                try { docInvoke.addEventListener(name, handler, options); } catch { }
                            }
                            else
                            {
                                try { docInvoke.removeEventListener(name, handler, options); } catch { }
                            }
                        }
                        return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                    }
                    catch { return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); }
                }

                // Also handle direct invocation of element-level event APIs (addEventListener/removeEventListener/attachEvent/detachEvent)
                if (this.Value is CHtmlElement elemInvoke &&
                    (string.Equals(binder.Name, "addEventListener", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(binder.Name, "removeEventListener", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(binder.Name, "attachEvent", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(binder.Name, "detachEvent", StringComparison.OrdinalIgnoreCase)))
                {
                    try
                    {
                        var unwrappedArgs = args?.Select(a => UnwrapValue(a?.Value) ?? a?.Value).ToArray() ?? System.Array.Empty<object?>();
                        var name = unwrappedArgs.Length > 0 ? unwrappedArgs[0]?.ToString() ?? string.Empty : string.Empty;
                        var handler = unwrappedArgs.Length > 1 ? unwrappedArgs[1] : null;
                        var options = unwrappedArgs.Length > 2 ? unwrappedArgs[2] : null;
                        if (!string.IsNullOrEmpty(name))
                        {
                            if (string.Equals(binder.Name, "addEventListener", StringComparison.OrdinalIgnoreCase))
                            {
                                try { elemInvoke.addEventListener(name, handler, options); } catch { }
                            }
                            else if (string.Equals(binder.Name, "removeEventListener", StringComparison.OrdinalIgnoreCase))
                            {
                                try { elemInvoke.removeEventListener(name, handler, options); } catch { }
                            }
                            else if (string.Equals(binder.Name, "attachEvent", StringComparison.OrdinalIgnoreCase))
                            {
                                try { elemInvoke.attachEvent(name, handler); } catch { }
                            }
                            else if (string.Equals(binder.Name, "detachEvent", StringComparison.OrdinalIgnoreCase))
                            {
                                try { elemInvoke.detachEvent(name, handler); } catch { }
                            }
                        }
                        return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                    }
                    catch { return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); }
                }

                // Handle CHtmlMediaElement-specific methods (canPlayType, play, pause, load)
                if (this.Value is CHtmlMediaElement mediaInvoke &&
                    (string.Equals(binder.Name, "canPlayType", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(binder.Name, "play", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(binder.Name, "pause", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(binder.Name, "load", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(binder.Name, "addTextTrack", StringComparison.OrdinalIgnoreCase)))
                {
                    // DEBUG: Log that we matched CHtmlMediaElement in BindInvokeMember
                    System.Diagnostics.Debug.WriteLine($"[BindInvokeMember] CHtmlMediaElement matched for method={binder.Name}, tagName={mediaInvoke?.tagName}");
                    if (commonLog.LoggingEnabled)
                    {
                        commonLog.LogEntry("[BindInvokeMember] CHtmlMediaElement matched for method={0}, tagName={1}", binder.Name, mediaInvoke?.tagName);
                    }
                    try
                    {
                        var unwrappedArgs = args?.Select(a => UnwrapValue(a?.Value) ?? a?.Value).ToArray() ?? System.Array.Empty<object?>();
                        if (string.Equals(binder.Name, "canPlayType", StringComparison.OrdinalIgnoreCase))
                        {
                            var mediaType = unwrappedArgs.Length > 0 ? unwrappedArgs[0] : null;
                            var result = mediaInvoke.canPlayType(mediaType) ?? string.Empty;
                            return new DynamicMetaObject(Expression.Constant(result, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        else if (string.Equals(binder.Name, "play", StringComparison.OrdinalIgnoreCase))
                        {
                            try { mediaInvoke.play(); } catch { }
                            return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        else if (string.Equals(binder.Name, "pause", StringComparison.OrdinalIgnoreCase))
                        {
                            try { mediaInvoke.pause(); } catch { }
                            return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        else if (string.Equals(binder.Name, "load", StringComparison.OrdinalIgnoreCase))
                        {
                            try { mediaInvoke.load(); } catch { }
                            return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        else if (string.Equals(binder.Name, "addTextTrack", StringComparison.OrdinalIgnoreCase))
                        {
                            var kind = unwrappedArgs.Length > 0 ? unwrappedArgs[0] : null;
                            var label = unwrappedArgs.Length > 1 ? unwrappedArgs[1] : null;
                            var language = unwrappedArgs.Length > 2 ? unwrappedArgs[2] : null;
                            var result = mediaInvoke.addTextTrack(kind, label, language);
                            return new DynamicMetaObject(Expression.Constant(result, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                    }
                    catch { return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); }
                }

                /*
              if (this.Value is CHtmlMultiversalWindow window && string.Equals(binder.Name, "getComputedStyle", StringComparison.OrdinalIgnoreCase))
              {
                  Func<object, object, object> del = (elementArg, pseudoArg) =>
                  {
                      try
                      {
                          var el = UnwrapValue(elementArg) as CHtmlElement;
                          var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                          if (el != null)
                          {
                              try { var rect = el.getBoundingClientRect(); } catch { }
                              var disp = el.GetDynamicMember("display")?.ToString();
                              dict["display"] = string.IsNullOrEmpty(disp) ? "block" : disp!;
                              var pos = el.GetDynamicMember("position")?.ToString();
                              dict["position"] = string.IsNullOrEmpty(pos) ? "static" : pos!;
                              var color = el.GetDynamicMember("color")?.ToString(); if (!string.IsNullOrEmpty(color)) dict["color"] = color!;
                              var bg = el.GetDynamicMember("backgroundColor")?.ToString(); if (!string.IsNullOrEmpty(bg)) dict["background-color"] = bg!;
                              dict["border-top-width"] = "0px";
                              dict["border-right-width"] = "0px";
                              dict["border-bottom-width"] = "0px";
                              dict["border-left-width"] = "0px";
                              dict["width"] = dict.ContainsKey("width") ? dict["width"] : "auto";
                              dict["height"] = dict.ContainsKey("height") ? dict["height"] : "auto";
                          }

                          dynamic expando = new System.Dynamic.ExpandoObject();
                          var bag = (IDictionary<string, object?>)expando;
                          bag["getPropertyValue"] = new Func<object, object>((name) =>
                          {
                              var key = name?.ToString() ?? string.Empty;
                              if (string.IsNullOrEmpty(key)) return string.Empty;
                              return dict.TryGetValue(key, out var v) ? (object)v : string.Empty;
                          });
                          bag["setProperty"] = new Action<object, object>((name, value) =>
                          {
                              var key = name?.ToString() ?? string.Empty;
                              var val = value?.ToString() ?? string.Empty;
                              if (!string.IsNullOrEmpty(key)) dict[key] = val;
                          });
                          bag["removeProperty"] = new Action<object>((name) =>
                          {
                              var key = name?.ToString() ?? string.Empty;
                              if (!string.IsNullOrEmpty(key)) dict.Remove(key);
                          });
                          bag["toString"] = new Func<string>(() =>
                          {
                              if (dict.Count == 0) return string.Empty;
                              return string.Join("; ", dict.Select(kv => $"{kv.Key}: {kv.Value}")) + ";";
                          });
                          foreach (var kv in dict) bag[kv.Key] = kv.Value;
                          return expando;
                      }
                      catch { return new System.Dynamic.ExpandoObject(); }
                  };
                  return new DynamicMetaObject(Expression.Constant(del, typeof(Func<object, object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
              }

              // Handle document.getComputedStyle
              if (this.Value is CHtmlDocument doc && string.Equals(binder.Name, "getComputedStyle", StringComparison.OrdinalIgnoreCase))
              {
                  Func<object, object, object> del = (elementArg, pseudoArg) =>
                  {
                      try
                      {
                          var el = UnwrapValue(elementArg) as CHtmlElement;
                          var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                          if (el != null)
                          {
                              var disp = el.GetDynamicMember("display")?.ToString();
                              dict["display"] = string.IsNullOrEmpty(disp) ? "block" : disp!;
                              var pos = el.GetDynamicMember("position")?.ToString();
                              dict["position"] = string.IsNullOrEmpty(pos) ? "static" : pos!;
                              var color = el.GetDynamicMember("color")?.ToString(); if (!string.IsNullOrEmpty(color)) dict["color"] = color!;
                              var bg = el.GetDynamicMember("backgroundColor")?.ToString(); if (!string.IsNullOrEmpty(bg)) dict["background-color"] = bg!;
                              dict["width"] = dict.ContainsKey("width") ? dict["width"] : "auto";
                              dict["height"] = dict.ContainsKey("height") ? dict["height"] : "auto";
                          }

                          dynamic expando = new System.Dynamic.ExpandoObject();
                          var bag = (IDictionary<string, object?>)expando;
                          bag["getPropertyValue"] = new Func<object, object>((name) =>
                          {
                              var key = name?.ToString() ?? string.Empty;
                              if (string.IsNullOrEmpty(key)) return string.Empty;
                              return dict.TryGetValue(key, out var v) ? (object)v : string.Empty;
                          });
                          bag["setProperty"] = new Action<object, object>((name, value) =>
                          {
                              var key = name?.ToString() ?? string.Empty;
                              var val = value?.ToString() ?? string.Empty;
                              if (!string.IsNullOrEmpty(key)) dict[key] = val;
                          });
                          bag["removeProperty"] = new Action<object>((name) =>
                          {
                              var key = name?.ToString() ?? string.Empty;
                              if (!string.IsNullOrEmpty(key)) dict.Remove(key);
                          });
                          bag["toString"] = new Func<string>(() =>
                          {
                              if (dict.Count == 0) return string.Empty;
                              return string.Join("; ", dict.Select(kv => $"{kv.Key}: {kv.Value}")) + ";";
                          });
                          foreach (var kv in dict) bag[kv.Key] = kv.Value;
                          return expando;
                      }
                      catch { return new System.Dynamic.ExpandoObject(); }
                  };
                  return new DynamicMetaObject(Expression.Constant(del, typeof(Func<object, object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
              }
                */

                // Handle CHtmlDocument method invocations directly
                if (this.Value is CHtmlDocument document)
                {
                    var self = this.Value as CHtmlDocument;
                    switch (binder.Name)
                    {
                        /*
                        case "GetDynamicMemberNames":
                            return (DynamicMetaObject)this.GetDynamicMemberNames();
                        */

                        case "createElement":
                            {
                                var tagName = args.Length > 0 ? UnwrapValue(args[0].Value)?.ToString() ?? args[0].Value?.ToString() : null;
                                if (!string.IsNullOrEmpty(tagName))
                                {
                                    var result = document.createElement(tagName);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "getElementById":
                            {
                                var id = args.Length > 0 ? UnwrapValue(args[0].Value)?.ToString() ?? args[0].Value?.ToString() : null;
                                if (!string.IsNullOrEmpty(id))
                                {
                                    var result = document.getElementById(id);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "getElementsByTagName":
                            {
                                var tagName = args.Length > 0 ? UnwrapValue(args[0].Value)?.ToString() : null;
                                if (!string.IsNullOrEmpty(tagName))
                                {
                                    var result = document.getElementsByTagName(tagName);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "addEventListener":
                            {
                                // 明示的に呼び出し可能な CLR デリゲートを返す（ClearScript が関数として扱える）
                                Action<object, object, object> addEvt = (nameArg, handlerArg, optionsArg) =>
                                {
                                    try
                                    {
                                        var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                        var handler = UnwrapValue(handlerArg) ?? handlerArg;
                                        // optionsArg はそのまま渡す（null 可）
                                        if (!string.IsNullOrEmpty(nameStr))
                                        {
                                            try { self.addEventListener(nameStr, handler, optionsArg); } catch { }
                                        }
                                    }
                                    catch { }
                                };
                                return new DynamicMetaObject(Expression.Constant(addEvt, typeof(Action<object, object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                        case "removeEventListener":
                            {
                                Action<object, object, object> remEvt = (nameArg, handlerArg, optionsArg) =>
                                {
                                    try
                                    {
                                        var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                        var handler = UnwrapValue(handlerArg) ?? handlerArg;
                                        if (!string.IsNullOrEmpty(nameStr))
                                        {
                                            try { self.removeEventListener(nameStr, handler, optionsArg); } catch { }
                                        }
                                    }
                                    catch { }
                                };
                                return new DynamicMetaObject(Expression.Constant(remEvt, typeof(Action<object, object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                        case "createEvent":
                            {
                                var methodCreateEvent = typeof(CHtmlDocument).GetMethod("createEvent", new Type[] { typeof(string) });
                                if (methodCreateEvent != null)
                                {
                                    Func<object, object> delCreateEvent = (eventType) =>
                                    {
                                        try
                                        {
                                            var unwrapped = UnwrapValue(eventType);
                                            var strValue = unwrapped?.ToString() ?? eventType?.ToString();
                                            if (!string.IsNullOrEmpty(strValue))
                                            {
                                                return methodCreateEvent.Invoke(self, new object[] { strValue });
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            try { if (commonLog.LoggingEnabled) commonLog.LogEntry("createEvent delegate exception: {0}", ex.Message); } catch { }
                                        }
                                        return null;
                                    };
                                    return new DynamicMetaObject(Expression.Constant(delCreateEvent), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                }
                                break;


                            }
                    }
                }

                if (this.Value is CHtmlXMLHttpRequest xhrInvoke &&
                    string.Equals(binder.Name, "send", StringComparison.OrdinalIgnoreCase))
                {
                    var body = args != null && args.Length > 0
                        ? UnwrapValue(args[0].Value) ?? args[0].Value
                        : null;

                    if (body == null)
                    {
                        xhrInvoke.send();
                    }
                    else
                    {
                        xhrInvoke.send(body);
                    }

                    return new DynamicMetaObject(
                        Expression.Constant(null, typeof(object)),
                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                }

                // Handle CHtmlElement method invocations directly (ClearScript may call BindInvokeMember instead of BindGetMember for method calls)
                if (this.Value is CHtmlElement elem)
                {
                    switch (binder.Name)
                    {
                        case "insertBefore":
                            {
                                
                                if (args.Length >= 2)
                                {
                                    var newNode = UnwrapValue(args[0].Value) as CHtmlElement ?? args[0].Value as CHtmlElement;
                                    var refNode = UnwrapValue(args[1].Value) as CHtmlElement ?? args[1].Value as CHtmlElement;
                                    try
                                    {
                                        var result = elem.insertBefore(newNode, refNode);
                                        return new DynamicMetaObject(
                                            Expression.Constant(result, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    catch (Exception ex)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[CHtmlElement.BindInvokeMember] insertBefore exception: {ex.Message}");
                                    }
                                }
                                else if (args.Length == 1)
                                {
                                    var newNode = UnwrapValue(args[0].Value) as CHtmlElement ?? args[0].Value as CHtmlElement;
                                    try
                                    {
                                        var result = elem.insertBefore(newNode, null);
                                        return new DynamicMetaObject(
                                            Expression.Constant(result, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    catch (Exception ex)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[CHtmlElement.BindInvokeMember] insertBefore (1 arg) exception: {ex.Message}");
                                    }
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "appendChild":
                            {
                                if (args.Length >= 1)
                                {
                                    var child = UnwrapValue(args[0].Value) as CHtmlElement ?? args[0].Value as CHtmlElement;
                                    try
                                    {
                                        var result = elem.appendChild(child);
                                        return new DynamicMetaObject(
                                            Expression.Constant(result, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    catch { }
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "removeChild":
                            {
                                if (args.Length >= 1)
                                {
                                    var child = UnwrapValue(args[0].Value) as CHtmlElement ?? args[0].Value as CHtmlElement;
                                    try
                                    {
                                        var result = elem.removeChild(child);
                                        return new DynamicMetaObject(
                                            Expression.Constant(result, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    catch { }
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "replaceChild":
                            {
                                if (args.Length >= 2)
                                {
                                    var child1 = UnwrapValue(args[0].Value) as CHtmlElement ?? args[0].Value as CHtmlElement;
                                    var child2 = UnwrapValue(args[1].Value) as CHtmlElement ?? args[1].Value as CHtmlElement;
                                    try
                                    {
                                        var result = elem.replaceChild(child1, child2);
                                        return new DynamicMetaObject(
                                            Expression.Constant(result, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    catch { }
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "getElementsByTagName":
                            {
                                var tagName = args.Length > 0 ? UnwrapValue(args[0].Value)?.ToString() ?? args[0].Value?.ToString() : null;
                                if (!string.IsNullOrEmpty(tagName))
                                {
                                    var result = elem.getElementsByTagName(tagName);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "getAttribute":
                            {
                                var attrName = args.Length > 0 ? UnwrapValue(args[0].Value)?.ToString() ?? args[0].Value?.ToString() : null;
                                if (!string.IsNullOrEmpty(attrName))
                                {
                                    var result = elem.getAttribute(attrName);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "setAttribute":
                            {
                                if (args.Length >= 2)
                                {
                                    var attrName = UnwrapValue(args[0].Value)?.ToString() ?? args[0].Value?.ToString();
                                    var attrValue = UnwrapValue(args[1].Value)?.ToString() ?? args[1].Value?.ToString() ?? string.Empty;
                                    if (!string.IsNullOrEmpty(attrName))
                                    {
                                        elem.setAttribute(attrName, attrValue);
                                    }
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "removeAttribute":
                            {
                                var attrName = args.Length > 0 ? UnwrapValue(args[0].Value)?.ToString() ?? args[0].Value?.ToString() : null;
                                if (!string.IsNullOrEmpty(attrName))
                                {
                                    elem.removeAttribute(attrName);
                                }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "cloneNode":
                            {
                                var deep = args.Length > 0 && (args[0].Value is bool b ? b : false);
                                try
                                {
                                    var result = elem.cloneNode(deep);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                catch { }
                                return new DynamicMetaObject(
                                    Expression.Constant(null, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        case "addEventListener":
                            {
                                Action<object, object, object> addEvt = (nameArg, handlerArg, optionsArg) =>
                                {
                                    try
                                    {
                                        var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                        var handler = UnwrapValue(handlerArg) ?? handlerArg;
                                        if (!string.IsNullOrEmpty(nameStr))
                                        {
                                            try { elem.addEventListener(nameStr, handler, optionsArg); } catch { }
                                        }
                                    }
                                    catch { }
                                };
                                return new DynamicMetaObject(Expression.Constant(addEvt, typeof(Action<object, object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                        case "removeEventListener":
                            {
                                Action<object, object, object> remEvt = (nameArg, handlerArg, optionsArg) =>
                                {
                                    try
                                    {
                                        var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                        var handler = UnwrapValue(handlerArg) ?? handlerArg;
                                        if (!string.IsNullOrEmpty(nameStr))
                                        {
                                            try { elem.removeEventListener(nameStr, handler, optionsArg); } catch { }
                                        }
                                    }
                                    catch { }
                                };
                                return new DynamicMetaObject(Expression.Constant(remEvt, typeof(Action<object, object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                        case "attachEvent":
                            {
                                // Legacy IE-style attachEvent (used by jQuery)
                                Action<object, object> attachEvt = (nameArg, handlerArg) =>
                                {
                                    try
                                    {
                                        var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                        var handler = UnwrapValue(handlerArg) ?? handlerArg;
                                        if (!string.IsNullOrEmpty(nameStr))
                                        {
                                            // Convert "onclick" to "click" for addEventListener
                                            var eventName = nameStr.StartsWith("on", StringComparison.OrdinalIgnoreCase) ? nameStr.Substring(2) : nameStr;
                                            try { elem.addEventListener(eventName, handler, null); } catch { }
                                        }
                                    }
                                    catch { }
                                };
                                return new DynamicMetaObject(Expression.Constant(attachEvt, typeof(Action<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                        case "detachEvent":
                            {
                                // Legacy IE-style detachEvent (used by jQuery)
                                Action<object, object> detachEvt = (nameArg, handlerArg) =>
                                {
                                    try
                                    {
                                        var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                        var handler = UnwrapValue(handlerArg) ?? handlerArg;
                                        if (!string.IsNullOrEmpty(nameStr))
                                        {
                                            var eventName = nameStr.StartsWith("on", StringComparison.OrdinalIgnoreCase) ? nameStr.Substring(2) : nameStr;
                                            try { elem.removeEventListener(eventName, handler, null); } catch { }
                                        }
                                    }
                                    catch { }
                                };
                                return new DynamicMetaObject(Expression.Constant(detachEvt, typeof(Action<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                        case "fireEvent":
                            {
                                // Legacy IE-style fireEvent (used by jQuery for feature detection)
                                Func<object, bool> fireEvt = (nameArg) =>
                                {
                                    try
                                    {
                                        var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                        if (!string.IsNullOrEmpty(nameStr))
                                        {
                                            var eventName = nameStr.StartsWith("on", StringComparison.OrdinalIgnoreCase) ? nameStr.Substring(2) : nameStr;
                                            // Dispatch a simple event
                                            try { elem.dispatchEvent(eventName); return true; } catch { }
                                        }
                                    }
                                    catch { }
                                    return false;
                                };
                                return new DynamicMetaObject(Expression.Constant(fireEvt, typeof(Func<object, bool>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                    }
                }

                // Reflection fallback for method invocations that weren't handled above.
                // ClearScript can invoke members in a few different ways; if we didn't
                // explicitly handle a method (like insertBefore) above, try a best-effort
                // reflection invoke so methods implemented on CLR types still work.
                try
                {
                    if (this.Value != null && args != null)
                    {
                        var targetType = this.Value.GetType();
                        var candidates = targetType.GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)
                            .Where(m => string.Equals(m.Name, binder.Name, StringComparison.OrdinalIgnoreCase) && m.GetParameters().Length == args.Length)
                            .ToArray();

                        foreach (var mi in candidates)
                        {
                            var ps = mi.GetParameters();
                            var invokeArgs = new object[ps.Length];
                            var ok = true;
                            for (int i = 0; i < ps.Length; i++)
                            {
                                var raw = UnwrapValue(args[i].Value) ?? args[i].Value;
                                if (raw == null)
                                {
                                    invokeArgs[i] = null;
                                    continue;
                                }
                                var pType = ps[i].ParameterType;
                                if (pType.IsInstanceOfType(raw))
                                {
                                    invokeArgs[i] = raw;
                                    continue;
                                }
                                try
                                {
                                    invokeArgs[i] = Convert.ChangeType(raw, pType);
                                }
                                catch
                                {
                                    // conversion failed for this candidate
                                    ok = false;
                                    break;
                                }
                            }

                            if (!ok) continue;

                            try
                            {
                                var result = mi.Invoke(this.Value, invokeArgs);
                                return new DynamicMetaObject(Expression.Constant(result, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            catch (Exception ex)
                            {
                                try { commonLog.LogEntry("BindInvokeMember reflection invoke failed: {0}", ex.Message); } catch { }
                            }
                        }
                    }
                }
                catch { }

                // Intercept getContext calls to dynamically wrap results in a proxy for ClearScript
                if (binder.Name == "getContext" && this.Value is CHtmlElement element)
                {
                    // Call the original getContext method
                    var result = element.getContext(args.Select(a => a.Value).ToArray());

                    // If the resultString is a canvas context, wrap it in a proxy
                    if (result is CHtmlCanvasContext2D canvas)
                    {
                        var proxy = new CHtmlClearScriptCanvasContextHostProxy(canvas);
                        return new DynamicMetaObject(
                            Expression.Constant(proxy),
                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                        );
                    }

                    // Return the original resultString if it's not a canvas context
                    return new DynamicMetaObject(
                        Expression.Constant(result),
                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                    );
                }

                // Default behavior for other methods
                return base.BindInvokeMember(binder, args);
            }
            catch (Exception ex)
            {
                try
                {
                    // Always log binder and target type to locate ambiguous member, regardless of log level
                    commonLog.LogEntry("BindInvokeMember exception. Binder={0}, TargetType={1}, Message={2}", binder?.Name ?? "(null)", this.Value?.GetType().FullName ?? "(null)", ex.Message);
                }
                catch { }
                try
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        var argsInfo = args?.Select(a => a?.LimitType?.FullName ?? "<null>").Aggregate((x, y) => x + ", " + y) ?? "<null>";
                        commonLog.LogEntry("BindInvokeMember error: {0}\nBinder: {1}\nArgs: {2}\nTargetValueType: {3}\nStack:\n{4}",
                            ex.Message,
                            binder?.Name ?? "(null)",
                            argsInfo,
                            this.Value?.GetType().FullName ?? "(null)",
                            ex.ToString());
                    }
                }
                catch { }
            }

            // Return safe fallback (null) instead of letting the runtime attempt default bind which can throw ClearScript dynamic exceptions
            return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
        }

        public override IEnumerable<string> GetDynamicMemberNames()
        {
            try
            {
                switch (this.Value)
                {

                    case CHtmlAudioContext audioContext:
                        {
                            var props = CHtmlAudioContext.CHtmlAudioContextProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlAudioContext.CHtmlAudioContextMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlWindowEvent winEvent:
                        {

                            var props = CHtmlWindowEvent.CHtmlWindowEventProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlWindowEvent.CHtmlWindowEventMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlCanvas2DImageData canvasImageData:
                        {
                            var props = CHtmlCanvas2DImageData.CHtmlCanvas2DImageDataProperties.Keys ?? Enumerable.Empty<string>();
                            return props;
                        }
                    case CHtmlScreenOrientation screenOrientation:
                        {
                            var props = CHtmlScreenOrientation.CHtmlScreenOrientationPropertyList.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlScreenOrientation.CHtmlScreenOrientationMethodList.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlScreen screen:
                        {
                            var props = CHtmlScreen.CHtmlScreenPropertyList.Keys ?? Enumerable.Empty<string>();

                            return props;
                        }
                    case CHtmlVideoElement videoElement:
                        {
                            var props = CHtmlElement.CHtmlElementProperties?.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlElement.CHtmlElementMethods?.Keys ?? Enumerable.Empty<string>();
                            var mediaProps = new[] { "canPlayType", "play", "pause", "load", "stop", "addTextTrack", "autoplay", "buffered", "controls", "currentSrc", "currentTime", "duration", "ended", "loop", "muted", "paused", "playbackRate", "played", "preload", "readyState", "seekable", "seeking", "src", "volume", "prototype", "__proto__", "__defineGetter__", "__defineSetter__", "__lookupGetter__" };

                            var videoprops = CHtmlVideoElement.CHtmlVideoElementProperties.Keys ?? Enumerable.Empty<string>();
                            var videoMethods = CHtmlVideoElement.CHtmlVideoElementMethods.Keys ?? Enumerable.Empty<string>();
                            var videoElemnetDynamicMemberNamesObject = props.Concat(methods).Concat(mediaProps).Concat(videoprops).Concat(videoMethods);
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                            {
                                commonLog.LogEntry($"[GetDynamicMemberNames] Exporting Dynamic Member Names for <{videoElement.toLogString()}>: {string.Join(", ", videoElemnetDynamicMemberNamesObject)}");

                            }
                            return videoElemnetDynamicMemberNamesObject;


                        }

                    case CHtmlMediaElement mediaElement:
                        {
                            // Include CHtmlMediaElement-specific methods (canPlayType, play, pause, load, stop)
                            var props = CHtmlElement.CHtmlElementProperties?.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlElement.CHtmlElementMethods?.Keys ?? Enumerable.Empty<string>();
                            var mediaProps = new[] { "canPlayType", "play", "pause", "load", "stop", "addTextTrack", "autoplay", "buffered", "controls", "currentSrc", "currentTime", "duration", "ended", "loop", "muted", "paused", "playbackRate", "played", "preload", "readyState", "seekable", "seeking", "src", "volume" };
                            return props.Concat(methods).Concat(mediaProps);
                        }
                    case CHtmlImage imageElement:
                        {
                            var props = CHtmlElement.CHtmlElementProperties?.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlElement.CHtmlElementMethods?.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlElement element:
                        {
                            // Return both property and method names (match CHtmlElement.GetDynamicMemberNames)
                            var props = CHtmlElement.CHtmlElementProperties?.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlElement.CHtmlElementMethods?.Keys ?? Enumerable.Empty<string>();
                            var elementProps = element.___properties.Keys ?? Enumerable.Empty<string>();
                            if (elementProps.Any())
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                    commonLog.LogEntry($"[GetDynamicMemberNames] Exporting Expando Keys for <{element.toLogString()}>: {string.Join(", ", elementProps)}");
                            }
                            return props.Concat(methods).Concat(elementProps);
                        }
                    case CHtmlDocument document:
                        {
                            // Return both property and method names (match CHtmlDocument.GetDynamicMemberNames)
                            var props = CHtmlDocument.CHtmlDocumentProperties?.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlDocument.CHtmlDocumentMethods?.Keys ?? Enumerable.Empty<string>();
                            IEnumerable<string>? docProps = null;

                            docProps = document.GetExpandoPropertyKeys().ToList();

                            return props.Concat(methods).Concat(docProps);
                        }
                    case CHtmlCanvasContext2D canvas:
                        {
                            // Return both property and method names (match CHtmlCanvasContext2D.GetDynamicMemberNames)
                            var props = CHtmlCanvasContext2D.CHtmlCanvasContext2Dproperties?.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlCanvasContext2D.CHtmlCanvasContext2Dmethods?.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlConsole console:
                        return CHtmlConsole.CHtmlConsoleMethods?.Keys ?? Enumerable.Empty<string>();
                    case CHtmlTextMetrics textMetrics:
                        return CHtmlTextMetrics.CHtmlTextMetricsProperties?.Keys ?? Enumerable.Empty<string>();

                    case CHtmlLocationBase location:
                        {
                            var props = CHtmlLocationBase.CHtmlLocationBaseProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlLocationBase.CHtmlLocationBaseMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);

                        }

                    case CHtmlNativeArray nativeArray:
                        {
                            var props = CHtmlNativeArray.CHtmlNativeArrayProperties?.Keys ?? Enumerable.Empty<string>();

                            return props;
                        }
                    case CHtmlCollection chtmlCol:
                        {
                            var props = CHtmlCollection.CHtmlCollectionProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlCollection.CHtmlCollectionMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);

                        }
                    case CHtmlURLSearchParams urlparams:
                        {
                            var props = CHtmlURLSearchParams.CHtmlURLSearchParamsProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlURLSearchParams.CHtmlURLSearchParamsMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }

                    case CHtmlCSSStyleSheet csheet:
                        {
                            var props = CHtmlCSSStyleSheet.CHtmlCSSStyleSheetProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlCSSStyleSheet.CHtmlCSSStyleSheetMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlCSSStyleDeclaration cssStyleDeclaration:
                        {
                            var props = CHtmlCSSStyleDeclaration.CHtmlCSSStyleDeclarationPropertiesList.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlCSSStyleDeclaration.CHtmlCSSStyleDeclarationMethodList.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlTextRectangle textRect:
                        {
                            var props = CHtmlTextRectangle.CHtmlTextRectangleProperties.Keys ?? Enumerable.Empty<string>();
                            return props;
                        }
                    case CHtmlMultiversalWindow window:
                        {
                            var props = CHtmlMultiversalWindow.CHtmlMultiversalWindowProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlMultiversalWindow.CHtmlMultiversalWindowMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlNavigator nvavigator:
                        {
                            var props = CHtmlNavigator.CHtmlNavigatorProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlNavigator.CHtmlNavigatorMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlFetchResponse fetchResponse:
                    {
                        var props = CHtmlFetchResponse.CHtmlFetchResponseProperties.Keys ?? Enumerable.Empty<string>();
                        var methods = CHtmlFetchResponse.CHtmlFetchResponseMethods.Keys ?? Enumerable.Empty<string>();
                        return props.Concat(methods);
                    }
                    case CHtmlMessageChannel messgeChannel:
                        {
                            var props = CHtmlMessageChannel.CHtmlMessageChannelProperties.Keys ?? Enumerable.Empty<string>();

                            return props;
                        }
                    case CHtmlMessagePort messagePort:
                        {
                            var props = CHtmlMessagePort.CHtmlMessagePortProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlMessagePort.CHtmlMessagePortMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlPerformance performance:
                        {
                            var props = CHtmlPerformance.CHtmlPerformanceProperties.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlPerformance.CHtmlPerformanceMethods.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlWebSocket webSocket:
                        {
                            var props = CHtmlWebSocket.CHtmlWebSocketMethodList.Keys ?? Enumerable.Empty<string>();
                            var methods = CHtmlWebSocket.CHtmlWebSocketProperties.Keys ?? Enumerable.Empty<string>();
                            return props.Concat(methods);
                        }
                    case CHtmlMutationObserver mutationObserver:
                        {
                            return CHtmlMutationObserver.CHtmlMutationObserverMethodList.Keys ?? Enumerable.Empty<string>();
                        }

                    case CHtmlNode node:
                        {
                            var props = CHtmlNode.CHtmlNodeProperties.Keys ?? Enumerable.Empty<string>();

                            return props;
                        }





                    default:
                        var obj = this.Value;
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                        {
                            commonLog.LogEntry($"TODO GetDynamicMemberNames definition missing for type: {this.Value?.GetType().FullName}");
                        }
                        try { return ((dynamic)obj).GetDynamicMemberNames() as IEnumerable<string> ?? System.Array.Empty<string>(); } catch { }
                        break;
                }
            }
            catch (Exception getDynEx)
            {
                try { commonLog.LogEntry("GetDynamicMemberNames exception for type {0}: {1}", this.Value?.GetType().FullName ?? "(null)", getDynEx.Message); } catch { }
            }

            return System.Array.Empty<string>();
        }

        public override DynamicMetaObject BindGetMember(GetMemberBinder binder)
        {
            try
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry($"[BindGetMember ENTRY] binder.Name={binder?.Name}, ValueType={this.Value?.GetType().FullName}");
                };
                var memberName = binder?.Name ?? string.Empty;

                var target = UnwrapValue(this.Value) ?? this.Value;

                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                {
                    commonLog.LogEntry($"[BindGetMember] targetType={target?.GetType().FullName}, memberName={memberName}");
                }




                switch (this.Value)
                {
                    case CHtmlMultiversalWindow window:
                        {
                            var self = window;

                            if (CHtmlMultiversalWindow.CHtmlMultisalWindowCreateObjectNameList.ContainsKey(binder.Name))
                            {

                                Func<object, object, object> factoryCtor = (arg1, arg2) =>
                                {
                                    try { return self.___createObject(binder.Name, arg1, arg2); }
                                    catch { return null!; }
                                };

                                return new DynamicMetaObject(
                                    Expression.Constant(factoryCtor),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }

                           
                            if (binder.Name == "document")
                            {
                                return new DynamicMetaObject(
                                    Expression.Constant(self.___document),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                            if (binder.Name == "location")
                            {
                                return new DynamicMetaObject(
                                    Expression.Constant(self.___locationBase),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }

                            // 内部辞書 ___WindowsPropertiesList からの検索
                            if (self.___WindowsPropertiesList.TryGetValue(binder.Name, out var val))
                            {
                                // V8 script objects (functions, etc.) require special handling to preserve callable nature.
                                if (val != null)
                                {
                                    var valType = val.GetType();
                                    var valTypeName = valType.FullName ?? string.Empty;
                                    // ClearScript V8 script objects have types like "Microsoft.ClearScript.V8.V8ScriptItem"
                                    // or similar ClearScript wrapper types
                                    if (valTypeName.Contains("ClearScript") || valTypeName.Contains("ScriptItem") || valTypeName.Contains("ScriptObject"))
                                    {
                                        // For V8 script objects, we need to return them in a way that ClearScript
                                        // recognizes as callable. Using the Value property of DynamicMetaObject
                                        // directly allows ClearScript to handle it properly.
                                        // The key is to NOT wrap in Expression.Constant which loses callable nature.

                                        // Return the raw V8 object - the third parameter (val) is the actual runtime value
                                        // that ClearScript will use. The expression is just a placeholder.
                                        return new DynamicMetaObject(
                                            Expression.Constant(val, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                            val  // This is the key - pass the actual V8 object as the value
                                        );
                                    }
                                    // For Delegate types (CLR functions), they are already callable
                                    if (val is Delegate)
                                    {
                                        return new DynamicMetaObject(
                                            Expression.Constant(val),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                }
                                // For regular CLR objects/values, wrap as constant
                                return new DynamicMetaObject(
                                    Expression.Constant(val),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        }
                        break;
                    case CHtmlXMLHttpRequest xhr:
                        {

                            var self = xhr;

                            switch (binder.Name)
                            {
                                case "open":
                                    {
                                        Func<object, object, object, object, object, object> openDel = (methodArg, urlArg, asyncArg, userArg, passwordArg) =>
                                        {
                                            try
                                            {
                                                var method = UnwrapValue(methodArg)?.ToString() ?? string.Empty;
                                                var url = UnwrapValue(urlArg)?.ToString() ?? string.Empty;
                                                var async = UnwrapValue(asyncArg) as bool? ?? true;
                                                var user = UnwrapValue(userArg)?.ToString() ?? string.Empty;
                                                var password = UnwrapValue(passwordArg)?.ToString() ?? string.Empty;
                                                self.open(method, url, async, user, password);
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(openDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "send":
                                    {
                                        CHtmlXMLHttpRequest.SendCallback sendDel = sendArgs =>
                                        {
                                            var actualArgs = sendArgs ?? Array.Empty<object?>();
                                            var body = actualArgs.Length > 0 ? UnwrapValue(actualArgs[0]) ?? actualArgs[0] : null;
                                            if (body == null)
                                            {
                                                self.send();
                                            }
                                            else
                                            {
                                                self.send(body);
                                            }
                                            return null;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(sendDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "setRequestHeader":
                                    {
                                        Func<object, object, object> setRequestHeaderDel = (headerArg, valueArg) =>
                                        {
                                            try
                                            {
                                                var header = UnwrapValue(headerArg)?.ToString() ?? string.Empty;
                                                var value = UnwrapValue(valueArg)?.ToString() ?? string.Empty;
                                                self.setRequestHeader(header, value);
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(setRequestHeaderDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "onload":
                                    {
                                        Func<object, object> onloadDel = (handlerArg) =>
                                        {
                                            try
                                            {
                                                var handler = UnwrapValue(handlerArg);
                                                self.onload = handler;
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(onloadDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "onerror":
                                    {
                                        Func<object, object> onerrorDel = (handlerArg) =>
                                        {
                                            try
                                            {
                                                var handler = UnwrapValue(handlerArg);
                                                self.onerror = handler;
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(onerrorDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "addEventListener":
                                    {
                                        Func<object[], object?> addEventListenerDel = (args) =>
                                        {
                                            try
                                            {
                                                if (args is null || args.Length < 2)
                                                {
                                                    throw new ArgumentException("addEventListener requires at least 2 arguments.");
                                                }

                                                var eventName = UnwrapValue(args[0])?.ToString() ?? string.Empty;
                                                var handler = UnwrapValue(args[1]);
                                                var options = args.Length >= 3 ? UnwrapValue(args[2]) : null;

                                                self.addEventListener(eventName, handler, options);
                                            }
                                            catch (Exception ex)
                                            {
                                                
                                                System.Diagnostics.Debug.WriteLine($"addEventListener error: {ex}");
                                                throw;
                                            }

                                            return null;
                                        };

                                        var restrictions = BindingRestrictions.GetTypeRestriction(
                                            this.Expression,
                                            this.Value?.GetType() ?? this.LimitType);

                                        return new DynamicMetaObject(Expression.Constant(addEventListenerDel), restrictions);
                                    }
                                    break;
                                case "removeEventListener":
                                    {
                                        Func<object, object, object> removeEventListenerDel = (eventArg, handlerArg) =>
                                        {
                                            try
                                            {
                                                var eventName = UnwrapValue(eventArg)?.ToString() ?? string.Empty;
                                                var handler = UnwrapValue(handlerArg);
                                                self.removeEventListener(eventName, handler);
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(removeEventListenerDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "abort":
                                    {
                                        Action abortDel = () =>
                                        {
                                            try { self.abort(); } catch { }
                                        };
                                        return new DynamicMetaObject(Expression.Constant(abortDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "getResponseHeader":
                                    {
                                        Func<object, object> getResponseHeaderDel = (headerArg) =>
                                        {
                                            try
                                            {
                                                var header = UnwrapValue(headerArg)?.ToString() ?? string.Empty;
                                                return self.getResponseHeader(header) ?? string.Empty;
                                            }
                                            catch { return string.Empty; }
                                        };
                                        return new DynamicMetaObject(Expression.Constant(getResponseHeaderDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "getAllResponseHeaders":
                                    {
                                        Func<object> getAllResponseHeadersDel = () =>
                                        {
                                            try
                                            {
                                                return self.getAllResponseHeaders() ?? string.Empty;
                                            }
                                            catch { return string.Empty; }
                                        };
                                        return new DynamicMetaObject(Expression.Constant(getAllResponseHeadersDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "overrideMimeType":
                                    {
                                        Func<object, object> overrideMimeTypeDel = (mimeArg) =>
                                        {
                                            try
                                            {
                                                var mime = UnwrapValue(mimeArg)?.ToString() ?? string.Empty;
                                                self.overrideMimeType(mime);
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(overrideMimeTypeDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "readyState":
                                    {
                                        var readyStateValue = self.readyState;
                                        return new DynamicMetaObject(
                                            Expression.Constant(readyStateValue),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "status":
                                    {
                                        var statusValue = self.status;
                                        return new DynamicMetaObject(
                                            Expression.Constant(statusValue),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "responseXML":
                                    {
                                        var responseXMLValue = self.responseXML;
                                        return new DynamicMetaObject(
                                            Expression.Constant(responseXMLValue),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "responseText":
                                    {
                                        var responseTextValue = self.responseText;
                                        return new DynamicMetaObject(
                                            Expression.Constant(responseTextValue),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "responseType":
                                    {
                                        var responseTypeValue = self.responseType;
                                        return new DynamicMetaObject(
                                            Expression.Constant(responseTypeValue),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "response":
                                    {
                                        var responseValue = self.response;
                                        return new DynamicMetaObject(
                                            Expression.Constant(responseValue),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "timeout":
                                    {
                                        var timeoutValue = self.timeout;
                                        return new DynamicMetaObject(
                                            Expression.Constant(timeoutValue),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "responseURL":
                                    {
                                        var responseURLValue = self.responseURL;
                                        return new DynamicMetaObject(
                                            Expression.Constant(responseURLValue),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;

                            }

                        }
                        break;
                       

                    case CHtmlCSSStyleDeclaration cssDeclaration:
                        {
                            var self = cssDeclaration;
                            switch(binder.Name)
                            {
                                case "getPropertyValue":
                                    Func<object, object> getPropertyValueDel = (arg) =>
                                    {
                                        try
                                        {
                                            var n = (UnwrapValue(arg) ?? arg)?.ToString() ?? string.Empty;
                                            return self.getPropertyValue(n) ?? string.Empty;
                                        }
                                        catch { return string.Empty; }
                                    };
                                    return new DynamicMetaObject(Expression.Constant(getPropertyValueDel, typeof(Func<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                            }
                        }
                        break;
                        /*
                    case CHtmlCSSStyleSheet sheet:
                        {
                            var self = sheet;
                            var name = binder.Name;
                            if (commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                            {
                                commonLog.LogEntry($"[BindGetMember] CHtmlCSSStyleSheet binder.Name={name}");
                            }


                            if (CHtmlCSSStyleSheet.CHtmlCSSStyleSheetMethods.ContainsKey(name))
                            {
                                switch (name)
                                {
                                    case "getPropertyValue":
                                        Func<object, object> getPropertyValueDel = (arg) =>
                                        {
                                            try
                                            {
                                                var n = (UnwrapValue(arg) ?? arg)?.ToString() ?? string.Empty;
                                                return self.getPropertyValue(n) ?? string.Empty;
                                            }
                                            catch { return string.Empty; }
                                        };
                                        return new DynamicMetaObject(Expression.Constant(getPropertyValueDel, typeof(Func<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                                    case "setProperty":

                                        Func<object, object, object> setProperty2Del = (nameArg, valueArg) =>
                                        {
                                            try
                                            {
                                                var n = (UnwrapValue(nameArg) ?? nameArg)?.ToString() ?? string.Empty;
                                                var v = (UnwrapValue(valueArg) ?? valueArg)?.ToString() ?? string.Empty;
                                                self.setProperty(n, v);
                                            }
                                            catch { }
                                            return null!;
                                        };

                                        Func<object, object, object, object> setProperty3Del = (nameArg, valueArg, priorityArg) =>
                                        {
                                            try
                                            {
                                                var n = (UnwrapValue(nameArg) ?? nameArg)?.ToString() ?? string.Empty;
                                                var v = (UnwrapValue(valueArg) ?? valueArg)?.ToString() ?? string.Empty;

                                                self.setProperty(n, v);
                                            }
                                            catch { }
                                            return null!;
                                        };


                                        var wrapper = new Func<object[], object>((args) =>
                                        {
                                            try
                                            {
                                                if (args == null || args.Length == 0) return null;
                                                var n = (UnwrapValue(args[0]) ?? args[0])?.ToString() ?? string.Empty;
                                                var v = args.Length > 1 ? (UnwrapValue(args[1]) ?? args[1])?.ToString() ?? string.Empty : string.Empty;
                                                // 3rd arg ignored
                                                self.setProperty(n, v);
                                            }
                                            catch { }
                                            return null;
                                        });

                                        return new DynamicMetaObject(Expression.Constant(wrapper, wrapper.GetType()), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                                    case "getPropertyCSSValue":
                                        Func<object, object> getPropertyCSSValueDel = (arg) =>
                                        {
                                            try
                                            {
                                                var n = (UnwrapValue(arg) ?? arg)?.ToString() ?? string.Empty;
                                                return self.getPropertyCSSValue(n) ?? string.Empty;
                                            }
                                            catch { return string.Empty; }
                                        };
                                        return new DynamicMetaObject(Expression.Constant(getPropertyCSSValueDel, typeof(Func<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                }
                            }


                            var propInfo = GetCachedProperty(typeof(CHtmlCSSStyleSheet), name);
                            if (propInfo != null)
                            {
                                return new DynamicMetaObject(Expression.Property(Expression.Constant(self), propInfo), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }


                            try
                            {
                                var dyn = self.___getPropertyByName(name);
                                return new DynamicMetaObject(Expression.Constant(dyn, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            catch { }

                            break;

                        }
                        */
                    case CHtmlLocationBase locationbase:
                        {
                            var self = locationbase;
                            object? instanvalue = null;


                            switch (binder.Name)
                            {
                                case "host":
                                case "protocol":
                                    {
                                         var instancevalue = self.___getPropertyByName(binder.Name);

                                        return new DynamicMetaObject(
                                                     Expression.Constant(instancevalue),
                                                     BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                              
                       
                                default:
                                    break;


                            }
                        
                        }
                        break;
                    case CHtmlVideoElement videoElement:
                        {
                            var self = videoElement;


                            if (commonLog.LoggingEnabled)
                            {
                                commonLog.LogEntry("[CHtmlVideoElement.BindGetMember] binder.Name={0}, tagName={1}", binder.Name, self?.tagName);
                            }

                            switch (binder.Name)
                            {
                                case "addEventListener":
                                    {
                                        if (commonLog.LoggingEnabled)
                                        {
                                            commonLog.LogEntry("[CHtmlVideoElement.BindGetMember] binder.Name={0}, tagName={1}", binder.Name, self?.tagName);
                                        }
                                        // jQuery calls addEventListener(type, handler) with 2 args
                                        // Standard DOM allows optional 3rd arg (options/useCapture)
                                        // Use 2-arg delegate since that's what jQuery uses
                                        Action<object, object> addEl = (nameArg, handlerArg) =>
                                        {
                                            try
                                            {
                                                var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                var handler = handlerArg;
                                                if (!string.IsNullOrEmpty(nameStr))
                                                {
                                                    try { self.addEventListener(nameStr, handler); } catch { }
                                                }
                                            }
                                            catch { }
                                        };
                                        return new DynamicMetaObject(Expression.Constant(addEl, typeof(Action<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));


                                        break;
                                    }
                                case "constructor":
                                    {
                                        if (commonLog.LoggingEnabled)
                                        {
                                            commonLog.LogEntry("[CHtmlVideoElement.BindGetMember] binder.Name={0}, tagName={1}", binder.Name, self?.tagName);
                                        }

                                        Func<object, object> videoConstructor = (arg) =>
                                        {
                                            try
                                            {
                                                var unwrapped = UnwrapValue(arg) ?? arg;

                                                var inst = new CHtmlVideoElement();

                                                return inst;
                                            }
                                            catch (Exception ex)
                                            {
                                                try { if (commonLog.LoggingEnabled) commonLog.LogEntry("Video Constructor delegate exception: {0}", ex.Message); } catch { }
                                                return null!;
                                            }
                                        };


                                        var restrictions = BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType);

                                        // 
                                        return new DynamicMetaObject(
                                            Expression.Constant(videoConstructor, typeof(Func<object, object>)),
                                            restrictions
                                        );
                                    }
                                    ;

                                case "requestVideoFrameCallback":
                                    {
                                        if (commonLog.LoggingEnabled)
                                        {
                                            commonLog.LogEntry("[CHtmlVideoElement.BindGetMember] binder.Name={0}, tagName={1}", binder.Name, self?.tagName);
                                        }
                                        // Return a callable delegate for canPlayType(mediaType)
                                        Func<object, double> requestVideoFrameCallbackDel = (videoCallBack) =>
                                        {
                                            try
                                            {
                                                var unwrapped = UnwrapValue(videoCallBack) ?? videoCallBack;
                                                return self.requestVideoFrameCallback(unwrapped);
                                            }
                                            catch (Exception ex)
                                            {
                                                try { if (commonLog.LoggingEnabled) commonLog.LogEntry("requestVideoFrameCallback delegate exception: {0}", ex.Message); } catch { }
                                                return 0;
                                            }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(requestVideoFrameCallbackDel, typeof(Func<object, double>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    };




                                case "nodeName":
                                    {
                                        var nodeNameStr = self.___tagName ?? self.tagName;
                                        if (nodeNameStr == null) nodeNameStr = string.Empty;
                                        return new DynamicMetaObject(
                                            Expression.Constant((object)nodeNameStr),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                            nodeNameStr
                                        );

                                    }
                                case "canPlayType":
                                    {
                                        // Return a callable delegate for canPlayType(mediaType)
                                        Func<object, object> canPlayTypeDel = (mediaTypeArg) =>
                                        {
                                            try
                                            {
                                                var unwrapped = UnwrapValue(mediaTypeArg) ?? mediaTypeArg;
                                                return self.canPlayType(unwrapped) ?? string.Empty;
                                            }
                                            catch (Exception ex)
                                            {
                                                try { if (commonLog.LoggingEnabled) commonLog.LogEntry("canPlayType delegate exception: {0}", ex.Message); } catch { }
                                                return string.Empty;
                                            }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(canPlayTypeDel, typeof(Func<object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }

                                case "pause":
                                    {
                                        Action pauseDel = () =>
                                        {
                                            try { self.pause(); } catch { }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(pauseDel, typeof(Action)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                case "load":
                                    {
                                        Action loadDel = () =>
                                        {
                                            try { self.load(); } catch { }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(loadDel, typeof(Action)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                case "play":
                                    {
                                        if (commonLog.LoggingEnabled)
                                        {
                                            commonLog.LogEntry("[CHtmlVideoElement.BindGetMember] binder.Name={0}, tagName={1}", binder.Name, self?.tagName);
                                        }

                                        Func<object> playFunc = () =>
                                        {
                                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                            {
                                                commonLog.LogEntry($" {self}.play() is called");
                                            }

                                            self.___playAsync();

                                            object promiseMock = null;

                                            promiseMock = new
                                            {
                                                then = new Func<object, object>(onFulfilled =>
                                                {
                                                    try
                                                    {
                                                        if (onFulfilled != null)
                                                        {
                                                            // ClearScript の関数オブジェクトを dynamic として直接呼び出す
                                                            dynamic callback = onFulfilled;
                                                            callback();
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        if (commonLog.LoggingEnabled)
                                                        {
                                                            commonLog.LogEntry($"CHtmlVideoElement.play().then error: {ex.Message}");
                                                        }
                                                    }

                                                    return promiseMock;
                                                }),
                                                @catch = new Func<object, object>(onRejected =>
                                                {
                                                    return promiseMock;
                                                })
                                            };

                                            return promiseMock;
                                        };

                                        return new DynamicMetaObject(
                                            Expression.Constant(playFunc, typeof(Func<object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );

                                    }
                                    break;



                                case "addTextTrack":
                                    {
                                        Func<object, object, object, object> addTextTrackDel = (kindArg, labelArg, languageArg) =>
                                        {
                                            try
                                            {
                                                var kind = UnwrapValue(kindArg) ?? kindArg;
                                                var label = UnwrapValue(labelArg) ?? labelArg;
                                                var language = UnwrapValue(languageArg) ?? languageArg;
                                                return self.addTextTrack(kind, label, language);
                                            }
                                            catch (Exception ex)
                                            {
                                                try { if (commonLog.LoggingEnabled) commonLog.LogEntry("addTextTrack delegate exception: {0}", ex.Message); } catch { }
                                                return null!;
                                            }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(addTextTrackDel, typeof(Func<object, object, object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                            }
                            // For non-media-specific members, delegate to CHtmlElement's property/method handling
                            // Handle className specially
                            if (binder.Name == "className" || binder.Name == "classname" || binder.Name == "class")
                            {
                                var classNameValue = self.className ?? string.Empty;
                                return new DynamicMetaObject(
                                    Expression.Constant(classNameValue, typeof(string)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                            /*
                            // Check for known CHtmlElement properties
                            if (CHtmlElement.CHtmlElementProperties.ContainsKey(binder.Name))
                            {
                                var propertyInfo = GetCachedProperty(typeof(CHtmlElement), binder.Name) ?? GetCachedProperty(typeof(CHtmlNode), binder.Name);
                                if (propertyInfo != null)
                                {
                                    return new DynamicMetaObject(
                                        Expression.Property(Expression.Constant(self), propertyInfo),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                            }
                            // Fallback to GetDynamicMember for other members
                            var mediaRes = self.GetDynamicMember(binder.Name);
                            return new DynamicMetaObject(Expression.Constant(mediaRes, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            */
                            break;

                        }
                        break;

                    case CHtmlMediaElement mediaElement:
                        {
                            var self = mediaElement;
                            // DEBUG: Log entry for CHtmlMediaElement
                            System.Diagnostics.Debug.WriteLine($"[CHtmlMediaElement.BindGetMember] binder.Name={binder.Name}, tagName={self?.tagName}");
                            if (commonLog.LoggingEnabled)
                            {
                                commonLog.LogEntry("[CHtmlMediaElement.BindGetMember] binder.Name={0}, tagName={1}", binder.Name, self?.tagName);
                            }
                            // Handle CHtmlMediaElement-specific methods
                            switch (binder.Name)
                            {
                                case "nodeName":
                                    {
                                        var nodeNameStr = self.___tagName ?? self.tagName;
                                        if (nodeNameStr == null) nodeNameStr = string.Empty;
                                        return new DynamicMetaObject(
                                            Expression.Constant((object)nodeNameStr),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                            nodeNameStr
                                        );

                                    }
                                case "canPlayType":
                                    {
                                        // Return a callable delegate for canPlayType(mediaType)
                                        Func<object, object> canPlayTypeDel = (mediaTypeArg) =>
                                        {
                                            try
                                            {
                                                var unwrapped = UnwrapValue(mediaTypeArg) ?? mediaTypeArg;
                                                return self.canPlayType(unwrapped) ?? string.Empty;
                                            }
                                            catch (Exception ex)
                                            {
                                                try { if (commonLog.LoggingEnabled) commonLog.LogEntry("canPlayType delegate exception: {0}", ex.Message); } catch { }
                                                return string.Empty;
                                            }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(canPlayTypeDel, typeof(Func<object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                case "play":
                                    {
                                        Func<Task> mediaPlayDelegate = self.play;

                                        return new DynamicMetaObject(
                                            Expression.Constant(mediaPlayDelegate, typeof(Func<Task>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "stop":
                                    {
                                        Func<Task> mediaStopDelegate = self.stop;

                                        return new DynamicMetaObject(
                                            Expression.Constant(mediaStopDelegate, typeof(Func<Task>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                    break;
                                case "pause":
                                    {
                                        Action pauseDel = () =>
                                        {
                                            try { self.pause(); } catch { }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(pauseDel, typeof(Action)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                case "load":
                                    {
                                        Action loadDel = () =>
                                        {
                                            try { self.load(); } catch { }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(loadDel, typeof(Action)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                case "addTextTrack":
                                    {
                                        Func<object, object, object, object> addTextTrackDel = (kindArg, labelArg, languageArg) =>
                                        {
                                            try
                                            {
                                                var kind = UnwrapValue(kindArg) ?? kindArg;
                                                var label = UnwrapValue(labelArg) ?? labelArg;
                                                var language = UnwrapValue(languageArg) ?? languageArg;
                                                return self.addTextTrack(kind, label, language);
                                            }
                                            catch (Exception ex)
                                            {
                                                try { if (commonLog.LoggingEnabled) commonLog.LogEntry("addTextTrack delegate exception: {0}", ex.Message); } catch { }
                                                return null!;
                                            }
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(addTextTrackDel, typeof(Func<object, object, object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                            }
                            // For non-media-specific members, delegate to CHtmlElement's property/method handling
                            // Handle className specially
                            if (binder.Name == "className" || binder.Name == "classname" || binder.Name == "class")
                            {
                                var classNameValue = self.className ?? string.Empty;
                                return new DynamicMetaObject(
                                    Expression.Constant(classNameValue, typeof(string)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                            /*
                            // Check for known CHtmlElement properties
                            if (CHtmlElement.CHtmlElementProperties.ContainsKey(binder.Name))
                            {
                                var propertyInfo = GetCachedProperty(typeof(CHtmlElement), binder.Name) ?? GetCachedProperty(typeof(CHtmlNode), binder.Name);
                                if (propertyInfo != null)
                                {
                                    return new DynamicMetaObject(
                                        Expression.Property(Expression.Constant(self), propertyInfo),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                            }
                            // Fallback to GetDynamicMember for other members
                            var mediaRes = self.GetDynamicMember(binder.Name);
                            return new DynamicMetaObject(Expression.Constant(mediaRes, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            */
                            break;
                        }

                    case CHtmlElement element:
                        {
                            var self = element;
                            // DEBUG: Log every BindGetMember call for CHtmlElement
                            System.Diagnostics.Debug.WriteLine($"[CHtmlElement.BindGetMember] binder.Name={binder.Name}, tagName={self?.tagName}");
                            // Special handling for className
                            if (binder.Name == "className" || binder.Name == "classname" || binder.Name == "class")
                            {
                                var classNameValue = self.className ?? string.Empty;
                                return new DynamicMetaObject(
                                    Expression.Constant(classNameValue, typeof(string)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                            if (CHtmlElement.CHtmlElementProperties.ContainsKey(binder.Name))
                            {
                                /*
                                var propertyInfo = GetCachedProperty(typeof(CHtmlElement), binder.Name) ?? GetCachedProperty(typeof(CHtmlNode), binder.Name);
                                */
                                var elementValue = self.___getPropertyByName(binder.Name);

                                switch (binder.Name)
                                {
                                    case "complete":
                                        bool completeValue = self.complete;
                                        if (commonLog.LoggingEnabled)
                                        {
                                            commonLog.LogEntry($"[CHtmlElement.BindGetMember] complete accessed, value={completeValue}");
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(completeValue, typeof(bool)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                        break;

                                    case "nodeType":
                                        double nodeTypeValue = (double)self.nodeType;


                                        return new DynamicMetaObject(
                                            Expression.Constant(nodeTypeValue, typeof(double)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                        break;
                                    case "ownerDocument":

                                        return new DynamicMetaObject(
    Expression.Constant(elementValue, typeof(object)),
    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
);
                                    case "nodeName":
                                    case "tagName":
                                        var selfElem = self;
                                        var nodeNameStr = self.___tagName ?? self.tagName;
                                        try
                                        {
                                            // テキストノードの場合
                                            if (selfElem.___nodeType == CHtmlNodeType.TEXT_NODE)
                                            {
                                                nodeNameStr = "#text";
                                            }
                                            // ドキュメントフラグメント（内部でこの種別を使っている場合）
                                            else if (selfElem.___elementTagType == CHtmlElementType._DOCUMENT_FRAGMENT)
                                            {
                                                nodeNameStr = "#dcument-fragment";
                                            }
                                            else
                                            {
                                                // 一般の要素は tagName プロパティを優先して返す（DOM 互換で大文字）
                                                try
                                                {
                                                    var tn = selfElem.tagName;
                                                    nodeNameStr = string.IsNullOrEmpty(tn) ? (selfElem.___tagName ?? string.Empty) : tn;
                                                }
                                                catch
                                                {
                                                    nodeNameStr = selfElem.___tagName ?? string.Empty;
                                                }

                                                if (string.IsNullOrEmpty(nodeNameStr))
                                                {
                                                    // フォールバック: 要素種別を利用して何か返す（必要なら拡張）
                                                    nodeNameStr = "#element";
                                                }
                                                nodeNameStr = nodeNameStr.ToUpperInvariant() ?? "DIV";
                                            }
                                        }
                                        catch
                                        {
                                            nodeNameStr = string.Empty;
                                        }
                                        if (string.IsNullOrEmpty(nodeNameStr))
                                        {
                                            nodeNameStr = "DIV";
                                        }


                                        return new DynamicMetaObject(
                                            Expression.Constant(nodeNameStr, typeof(string)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)

                                        );
                                        break;

                                    case "parentNode":
                                        System.Diagnostics.Debug.WriteLine($"[CHtmlElement.BindGetMember] parentNode accessed");
                                        System.Diagnostics.Debug.WriteLine($"Returning parentNode of type: {self.parentNode?.GetType().FullName}");
                                        System.Diagnostics.Debug.WriteLine($"Implements IDynamicMetaObjectProvider? {self.parentNode is System.Dynamic.IDynamicMetaObjectProvider}");
                                        var parent = self.parentNode;
                                        if (parent == null)
                                        {
                                            return new DynamicMetaObject(
                                                Expression.Constant(null),
                                                this.Restrictions
                                            );
                                        }


                                        return ((IDynamicMetaObjectProvider)parent).GetMetaObject(
                                            Expression.Constant(parent)
                                            );
                                    case "firstChild":
                                        var firstChildNode = self.GetDynamicMember(memberName);
                                        return new DynamicMetaObject(
                                            Expression.Constant(firstChildNode, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                            firstChildNode
                                        );
                                        break;
                                    case "lastChild":
                                        var lastChildNode = self.GetDynamicMember(memberName);
                                        return new DynamicMetaObject(
                                            Expression.Constant(lastChildNode, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                            lastChildNode
                                        );
                                        break;

                                    case "childNodes":
                                        var resChildNodes = self.GetDynamicMember(memberName);
                                        return new DynamicMetaObject(
                                            Expression.Constant(resChildNodes, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                            resChildNodes
                                        );
                                        break;
                                    case "onerror":
                                        System.Diagnostics.Debug.WriteLine($"[CHtmlElement.BindGetMember] onerror accessed");
                                        break;
                                    case "style":
                                    case "Style":
                                        if (elementValue is System.Dynamic.IDynamicMetaObjectProvider dmo)
                                        {
                                            try
                                            {
                                                return dmo.GetMetaObject(Expression.Constant(elementValue));
                                            }
                                            catch { /* フォールバックへ */ }
                                        }
                                        break;
                                    case "width":
                                    case "height":
                                    case "offsetWidth":
                                    case "offsetHeight":
                                    case "clientWidth":
                                    case "clientHeight":
                                    case "scrollWidth":
                                    case "scrollHeight":
                                    case "scrollTop":
                                    case "scrollLeft":
                                    case "naturalWidth":

                                    case "naturalHeight":
                                    case "currentTime":
                                    case "duration":
                                    case "volume":
                                    case "playbackRate":
                                    case "videoWidth":
                                    case "videoHeight":


                                        double numericValue = elementValue != null ? Convert.ToDouble(elementValue) : 0.0;

                                        return new DynamicMetaObject(
                                            Expression.Convert(
                                                Expression.Constant(numericValue),
                                                typeof(double)
                                            ),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                        break;
                                }


                                if (elementValue != null)
                                {
                                    return new DynamicMetaObject(
                                        Expression.Constant(Expression.Constant(elementValue, typeof(object)), typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                            }
                            MethodInfo? methodInfo = null;
                            if (CHtmlElement.CHtmlElementMethods.ContainsKey(binder.Name) == true)
                            {
                                switch (binder.Name)
                                {
                                    case "setAttribute":
                                        // Return a delegate that takes two arguments (name, value)
                                        Func<object, object, object> setAttrDel = (nameArg, valueArg) =>
                                        {
                                            try
                                            {
                                                var nameUnwrapped = UnwrapValue(nameArg) ?? nameArg;
                                                var valueUnwrapped = UnwrapValue(valueArg) ?? valueArg;
                                                var nameStr = nameUnwrapped?.ToString() ?? string.Empty;
                                                var valueStr = valueUnwrapped?.ToString() ?? string.Empty;
                                                if (!string.IsNullOrEmpty(nameStr))
                                                {
                                                    self.setAttribute(nameStr, valueStr);
                                                }
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(setAttrDel, typeof(Func<object, object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    case "getAttribute":
                                        // Return a delegate that takes one argument (name)
                                        Func<object, object> getAttrDel = (nameArg) =>
                                        {
                                            try
                                            {
                                                var nameUnwrapped = UnwrapValue(nameArg) ?? nameArg;
                                                var nameStr = nameUnwrapped?.ToString() ?? string.Empty;
                                                if (!string.IsNullOrEmpty(nameStr))
                                                {
                                                    return self.getAttribute(nameStr) ?? string.Empty;
                                                }
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(getAttrDel, typeof(Func<object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    case "hasAttribute":
                                        // Return a delegate that takes one argument (name)
                                        Func<object, bool> hasAttrDel = (nameArg) =>
                                        {
                                            try
                                            {
                                                var nameUnwrapped = UnwrapValue(nameArg) ?? nameArg;
                                                var nameStr = nameUnwrapped?.ToString() ?? string.Empty;
                                                if (!string.IsNullOrEmpty(nameStr))
                                                {
                                                    return self.hasAttribute(nameStr);
                                                }
                                            }
                                            catch { }
                                            return false;
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(hasAttrDel, typeof(Func<object, bool>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    case "cloneNode":
                                        // Return a delegate that takes one optional argument (deep)
                                        Func<object, object> cloneNodeDel = (deepArg) =>
                                        {
                                            try
                                            {
                                                bool deep = false;
                                                if (deepArg != null)
                                                {
                                                    var deepUnwrapped = UnwrapValue(deepArg) ?? deepArg;
                                                    if (deepUnwrapped is bool b) deep = b;
                                                    else bool.TryParse(deepUnwrapped?.ToString(), out deep);
                                                }
                                                return self.cloneNode(deep);
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(cloneNodeDel, typeof(Func<object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    case "removeAttribute":
                                        // Return a delegate that takes one argument (name)
                                        Func<object, object> removeAttrDel = (nameArg) =>
                                        {
                                            try
                                            {
                                                var nameUnwrapped = UnwrapValue(nameArg) ?? nameArg;
                                                var nameStr = nameUnwrapped?.ToString() ?? string.Empty;
                                                if (!string.IsNullOrEmpty(nameStr))
                                                {
                                                    self.removeAttribute(nameStr);
                                                }
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(removeAttrDel, typeof(Func<object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    case "removeChild":
                                        // Return a delegate that takes one argument (child)
                                        Func<object, object> removeChildDel = (childArg) =>
                                        {
                                            try
                                            {
                                                var childUnwrapped = UnwrapValue(childArg) ?? childArg;
                                                if (childUnwrapped is CHtmlElement childEl)
                                                {
                                                    return self.removeChild(childEl);
                                                }
                                                if (childUnwrapped is ICHtmlNodeInterface node)
                                                {
                                                    return self.removeChild((CHtmlElement)node);
                                                }
                                                return SafeInvoke(self, "removeChild", new object[] { childUnwrapped ?? childArg });
                                            }
                                            catch { }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(removeChildDel, typeof(Func<object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    case "insertBefore":
                                        // insertBefore takes TWO arguments: insertBefore(newNode, referenceNode)
                                        System.Diagnostics.Debug.WriteLine($"BindGetMember: insertBefore case matched for CHtmlElement {self?.tagName}");
                                        Func<object, object, object> insertBeforeDel = (object newNodeArg, object refNodeArg) =>
                                        {

                                            System.Diagnostics.Debug.WriteLine("===== insertBeforeDel ENTERED =====");
                                            System.Diagnostics.Debug.WriteLine($"self = {self?.tagName} ({self?.GetType().Name})");
                                            System.Diagnostics.Debug.WriteLine($"newNodeArg type = {newNodeArg?.GetType().FullName}");
                                            System.Diagnostics.Debug.WriteLine($"refNodeArg type = {refNodeArg?.GetType().FullName}");

                                            try
                                            {
                                                var argNew = UnwrapValue(newNodeArg) ?? newNodeArg;
                                                var argRef = UnwrapValue(refNodeArg) ?? refNodeArg;

                                                System.Diagnostics.Debug.WriteLine($"After Unwrap: argNew={argNew?.GetType().FullName}, argRef={argRef?.GetType().FullName}");

                                                if (argNew is CHtmlElement newEl)
                                                {
                                                    System.Diagnostics.Debug.WriteLine("Calling self.insertBefore(newEl, ...)");
                                                    if (argRef is CHtmlElement refEl)
                                                    {
                                                        return self.insertBefore(newEl, refEl);
                                                    }
                                                    if (argRef == null)
                                                    {
                                                        return self.insertBefore(newEl, null);
                                                    }
                                                }

                                                System.Diagnostics.Debug.WriteLine("Falling back to SafeInvoke");
                                                return SafeInvoke(self, "insertBefore", new object[] { argNew, argRef });
                                            }
                                            catch (Exception ex)
                                            {
                                                System.Diagnostics.Debug.WriteLine($"insertBeforeDel EXCEPTION: {ex}");
                                                return null;
                                            }
                                        };

                                        return new DynamicMetaObject(
                                            Expression.Constant(insertBeforeDel, typeof(Func<object, object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    case "replaceChild":
                                        // insertBefore takes TWO arguments: replaceChild(newNode, referenceNode)
                                        System.Diagnostics.Debug.WriteLine($"BindGetMember: replaceChild case matched for CHtmlElement {self?.tagName}");
                                        Func<object, object, object> replaceChildDel = (object newNodeArg, object refNodeArg) =>
                                        {
                                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                                            {
                                                System.Diagnostics.Debug.WriteLine("=====  replaceChildDel ENTERED =====");
                                                System.Diagnostics.Debug.WriteLine($"self = {self?.tagName} ({self?.GetType().Name})");
                                                System.Diagnostics.Debug.WriteLine($"newNodeArg type = {newNodeArg?.GetType().FullName}");
                                                System.Diagnostics.Debug.WriteLine($"refNodeArg type = {refNodeArg?.GetType().FullName}");
                                            }

                                            try
                                            {
                                                var argNew = UnwrapValue(newNodeArg) ?? newNodeArg;
                                                var argRef = UnwrapValue(refNodeArg) ?? refNodeArg;

                                                System.Diagnostics.Debug.WriteLine($"After Unwrap: argNew={argNew?.GetType().FullName}, argRef={argRef?.GetType().FullName}");

                                                if (argNew is CHtmlElement newEl)
                                                {
                                                    System.Diagnostics.Debug.WriteLine("Calling self.insertBefore(newEl, ...)");
                                                    if (argRef is CHtmlElement refEl && argRef is CHtmlElement)
                                                    {
                                                        return self.replaceChild(newEl, refEl);
                                                    }
                                                    if (argRef == null)
                                                    {
                                                        return self.replaceChild(newEl, null);
                                                    }
                                                }

                                                System.Diagnostics.Debug.WriteLine("Falling back to SafeInvoke");
                                                return SafeInvoke(self, "insertBefore", new object[] { argNew, argRef });
                                            }
                                            catch (Exception ex)
                                            {
                                                System.Diagnostics.Debug.WriteLine($"insertBeforeDel EXCEPTION: {ex}");
                                                return null;
                                            }
                                        };

                                        return new DynamicMetaObject(
                                            Expression.Constant(replaceChildDel, typeof(Func<object, object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );

                                    case "appendChild":
                                        // appendChild takes one argument: appendChild(child)
                                        Func<object, object> appendChildDel = (childArg) =>
                                        {
                                            try
                                            {
                                                var unwrapped = UnwrapValue(childArg) ?? childArg;
                                                if (unwrapped is CHtmlElement childEl)
                                                {
                                                    return self.appendChild(childEl);
                                                }
                                                if (unwrapped is ICHtmlNodeInterface node)
                                                {
                                                    return self.appendChild((CHtmlElement)node);
                                                }
                                                return SafeInvoke(self, "appendChild", new object[] { unwrapped ?? childArg });
                                            }
                                            catch (Exception ex)
                                            {
                                                try { if (commonLog.LoggingEnabled) commonLog.LogEntry("appendChild delegate exception: {0}", ex.Message); } catch { }
                                            }
                                            return null!;
                                        };
                                        return new DynamicMetaObject(
                                            Expression.Constant(appendChildDel, typeof(Func<object, object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                        break;

                                    case "addEventListener":
                                        {
                                            // jQuery calls addEventListener(type, handler) with 2 args
                                            // Standard DOM allows optional 3rd arg (options/useCapture)
                                            // Use 2-arg delegate since that's what jQuery uses
                                            Action<object, object> addEl = (nameArg, handlerArg) =>
                                            {
                                                try
                                                {
                                                    var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                    var handler = handlerArg;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        try { self.addEventListener(nameStr, handler); } catch { }
                                                    }
                                                }
                                                catch { }
                                            };
                                            return new DynamicMetaObject(Expression.Constant(addEl, typeof(Action<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                                            /*

                                            Func<object[], object> addEl = (args) =>
                                            {
                                                try
                                                {
                                                    var nameArg = args.Length > 0 ? args[0] : null;
                                                    var handlerArg = args.Length > 1 ? args[1] : null;
                                                    var optionsArg = args.Length > 2 ? args[2] : null;

                                                    var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;

                                                    // JSの関数 (() => {}) は ScriptObject として引き渡される
                                                    object handler = handlerArg;
                                                    if (handler is Microsoft.ClearScript.ScriptObject scriptObj)
                                                    {
                                                        handler = scriptObj;
                                                    }

                                                    if (!string.IsNullOrEmpty(nameStr) && handler != null)
                                                    {
                                                        bool capture = false;
                                                        if (optionsArg != null && !(optionsArg is Microsoft.ClearScript.Undefined))
                                                        {
                                                            if (optionsArg is bool b) capture = b;
                                                            else capture = commonData.convertObjectToBoolean(optionsArg);
                                                        }

                                                        // skewX# 側の Element に渡す
                                                        self.addEventListener(nameStr, handler, capture);
                                                    }
                                                }
                                                catch { }

                                                return null; // JS 側には undefined を返す
                                            };
                                          

                                            // Func<object[], object> を型指定してバインドする
                                            return new DynamicMetaObject(
                                                Expression.Constant(addEl, typeof(Func<object[], object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                              */
                                            // skewX# 側の self.addEventListener メソッドを取得
                                            // (引数が 2 つ、または 3 つのオーバーロードに対応)
                                            /*
                                            var elementmethodInfo = typeof(CHtmlElement).GetMethod(
                                                      "addEventListener",
                                                      new[] { typeof(string), typeof(object), typeof(object) }
                                                  ) ?? typeof(CHtmlElement).GetMethod(
                                                      "addEventListener",
                                                      new[] { typeof(string), typeof(object) }
                                                  );

                                            if (elementmethodInfo != null)
                                            {
                                                Action<object, object, object> delegateAction = (a1, a2, a3) =>
                                                {
                                                    var nameStr = UnwrapValue(a1)?.ToString() ?? string.Empty;
                                                    var handler = UnwrapValue(a2) ?? a2;

                                                    if (!string.IsNullOrEmpty(nameStr) && handler != null)
                                                    {
                                                        // a3 が Missing や Undefined でなければ 3 引数版、それ以外は 2 引数版を呼び出す
                                                        if (a3 != null && !(a3 is Microsoft.ClearScript.Undefined) && !(a3 is System.Reflection.Missing))
                                                        {
                                                            self.addEventListener(nameStr, handler, a3);
                                                        }
                                                        else
                                                        {
                                                            self.addEventListener(nameStr, handler);
                                                        }
                                                    }
                                                };

                                                // 式木(Expression)としてメソッド・アクションをバインド
                                                var targetExpr = Expression.Constant(delegateAction);
                                                 
                                            return new DynamicMetaObject(
                                                    targetExpr,
                                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                );
                                            */


                                        }



                                        break;


                                    case "removeEventListener":
                                        {
                                            // Use 2-arg delegate to match addEventListener pattern
                                            Action<object, object> remEl = (nameArg, handlerArg) =>
                                            {
                                                try
                                                {
                                                    var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                    var handler = handlerArg;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        try { self.removeEventListener(nameStr, handler); } catch { }
                                                    }
                                                }
                                                catch { }
                                            };
                                            return new DynamicMetaObject(Expression.Constant(remEl, typeof(Action<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                        }
                                    case "attachEvent":
                                        {
                                            // Legacy IE-style attachEvent (used by jQuery)
                                            Action<object, object> attachEl = (nameArg, handlerArg) =>
                                            {
                                                try
                                                {
                                                    var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                    var handler = handlerArg;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        try { self.attachEvent(nameStr, handler); } catch { }
                                                    }
                                                }
                                                catch { }
                                            };
                                            return new DynamicMetaObject(Expression.Constant(attachEl, typeof(Action<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                        }
                                    case "detachEvent":
                                        {
                                            // Legacy IE-style detachEvent (used by jQuery)
                                            Action<object, object> detachEl = (nameArg, handlerArg) =>
                                            {
                                                try
                                                {
                                                    var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                    var handler = handlerArg;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        try { self.detachEvent(nameStr, handler); } catch { }
                                                    }
                                                }
                                                catch { }
                                            };
                                            return new DynamicMetaObject(Expression.Constant(detachEl, typeof(Action<object, object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                        }
                                    case "matches":
                                        Func<object, bool> matchesDel = (object nameArg) =>
                                        {
                                            try
                                            {
                                                var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                if (!string.IsNullOrEmpty(nameStr))
                                                {
                                                    return self.matches(nameStr);
                                                }
                                            }
                                            catch { }
                                            return false;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(matchesDel, typeof(Func<object, bool>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    case "toDataURL":
                                        Func<object, string> toDataURLDel = (object nameArg) =>
                                        {
                                            try
                                            {
                                                var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                if (!string.IsNullOrEmpty(nameStr))
                                                {
                                                    return self.toDataURL(nameStr);
                                                }
                                            }
                                            catch { }
                                            return "";
                                        };
                                        return new DynamicMetaObject(Expression.Constant(toDataURLDel, typeof(Func<object, string>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));


                                    case "getContext":
                                        // Return a stable CLR delegate that calls element.getContext and returns a ClearScript-friendly proxy when applicable
                                        Func<object, object> ctxDel = (object arg) =>
                                        {
                                            try
                                            {
                                                object[] a;
                                                if (arg == null) a = System.Array.Empty<object>();
                                                else if (arg is object[] oa) a = oa;
                                                else a = new object[] { arg };
                                                var res = self.getContext(a);
                                                try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8) commonLog.LogEntry("getContext delegate: raw resultString type = {0}", res?.GetType().FullName ?? "<null>"); } catch { }
                                                if (res is CHtmlCanvasContext2D canvas)
                                                {
                                                    var proxy = canvas.GetClearScriptHostProxy();
                                                    try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8) commonLog.LogEntry("getContext delegate: returning proxy type = {0}", proxy?.GetType().FullName ?? "<null>"); } catch (Exception) {
                                                        if (commonLog.LoggingEnabled) commonLog.LogEntry("getContext delegate: exception while logging proxy type");
                                                    }
                                                    return proxy;
                                                }
                                                try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8) commonLog.LogEntry("getContext delegate: returning raw resultString (non-canvas)"); } catch { }
                                                return res;
                                            }
                                            catch { return null; }
                                        };
                                        return new DynamicMetaObject(Expression.Constant(ctxDel), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    case "toString":
                                        Func<string> toStringFunc = () => element.ToString();
                                        return new DynamicMetaObject(Expression.Constant(toStringFunc), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                                    case "getElementsByTagName":
                                        {
                                            // Return a callable delegate for getElementsByTagName(tagName)
                                            Func<object, object> getElementsByTagNameDel = (tagNameArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(tagNameArg) ?? tagNameArg;
                                                    var tagName = unwrapped?.ToString() ?? "*";
                                                    try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8) commonLog.LogEntry("getElementsByTagName delegate invoked: tagName={0}", tagName); } catch { }
                                                    return self.getElementsByTagName(tagName);
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("getElementsByTagName delegate exception: {0}", ex.Message); } catch { }
                                                    return new CHtmlCollection();
                                                }
                                            };
                                            try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8) commonLog.LogEntry("BindGetMember: returning getElementsByTagName delegate for CHtmlElement"); } catch { }
                                            return new DynamicMetaObject(
                                                Expression.Constant(getElementsByTagNameDel, typeof(Func<object, object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "getElementsByClassName":
                                        {
                                            // Return a callable delegate for getElementsByClassName(className)
                                            Func<object, object> getElementsByClassNameDel = (classNameArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(classNameArg) ?? classNameArg;
                                                    var className = unwrapped?.ToString() ?? "";
                                                    return self.getElementsByClassName(className);
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("getElementsByClassName delegate exception: {0}", ex.Message); } catch { }
                                                    return new CHtmlCollection();
                                                }
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(getElementsByClassNameDel, typeof(Func<object, object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "querySelectorAll":
                                        {
                                            Func<object, object> querySelectorAllDel = (selectorArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(selectorArg) ?? selectorArg;
                                                    var selector = unwrapped?.ToString() ?? "*";

                                                    
                                                    var rawResult = self.querySelectorAll(selector);

                                                    
                                                    if (rawResult is System.Collections.IEnumerable enumerable)
                                                    {
                                                        var list = new System.Collections.Generic.List<CHtmlElement>();
                                                        foreach (var item in enumerable)
                                                        {
                                                            if (item is CHtmlElement elem)
                                                            {
                                                                list.Add(elem);
                                                            }
                                                        }
                                                        return list.ToArray(); 
                                                    }

                                                    return new CHtmlElement[0];
                                                }
                                                catch (Exception ex)
                                                {
                                                    return new CHtmlElement[0];
                                                }
                                            };

                                            return new DynamicMetaObject(
                                                Expression.Constant(querySelectorAllDel, typeof(Func<object, object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "querySelector":
                                        {
                                            // Return a callable delegate for querySelector(selector)
                                            Func<object, object> querySelectorDel = (selectorArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(selectorArg) ?? selectorArg;
                                                    var selector = unwrapped?.ToString() ?? "";
                                                    return self.querySelector(selector);
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("querySelector delegate exception: {0}", ex.Message); } catch { }
                                                    return null;
                                                }
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(querySelectorDel, typeof(Func<object, object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "getBoundingClientRect":
                                        {

                                            Func<object> getRectFunc = () => self.getBoundingClientRect();


                                            return new DynamicMetaObject(
                                            Expression.Constant(getRectFunc, typeof(Func<object>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                        }






                                } // end switch (binder.Name)
                            } // end if (CHtmlElementMethods.ContainsKey)

                            // If requested member is a known method, expose a callable delegate to script to avoid "not a function" errors
                            try
                            {
                                if (CHtmlDocument.CHtmlDocumentMethods.ContainsKey(binder.Name))
                                {
                                    Func<object[], object> methodInvoker = (object[] a) =>
                                    {
                                        try { return SafeInvoke(self, binder.Name, a ?? System.Array.Empty<object>()); } catch { return null; }
                                    };
                                    return new DynamicMetaObject(Expression.Constant(methodInvoker), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                }
                            }
                            catch { }

                            var res = self.GetDynamicMember(binder.Name);
                            return new DynamicMetaObject(Expression.Constant(res, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        break;
                    case CHtmlScreen cHtmlScreen:
                        {
                            var self = cHtmlScreen;
                            var res = self.GetDynamicMember(binder.Name);
                            return new DynamicMetaObject(Expression.Constant(res, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        break;

                    case CHtmlFetchResponse fetchresponse:
                    {
                            var self = fetchresponse;
                            try
                            {

                                if (CHtmlFetchResponse.CHtmlFetchResponseMethods.ContainsKey(binder.Name))
                                {
                                    switch (binder.Name)
                                    {
                                        case "text":
                                            {
                                                Func<object> textInvoker = () => self.text();

                                                return new DynamicMetaObject(
                                                    Expression.Constant(textInvoker),
                                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                );
                                            };
                                            break;
                                        case "json":
                                            {
                                                Func<object> jsonInvoker = () => self.json();

                                                return new DynamicMetaObject(
                                                    Expression.Constant(jsonInvoker),
                                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                );
                                            }
                                            ;
                                            break;
                                        default:
                                            break;
                                    }
                                    break;





             
                                
                                    
                                }
                                else if (CHtmlFetchResponse.CHtmlFetchResponseProperties.ContainsKey(binder.Name))
                                {
                                    switch (binder.Name)
                                    {

                                        default:
                                            break;
                                    }
                                }
                            }
                            catch { }

                            var res = self.GetDynamicMember(binder.Name);
                            return new DynamicMetaObject(Expression.Constant(res, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        break;
                    case CHtmlPerformance performance:
                        {
                            var self = performance;
                            try
                            {
                                if (CHtmlPerformance.CHtmlPerformanceMethods.ContainsKey(binder.Name))
                                {
                                    switch (binder.Name)
                                    {
                                        case "now":
                                            {
                                                Func<object> nowInvoker = () => self.now();
                                                return new DynamicMetaObject(
                                                    Expression.Constant(nowInvoker),
                                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                );
                                            }
                                        case "mark":
                                            {
                                                Action<object> markInvoker = (object nameArg) =>
                                                {
                                                    var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        self.mark(nameStr);
                                                    }
                                                };
                                                return new DynamicMetaObject(
                                                    Expression.Constant(markInvoker),
                                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                );
                                            }
                                        case "clearMarks":
                                            {
                                                Action<object> clearMarksInvoker = (object nameArg) =>
                                                {
                                                    var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        self.clearMarks(nameStr);
                                                    }
                                                };
                                                return new DynamicMetaObject(
                                                    Expression.Constant(clearMarksInvoker),
                                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                );
                                            }
                                        case "clearMeasures":
                                            {
                                                Action<object> clearMeasuresInvoker = (object nameArg) =>
                                                {
                                                    var nameStr = UnwrapValue(nameArg)?.ToString() ?? string.Empty;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        self.clearMeasures(nameStr);
                                                    }
                                                };
                                                return new DynamicMetaObject(
                                                    Expression.Constant(clearMeasuresInvoker),
                                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                );
                                            }
                                        case "clearResourceTimings":
                                            {
                                                Action clearResourceTimingsInvoker = () =>
                                                {
                                                    self.clearResourceTimings();
                                                };
                                                return new DynamicMetaObject(
                                                    Expression.Constant(clearResourceTimingsInvoker),
                                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                );
                                            }
                                        default:
                                            break;
                                    }
                                }
                                else if (CHtmlPerformance.CHtmlPerformanceProperties.ContainsKey(binder.Name))
                                {
                                    switch (binder.Name)
                                    {
                                        default:
                                            break;
                                    }
                                }
                            }
                            catch { }
                            
                            return new DynamicMetaObject(Expression.Constant(self, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        break;
                    case CHtmlMutationObserver mutationObserver:
                        {
                            var self = mutationObserver;

                            switch (binder.Name)
                            {
                                case "observe":
                                    {
                                        Action<object?, object?> observeAction = (___node, ___option) =>
                                        {
                                            System.Diagnostics.Debug.WriteLine(
                                                $"[observeAction EXEC] node={___node?.GetType().FullName ?? "null"}, option={___option?.GetType().FullName ?? "null"}, optVal={___option}"
                                            );

                                            if (___node is not CHtmlNode targetNode)
                                            {
                                                System.Diagnostics.Debug.WriteLine("[observeAction] ___node is not CHtmlNode");
                                                return;
                                            }

                                            var init = CHtmlMutationObserver.ConvertOptions(___option);
                                            System.Diagnostics.Debug.WriteLine(
                                                $"[observeAction INIT] childList={init.childList}, attributes={init.attributes}, characterData={init.characterData}, subtree={init.subtree}"
                                            );

                                            self.observe(targetNode, init);
                                        };

                                        return new DynamicMetaObject(
                                            Expression.Constant(observeAction, typeof(Action<object?, object?>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }

                                case "disconnect":
                                    {
                                        Action disconnectAction = () =>
                                        {
                                            self.disconnect();
                                        };

                                        return new DynamicMetaObject(
                                            Expression.Constant(disconnectAction, typeof(Action)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }

                                case "takeRecords":
                                    {
                                        
                                        Func<object?> takeRecordsFunc = () =>
                                        {
                                            return self.takeRecords();
                                        };

                                        return new DynamicMetaObject(
                                            Expression.Constant(takeRecordsFunc, typeof(Func<object?>)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }

                                default:
                                    break;
                            }

                            var res = self.GetDynamicMember(binder.Name);
                            return new DynamicMetaObject(
                                Expression.Constant(res, typeof(object)),
                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                            );
                          
                        }
                        break;
                    

                    case CHtmlCollection collection:
                        {
                            var selfCol = collection;
                            if (!string.IsNullOrEmpty(memberName))
                            {
                                if (int.TryParse(memberName, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var idx))
                                {
                                    try
                                    {
                                        object item = null;
                                        if (idx >= 0 && idx < selfCol.Count)
                                            item = selfCol[idx];
                                        // third引数に実オブジェクトを渡して返す
                                        return new DynamicMetaObject(
                                            Expression.Constant(item, typeof(object)),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                            item
                                        );
                                    }
                                    catch { /* swallow */ }
                                }
                            }
                            switch (binder.Name)
                            {
                                case "length":
                                    {
                                        return new DynamicMetaObject(
                                            Expression.Constant((object)collection.Count),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }


                                    break;
                                case "item":
                                    {
                                        Func<object, object> itemFunc = (object indexArg) =>
                                        {
                                            try
                                            {
                                                var unwrapped = UnwrapValue(indexArg) ?? indexArg;
                                                if (unwrapped is int idx)
                                                {
                                                    if (idx >= 0 && idx < selfCol.Count)
                                                        return selfCol.item(idx);
                                                }
                                                else if (unwrapped is string strIdx && int.TryParse(strIdx, out int parsedIdx))
                                                {
                                                    if (parsedIdx >= 0 && parsedIdx < selfCol.Count)
                                                        return selfCol.item(parsedIdx);
                                                }
                                            }
                                            catch { }
                                            return null;
                                        };
                                        return new DynamicMetaObject(Expression.Constant(itemFunc), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                    }
                                    break;
                                case "toArray":
                                case "toDataArray":
                                    Func<object[]> del = () =>
                                    {
                                        try { return selfCol.toArray(); } catch { return System.Array.Empty<object>(); }
                                    };
                                    return new DynamicMetaObject(Expression.Constant(del), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                                    break;
                                case "forEach":
                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                                    {
                                        commonLog.LogEntry("CHtmlCollection.forEach has been called by BindGetMember");
                                    }

                                    Action<object> forEachFunc = (jsCallback) =>
                                    {
                                        if (jsCallback == null) return;

                                        for (int i = 0; i < selfCol.Count; i++)
                                        {
                                            var item = selfCol[i];

                                            try
                                            {
                                                if (jsCallback is Delegate del)
                                                {
                                                    del.DynamicInvoke(item, i, selfCol);
                                                }
                                                else if (jsCallback is System.Dynamic.IDynamicMetaObjectProvider)
                                                {

                                                    dynamic dyn = jsCallback;
                                                    dyn(item, i, selfCol);
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                if (commonLog.LoggingEnabled)
                                                    commonLog.LogEntry($"CHtmlCollection.forEach error at [{i}]: {ex.Message}");
                                            }
                                        }
                                    };

                                    return new DynamicMetaObject(
                                        Expression.Constant(forEachFunc),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                    break;








                                case "toString":
                                    break;


                            }
                            ;







                            try
                            {
                                var dyn = selfCol.GetDynamicMember(binder.Name);
                                return new DynamicMetaObject(Expression.Constant(dyn, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            catch { }

                            return base.BindGetMember(binder);
                        }
                    case CHtmlWebSocket webSocket:
                        {
                            var self = webSocket;
                            if(CHtmlWebSocket.CHtmlWebSocketMethodList.ContainsKey(binder.Name))
                            {
                                switch (binder.Name)
                                {
                                    case "send":
                                        {
                                            Action<object> webSocketSendDel = (dataObj) =>
                                            {
                                                try
                                                {
                                                    object? unwrapped = UnwrapValue(dataObj);
                                                    if (unwrapped is null)
                                                    {
                                                        return;
                                                    }

                                                    if (unwrapped is string text)
                                                    {
                                                        _ = Task.Run(() => self.SendTextAsync(text, CancellationToken.None));
                                                    }
                                                    else if (unwrapped is byte[] bytes)
                                                    {
                                                        _ = Task.Run(() => self.SendBinaryAsync(bytes, CancellationToken.None));
                                                    }
                                                    else if (unwrapped is ArraySegment<byte> segment)
                                                    {
                                                        _ = Task.Run(() => self.SendBinaryAsync(segment.ToArray(), CancellationToken.None));
                                                    }
                                                    else
                                                    {
                                                        
                                                        string fallbackText = unwrapped.ToString() ?? string.Empty;
                                                        _ = Task.Run(() => self.SendTextAsync(fallbackText, CancellationToken.None));
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    if (commonLog.LoggingEnabled)
                                                    {
                                                        commonLog.LogEntry("WebSocket send() delegate exception: {0}", ex.Message);
                                                    }
                                                }
                                            };

                                            return new DynamicMetaObject(
                                                Expression.Convert(
                                                    Expression.Constant(webSocketSendDel),
                                                    typeof(object)
                                                ),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                        break;
                                    case "close":
                                        {
                                            Action<object, object> webSocketCloseDel = (nameValue, reason) =>
                                            {
                                                try
                                                {

                                                    string nameStr = UnwrapValue(nameValue)?.ToString() ?? string.Empty;
                                                    var closeReason = reason;
                                                    // object optionsArg = args.Length >= 3 ? args[2] : null;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        self.close((string)nameStr, closeReason);
                                                    }

                                                }
                                                catch (Exception ex)
                                                {
                                                    if (commonLog.LoggingEnabled) commonLog.LogEntry("WebSocket close() delegate exception: {0}", ex.Message);
                                                }

                                            };
                                            return new DynamicMetaObject(
                                           Expression.Convert(
                                               Expression.Constant(webSocketCloseDel),
                                               typeof(object)
                                           ),
                                           BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                        }
                                        break;
                                    case "addEventListener":

                                        Action<object, object> addEventListenerDel = (nameValue, funcObj) =>
                                        {
                                            try
                                            {

                                                string nameStr = UnwrapValue(nameValue)?.ToString() ?? string.Empty;
                                                var handler = funcObj;
                                                // object optionsArg = args.Length >= 3 ? args[2] : null;
                                                if (!string.IsNullOrEmpty(nameStr))
                                                {
                                                    self.addEventListener((string)nameStr, handler);
                                                }

                                            }
                                            catch (Exception ex)
                                            {
                                                if (commonLog.LoggingEnabled) commonLog.LogEntry("addEventListener delegate exception: {0}", ex.Message);
                                            }

                                        };
                                        return new DynamicMetaObject(
                                           Expression.Convert(
                                               Expression.Constant(addEventListenerDel),
                                               typeof(object)
                                           ),
                                           BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                        break;
                                    case "removeEventListener":
                                        {

                                            Action<object, object> removeEventListenerDel = (nameValue, funcObj) =>
                                            {
                                                try
                                                {

                                                    string nameStr = UnwrapValue(nameValue)?.ToString() ?? string.Empty;
                                                    var handler = funcObj;
                                                    // object optionsArg = args.Length >= 3 ? args[2] : null;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        self.removeEventListener((string)nameStr, handler);
                                                    }

                                                }
                                                catch (Exception ex)
                                                {
                                                    if (commonLog.LoggingEnabled) commonLog.LogEntry("removeEventListener delegate exception: {0}", ex.Message);
                                                }

                                            };
                                            return new DynamicMetaObject(
                                            Expression.Convert(
                                                Expression.Constant(removeEventListenerDel),
                                                typeof(object)
                                            ),
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                         );
                                        }
                                        break;
                                    case "dispatchEvent":
                                        {
                                            if(commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                                            {
                                                commonLog.LogEntry($"TODO {self} dispatchevent is called, but no return object now");
                                            }

                                            
                                        }
                                
                                        break;
                                }

                            } else if (CHtmlWebSocket.CHtmlWebSocketProperties.ContainsKey(binder.Name))
                            {
                                switch(binder.Name)
                                {
                                    default:
                                        break;
                                }
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                                {
                                    commonLog.LogEntry($"WebSocket TODO {self} {binder.Name} property is called...");
                                }
                            }

                        }
                        break;

                    case CHtmlDocument document:
                        {
                            var self = document;
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 9)
                            {
                                commonLog.LogEntry($"[CHtmlDocument.BindGetMember] binder.Name={binder.Name}");
                            }

                            // Explicit handling for element-returning properties (body, head, documentElement, etc.)
                            // These MUST be returned typed as IDynamicMetaObjectProvider so that ClearScript V8
                            // calls GetMetaObject() on them, enabling further DLR dispatch for member access like
                            // document.body.appendChild (which must resolve as a callable Func, not a CLR method).
                            if (binder.Name == "body" || binder.Name == "BODY")
                            {
                                var bodyEl = self.body as CHtmlElement;
                                return new DynamicMetaObject(
                                    Expression.Constant(bodyEl, typeof(CHtmlElement)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                    bodyEl
                                );
                            }
                            if (binder.Name == "head" || binder.Name == "HEAD")
                            {
                                var headEl = self.head as IDynamicMetaObjectProvider;
                                return new DynamicMetaObject(
                                    Expression.Constant(headEl, typeof(IDynamicMetaObjectProvider)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                    headEl
                                );
                            }
                            if (binder.Name == "documentElement")
                            {
                                var docEl = self.documentElement as IDynamicMetaObjectProvider;
                                return new DynamicMetaObject(
                                    Expression.Constant(docEl, typeof(IDynamicMetaObjectProvider)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                    docEl
                                );
                            }

                            // Return callable delegates for CHtmlDocument methods
                            if (CHtmlDocument.CHtmlDocumentMethods.ContainsKey(binder.Name))
                            {
                                switch (binder.Name)
                                {
                                    case "getElementById":
                                        {
                                            Func<object, object?> getElementByIdDel = (idArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(idArg) ?? idArg;
                                                    var id = unwrapped?.ToString() ?? string.Empty;
                                                    if (!string.IsNullOrEmpty(id))
                                                    {
                                                        return self.getElementById(id);
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("getElementById delegate exception: {0}", ex.Message); } catch { }
                                                }
                                                return null;
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(getElementByIdDel, typeof(Func<object, object?>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "matches":
                                        {


                                        }
                                        break;
                                    case "createElement":
                                        {
                                            /*
                                            Func<object, object> createElementDel = (tagNameArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(tagNameArg) ?? tagNameArg;
                                                    var tagName = unwrapped?.ToString() ?? string.Empty;

                                                    if (!string.IsNullOrEmpty(tagName))
                                                    {
                                                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                                        {
                                                            commonLog.LogEntry($"ClearScript document createElement : {tagName} is called");
                                                        }
                                                        return self.createElement(tagName);
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("createElement delegate exception: {0}", ex.Message); } catch { }
                                                }
                                                return null;
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(createElementDel, typeof(Func<object, object?>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                            */
                                            var methodInfo = typeof(CHtmlDocument).GetMethod(
                       nameof(CHtmlDocument.createElement),
                       BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                       null,
                       new Type[] { typeof(string) },
                       null
                   );


                                            var docInstance = Expression.Convert(Expression, typeof(CHtmlDocument));



                                            var delegateType = typeof(Func<string, object>);

                                            var createDelegateMethod = typeof(Delegate).GetMethod(
                                                nameof(Delegate.CreateDelegate),
                                                new[] { typeof(Type), typeof(object), typeof(MethodInfo) }
                                            );

                                            var delegateExpression = Expression.Call(
                                                createDelegateMethod,
                                                Expression.Constant(delegateType),
                                                docInstance,
                                                Expression.Constant(methodInfo)
                                            );


                                            return new DynamicMetaObject(
                                                Expression.Convert(delegateExpression, typeof(object)),
                                                BindingRestrictions.GetTypeRestriction(Expression, LimitType)
                                            );
                                        }
                                    case "getElementsByTagName":
                                        {
                                            Func<object, object> getElementsByTagNameDel = (tagNameArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(tagNameArg) ?? tagNameArg;
                                                    var tagName = unwrapped?.ToString() ?? "*";
                                                    return self.getElementsByTagName(tagName);
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("getElementsByTagName delegate exception: {0}", ex.Message); } catch { }
                                                    return new CHtmlCollection();
                                                }
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(getElementsByTagNameDel, typeof(Func<object, object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "getElementsByClassName":
                                        {
                                            Func<object, object> getElementsByClassNameDel = (classNameArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(classNameArg) ?? classNameArg;
                                                    var className = unwrapped?.ToString() ?? string.Empty;
                                                    return self.getElementsByClassName(className);
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("getElementsByClassName delegate exception: {0}", ex.Message); } catch { }
                                                    return new CHtmlCollection();
                                                }
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(getElementsByClassNameDel, typeof(Func<object, object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "getElementsByName":
                                        {
                                            Func<object, object> getElementsByNameDel = (nameArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(nameArg) ?? nameArg;
                                                    var name = unwrapped?.ToString() ?? string.Empty;
                                                    return self.getElementsByName(name);
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("getElementsByName delegate exception: {0}", ex.Message); } catch { }
                                                    return new CHtmlCollection();
                                                }
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(getElementsByNameDel, typeof(Func<object, object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "createTextNode":
                                        {
                                            Func<object, object?> createTextNodeDel = (textArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(textArg) ?? textArg;
                                                    var text = unwrapped?.ToString() ?? string.Empty;
                                                    return self.createTextNode(text);
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("createTextNode delegate exception: {0}", ex.Message); } catch { }
                                                }
                                                return null;
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(createTextNodeDel, typeof(Func<object, object?>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "createComment":
                                        {
                                            Func<object, object?> createCommentDel = (textArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(textArg) ?? textArg;
                                                    var text = unwrapped?.ToString() ?? string.Empty;
                                                    return self.createComment(text);
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("createComment delegate exception: {0}", ex.Message); } catch { }
                                                }
                                                return null;
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(createCommentDel, typeof(Func<object, object?>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "createDocumentFragment":
                                        {
                                            Func<object?> createDocumentFragmentDel = () =>
                                            {
                                                try
                                                {
                                                    return self.createDocumentFragment();
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("createDocumentFragment delegate exception: {0}", ex.Message); } catch { }
                                                }
                                                return null;
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(createDocumentFragmentDel, typeof(Func<object?>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "addEventListener":
                                        {
                                            var name = binder.Name;
                                            Action<object, object> addEventListenerDel = (nameValue, funcObj) =>
                                            {
                                                try
                                                {

                                                    string nameStr = UnwrapValue(nameValue)?.ToString() ?? string.Empty;
                                                    var handler = funcObj;
                                                    // object optionsArg = args.Length >= 3 ? args[2] : null;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        self.addEventListener((string)nameStr, handler);
                                                    }

                                                }
                                                catch (Exception ex)
                                                {
                                                    if (commonLog.LoggingEnabled) commonLog.LogEntry("addEventListener delegate exception: {0}", ex.Message);
                                                }

                                            };

                                            return new DynamicMetaObject(
                                                Expression.Convert(
                                                    Expression.Constant(addEventListenerDel),
                                                    typeof(object)
                                                ),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "removeEventListener":
                                        {
                                            var name = binder.Name;
                                            Action<object, object> removeEventListenerDel = (nameValue, funcObj) =>
                                            {
                                                try
                                                {

                                                    string nameStr = UnwrapValue(nameValue)?.ToString() ?? string.Empty;
                                                    var handler = funcObj;
                                                    // object optionsArg = args.Length >= 3 ? args[2] : null;
                                                    if (!string.IsNullOrEmpty(nameStr))
                                                    {
                                                        self.removeEventListener((string)nameStr, handler);
                                                    }

                                                }
                                                catch (Exception ex)
                                                {
                                                    if (commonLog.LoggingEnabled) commonLog.LogEntry("removeEventListener delegate exception: {0}", ex.Message);
                                                }

                                            };

                                            return new DynamicMetaObject(
                                                Expression.Convert(
                                                    Expression.Constant(removeEventListenerDel),
                                                    typeof(object)
                                                ),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "createEvent":
                                        {
                                            Func<object, object?> createEventDel = (eventTypeArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(eventTypeArg) ?? eventTypeArg;
                                                    var eventType = unwrapped?.ToString() ?? string.Empty;
                                                    if (!string.IsNullOrEmpty(eventType))
                                                    {
                                                        return self.createEvent(eventType);
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("createEvent delegate exception: {0}", ex.Message); } catch { }
                                                }
                                                return null;
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(createEventDel, typeof(Func<object, object?>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    case "querySelector":
                                        {
                                            Func<object, object?> querySelectorDel = (eventTypeArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(eventTypeArg);

                                                    return self.querySelector(unwrapped);

                                                }
                                                catch (Exception ex)
                                                {
                                                    try { if (commonLog.LoggingEnabled) commonLog.LogEntry("createEvent delegate exception: {0}", ex.Message); } catch { }
                                                }
                                                return null;
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(querySelectorDel, typeof(Func<object, object?>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }

                                        break;
                                    case "querySelectorAll":
                                        {

                                            Func<object, object> querySelectorAllDel = (selectorArg) =>
                                            {
                                                try
                                                {
                                                    var unwrapped = UnwrapValue(selectorArg) ?? selectorArg;
                                                    var selector = unwrapped?.ToString() ?? "*";

                                                    // 内部コレクションを取得
                                                    var rawResult = self.querySelectorAll(selector);
                                                    if (rawResult is System.Collections.IList listObj)
                                                    {
                                                        var list = new System.Collections.Generic.List<object>();
                                                        for (int i = 0; i < listObj.Count; i++)
                                                        {
                                                            var item = listObj[i];
                                                            if (item != null)
                                                            {
                                                                if (commonLog.LoggingEnabled && commonLog.LogLevel > 3)
                                                                {
                                                                    commonLog.LogEntry($"CHtmlCollection item[{i}]: {item.GetType()}");
                                                                }
                                                                list.Add(item);
                                                            }
                                                        }

                                                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                                                        {
                                                            commonLog.LogEntry($"document.querySelectorAll({selector}) will return array with {list.Count}");
                                                        }
                                                        return list.ToArray();
                                                    }

                                                    // 必ず skewX# の配列（CHtmlElement[]）に変換して返す
                                                    if (rawResult is System.Collections.IEnumerable enumerable)
                                                    {
                                                        var list = new System.Collections.Generic.List<object>();
                                                        foreach (var item in enumerable)
                                                        {
                                                            if (item != null)
                                                            {
                                                                if (item is CHtmlElement)
                                                                {
                                                                    if (commonLog.LoggingEnabled && commonLog.LogLevel > 3)
                                                                    {
                                                                        commonLog.LogEntry($"CHtmlCollection item is CHtmlElement : {item.GetType()}");
                                                                    }
                                                                }
                                                                else
                                                                {

                                                                    if (commonLog.LoggingEnabled && commonLog.LogLevel > 3)
                                                                    {
                                                                        commonLog.LogEntry($"CHtmlCollection item is not CHtmlElement : {item.GetType()}");
                                                                    }
                                                                }

                                                                list.Add(item); // フィルタリングせず、取得できた要素をそのまま配列に積む
                                                            }
                                                        }
                                                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                                                        {
                                                            commonLog.LogEntry($"document.querySelectorAll({selector}) will retern CHtmlElement[] array with {list.Count}");
                                                        }
                                                        return list.ToArray(); // ★ここで配列を返すと、JS側で [0] が完全に機能するようになります
                                                    }

                                                    return new CHtmlElement[0];
                                                }
                                                catch (Exception ex)
                                                {
                                                    return new CHtmlElement[0];
                                                }
                                            };

                                            return new DynamicMetaObject(
                                                Expression.Constant(querySelectorAllDel, typeof(Func<object, object>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }


                                        break;
                                    default:
                                        {
                                            // Generic fallback for other CHtmlDocument methods
                                            Func<object[], object?> methodInvoker = (object[] a) =>
                                            {
                                                try { return SafeInvoke(self, binder.Name, a ?? System.Array.Empty<object>()); } catch { return null; }
                                            };
                                            return new DynamicMetaObject(
                                                Expression.Constant(methodInvoker, typeof(Func<object[], object?>)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                }
                            }

                            // Handle CHtmlDocument properties
                            if (CHtmlDocument.CHtmlDocumentProperties.ContainsKey(binder.Name))
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 9)
                                {
                                    commonLog.LogEntry($"[CHtmlDocument.BindGetMember] Attempting to get property {binder.Name} via reflection");
                                }
                                var selfDoc = document;
                                var selfDocReturnObhect = selfDoc.___getPropertyByName(binder.Name);
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 9)
                                {
                                    commonLog.LogEntry($"[CHtmlDocument.BindGetMember] returns get property {binder.Name} {selfDocReturnObhect}");
                                }
                                // IMPORTANT: ClearScript V8 calls GetMetaObject() on a returned value only when
                                // its static type in the Expression is IDynamicMetaObjectProvider (or DynamicObject).
                                // If we use typeof(object) or the concrete type (e.g. CHtmlElement), ClearScript
                                // treats it as a plain CLR host object and bypasses our BindGetMember for subsequent
                                // member access like .appendChild — making typeof(document.body.appendChild) === "object".
                                // By using typeof(IDynamicMetaObjectProvider) as the Expression static type, we force
                                // ClearScript to call GetMetaObject() → our BindGetMember → returns the Func delegate.
                                if (selfDocReturnObhect is IDynamicMetaObjectProvider dynProvider)
                                {
                                    return new DynamicMetaObject(
                                        Expression.Constant(dynProvider, typeof(IDynamicMetaObjectProvider)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                        dynProvider
                                    );
                                }
                                return new DynamicMetaObject(Expression.Constant(selfDocReturnObhect, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); break;
                            }


                        }
                        break;

                    // Explicitly handle CHtmlCollection so properties like length are returned as CLR primitives

                    case CHtmlTextMetrics textMetrics:
                        {
                            var self = textMetrics;
                            if (string.Equals(binder.Name, "width", StringComparison.OrdinalIgnoreCase))
                            {
                                return new DynamicMetaObject(
                                    Expression.Constant(self.width, typeof(double)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                            return base.BindGetMember(binder);
                        }
                    case CHtmlURLSearchParams urlSearchParams:
                        {
                            var self = urlSearchParams;
                            var name = binder.Name;
                            if (string.Equals(name, "toString", StringComparison.OrdinalIgnoreCase))
                            {
                                Func<string> delToString = () => { try { return self.ToString() ?? string.Empty; } catch { return string.Empty; } };
                                return new DynamicMetaObject(Expression.Constant(delToString), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            if (string.Equals(name, "append", StringComparison.OrdinalIgnoreCase))
                            {
                                Action<object, object> delAppend = (key, value) => { try { self.append(key?.ToString() ?? string.Empty, value?.ToString() ?? string.Empty); } catch { } };
                                return new DynamicMetaObject(Expression.Constant(delAppend), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            if (string.Equals(name, "get", StringComparison.OrdinalIgnoreCase))
                            {
                                Func<object, object?> delGet = (key) => { try { return self.get(key?.ToString() ?? string.Empty); } catch { return null; } };
                                return new DynamicMetaObject(Expression.Constant(delGet), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            if (string.Equals(name, "set", StringComparison.OrdinalIgnoreCase))
                            {
                                Action<object, object> delSet = (key, value) => { try { self.set(key?.ToString() ?? string.Empty, value?.ToString() ?? string.Empty); } catch { } };
                                return new DynamicMetaObject(Expression.Constant(delSet), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            if (string.Equals(name, "delete", StringComparison.OrdinalIgnoreCase))
                            {
                                Action<object> delDelete = (key) => { try { self.delete(key?.ToString() ?? string.Empty); } catch { } };
                                return new DynamicMetaObject(Expression.Constant(delDelete), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            if (string.Equals(name, "clear", StringComparison.OrdinalIgnoreCase))
                            {
                                Action delClear = () => { try { self.clear(); } catch { } };
                                return new DynamicMetaObject(Expression.Constant(delClear), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            if (string.Equals(name, "sort", StringComparison.OrdinalIgnoreCase))
                            {
                                Action delSort = () => { try { self.sort(); } catch { } };
                                return new DynamicMetaObject(Expression.Constant(delSort), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            if (string.Equals(name, "has", StringComparison.OrdinalIgnoreCase))
                            {
                                Func<object, object?> delHas = (key) => { try { return self.has(key?.ToString() ?? string.Empty); } catch { return false; } };
                                return new DynamicMetaObject(Expression.Constant(delHas), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            if (string.Equals(name, "size", StringComparison.OrdinalIgnoreCase))
                            {
                                return new DynamicMetaObject(Expression.Constant(self.size, typeof(double)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                            }
                            if (string.Equals(name, "getAll", StringComparison.OrdinalIgnoreCase))
                            {
                                Func<object, object?> delGetAll = (key) => { try { return self.getAll(key?.ToString() ?? string.Empty); } catch { return null; } };
                                return new DynamicMetaObject(Expression.Constant(delGetAll), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                            }

                        }
                        break;
                    case CHtmlTextRectangle textRectangle:
                        {
                            var self = textRectangle;
                            var targetExpression = Expression.Convert(this.Expression, this.LimitType);
                            switch (binder.Name)
                            {
                                case "width":
                                    {
                                        var propExpr = Expression.Property(targetExpression, nameof(CHtmlTextRectangle.width)); // または "Width"
                                        return new DynamicMetaObject(
                                            propExpr,
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                case "height":
                                    {
                                        var propExpr = Expression.Property(targetExpression, nameof(CHtmlTextRectangle.height));
                                        return new DynamicMetaObject(
                                            propExpr,
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                case "left":
                                    {
                                        var propExpr = Expression.Property(targetExpression, nameof(CHtmlTextRectangle.left));
                                        return new DynamicMetaObject(
                                            propExpr,
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }
                                case "top":
                                    {
                                        var propExpr = Expression.Property(targetExpression, nameof(CHtmlTextRectangle.top));
                                        return new DynamicMetaObject(
                                            propExpr,
                                            BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                        );
                                    }

                            }
                        }
                        break;

                        
                    case CHtmlWindowEvent windowEvent:
                        {
                            var self = windowEvent;
                            var name = binder.Name;
                            switch (name)
                            {
                                case "preventDefault":
                                    return new DynamicMetaObject(Expression.Constant((Action)windowEvent.preventDefault), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); break;
                                case "stopPropagation":
                                    return new DynamicMetaObject(Expression.Constant((Action)windowEvent.stopPropagation), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); break;
                                case "code":
                                    return new DynamicMetaObject(Expression.Constant(windowEvent.code, typeof(string)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); break;
                                case "keyCode":
                                    var _keyCode = self.keyCode;
                                    return new DynamicMetaObject(Expression.Constant(_keyCode, typeof(int)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); break;
                                case "altKey":
                                    return new DynamicMetaObject(Expression.Constant(windowEvent.altKey, typeof(bool)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); break;
                                case "ctrlKey":
                                    return new DynamicMetaObject(Expression.Constant(windowEvent.ctrlKey, typeof(bool)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); break;
                                case "shiftKey":
                                    return new DynamicMetaObject(Expression.Constant(windowEvent.shiftKey, typeof(bool)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)); break;
                                case "offsetX":

                                    var dynOffsetX = self.offsetX;
                                    return new DynamicMetaObject(Expression.Constant(dynOffsetX, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                                case "offsetY":
                                    var dynOffsetY = self.offsetY;
                                    return new DynamicMetaObject(Expression.Constant(dynOffsetY, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "clientX":
                                    var dynClientX = self.clientX;
                                    return new DynamicMetaObject(Expression.Constant(dynClientX, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "clientY":
                                    var dynClientY = self.clientY;
                                    return new DynamicMetaObject(Expression.Constant(dynClientY, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "button":
                                    var dynButton = self.button;
                                    return new DynamicMetaObject(Expression.Constant(dynButton, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "key":
                                case "Key":
                                    var dynKey = self.key;
                                    return new DynamicMetaObject(Expression.Constant(dynKey, typeof(string)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                                case "lengthComputable":
                                    var dynlengthComputable = self.lengthComputable;
                                    return new DynamicMetaObject(Expression.Constant(dynlengthComputable, typeof(bool)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "percentage":
                                    var dynPercentage = self.percentage;
                                    return new DynamicMetaObject(Expression.Constant(dynPercentage, typeof(double)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "loaded":
                                    var dynLoaded = self.percentage;
                                    return new DynamicMetaObject(Expression.Constant(dynLoaded, typeof(double)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                        }
                        break;
                    case CHtmlCanvas2DImageData imageData:
                        {
                            var self = imageData;
                            var name = binder.Name;
                            switch (name)
                            {
                                case "data":
                                    return new DynamicMetaObject(Expression.Constant(self.data, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "width":
                                    return new DynamicMetaObject(Expression.Constant(self.width, typeof(int)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "height":
                                    return new DynamicMetaObject(Expression.Constant(self.height, typeof(int)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));

                            }
                        }
                        break;
                    case CHtmlNativeArray nativeArray:
                        {
                            var self = nativeArray;
                            var name = binder.Name;
                        }
                        break;
                    case CHtmlClearScriptCanvasContextHostProxy proxyContext:
                        {
                            
                            var name = binder.Name;
                            switch (name)
                            {
                                case "moveTo":
                                    return new DynamicMetaObject(Expression.Constant((Action<double, double>)proxyContext.moveTo), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "lineTo":
                                    return new DynamicMetaObject(Expression.Constant((Action<double, double>)proxyContext.lineTo), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "stroke":
                                    return new DynamicMetaObject(Expression.Constant((Action)proxyContext.stroke), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "fill":
                                    return new DynamicMetaObject(Expression.Constant((Action)proxyContext.fill), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "beginPath":
                                    return new DynamicMetaObject(Expression.Constant((Action)proxyContext.beginPath), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "closePath":
                                    return new DynamicMetaObject(Expression.Constant((Action)proxyContext.closePath), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "clearRect":
                                    return new DynamicMetaObject(Expression.Constant((Action<double, double, double, double>)proxyContext.clearRect), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "fillRect":
                                    return new DynamicMetaObject(Expression.Constant((Action<double, double, double, double>)proxyContext.fillRect), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "strokeRect":
                                    return new DynamicMetaObject(Expression.Constant((Action<object, object, object, object>)proxyContext.strokeRect), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "translate":
                                    return new DynamicMetaObject(Expression.Constant((Action<double, double>)proxyContext.translate), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "rotate":
                                    return new DynamicMetaObject(Expression.Constant((Action<double>)proxyContext.rotate), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "save":
                                    return new DynamicMetaObject(Expression.Constant((Action)proxyContext.save), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "restore":
                                    return new DynamicMetaObject(Expression.Constant((Action)proxyContext.restore), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "arc":
                                    return new DynamicMetaObject(Expression.Constant((Action<object, object, object, object, object, object>)proxyContext.arc), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "createLinearGradient":
                                    return new DynamicMetaObject(Expression.Constant((Func<object, object, object, object, object, object, object?>)proxyContext.createLinearGradient), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                case "createRadialGradient":
                                    return new DynamicMetaObject(Expression.Constant((Func<object, object, object, object, object, object, object?>)proxyContext.createRadialGradient), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }
                            
                            Func<object[], object> invoker = (object[] a) => proxyContext.Invoke(name, a);
                            return new DynamicMetaObject(Expression.Constant(invoker), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                    case CHtmlConsole console:
                        {
                            // Allow ClearScript to bind to CLR methods directly.
                            return base.BindGetMember(binder);
                        }
                    case CHtmlMessageChannel messageChannel:
                        {
                            var self = messageChannel;
                            var name = binder.Name;


                            switch (binder.Name)
                            {
                                case "port1":
                                    return new DynamicMetaObject(
                                        Expression.Constant(self.___getPropertyByName("port1"), typeof(IDynamicMetaObjectProvider)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                        self.___getPropertyByName("port1")
                                    );
                                case "port2":
                                    return new DynamicMetaObject(
                                        Expression.Constant(self.___getPropertyByName("port2"), typeof(IDynamicMetaObjectProvider)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType),
                                        self.___getPropertyByName("port2")
                                    );
                            }
                            // Allow ClearScript to bind to CLR methods directly.
                            return base.BindGetMember(binder);
                        }
                    case CHtmlMessagePort messagePort:
                        {
                            switch (binder.Name)
                            {
                                case "onmessage":
                                    break;
                                case "postMessage":
                                    break;
                                case "start":
                                    break;
                                case "close":
                                    break;
                            }

                            return base.BindGetMember(binder);
                        }


                
                    case ICHtmlCSSStyleDeclaration iCSssSyleDeclaration:
                        {
                            var self = iCSssSyleDeclaration;

                            // Provide toString as callable function
                            if (string.Equals(binder.Name, "toString", StringComparison.OrdinalIgnoreCase))
                            {
                                Func<string> delToString = () => { try { return self.ToString() ?? "[object CSSStyleDeclaration]"; } catch { return "[object CSSStyleDeclaration]"; } };
                                return new DynamicMetaObject(Expression.Constant(delToString), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }

                            // Expose getPropertyValue(name) as a delegate
                            if (string.Equals(binder.Name, "getPropertyValue", StringComparison.OrdinalIgnoreCase))
                            {
                                Func<object, object> delGetPropertyValue = (object name) =>
                                {
                                    try { return (object)(self.getPropertyValue(name?.ToString() ?? string.Empty) ?? string.Empty); } catch { return string.Empty; }
                                };
                                return new DynamicMetaObject(Expression.Constant(delGetPropertyValue), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }

                            // Expose setProperty(name, value) as a delegate
                            if (string.Equals(binder.Name, "setProperty", StringComparison.OrdinalIgnoreCase))
                            {
                                Action<object, object> delSetProperty = (object name, object value) =>
                                {
                                    try { self.setProperty(name?.ToString() ?? string.Empty, value?.ToString()); } catch { }
                                };
                                return new DynamicMetaObject(Expression.Constant(delSetProperty), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }

                            // Expose removeProperty(name) as a delegate
                            if (string.Equals(binder.Name, "removeProperty", StringComparison.OrdinalIgnoreCase))
                            {
                                Action<object> delRemoveProperty = (object name) =>
                                {
                                    try { self.removeProperty(name?.ToString() ?? string.Empty); } catch { }
                                };
                                return new DynamicMetaObject(Expression.Constant(delRemoveProperty, typeof(Action<object>)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                            }

                            // For any other property name, map to getPropertyValue(binder.Name)
                            try
                            {
                                var value = self.getPropertyValue(binder.Name) ?? string.Empty;
                                return new DynamicMetaObject(
                                    Expression.Constant(value, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                            catch
                            {
                                return new DynamicMetaObject(
                                    Expression.Constant(string.Empty, typeof(object)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                        }
                }
            }
            catch (Exception ex)
            {
                try
                {
                    // Always log binder and target type to locate ambiguous member, regardless of log level
                    commonLog.LogEntry("BindGetMember exception. Binder={0}, TargetType={1}, Message={2}", binder?.Name ?? "(null)", this.Value?.GetType().FullName ?? "(null)", ex.Message);
                }
                catch { }
                try
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("BindGetMember error: {0}\nBinder: {1}\nTargetValueType: {2}\nStack:\n{3}", ex.Message, binder?.Name ?? "(null)", this.Value?.GetType().FullName ?? "(null)", ex.ToString());
                    }
                }
                catch { }
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"TODO BindGetMember : {binder?.Name} on {this.Value} ({this.Value?.GetType().FullName ?? "(null)"})");
            }

            return new DynamicMetaObject(Expression.Constant(null, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
        }
        public void Add(string key, object value)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"{this}.Add is called with key {key} and value {value}");
            }
        }
        public override DynamicMetaObject BindConvert(ConvertBinder binder)
        {
            if (binder.Type == typeof(string))
            {
                var self = this.Value;
                var toStringMethod = self.GetType().GetMethod("ToString", Type.EmptyTypes);
                var callToString = Expression.Call(Expression.Constant(self), toStringMethod);
                return new DynamicMetaObject(callToString, BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
            }
            return base.BindConvert(binder);
        }

        public override DynamicMetaObject BindSetIndex(SetIndexBinder binder, DynamicMetaObject[] indexes, DynamicMetaObject value)
        {
            List<object> lindexList = new List<object>();
            if (indexes != null && indexes.Length > 0)
            {
                foreach (var index in indexes)
                {
                    lindexList.Add(index?.Value ?? null);
                }
            }

            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"BindSetMember is called with value {binder.ToString()} : {value} {string.Join(", ", lindexList)}   ");
            }
            return base.BindSetIndex(binder, indexes, value);
        }


        public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"BindSetMember is called with value {binder.Name.ToString()} : {value}");
            }

            // Conservative extraction: handle DynamicMetaObject specially then try UnwrapValue for common wrappers.
            object? actual = null;
            try
            {
                if (value is DynamicMetaObject dmoParam)
                {
                    actual = UnwrapValue(dmoParam.Value) ?? dmoParam.Value;
                }
                else
                {
                    actual = UnwrapValue(value?.Value) ?? UnwrapValue(value) ?? value?.Value;
                }
            }
            catch
            {
                // fallback to best-effort raw value
                try { actual = value?.Value; } catch { actual = null; }
            }

            // If target is core DOM types, avoid CLR property reflection entirely (prevents AmbiguousMatch for method names)
            bool _isTypeSwitchFound = false;

            try
            {
                switch (this.Value)
                {


                    case CHtmlElement el:
                        _isTypeSwitchFound = true;
                        try
                        {
                            // Preserve ClearScript/V8 script objects so they remain callable from script.

                            el.___setPropertyByName(binder.Name, actual);

                        }
                        catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry($"Element {el}.___setPropertyByName error: {0}", ex.Message); }
                        break;
                    case CHtmlDocument doc:

                        _isTypeSwitchFound = true;


                        try
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                            {
                                commonLog.LogEntry($"Document {doc}.BindSetMemnber called with {binder.Name} = {actual}");
                            }
                            doc.___setPropertyByName(binder.Name, actual);
                        }
                        catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry($"Document {doc}.BindSetMember error: {0}", ex.Message); }
                        break;
                    case CHtmlDomTokenList dom:
                        _isTypeSwitchFound = true;
                        try { dom.SetDynamicMember(binder.Name, UnwrapValue(actual) ?? actual); } catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("DomTokenList.SetDynamicMember error: {0}", ex.Message); }
                        break;
                    case CHtmlMultiversalWindow w:
                        _isTypeSwitchFound = true;
                        try {
                            // For V8 script objects (functions), do NOT unwrap - preserve callable nature
                            var valToSet = actual;
                            if (valToSet != null)
                            {
                                var valTypeName = valToSet.GetType().FullName ?? string.Empty;
                                // If it's a V8 script object, use it directly without unwrapping
                                if (valTypeName.Contains("ClearScript") || valTypeName.Contains("ScriptItem") || valTypeName.Contains("ScriptObject"))
                                {
                                    w.SetDynamicMember(binder.Name, valToSet);
                                }
                                else
                                {
                                    w.SetDynamicMember(binder.Name, UnwrapValue(valToSet) ?? valToSet);
                                }
                            }
                            else
                            {
                                w.SetDynamicMember(binder.Name, valToSet);
                            }
                        } catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("Window.SetDynamicMember error: {0}", ex.Message); }
                        break;
                    case CHtmlCSSStyleSheet _sheet:
                        _isTypeSwitchFound = true;
                        try { _sheet.SetDynamicMember(binder.Name, UnwrapValue(actual) ?? actual); } catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("CSS.SetDynamicMember error: {0}", ex.Message); }
                        break;
                }
            }
            catch { }
            var fb = actual ?? value?.Value;
            if (_isTypeSwitchFound)
            {
                return new DynamicMetaObject(Expression.Constant(fb, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
            }


            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"BindSetMember: target type = {binder.Name}, {this.Value} {this.Value?.GetType().FullName ?? "(null)"} isTypeSwitchFound{{_isTypeSwitchFound");
            }
            // If target has a CLR property matching binder.Name, prefer setting it via reflection to avoid dynamic wrapper issues.
            try
            {
                var target = this.Value;
                if (target != null)
                {
                    var t = target.GetType();
                    var prop = GetPropertyIgnoreCaseSafe(t, binder.Name);
                    if (prop != null && prop.CanWrite)
                    {
                        try
                        {
                            object? toAssign = actual;
                            if (toAssign != null && !prop.PropertyType.IsAssignableFrom(toAssign.GetType()))
                            {
                                try { toAssign = Convert.ChangeType(toAssign, prop.PropertyType); } catch { /* leave as-is */ }
                            }
                            prop.SetValue(target, toAssign);
                            var assignedFallback = toAssign ?? value?.Value;
                            return new DynamicMetaObject(Expression.Constant(assignedFallback, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                        }
                        catch (Exception ex)
                        {
                            try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5) commonLog.LogEntry("BindSetMember: failed to set CLR property {0} on {1}: {2}", binder.Name, t.FullName, ex.Message); } catch { }
                        }
                    }
                }
            }
            catch { }

            try
            {
                switch (this.Value)
                {
                    case CHtmlInputElement input:
                        try
                        {
                            if (actual != null)
                            {
                                var typeName = actual.GetType().FullName ?? string.Empty;
                                if (typeName.Contains("ClearScript") || typeName.Contains("ScriptItem") || typeName.Contains("ScriptObject") || typeName.Contains("V8"))
                                {
                                    input.SetDynamicMember(binder.Name, actual);
                                }
                                else
                                {
                                    input.SetDynamicMember(binder.Name, UnwrapValue(actual) ?? actual);
                                }
                            }
                            else
                            {
                                input.SetDynamicMember(binder.Name, actual);
                            }
                        }
                        catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("Input.SetDynamicMember: {0}", ex.Message); }
                        break;
                    case CHtmlElement el:
                        try
                        {
                            if (actual != null)
                            {
                                var name = binder.Name; // "onload" など
                                var isEventHandler = name.StartsWith("on", StringComparison.OrdinalIgnoreCase);

                                if (isEventHandler)
                                {
                                    // イベントは絶対に Unwrap しない
                                    el.SetDynamicMember(name, actual);
                                    // 必要なら内部で addEventListener 相当にも登録
                                    // el.___addEventListenerInner(name.Substring(2), actual, false);
                                }
                                else
                                {
                                    var typeName = actual.GetType().FullName ?? "";
                                    if (typeName.Contains("ClearScript") || typeName.Contains("ScriptItem") ||
                                        typeName.Contains("ScriptObject") || typeName.Contains("V8"))
                                    {
                                        el.SetDynamicMember(name, actual);
                                    }
                                    else
                                    {
                                        el.SetDynamicMember(name, UnwrapValue(actual) ?? actual);
                                    }
                                }
                            }
                            else
                            {
                                el.SetDynamicMember(binder.Name, actual);
                            }
                        }
                        catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("Element.SetDynamicMember: {0}", ex.Message); }
                        break;
                    case CHtmlDomTokenList dom:
                        try { dom.SetDynamicMember(binder.Name, UnwrapValue(actual) ?? actual); } catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("DomTokenList.SetDynamicMember: {0}", ex.Message); }
                        break;
                    case CHtmlDocument doc:
                        try { doc.SetDynamicMember(binder.Name, UnwrapValue(actual) ?? actual); } catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("Document.SetDynamicMember: {0}", ex.Message); }
                        break;
                    case CHtmlMultiversalWindow w:
                        try {
                            // For V8 script objects (functions), do NOT unwrap - preserve callable nature
                            var valToSet = actual;
                            if (valToSet != null)
                            {
                                var valTypeName = valToSet.GetType().FullName ?? string.Empty;
                                // If it's a V8 script object, use it directly without unwrapping
                                if (valTypeName.Contains("ClearScript") || valTypeName.Contains("ScriptItem") || valTypeName.Contains("ScriptObject"))
                                {
                                    w.SetDynamicMember(binder.Name, valToSet);
                                }
                                else
                                {
                                    w.SetDynamicMember(binder.Name, UnwrapValue(valToSet) ?? valToSet);
                                }
                            }
                            else
                            {
                                w.SetDynamicMember(binder.Name, valToSet);
                            }
                        } catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("Window.SetDynamicMember: {0}", ex.Message); }
                        break;
                    case CHtmlCanvasContext2D ctx:
                        try
                        {
                            // ensure we do not pass DynamicMetaObject wrappers into the target API
                            var clean = UnwrapValue(actual) ?? actual;
                            ctx.___setPropertyByName(binder.Name, clean);
                        }
                        catch (Exception ex)
                        {
                            if (commonLog.LoggingEnabled) commonLog.LogEntry("Canvas.___setPropertyByName: {0}", ex.Message);
                        }
                        break;
                    case CHtmlCSSStyleSheet sheet:
                        try { sheet.SetDynamicMember(binder.Name, UnwrapValue(actual) ?? actual); } catch (Exception ex) { if (commonLog.LoggingEnabled) commonLog.LogEntry("CSS.SetDynamicMember: {0}", ex.Message); }
                        break;
                    case CHtmlXMLHttpRequest xhr:
                        var restrictions =
          BindingRestrictions.GetTypeRestriction(
              this.Expression,
              this.LimitType);

                        switch (binder.Name)
                        {
                            case "open":
                                {
                                    Func<object, object, object, object> open =
                                        (method, url, async) =>
                                        {
                                            xhr.open(
                                                UnwrapValue(method) ?? method,
                                                UnwrapValue(url) ?? url,
                                                UnwrapValue(async) ?? async);

                                            return null!;
                                        };

                                    return new DynamicMetaObject(
                                        Expression.Constant(open),
                                        restrictions);
                                }

                            case "send":
                                {
                                    // 引数なし、または undefined/null 相当を許容する
                                    Func<object?[], object?> send = sendArgs =>
                                    {
                                        object?[] actualArgs = sendArgs ?? Array.Empty<object?>();

                                        if (actualArgs.Length == 0)
                                        {
                                            xhr.send();
                                        }
                                        else
                                        {
                                            xhr.send(actualArgs[0]);
                                        }

                                        return null;
                                    };

                                    return new DynamicMetaObject(
                                        Expression.Constant(
                                            send,
                                            typeof(Func<object?[], object?>)),
                                        restrictions);
                                }

                            case "setRequestHeader":
                                {
                                    Func<object, object, object> setRequestHeader =
                                        (name, value) =>
                                        {
                                            string headerName =
                                                UnwrapValue(name)?.ToString() ?? string.Empty;

                                            object headerValue =
                                                UnwrapValue(value) ?? value;

                                            xhr.setRequestHeader(
                                                headerName,
                                                headerValue);

                                            return null!;
                                        };

                                    return new DynamicMetaObject(
                                        Expression.Constant(
                                            setRequestHeader,
                                            typeof(Func<object, object, object>)),
                                        restrictions);
                                }

                            case "abort":
                                {
                                    Action abort = () =>
                                    {
                                        xhr.abort();
                                    };

                                    return new DynamicMetaObject(
                                        Expression.Constant(abort),
                                        restrictions);
                                }

                            case "getAllResponseHeaders":
                                {
                                    Func<object> getAllResponseHeaders =
                                        () => xhr.getAllResponseHeaders();

                                    return new DynamicMetaObject(
                                        Expression.Constant(getAllResponseHeaders),
                                        restrictions);
                                }

                            case "getResponseHeader":
                                {
                                    Func<object, object> getResponseHeader =
                                        name =>
                                        {
                                            var headerName = UnwrapValue(name) ?? name;
                                            return xhr.getResponseHeader(headerName);
                                        };

                                    return new DynamicMetaObject(
                                        Expression.Constant(getResponseHeader),
                                        restrictions);
                                }

                            case "addEventListener":
                                {
                                    Func<object, object, object, object> addEventListener =
                                        (name, handler, options) =>
                                        {
                                            xhr.addEventListener(
                                                UnwrapValue(name) ?? name,
                                                UnwrapValue(handler) ?? handler,
                                                UnwrapValue(options) ?? options);

                                            return null!;
                                        };

                                    return new DynamicMetaObject(
                                        Expression.Constant(addEventListener),
                                        restrictions);
                                }
                                break;
                        }
                        break;
                    default:
                        // If target exposes a SetDynamicMember via reflection, try ca
                        // {
                        // lling it with unwrapped value
                        if (commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                        {
                            commonLog.LogEntry($"TODO :SetBinIndex {binder.Name}");
                        }
                        try
                        {
                            var setMethod = GetMethodIgnoreAmbiguous(this.Value?.GetType(), "SetDynamicMember", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, 2);
                            if (setMethod != null && this.Value != null)
                            {
                                try { setMethod.Invoke(this.Value, new object[] { binder.Name, UnwrapValue(actual) ?? actual }); }
                                catch { }
                            }
                        }
                        catch { }

                        break;
                }
            }
            catch (Exception ex)
            {
                try
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        var valType = value?.Value?.GetType()?.FullName ?? "(null)";
                        commonLog.LogEntry("BindSetMember handler exception: {0}\nBinder: {1}\nValueType: {2}\nTargetValueType: {3}\nStack:\n{4}",
                            ex.Message,
                            binder?.Name ?? "(null)",
                            valType,
                            this.Value?.GetType().FullName ?? "(null)",
                            ex.ToString());
                    }
                }
                catch { }
            }

            var fallback = actual ?? value?.Value;
           return new DynamicMetaObject(Expression.Constant(fallback, typeof(object)), BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
        }

        public override DynamicMetaObject BindGetIndex(GetIndexBinder binder, DynamicMetaObject[] indexes)
        {

            List<int> indexArrayCol = new List<int>();
            int? intIndex = null;
            int indexesCount = -1;
            string strIndex = string.Empty;
            string? binderName = null;

            var stringBiulderBindGetIndexArgs = new StringBuilder();
                if (indexes != null)
                {
                    int len = indexes.Length;
                    indexesCount++;
                    for (int i = 0; i < len; i++)
                    {
                        var val = indexes[i];


                        var actualVal = val?.Value;
                        stringBiulderBindGetIndexArgs.Append(actualVal?.ToString() ?? "(null)");


                        if (i < len - 1)
                        {
                            stringBiulderBindGetIndexArgs.Append(", ");
                        }
                    }
                }
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {

                    commonLog.LogEntry($"BindGetIndex: target type = {this.Value},  Indexes: {stringBiulderBindGetIndexArgs.ToString()} {this.Value?.GetType().FullName ?? "(null)"}");
                }
            


        
    
    

            if (indexes != null)
            {
                indexesCount = 0; // Reset indexCount
                
                foreach (var idx in indexes)
                {
                    indexesCount++;
                    try
                    {
                        var expr = idx?.Expression;
                        var nodeType = expr?.NodeType.ToString() ?? "(null)";
                        var exprType = expr?.Type?.FullName ?? "(null)";
                        var limitType = idx?.LimitType?.FullName ?? "(null)";
                        commonLog.LogEntry($"BindGetIndex DEBUG: idx.Value='{idx?.Value?.ToString() ?? "(null)"}', Expression.NodeType={nodeType}, Expression.Type={exprType}, LimitType={limitType}");
                    }
                    catch { }
                    object? rawValue = null;
                    string valString = "(null)";
                    string typeName = "(null)";
                    try
                    {
                        
                        if (idx?.Value != null)
                        {
                            rawValue = UnwrapValue(idx.Value) ?? idx.Value;
                        }

                        
                        if (rawValue == null && idx?.Expression != null)
                        {
                            var expr = idx.Expression;
                            switch (expr)
                            {
                                case System.Linq.Expressions.ConstantExpression ce:
                                    rawValue = ce.Value;
                                    break;
                                case System.Linq.Expressions.UnaryExpression ue when ue.Operand is System.Linq.Expressions.ConstantExpression oce:
                                    rawValue = oce.Value;
                                    break;
                                default:

                                    break;
                            }
                        }

                        valString = (idx?.Value?.ToString()) ?? (rawValue?.ToString()) ?? "(null)";
                        typeName = rawValue?.GetType().FullName ?? idx?.Value?.GetType().FullName ?? "(null)";

                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 6)
                        {
                            commonLog.LogEntry($"BindGetIndex: idx.Value='{idx?.Value?.ToString() ?? "(null)"}', extractedRaw='{valString}', rawType='{typeName}', Expression='{idx?.Expression?.NodeType.ToString() ?? "(null)"}'");
                        }

                        if (rawValue == null)
                        {
                        
                            continue;
                        }

                        
                        int indexValue;
                        switch (rawValue)
                        {
                            case int i:
                                indexValue = i;
                                break;
                            case long l:
                                indexValue = Convert.ToInt32(l);
                                break;
                            case short s:
                                indexValue = s;
                                break;
                            case byte b:
                                indexValue = b;
                                break;
                            case double d:
                                indexValue = Convert.ToInt32(d);
                                break;
                            case float f:
                                indexValue = Convert.ToInt32(f);
                                break;
                            case decimal dec:
                                indexValue = Convert.ToInt32(dec);
                                break;
                            case string sRaw when int.TryParse(sRaw, out var pi):
                                indexValue = pi;
                                break;
                            default:
                                indexValue = Convert.ToInt32(rawValue);
                                break;
                        }

                        indexArrayCol.Add(indexValue);
 
                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 6)
                        {
                            commonLog.LogEntry($"BindGetIndex: failed to extract/convert index (idx.Value='{idx?.Value}', expr='{idx?.Expression}'): {ex.Message}");
                        }
                      
                        continue;
                    }

                }
                try
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3)
                    {
                        commonLog.LogEntry($"HERE BindGetIndex: (Type='{this.Value.ToString()}', indexCount: {indexesCount} strinbBuilderBindGetIndexArgs: {stringBiulderBindGetIndexArgs.ToString()})");
                    }
                }
                catch { }
                try
                {
                    // Handle specific known targets
                    switch (this.Value)
                    {
                        case CHtmlWindowEvent winEvent:
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                {
                                    commonLog.LogEntry(
                                        "CHtmlWindowEvent indexer access with BindGetIndex intIndex={0}, strIndex='{1}'",
                                        intIndex.HasValue ? intIndex.Value.ToString() : "(null)",
                                        strIndex ?? "(null)"
                                    );
                                }

                                // If you need to return or handle something here, do it before the break.
                                break;
                            }
                        case CHtmlNavigator navigator:
                            {
                                return null;
                                break;
                            }
                        case CHtmlXMLHttpRequest xhr:
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                {
                                    commonLog.LogEntry("CHtmlXMLHttpRequest indexer access with BindGetIndex intIndex={0}, strIndex='{1}'",
                                        intIndex.HasValue ? intIndex.Value.ToString() : "(null)", strIndex ?? "(null)");
                                }
                                // 1. Restriction（制約）の生成
                                var restrictions = BindingRestrictions
                                    .GetTypeRestriction(this.Expression, this.LimitType);
                                if (indexes.Length > 0 && indexes[0] != null)
                                {
                                    restrictions = restrictions.Merge(
                                        BindingRestrictions.GetTypeRestriction(indexes[0].Expression, indexes[0].LimitType)
                                    );
                                }
                                // 2. 引数（indexes[0]）の Expression を評価用に準備
                                Expression indexArgExpr = indexes[0].Expression;
                                // もし indexArgExpr が object 型等の場合は string に変換
                                if (indexArgExpr.Type != typeof(string))
                                {
                                    indexArgExpr = Expression.Call(
                                        indexArgExpr,
                                        typeof(object).GetMethod(nameof(object.ToString))
                                    );
                                }
                                // 3. CHtmlXMLHttpRequest の ___getPropertyByName(string) を動的呼び出しする AST 構築
                                var targetExpr = Expression.Convert(this.Expression, typeof(CHtmlXMLHttpRequest));
                                var methodCall = Expression.Call(targetExpr, typeof(CHtmlXMLHttpRequest).GetMethod("___getPropertyByName"), indexArgExpr);
                                // 4. 定数 (Undefined) ではなく MethodCall Expression を返却する
                                return new DynamicMetaObject(
                                    Expression.Convert(methodCall, typeof(object)),
                                    restrictions
                                );
                            }


                        case CHtmlDocument cHtmlDocument:
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                {
                                    commonLog.LogEntry("CHtmlDocument indexer access with BindGetIndex intIndex={0}, strIndex='{1}'",
                                        intIndex.HasValue ? intIndex.Value.ToString() : "(null)", strIndex ?? "(null)");
                                }

                                // 1. Restriction（制約）の生成
                                var restrictions = BindingRestrictions
                                    .GetTypeRestriction(this.Expression, this.LimitType);

                                if (indexes.Length > 0 && indexes[0] != null)
                                {
                                    restrictions = restrictions.Merge(
                                        BindingRestrictions.GetTypeRestriction(indexes[0].Expression, indexes[0].LimitType)
                                    );
                                }

                                // 2. 引数（indexes[0]）の Expression を評価用に準備
                                // (indexes[0].Value が null であっても Expression をそのまま利用する)
                                Expression indexArgExpr = indexes[0].Expression;

                                // もし indexArgExpr が object 型等の場合は string に変換
                                if (indexArgExpr.Type != typeof(string))
                                {
                                    indexArgExpr = Expression.Call(
                                        indexArgExpr,
                                        typeof(object).GetMethod(nameof(object.ToString))
                                    );
                                }

                                // 3. CHtmlDocument の GetExpandoProperty(string) または ___getPropertyByName(string) を動的呼び出しする AST 構築
                                var targetExpr = Expression.Convert(this.Expression, typeof(CHtmlDocument));

                                // メソッド情報の取得 (GetExpandoProperty が無ければ ___getPropertyByName を使用)
                                var getMethod = typeof(CHtmlDocument).GetMethod("GetExpandoProperty")
                                             ?? typeof(CHtmlDocument).GetMethod("___getPropertyByName");

                                var methodCall = Expression.Call(targetExpr, getMethod, indexArgExpr);

                                // 4. 定数 (Undefined) ではなく MethodCall Expression を返却する
                                return new DynamicMetaObject(
                                    Expression.Convert(methodCall, typeof(object)),
                                    restrictions
                                );
                            }
                            break;
                        case CHtmlCSSStyleSheet cssSheet:
                            {
                                if (!string.IsNullOrEmpty(strIndex))
                                {
                                    var result = cssSheet.getPropertyValue(strIndex);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result ?? string.Empty, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                break;
                            }
                        case CHtmlElement elem:
                            {
                                if (indexArrayCol.Count > 0)
                                {
                                    var result = elem.___getPropertyByIndex(indexArrayCol[0]);
                                    return new DynamicMetaObject(
                                    Expression.Constant(result ?? string.Empty, typeof(object)),
                                   BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
    );

                                }
                                break;
                            }

                        case CHtmlMessageChannel messageChannel:
                            {
                                if (!string.IsNullOrEmpty(strIndex))
                                {
                                    var result = messageChannel.___getPropertyByIndex(indexArrayCol[0]);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result ?? string.Empty, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                break;
                            }
                        case CHtmlCollection collection:
                            {
                                if (intIndex.HasValue)
                                {
                                    var result = collection[intIndex.Value];
                                    return new DynamicMetaObject(
                                        Expression.Constant(result, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                }

                                if (!string.IsNullOrEmpty(strIndex))
                                {
                                    try
                                    {
                                        var mi = GetMethodIgnoreAmbiguous(collection.GetType(), "get_Item", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, 1);
                                        if (mi != null)
                                        {
                                            var res = mi.Invoke(collection, new object[] { strIndex });
                                            return new DynamicMetaObject(
                                                Expression.Constant(res, typeof(object)),
                                                BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                            );
                                        }
                                    }
                                    catch { }
                                }

                                
                                if (indexes != null && indexes.Length > 0 && indexes[0]?.Expression != null)
                                {
                                    try
                                    {
                                        var helper = typeof(CHtmlClearScriptDynamicMetaObject<T>).GetMethod(nameof(SafeGetCollectionItem), BindingFlags.Static | BindingFlags.NonPublic);
                                        if (helper != null)
                                        {
                                            var collExpr = Expression.Constant(collection, typeof(CHtmlCollection));
                                            var idxObjExpr = Expression.Convert(indexes[0].Expression, typeof(object));
                                            var callExpr = Expression.Call(helper, collExpr, idxObjExpr);
                                            var finalExpr = Expression.Convert(callExpr, typeof(object));
                                            return new DynamicMetaObject(finalExpr, BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType));
                                        }
                                    }
                                    catch { }
                                }

                                return base.BindGetIndex(binder, indexes);
                            }
                        case CHtmlURLSearchParams urlParams:
                            {
                                int pos = -1;
                                pos = (int)commonData.GetDoubleFromObject(strIndex);
                                if (!string.IsNullOrEmpty(strIndex))
                                {
                                    var result = urlParams.get(strIndex);
                                    return new DynamicMetaObject(
                                        Expression.Constant(result ?? string.Empty, typeof(object)),
                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                    );
                                }
                                break;
                            }
                        case CHtmlPerformance cperformance:
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                            {
                                commonLog.LogEntry($"TODO performance BindGetIndex {this.Value.GetType()}");
                            }
                            int pos = (int)commonData.GetDoubleFromObject(strIndex);
                            if (!string.IsNullOrEmpty(strIndex))
                            {
                                    //var result = cperformance.get(strIndex);
                                    var result = 0;
                                return new DynamicMetaObject(
                                    Expression.Constant(result , typeof(double)),
                                    BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                );
                            }
                            break;
                        }

                        default:
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                                {
                                    commonLog.LogEntry($"TODO BindGetIndex {this.Value.GetType()}");
                                }
                                // Fallback: try to invoke indexer via reflection on default members
                                var target = this.Value;
                                if (target != null)
                                {
                                    var t = target.GetType();
                                    var defaultMembers = t.GetDefaultMembers();
                                    foreach (var member in defaultMembers)
                                    {
                                        if (member is PropertyInfo pi)
                                        {
                                            var indexParams = pi.GetIndexParameters();
                                            if (indexParams.Length == indexes.Length)
                                            {
                                                try
                                                {
                                                    var args = new object[indexes.Length];
                                                    for (int i = 0; i < indexes.Length; i++)
                                                    {
                                                        args[i] = UnwrapValue(indexes[i].Value) ?? indexes[i].Value;
                                                    }
                                                    var result = pi.GetValue(target, args);
                                                    return new DynamicMetaObject(
                                                        Expression.Constant(result, typeof(object)),
                                                        BindingRestrictions.GetTypeRestriction(this.Expression, this.LimitType)
                                                    );
                                                }
                                                catch { /* swallow */ }
                                            }
                                        }
                                    }
                                }
                                break;
                            }

                    }
                }
                catch (Exception ex)
                {
                    try
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                        {
                            commonLog.LogEntry("BindGetIndex exception {0}", ex.ToString());
                        }
                    }
                    catch { }
                }
            }

            // 必ず有効な DynamicMetaObject を返す（base にフォールバック）
            return base.BindGetIndex(binder, indexes);
        }


        // Helper invoked by bound call sites to safely invoke methods on target via reflection without causing binding exceptions
        private static object? SafeInvoke(object target, string methodName, object[] args)
        {
            if (target == null || string.IsNullOrEmpty(methodName)) return null;
            try
            {
                var methods = target.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .Where(m => string.Equals(m.Name, methodName, StringComparison.OrdinalIgnoreCase)).ToArray();
                if (methods.Length == 0) return null;

                // Unwrap all args first
                var unwrapped = args?.Select(a => UnwrapValue(a) ?? a).ToArray() ?? System.Array.Empty<object?>();

                // try exact param count match with conversions
                foreach (var m in methods)
                {
                    var ps = m.GetParameters();
                    if (ps.Length != unwrapped.Length) continue;
                    var converted = new object?[ps.Length];
                    var ok = true;
                    for (int i = 0; i < ps.Length; i++)
                    {
                        try
                        {
                            var v = unwrapped[i];
                            object? cv;
                            if (v == null)
                            {
                                cv = ps[i].ParameterType.IsValueType ? Activator.CreateInstance(ps[i].ParameterType) : null;
                            }
                            else if (ps[i].ParameterType.IsInstanceOfType(v))
                            {
                                cv = v;
                            }
                            else
                            {
                                cv = Convert.ChangeType(v, ps[i].ParameterType);
                            }
                            converted[i] = cv;
                        }
                        catch { ok = false; break; }
                    }
                    if (!ok) continue;
                    return m.Invoke(target, converted);
                }

                // try object[] overload
                var arrayMethod = methods.FirstOrDefault(m => m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(object[]));
                if (arrayMethod != null)
                {
                    try { return arrayMethod.Invoke(target, new object[] { unwrapped }); } catch (TargetInvocationException tex) { throw tex; }
                }

                // fallback: first method, best-effort conversion
                var candidate = methods.First();
                var cparams = candidate.GetParameters();
                var cargs = new object[cparams.Length];
                for (int i = 0; i < cparams.Length; i++)
                {
                    if (i < unwrapped.Length)
                    {
                        try { cargs[i] = Convert.ChangeType(unwrapped[i], cparams[i].ParameterType); }
                        catch { cargs[i] = cparams[i].HasDefaultValue ? cparams[i].DefaultValue : (cparams[i].ParameterType.IsValueType ? Activator.CreateInstance(cparams[i].ParameterType) : null); }
                    }
                    else
                    {
                        cargs[i] = cparams[i].HasDefaultValue ? cparams[i].DefaultValue : (cparams[i].ParameterType.IsValueType ? Activator.CreateInstance(cparams[i].ParameterType) : null);
                    }
                }
                return candidate.Invoke(target, cargs);
            }
            catch (TargetInvocationException tex)
            {
                try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5) commonLog.LogEntry("SafeInvoke TargetInvocationException: {0}\nMethod: {1}\nTargetType: {2}", tex.InnerException?.ToString() ?? tex.ToString(), methodName, target?.GetType().FullName ?? "(null)"); } catch { }
                return null;
            }
            catch (Exception ex)
            {
                try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5) commonLog.LogEntry("SafeInvoke exception: {0}\nMethod: {1}\nTargetType: {2}", ex.ToString(), methodName, target?.GetType().FullName ?? "(null)"); } catch { }
                return null;
            }
        }


        private static object? SafeGetCollectionItem(CHtmlCollection collection, object? indexObj)
        {
            try
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 6)
                {
                    try { commonLog.LogEntry($"SafeGetCollectionItem: indexObj type={indexObj?.GetType().FullName ?? "(null)"} value={indexObj ?? "(null)"}"); } catch { }
                }
                if (collection == null) return null;
                if (indexObj == null) return null;

                
                if (indexObj is int ii) return collection.__GetByIndex(ii);

               
                if (indexObj is long l) return collection.__GetByIndex((int)l);
                if (indexObj is short s) return collection.__GetByIndex((int)s);
                if (indexObj is byte b) return collection.__GetByIndex((int)b);
                if (indexObj is double d) return collection.__GetByIndex(Convert.ToInt32(d));
                if (indexObj is float f) return collection.__GetByIndex(Convert.ToInt32(f));
                if (indexObj is decimal dec) return collection.__GetByIndex(Convert.ToInt32(dec));

                
                if (indexObj is string sRaw)
                {
                    if (int.TryParse(sRaw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var pi))
                    {
                        return collection.__GetByIndex(pi);
                    }
                   
                    try { return collection.item(sRaw); } catch { }
                    return null;
                }

                
                try
                {
                    var asInt = Convert.ToInt32(indexObj);
                    return collection.__GetByIndex(asInt);
                }
                catch
                {
                    try
                    {
                        var strIndex4 = indexObj.ToString();
                        if (!string.IsNullOrEmpty(strIndex4) && int.TryParse(strIndex4, out var pi2))
                            return collection.__GetByIndex(pi2);
                    }
                    catch { }
                }

                return null;
            }
            catch { return null; }
        }
        private bool TryGetIndex(DynamicMetaObject indexObj, out int? intIndex, out string? strIndex)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"enter TryGetIndex {indexObj} ");

            }
            intIndex = null;
            strIndex = null;

            try
            {
                var raw = UnwrapValue(indexObj?.Value) ?? indexObj?.Value;
                if (raw == null) return false;

                switch (raw)
                {
                    case int i:
                        intIndex = i;
                        return true;
                    case long l:
                        intIndex = (int)l;
                        return true;
                    case short s:
                        intIndex = s;
                        return true;
                    case double d:
                        intIndex = Convert.ToInt32(d);
                        return true;
                    case float f:
                        intIndex = Convert.ToInt32(f);
                        return true;
                    case decimal m:
                        intIndex = Convert.ToInt32(m);
                        return true;
                    case string sraw:
                        // "3" => index 3, "name" => named lookup
                        if (int.TryParse(sraw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var p))
                        {
                            intIndex = p;
                        }
                        else
                        {
                            strIndex = sraw;
                        }
                        return true;
                    default:
                        // best-effort: try Convert.ToInt32 on arbitrary object (handles boxed numbers)
                        try
                        {
                            intIndex = Convert.ToInt32(raw);
                            return true;
                        }
                        catch
                        {
                            // fallback to string key if ToString is meaningful
                            var s = raw.ToString();
                            if (!string.IsNullOrEmpty(s))
                            {
                                strIndex = s;
                                return true;
                            }
                        }
                        break;
                }
            }
            catch { /* swallow */ }

            return false;
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"enter TryGetIndex {indexObj} intIndex : {intIndex} strIndex : {strIndex}");

            }
            return false;
        }


        private bool TryResolveIndex(DynamicMetaObject indexObj, out int? intIndex, out string? strIndex)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"enter TryResolveIndex {indexObj} ");

            }
            intIndex = null;
            strIndex = null;

            try
            {
                var raw = UnwrapValue(indexObj?.Value) ?? indexObj?.Value;
                if (raw == null) return false;

                switch (raw)
                {
                    case int i:
                        intIndex = i;
                        return true;
                    case long l:
                        intIndex = (int)l;
                        return true;
                    case short s:
                        intIndex = s;
                        return true;
                    case double d:
                        intIndex = Convert.ToInt32(d);
                                    return true;
                    case float f:
                        intIndex = Convert.ToInt32(f);
                        return true;
                    case decimal m:
                        intIndex = Convert.ToInt32(m);
                        return true;
                    case string sraw:
                        // "3" => index 3, "name" => named lookup
                        if (int.TryParse(sraw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var p))
                        {
                            intIndex = p;
                        }
                        else
                        {
                            strIndex = sraw;
                        }
                        return true;
                    default:
                        // best-effort: try Convert.ToInt32 on arbitrary object (handles boxed numbers)
                        try
                        {
                            intIndex = Convert.ToInt32(raw);
                            return true;
                        }
                        catch
                        {
                            // fallback to string key if ToString is meaningful
                            var s = raw.ToString();
                            if (!string.IsNullOrEmpty(s))
                            {
                                strIndex = s;
                                return true;
                            }
                        }
                        break;
                }
            }
            catch { /* swallow */ }

            return false;
        }
        
    }
}