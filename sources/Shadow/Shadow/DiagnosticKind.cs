// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Shadow;

/// <summary>
/// The type of the diagnostic. These may be mapped into MSBuild-style error codes elsewhere.
/// </summary>
public enum DiagnosticKind
{
    /// <summary>
    /// The assembly attempted to shadow a foreign type i.e. <c>T</c> in <c>Shadow&lt;T&gt;</c> is not from the same
    /// assembly as the attributed type.
    /// </summary>
    ShadowForForeignType,

    /// <summary>
    /// The assembly attempted to merge a member into a type that already has a member that would conflict.
    /// </summary>
    DestinationTypeWouldConflict,
}
