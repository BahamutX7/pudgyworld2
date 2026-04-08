using BlueMuffinGames.Tools.StateMachine;
using System.Collections.Generic;
using UnityEngine;

public class AirMovementState : BaseMovementState
{
    [SerializeField] private float _maxSlideTargetDistance = 3f;
    [SerializeField] private float _slideAcceleration = 1f;
    [SerializeField] private float _maxFallSpeed = 5f;

    protected override float MovementSpeed => movementStateMachine?.CharacterData?.AirMovementProfile?.MovementSpeed ?? base.MovementSpeed;
    protected override float Acceleration => movementStateMachine?.CharacterData?.AirMovementProfile?.Acceleration ?? base.Acceleration;
    protected override float Deceleration => movementStateMachine?.CharacterData?.AirMovementProfile?.Deceleration ?? base.Deceleration;

    private float _maxAirSpeed;
    private SlideContext _slideContext = null;

    public override void Entering()
    {
        base.Entering();

        if (movementStateMachine.NavMeshAgent != null) movementStateMachine.NavMeshAgent.enabled = false;
        if (movementStateMachine.Rigidbody != null)
        {
            movementStateMachine.Rigidbody.isKinematic = false;
            movementStateMachine.Rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            movementStateMachine.Rigidbody.useGravity = true;
        }

        _maxAirSpeed = movementStateMachine.CurrentSpeed;
        _slideContext = null;
    }

    public override void Exiting()
    {
        base.Exiting();

        if (movementStateMachine.Rigidbody != null)
        {
            movementStateMachine.Rigidbody.isKinematic = true;
            movementStateMachine.Rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionY;
            movementStateMachine.Rigidbody.useGravity = false;
        }
    }

    public override void StateFixedUpdate()
    {
        base.StateFixedUpdate();

        if (_slideContext == null) return;

        movementStateMachine.QueueExternalVelocity(_slideContext.slideDirection * _slideAcceleration * Time.fixedDeltaTime);
    }

    public override float GetUpdatedSpeed(float currentSpeed, Vector2 inputDirection) => _maxAirSpeed;

    public override Vector3 GetUpdatedVelocity(float currentSpeed, Vector2 inputDirection, Vector3 currentVelocity)
    {
        var velocity = currentVelocity;

        // update vertical velocity based on gravity
        if (CanFall && _useGravity) velocity.y = currentVelocity.y + Gravity * Time.fixedDeltaTime;
        else velocity.y = 0f;
        
        if (velocity.y < 0f) velocity.y = Mathf.Max(velocity.y, -_maxFallSpeed);

        return velocity;
    }

    public override Vector3 GetAdditionalVelocity(Vector2 inputDirection)
    {
        if (!CanMove) return Vector3.zero;

        return new Vector3(inputDirection.x * _maxAirSpeed, 0f, inputDirection.y * _maxAirSpeed);
    }

    public override void ApplyVelocity(Vector3 velocity)
    {
        if (movementStateMachine.Rigidbody == null) return;

        movementStateMachine.Rigidbody.linearVelocity = velocity;
    }

    public override void HandleCollisionEnter(Collision collision)
    {
        if (collision == null) return;
        if (collision.collider == null) return;

        if (collision.collider.CompareTag(TagConstants.FLOOR))
        {
            if (movementStateMachine.GroundedState != null) SignalTransition(movementStateMachine.GroundedState);
            return;
        }

        // check for landing out of bounds/on block
        if (_slideContext != null) return;
        if (collision.contactCount == 0 || Mathf.Approximately(collision.contacts[0].normal.y, 0f)) return;

        if (NavMeshUtility.TryGetClosestPointOnNavMesh(
            movementStateMachine.Character.Position, 
            _maxSlideTargetDistance, 
            movementStateMachine.NavMeshAgent.agentTypeID,
            movementStateMachine.NavMeshAgent.areaMask,
            out var hit))
        {
            var displacement = hit.position - movementStateMachine.Character.Position;

            _slideContext = new SlideContext(new Vector3(displacement.x, 0f, displacement.z).normalized);
        }
    }

    private class SlideContext
    {
        public Vector3 slideDirection;
        public float currentTime;

        public SlideContext(Vector3 slideDirection)
        {
            this.slideDirection = slideDirection;
            currentTime = 0f;
        }
    }
}
