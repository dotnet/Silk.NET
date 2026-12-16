// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Immutable;

namespace Silk.NET.Maths.Generator.Model;

/// <summary>
/// Defines a vector type to be generated.
/// </summary>
/// <param name="Size">The number of scalars within the vector.</param>
/// <param name="Sizes">
/// Enumerates the <paramref name="Size"/> of all vector types that will be generated, including this one.
/// </param>
/// <param name="AllSizes">Enumerates the <see cref="Matrix.Size"/> of all matrices that will be generated.</param>
/// <param name="Casts">
/// The types for which cast operators should be generated for casting to/from the same vector type with a generic type
/// parameter (e.g. casting from <c>Vector4D&lt;T&gt;</c> to/from <c>Vector4D&lt;byte&gt;</c> when <c>byte</c> is an
/// element within this array)</param>
/// <param name="NumericsTypes">
/// The types defined in System.Numerics, used to determine whether there is a <see cref="System.Numerics"/> type for
/// which cast operators should be generated for this Silk.NET vector type.
/// </param>
/// <param name="Intrinsics">
/// The primitive types for which Silk.NET vector types should be convertible to a
/// <see cref="System.Runtime.Intrinsics"/> type. <paramref name="Size"/> is used to determine the applicable types
/// within that namespace for a given <see cref="Vector"/>. Where the type to convert to holds more primitives than
/// <paramref name="Size"/>, the remaining elements within the destination type are filled with zeros.
/// </param>
/// <param name="Extensions">The <see cref="Extension"/> methods to generate for this vector type.</param>
/// <param name="ExtensionProperties">The extension properties to generate for this vector type.</param>
public record class Vector(
    int Size,
    IEnumerable<int> Sizes,
    HashSet<Dimension> AllSizes,
    Type[] Casts,
    Type[] NumericsTypes,
    Type[] Intrinsics,
    IEnumerable<Extension> Extensions,
    IEnumerable<ExtensionProperty> ExtensionProperties
)
{
    /// <summary>
    /// The field names for each scalar within a vector.
    /// </summary>
    public static readonly ImmutableList<string> VectorFieldNames = ["X", "Y", "Z", "W"];
}
