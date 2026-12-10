using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace MultiHtmlCraft.Core
{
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
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            if (options == null) throw new ArgumentNullException(nameof(options));

            var clonedOptions = options.Clone();
            var list = _map.GetOrAdd(target, static _ => new List<ObserverRegistration>());

            lock (list)
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    if (!list[i].Observer.TryGetTarget(out var existing))
                    {
                        list.RemoveAt(i);
                        continue;
                    }

                    if (ReferenceEquals(existing, observer))
                    {
                        list[i] = new ObserverRegistration(observer, clonedOptions);
                        return;
                    }
                }

                list.Add(new ObserverRegistration(observer, clonedOptions));
            }
        }

        internal static void Unregister(CHtmlNode target, CHtmlMutationObserver observer)
        {
            if (target == null || observer == null)
                return;

            if (!_map.TryGetValue(target, out var list))
                return;

            lock (list)
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    if (ReferenceEquals(list[i].Observer, observer))
                    {
                        list.RemoveAt(i);
                    }
                }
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
            Dispatch(
                    target,
                    (opt, isDescendant) => (!isDescendant || opt.subtree) && opt.childList,
                    () => new CHtmlMutationObserverRecord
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
            Dispatch(
                target,
                (opt, isDescendant) => (!isDescendant || opt.subtree)
                    && opt.attributes
                    && (opt.attributeFilter == null || opt.attributeFilter.Contains(attributeName)),
                () => new CHtmlMutationObserverRecord
                {
                    Type = "attributes",
                    Target = target,
                    AttributeName = attributeName,
                    OldValue = oldValue
                });
        }
        private static void NotifyCharacterData(CHtmlNode target, string? oldValue)
        {
            Dispatch(
                target,
                (opt, isDescendant) => (!isDescendant || opt.subtree) && opt.characterData,
                () => new CHtmlMutationObserverRecord
                {
                    Type = "characterData",
                    Target = target,
                    OldValue = oldValue
                });
        }


        private static void Dispatch(
            CHtmlNode target,
            Func<CHtmlMutationObserverOptions, bool, bool> matcher,
            Func<CHtmlMutationObserverRecord> recordFactory)
        {
            var matchedObservers = new List<CHtmlMutationObserver>();
            var seenObservers = new HashSet<CHtmlMutationObserver>(ReferenceEqualityComparer.Instance);

            int depth = 0;
            for (CHtmlNode? current = target; current != null; current = current.parentNode, depth++)
            {
                bool isDescendant = depth > 0;
                if (!_map.TryGetValue(current, out var list))
                    continue;

                lock (list)
                {
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        var reg = list[i];
                        if (!reg.Observer.TryGetTarget(out var observer))
                        {
                            list.RemoveAt(i);
                            continue;
                        }

                        if (matcher(reg.Options, isDescendant) && seenObservers.Add(observer))
                        {
                            matchedObservers.Add(observer);
                        }
                    }
                }
            }

            if (matchedObservers.Count == 0)
                return;

            var record = recordFactory();
            for (int i = 0; i < matchedObservers.Count; i++)
            {
                matchedObservers[i].Enqueue(record);
            }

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
