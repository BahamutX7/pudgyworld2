using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TraitRegistry", menuName = "Scriptable Objects/Registry/TraitRegistry")]
public class TraitRegistry : BaseRegistry
{
    [SerializeField] private List<GameObject> _prefabs = new();

    public IReadOnlyList<GameObject> Prefabs => _prefabs;

    protected override void ProcessFolders(string[] folderPaths)
    {
        _prefabs = FindPrefabsWithComponent<PlayerTrait>(folderPaths);
    }
}
