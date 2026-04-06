using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class DataModule : BaseObjectModule
{
    public object Value
    {
        get => _value;
        set
        {
            if (_value.Equals(value)) return;
            _value = value;
            SetDirty();
        }
    }

    private object _value;

    public DataModule(ushort ownerUID, byte localModuleId, object initialValue = default) : base(ownerUID, localModuleId)
    {
        _value = initialValue;
    }

    public bool TryGetValue<T>(out T value)
    {
        value = default;
        if (Value == null) return false;

        if (Value is not T casted) return false;
        value = casted;
        return true;
    }

    public override bool Equals(BaseObjectModule other)
    {
        if (other is not DataModule otherDataModule) return false;

        return Value.Equals(otherDataModule.Value);
    }

    public override string ToString()
    {
        if (Value is IEnumerable enumerable) return $"Value: {enumerable.ToCommaSeparatedString()}";
        else return $"Value: {Value.ToString()}";
    }
}
