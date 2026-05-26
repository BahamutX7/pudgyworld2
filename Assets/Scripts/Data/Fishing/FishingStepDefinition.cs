using PurrNet.Prediction;
using System;
using UnityEngine;

[Serializable]
public class FishingStepDefinition
{
    [SerializeField] private FishingStepType _type;
    [SerializeField] private SVec2 _durationRange = new SVec2(0.1f, 5f);
    [SerializeField] private Vector2Int _requiredClicksRange = new Vector2Int(10, 30);

    public FishingStep CreateStep(ref PredictedRandom random)
    {
        switch (_type)
        {
            case FishingStepType.Idle:
                return FishingStep.Idle(random.NextSFloat(_durationRange.x, _durationRange.y));
            case FishingStepType.Hold:
                return FishingStep.Hold(random.NextSFloat(_durationRange.x, _durationRange.y));
            case FishingStepType.Struggle:
                return FishingStep.Struggle(random.Next(_requiredClicksRange.x, _requiredClicksRange.y));
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

#if UNITY_EDITOR
    public static class Fields
    {
        public const string TYPE = nameof(_type);
        public const string DURATION_RANGE = nameof(_durationRange);
        public const string REQUIRED_CLICKS_RANGE = nameof(_requiredClicksRange);
    }
#endif
}
