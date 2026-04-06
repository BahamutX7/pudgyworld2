using PurrNet.Packing;
using System;
using UnityEngine;

[Serializable]
public struct DataState : IPackedAuto, IEquatable<DataState>
{
    public readonly object identifier;
    public readonly object value;

    public DataState(object identifier, object value)
    {
        this.identifier = identifier;
        this.value = value;
    }

    public bool Equals(DataState other)
    {
        return identifier.Equals(other.identifier) && value.Equals(other.value);
    }
}
