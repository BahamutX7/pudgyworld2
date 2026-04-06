using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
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

    public Vector3 Position
    {
        get => transform.position;
        set => transform.position = value;
    }
    
    public bool IsInitialized { get; private set; } = false;

    public event Action Updated = delegate { };
    public event Action Released = delegate { };

    public Collider Collider { get; private set; }

    private ushort _id = 0;
    private byte _nextModuleId = 0;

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
    }

    public virtual void Release()
    {
        Released?.Invoke();

        ObjectManager.ReleaseObject(this);
        _id = 0; // make sure to reset after unregistering so that ObjectManager can see the original ID

        IsInitialized = false;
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
        if (!TryGetComponent(out ObjectNetworkID objectNetworkID)) return;

        if (objectNetworkID.isFullySpawned)
        {
            OnSpawned();
        }
        else
        {
            if (objectNetworkID.isServer) objectNetworkID.QueueOnSpawned(OnSpawned);
            else objectNetworkID.AwaitSync(OnSpawned);
        }
    }

    protected void OnSpawned()
    {
        if (!TryGetComponent(out ObjectNetworkID objectNetworkID)) return;
        
        if (_executedOnSpawned) return;
        if (objectNetworkID.isServer)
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

    #region Syncing
    #region Module System
    public byte GetModuleId()
    {
        byte result = _nextModuleId;
        _nextModuleId++;
        return result;
    }
    public void PullModulesFromServer()
    {
        for (byte i = 0; i < _nextModuleId; i++)
        {
            ModuleSyncManager.PullFromServer(new ModuleID(UID, i));
        }
    }
    public void UnregisterModules()
    {
        for (byte i = 0; i < _nextModuleId; i++)
        {
            ModuleSyncManager.UnregisterModuleAndListeners(new ModuleID(UID, i));
        }
    }
    protected bool TryGetModule<T>(byte localModuleId, out T module) where T : BaseObjectModule
    {
        module = null;
        return ModuleSyncManager.TryGetModule(new ModuleID(UID, localModuleId), out module);
    }
    #endregion

    #region Object State System
    public virtual ObjectState GetObjectState(bool significantOnly = true)
    {
        ObjectState objectState = new();
        
        return objectState;
    }
    public virtual void SetObjectState(ObjectState objectState, bool significantOnly = true)
    {
        
    }
    public async void PullStateFromServer(bool significantOnly = true)
    {
        SetObjectState(await ObjectManager.GetObjectState_Server(UID, significantOnly));
    }
    #endregion

    public void ResyncWithServer(ObjectState objectStateOverride = null, bool significantOnly = true)
    {
        PullModulesFromServer();
        if (objectStateOverride != null) SetObjectState(objectStateOverride, significantOnly);
        else PullStateFromServer();
    }
    #endregion
}
