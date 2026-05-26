using PurrNet.Prediction;
using UnityEngine;

public struct FishingStep
{
    public FishingStepType type;
    public sfloat duration;
    public int requiredClicks;

    public static FishingStep Idle(sfloat duration)
    {
        return new FishingStep()
        {
            type = FishingStepType.Idle,
            duration = duration,
        };
    }

    public static FishingStep Hold(sfloat duration)
    {
        return new FishingStep()
        {
            type = FishingStepType.Hold,
            duration = duration,
        };
    }

    public static FishingStep Struggle(int requiredClicks)
    {
        return new FishingStep()
        {
            type = FishingStepType.Struggle,
            requiredClicks = requiredClicks,
        };
    }

    public override string ToString()
    {
        string result = type.ToString();
        switch (type)
        {
            case FishingStepType.Idle:
            case FishingStepType.Hold:
                result += $" ({duration})";
                break;
            case FishingStepType.Struggle:
                result += $" ({requiredClicks})";
                break;
            default:
                break;
        }

        return result;
    }
}
