using BlueMuffinGames.Tools.StateMachine;
using UnityEngine;
using UnityEngine.AI;

public class GroundedMovementState : BaseMovementState
{
    protected override float MovementSpeed => movementStateMachine?.CharacterData?.GroundedMovementProfile?.MovementSpeed ?? base.MovementSpeed;
    protected override float Acceleration => movementStateMachine?.CharacterData?.GroundedMovementProfile?.Acceleration ?? base.Acceleration;
    protected override float Deceleration => movementStateMachine?.CharacterData?.GroundedMovementProfile?.Deceleration ?? base.Deceleration;

    private bool _slipperyFloor;

    public override void Initialize(StateMachine stateMachine)
    {
        base.Initialize(stateMachine);
    }

    public override void Entering()
    {
        base.Entering();

        if (movementStateMachine.NavMeshAgent != null) movementStateMachine.NavMeshAgent.enabled = true;
    }

    public override float GetUpdatedSpeed(float currentSpeed, Vector2 inputDirection)
    {
        if (_slipperyFloor) return base.GetUpdatedSpeed(currentSpeed, inputDirection);

        return inputDirection != Vector2.zero ? MovementSpeed : 0f;
    }
}
