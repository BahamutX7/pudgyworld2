using System.Collections.Generic;
using UnityEngine;

public sealed class ArrayEqualityComparer<TItem> : IEqualityComparer<TItem[]>
{
    private IEqualityComparer<TItem> _itemComparer;

    public ArrayEqualityComparer(IEqualityComparer<TItem> itemComparer = null)
    {
        _itemComparer = itemComparer ?? EqualityComparer<TItem>.Default;
    }

    public bool Equals(TItem[] x, TItem[] y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.Length != y.Length) return false;

        for (int i = 0; i < x.Length; i++)
            if (!_itemComparer.Equals(x[i], y[i])) return false;

        return true;
    }

    public int GetHashCode(TItem[] obj)
    {
        if (obj is null) return 0;
        unchecked
        {
            int hash = 17;
            for (int i = 0; i < obj.Length; i++)
                hash = hash * 31 + (_itemComparer.GetHashCode(obj[i]));
            return hash;
        }
    }
}
