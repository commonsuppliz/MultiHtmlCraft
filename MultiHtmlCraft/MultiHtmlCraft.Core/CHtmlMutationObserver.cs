using Microsoft.ClearScript;
using MultiHtmlCraft.Interfaces;
using NiL.JS;
using NLog.Targets;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;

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
        private record Registration(CHtmlNode Target, CHtmlMutationObserverInit Options);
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

        private  void ___observe_inner(CHtmlNode target, CHtmlMutationObserverInit options)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (options == null) throw new ArgumentNullException(nameof(options));
            lock (_registrations)
            {
                _registrations.Add(new Registration(target, options));
                CHtmlMutationObserverDispatcher.Register(target, this, options);
            }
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
                ___observe_inner(node, init);
            }
        }

        private static CHtmlMutationObserverInit ConvertOptions(object options)
        {
            var init = new CHtmlMutationObserverInit();
            if (options is ScriptObject so)
            {
                bool GetBool(string name) => so.PropertyNames.Contains(name) && Convert.ToBoolean(so.GetProperty(name));
                init.childList = GetBool("childList");
                init.attributes = GetBool("attributes");
                init.characterData = GetBool("characterData");
                init.subtree = GetBool("subtree");
                init.attributeOldValue = GetBool("attributeOldValue");
                init.characterDataOldValue = GetBool("characterDataOldValue");
                if (so.PropertyNames.Contains("attributeFilter"))
                {
                    var af = so.GetProperty("attributeFilter");
                    if (af is ScriptObject afSo)
                    {
                        var list = new List<string>();
                        foreach (var pn in afSo.PropertyNames)
                        {
                            var v = afSo.GetProperty(pn)?.ToString();
                            if (v != null) list.Add(v);
                        }
                        init.attributeFilter = list.ToArray();
                    }
                }
            }
            return init;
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
            public CHtmlMutationObserverInit Options { get; }
            public ObserverRegistration(CHtmlMutationObserver observer, CHtmlMutationObserverInit options)
            { Observer = new WeakReference<CHtmlMutationObserver>(observer); Options = options; }
        }

        private static readonly ConcurrentDictionary<CHtmlNode, List<ObserverRegistration>> _map = new();
        private static int _deliveryScheduled;

        public static CHtmlMutationObserver Create(CHtmlMutationObserver _observer, CHtmlMutationObserver.CHtmlMutationCallback callback) => new(callback);

        internal static void Register(CHtmlNode target, CHtmlMutationObserver observer, CHtmlMutationObserverInit options)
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


        private static void Dispatch(CHtmlNode target, Func<CHtmlMutationObserverInit, bool> filter, Func<CHtmlMutationObserverRecord> recordFactory)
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
