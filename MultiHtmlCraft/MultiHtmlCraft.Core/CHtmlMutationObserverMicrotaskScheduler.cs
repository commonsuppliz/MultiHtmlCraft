using MultiHtmlCraft.Core;
using System;
using System.Collections.Generic;

public sealed class CHtmlMutationObserverMicrotaskScheduler
{
    private readonly List<CHtmlMutationObserver> _scheduledObservers = new();
    private readonly Action<Action> _enqueueMicrotask;
    private bool _isScheduled;
    private bool _isDraining;

    public CHtmlMutationObserverMicrotaskScheduler(Action<Action>? enqueueMicrotask = null)
    {
        _enqueueMicrotask = enqueueMicrotask ?? DefaultEnqueueMicrotask;
    }

    public void Schedule(CHtmlMutationObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        bool alreadyQueued = false;
        for (int i = 0; i < _scheduledObservers.Count; i++)
        {
            if (ReferenceEquals(_scheduledObservers[i], observer))
            {
                alreadyQueued = true;
                break;
            }
        }

        if (!alreadyQueued)
        {
            _scheduledObservers.Add(observer);
        }

        if (!_isScheduled && !_isDraining)
        {
            _isScheduled = true;
            _enqueueMicrotask(Drain);
        }
    }

    public void Drain()
    {
        if (_isDraining)
            return;

        _isScheduled = false;
        _isDraining = true;

        try
        {
            
            while (_scheduledObservers.Count > 0)
            {
                var batchObservers = new List<CHtmlMutationObserver>(_scheduledObservers);
                _scheduledObservers.Clear();

                for (int i = 0; i < batchObservers.Count; i++)
                {
                    batchObservers[i].FlashRecords();
                }
            }
        }
        finally
        {
            _isDraining = false;
        }
    }

    private static void DefaultEnqueueMicrotask(Action callback)
    {
        
        callback();
    }
}