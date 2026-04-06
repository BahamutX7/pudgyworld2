using PurrNet;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObjectCache : BaseObjectComponent
{
    public event Action cacheUpdated = delegate { };

    public IReadOnlyList<ushort> ObjectUIDs => _objectUIDs.Value;

    private SyncData<ushort[]> _objectUIDs;
    private List<string> _possibleFillers = new List<string>();
    private int _cacheSize = 1;

    private List<ushort> _objectUIDList = new List<ushort>();

    public override void Initialize(BaseObject owner)
    {
        base.Initialize(owner);

        if (owner.Data.TryGetInt(DataParameterConstants.CACHE_SIZE, out int size)) _cacheSize = size;
        else Debug.LogWarning($"(ObjectCache) ObjectCache owner {owner.Data.PrefabID} does not define the parameter {DataParameterConstants.CACHE_SIZE}. Defaulting to 1...");

        _objectUIDs = new SyncData<ushort[]>(
            owner,
            new ushort[0],
            handleChanged: HandleCacheChanged,
            comparer: new ArrayEqualityComparer<ushort>()
        );

        Debug.Log($"(ObjectCache) Initialized with initial cache size {_cacheSize}");
    }

    public bool TryPeek(out BaseObject baseObject)
    {
        baseObject = null;
        if (_objectUIDs.Value.Length < 0) return false;
        if (_objectUIDs.Value[0] <= 0) return false;

        if (!ObjectManager.TryGetObject(_objectUIDs.Value[0], out baseObject)) return false;

        return baseObject != null;
    }

    public bool TryGetCachedObject(out BaseObject cachedObject) => TryGetCachedObjectAt(0, out cachedObject);

    public bool TryGetCachedObjectAt(int index, out BaseObject cachedObject)
    {
        cachedObject = null;
        if (_objectUIDs == null) return false;
        if (_objectUIDs.Value == null) return false;
        if (_objectUIDs.Value.Length == 0) return false;
        if (index < 0 || index >= _objectUIDs.Value.Length) return false;

        ushort uid = _objectUIDs.Value[index];

        _objectUIDList.RemoveAt(index);

        if (_objectUIDs.Value.Length < _cacheSize) GenerateObject();

        PushList();

        return ObjectManager.TryGetObject(uid, out cachedObject);
    }

    public void RegenerateCache(params string[] possibleFillers) => RegenerateCache(possibleFillers.ToList());

    public void RegenerateCache(List<string> possibleFillers)
    {
        if (!NetworkManager.main.isServer) return;
        if (_objectUIDs.Value == null) return;

        ReleaseAll();
        _possibleFillers = possibleFillers;
        for (int i = 0; i < _cacheSize; i++)
        {
            GenerateObject();
        }

        PushList();
    }

    public void AddObjectToCache(BaseObject obj, int index = -1)
    {
        if (_objectUIDs == null) { Debug.LogError($"(ObjectCache) SyncData _objectUIDs hasn't been initialized yet."); return; }
        if (_objectUIDs.Value.Contains(obj.UID)) return;

        if (index >= 0 && index < _objectUIDs.Value.Length) _objectUIDList.Insert(index, obj.UID);
        else _objectUIDList.Add(obj.UID);

        obj.transform.SetParent(transform);

        PushList();
    }

    public void RemoveFromCache(ushort uid)
    {
        if (_objectUIDs.Value == null) return;

        _objectUIDList.Remove(uid);

        PushList();
    }

    private void GenerateObject()
    {
        if (!NetworkManager.main.isServer) return;
        if (_objectUIDs.Value == null) return;
        if (_objectUIDs.Value.Length >= _cacheSize) return;

        if (!ObjectManager.TrySpawnObject_Server(
                new SpawnObjectArgs(_possibleFillers[UnityEngine.Random.Range(0, _possibleFillers.Count)], Vector2Int.RoundToInt(new Vector2(transform.position.x, transform.position.z)), false),
                out BaseObject spawnedObject))
            return;

        _objectUIDList.Add(spawnedObject.UID);
        spawnedObject.transform.SetParent(transform);
    }

    private void ReleaseAll()
    {
        if (!NetworkManager.main.isServer) return;
        if (_objectUIDs.Value == null) return;

        foreach (var uid in _objectUIDs.Value)
        {
            if (!ObjectManager.TryGetObject(uid, out BaseObject obj)) continue;
            obj.Release();
        }
        _objectUIDList.Clear();
        PushList();
    }

    private void HandleCacheChanged(ushort[] newCache)
    {
        _objectUIDList = newCache.ToList();

        cacheUpdated?.Invoke();
    }

    private void PushList()
    {
        _objectUIDs.Value = _objectUIDList.ToArray();
    }
}
