using System.Collections;
using System.Runtime.CompilerServices;

namespace Silk.NET.Input;

/// <summary>
/// Represents a collection of <see cref="IGamepad"/>s from which input events can be received.
/// </summary>
public sealed class Gamepads : IGamepadInputHandler, IReadOnlyList<IGamepad>
{
    internal Gamepads(InputContext ctx) => _devices = new DeviceList<IGamepad>(ctx);

    /// <summary>
    /// Raised when state pertaining to a pushable button on the gamepad changes (e.g. button up, button down).
    /// </summary>
    public event Action<ButtonChangedEvent<JoystickButton>>? ButtonChanged
    {
        add => _buttonChangedEventHandler.Add(value);
        remove => _buttonChangedEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when a thumbstick on the gamepad moves.
    /// </summary>
    public event Action<GamepadThumbstickMoveEvent>? ThumbstickMove
    {
        add => _thumbstickMoveEventHandler.Add(value);
        remove => _thumbstickMoveEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when a trigger on the gamepad moves.
    /// </summary>
    public event Action<GamepadTriggerMoveEvent>? TriggerMove
    {
        add => _triggerMoveEventHandler.Add(value);
        remove => _triggerMoveEventHandler.Remove(value);
    }

    /// <inheritdoc />
    public int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _devices.Count;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<IGamepad> GetEnumerator() => _devices.GetEnumerator();

    /// <inheritdoc />
    public IGamepad this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _devices[index];
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleButtonChanged(ButtonChangedEvent<JoystickButton> @event)
    {
        if (@event.Device is IGamepad)
        {
            _buttonChangedEventHandler.Invoke(@event);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IButtonInputHandler<JoystickButton>.HandleButtonChanged(
        ButtonChangedEvent<JoystickButton> @event
    ) => HandleButtonChanged(@event);

    /// <inheritdoc cref="IInputHandler.HandleDeviceConnectionChanged"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleDeviceConnectionChanged(ConnectionEvent @event) =>
        _devices.HandleDeviceConnectionChanged(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IInputHandler.HandleDeviceConnectionChanged(ConnectionEvent @event) =>
        HandleDeviceConnectionChanged(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleThumbstickMove(GamepadThumbstickMoveEvent @event) =>
        _thumbstickMoveEventHandler.Invoke(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IGamepadInputHandler.HandleThumbstickMove(GamepadThumbstickMoveEvent @event) =>
        HandleThumbstickMove(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleTriggerMove(GamepadTriggerMoveEvent @event) =>
        _triggerMoveEventHandler.Invoke(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IGamepadInputHandler.HandleTriggerMove(GamepadTriggerMoveEvent @event) =>
        HandleTriggerMove(@event);

    private readonly InputContextEventHandler<
        ButtonChangedEvent<JoystickButton>
    > _buttonChangedEventHandler = new();
    private readonly InputContextEventHandler<GamepadThumbstickMoveEvent> _thumbstickMoveEventHandler =
        new();
    private readonly InputContextEventHandler<GamepadTriggerMoveEvent> _triggerMoveEventHandler =
        new();
    private readonly DeviceList<IGamepad> _devices;
}
