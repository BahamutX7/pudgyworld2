using PurrNet.Packing;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public sealed class ObjectState : IPackedAuto, IEquatable<ObjectState>
{
    public int Count => _states?.Count ?? 0;

    private List<IPackedAuto> _states;

    public ObjectState()
    {
        _states = new List<IPackedAuto>();
    }

    public void Add(IPackedAuto state) => _states.Add(state);

    public bool TryGetState<T>(out T result)
        where T : IPackedAuto, IEquatable<T>
    {
        result = default;
        foreach (var state in _states)
        {
            if (state is not T casted) continue;

            result = casted;
            return true;
        }

        return false;
    }

    public bool TryGetDataState(object identifier, out DataState dataState)
    {
        dataState = default;
        foreach (var state in _states)
        {
            if (state is not DataState casted) continue;
            if (casted.identifier.Equals(identifier)) continue;

            dataState = casted;
            return true;
        }

        return false;
    }

    public bool Equals(ObjectState other)
    {
        if (other == null) return false;
        if (_states.Count != other._states.Count) return false;

        for (int i = 0; i < _states.Count; i++)
        {
            if (!_states[i].Equals(other._states[i])) return false;
        }

        return true;
    }

    public override string ToString()
    {
        return _states.ToCommaSeparatedString();
    }
}
