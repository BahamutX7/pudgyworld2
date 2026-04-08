using BlueMuffinGames.Utility;
using System.Collections.Generic;
using UnityEngine;

public abstract class ModifiableParameter
{
    public string Key { get; private set; }
    public IReadOnlyDictionary<ParameterModifier.ModifierType, Dictionary<string, ParameterModifier>> SortedModifiers => _sortedModifiers.Dictionary;
    public IReadOnlyDictionary<string, ParameterModifier> UnsortedModifiers => _unsortedModifiers;

    protected object _uncastedBaseValue;

    private EnumDictionary<ParameterModifier.ModifierType, Dictionary<string, ParameterModifier>> _sortedModifiers = new();
    private Dictionary<string, ParameterModifier> _unsortedModifiers = new();

    public ModifiableParameter(string key, object uncastedBaseValue)
    {
        Key = key;
        _uncastedBaseValue = uncastedBaseValue;
    }

    public void ApplyModifier(string key, ParameterModifier modifier)
    {
        if (_unsortedModifiers.ContainsKey(key))
        {
            Debug.LogError($"(ModifiableValue) This ModifiableValue already contains a modifier with the key {key}");
            return;
        }

        _unsortedModifiers[key] = modifier;

        if (_sortedModifiers.TryGetValue(modifier.Type, out var dict)) dict[key] = modifier;
    }

    public void RemoveModifier(string key)
    {
        if (!_unsortedModifiers.TryGetValue(key, out var modifier)) return;

        _unsortedModifiers.Remove(key);

        if (_sortedModifiers.TryGetValue(modifier.Type, out var dict)) dict.Remove(key);
    }
}
