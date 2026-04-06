using System;
using UnityEngine;

[Serializable]
public struct ParameterModifier
{
    [SerializeField] private string _targetParameterKey;
    [SerializeField] private ModifierType _type;
    [SerializeField] private string _value;

    public string TargetParameterKey => _targetParameterKey;
    public ModifierType Type => _type;
    public string Value => _value;

    public enum ModifierType
    {
        Add,
        Multiply,
        Override,
    }
}
