using UnityEngine;

public class BoolParameter : ModifiableParameter<bool>
{
    public BoolParameter(string key, bool value) : base(key, value)
    {
    }

    public override bool TryParse(string str, out bool value) => bool.TryParse(str, out value);

    protected override bool ApplyAddModifier(bool initialValue, bool modifierValue)
    {
        Debug.Log($"(BoolParameter) Cannot apply an Add modifier to a BoolParameter");

        return initialValue;
    }

    protected override bool ApplyMultiplyModifier(bool initialValue, bool modifierValue)
    {
        Debug.Log($"(BoolParameter) Cannot apply a Multiply modifier to a BoolParameter");

        return initialValue;
    }

    protected override bool ApplyOverrideModifier(bool initialValue, bool modifierValue) => modifierValue;

    protected override bool LimitAddModifier(bool initialValue) => initialValue;
}
