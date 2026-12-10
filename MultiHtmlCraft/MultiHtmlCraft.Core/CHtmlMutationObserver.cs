using Microsoft.ClearScript;
using MultiHtmlCraft.Interfaces;
using Newtonsoft.Json.Linq;
using NiL.JS;
using NiL.JS.Core;
using NiL.JS.Statements;
using NLog.Targets;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Xml.Linq;

namespace MultiHtmlCraft.Core
{




    public class CHtmlMutationObserver : ICommonObjectInterface , IDynamicMetaObjectProvider
    {
        internal static Dictionary<string, int> CHtmlMutationObserverMethodList = createCHtmlMutationObserverMethodList();

        internal static Dictionary<string, int> createCHtmlMutationObserverMethodList()
        {
            Dictionary<string, int> list = new Dictionary<string, int>();
            list["observe"] = 0;
            list["disconnect"] = 1;
            list["takeRecords"] = 2;
            return list;
        }
        // Compatibility fields (other DOM classes expose these; window.___createObject assigns them)

        public bool ___IsPrototype { get; set; }
        public WeakReference? ___ownerDocumentWeakReference { get; set; }
        public delegate void CHtmlMutationCallback(IReadOnlyList<CHtmlMutationObserverRecord> records, CHtmlMutationObserver observer);

        private readonly List<CHtmlMutationObserverRecord> _queue = new();
        private readonly object _queueLock = new();
  
        private readonly List<CHtmlMutationObserverRegistration> _registrations = new();

        private readonly CHtmlMutationCallback _callback; // internal delivery delegate
        private ScriptObject? _scriptCallback; // JS function passed from ClearScript

        private IMutilversalObjectType ___mulstiversalType = IMutilversalObjectType.MutationObserver;
        private readonly CHtmlMutationObserverMicrotaskScheduler _scheduler;
        private readonly List<CHtmlMutationObserverRecord> _pendingRecords = new();

        [ScriptUsage(ScriptAccess.None)]
        public CHtmlMutationObserver()
        {
            _callback = DeliverToScriptCallback;
        }

        public CHtmlMutationObserver(object _callback)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
            {
                commonLog.LogEntry("CHtmlMutationObserver instance created with :" + _callback);
            }
            if (_callback! != null)
            {
                _scriptCallback = (ScriptObject?)_callback;
            }
            else { }

        }
        internal void EnqueueRecord(CHtmlMutationObserverRecord record)
        {
            _pendingRecords.Add(record);
            _scheduler.Schedule(this);
        }
        // JS friendly constructor: new MutationObserver(function(records, observer){ ... })
        public CHtmlMutationObserver(params object[] args)
        {
            if (args != null && args.Length > 0 && args[0] is ScriptObject so)
            {
                _scriptCallback = so;
            }
            _callback = DeliverToScriptCallback;
        }

        internal CHtmlMutationObserver(CHtmlMutationCallback callback)
        {
            _callback = callback ?? throw new ArgumentNullException(nameof(callback));
        }

        private static object ConvertRecordToJs(CHtmlMutationObserverRecord r)
        {
            IDictionary<string, object?> exp = new ExpandoObject();
            exp["type"] = r.Type;
            exp["target"] = r.Target;
            exp["addedNodes"] = r.AddedNodes?.ToArray() ?? Array.Empty<CHtmlNode>();
            exp["removedNodes"] = r.RemovedNodes?.ToArray() ?? Array.Empty<CHtmlNode>();
            exp["previousSibling"] = r.Target; // simplified
            exp["nextSibling"] = r.Target; // simplified
            exp["attributeName"] = r.AttributeName;
            exp["oldValue"] = r.OldValue;
            return exp;
        }

        private void DeliverToScriptCallback(IReadOnlyList<CHtmlMutationObserverRecord> records, CHtmlMutationObserver observer)
        {
            if (_scriptCallback == null) return;
            try
            {
                var jsArray = records.Select(ConvertRecordToJs).ToArray();
                _scriptCallback.Invoke(false, jsArray, observer);
            }
            catch { }
        }

        private  void ___observe_inner(CHtmlNode target, CHtmlMutationObserverOptions options)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (options == null) throw new ArgumentNullException(nameof(options));

            var clonedOptions = options.Clone();
            CHtmlMutationObserverRegistration registration;

            lock (_registrations)
            {
                registration = UpsertRegistrationLocked(target, clonedOptions);
            }

