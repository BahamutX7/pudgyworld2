using BlueMuffinGames.Tools.StateMachine;
using System.Collections.Generic;
using UnityEngine;

public class SlideMovementState : BaseMovementState
{
    [SerializeField] private float _defaultDuration = 0.25f;

    protected override float MovementSpeed => movementStateMachine?.CharacterData?.SlideMovementProfile?.MovementSpeed ?? base.MovementSpeed;
    protected override float Acceleration => movementStateMachine?.CharacterData?.SlideMovementProfile?.Acceleration ?? base.Acceleration;
    protected override float Deceleration => movementStateMachine?.CharacterData?.SlideMovementProfile?.Deceleration ?? base.Deceleration;

    private HashSet<Collider> _seenColliders = new();
    private HashSet<BaseCharacter> _bumpedCharacters = new();

    public override void Initialize(StateMachine stateMachine)
    {
        base.Initialize(stateMachine);

    }

    public override void Entering()
    {
        base.Entering();

        if (movementStateMachine.Rigidbody != null)
        {
            movementStateMachine.Rigidbody.isKinematic = false;
            movementStateMachine.Rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            movementStateMachine.Rigidbody.useGravity = true;
        }

        _seenColliders.Clear();
        _bumpedCharacters.Clear();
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

    public override void HandleCollisionEnter(Collision collision)
    {
        base.HandleCollisionEnter(collision);

        if (collision.collider.CompareTag(TagConstants.FLOOR)) return;
        
        // don't process the same collider more than once during a dash
        if (_seenColliders.Contains(collision.collider)) return;
        _seenColliders.Add(collision.collider);

        
    }
}