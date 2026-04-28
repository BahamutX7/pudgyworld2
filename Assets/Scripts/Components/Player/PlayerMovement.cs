using PurrNet.Prediction;
using PurrNet.Prediction.StateMachine;
using System;
using UnityEngine;

[RequireComponent(typeof(Player), typeof(PredictedRigidbody))]
public class PlayerMovement : PredictedStateMachine
{
    [SerializeField] private int _defaultStateIndex = 0;
    [SerializeField] private int _fishingStateIndex = 1;

    public IMovementState CurrentMovementState => currentStateNode is IMovementState movementState ? movementState : null;
    public UnrestrictedMovementState CurrentUnrestrictedMovementState => currentStateNode is UnrestrictedMovementState unrestrictedMovementState ? unrestrictedMovementState : null;
    public RestrictedMovementState CurrentRestrictedMovementState => currentStateNode is RestrictedMovementState restrictedMovementState ? restrictedMovementState : null;

    private Player _player;

    protected override void LateAwake()
    {
        base.LateAwake();

        _player = GetComponent<Player>();

        _player.StartedFishing += HandleStartedFishing;
        _player.ReturnToDefaultStateRequested += HandleReturnToDefaultStateRequested;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (_player == null) return;

        _player.StartedFishing -= HandleStartedFishing;
        _player.ReturnToDefaultStateRequested -= HandleReturnToDefaultStateRequested;
    }

    private void HandleStartedFishing()
    {
        if (!IndexIsValid(_fishingStateIndex)) return;

        SetState(_fishingStateIndex);
    }

    private void HandleReturnToDefaultStateRequested()
    {
        if (!IndexIsValid(_defaultStateIndex)) return;

        SetState(_defaultStateIndex);
    }

    private bool IndexIsValid(int index) => index >= 0 && index < states.Count;
}


