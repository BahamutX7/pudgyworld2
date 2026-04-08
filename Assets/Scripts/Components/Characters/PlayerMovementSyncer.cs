using PurrNet;
using PurrNet.Packing;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerMovementSyncer : NetworkBehaviour
{
    private const int MAX_MOVEMENT_CONTEXT_PREDICTIONS = 100;

    [Header("Thresholds")]
    [SerializeField] private float _positionDifferenceThreshold = 3.0f;
    [SerializeField] private float _eulerAngleDifferenceThreshold = 30.0f;
    [SerializeField] private float _scaleDifferenceThreshold = 1.0f;
    [SerializeField] private float _velocityDifferenceThreshold = 5.0f;

    private SyncInput<InputContext> _inputContextSyncer = new SyncInput<InputContext>(default);
    private SyncVar<MovementContext> _validatedMovementContext = new SyncVar<MovementContext>(ownerAuth: false);

    private Player _player;

    private InputContext _localInputContext = new();
    private Dictionary<uint, MovementContext> _predictedMovementContexts;

    protected override void OnSpawned()
    {
        base.OnSpawned();

        // only sync input for the local player and the server
        if (!_player.OwnerIsLocalPlayer && !isServer)
        {
            _inputContextSyncer = null;
            _validatedMovementContext = null;

            if (TryGetComponent(out MovementStateMachine movementStateMachine))
            {
                movementStateMachine.enabled = false;
            }
            return;
        }
        
        // server doesn't write to Predicted MovementContexts or SyncInputs
        if (!isServer)
        {
            _predictedMovementContexts = new Dictionary<uint, MovementContext>();
            _player.PlayerInputIndexChanged += HandlePlayerInputIndexChanged;

            if (TryGetComponent(out NetworkTransform networkTransform))
            {
                networkTransform.enabled = false;
            }
        }

        RegisterInputEvents();
    }

    protected override void OnDespawned()
    {
        base.OnDespawned();

        if (!isServer) UnregisterClientInputHandlers(_player.PlayerInputIndex);
        UnregisterInputEvents();
    }

    private void Awake()
    {
        _player = GetComponent<Player>();
    }

    private void HandlePlayerInputIndexChanged(int old, int current)
    {
        UnregisterClientInputHandlers(old);
        RegisterClientInputHandlers(current);
    }

    private void UnregisterClientInputHandlers(int index)
    {
        if (index < 0 || index >= EventManager.InputEvents.PlayerInputEvents.Count) return;

        EventManager.InputEvents.PlayerInputEvents[index].Move -= HandleMoveDirectionChanged;
        EventManager.InputEvents.PlayerInputEvents[index].JumpPressed -= HandleJumpChanged;
        EventManager.InputEvents.PlayerInputEvents[index].SlidePressed -= HandleSlideChanged;
    }

    private void RegisterClientInputHandlers(int index)
    {
        if (index < 0 || index >= EventManager.InputEvents.PlayerInputEvents.Count) return;

        EventManager.InputEvents.PlayerInputEvents[index].Move += HandleMoveDirectionChanged;
        EventManager.InputEvents.PlayerInputEvents[index].JumpPressed += HandleJumpChanged;
        EventManager.InputEvents.PlayerInputEvents[index].SlidePressed += HandleSlideChanged;
    }

    private void UnregisterInputEvents()
    {
        if (isServer)
        {
            if (_inputContextSyncer != null) _inputContextSyncer.onChanged -= HandleInputContextSyncerChanged_Server;
        }
        else
        {
            if (_inputContextSyncer != null) NetworkManager.main.tickModule.onReliableTick -= OnTick;

            // only clients compare the validated MovementContext
            if (_validatedMovementContext != null) _validatedMovementContext.onChanged -= ProcessValidatedMovementContext;
        }
    }

    private void RegisterInputEvents()
    {
        if (isServer)
        {
            if (_inputContextSyncer != null) _inputContextSyncer.onChanged += HandleInputContextSyncerChanged_Server;
        }
        else
        {
            if (_inputContextSyncer != null) NetworkManager.main.tickModule.onReliableTick += OnTick;

            // only clients compare the validated MovementContext
            if (_validatedMovementContext != null) _validatedMovementContext.onChanged += ProcessValidatedMovementContext;
        }
    }

    private void OnTick()
    {
        _localInputContext.SetTick(NetworkManager.main.tickModule.syncedTick);
        _inputContextSyncer.value = _localInputContext;
        _inputContextSyncer.SetDirty();

        GenerateMovementContext(_localInputContext.tick);
    }

    private void HandleMoveDirectionChanged(Vector2 direction)
    {
        if (_localInputContext.inputDirection == direction) return;
        
        _player.MovementStateMachine?.SetInputDirection(direction);

        _localInputContext.SetInputDirection(direction);
    }

    private void HandleJumpChanged(bool pressed)
    {
        if (_localInputContext.jumpPressed == pressed) return;

        // don't allow jump if not grounded
        if (pressed && !_player.MovementStateMachine.IsGrounded) return;

        _player.MovementStateMachine?.SetJump(pressed);

        _localInputContext.SetJumpPressed(pressed);
    }

    private void HandleSlideChanged(bool pressed)
    {
        if (_localInputContext.slidePressed == pressed) return;

        _player.MovementStateMachine?.SetSlide(pressed);

        _localInputContext.SetSlidePressed(pressed);
    }

    private void HandleInputContextSyncerChanged_Server(InputContext newInputContext)
    {
        if (_player.MovementStateMachine == null)
        {
            Debug.LogError($"(PlayerMovementSyncer) Player's MovementStateMachine is not assigned");
            return;
        }
        
        _player.MovementStateMachine?.SetInputDirection(newInputContext.inputDirection);
        _player.MovementStateMachine?.SetJump(newInputContext.jumpPressed);
        _player.MovementStateMachine?.SetSlide(newInputContext.slidePressed);

        GenerateMovementContext(NetworkManager.main.tickModule.syncedTick);
        //GenerateMovementContext(newInputContext.tick);
    }

    private void GenerateMovementContext(uint tick)
    {
        // calculate new movement context AFTER changes are handled
        var currentContext = new MovementContext(
            tick,
            new TransformState(_player.transform),
            _player.MovementStateMachine.IndexOfCurrentState(),
            _player.MovementStateMachine.CurrentVelocity
        );

        if (isServer)
        {
            _validatedMovementContext.value = currentContext;
            _validatedMovementContext.SetDirty();
        }
        else
        {
            _predictedMovementContexts[currentContext.tick] = currentContext;
            while (_predictedMovementContexts.Count > MAX_MOVEMENT_CONTEXT_PREDICTIONS)
            {
                _predictedMovementContexts.Remove(_predictedMovementContexts.Keys.First());
            }
        }
    }

    private void ProcessValidatedMovementContext(MovementContext validatedContext)
    {
        if (!_predictedMovementContexts.TryGetValue(validatedContext.tick, out var predictedContext)) return;

        bool shouldClearPredictions = false;

        if (DifferenceExceedsThreshold(c => c.transformState.position, _positionDifferenceThreshold))
        {
            // perform position correction
            _player.transform.position = validatedContext.transformState.position; // TEMP teleport
            Debug.LogWarning($"(PlayerMovementSyncer) Corrected Position with Validated Position {validatedContext.transformState.position}");

            shouldClearPredictions = true;
        }
        
        if (DifferenceExceedsThreshold(c => c.transformState.eulerAngles, _eulerAngleDifferenceThreshold))
        {
            // perform euler angle correction
            _player.transform.eulerAngles = validatedContext.transformState.eulerAngles; // TEMP teleport
            Debug.LogWarning($"(PlayerMovementSyncer) Corrected Euler Angles with Validated Euler Angles {validatedContext.transformState.eulerAngles}");

            shouldClearPredictions = true;
        }
        
        if (DifferenceExceedsThreshold(c => c.transformState.scale, _scaleDifferenceThreshold))
        {
            // perform scale correction
            _player.transform.localScale = validatedContext.transformState.scale; // TEMP teleport
            Debug.LogWarning($"(PlayerMovementSyncer) Corrected Scale with Validated Scale {validatedContext.transformState.scale}");

            shouldClearPredictions = true;
        }
        
        if (DifferenceExceedsThreshold(c => c.currentVelocity, _velocityDifferenceThreshold))
        {
            // perform velocity correction
            _player.MovementStateMachine?.OverrideVelocity(validatedContext.currentVelocity); // TEMP teleport
            Debug.LogWarning($"(PlayerMovementSyncer) Corrected Velocity with Validated Velocity {validatedContext.currentVelocity}");

            shouldClearPredictions = true;
        }
        
        if (shouldClearPredictions)
        {
            // clear predictions to restart from the corrected context
            _predictedMovementContexts.Clear();
        }

        bool DifferenceExceedsThreshold(Func<MovementContext, Vector3> vector3ToCompare, float threshold)
        {
            return Vector3.Distance(vector3ToCompare(validatedContext), vector3ToCompare(predictedContext)) > threshold;
        }
    }

    private struct InputContext : IPackedAuto, IEquatable<InputContext>
    {
        public uint tick;
        public Vector2 inputDirection;
        public bool jumpPressed;
        public bool slidePressed;

        public bool Equals(InputContext other)
        {
            if (tick != other.tick) return false;
            if (inputDirection != other.inputDirection) return false;
            if (jumpPressed != other.jumpPressed) return false;
            if (slidePressed != other.slidePressed) return false;

            return true;
        }

        public void SetTick(uint tick) => this.tick = tick;
        public void SetInputDirection(Vector2 inputDirection) => this.inputDirection = inputDirection;
        public void SetJumpPressed(bool jumpPressed) => this.jumpPressed = jumpPressed;
        public void SetSlidePressed(bool slidePressed) => this.slidePressed = slidePressed;

        public override string ToString() => $"-----------INPUT CONTEXT-----------" +
            $"\nTick: {tick}" +
            $"\nInput Direction: {inputDirection}" +
            $"\nJump Pressed: {jumpPressed}" +
            $"\nSlide Pressed: {slidePressed}";
    }

    private struct MovementContext : IPackedAuto, IEquatable<MovementContext>
    {
        public readonly uint tick;
        public readonly TransformState transformState;
        public readonly int movementStateIndex;
        public readonly Vector3 currentVelocity;

        public MovementContext(uint tick, TransformState transformState, int movementStateIndex, Vector3 currentVelocity)
        {
            this.tick = tick;
            this.transformState = transformState;
            this.movementStateIndex = movementStateIndex;
            this.currentVelocity = currentVelocity;
        }

        public bool Equals(MovementContext other)
        {
            if (!transformState.Equals(other.transformState)) return false;
            if (movementStateIndex != other.movementStateIndex) return false;
            if (currentVelocity != other.currentVelocity) return false;

            return true;
        }

        public override string ToString() => $"-----------MOVEMENT CONTEXT-----------" +
            $"\nTick: {tick}" +
            $"\nTransform State: {transformState}" +
            $"\nMovement State Index: {movementStateIndex}" +
            $"\nCurrent Velocity: {currentVelocity}";
    }

}
