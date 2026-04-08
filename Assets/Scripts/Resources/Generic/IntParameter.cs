using UnityEngine;

public class IntParameter : ModifiableParameter<int>
{
    public IntParameter(string key, int value) : base(key, value)
    {
    }

    public override bool TryParse(string str, out int value) => int.TryParse(str, out value);

    protected override int ApplyAddModifier(int initialValue, int modifierValue) => initialValue + modifierValue;

    protected override int ApplyMultiplyModifier(int initialValue, int modifierValue) => initialValue * modifierValue;

    protected override int ApplyOverrideModifier(int initialValue, int modifierValue) => Mathf.Max(initialValue, modifierValue);

    protected override int LimitAddModifier(int initialValue) => Mathf.Max(initialValue, 0);
}
