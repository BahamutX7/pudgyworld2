using BlueMuffinGames.Tools.StateMachine;
using UnityEngine;
using UnityEngine.AI;

public class LockedMovementState : BaseMovementState
{
    protected override float MovementSpeed => 0f;
    protected override float Acceleration => 0f;
    protected override float Deceleration => 0f;

    public override void Entering()
    {
        base.Entering();

        if (movementStateMachine.NavMeshAgent != null) movementStateMachine.NavMeshAgent.enabled = false;

        movementStateMachine.Character.transform.localPosition = Vector3.zero;
    }

    public override Vector3 GetUpdatedVelocity(float currentSpeed, Vector2 lastNonZeroInputDirection, Vector3 currentVelocity) => Vector3.zero;

    public override void ApplyVelocity(Vector3 velocity)
    {
        movementStateMachine.Character.transform.localPosition = Vector3.zero;
        return;
    }
}
