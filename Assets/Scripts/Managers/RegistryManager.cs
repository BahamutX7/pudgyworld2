using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RegistryManager : MonoBehaviour
{
    public static RegistryManager Instance { get; private set; }
    public static IReadOnlyDictionary<string, PlayerTrait> RegisteredTraits => Instance._registeredTraits;

    [SerializeField] private TraitRegistry _traitRegistry;

    private Dictionary<string, PlayerTrait> _registeredTraits = new();
    
    public static bool TryGetRegisteredObject<T>(string id, out T obj) where T : class
    {
        obj = null;
        if (Instance == null)
        {
            Debug.LogError($"(RegistryManager) Tried to search registry before initialization.");
            return false;
        }

        
        Debug.LogError($"(RegistryManager) Couldn't find object with id {id}.");
        return false;
    }

    public static bool TryGetRegisteredTrait(string id, out PlayerTrait playerTrait)
    {
        playerTrait = null;
        if (Instance == null)
        {
            Debug.LogError($"(RegistryManager) Tried to search registry before initialization.");
            return false;
        }

        return RegisteredTraits.TryGetValue(id, out playerTrait);
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadRegistries();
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

    private void LoadRegistries()
    {
        LoadRegistryResult[] results =
        {
            LoadObjectRegistry()
        };
        
        foreach (var result in results)
        {
            if (result.hasError) Debug.LogError(result.message);
            else Debug.Log(result.message);
        }
    }

    private LoadRegistryResult LoadObjectRegistry()
    {
        if (_traitRegistry == null)
        {
            return new LoadRegistryResult()
            {
                message = $"(RegistryManager) No {nameof(TraitRegistry)} is set.",
                hasError = true
            };
        }

        bool[] errorChecks = new bool[] {
            TryLoadIEnumerable("Traits", FilterComponent<PlayerTrait>(_traitRegistry.Prefabs), getIdentifier: o => o.Definition.ID, getDisplayName: o => o.Definition.ID, out _registeredTraits, out string loadTraitsDebug),
        };

        return new LoadRegistryResult()
        {
            message = $"{Header($"{nameof(TraitRegistry)} Log")}" +
                $"\n{loadTraitsDebug}",
            hasError = errorChecks.Contains(false)
        };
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

    private string Header(string header) => $"--------------{header}--------------";
    private string Indented(int indents, string text)
    {
        string result = string.Empty;
        for (int i = 0; i < indents; i++) result += "\t";
        result += text;
        return result;
    }

    private struct LoadRegistryResult
    {
        public string message;
        public bool hasError;
    }
}