            CHtmlMutationObserverDispatcher.Register(target, this, registration.Options);
        }

        private CHtmlMutationObserverRegistration UpsertRegistrationLocked(CHtmlNode target, CHtmlMutationObserverOptions options)
        {
            for (int i = 0; i < _registrations.Count; i++)
            {
                if (ReferenceEquals(_registrations[i].Target, target))
                {
                    _registrations[i].Options = options;
                    return _registrations[i];
                }
            }

            var created = new CHtmlMutationObserverRegistration(this, target, options);
            _registrations.Add(created);
            return created;
        }
        private static object? TryGetJsProperty(ScriptObject so, string name)
        {
            try
            {
                dynamic d = so;
                object? val = name switch
                {
                    "childList" => d.childList,
                    "attributes" => d.attributes,
                    "characterData" => d.characterData,
                    "subtree" => d.subtree,
                    "attributeOldValue" => d.attributeOldValue,
                    "characterDataOldValue" => d.characterDataOldValue,
                    "attributeFilter" => d.attributeFilter,
                    _ => null
                };

                if (val is not null and not Microsoft.ClearScript.Undefined)
                {
                    return val;
                }
            }
            catch
            {
                // dynamic 取得で例外が出た場合は GetProperty へフォールバック
            }

            try
            {
                if (so.PropertyNames != null && so.PropertyNames.Contains(name))
                {
                    var pVal = so.GetProperty(name);
                    if (pVal is not null and not Microsoft.ClearScript.Undefined)
                    {
                        return pVal;
                    }
                }
            }
            catch
            {
                // 無視
            }

            return null;
        }

        public void observe(object target, object? options)
        {
            if(commonLog.LoggingEnabled && commonLog.LogLevel >=7)
            {
                commonLog.LogEntry($"enter {this} observe({target}, {options})");
            }
            if (target is CHtmlNode node)
            {
                var init = ConvertOptions(options);
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                {
                    commonLog.LogEntry($"[MutationObserver ConvertOptions] childList={init.childList}, " +
                        $"attributes={init.attributes}, " +
                        $"characterData={init.characterData}, " +
                        $"subtree={init.subtree}, " +
                        $"attributeOldValue={init.attributeOldValue}, " +
                        $"characterDataOldValue={init.characterDataOldValue}, " +
                        $"attributeFilter={(init.attributeFilter is null ? "null" : "[" + string.Join(", ", init.attributeFilter) + "]")}"
                    );
                };


                ___observe_inner(node, init);
            }
        }
        static bool ToBoolSafe(object? val)
        {
            if (val is null || val is Undefined || val == DBNull.Value)
                return false;
            if (val is bool b)
                return b;
            return Convert.ToBoolean(val);
        }

        /// <summary>
        ///             /
        ///    target = { Microsoft.ClearScript.V8.V8ScriptItem.V8ScriptObject}
        ///  System.Collections.Generic.IDictionary<string, object>.Keys = Count = 6
        ///   System.Collections.Generic.IDictionary<string, object>.Values = Count = 6
        ///
        /// </summary>
        /// <param name="target"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static object? ReadPropertyByMethod(object? target, string name)
        {
            if (target is null)
            {
                return null;
            }

            var type = target.GetType();

            // 1. 通常の公開インスタンスプロパティ
            var prop = type.GetProperty(name, BindingFlags.NonPublic | BindingFlags.Instance);
            if (prop is not null)
            {
                return prop.GetValue(target);
            }

            // 2. 非ジェネリック IDictionary（V8ScriptObject などで実装されるケース）
            if (target is IDictionary)
            {
                var nonGenProp = typeof(IDictionary).GetProperty(name, BindingFlags.NonPublic | BindingFlags.Instance);
                if (nonGenProp is not null)
                {
                    return nonGenProp.GetValue(target);
                }
            }

            // 3. ジェネリック IDictionary<string, object>
            var genericDictType = typeof(IDictionary<string, object>);
            if (genericDictType.IsInstanceOfType(target))
            {
                var genProp = genericDictType.GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
                if (genProp is not null)
                {
                    return genProp.GetValue(target);
                }
            }

            return null;
        }
        private static bool ConvertToBoolFlag(object? raw)
        {
            if (raw is null || raw is Microsoft.ClearScript.Undefined)
            {
                return false;
            }
            if (raw is bool b)
            {
                return b;
            }
            if (raw is string s)
            {
                if (bool.TryParse(s, out bool parsed)) return parsed;
                if (s == "1") return true;
                if (s == "0") return false;
            }

            try
            {
                return Convert.ToBoolean(raw);
            }
            catch
            {
                return false;
            }
        }

        internal static CHtmlMutationObserverOptions ConvertOptions(object? options)
        {
            var init = new CHtmlMutationObserverOptions();
            if (options is null || options is Undefined)
            {
                return init;
            }

            try
            {
                if (options is ScriptObject scriptObj)
                {
                    var props = new HashSet<string>(scriptObj.PropertyNames ?? Array.Empty<string>(), StringComparer.Ordinal);

                    if (props.Contains("childList"))
                    {
                        var val = scriptObj.GetProperty("childList");
                        if (val is not null and not Undefined)
                            init.childList = commonData.convertObjectToBoolean(val);
                    }

                    if (props.Contains("attributes"))
                    {
                        var val = scriptObj.GetProperty("attributes");
                        if (val is not null and not Undefined)
                            init.attributes = commonData.convertObjectToBoolean(val);
                    }

                    if (props.Contains("characterData"))
                    {
                        var val = scriptObj.GetProperty("characterData");
                        if (val is not null and not Undefined)
                            init.characterData = commonData.convertObjectToBoolean(val);
                    }

                    if (props.Contains("subtree"))
                    {
                        var val = scriptObj.GetProperty("subtree");
                        if (val is not null and not Undefined)
                            init.subtree = commonData.convertObjectToBoolean(val);
                    }

                    if (props.Contains("characterDataOldValue"))
                    {
                        var val = scriptObj.GetProperty("characterDataOldValue");
                        if (val is not null and not Undefined)
                            init.characterDataOldValue = commonData.convertObjectToBoolean(val);
                    }

                    if (props.Contains("attributeOldValue"))
                    {
                        var val = scriptObj.GetProperty("attributeOldValue");
                        if (val is not null and not Undefined)
                            init.attributeOldValue = commonData.convertObjectToBoolean(val);
                    }

                    if (props.Contains("attributeFilter"))
                    {
                        var filterObj = scriptObj.GetProperty("attributeFilter");
                        if (filterObj is not null and not Undefined)
                        {
                            init.attributeFilter = ExtractAttributeFilter(filterObj);
                        }
                    }

                    return init;
                }

               
                if (options is CHtmlMutationObserverOptions directOptions)
                {
                    return directOptions.Clone();
                }
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                {
                    commonLog.LogEntry($"[MutationObserver ConvertOptions] init has error: {ex}");
                }
            }

            return init;

        }
        private static string[]? ExtractAttributeFilter(object filterObj)
        {
            try
            {
                if (filterObj is ScriptObject filterScriptObj)
                {
                  
                    var countObj = filterScriptObj.GetProperty("length");
                    if (countObj != null && int.TryParse(countObj.ToString(), out int length) && length > 0)
                    {
                        var list = new List<string>(length);
                        for (int i = 0; i < length; i++)
                        {
                            var item = filterScriptObj.GetProperty(i);
                            if (item != null && item is not Undefined)
                            {
                                list.Add(item.ToString()!);
                            }
                        }
                        return list.ToArray();
                    }
                }

                if (filterObj is IEnumerable enumerable and not string)
                {
                    var list = new List<string>();
                    foreach (var item in enumerable)
                    {
                        if (item != null && item is not Undefined)
                        {
                            list.Add(item.ToString()!);
                        }
                    }
                    return list.ToArray();
                }
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                {
                    commonLog.LogEntry($"[MutationObserver ConvertOptions] attributeFilter conversion failed: {ex}");
                }
            }

            return null;
        }

        private static bool ConvertToBoolOption(object? raw)
        {
            if (raw is null or Microsoft.ClearScript.Undefined)
            {
                return false;
            }

            if (raw is bool b)
            {
                return b;
            }

            if (raw is string s)
            {
                if (bool.TryParse(s, out bool parsed))
                {
                    return parsed;
                }
                if (s == "1") return true;
                if (s == "0") return false;
            }

            try
            {
                return Convert.ToBoolean(raw);
            }
            catch
            {
                return false;
            }
        }


        private void ____disconnect_inner()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
            {
                commonLog.LogEntry($"enter {this} disconnect_inner()");
            }
            lock (_registrations)
            {
                foreach (var r in _registrations)
                    CHtmlMutationObserverDispatcher.Unregister(r.Target, this);
                _registrations.Clear();
            }
            lock (_queueLock) { _queue.Clear(); }
        }
        public void disconnect() => ____disconnect_inner();

        private List<CHtmlMutationObserverRecord> ___takeRecords_Inner()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
            {
                commonLog.LogEntry($"enter {this} takeRecords_inner()");
            }
            lock (_queueLock)
            {
                var list = new List<CHtmlMutationObserverRecord>(_queue);
                _queue.Clear();
                return list;
            }
        }
        public object takeRecords() => ___takeRecords_Inner().Select(ConvertRecordToJs).ToArray();
        internal void FlashRecords()
        {
            List<CHtmlMutationObserverRecord> records;
            lock (_queueLock)
            {
                if (_queue.Count == 0) return;
                records = new List<CHtmlMutationObserverRecord>(_queue);
                _queue.Clear();
            }
            try { _callback(records, this); } catch { }
        }

        internal void Enqueue(CHtmlMutationObserverRecord record)
        {
            lock (_queueLock) { _queue.Add(record); }
        }

        internal void DeliverQueued()
        {
            List<CHtmlMutationObserverRecord> deliver;
            lock (_queueLock)
            {
                if (_queue.Count == 0) return;
                deliver = new List<CHtmlMutationObserverRecord>(_queue);
                _queue.Clear();
            }
            try { _callback(deliver, this); } catch { }
        }
        #region IPropertBox メンバ



        public object ___getPropertyByName(string ___name)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("calling GetPropertyValue for {0} {1} '{2}' ", this.GetType(), this, ___name);
            }
            switch (commonHTML.FasterTrimAndToLower(___name))
            {


                default:
                    break;
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("GetPropertyValue for {0} {1} '{2}' failed", this.GetType(), this, ___name);
            }
            return null;
        }


        public void ___setPropertyByName(string ___name, object val)
        {
            string __nameLow = commonHTML.FasterTrimAndToLower(___name);
            switch (__nameLow)
            {

                default:
                    bool ___ValueStored = false;
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                    {
                        commonLog.LogEntry("SetPropertyValue for {0} {1}  '{2}' = {3} Success : {4}", this.GetType(), this, ___name, val, ___ValueStored);
                    }
                    break;
            }
        }

        public void ___setPropertyByIndex(int ___index, object val)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("TODO : SetPropertyValueIndex for {0} \'{1}\' {2} = {3} failed", this.GetType(), this, ___index, val);
            }

        }

        public object ___getPropertyByIndex(int ___index)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("TODO : ___getPropertyByName by index {0} {1} {2} failed", this.GetType(), this, ___index);
            }
            return null;
        }


        public bool ___hasPropertyByName(string ___name)
        {
            if (this.___getPropertyByName(___name) != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool ___hasPropertyByIndex(int ___index)
        {

            return true;
        }
        public object ___common_object_clone()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("x__Clone {0} {1} called", this.GetType(), this);
            }
            return this;
        }
        public void ___deleteByIndex(int ___index)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___deleteByIndex {0} {1} called : {2}", this.GetType(), this, ___index);
            }
        }
        public void ___deleteByName(string ___name)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___deleteByName {0} {1} called : {2}", this.GetType(), this, ___name);
            }

        }
        public object[] ___getByIds()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getByIds() {0} {1} called", this.GetType(), this);
            }
            return null;

        }
        public string ___getClassName()
        {
            return this.GetType().Name;
        }
        public object ___getDefaultValue()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getDefaultValue {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public object ___getParentScope()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getParentScope {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public void ___setParentScope(object ___object)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___setParentScope {0} {1} called : {2}", this.GetType(), this, ___object);
            }
        }
        public object ___getProtoType()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getProtoType {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public bool ___hasInstance(object ___object)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___hasInstance {0} {1} called : {2}", this.GetType(), this, ___object);
            }
            return false;
        }
        public bool ___instanceEquals(object ___object)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___instanceEquals {0} {1} called : {2}", this.GetType(), this, ___object);
            }
            return object.ReferenceEquals(this, ___object);
        }
        public void ___setProtoType(object ___object)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___setProtoType {0} {1} called : {2}", this.GetType(), this, ___object);
            }
        }

        public DynamicMetaObject GetMetaObject(Expression parameter)
        {
            return new CHtmlClearScriptDynamicMetaObject<CHtmlMutationObserver>(parameter, this);
        }
        public object GetDynamicMember(string name)
        {
            object objValue = null;
            objValue = this.___getPropertyByName(name);
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("{0}.GetDynamicMember({1} returns : {2}", this, name, objValue);
            }
            return objValue;
        }

        public IMutilversalObjectType multiversalClassType
        {
            get
            {
                return IMutilversalObjectType.MutationObserver;
            }
        }

        #endregion



    }


}
