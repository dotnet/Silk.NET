// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Maths.Generator.Model;

/// <summary>
/// Defines a matrix type to be generated.
/// </summary>
/// <param name="Size">The size of this specific matrix type.</param>
/// <param name="AllSizes">The sizes of all matrices in the maths library.</param>
/// <param name="Casts">
/// The types for which cast operators should be generated for casting to/from the same matrix type with a generic type
/// parameter (e.g. casting from <c>Matrix4X4&lt;T&gt;</c> to/from <c>Matrix4X4&lt;byte&gt;</c> when <c>byte</c> is an
/// element within this array)</param>
/// <param name="NumericsTypes">
/// The types defined in System.Numerics, used to determine whether there is a <see cref="System.Numerics"/> type for
/// which cast operators should be generated for this Silk.NET matrix type.
/// </param>
/// <param name="MultiplyFunctions">
/// Enumerates the permissible multiplication functions for different sized matrices.
/// </param>
/// <param name="MultiplyOperators">
/// Enumerates the permissible multiplication operators for different sized matrices. These may be different from
/// <paramref name="MultiplyFunctions"/> given that operators imply that the multiplication order is independent.
/// </param>
public record class Matrix(
    Dimension Size,
    HashSet<Dimension> AllSizes,
    Type[] Casts,
    Type[] NumericsTypes,
    IEnumerable<(Dimension Left, Dimension Right)> MultiplyFunctions,
    IEnumerable<(Dimension Left, Dimension Right)> MultiplyOperators
);
