using UnityEngine;

public abstract class ModifiableParameter<T> : ModifiableParameter
{
    public T BaseValue { get; private set; }

    public T Value
    {
        get => GetValue();
    }

    public ModifiableParameter(string key, T value) : base(key, value)
    {
        BaseValue = value;
    }

    public T GetValue()
    {
        T result = BaseValue;

        if (SortedModifiers.TryGetValue(ParameterModifier.ModifierType.Override, out var overrideModifiers) && overrideModifiers != null)
        {
            foreach (var pair in overrideModifiers)
            {
                if (!TryParse(pair.Value.Value, out var parsedValue))
                {
                    Debug.LogError($"(ModifiableParameter) Failed to parse string {pair.Value.Value} into type {typeof(T)}");
                    continue;
                }

                result = ApplyOverrideModifier(result, parsedValue);
            }
        }

        if (SortedModifiers.TryGetValue(ParameterModifier.ModifierType.Add, out var addModifiers) && addModifiers != null)
        {
            foreach (var pair in addModifiers)
            {
                if (!TryParse(pair.Value.Value, out var parsedValue))
                {
                    Debug.LogError($"(ModifiableParameter) Failed to parse string {pair.Value.Value} into type {typeof(T)}");
                    continue;
                }

                result = ApplyAddModifier(result, parsedValue);
            }

            result = LimitAddModifier(result);
        }

        if (SortedModifiers.TryGetValue(ParameterModifier.ModifierType.Multiply, out var multiplyModifiers) && multiplyModifiers != null)
        {
            foreach (var pair in multiplyModifiers)
            {
                if (!TryParse(pair.Value.Value, out var parsedValue))
                {
                    Debug.LogError($"(ModifiableParameter) Failed to parse string {pair.Value.Value} into type {typeof(T)}");
                    continue;
                }

                result = ApplyMultiplyModifier(result, parsedValue);
            }
        }

        return result;
    }

    public static implicit operator T(ModifiableParameter<T> parameter) => parameter.Value;

    public abstract bool TryParse(string str, out T value);
    protected abstract T ApplyOverrideModifier(T initialValue, T modifierValue);
    protected abstract T ApplyAddModifier(T initialValue, T modifierValue);
    protected abstract T ApplyMultiplyModifier(T initialValue, T modifierValue);

    protected abstract T LimitAddModifier(T initialValue);
    
}
