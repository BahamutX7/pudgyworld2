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

    public PlayerMovement Movement { get; private set; }
    public PlayerCamera Camera { get; private set; }
    public PlayerAnimator Animator { get; private set; }
    public Collider Collider { get; private set; }

    private Input _localInput = new();

    public override void Initialize()
    {
        base.Initialize();

        Movement = GetComponent<PlayerMovement>();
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
        Camera = playerCamera;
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
        Animator?.SetOverrideTrigger(PlayerAnimator.THROW_TRIGGER, _throwSnowballAnimationDuration);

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
