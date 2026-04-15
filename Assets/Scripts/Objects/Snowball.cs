using BlueMuffinGames.Utility;
using PurrNet.Prediction;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ColliderEvents), typeof(PredictedRigidbody))]
public class Snowball : BaseObject
{
    [SerializeField] private Vector3 _initialVelocity = Vector3.forward + Vector3.up;

    private ColliderEvents _colliderEvents;
    private PredictedRigidbody _rb;

    private Player _source;
    private Collider _sourceCollider;

    private HashSet<Collider> _processedColliders = new();
    private bool _isActive = false;

    public override void Initialize()
    {
        base.Initialize();

        _processedColliders.Clear();

        _colliderEvents = GetComponent<ColliderEvents>();
        _rb = GetComponent<PredictedRigidbody>();

        _colliderEvents.TriggerEnter += HandleTriggerEnter;
    }

    public void SetSource(Player player)
    {
        _source = player;
        _sourceCollider = player.Collider;
    }

    public void ApplyInitialVelocity(Transform source)
    {
        if (_rb == null) return;

        _rb.linearVelocity = source.TransformDirection(_initialVelocity);

        _isActive = true;
    }

    protected override void UnregisterEventHandlers()
    {
        base.UnregisterEventHandlers();

        _colliderEvents.TriggerEnter -= HandleTriggerEnter;
    }

    private void HandleTriggerEnter(Collider collider)
    {
        if (!_isActive) return;
        if (_processedColliders.Contains(collider)) return;
        if (collider == _sourceCollider) return;

        _processedColliders.Add(collider);
        _isActive = false;

        if (_source.OwnerIsLocalPlayer() && EventManager.Instance != null) EventManager.PlayerEvents.OnSnowballHit(); 
        PredictionManager.Destroy(gameObject);
    }
}
