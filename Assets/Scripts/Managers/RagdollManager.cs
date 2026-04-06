using BlueMuffinGames.Utility;
using PurrNet;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(ObjectCache))]
public class RagdollManager : StaticObject
{
    public const string RAGDOLL_PREFAB_ID_PARAM = "ragdoll_prefab_id";

    public static RagdollManager Instance { get; private set; }
    public IReadOnlyList<Ragdoll> ActiveRagdolls => _activeRagdolls;

    private static ObjectCache ObjectCache => Instance._objectCache;
    private ObjectCache _objectCache;

    private List<Ragdoll> _activeRagdolls = new List<Ragdoll>();

    public static bool TryPeekNextRagdoll(out Ragdoll ragdoll)
    {
        ragdoll = null;
        if (Instance == null) return false;

        if (!ObjectCache.TryPeek(out var nextObject)) return false;
        if (nextObject is not Ragdoll castedRagdoll) return false;

        ragdoll = castedRagdoll;
        return true;
    }

    public static bool TryGetRagdoll(PlayerID owner, out Ragdoll ragdoll)
    {
        ragdoll = null;
        if (Instance == null) return false;

        if (!ObjectCache.TryGetCachedObject(out BaseObject obj)) return false;
        if (obj is not Ragdoll cachedRagdoll) return false;
        ragdoll = cachedRagdoll;

        ObjectCache.RemoveFromCache(ragdoll.UID);

        foreach (var nb in ragdoll.GetComponents<NetworkBehaviour>())
        {
            nb.GiveOwnership(owner);
        }

        Instance._activeRagdolls.Add(ragdoll);
        return true;
    }

    public static void ReturnRagdoll(Ragdoll ragdoll, int index = -1)
    {
        if (Instance == null) return;

        ragdoll.ResetRagdoll();
        ObjectCache.AddObjectToCache(ragdoll, index);

        Instance._activeRagdolls.Remove(ragdoll);
    }

    public static List<RagdollID> GetAllActiveRagdolls()
    {
        if (Instance == null) return null;

        List<RagdollID> result = new();
        foreach (var ragdoll in Instance._activeRagdolls)
        {
            var objState = ragdoll.GetObjectState();
            if (objState.Count == 0) continue;
            result.Add(new RagdollID(ragdoll.UID, objState));
        }

        return result;
    }

    public static async Task SetAllActiveRagdollsAsync(List<RagdollID> ragdollIDs, ProgressTracker progressTracker = null)
    {
        if (Instance == null) 
        { 
            if (progressTracker != null) progressTracker.Progress = 1f; 
            return; 
        }

        if (progressTracker == null) progressTracker = new ProgressTracker();
        await progressTracker.AwaitableTrackedForLoop(ragdollIDs, (i, ragdollId) => 
        {
            if (!ObjectManager.TryGetObject(ragdollId.uid, out BaseObject ragdollObj)) return;
            if (ragdollObj is not Ragdoll ragdoll) return;
            if (ragdollId.objectState == null) return;

            ragdoll.SetObjectState(ragdollId.objectState);
        });
    }

    public static void RequestRagdoll(BaseCharacter source)
    {
        if (!TryGetRagdoll(source.Owner ?? NetworkManager.main.localPlayer, out Ragdoll ragdoll))
        {
            Debug.Log($"(RagdollManager) Failed to get a ragdoll to satisfy request from {source}.");
            return;
        }

        source.DesignateNewRagdoll(ragdoll);
    }

    public override void Initialize()
    {
        base.Initialize();

        if (RegistryManager.CommonIDs.TryGetValue(CommonID.Ragdoll, out string ragdollPrefabId) && !string.IsNullOrEmpty(ragdollPrefabId))
        {
            ObjectCache.RegenerateCache(ragdollPrefabId);
        }
        else Debug.LogWarning($"(RagdollManager) The Registry doesn't contain a CommonID for Ragdoll.");
    }

    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            _objectCache = GetComponent<ObjectCache>();
        }
        else Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
