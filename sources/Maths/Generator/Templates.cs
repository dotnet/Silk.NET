// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using Silk.NET.Maths.Generator.Model;

namespace Silk.NET.Maths.Generator;

internal static partial class Templates
{
    private static readonly Dictionary<Type, string> _nameCache = new();

    public static string Encode(object value) =>
        value switch
        {
            Type type => _nameCache.TryGetValue(type, out var name)
                ? name
                : _nameCache[type] = type.ToCSharpString(),
            _ => value.ToString() ?? "",
        };

    public static string Name((string Name, int Size) type) => $"{type.Name}{type.Size}D";

    public static string Name((string Name, Dimension Size) type) =>
        $"{type.Name}{type.Size.Rows}X{type.Size.Columns}";

    public static string Ordinal(int num)
    {
        if (num <= 0)
            return num.ToString();

        switch (num % 100)
        {
            case 11:
            case 12:
            case 13:
                return num + "th";
        }

        switch (num % 10)
        {
            case 1:
                return num + "st";
            case 2:
                return num + "nd";
            case 3:
                return num + "rd";
            default:
                return num + "th";
        }
    }

    /// <summary>
    /// Pairs each item with a function that returns the delimiter it is given, or an empty string for the last item.
    /// </summary>
    /// <param name="source">The enumerable to delimit.</param>
    /// <returns>
    /// The enumerable with each item having an associated delimit function to return the delimiter it's passed except
    /// on the last item.
    /// </returns>
    public static IEnumerable<(T Item, Func<string, string> Delimit)> Delimit<T>(
        this IEnumerable<T> source
    )
    {
        using var items = source.GetEnumerator();
        var more = items.MoveNext();
        while (more)
        {
            var item = items.Current;
            more = items.MoveNext();
            yield return (item, more ? static delimiter => delimiter : static _ => "");
        }
    }
}
