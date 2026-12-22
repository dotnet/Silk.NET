// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Input.SDL3.DataStructures;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3.Devices.Pointers;

/// <summary>
/// A base class for SDL input devices that operate in terms of a window's or DWMs bounds.
/// </summary>
internal abstract partial class SdlPointerDevice : SdlDevice, IPointerDevice
{
    /// <summary>
    /// True if the device only supports one point - e.g., a mouse.<br/>
    /// False otherwise - e.g., a multitouch screen.
    /// </summary>
    /// <remarks>
    /// The very existence of this property smells like our abstractions are poorly located to me -- dom
    /// </remarks>
    protected abstract bool OnePointOnly { get; }

    protected ButtonReadOnlyList<PointerButton> Buttons => new(_buttons);
    protected InputReadOnlyList<TargetPoint> StatePoints => new(other: _actualPoints);

    /// <summary>
    /// This collection is maintained 1:1 with SDL's input events
    /// </summary>
    private readonly List<TargetPoint> _actualPoints = [];

    private readonly List<Button<PointerButton>> _buttons = new(
        EnumInfo<PointerButton>.DistinctCount
    );

    private readonly SdlInputEventQueue<PointerClickEvent> _clickEvents;
    private readonly SdlInputEventQueue<MouseScrollEvent> _scrollEvents;
    private readonly SdlInputEventQueue<ButtonChangedEvent<PointerButton>> _buttonEvents;
    private readonly SdlInputEventQueue<PointerGripChangedEvent> _gripEvents;
    private readonly SdlInputEventQueue<PointChangedEvent> _pointEvents;
    private readonly SdlInputEventQueue<PointerTargetChangedEvent> _targetEvents;

    protected SdlPointerDevice(
        SdlInputBackend backend,
        nint silkId,
        ulong sdlDeviceId,
        SdlInputEventQueue<MouseScrollEvent> scrollEvents,
        SdlInputEventQueue<PointerClickEvent> clickEvents,
        SdlInputEventQueue<ButtonChangedEvent<PointerButton>> buttonEvents,
        SdlInputEventQueue<PointerGripChangedEvent> gripEvents,
        SdlInputEventQueue<PointerTargetChangedEvent> targetEvents,
        SdlInputEventQueue<PointChangedEvent> pointEvents
    )
        : base(backend, silkId, sdlDeviceId)
    {
        _scrollEvents = scrollEvents;
        _clickEvents = clickEvents;
        _buttonEvents = buttonEvents;
        _gripEvents = gripEvents;
        _targetEvents = targetEvents;
        _pointEvents = pointEvents;
        for (var i = 0; i < EnumInfo<PointerButton>.DistinctCount; i++)
        {
            var button = EnumInfo<PointerButton>.UniqueNamedValues[i];
            _buttons.Add(new Button<PointerButton>(button, false, 0f));
        }
    }

    /// <summary>
    /// Adds a button event to the queue.
    /// </summary>
    /// <param name="button">The button to add.</param>
    /// <param name="timestamp">The timestamp of the event.</param>
    /// <param name="isDown">Whether the button is down.</param>
    /// <param name="pressure01">The pressure of the button, from 0 to 1, only if pressure is provided by SDL.</param>
    protected void AddButtonEvent(
        PointerButton button,
        long timestamp,
        bool isDown,
        float? pressure01 = null
    )
    {
        var idx = button.Index();

        while (idx >= _buttons.Count)
        {
            var buttonName = EnumInfo<PointerButton>.ValueOfIndex(_buttons.Count);
            _buttons.Add(new Button<PointerButton>(buttonName, false, 0f));
        }

        ref var myButton = ref CollectionsMarshal.AsSpan(_buttons)[idx];
        var original = myButton;
        myButton = new Button<PointerButton>(
            Name: button,
            IsDown: isDown,
            Pressure: pressure01 ?? (isDown ? 1f : 0f)
        );

        if (myButton != original)
        {
            _buttonEvents.Enqueue(
                new ButtonChangedEvent<PointerButton>(this, timestamp, myButton, original)
            );
        }
    }

    public abstract PointerState State { get; }

    public IReadOnlyList<IPointerTarget> Targets => _myPointerTargets;

    protected void AddMouseScrollEvent(
        Vector2 scrollWheelPosition,
        Vector2 scrollWheelDelta,
        Vector3 mousePos,
        IPointerTarget target,
        long timestamp
    )
    {
        if (this is not IMouse mouse)
        {
            throw new InvalidOperationException("This device does not support scrolling.");
        }

        ref var point = ref CreateOrUpdateTargetPoint(
            target: target,
            timestamp: timestamp,
            touchId: ValidateTouchId(null),
            positionOnTarget: mousePos,
            ray: null,
            pressure: null,
            oldPoint: out _
        );

        _scrollEvents.Enqueue(
            new MouseScrollEvent(
                Mouse: mouse,
                Timestamp: timestamp,
                Point: point,
                WheelPosition: scrollWheelPosition,
                Delta: scrollWheelDelta
            )
        );
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void SetGripPressure(float pressure, long timestamp)
    {
        // todo (LOW PRIO) -
        //  use only the given events to update the state of each input device later based on their event queues?
        //  is that possible? keyboard character input would probably be a problem..
        _gripEvents.Enqueue(
            new PointerGripChangedEvent(this, timestamp, pressure, pressure - State.GripPressure)
        );

        State.GripPressure = pressure;
    }

    public ISimulatedPointerTarget ApplySimulatedTarget(
        Func<ISdl, ISimulatedPointerTarget> createTarget
    ) => _falseTarget ??= createTarget(NativeBackend);
}
