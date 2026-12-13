// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;

namespace Silk.NET.Input;

/// <summary>
/// A collection of <see cref="Button{T}"/>s that can resolve a button by its name <typeparamref name="T"/>.
/// </summary>
/// <remarks>
/// <see cref="ButtonReadOnlyList{T}"/> detects this interface and delegates name lookups to it. Useful in cases where
/// a device doesn't innately contain useful names for its buttons - e.g., a joystick can use this interface for
/// its <see cref="JoystickState"/> button list to divert named button lookups to its associated gamepad.
/// </remarks>
/// <typeparam name="T">
/// The button type (e.g. <see cref="JoystickButton"/>, <see cref="PointerButton"/>, etc).
/// </typeparam>
[Experimental(
    "ST0006",
    UrlFormat = "https://dotnet.github.io/Silk.NET/docs/v3/silk.net/diagnostics/{0}"
)]
public interface IButtonNameResolver<T>
    where T : unmanaged, Enum
{
    /// <summary>
    /// Gets the state for the button with the given name.
    /// </summary>
    /// <param name="name">The button name.</param>
    /// <param name="button">The state of the button with the given name.</param>
    /// <returns>Whether the button was successfully resolved.</returns>
    public bool TryResolve(T name, out Button<T> button);
}
