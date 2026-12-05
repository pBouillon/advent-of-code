namespace AdventOfCode.Utils.Comparer;

using System;
using System.Collections.Generic;

public sealed class ArrayEqualityComparer<T>(IEqualityComparer<T>? elementComparer = null)
    : IEqualityComparer<T[]>
{
    private readonly IEqualityComparer<T> _elementComparer = elementComparer
        ?? EqualityComparer<T>.Default;

    public bool Equals(T[]? x, T[]? y)
    {
        if (ReferenceEquals(x, y))
            return true;
        if (x is null || y is null)
            return false;
        if (x.Length != y.Length)
            return false;

        for (int i = 0; i < x.Length; i++)
        {
            if (!_elementComparer.Equals(x[i], y[i]))
                return false;
        }

        return true;
    }

    public int GetHashCode(T[] obj)
    {
        ArgumentNullException.ThrowIfNull(obj);

        var hash = new HashCode();
        foreach (T item in obj)
        {
            hash.Add(item, _elementComparer);
        }

        return hash.ToHashCode();
    }
}
