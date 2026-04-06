using BlueMuffinGames.Utility;
using PurrNet;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshCollider), typeof(Rigidbody))]
[RequireComponent(typeof(NetworkTransform), typeof(ColliderEvents))]
[RequireComponent(typeof(ObservableTransform))]
public class Ragdoll : BaseMisc
{
    private const string INIT_HORI_SPEED = "initial_horizontal_speed";
    private const string INIT_VERT_SPEED = "initial_vertical_speed";

    public bool HasObject => _thrownObj != null;
    public BaseCharacter Source => _source;
    public BaseObject ThrownObject => _thrownObj;
    public MeshCollider MeshCollider => _meshCollider;
    public Rigidbody Rigidbody => _rigidbody;

    private MeshCollider _meshCollider;
    private Rigidbody _rigidbody;
    private NetworkTransform _networkTransform;
    private ColliderEvents _colliderEvents;
    private ObservableTransform _observableTransform;

    private float _initialHorizontalSpeed = 0f;
    private float _initialVerticalSpeed = 0f;

    private BaseCharacter _source;
    private BaseObject _thrownObj;

    private HashSet<Collider> _processedColliders = new();

    private bool _objIsCharacter = false;
    private bool _allowSourceCollision = false;

    public void InitializeThrow(BaseCharacter source, BaseObject thrownObj, ThrowContext context, float yRotation)
    {
        if (thrownObj == null) { Debug.LogError($"(Ragdoll) Passed in thrown object is null."); return; }
        if (!thrownObj.transform.TryGetMesh(out Mesh mesh, out Vector3 size, nestedLevelsToCheck: 2)) { Debug.LogError($"(Ragdoll) Failed to find a mesh on the thrown object {thrownObj.UID}"); return; }
        if (mesh == null) { Debug.LogError($"(Ragdoll) The found mesh is null"); return; }

        _source = source;
        _thrownObj = thrownObj;

        // return ragdoll early if _thrownObj is a character
        if (_thrownObj is BaseCharacter)
        {
            RagdollManager.ReturnRagdoll(this);
            return;
        }

        SetFreeze(false);

        if (thrownObj.TryGetComponent(out Collider collider)) collider.enabled = false;
        _meshCollider.enabled = true; // must enable the collider before assigning sharedMesh
        _meshCollider.sharedMesh = mesh;

        _networkTransform.ClearInterpolation(context.startPosition, Quaternion.Euler(Vector3.up * yRotation), Vector3.one);
        transform.SetParent(null, true);

        ParentObject(_thrownObj);

        RegisterColliderEvents();

        _rigidbody.linearVelocity = context.initialVelocity;

        if (_meshCollider.sharedMesh == null) Debug.LogError($"(Ragdoll) SharedMesh is null. \nRagdoll {UID}\nObject {ThrownObject.UID}\nMesh {mesh?.name ?? "null"}");
    }

    public void ParentObject(BaseObject obj)
    {
        _thrownObj = obj;
        obj.transform.SetParent(transform, true);
        obj.transform.localPosition = Vector3.zero;
        if (_thrownObj is not BaseCharacter) obj.transform.localRotation = Quaternion.identity;
    }

    public Vector3 GetInitialVelocity(BaseCharacter source)
    {
        return source.MovementStateMachine.CurrentVelocity + source.transform.TransformDirection(Vector3.forward) * _initialHorizontalSpeed + Vector3.up * _initialVerticalSpeed;
    }

    public override void Initialize()
    {
        base.Initialize();

        _meshCollider = GetComponent<MeshCollider>();
        _rigidbody = GetComponent<Rigidbody>();
        _networkTransform = GetComponent<NetworkTransform>();
        _colliderEvents = GetComponent<ColliderEvents>();
        _observableTransform = GetComponent<ObservableTransform>();

        if (!Data.TryGetFloat(INIT_HORI_SPEED, out _initialHorizontalSpeed)) Debug.LogWarning($"(Ragdoll) Data parameter {INIT_HORI_SPEED} is not defined in {Data.PrefabID}.");
        if (!Data.TryGetFloat(INIT_VERT_SPEED, out _initialVerticalSpeed)) Debug.LogWarning($"(Ragdoll) Data parameter {INIT_VERT_SPEED} is not defined in {Data.PrefabID}.");
        SetFreeze(true);
    }

    public void ResetRagdoll()
    {
        _source = null;
        _thrownObj = null;

        _objIsCharacter = false;
        _allowSourceCollision = false;

        _meshCollider.sharedMesh = default;
        _meshCollider.enabled = false;

        UnregisterColliderEvents();
        SetFreeze(true);

        _processedColliders.Clear();
    }

    public override ObjectState GetObjectState(bool significantOnly = true)
    {
        var result = base.GetObjectState(significantOnly);
        if (HasObject) result.Add(new RagdollState(Source, this));
        return result;
    }

    public override void SetObjectState(ObjectState objectState, bool significantOnly = true)
    {
        base.SetObjectState(objectState, significantOnly);
        if (!objectState.TryGetState(out RagdollState ragdollState)) return;

        if (ragdollState.thrownObjectUID > 0)
        {
            if (!ObjectManager.TryGetObject(ragdollState.thrownObjectUID, out BaseObject thrownObject)) return;

            if (!thrownObject.transform.TryGetMesh(out Mesh mesh, out Vector3 size, nestedLevelsToCheck: 2)) { Debug.LogError($"(Ragdoll) Failed to find a mesh on the thrown object {thrownObject.UID}"); return; }
            _meshCollider.sharedMesh = mesh;
            _meshCollider.enabled = true;

            ParentObject(thrownObject);
        }

        if (ragdollState.sourceUID > 0 && ObjectManager.TryGetObject(ragdollState.sourceUID, out BaseObject sourceObj) && sourceObj is BaseCharacter castedSource)
        {
            _source = castedSource;
        }
        
        if (Source != null && Source.OwnerIsLocalPlayer)
        {
            transform.ApplyTransformState(ragdollState.ragdollTransformState);
            Rigidbody.linearVelocity = ragdollState.ragdollRigidbodyLinearVelocity;
            Rigidbody.angularVelocity = ragdollState.ragdollRigidbodyAngularVelocity;
        }
    }

    private void RegisterColliderEvents()
    {
        _colliderEvents.CollisionEnter += HandleCollisionEnter;
        _colliderEvents.CollisionExit += HandleCollisionExit;
    }

    private void UnregisterColliderEvents()
    {
        _colliderEvents.CollisionEnter -= HandleCollisionEnter;
        _colliderEvents.CollisionExit -= HandleCollisionExit;
    }

    private void SetFreeze(bool freeze)
    {
        if (!_objIsCharacter) _rigidbody.constraints = freeze ? RigidbodyConstraints.FreezeAll : RigidbodyConstraints.None;
    }

    private void FixedUpdate()
    {
        _processedColliders.Clear();
    }

    private void HandleCollisionEnter(Collision collision)
    {
        if (_processedColliders.Contains(collision.collider)) return;
        _processedColliders.Add(collision.collider);

        if (_thrownObj == null) return;
        
    }

    private void HandleCollisionExit(Collision collision)
    {
        if (_thrownObj == null) return;
        if (!_allowSourceCollision && collision.collider.TryGetComponent(out BaseObject otherObj) && otherObj.UID == Source.UID)
        {
            _allowSourceCollision = true;
        }
        
    }

}
