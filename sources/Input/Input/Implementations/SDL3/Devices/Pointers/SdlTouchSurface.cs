// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Numerics;
using System.Runtime.CompilerServices;
using Silk.NET.Input.SDL3.DataStructures;
using Silk.NET.Input.SDL3.Extensions;
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3.Devices.Pointers;

/// <summary>
/// Our internal representation of an SDL Touch Device.
/// See SDL's <a href="https://wiki.libsdl.org/SDL3/SDL_TouchDeviceType">documentation</a> for more information.
/// <br/><br/>
/// A touch device, according to SDL, can be one of three types:
/// <list type="bullet">
///     <item>Direct: touch screen with window-relative coordinates</item>
///     <item>IndirectAbsolute: trackpad with absolute device coordinates</item>
///     <item>IndirectRelative: trackpad with screen cursor-relative coordinates</item>
/// </list>
/// </summary>
internal class SdlTouchSurface : SdlPointerDevice, ISdlDevice<SdlTouchSurface>, IPointerDevice
{
    public static ulong FallbackIdSalt => 6UL;

    // todo - touch surfaces need to stick around forever?
    public static SdlTouchSurface CreateDevice(
        ulong sdlDeviceId,
        long timestamp,
        bool isSimulated,
        SdlInputBackend backend,
        SdlInputEventContext sdlInputEvents
    )
    {
        nint uniqueId = 0;
        if (backend.TryCreateUniqueId(sdlDeviceId, ref uniqueId))
        {
            return Create();
        }

        var namePtr = backend.Sdl.GetTouchDeviceName(sdlDeviceId);
        if (backend.TryCreateUniqueId(namePtr, ref uniqueId))
        {
            return Create();
        }

        uniqueId = SdlInputBackend.FallbackUniqueId<SdlTouchSurface>(sdlDeviceId, uniqueId);

        return Create();

        SdlTouchSurface Create()
        {
            // https://wiki.libsdl.org/SDL3/SDL_MOUSE_TOUCHID

            // SDL would probably return Invalid itself since our simulated devices are providing fake IDs.
            // that being said, it feels like code smell to ask SDL about something it knows nothing about, so if
            // we're simulated (all-C#-side), we just don't bother asking SDL.
            var deviceType = isSimulated
                ? TouchDeviceType.Invalid
                : backend.Sdl.GetTouchDeviceType(sdlDeviceId);
            return new SdlTouchSurface(
                sdlDeviceId: sdlDeviceId,
                uniqueId: uniqueId,
                backend: backend,
                type: deviceType,
                isSimulated: isSimulated,
                scrollEvents: sdlInputEvents.MouseScrollEvents,
                pointEvents: sdlInputEvents.PointChangedEvents,
                clickEvents: sdlInputEvents.PointerClickEvents,
                buttonEvents: sdlInputEvents.PointerButtonEvents,
                gripEvents: sdlInputEvents.PointerGripChangedEvents,
                targetEvents: sdlInputEvents.PointerTargetChangedEvents
            );
        }
    }

    public bool IsSimulated { get; }

    public override string Name
    {
        get
        {
            var ptr = NativeBackend.GetTouchDeviceName(SdlDeviceId);
            if (ptr == nullptr)
            {
                SdlLog.Debug("Failed to get touch device name");
                return "Unknown Touch Surface";
            }

            return ptr.ReadToString();
        }
    }

    protected override void Release() =>
        InputLog.Debug("Releasing touch device, but touch devices have no special release logic.");

    public override PointerState State { get; }

    protected override bool OnePointOnly => false;
    private readonly TouchDeviceType _type;

    private SdlTouchSurface(
        ulong sdlDeviceId,
        nint uniqueId,
        SdlInputBackend backend,
        TouchDeviceType type,
        bool isSimulated,
        SdlInputEventQueue<MouseScrollEvent> scrollEvents,
        SdlInputEventQueue<PointChangedEvent> pointEvents,
        SdlInputEventQueue<PointerClickEvent> clickEvents,
        SdlInputEventQueue<ButtonChangedEvent<PointerButton>> buttonEvents,
        SdlInputEventQueue<PointerGripChangedEvent> gripEvents,
        SdlInputEventQueue<PointerTargetChangedEvent> targetEvents
    )
        : base(
            backend,
            uniqueId,
            sdlDeviceId,
            scrollEvents: scrollEvents,
            pointEvents: pointEvents,
            clickEvents: clickEvents,
            buttonEvents: buttonEvents,
            gripEvents: gripEvents,
            targetEvents: targetEvents
        )
    {
        _type = type;
        IsSimulated = isSimulated;
        if (type == TouchDeviceType.Invalid && !isSimulated)
        {
            InputLog.Error("Invalid touch device type");
        }

        State = new PointerState(Buttons, StatePoints);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Event(
        in TouchFingerEvent finger,
        IPointerTarget target,
        SdlInputBackend.FingerEventType fingerType,
        long timestamp
    )
    {
        var position = NormalizedToTargetPixels(new Vector3(finger.X, finger.Y, 0), target);

        Event(
            fingerId: (uint)(finger.FingerID % int.MaxValue),
            target: target,
            position: position,
            eventType: fingerType,
            pressure: finger.Pressure,
            timestamp: timestamp
        );
    }

    /// <summary>
    /// Converts a normalised position into target space.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector3 NormalizedToTargetPixels(Vector3 position01, IPointerTarget target) =>
        position01 * target.Bounds.Size.ToSystem();

    public void Event(
        uint fingerId,
        IPointerTarget target,
        Vector3 position,
        SdlInputBackend.FingerEventType eventType,
        float pressure,
        long timestamp
    )
    {
        switch (eventType)
        {
            case SdlInputBackend.FingerEventType.Motion:
                AddOrUpdatePoint(fingerId, target, position, pressure, null, null, timestamp);
                break;
            case SdlInputBackend.FingerEventType.Down:
                AddOrUpdatePoint(fingerId, target, position, pressure, true, null, timestamp);
                break;
            case SdlInputBackend.FingerEventType.Up:
                AddOrUpdatePoint(fingerId, target, position, pressure, false, null, timestamp);
                break;
            case SdlInputBackend.FingerEventType.Canceled:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(eventType), eventType, null);
        }
    }
}
