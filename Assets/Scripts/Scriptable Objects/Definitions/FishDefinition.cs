using PurrNet.Prediction;
using UnityEngine;

[CreateAssetMenu(fileName = "FishDefinition", menuName = "Scriptable Objects/Definition/FishDefinition")]
public class FishDefinition : ScriptableObject
{
    [SerializeField] private string _id;
    [SerializeField] private int _index;
    [SerializeField] private SVec2 _weightRange;

    public string ID => _id;
    public int Index => _index;

#if UNITY_EDITOR
    public void AssignID(string id) => _id = id;
    public void AssignIndex(int index) => _index = index;
#endif
}
