// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.Input.SDL3;

/// <summary>
/// An interface defining a generic "constructor" for managed SDL devices.
/// </summary>
/// <typeparam name="T"></typeparam>
internal interface ISdlDevice<out T> : IInputDevice
    where T : SdlDevice
{
    public static abstract T? CreateDevice(
        ulong sdlDeviceId,
        long timestamp,
        bool isSimulated,
        SdlInputBackend backend,
        SdlInputEventContext context
    );

    /// <summary>
    /// A salt value used to generate fallback device IDs in a way that is runtime-independent and deterministic.
    /// </summary>
    public static abstract ulong FallbackIdSalt { get; }
}

/// <summary>
/// For devices that need a finalization step after each "frame" of input. For instance, keyboards may need it for
/// finalizing text entry state.
/// </summary>
internal interface INeedCompletionEachFrame
{
    public void CompleteUpdate();
}

/// <summary>
/// For devices that need to reset state prior to a new round of input. For instance, mouse wheel position
/// </summary>
internal interface INeedPreUpdate
{
    public void PreUpdate();
}

/// <summary>
/// For devices such as gamepads and joysticks, as their SDL IDs are likely to change when other devices
/// are removed (likely what drives controller numbers 1-4, etc).
/// </summary>
internal interface IOrderedDevice
{
    public void RefreshSdlId();
}
