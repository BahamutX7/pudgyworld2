using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using UnityEngine;

public abstract class BaseMovementState<TInput, TState> : PredictedStateNode<TInput, TState>, IMovementState
    where TInput : struct, IPredictedData
    where TState : struct, IPredictedData<TState>
{
    [SerializeField] protected Player _player;

    public abstract bool CanInteract { get; }
}
