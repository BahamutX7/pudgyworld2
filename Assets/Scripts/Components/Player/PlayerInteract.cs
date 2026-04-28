using PurrNet.Prediction;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Player))]
public class PlayerInteract : PredictedIdentity<PlayerInteract.Input, PlayerInteract.State>
{
    [SerializeField] private float _maxInteractDistance = 7.5f;
    [SerializeField] private LayerMask _interactionMask;

    private Player _player;
    private Input _localInput;

    protected override void GetFinalInput(ref Input input)
    {
        input = _localInput;
    }

    protected override void SanitizeInput(ref Input input)
    {
        if (!input.HasRay()) return;

        input.origin = Vector3.ClampMagnitude(input.origin.Value - transform.position, PlayerCamera.MAX_DISTANCE_FROM_REFERENCE_POINT) + transform.position;
    }

    protected override void Simulate(Input input, ref State state, float delta)
    {
        if (!input.HasRay()) return;

        if (Physics.Raycast(input.origin.Value, input.direction.Value, out var hitInfo, _maxInteractDistance, _interactionMask) &&
            hitInfo.collider != null &&
            hitInfo.collider.TryGetComponent(out IInteractable interactable) &&
            interactable.AllowInteract(_player)
        )
        {
            interactable.Interact(_player);
        }
        
        _localInput.origin = null;
        _localInput.direction = null;
    }

    private void Awake()
    {
        _player = GetComponent<Player>();

        if (EventManager.Instance == null) return;

        EventManager.InputEvents.Interact += HandleInteract;
    }

    protected override void OnDestroy()
    {
        if (EventManager.Instance == null) return;

        EventManager.InputEvents.Interact -= HandleInteract;
    }

    private void HandleInteract()
    {
        if (_player == null || _player.Camera == null) return;
        if (_player.PlayerMovement != null && (!_player.PlayerMovement.CurrentMovementState?.CanInteract ?? false)) return;
        if (_localInput.HasRay()) return;

        _localInput.origin = _player.Camera.transform.position;
        _localInput.direction = _player.Camera.ScreenPointToRay(Mouse.current.position.value).direction;
    }

    public struct Input : IPredictedData
    {
        public Vector3? origin;
        public Vector3? direction;

        public bool HasRay() => origin.HasValue && direction.HasValue;

        public void Dispose() { }
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose() { }
    }
}
