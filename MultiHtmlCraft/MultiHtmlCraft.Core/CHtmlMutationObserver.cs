using Microsoft.ClearScript;
using MultiHtmlCraft.Interfaces;
using Newtonsoft.Json.Linq;
using NiL.JS;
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
        private record Registration(CHtmlNode Target, CHtmlMutationObserverOptions Options);
        private readonly List<Registration> _registrations = new();

        private readonly CHtmlMutationCallback _callback; // internal delivery delegate
        private ScriptObject? _scriptCallback; // JS function passed from ClearScript

        private IMutilversalObjectType ___mulstiversalType = IMutilversalObjectType.MutationObserver;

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
            lock (_registrations)
            {
                _registrations.Add(new Registration(target, options));
                CHtmlMutationObserverDispatcher.Register(target, this, options);
            }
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
            if (options is null || options is Microsoft.ClearScript.Undefined)
            {
                return init;

            }
            try
            {
                dynamic dynaOption = options as DynamicObject;
                try
                {
                    if (dynaOption.childList is not null)
                    {
                        

                        init.childList = (bool)dynaOption.childList;
                    }
                }
                catch { }
                try
                {
                    if(dynaOption.attributes is not null)
                    {
                        init.attributes = (bool)dynaOption.attributes;
                    }
                   
                }
                catch { }
                try
                {
                    if (dynaOption.characterData is not null)
                    {
                        init.characterData = (bool)dynaOption.characterData;
                    }
                }
                catch { }
                try
                {
                    if (dynaOption.subtree is not null)
                    {
                        init.subtree = (bool)dynaOption.subtree;
                    }
                }
                catch { }
                try
                {
                    if(dynaOption.characterDataOldValue is not null)
                    {
                        init.characterDataOldValue = (bool)dynaOption.characterDataOldValue;
                    }
                  
                }
                catch { }
                try
                {
                    if(dynaOption.attributeOldValue is not null)
                    {
                        init.attributeOldValue = (bool)dynaOption.attributeOldValue;
                    }
                }
                catch { }
                dynamic objAttributeFilter = dynaOption.attributeFilter;


                if (objAttributeFilter != null)
                {
                    try
                    {


                        if (objAttributeFilter is IEnumerable enumerable)
                        {
                            var list = new List<string>();
                            foreach (var item in enumerable)
                            {
                                if (item != null && item is not Microsoft.ClearScript.Undefined)
                                {
                                    list.Add(item.ToString()!);
                                }
                            }
                            init.attributeFilter = list.ToArray();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                        {
                            commonLog.LogEntry($"[MutationObserver ConvertOptions] attributeFilter conversion failed: {ex}");
                        }
                    }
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

    public static class CHtmlMutationObserverDispatcher
    {
        private class ObserverRegistration
        {
            public WeakReference<CHtmlMutationObserver> Observer { get; }
            public CHtmlMutationObserverOptions Options { get; }
            public ObserverRegistration(CHtmlMutationObserver observer, CHtmlMutationObserverOptions options)
            { Observer = new WeakReference<CHtmlMutationObserver>(observer); Options = options; }
        }

        private static readonly ConcurrentDictionary<CHtmlNode, List<ObserverRegistration>> _map = new();
        private static int _deliveryScheduled;

        public static CHtmlMutationObserver Create(CHtmlMutationObserver _observer, CHtmlMutationObserver.CHtmlMutationCallback callback) => new(callback);

        internal static void Register(CHtmlNode target, CHtmlMutationObserver observer, CHtmlMutationObserverOptions options)
        {
            var list = _map.GetOrAdd(target, _ => new List<ObserverRegistration>());
            lock (list) { list.Add(new ObserverRegistration(observer, options)); }
        }

        internal static void Unregister(CHtmlNode target, CHtmlMutationObserver observer)
        {
            if (!_map.TryGetValue(target, out var list)) return;
            lock (list)
            {
                list.RemoveAll(r => !r.Observer.TryGetTarget(out var o) || o == observer);
                if (list.Count == 0) _map.TryRemove(target, out _);
            }
        }

        public static void NodeChildAdded(CHtmlNode parent, CHtmlNode added, CHtmlNode? previousSibling, CHtmlNode? nextSibling)
            => NotifyChildList(parent, new List<CHtmlNode> { added }, null, previousSibling, nextSibling);
        public static void NodeChildRemoved(CHtmlNode parent, CHtmlNode removed, CHtmlNode? previousSibling, CHtmlNode? nextSibling)
            => NotifyChildList(parent, null, new List<CHtmlNode> { removed }, previousSibling, nextSibling);
        public static void NodeAttributeChanged(CHtmlNode target, string attributeName, string? oldValue)
            => NotifyAttribute(target, attributeName, oldValue);
        public static void NodeCharacterDataChanged(CHtmlNode target, string? oldValue)
            => NotifyCharacterData(target, oldValue);

        private static void NotifyChildList(CHtmlNode target, List<CHtmlNode>? added, List<CHtmlNode>? removed, CHtmlNode? prev, CHtmlNode? next)
        {
            Dispatch(target, opt => opt.childList, () => new CHtmlMutationObserverRecord
            {
                Type = "childList",
                Target = target,
                AddedNodes = added,
                RemovedNodes = removed,
                PreviousSiblingId = prev != null ? prev.GetHashCode().ToString() : null,
                NextSiblingId = next != null ? next.GetHashCode().ToString() : null
            });
        }
        private static void NotifyAttribute(CHtmlNode target, string attributeName, string? oldValue)
        {
            Dispatch(target, opt => opt.attributes && (opt.attributeFilter == null || opt.attributeFilter.Contains(attributeName)), () => new CHtmlMutationObserverRecord
            {
                Type = "attributes",
                Target = target,
                AttributeName = attributeName,
                OldValue = oldValue
            });
        }
        private static void NotifyCharacterData(CHtmlNode target, string? oldValue)
        {
            Dispatch(target, opt => opt.characterData, () => new CHtmlMutationObserverRecord
            {
                Type = "characterData",
                Target = target,
                OldValue = oldValue
            });
        }


        private static void Dispatch(CHtmlNode target, Func<CHtmlMutationObserverOptions, bool> filter, Func<CHtmlMutationObserverRecord> recordFactory)
        {
            if (!_map.TryGetValue(target, out var list)) return;
            List<CHtmlMutationObserver> observers = new();
            lock (list)
            {
                foreach (var reg in list)
                {
                    if (!reg.Observer.TryGetTarget(out var observer)) continue;
                    if (filter(reg.Options)) observers.Add(observer);
                }
            }
            if (observers.Count == 0) return;
            var record = recordFactory();
            foreach (var obs in observers) obs.Enqueue(record);
            ScheduleDelivery();
        }

        private static void ScheduleDelivery()
        {
            if (Interlocked.Exchange(ref _deliveryScheduled, 1) == 0)
            {
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try { Deliver(); }
                    finally { Interlocked.Exchange(ref _deliveryScheduled, 0); }
                });
            }
        }

        private static void Deliver()
        {
            foreach (var kv in _map)
            {
                var list = kv.Value;
                lock (list)
                {
                    foreach (var reg in list)
                    {
                        if (!reg.Observer.TryGetTarget(out var observer)) continue;
                        observer.DeliverQueued();
                    }
                }
            }
        }
    }
}
