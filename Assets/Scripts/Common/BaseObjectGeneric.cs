using PurrNet;
using PurrNet.Prediction;
using System;
using UnityEngine;

public abstract class BaseObject<TInput, TState> : PredictedIdentity<TInput, TState>
    where TInput : struct, IPredictedData
    where TState : struct, IPredictedData<TState>
{
    public event Action Initialized = delegate { };
    public bool IsInitialized { get; private set; } = false;

    public virtual void Initialize()
    {
        if (EventManager.Instance != null) RegisterEventHandlers();
        IsInitialized = true;
        Initialized?.Invoke();
    }

    public void QueueOnInitialized(Action action)
    {
        if (IsInitialized) action?.Invoke();
        else Initialized += action;
    }

    public override string ToString() => $"{name} ({owner})";

    protected virtual void RegisterEventHandlers() { }
    protected virtual void UnregisterEventHandlers() { }

    protected virtual void Start() { }

    protected override void LateAwake()
    {
        base.LateAwake();

        if (IsInitialized) return;
        Initialize();
    }

    protected override void OnRemovedFromPool()
    {
        base.OnRemovedFromPool();

        if (IsInitialized) return;
        Initialize();
    }

    protected override void Destroyed()
    {
        base.Destroyed();

        if (EventManager.Instance != null) UnregisterEventHandlers();
        IsInitialized = false;
    }

    protected override void OnAddedToPool()
    {
        base.OnAddedToPool();

        if (EventManager.Instance != null) UnregisterEventHandlers();
        IsInitialized = false;
    }

}
