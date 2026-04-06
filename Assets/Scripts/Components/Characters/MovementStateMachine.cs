using StateMachine = BlueMuffinGames.Tools.StateMachine.StateMachine;
using NetworkStateMachine = PurrNet.StateMachine.StateMachine;

using BlueMuffinGames.Tools.StateMachine;
using BlueMuffinGames.Utility;
using PurrNet.StateMachine;
using PurrNet;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NetworkStateMachine))]
public class MovementStateMachine : StateMachine
{
    [SerializeField] private bool _debug = false;
    [SerializeField] private Vector2 _inputDirection = Vector2.zero;
    [SerializeField] private float _currentSpeed = 0f;
    [SerializeField] private Vector3 _currentVelocity = Vector3.zero;

    public BaseCharacter Character { get; private set; }
    public CharacterData CharacterData { get; private set; }
    public NavMeshAgent NavMeshAgent { get; private set; }
    public NetworkTransform NetworkTransform { get; private set; }
    public Rigidbody Rigidbody { get; private set; }
    public ColliderEvents ColliderEvents { get; private set; }
    
    public GroundedMovementState GroundedState { get; private set; }
    public AirMovementState AirState { get; private set; }
    public LockedMovementState LockedState { get; private set; }
    public SlideMovementState DashState { get; private set; }

    public Vector3 CurrentVelocity => _currentVelocity;
    public Vector2 CurrentHorizontalVelocity => new Vector2(CurrentVelocity.x, CurrentVelocity.z);

    public event Action Stunned = delegate { };

    protected bool _active = true;

    private BaseMovementState _baseMovementState;
    private Vector2 _lastNonZeroInputDirection = Vector2.zero;

    private List<Vector3> _queuedExternalVelocities = new();
    private HashSet<Collider> _processedColliders = new();
    private NetworkStateMachine _networkStateMachine;

    public void SetInputDirection(Vector2 direction)
    {
        _inputDirection = direction;
        if (_inputDirection != Vector2.zero) _lastNonZeroInputDirection = _inputDirection;
    }

    public void QueueExternalVelocity(Vector3 velocity)
    {
        _queuedExternalVelocities.Add(velocity);
    }

    public void SetVelocityDirection(Vector3 direction)
    {
        _currentVelocity = direction.normalized * _currentSpeed;
    }

    public void PerformDash()
    {
        if (DashState == null) return;
        if (_baseMovementState == null) return;
        if (_baseMovementState is not GroundedMovementState) return;

        ChangeState(DashState);
    }

    public int IndexOfState(BaseMovementState movementState)
    {
        var registry = StateRegistry;
        for (int i = 0; i < registry.Count; i++)
        {
            if (registry.ElementAt(i).Value == movementState) return i;
        }

        return -1;
    }

    protected override void Awake()
    {
        base.Awake();

        if (!TryGetComponent(out BaseCharacter baseCharacter))
        {
            Debug.LogError($"(MovementStateMachine) Could not find a BaseCharacter on gameObject {name}. Unable to fetch CharacterData.");
            return;
        }

        Character = baseCharacter;

        if (Character.CharacterData != null) CharacterData = baseCharacter.CharacterData;
        else Debug.LogError($"(MovementStateMachine) No CharacterData assigned in character {this}.");

        if (TryGetComponent(out NetworkTransform networkTransform)) NetworkTransform = networkTransform;
        else Debug.LogWarning($"(MovementStateMachine) No NetworkTransform attached to character {this}");

        if (TryGetComponent(out NetworkStateMachine networkStateMachine)) _networkStateMachine = networkStateMachine;
        else Debug.LogError($"(MovementStateMachine) No StateMachine (PurrNet) attached to character {this}");

        if (TryGetComponent(out NavMeshAgent navMeshAgent)) NavMeshAgent = navMeshAgent;
        else Debug.LogError($"(MovementStateMachine) No NavMeshAgent attached to character {this}");

        if (TryGetComponent(out Rigidbody rigidbody)) Rigidbody = rigidbody;
        else Debug.LogError($"(MovementStateMachine) No Rigidbody attached to character {this}");

        if (TryGetComponent(out ColliderEvents colliderEvents)) ColliderEvents = colliderEvents;
        else Debug.LogError($"(MovementStateMachine) No ColliderEvents attached to character {this}");

        // find needed movement states in registry
        foreach (var state in StateRegistry.Values)
        {
            if (state is GroundedMovementState groundedState) { GroundedState = groundedState; continue; }
            if (state is AirMovementState airState) { AirState = airState; continue; }
            if (state is LockedMovementState lockedState) { LockedState = lockedState; continue; }
            if (state is SlideMovementState dashState) { DashState = dashState; continue; }
        }

        if (ColliderEvents != null)
        {
            ColliderEvents.CollisionEnter += HandleCollisionEnter;
        }

        OnStateEntered += HandleStateEntered;

        _networkStateMachine.onStateChanged += HandleNetworkStateChanged;
    }

