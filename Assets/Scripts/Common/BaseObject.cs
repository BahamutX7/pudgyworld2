using PurrNet;
using System;
using UnityEngine;

public abstract class BaseObject : MonoBehaviour
{
    public abstract ObjectData Data { get; }
    public ushort UID
    {
        get => _id;
        set
        {
            if (_id > 0) { Debug.LogError("(BaseObject) Cannot change the ID of an object after it has been initialized."); return; }
            _id = value;
        }
    }

    public ObjectID ObjectID => new ObjectID(this);
    public PlayerID? Owner { get; private set; }

    public Vector3 Position
    {
        get => transform.position;
        set => transform.position = value;
    }

    public event Action Initialized = delegate { };
    public bool IsInitialized { get; private set; } = false;

    public event Action Updated = delegate { };
    public event Action Released = delegate { };

    public Collider Collider { get; private set; }

    private ushort _id = 0;

    private bool _executedOnSpawned = false;

    public virtual void Initialize()
    {
        foreach(var component in GetComponents<BaseObjectComponent>())
        {
            component.Initialize(this);
        }

        Collider = GetComponent<Collider>();

        if (EventManager.Instance != null) RegisterEventHandlers();
        IsInitialized = true;
        Initialized?.Invoke();
    }

    public virtual void Release()
    {
        Released?.Invoke();

        ObjectManager.ReleaseObject(this);
        _id = 0; // make sure to reset after unregistering so that ObjectManager can see the original ID

        IsInitialized = false;
    }

    public void QueueOnInitialized(Action action)
    {
        if (IsInitialized) action?.Invoke();
        else Initialized += action;
    }

    public void GiveOwnership(PlayerID? owner)
    {
        Owner = owner;
        foreach (var component in GetComponents<NetworkBehaviour>())
        {
            component.GiveOwnership(owner);
        }
    }

    public void SetDirty() => Updated?.Invoke();

    public override string ToString() => $"{Data.DisplayName} ({UID})";

    protected bool TryGetData<T>(out T data) where T : ObjectData
    {
        data = null;
        if (Data is T casted)
        {
            data = casted;
            return data != null;
        }
        return false;
    }

    protected virtual void RegisterEventHandlers() { }
    protected virtual void UnregisterEventHandlers() { }

    protected virtual void Start()
    {
        // ensure this object is registered in ObjectManager
        // this is for objects that have a NetworkBehaviour that cause it to automatically be spawned
        if (TryGetComponent(out ObjectNetworkID objectNetworkID))
        {
            if (objectNetworkID.IsReady)
            {
                OnSpawned();
            }
            else
            {
                if (NetworkManager.main.isServer) objectNetworkID.QueueOnSpawned(OnSpawned);
                else objectNetworkID.AwaitSync(OnSpawned);
            }
        }
    }

    protected void OnSpawned()
    {
        if (!TryGetComponent(out ObjectNetworkID objectNetworkID)) return;
        
        if (_executedOnSpawned) return;
        if (NetworkManager.main.isServer)
        {
            ObjectManager.EnsureObjectIsRegistered(this, designateUID: true);
            objectNetworkID.UID = UID;
        }
        else
        {
            UID = objectNetworkID.UID;
            if (UID != 0)
            {
                ObjectManager.EnsureObjectIsRegistered(this);
            }
            else
            {
                objectNetworkID.AwaitSync(OnSpawned);
                return;
            }
        }
        _executedOnSpawned = true;
    }

    protected virtual void Awake() { }

    

    private void OnDestroy()
    {
        if (EventManager.Instance != null) UnregisterEventHandlers();
    }
}
