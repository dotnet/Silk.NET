// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Numerics;
using System.Runtime.CompilerServices;
using Silk.NET.Input.SDL3.DataStructures;
using Silk.NET.Input.SDL3.Extensions;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3.Devices.Joysticks;

internal sealed unsafe partial class SdlJoystick
    : SdlDevice,
        IJoystick,
        ISdlDevice<SdlJoystick>,
        IOrderedDevice
{
    public JoystickState State { get; }
    public static ulong FallbackIdSalt => 3UL;

    public static SdlJoystick? CreateDevice(
        ulong sdlDeviceId,
        long timestamp,
        bool isSimulated,
        SdlInputBackend backend,
        SdlInputEventContext sdlInputEvents
    )
    {
        var joystickHandle = backend.Sdl.OpenJoystick((uint)sdlDeviceId);
        if (joystickHandle == default)
        {
            var error = backend.Sdl.GetError();
            var errorStr = error.Native != null ? error.ReadToString() : null;
            InputLog.Error($"Failed to open joystick: {errorStr ?? "Unknown error."}");
            return null;
        }

        nint uniqueId = 0;

        // SDL GUIDs are not guaranteed to be unique across identical device types, so this method does everything in
        // its power to differentiate this joystick from others to provide a unique identifier. we may lose the
        // persistence-across-runs that the GUID gives us as a result if we end up needing to fall through to the other
        // identification methods
        var guid = backend.Sdl.GetJoystickGuidForID((uint)sdlDeviceId);
        if (backend.TryCreateUniqueId(new ReadOnlySpan<byte>(&guid, 16), ref uniqueId))
        {
            return Create();
        }

        var pathPtr = backend.Sdl.GetJoystickPathForID((uint)sdlDeviceId);
        if (backend.TryCreateUniqueId(pathPtr, ref uniqueId))
        {
            return Create();
        }

        var name = backend.Sdl.GetJoystickNameForID((uint)sdlDeviceId);
        if (backend.TryCreateUniqueId(name, ref uniqueId))
        {
            return Create();
        }

        var type = backend.Sdl.GetJoystickTypeForID((uint)sdlDeviceId);
        if (backend.TryCreateUniqueId(type, ref uniqueId))
        {
            return Create();
        }

        uniqueId = SdlInputBackend.FallbackUniqueId<SdlJoystick>(sdlDeviceId, uniqueId);
        return Create();

        SdlJoystick Create()
        {
            return new SdlJoystick(
                sdlDeviceId: sdlDeviceId,
                uniqueId: uniqueId,
                backend: backend,
                joystickHandle: joystickHandle,
                timestamp: timestamp,
                axisEvents: sdlInputEvents.JoystickAxisMoveEvents,
                hatEvents: sdlInputEvents.JoystickHatMoveEvents,
                buttonEvents: sdlInputEvents.JoyButtonChangedEvents
            );
        }
    }

    public override string Name =>
        NativeBackend.GetJoystickNameForID((uint)SdlDeviceId).ReadToString();

    /// <summary>
    /// We need to override this property due to input device ordering that's specific to joysticks / gamepads.
    /// </summary>
    public override ulong SdlDeviceId
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _sdlDeviceId;
    }

    ///<inheritdoc cref="JoystickButtonReadOnlyList.PairGamepad"/>
    internal void PairGamepad(IReadOnlyList<Button<JoystickButton>> buttons) =>
        _buttonList.PairGamepad(buttons);

    ///<inheritdoc cref="JoystickButtonReadOnlyList.UnpairGamepad"/>
    internal void UnpairGamepad(IReadOnlyList<Button<JoystickButton>> buttons) =>
        _buttonList.UnpairGamepad(buttons);

    private SdlJoystick(
        ulong sdlDeviceId,
        nint uniqueId,
        SdlInputBackend backend,
        JoystickHandle joystickHandle,
        long timestamp,
        SdlInputEventQueue<JoystickAxisMoveEvent> axisEvents,
        SdlInputEventQueue<JoystickHatMoveEvent> hatEvents,
        SdlInputEventQueue<ButtonChangedEvent<JoystickButton>> buttonEvents
    )
        : base(backend, uniqueId, sdlDeviceId)
    {
        _sdlDeviceId = sdlDeviceId;
        _joystickHandle = joystickHandle;
        _axisEvents = axisEvents;
        _hatEvents = hatEvents;
        _buttonEvents = buttonEvents;
        // _joystickType = NativeBackend.GetJoystickType(joystickHandle);

        // init current joystick state
        var buttonCount = NativeBackend.GetNumJoystickButtons(joystickHandle);
        _buttonStates = new ButtonState[buttonCount];
        _buttonList = new JoystickButtonReadOnlyList(_buttonStates);

        var axisCount = NativeBackend.GetNumJoystickAxes(joystickHandle);
        _axisStates = new float[axisCount];

        var hatCount = NativeBackend.GetNumJoystickHats(joystickHandle);
        _hatStates = new Vector2[hatCount];

        for (byte i = 0; i < buttonCount; i++)
        {
            var joystickInput = NativeBackend.GetJoystickButtonRaw(joystickHandle, i);
            AddButtonEvent(i, joystickInput, timestamp);
        }

        for (var i = 0; i < axisCount; i++)
        {
            var joystickInput = NativeBackend.GetJoystickAxis(joystickHandle, i);
            AddAxisEvent(i, joystickInput, timestamp);
        }

        for (var i = 0; i < hatCount; ++i)
        {
            var hatInput = NativeBackend.GetJoystickHat(joystickHandle, i);
            AddHatEvent(i, hatInput, timestamp);
        }

        State = new JoystickState(axes: _axisStates, buttons: _buttonList, hats: _hatStates);
    }

    #region Sdl Events

    public void AddBallEvent(
        byte ballIdx,
        short ballEventXrel,
        short ballEventYrel,
        ulong ballEventTimestamp,
        long timestamp
    )
    {
        // TODO - implement ball events.
        //  There are two options for implementation:
        //   1. treat this the same way we would treat a pointer that's locked to the center of the window - deltas only
        //   2. treat this as joystick input, with velocity indicating absolute position of the joystick
        InputLog.Debug("Ball events not implemented");
    }

    public void AddHatEvent(int hatIdx, byte hatInput, long timestamp)
    {
        if ((uint)hatIdx >= (uint)_hatStates.Length)
        {
            InputLog.Error($"Joystick hat {hatIdx} out of bounds for {_hatStates.Length} hats");
            return;
        }

        var previous = _hatStates[hatIdx];
        var current = _hatStates[hatIdx] = GetHatVector((HatState)hatInput);

        var delta = current - previous;
        if (delta != Vector2.Zero)
        {
            _hatEvents.Enqueue(new JoystickHatMoveEvent(this, timestamp, hatIdx, current, delta));
        }

        return;

        // Gets the direction the given hat is pushed in, as JoystickState.Hats presents it.
        static Vector2 GetHatVector(HatState state)
        {
            return new Vector2(
                x: (HasFlag(state, HatState.Right) ? 1f : 0f)
                    - (HasFlag(state, HatState.Left) ? 1f : 0f),
                y: (HasFlag(state, HatState.Up) ? 1f : 0f)
                    - (HasFlag(state, HatState.Down) ? 1f : 0f)
            );

            static bool HasFlag(HatState state, HatState test)
            {
                return (state & test) == test;
            }
        }
    }

    public void AddAxisEvent(int axis, short joystickInput, long timestamp)
    {
        if ((uint)axis >= (uint)_axisStates.Length)
        {
            InputLog.Error($"Joystick axis {axis} out of bounds for {_axisStates.Length} axes");
            return;
        }

        var previous = _axisStates[axis];
        var newValue = _axisStates[axis] = SdlAxes.AxisToSignedNormalized(joystickInput);
        RaiseAxisMove(axis, previous, newValue, timestamp);
    }

    public void AddButtonEvent(byte sdlButtonId, byte sdlButtonDown, long timestamp)
    {
        if (sdlButtonId >= (uint)_buttonStates.Length)
        {
            InputLog.Error(
                $"Joystick button {sdlButtonId} out of bounds for {_buttonStates.Length} buttons"
            );
            return;
        }

        var down = sdlButtonDown > 0;

        var previous = _buttonList[sdlButtonId];
        _buttonStates[sdlButtonId] = new ButtonState(down, down ? 1 : 0);
        RaiseButtonChanged(sdlButtonId, previous, timestamp);
    }

    #endregion

    /// <summary>
    /// Raises the event for the given joystick axis when its value has changed from the given one.
    /// </summary>
    private void RaiseAxisMove(int axis, float previous, float current, long timestamp)
    {
        var delta = current - previous;
        if (delta != 0)
        {
            _axisEvents.Enqueue(new JoystickAxisMoveEvent(this, timestamp, axis, current, delta));
        }
    }

    /// <summary>
    /// Raises the event for the joystick's own button when it has changed from the given one.
    /// </summary>
    private void RaiseButtonChanged(
        int sdlButton,
        in Button<JoystickButton> previous,
        long timestamp
    )
    {
        var current = _buttonList[sdlButton];
        if (previous != current)
        {
            _buttonEvents.Enqueue(
                new ButtonChangedEvent<JoystickButton>(this, timestamp, current, previous)
            );
        }
    }

    protected override void Release() => NativeBackend.CloseJoystick(_joystickHandle);

    public void RefreshSdlId() => _sdlDeviceId = NativeBackend.GetJoystickID(_joystickHandle);

    private ulong _sdlDeviceId;

    private readonly JoystickHandle _joystickHandle;

    // State
    private readonly float[] _axisStates;
    private readonly ButtonState[] _buttonStates;
    private readonly Vector2[] _hatStates;
    private readonly JoystickButtonReadOnlyList _buttonList;

    // events
    private readonly SdlInputEventQueue<ButtonChangedEvent<JoystickButton>> _buttonEvents;
    private readonly SdlInputEventQueue<JoystickAxisMoveEvent> _axisEvents;
    private readonly SdlInputEventQueue<JoystickHatMoveEvent> _hatEvents;

    ButtonReadOnlyList<JoystickButton> IButtonDevice<JoystickButton>.State => State.Buttons;

    private readonly record struct ButtonState(bool IsDown, float Pressure);

    [Flags]
    private enum HatState : byte
    {
        Up = (byte)Sdl.HatUp,
        Right = (byte)Sdl.HatRight,
        Down = (byte)Sdl.HatDown,
        Left = (byte)Sdl.HatLeft,
        Centered = (byte)Sdl.HatCentered,
        LeftUp = (byte)Sdl.HatLeftup,
        RightUp = (byte)Sdl.HatRightup,
        LeftDown = (byte)Sdl.HatLeftdown,
        RightDown = (byte)Sdl.HatRightdown,
    }
}
