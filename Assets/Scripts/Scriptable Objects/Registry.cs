using BlueMuffinGames.Utility;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "Registry", menuName = "Scriptable Objects/Registry")]
public class Registry : ScriptableObject
{
    [Header("Folders")]
    [SerializeField] private List<Object> _folders = new();

    [Header("Registry")]
    [SerializeField] private EnumDictionary<CommonID, string> _commonIds = new();
    [SerializeField] private List<GameObject> _items = new();
    [SerializeField] private List<GameObject> _tools = new();
    [SerializeField] private List<GameObject> _characters = new();
    [SerializeField] private List<GameObject> _misc = new();
    [SerializeField] private List<GameObject> _statics = new();

    public IReadOnlyDictionary<CommonID, string> CommonIds => _commonIds.Dictionary;
    public IReadOnlyList<GameObject> Items => _items;
    public IReadOnlyList<GameObject> Tools => _tools;
    public IReadOnlyList<GameObject> Characters => _characters;
    public IReadOnlyList<GameObject> Misc => _misc;
    public IReadOnlyList<GameObject> Statics => _statics;

#if UNITY_EDITOR
    public void Rescan()
    {
        var folderPaths = ResolveFolderPaths(_folders);

        _items = FindPrefabsWithComponent<BaseItem>(folderPaths);
        _characters = FindPrefabsWithComponent<BaseCharacter>(folderPaths);
        _misc = FindPrefabsWithComponent<BaseMisc>(folderPaths);
        _statics = FindPrefabsWithComponent<StaticObject>(folderPaths);

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }

    private static string[] ResolveFolderPaths(List<Object> folderObjects)
    {
        var paths = new List<string>(folderObjects.Count);

        foreach (var obj in folderObjects)
        {
            if (obj == null) continue;

            var path = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(path)) continue;

            if (AssetDatabase.IsValidFolder(path))
                paths.Add(path);
            else
                Debug.LogWarning($"'{obj.name}' is not a folder. Remove it from {nameof(Registry)}.");
        }

        // If empty, search whole project (optional — you may prefer to return empty to force selection)
        return paths.Count > 0 ? paths.ToArray() : new[] { "Assets" };
    }

    private static List<GameObject> FindPrefabsWithComponent<T>(string[] folderPaths)
    {
        // Find all prefabs in folders
        var guids = AssetDatabase.FindAssets("t:Prefab", folderPaths);

        var results = new List<GameObject>(guids.Length);
        var seen = new HashSet<string>(); // de-dupe by GUID

        foreach (var guid in guids)
        {
            if (!seen.Add(guid)) continue;

            var path = AssetDatabase.GUIDToAssetPath(guid);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            // Check for component on root or children.
            if (prefab.TryGetComponent(out T component))
                results.Add(prefab);
        }

        return results;
    }

    private static List<T> FindScriptableObjects<T>(string[] folderPaths) where T : ScriptableObject
    {
        var guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}", folderPaths);

        var results = new List<T>(guids.Length);
        var seen = new HashSet<string>();

        foreach (var guid in guids)
        {
            if (!seen.Add(guid)) continue;

            var path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                results.Add(asset);
        }

        return results;
    }
#endif
}
