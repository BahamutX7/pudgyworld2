using PurrNet.Prediction;
using UnityEngine;

public class RestrictedMovementState : BaseMovementState<RestrictedMovementState.Input, RestrictedMovementState.State>
{
    private Input _localInput;

    public override bool CanInteract => false;

    public override void Enter()
    {
        base.Enter();

        RegisterEventHandlers();
    }

    public override void Exit()
    {
        base.Exit();

        UnregisterEventHandlers();
    }

    protected override void GetFinalInput(ref Input input)
    {
        input = _localInput;
    }

    protected override void Simulate(Input input, ref State state, float delta) { }

    protected override void StateSimulate(in Input input, ref State state, float delta)
    {
        if (input.requestedReturn && _player != null)
        {
            _player.RequestReturnToDefaultState();
        }

        _localInput.requestedReturn = false;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        UnregisterEventHandlers();
    }

    private void HandleReturn()
    {
        _localInput.requestedReturn = true;
    }

    private void RegisterEventHandlers()
    {
        if (EventManager.Instance == null) return;

        EventManager.InputEvents.Return += HandleReturn;
    }

    private void UnregisterEventHandlers()
    {
        if (EventManager.Instance == null) return;

        EventManager.InputEvents.Return -= HandleReturn;
    }

    public struct Input : IPredictedData
    {
        public bool requestedReturn;

        public void Dispose() { }
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose() { }
    }
}
