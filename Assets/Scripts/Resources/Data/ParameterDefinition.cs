using System;
using UnityEngine;

[Serializable]
public struct ParameterDefinition
{
    [SerializeField] private string key;
    [SerializeField] private ParameterType type;
    [SerializeField] private string value;

    public string Key => key;
    public ParameterType Type => type;
    public string Value => value;

    public enum ParameterType
    {
        Float,
        Int,
        Bool,
        String
    }
}
