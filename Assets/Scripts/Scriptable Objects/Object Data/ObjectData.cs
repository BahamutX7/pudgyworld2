using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class ObjectData : ScriptableObject
{
    [Header("Object Data")]
    [SerializeField] private string _prefabId = string.Empty;
    [SerializeField] private string _displayName = string.Empty;
    [SerializeField] private List<ParameterDefinition> _parameterDefinitions = new();

    public string PrefabID => _prefabId;
    public string DisplayName => _displayName;

    public IReadOnlyDictionary<string, ModifiableParameter> RegisteredParameters => _registeredParameters;

    private Dictionary<string, ModifiableParameter> _registeredParameters = new();

    public virtual void Initialize()
    {
        _registeredParameters.Clear();

        foreach (var definition in _parameterDefinitions)
        {
            if (_registeredParameters.ContainsKey(definition.Key))
            {
                Debug.LogError($"(ObjectData) The ObjectData with PrefabID {PrefabID} already has a parameter with key {definition.Key}");
                continue;
            }

            ModifiableParameter newParameter = null;

            switch (definition.Type)
            {
                case ParameterDefinition.ParameterType.Float:
                    if (!float.TryParse(definition.Value, out var floatValue))
                    {
                        Debug.LogError($"(ObjectData) Failed to parse {definition.Value} to a float");
                        continue;
                    }
                    newParameter = new FloatParameter(definition.Key, floatValue);
                    break;
                case ParameterDefinition.ParameterType.Int:
                    if (!int.TryParse(definition.Value, out var intValue))
                    {
                        Debug.LogError($"(ObjectData) Failed to parse {definition.Value} to an int");
                        continue;
                    }
                    newParameter = new IntParameter(definition.Key, intValue);
                    break;
                case ParameterDefinition.ParameterType.Bool:
                    if (!bool.TryParse(definition.Value, out var boolValue))
                    {
                        Debug.LogError($"(ObjectData) Failed to parse {definition.Value} to a bool");
                        continue;
                    }
                    newParameter = new BoolParameter(definition.Key, boolValue);
                    break;
                case ParameterDefinition.ParameterType.String:
                    newParameter = new StringParameter(definition.Key, definition.Value);
                    break;
                default:
                    Debug.LogError($"(ObjectData) ParameterType {definition.Type} is not handled in Initialize()");
                    continue;
            }

            if (newParameter != null) _registeredParameters[definition.Key] = newParameter;
        }
    }

    public bool TryGetFloat(string key, out float value)
    {
        value = default;
        if (!TryGetParameter(key, out var parameter)) { Debug.LogWarning($"(ObjectData) The ObjectData with PrefabID {PrefabID} doesn't define a parameter with ID {key}."); return false; }
        if (parameter is not FloatParameter floatParameter) { Debug.LogWarning($"(ObjectData) The parameter with ID {key} is not a FloatParameter."); return false; }

        value = floatParameter.Value;
        return true;
    }

    public bool TryGetInt(string key, out int value)
    {
        value = default;
        if (!TryGetParameter(key, out var parameter)) { Debug.LogWarning($"(ObjectData) The ObjectData with PrefabID {PrefabID} doesn't define a parameter with ID {key}."); return false; }
        if (parameter is not IntParameter intParameter) { Debug.LogWarning($"(ObjectData) The parameter with ID {key} is not an IntParameter."); return false; }

        value = intParameter.Value;
        return true;
    }

    public bool TryGetBool(string key, out bool value)
    {
        value = default;
        if (!TryGetParameter(key, out var parameter)) { Debug.LogWarning($"(ObjectData) The ObjectData with PrefabID {PrefabID} doesn't define a parameter with ID {key}."); return false; }
        if (parameter is not BoolParameter boolParameter) { Debug.LogWarning($"(ObjectData) The parameter with ID {key} is not a BoolParameter."); return false; }

        value = boolParameter.Value;
        return true;
    }

    public bool TryGetString(string key, out string value)
    {
        value = default;
        if (!TryGetParameter(key, out var parameter)) { Debug.LogWarning($"(ObjectData) The ObjectData with PrefabID {PrefabID} doesn't define a parameter with ID {key}."); return false; }
        if (parameter is not StringParameter stringParameter) { Debug.LogWarning($"(ObjectData) The parameter with ID {key} is not a StringParameter."); return false; }

        value = stringParameter.Value;
        return true;
    }

    public bool TryGetParameter(string key, out ModifiableParameter parameter)
    {
        parameter = default;
        if (!RegisteredParameters.TryGetValue(key, out parameter)) return false;

        return parameter != null;
    }

    protected void RegisterParameter(string key, ModifiableParameter parameter)
    {
        if (_registeredParameters.ContainsKey(key))
        {
            Debug.LogError($"(ObjectData) The parameter registry already contains the key {key}");
            return;
        }

        _registeredParameters[key] = parameter;
    }
}
