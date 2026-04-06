using BlueMuffinGames.Tools.StateMachine;
using UnityEngine;

[RequireComponent(typeof(MovementStateNode))]
public abstract class BaseMovementState : State
{
    [Header("Permissions")]
    [SerializeField] protected bool _canMove = true;
    [SerializeField] protected bool _canRotate = true;
    [SerializeField] protected bool _canFall = true;

    [Header("Settings")]
    [SerializeField] protected bool _useGravity = true;
    [SerializeField] protected bool _useDeceleration = true;

    public bool CanMove => _canMove;
    public bool CanRotate => _canRotate;
    public bool CanFall => _canFall;

    protected MovementStateMachine movementStateMachine { get; private set; }

    protected virtual float MovementSpeed => 5f;
    protected virtual float Acceleration => 2.5f;
    protected virtual float Deceleration => 4f;
    protected float Mass => movementStateMachine.CharacterData.Mass;
    protected float Gravity => movementStateMachine.CharacterData.Gravity;

    public override void Initialize(StateMachine stateMachine)
    {
        base.Initialize(stateMachine);

        if (stateMachine is not MovementStateMachine movementStateMachine)
        {
            Debug.LogError($"(BaseMovementState) The encompassing state machine is not a MovementStateMachine.");
            return;
        }

        this.movementStateMachine = movementStateMachine;
    }

    public virtual float GetUpdatedSpeed(float currentSpeed, Vector2 inputDirection)
    {
        var targetSpeed = inputDirection == Vector2.zero ? 0f : MovementSpeed;

        return Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            inputDirection == Vector2.zero
                ? (_useDeceleration ? Deceleration * Time.fixedDeltaTime : 0f)
                : Acceleration * Time.fixedDeltaTime
        );
    }

    public virtual Vector3 GetUpdatedVelocity(float currentSpeed, Vector2 lastNonZeroInputDirection, Vector3 currentVelocity)
    {
        var velocity = currentVelocity;

        // update horizontal velocity based on input direction
        if (CanMove && lastNonZeroInputDirection != Vector2.zero) velocity = new Vector3(lastNonZeroInputDirection.x * currentSpeed, 0f, lastNonZeroInputDirection.y * currentSpeed);
        else velocity = new Vector3(0f, velocity.y, 0f);

        // update vertical velocity based on gravity
        if (CanFall && _useGravity) velocity.y = currentVelocity.y + Gravity * Time.fixedDeltaTime;
        else velocity.y = 0f;

        return velocity;
    }

    public virtual Vector3 GetAdditionalVelocity(Vector2 inputDirection) => Vector3.zero;

    public virtual void ApplyVelocity(Vector3 velocity)
    {
        if (movementStateMachine.NavMeshAgent == null) return;

        if (movementStateMachine.NavMeshAgent.isOnNavMesh) movementStateMachine.NavMeshAgent?.Move(velocity * Time.fixedDeltaTime);
        movementStateMachine.Rigidbody?.MovePosition(movementStateMachine.transform.position);

        if (velocity.y > 0 && movementStateMachine.AirState != null) SignalTransition(movementStateMachine.AirState);
    }

    public virtual void ApplyRotation(Vector2 inputDirection)
    {
        if (movementStateMachine.Character == null) return;
        if (inputDirection == Vector2.zero) inputDirection = Vector2.up;

        movementStateMachine.Character.transform.forward = new Vector3(inputDirection.x, 0f, inputDirection.y);
    }

    public virtual void HandleCollisionEnter(Collision collision) { }
}
