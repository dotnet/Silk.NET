// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Numerics;
using System.Runtime.CompilerServices;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3.Devices.Joysticks;

internal static class GamepadAxes
{
    /// <summary>
    /// Translates a single thumbstick axis from SDL's [0, 1] range to the gamepad convention of [-1, 1].
    /// In this library, we are assuming that +1 Y is UP.
    /// </summary>
    /// <param name="axis">The thumbstick axis being translated</param>
    /// <param name="original">The original value in the range [0, 1]</param>
    /// <returns>The value remapped to the range [-1, 1]</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float JoystickAxisToThumbstick(GamepadAxis axis, float original) => axis switch {
        GamepadAxis.Leftx or GamepadAxis.Rightx => (original * 2f) - 1f,
        GamepadAxis.Lefty or GamepadAxis.Righty => 1f - (original * 2f),
        _ => throw new ArgumentOutOfRangeException(nameof(axis), axis, null)
    };

    /// <summary>
    /// A simple helper to keep axis mapping consistent. It assumes the given vector was populated with a value range
    /// of [0, 1], and translates it to [-1, 1].
    ///
    /// For example, a thumbstick whose XY is (0.25, 0.25) will result in (-0.5, -0.5).
    /// In this library, we are assuming that +1 Y is UP.
    /// </summary>
    /// <param name="original">The original vector with values in the range [0, 1]</param>
    /// <returns>A vector with values remapped to the range [-1, 1]</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 JoystickAxesToThumbstick(Vector2 original)
    {
        var ret = new Vector2(
            JoystickAxisToThumbstick(GamepadAxis.Leftx, original.X),
            JoystickAxisToThumbstick(GamepadAxis.Lefty, original.Y));
        System.Diagnostics.Debug.Assert(!(ret.X < -1 || ret.Y < -1 || ret.X > 1 || ret.Y > 1), "Axes out of range");
        return ret;
    }
}
