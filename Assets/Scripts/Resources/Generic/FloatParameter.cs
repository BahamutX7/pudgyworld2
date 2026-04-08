using UnityEngine;

public class FloatParameter : ModifiableParameter<float>
{
    public FloatParameter(string key, float value) : base(key, value)
    {
    }

    public override bool TryParse(string str, out float value) => float.TryParse(str, out value);

    protected override float ApplyAddModifier(float initialValue, float modifierValue) => initialValue + modifierValue;

    protected override float ApplyMultiplyModifier(float initialValue, float modifierValue) => initialValue * modifierValue;

    protected override float ApplyOverrideModifier(float initialValue, float modifierValue) => Mathf.Max(initialValue, modifierValue);

    protected override float LimitAddModifier(float initialValue) => Mathf.Max(initialValue, 0f);
}
