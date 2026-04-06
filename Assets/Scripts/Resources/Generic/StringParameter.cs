using UnityEngine;

public class StringParameter : ModifiableParameter<string>
{
    public StringParameter(string key, string value) : base(key, value)
    {
    }

    public override bool TryParse(string str, out string value)
    {
        value = str;
        return true;
    }

    protected override string ApplyAddModifier(string initialValue, string modifierValue) => initialValue + modifierValue;

    protected override string ApplyMultiplyModifier(string initialValue, string modifierValue)
    {
        Debug.Log($"(StringParameter) Cannot apply a Multiply modifier to a StringParameter");

        return initialValue;
    }

    protected override string ApplyOverrideModifier(string initialValue, string modifierValue)
    {
        if (modifierValue.Length >= initialValue.Length) return modifierValue;
        return initialValue;
    }

    protected override string LimitAddModifier(string initialValue) => initialValue;

    
}
