using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class ListEqualityComparer<TItem> : IEqualityComparer<List<TItem>>
{
    private IEqualityComparer<TItem> _itemComparer;

    public ListEqualityComparer(IEqualityComparer<TItem> itemComparer = null)
    {
        _itemComparer = itemComparer ?? EqualityComparer<TItem>.Default;
    }

    public bool Equals(List<TItem> x, List<TItem> y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.Count != y.Count) return false;

        for (int i = 0; i < x.Count; i++)
            if (!_itemComparer.Equals(x[i], y[i])) return false;

        return true;
    }

    public int GetHashCode(List<TItem> obj)
    {
        if (obj is null) return 0;
        unchecked
        {
            int hash = 17;
            for (int i = 0; i < obj.Count; i++)
                hash = hash * 31 + (_itemComparer.GetHashCode(obj[i]));
            return hash;
        }
    }
}
