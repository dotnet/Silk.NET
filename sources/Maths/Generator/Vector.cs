// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Immutable;

namespace Silk.NET.Maths.Generator;

public partial class Vector(Model.Vector model)
{
    /// <summary>
    /// The field names for each scalar within a vector.
    /// </summary>
    public static readonly ImmutableList<string> VectorFieldNames = ["X", "Y", "Z", "W"];
}
