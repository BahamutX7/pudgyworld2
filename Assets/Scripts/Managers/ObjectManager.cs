using BlueMuffinGames.Extensions;
using BlueMuffinGames.Utility;
using PurrNet;
using PurrNet.Packing;
using PurrNet.Prediction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class ObjectManager : NetworkBehaviour
{
    public const int MAX_POOLED_OBJECTS_PER_ID = 10;

    public static ObjectManager Instance { get; private set; }
    public static IReadOnlyList<BaseObject> CharacterList => Instance._characterList;
    private static Dictionary<ushort, BaseObject> ObjectRegistry => Instance._objectRegistry;

    [SerializeField] private Transform _pooledObjectHolder;

    private Dictionary<ushort, BaseObject> _objectRegistry = new();
    private Dictionary<string, List<BaseObject>> _objectPool = new();
    private List<BaseObject> _characterList = new();

    private ushort _smallestFreeId = 1;
    private HashSet<ushort> _releasedIds = new();

    private Dictionary<ushort, List<Action>> _actionsAwaitingRegister = new();

    public static bool TrySpawnObject_Server(SpawnObjectArgs args, out BaseObject baseObject, PlayerID? owner = null)
    {
        baseObject = null;
        if (!Instance.isServer) return false;

        baseObject = GetInstance(args, owner: owner);

        if (!baseObject.TryGetComponent(out NetworkBehaviour _) &&
            !baseObject.TryGetComponent(out PredictedIdentity _)) 
            SpawnObject_Clients(baseObject.UID, args, owner);

        return true;
    }

    public static void EnsureObjectIsRegistered(BaseObject obj, bool designateUID = false)
    {
        if (obj == null) return;

        if (!designateUID)
        {
            if (obj.UID == 0) { Debug.LogError("(ObjectManager) Tried to ensure an object with a UID of 0 is registered."); return; }
            if (ObjectRegistry.ContainsKey(obj.UID)) return;
        }
        else if (obj.UID == 0)
        {
            obj.UID = GetID();
        }

        RegisterObject(obj);
        Debug.Log($"(ObjectManager) Manually ensured object {obj} is registered with UID {obj.UID}");
    }

    public static void ReleaseObject(BaseObject obj, bool fromServer = false)
    {
        if (Instance == null) return;
        if (obj == null)
        {
            Debug.Log($"(ObjectManager) Tried to release a destroyed object.");
            return;
        }
        
        // hide 
        obj.gameObject.SetActive(false);

        if (fromServer || Instance.isServer)
        {
            bool isPredicted = obj.gameObject.TryGetComponent(out PredictedIdentity _);
            bool isNetworked = obj.gameObject.TryGetComponent(out NetworkBehaviour _);

            // update released unique ids
            Instance._releasedIds.Add(obj.UID);

            // update registry
            ObjectRegistry.Remove(obj.UID);
            Instance._characterList.Remove(obj);

            if (!isPredicted)
            {
                if (!isNetworked)
                {
                    // add it to the object pool
                    if (Instance._objectPool.TryGetValue(obj.Data.PrefabID, out var list))
                    {
                        if (list.Count >= MAX_POOLED_OBJECTS_PER_ID) Destroy(obj.gameObject);
                        else list.Add(obj);
                    }
                    else Instance._objectPool[obj.Data.PrefabID] = new() { obj };
                    obj.transform.SetParent(Instance._pooledObjectHolder ?? Instance.transform);
                }
                else
                {
                    if (!obj.gameObject.TryGetComponent<ObjectNetworkID>(out _)) Debug.LogWarning($"(ObjectManager) The object {obj} is networked, but doesn't have an ObjectNetworkID. Consider adding one for UID syncing.");
                }

                // destroy it or release it on observers
                if (Instance.isServer)
                {
                    if (isNetworked) Destroy(obj.gameObject);
                    ReleaseObject_Clients(obj.UID);
                }
            }
            else
            {
                PredictionManagerReferencer.Instance.hierarchy.Delete(obj.gameObject);
            }
            
        }
    }

    public static bool TryGetObject(ushort uid, out BaseObject obj, bool setActive = true, bool silentFailure = false, Action awaitObjectRegisterOnFailure = null)
    {
        obj = null;
        if (Instance == null) return false;
        if (!silentFailure && !ObjectRegistry.ContainsKey(uid)) { Debug.LogError($"(ObjectManager) ObjectRegistry does not contain the UID {uid}"); return false; }
        if (!ObjectRegistry.TryGetValue(uid, out obj))
        {
            if (awaitObjectRegisterOnFailure != null) AwaitObjectRegister(uid, awaitObjectRegisterOnFailure);
            return false;
        }
        if (setActive) obj.gameObject.SetActive(true);
        if (obj.UID == 0) obj.UID = uid;
        return true;
    }

    public static void AwaitObjectRegister(ushort uid, Action onRegister)
    {
        if (Instance == null) return;
        if (ObjectRegistry.ContainsKey(uid)) { Debug.LogError($"(ObjectManager) Tried to await the registry of an already registered object: {uid}"); return; }

        if (Instance._actionsAwaitingRegister.TryGetValue(uid, out var list))
        {
            list.Add(onRegister);
        }
        else Instance._actionsAwaitingRegister[uid] = new() { onRegister };
    }

    public static List<ObjectID> GetAllRegisteredObjects()
    {
        List<ObjectID> list = new List<ObjectID>();
        foreach(var pair in ObjectRegistry)
        {
            if (!pair.Value.TryGetComponent(out NetworkBehaviour _)) list.Add(pair.Value.ObjectID);
        }
        return list;
    }

    public static async Task SetAllRegisteredObjectsAsync(List<ObjectID> list, ProgressTracker progressTracker = null)
    {
        if (progressTracker == null) progressTracker = new();

        ProgressTracker spawnObjectsTracker = new ProgressTracker();
        ProgressTracker processTransformStatesTracker = new ProgressTracker();
        progressTracker.TrackSubprocesses(spawnObjectsTracker, processTransformStatesTracker);

        List<(BaseObject obj, TransformState transformState)> objectTransformStatesToProcess = new();

        await spawnObjectsTracker.AwaitableTrackedForLoop(list, (i, objectId) =>
        {
            string id = RegistryManager.IndexToId[objectId.prefabIndex];
            BaseObject newInstance = GetInstance(new SpawnObjectArgs(id), objectId.uid);
            objectTransformStatesToProcess.Add((newInstance, objectId.transformState));
        });

        await processTransformStatesTracker.AwaitableTrackedForLoop(objectTransformStatesToProcess, (i, pair) =>
        {
            pair.obj.transform.ApplyTransformState(pair.transformState);
        });
    }

    [ObserversRpc(requireServer: true)]
    private static void SpawnObject_Clients(ushort uid, SpawnObjectArgs args, PlayerID? owner = null)
    {
        if (Instance.isServer) return;
        if (ObjectRegistry.ContainsKey(uid)) { Debug.LogError("(ObjectManager) Object Registry is trying to register an already taken ID."); return; }

        BaseObject baseObject = GetInstance(args, uid, owner);

        // ensure unique ids are updated
        if (uid >= Instance._smallestFreeId) Instance._smallestFreeId = (ushort)(uid + 1);
        Instance._releasedIds.Remove(uid);
    }

    [ObserversRpc(requireServer: true)]
    private static void RegisterPrediction_Clients(PredictedObjectID predictedObjectID, ushort uid, PlayerID? owner = null)
    {
        if (Instance.isServer) return;
        if (ObjectRegistry.ContainsKey(uid)) return;

        if (!PredictionManagerReferencer.Instance.isFullySpawned)
        {
            PredictionManagerReferencer.Instance.QueueOnSpawned(Register);
        }
        else Register();

        void Register()
        {
            if (!predictedObjectID.TryGetGameObject(PredictionManagerReferencer.Instance, out GameObject gameObject))
            {
                Debug.LogError($"(ObjectManager) Failed to register prediction {predictedObjectID} to UID {uid}");
                return;
            }

            if (gameObject.TryGetComponent(out BaseObject baseObject))
            {
                baseObject.UID = uid;
                baseObject.GiveOwnership(owner);
                EnsureObjectIsRegistered(baseObject);
            }
        }
        
    }

    [ObserversRpc(requireServer: true)]
    private static void ReleaseObject_Clients(ushort uid)
    {
        if (Instance.isServer) return;
        if (!ObjectRegistry.TryGetValue(uid, out BaseObject baseObject)) { Debug.LogError($"(ObjectManager) Failed to resolve object {uid} for release."); return; }
        ReleaseObject(baseObject, fromServer: true);
    }

    private static BaseObject GetInstance(SpawnObjectArgs args, ushort uid = 0, PlayerID? owner = null)
    {
        BaseObject baseObject = null;
        PredictedObjectID? predictedObjectID = null;

        if (Instance._objectPool.TryGetValue(args.id, out var list))
        {
            baseObject = list.First();
            if (list.Count == 1) Instance._objectPool.Remove(args.id);

            baseObject.gameObject.SetActive(true);
        }
        else
        {
            if (!RegistryManager.TryGetRegisteredObject(args.id, out BaseObject prefab)) return null;

            if (!prefab.TryGetComponent(out PredictedIdentity predictedComponent)) baseObject = Instantiate(prefab);
            else
            {
                predictedObjectID = PredictionManagerReferencer.Instance.hierarchy.Create(prefab.gameObject, owner);
                if (!predictedObjectID.Value.TryGetComponent(PredictionManagerReferencer.Instance, out BaseObject newBaseObject))
                {
                    Debug.LogError($"(ObjectManager) The spawned object with PrefabID {args.id} has a PredictedIdentity component but no BaseObject component.");
                    return null;
                }

                baseObject = newBaseObject;
            }
        }

        baseObject.UID = uid != 0 ? uid : GetID();
        baseObject.GiveOwnership(owner);

        if (ObjectRegistry.TryGetValue(baseObject.UID, out BaseObject old)) Debug.LogWarning($"(ObjectManager) Overwriting Object {old} to Object {baseObject}...");

        RegisterObject(baseObject);
        if (Instance.isServer && predictedObjectID.HasValue) RegisterPrediction_Clients(predictedObjectID.Value, baseObject.UID, owner);

        return baseObject;
    }

    private static ushort GetID()
    {
        ushort result = 0;
        if (Instance._releasedIds.Count > 0)
        {
            result = Instance._releasedIds.First();
            Instance._releasedIds.Remove(result);
            return result;
        }

        do
        {
            result = Instance._smallestFreeId;
            Instance._smallestFreeId++;
        }
        while (ObjectRegistry.ContainsKey(result));
        
        return result;
    }

    private static void RegisterObject(BaseObject baseObject)
    {
        ObjectRegistry[baseObject.UID] = baseObject;

        if (baseObject is BaseCharacter) Instance._characterList.Add(baseObject);

        if (!baseObject.IsInitialized) baseObject.Initialize();

        // invoke any actions that are waiting for this object to be registered
        if (Instance._actionsAwaitingRegister.TryGetValue(baseObject.UID, out var actions))
        {
            foreach (var action in actions) action?.Invoke();
            Instance._actionsAwaitingRegister.Remove(baseObject.UID);
            Debug.Log($"(ObjectManager) Invoked actions that were awaiting the registry of UID {baseObject.UID}");
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else Destroy(gameObject);
    }

    protected override void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}

[Serializable]
public struct SpawnObjectArgs : IPackedAuto
{
    public readonly string id;
    public readonly short? x;
    public readonly short? y;
    public readonly bool spawnOnGrid;

    public Vector2Int? Position => x.HasValue && y.HasValue ? new Vector2Int(x.Value, y.Value) : null;

    public SpawnObjectArgs(string id)
    {
        this.id = id;
        x = null;
        y = null;
        spawnOnGrid = false;
    }

    public SpawnObjectArgs(string id, Vector2Int position, bool spawnOnGrid)
    {
        this.id = id;
        x = (short)position.x;
        y = (short)position.y;
        this.spawnOnGrid = spawnOnGrid;
    }
}
