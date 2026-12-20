// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Maths.Generator.Model;

/// <summary>
/// Determines whether a parameter for a generated vector method takes a vector or a scalar.
/// </summary>
public enum ArgumentMultiplicity
{
    /// <summary>
    /// The parameter is a scalar parameter.
    /// </summary>
    One,

    /// <summary>
    /// The parameter is a vector and operates on each element of the vector.
    /// </summary>
    Memberwise,
}
