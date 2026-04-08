using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RegistryManager : MonoBehaviour
{
    public static RegistryManager Instance { get; private set; }
    public static IReadOnlyDictionary<CommonID, string> CommonIDs => Instance._registeredCommonIds;
    public static IReadOnlyDictionary<string, BaseItem> RegisteredItems => Instance._registeredItems;
    public static IReadOnlyDictionary<string, BaseCharacter> RegisteredCharacters => Instance._registeredCharacters;
    public static IReadOnlyDictionary<string, BaseMisc> RegisteredMisc => Instance._registeredMisc;
    public static IReadOnlyDictionary<ushort, string> IndexToId => Instance._indexToId;
    public static IReadOnlyDictionary<string, ushort> IdToIndex => Instance._idToIndex;

    [SerializeField] private Registry _registry;

    private IReadOnlyDictionary<CommonID, string> _registeredCommonIds;
    private Dictionary<string, BaseItem> _registeredItems = new();
    private Dictionary<string, BaseCharacter> _registeredCharacters = new();
    private Dictionary<string, BaseMisc> _registeredMisc = new();
    private Dictionary<string, StaticObject> _registeredStatics = new();
    
    private Dictionary<ushort, string> _indexToId = new();
    private Dictionary<string, ushort> _idToIndex = new();

    public static bool TryGetRegisteredObject<T>(string id, out T obj) where T : class
    {
        obj = null;
        if (Instance == null)
        {
            Debug.LogError($"(RegistryManager) Tried to search registry before initialization.");
            return false;
        }

        if (RegisteredItems.TryGetValue(id, out BaseItem item))
        {
            if (item is not T castedItem)
            {
                Debug.LogError($"(RegistryManager) Couldn't get Item with id {id} as type {typeof(T)}.");
                return false;
            }

            obj = castedItem;
            return true;
        }
        
        if (RegisteredCharacters.TryGetValue(id, out BaseCharacter character))
        {
            if (character is not T castedCharacter)
            {
                Debug.LogError($"(RegistryManager) Couldn't get Character with id {id} as type {typeof(T)}.");
                return false;
            }

            obj = castedCharacter;
            return true;
        }

        if (RegisteredMisc.TryGetValue(id, out BaseMisc misc))
        {
            if (misc is not T castedMisc)
            {
                Debug.LogError($"(RegistryManager) Couldn't get Misc with id {id} as type {typeof(T)}.");
                return false;
            }

            obj = castedMisc;
            return true;
        }

        Debug.LogError($"(RegistryManager) Couldn't find object with id {id}.");
        return false;
    } 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadRegistry();
            IndexAllObjects();
            InitializeAllObjectData();
        }
        else Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void LoadRegistry()
    {
        if (_registry == null)
        {
            Debug.LogError("(RegistryManager) No Registry is set.");
            return;
        }

        _registeredCommonIds = _registry.CommonIds;
        bool[] errorChecks = new bool[] {
            TryLoadIEnumerable("Items", FilterComponent<BaseItem>(_registry.Items), o => o.Data.PrefabID, o => o.Data.DisplayName, out _registeredItems, out string loadItemsDebug),
            TryLoadIEnumerable("Characters", FilterComponent<BaseCharacter>(_registry.Characters), o => o.Data.PrefabID, o => o.Data.DisplayName, out _registeredCharacters, out string loadCharactersDebug),
            TryLoadIEnumerable("Misc", FilterComponent<BaseMisc>(_registry.Misc), o => o.Data.PrefabID, o => o.Data.DisplayName, out _registeredMisc, out string loadMiscDebug),
            TryLoadIEnumerable("Static", FilterComponent<StaticObject>(_registry.Statics), o => o.Data.PrefabID, o => o.Data.DisplayName, out _registeredStatics, out string loadStaticDebug),
        };

        string message = $"{Header("REGISTRY LOG")}" +
            $"\n{loadItemsDebug}" +
            $"\n{loadCharactersDebug}" +
            $"\n{loadMiscDebug}";

        if (errorChecks.Contains(false)) Debug.LogError(message);
        else Debug.Log(message);
    }

    private bool TryLoadIEnumerable<TKey, TValue>(
        string debugName, 
        IEnumerable<TValue> from,
        Func<TValue, TKey> getIdentifier,
        Func<TValue, string> getDisplayName,
        out Dictionary<TKey, TValue> to,
        out string debug
    ){
        debug = $"(TryLoadList) Registry doesn't contain any {debugName}";
        to = new();
        if (from == null || from.Count() == 0) return false;

        string loaded = string.Empty;
        int numLoaded = 0;
        string duplicates = string.Empty;
        int numDuplicates = 0;

        foreach(var value in from)
        {
            TKey key = getIdentifier(value);
            if (to.ContainsKey(key))
            {
                duplicates += $"\n{Indented(1, getDisplayName(value))}";
                numDuplicates++;
            }
            else
            {
                to.Add(key, value);
                loaded += $"\n{Indented(1, getDisplayName(value))}";
                numLoaded++;
            }
        }

        if (numLoaded > 0)
        {
            debug = $"(TryLoadList) Successfully loaded {numLoaded} {debugName}:" +
                $"{loaded}" + 
                $"{(numDuplicates > 0 ? $"(TryLoadList) Failed to load {numDuplicates} duplicate {debugName}: {duplicates}" : string.Empty)}";
        }
        else if (numDuplicates > 0)
        {
            debug = $"(TryLoadList) Failed to load {numDuplicates} duplicate {debugName}: {duplicates}";
        }

        return true;
    }

    private List<T> FilterComponent<T>(IEnumerable<GameObject> gameObjects)
    {
        List<T> result = new();
        foreach(var gameObject in gameObjects)
        {
            if (!gameObject.TryGetComponent(out T component)) continue;
            result.Add(component);
        }
        return result;
    }

    private void IndexAllObjects()
    {
        List<string> allIds = new();
        foreach (var item in _registeredItems) allIds.Add(item.Value.Data.PrefabID);
        foreach (var character in _registeredCharacters) allIds.Add(character.Value.Data.PrefabID);

        ushort count = 0;
        foreach (var id in allIds)
        {
            _idToIndex[id] = count;
            _indexToId[count] = id;

            if (count >= ushort.MaxValue)
            {
                Debug.LogError($"(RegistryManager) Trying to index too many objects. Consider changing the indexer to int or long." +
                    $"\nTotal ID Count: {allIds.Count}" +
                    $"\nTotal Indexed IDs: {count}");
                return;
            }
            count++;
        }

        Debug.Log($"(RegistryManager) Successfully indexed {count} objects.");
    }

    private void InitializeAllObjectData()
    {
        foreach (var item in _registeredItems) item.Value.Data.Initialize();
        foreach (var character in _registeredCharacters) character.Value.Data.Initialize();
        foreach (var misc in _registeredMisc) misc.Value.Data.Initialize();
        foreach (var staticObj in _registeredStatics) staticObj.Value.Data.Initialize();
    }

    private string Header(string header) => $"--------------{header}--------------";
    private string Indented(int indents, string text)
    {
        string result = string.Empty;
        for (int i = 0; i < indents; i++) result += "\t";
        result += text;
        return result;
    }
}
