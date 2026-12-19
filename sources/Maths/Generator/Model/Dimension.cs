// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Maths.Generator.Model;

/// <summary>
/// Determines the dimensions of a matrix class being generated.
/// </summary>
/// <param name="Rows">The number of rows.</param>
/// <param name="Columns">The number of columns.</param>
public record class Dimension(int Rows, int Columns) : IComparable<Dimension>
{
    /// <inheritdoc />
    public int CompareTo(Dimension? other)
    {
        if (other is null)
        {
            return 1;
        }

        int comp;
        var aMax = Math.Max(this.Rows, this.Columns);
        var bMax = Math.Max(other.Rows, other.Columns);

        comp = aMax.CompareTo(bMax);
        if (comp != 0)
        {
            return comp;
        }

        var aMin = Math.Min(this.Rows, this.Columns);
        var bMin = Math.Min(other.Rows, other.Columns);

        comp = aMin.CompareTo(bMin);
        return comp;
    }

    /// <summary>
    /// Returns a value indicating whether the dimensions represented by this <see cref="Dimension"/> equal the number
    /// of rows and columns in the given tuple.
    /// </summary>
    /// <param name="value">The rows and columns.</param>
    /// <returns>True if equal, false otherwise.</returns>
    public static implicit operator Dimension((int rows, int columns) value) =>
        new(value.rows, value.columns);

    /// <inheritdoc />
    public override string ToString() => $"{this.Rows}x{this.Columns}";
}
