using UnityEngine;

[CreateAssetMenu(fileName = "TraitDefinition", menuName = "Scriptable Objects/Definition/TraitDefinition")]
public class TraitDefinition : ScriptableObject
{
    [SerializeField] private string _id;
    [SerializeField] private TraitType _type;
    [SerializeField] private TraitRarity _rarity;

    public string ID => _id;
    public TraitType Type => _type;
    public TraitRarity Rarity => _rarity;

#if UNITY_EDITOR
    public void AssignID(string id) => _id = id;
    public void AssignType(TraitType type) => _type = type;
    public void AssignRarity(TraitRarity rarity) => _rarity = rarity;
#endif
}
