using PurrNet.Prediction;
using UnityEngine;

public class Fish : StatelessPredictedIdentity
{
    [SerializeField] private FishDefinition _definition;
    public FishDefinition Definition => _definition;

#if UNITY_EDITOR
    public void AssignDefinition(FishDefinition definition) => _definition = definition;
#endif
}
