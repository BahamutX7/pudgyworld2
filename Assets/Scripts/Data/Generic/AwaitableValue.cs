using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public sealed class AwaitableValue<T>
{
    private readonly object _lock = new();
    private readonly List<TaskCompletionSource<T>> _waiters = new();

    private bool _hasValue;
    private T _value;

    /// <summary> True if Value has been set at least once. </summary>
    public bool HasValue
    {
        get { lock (_lock) return _hasValue; }
    }

    /// <summary>
    /// Gets/sets the value. Setting completes all pending awaiters.
    /// </summary>
    public T Value
    {
        get
        {
            lock (_lock)
            {
                if (!_hasValue)
                    throw new InvalidOperationException("AwaitableValue has no value yet. Call GetAsync() instead.");
                return _value;
            }
        }
        set
        {
            List<TaskCompletionSource<T>> toComplete;

            lock (_lock)
            {
                _value = value;
                _hasValue = true;

                // take snapshot and clear under lock
                toComplete = new List<TaskCompletionSource<T>>(_waiters);
                _waiters.Clear();
            }

            // complete outside lock
            foreach (var w in toComplete)
                w.TrySetResult(value);
        }
    }

    /// <summary>
    /// Returns immediately if already available; otherwise awaits until Value is set.
    /// </summary>
    public Task<T> GetAsync()
    {
        lock (_lock)
        {
            if (_hasValue)
                return Task.FromResult(_value);

            var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
            _waiters.Add(tcs);
            return tcs.Task;
        }
    }

    /// <summary>
    /// Clears the stored value (future calls to GetAsync will wait).
    /// </summary>
    public void Reset()
    {
        lock (_lock)
        {
            _hasValue = false;
            _value = default!;
        }
    }

    /// <summary>
    /// Fails all current waiters (useful on shutdown, despawn, error).
    /// </summary>
    public void FailAll(Exception ex)
    {
        List<TaskCompletionSource<T>> toFail;

        lock (_lock)
        {
            toFail = new List<TaskCompletionSource<T>>(_waiters);
            _waiters.Clear();
        }

        foreach (var w in toFail)
            w.TrySetException(ex);
    }
}