    protected virtual void OnDestroy()
    {
        if (ColliderEvents != null)
        {
            ColliderEvents.CollisionEnter -= HandleCollisionEnter;
        }
    }

    protected override void Update()
    {
        base.Update();
        if (!_active) return;

        if (_baseMovementState == null) return;

        if (_baseMovementState.CanRotate) _baseMovementState.ApplyRotation(_lastNonZeroInputDirection);
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!_active) return;

        _processedColliders.Clear();

        if (_baseMovementState == null) return;

        _currentSpeed = _baseMovementState.GetUpdatedSpeed(_currentSpeed, _inputDirection);
        _currentVelocity = _baseMovementState.GetUpdatedVelocity(_currentSpeed, _inputDirection, _currentVelocity) + GetExternalVelocities();

        var finalVelocity = _currentVelocity + _baseMovementState.GetAdditionalVelocity(_inputDirection);
        _currentSpeed = new Vector3(finalVelocity.x, 0f, finalVelocity.z).magnitude; // exclude y axis for speed calculation

        _baseMovementState.ApplyVelocity(finalVelocity);
    }

    private Vector3 GetExternalVelocities()
    {
        var result = Vector3.zero;

        if (_queuedExternalVelocities.Count > 0)
        {
            foreach (var extVel in _queuedExternalVelocities)
            {
                result += extVel;
            }
            _queuedExternalVelocities.Clear();
        }

        return result;
    } 

    private void HandleStateEntered(State state)
    {
        if (Character != null && _debug) Debug.Log($"(MovementStateMachine) Character {Character} entered state {state.name} ({state.GetType()}).");

        if (state == null || state is not BaseMovementState baseMovementState) return;
        _baseMovementState = baseMovementState;

        // if this is the local player, push for syncing
        if (!Character.OwnerIsLocalPlayer) return;
        if (!state.TryGetComponent(out MovementStateNode stateNode))
        {
            Debug.LogError($"(MovementStateMachine) StateMachine transitioned to a state ({state.name}) that doesn't have a StateNode on it for syncing.");
            return;
        }

        if (_networkStateMachine.currentStateNode == stateNode) return;
        _networkStateMachine.SetState(stateNode);
    }
    private void HandleNetworkStateChanged(StateNode previousState, StateNode newState)
    {
        if (Character.OwnerIsLocalPlayer) return;

        if (!newState.TryGetComponent(out BaseMovementState baseMovementState))
        {
            Debug.Log($"(MovementStateMachine) NetworkStateMachine transitioned to a StateNode {newState.name} that doesn't have a BaseMovementState on it.");
            return;
        }

        ChangeState(baseMovementState);
    }


    private void HandleCollisionEnter(Collision collision)
    {
        if (_baseMovementState == null) return;

        if (_processedColliders.Contains(collision.collider)) return;
        _processedColliders.Add(collision.collider);
        _baseMovementState.HandleCollisionEnter(collision);
    }
}
