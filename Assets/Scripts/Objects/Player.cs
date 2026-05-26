using PurrNet.Prediction;
using System;
using UnityEngine;

public class Player : BaseObject<Player.Input, Player.State>
{
    [SerializeField] private Transform _handTransform;
    [SerializeField] private Transform _cameraReferencePoint;

    [Header("Throwing Snowballs")]
    [SerializeField] private GameObject _snowballPrefab;
    [SerializeField] private float _throwSnowballAnimationDuration = 1.0f;
    [SerializeField] private float _throwCooldown = 1f;

    [Header("Traits")]
    [SerializeField] private Transform _armatureRootBone;

    public Transform CameraReferencePoint => _cameraReferencePoint;
    public Transform ArmatureRootBone => _armatureRootBone;
    public Camera Camera => PlayerCamera != null ? PlayerCamera.Camera : null;

    public PlayerMovement PlayerMovement { get; private set; }
    public PredictedRigidbody PredictedRigidbody { get; private set; }
    public PlayerCamera PlayerCamera { get; private set; }
    public PlayerAnimator Animator { get; private set; }
    public Collider Collider { get; private set; }

    #region Events
    public event Action<string> AnimationTriggerRequested = delegate { };
    public event Action<string, float> OverrideAnimationTriggerRequested = delegate { };
    public event Action<FishingStep[]> StartedFishing = delegate { };
    public event Action ReturnToDefaultStateRequested = delegate { };
    public void RequestAnimationTrigger(string trigger) => AnimationTriggerRequested?.Invoke(trigger);
    public void RequestOverrideAnimationTrigger(string trigger, float duration) => OverrideAnimationTriggerRequested?.Invoke(trigger, duration);
    public void OnStartedFishing(FishingStep[] sequence) => StartedFishing?.Invoke(sequence);
    public void RequestReturnToDefaultState() => ReturnToDefaultStateRequested?.Invoke();
    #endregion

    private Input _localInput = new();

    public override void Initialize()
    {
        base.Initialize();

        PlayerMovement = GetComponent<PlayerMovement>();
        PredictedRigidbody = GetComponent<PredictedRigidbody>();
        Animator = GetComponent<PlayerAnimator>();
        Collider = GetComponent<Collider>();

        if (this.OwnerIsLocalPlayer())
        {
            EventManager.ClientEvents.OnLocalPlayerSpawned(this);

            EventManager.InputEvents.ThrowSnowballPressed += HandleThrowSnowballPressed;
        }
    }

    public void AssignCamera(PlayerCamera playerCamera)
    {
        PlayerCamera = playerCamera;
    }

    protected override void GetFinalInput(ref Input input)
    {
        input = _localInput;
    }

    protected override void Simulate(Input input, ref State state, float delta)
    {
        if (input.throwSnowballRequested && state.throwSnowballCooldown <= 0f)
        {
            state.throwSnowballCooldown = _throwCooldown;

            ThrowSnowball();
        }

        _localInput.throwSnowballRequested = false;

        state.throwSnowballCooldown = Mathf.MoveTowards(state.throwSnowballCooldown, 0f, delta);
    }

    private void ThrowSnowball()
    {
        RequestOverrideAnimationTrigger(AnimationTriggerConstants.THROW_TRIGGER, _throwSnowballAnimationDuration);

        var origin = _handTransform ?? transform;

        if (!PredictionManager.TryCreate(_snowballPrefab, out GameObject newInstance, owner: owner, position: origin.position)) return;
        if (!newInstance.TryGetComponent(out Snowball snowball)) return;

        snowball.SetSource(this);
        snowball.ApplyInitialVelocity(transform);

    }

    private void HandleThrowSnowballPressed(bool pressed)
    {
        _localInput.throwSnowballRequested |= pressed;
    }

    public struct Input : IPredictedData
    {
        public bool throwSnowballRequested;

        public void Dispose() { }
    }

    public struct State : IPredictedData<State>
    {
        public float throwSnowballCooldown;

        public void Dispose() { }
    }
}
