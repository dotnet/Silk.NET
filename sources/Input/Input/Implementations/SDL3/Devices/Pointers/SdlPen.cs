// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Numerics;
using System.Runtime.CompilerServices;
using Silk.NET.Input.SDL3.DataStructures;
using Silk.NET.Input.SDL3.Extensions;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3.Devices.Pointers;

internal class SdlPen : SdlPointerDevice, ISdlDevice<SdlPen>
{
    private SdlPen(
        SdlInputBackend backend,
        nint silkId,
        ulong sdlDeviceId,
        string name,
        SdlInputEventQueue<MouseScrollEvent> scrollEvents,
        SdlInputEventQueue<PointChangedEvent> pointEvents,
        SdlInputEventQueue<PointerClickEvent> clickEvents,
        SdlInputEventQueue<ButtonChangedEvent<PointerButton>> buttonEvents,
        SdlInputEventQueue<PointerGripChangedEvent> gripEvents,
        SdlInputEventQueue<PointerTargetChangedEvent> targetEvents
    )
        : base(
            backend,
            silkId,
            sdlDeviceId,
            scrollEvents: scrollEvents,
            pointEvents: pointEvents,
            clickEvents: clickEvents,
            buttonEvents: buttonEvents,
            gripEvents: gripEvents,
            targetEvents: targetEvents
        )
    {
        Name = name;
        State = new PointerState(Buttons, StatePoints);
    }

    public static ulong FallbackIdSalt => 5UL;

    public static SdlPen CreateDevice(
        ulong sdlDeviceId,
        long timestamp,
        bool isSimulated,
        SdlInputBackend backend,
        SdlInputEventContext sdlInputEvents
    )
    {
        // SDL exposes no name for pens
        var name = $"Pen {sdlDeviceId}";

        nint uniqueId = 0;
        // todo - update with pen type from updated sdl bindings (GetPenDeviceType)

        if (backend.TryCreateUniqueId(sdlDeviceId, ref uniqueId))
        {
            return Create();
        }

        uniqueId = SdlInputBackend.FallbackUniqueId<SdlPen>(sdlDeviceId, uniqueId);
        return Create();

        SdlPen Create()
        {
            return new SdlPen(
                backend: backend,
                silkId: uniqueId,
                sdlDeviceId: sdlDeviceId,
                name: name,
                scrollEvents: sdlInputEvents.MouseScrollEvents,
                pointEvents: sdlInputEvents.PointChangedEvents,
                clickEvents: sdlInputEvents.PointerClickEvents,
                buttonEvents: sdlInputEvents.PointerButtonEvents,
                gripEvents: sdlInputEvents.PointerGripChangedEvents,
                targetEvents: sdlInputEvents.PointerTargetChangedEvents
            );
        }
    }

    public override PointerState State { get; }

    protected override bool OnePointOnly => true;

    public override string Name { get; }

    protected override void Release() { }

    public void UpDownEvent(ref readonly PenTouchEvent evt, IPointerTarget target, long timestamp)
    {
        var pt = MotionEvent(target, evt.X, evt.Y, timestamp);

        if (evt.Down > 0)
        {
            AddButtonEvent(PointerButton.Primary, timestamp, true, pt.Pressure);
        }
        else
        {
            AddButtonEvent(PointerButton.Primary, timestamp, false, 0);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MotionEvent(
        ref readonly PenMotionEvent evt,
        IPointerTarget target,
        long timestamp
    ) => MotionEvent(target, evt.X, evt.Y, timestamp);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private TargetPoint MotionEvent(IPointerTarget target, float x, float y, long timestamp) =>
        AddOrUpdatePoint(
            touchId: null,
            target: target,
            pos: new Vector3(x, y, 0),
            pressure: null,
            isDown: null,
            ray: null,
            timestamp: timestamp
        );

    public void ButtonEvent(ref readonly PenButtonEvent evt, long timestamp)
    {
        var button = (SdlPenButton)evt.Button;
        var pointerButton = button switch
        {
            SdlPenButton.Button1 => PointerButton.Primary,
            SdlPenButton.Button2 => PointerButton.Secondary,
            SdlPenButton.Button3 => PointerButton.MiddleButton,
            SdlPenButton.Button4 => PointerButton.Button4,
            SdlPenButton.Button5 => PointerButton.Button5,
            _ => throw new ArgumentOutOfRangeException(nameof(button), button, null),
        };

        AddButtonEvent(pointerButton, timestamp, evt.Down > 0, evt.Down > 0 ? 1 : 0);
    }

    private enum SdlPenButton : byte
    {
        Button1 = 1,
        Button2,
        Button3,
        Button4,
        Button5,
    }

    public void AxisEvent(ref readonly PenAxisEvent evt, IPointerTarget target, long timestamp)
    {
        switch (evt.Axis)
        {
            case PenAxis.Pressure:
            {
                AddOrUpdatePoint(
                    null,
                    target,
                    new Vector3(evt.X, evt.Y, 0),
                    evt.Value,
                    null,
                    null,
                    timestamp
                );
                break;
            }
            case PenAxis.Xtilt:
            {
                UpdatePointRay(null, target, evt.Value, null, null, distance: null, timestamp);
                break;
            }
            case PenAxis.Ytilt:
            {
                UpdatePointRay(null, target, null, evt.Value, null, distance: null, timestamp);
                break;
            }
            case PenAxis.Distance:
            {
                UpdatePointRay(null, target, null, null, null, distance: evt.Value, timestamp);
                break;
            }
            case PenAxis.Rotation: // barrel rotation
            {
                UpdatePointRay(null, target, null, null, evt.Value, distance: null, timestamp);
                break;
            }
            case PenAxis.Slider:
            {
                // additional "button" or additional "axis" or "pressure"?
                // SetPointSlider(0, evt.Value);
                break;
            }
            case PenAxis.TangentialPressure:
            {
                SetGripPressure(evt.Value, timestamp);
                break;
            }
            default:
            {
                return;
            }
        }
    }

    public void ProximityEvent(
        ref readonly PenProximityEvent evt,
        IPointerTarget? target,
        bool proximityIn,
        long timestamp
    )
    {
        // ensure the tip is properly released
        AddButtonEvent(PointerButton.Primary, timestamp, isDown: false, pressure01: 0);

        // quoting the documentation:
        // "Not all platforms have a window associated with the pen during proximity events.
        // Some wait until motion/button/etc events to offer this info."
        var currentTarget = StatePoints.Count > 0 ? StatePoints[0].Target : null;
        var pointTarget = target ?? currentTarget;
        if (pointTarget is null)
        {
            return;
        }

        AddOrUpdatePoint(
            touchId: null,
            target: pointTarget,
            pos: null,
            pressure: 0,
            isDown: null,
            ray: null,
            timestamp: timestamp
        );

        // update my latest point to be not-looking-at-target
        SetPointLookAtTarget(null, pointTarget, proximityIn, timestamp);
    }
}
