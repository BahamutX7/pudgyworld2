using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Follow")]
    [SerializeField] private float _moveSpeed = 8f;

    [Header("Rotation")]
    [SerializeField] private float _mouseSensitivityX = 180f;
    [SerializeField] private float _mouseSensitivityY = 120f;
    [SerializeField] private float _minPitch = -35f;
    [SerializeField] private float _maxPitch = 60f;

    [Header("Auto Rotation")]
    [SerializeField] private float _autoYawRotationSpeed = 180f;

    private Player _player;
    private Transform _referencePoint;

    private float _currentYaw;
    private float _currentPitch;

    private Vector2 _unhandledlookDelta;
    private bool _rotateCameraManually;

    public Vector3 PlanarForward
    {
        get
        {
            Vector3 forward = Quaternion.Euler(0f, _currentYaw, 0f) * Vector3.forward;
            return forward.normalized;
        }
    }

    public Vector3 PlanarRight
    {
        get
        {
            Vector3 right = Quaternion.Euler(0f, _currentYaw, 0f) * Vector3.right;
            return right.normalized;
        }
    }

    private void Start()
    {
        if (EventManager.Instance != null)
        {
            EventManager.ClientEvents.LocalPlayerSpawned += HandleLocalPlayerSpawned;
        }
    }

    private void OnDestroy()
    {
        if (EventManager.Instance != null)
        {
            EventManager.ClientEvents.LocalPlayerSpawned -= HandleLocalPlayerSpawned;

            EventManager.InputEvents.RotateCameraPressed -= HandleRotateCameraPressed;
            EventManager.InputEvents.Look -= HandleLook;
        }
    }

    private void LateUpdate()
    {
        if (_referencePoint == null) return;

        UpdateInternalRotation();
        UpdatePositionAndRotation();
    }

    private void UpdateInternalRotation()
    {
        if (_rotateCameraManually)
        {
            if (_unhandledlookDelta == Vector2.zero) return;

            _currentYaw += _unhandledlookDelta.x * _mouseSensitivityX * Time.deltaTime;
            _currentPitch -= _unhandledlookDelta.y * _mouseSensitivityY * Time.deltaTime;
            _currentPitch = Mathf.Clamp(_currentPitch, _minPitch, _maxPitch);

            _unhandledlookDelta = Vector2.zero;
        }
        else if (_player.MovementStateMachine.CurrentSpeed > 0f)
        {
            float targetYaw = _referencePoint.eulerAngles.y;

            _currentYaw = Mathf.MoveTowardsAngle(
                _currentYaw,
                targetYaw,
                _autoYawRotationSpeed * Time.deltaTime
            );
        }
    }

    private void UpdatePositionAndRotation()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            _referencePoint.position,
            _moveSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Euler(_currentPitch, _currentYaw, 0f);
    }

    private void HandleLocalPlayerSpawned(Player player)
    {
        _player = player;
        _referencePoint = player.CameraReferencePoint;

        Vector3 euler = transform.eulerAngles;
        _currentYaw = euler.y;
        _currentPitch = euler.x;

        _player.MovementSyncer?.AssignCamera(this);

        EventManager.InputEvents.RotateCameraPressed += HandleRotateCameraPressed;
        EventManager.InputEvents.Look += HandleLook;
    }

    private void HandleLook(Vector2 delta)
    {
        _unhandledlookDelta = delta;
    }

    private void HandleRotateCameraPressed(bool pressed)
    {
        _rotateCameraManually = pressed;
    }
}