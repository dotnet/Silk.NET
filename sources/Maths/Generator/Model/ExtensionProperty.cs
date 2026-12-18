// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Maths.Generator.Model;

/// <summary>
/// Defines an extension property for a maths type where its elements conform to the given generic maths interface.
/// </summary>
/// <param name="Type">
/// The generic maths interface to which the generic type parameter of the maths type must conform.
/// </param>
/// <param name="Name">The name of the property.</param>
public record class ExtensionProperty(Type Type, string Name);
