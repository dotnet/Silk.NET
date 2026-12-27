// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3.Devices.Joysticks;

internal static class SdlAxes
{
    private const float _positiveDivision = (float)(1d / short.MaxValue);
    private const float _negativeDivision = -(float)(1d / short.MinValue);

    /// <summary>
    /// Converts a raw SDL axis value to the signed <c>-1.0</c> to <c>1.0</c> range
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float AxisToSignedNormalized(int value) =>
        value * (value >= 0 ? _positiveDivision : _negativeDivision);

    /// <summary>
    /// Converts a raw SDL gamepad axis value
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float AxisToNormalized(GamepadAxis axis, int value) =>
        axis switch
        {
            GamepadAxis.Leftx or GamepadAxis.Rightx => AxisToSignedNormalized(value),
            GamepadAxis.Lefty or GamepadAxis.Righty => -AxisToSignedNormalized(value), // flip Y since sdl is '+Y = down'
            GamepadAxis.LeftTrigger or GamepadAxis.RightTrigger => value * _positiveDivision,
            _ => throw new ArgumentOutOfRangeException(nameof(axis), axis, null),
        };

    /// <summary>
    /// Translates an SDL gamepad axis to the joystick axis it presents.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static JoystickAxis ToJoystickAxis(GamepadAxis axis) =>
        axis switch
        {
            GamepadAxis.Leftx => JoystickAxis.LeftX,
            GamepadAxis.Lefty => JoystickAxis.LeftY,
            GamepadAxis.Rightx => JoystickAxis.RightX,
            GamepadAxis.Righty => JoystickAxis.RightY,
            GamepadAxis.LeftTrigger => JoystickAxis.LeftTrigger,
            GamepadAxis.RightTrigger => JoystickAxis.RightTrigger,
            _ => throw new ArgumentOutOfRangeException(nameof(axis), axis, null),
        };
}
