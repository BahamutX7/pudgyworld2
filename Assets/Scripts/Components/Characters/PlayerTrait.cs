using UnityEngine;

public class PlayerTrait : MonoBehaviour
{
    [SerializeField] private TraitDefinition _definition;
    public TraitDefinition Definition => _definition;


#if UNITY_EDITOR
    public void AssignDefinition(TraitDefinition definition) => _definition = definition;
#endif
}
