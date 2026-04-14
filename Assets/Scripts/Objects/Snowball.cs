using BlueMuffinGames.Utility;
using PurrNet.Prediction;
using UnityEngine;

[RequireComponent(typeof(ColliderEvents), typeof(PredictedRigidbody))]
public class Snowball : BaseObject
{
    [SerializeField] private Vector3 _initialVelocity = Vector3.forward + Vector3.up;

    private ColliderEvents _colliderEvents;
    private PredictedRigidbody _rb;
    private Collider _sourceCollider;

    public override void Initialize()
    {
        base.Initialize();

        _colliderEvents = GetComponent<ColliderEvents>();
        _rb = GetComponent<PredictedRigidbody>();

        _colliderEvents.TriggerEnter += HandleTriggerEnter;
    }

    public void SetSourceCollider(Collider sourceCollider)
    {
        _sourceCollider = sourceCollider;
    }

    public void ApplyInitialVelocity(Transform source)
    {
        if (_rb == null) return;

        _rb.linearVelocity = source.TransformDirection(_initialVelocity);
    }

    protected override void UnregisterEventHandlers()
    {
        base.UnregisterEventHandlers();

        _colliderEvents.TriggerEnter -= HandleTriggerEnter;
    }

    private void HandleTriggerEnter(Collider collider)
    {
        if (collider == _sourceCollider) return;

        PredictionManager.Destroy(gameObject);
    }
}
