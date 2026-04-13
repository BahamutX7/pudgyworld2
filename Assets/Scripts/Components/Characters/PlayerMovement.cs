using BlueMuffinGames.Extensions;
using PurrNet;
using PurrNet.Prediction;
using System;
using UnityEngine;

[RequireComponent(typeof(Player), typeof(PredictedRigidbody))]
public class PlayerMovement : PredictedIdentity<PlayerMovement.Input, PlayerMovement.State>
{
    [Header("Movement")]
    [SerializeField] private float _rotationSpeed = 270f;
    [SerializeField] private float _walkSpeed = 5f;
    [SerializeField] private float _slideSpeed = 7.5f;
    [SerializeField] private float _acceleration = 20f;
    [SerializeField] private float _jumpForce = 3f;
    [SerializeField] private float _horizontalDamping = 10f;

    [Header("Ground Check")]
    [SerializeField] private float _raycastRange = 0.05f;
    [SerializeField] private float _startingHeight = 0.01f;
    [SerializeField] private LayerMask _raycastLayerMask;

    public event Action Jumped = delegate { };
    public event Action Landed = delegate { };

    private Player _player;
    private PredictedRigidbody _rb;

    private Input _localInputData = new();

    protected override void GetFinalInput(ref Input input)
    {
        if (_player.PlayerCamera == null) return;

        _localInputData.cameraForward = _player.PlayerCamera.Forward;
        _localInputData.cameraRight = _player.PlayerCamera.Right;

        input = _localInputData;
    }

    protected override void Simulate(Input input, ref State state, float delta)
    {
        if (!input.cameraForward.HasValue || !input.cameraRight.HasValue) return;

        var isGrounded = IsGrounded(state.currentPosition);
        var moveSpeed = isGrounded 
            ? input.slidePressed ? _slideSpeed : _walkSpeed
            : state.moveSpeed;
        
        var targetMoveDirection = GetTargetDirection(input.cameraForward.Value, input.cameraRight.Value, input.inputDirection);
        var targetVelocity = targetMoveDirection * moveSpeed;

        if (targetMoveDirection != Vector3.zero) _rb.MoveRotation(Quaternion.RotateTowards(Quaternion.Euler(0f, state.currentYRotation, 0f), Quaternion.LookRotation(targetMoveDirection), _rotationSpeed * delta));

        _rb.AddForce(targetVelocity * _acceleration);
        if (input.jumpRequested && isGrounded)
        {
            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
            Jumped?.Invoke();
        }

        // limit horizontal velocity
        var horizontal = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
        _rb.AddForce(-horizontal * _horizontalDamping); // counteract horizontal velocity to prevent sliding
        if (horizontal.magnitude > moveSpeed)
            _rb.linearVelocity = new Vector3(targetVelocity.x, _rb.linearVelocity.y, targetVelocity.z);
        var clampedHorizontal = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);

        // invoke events
        if (!state.isGrounded && isGrounded) Landed?.Invoke();

        // update state
        state.moveSpeed = moveSpeed;
        state.currentYRotation = _rb.transform.eulerAngles.y;
        state.currentHorizontalVelocity = clampedHorizontal;
        state.currentPosition = _rb.position;
        state.isGrounded = isGrounded;
        state.isSliding = isGrounded && input.slidePressed;

        // reset jump flag
        _localInputData.jumpRequested = false;
    }

    private Vector3 GetTargetDirection(Vector3 cameraForward, Vector3 cameraRight, Vector2 inputDirection)
    {
        Vector3 moveDirection = cameraForward * inputDirection.y + cameraRight * inputDirection.x;

        if (moveDirection.sqrMagnitude > 1f)
        {
            moveDirection.Normalize();
        }

        return moveDirection;
    }

    private bool IsGrounded(Vector3 currentPosition)
    {
        return Physics.Raycast(currentPosition + Vector3.up * _startingHeight, Vector3.down, _raycastRange, _raycastLayerMask);
    }

    private void Awake()
    {
        _player = GetComponent<Player>();
        _player.QueueOnInitialized(OnSpawned);

        _rb = GetComponent<PredictedRigidbody>();

        void OnSpawned()
        {
            // only sync input for the local player and the server
            if (!_player.OwnerIsLocalPlayer() && !isServer) return;

            // server doesn't write to Predicted MovementContexts or SyncInputs
            if (!isServer) RegisterClientInputHandlers();
        }
    }

    protected override void OnDestroy()
    {
        if (!isServer) UnregisterClientInputHandlers();
    }

    private void UnregisterClientInputHandlers()
    {
        if (EventManager.Instance == null) return;

        EventManager.InputEvents.Move -= HandleInputDirectionChanged;
        EventManager.InputEvents.JumpPressed -= HandleJumpChanged;
        EventManager.InputEvents.SlidePressed -= HandleSlideChanged;
    }

    private void RegisterClientInputHandlers()
    {
        if (EventManager.Instance == null) return;

        EventManager.InputEvents.Move += HandleInputDirectionChanged;
        EventManager.InputEvents.JumpPressed += HandleJumpChanged;
        EventManager.InputEvents.SlidePressed += HandleSlideChanged;
    }

    private void HandleInputDirectionChanged(Vector2 inputDirection)
    {
        _localInputData.inputDirection = inputDirection;
    }

    private void HandleJumpChanged(bool pressed)
    {
        _localInputData.jumpRequested |= pressed;
    }

    private void HandleSlideChanged(bool pressed)
    {
        _localInputData.slidePressed = pressed;
    }

    public struct Input : IPredictedData
    {
        public Vector2 inputDirection;
        public Vector3? cameraForward;
        public Vector3? cameraRight;
        public bool jumpRequested;
        public bool slidePressed;

        public bool Equals(Input other)
        {
            if (inputDirection != other.inputDirection) return false;
            if (cameraForward != other.cameraForward) return false;
            if (cameraRight != other.cameraRight) return false;
            if (jumpRequested != other.jumpRequested) return false;
            if (slidePressed != other.slidePressed) return false;

            return true;
        }

        public void Dispose() { }
    }

    public struct State : IPredictedData<State>
    {
        public float moveSpeed;
        public float currentYRotation;
        public Vector3 currentHorizontalVelocity;
        public Vector3 currentPosition;
        public bool isGrounded;
        public bool isSliding;

        public void Dispose() { }
    }
}


