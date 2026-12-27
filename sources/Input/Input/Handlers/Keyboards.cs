using System.Collections;
using System.Runtime.CompilerServices;

namespace Silk.NET.Input;

/// <summary>
/// Represents a collection of <see cref="IKeyboard"/>s from which input events can be received.
/// </summary>
public sealed class Keyboards : IKeyboardInputHandler, IReadOnlyList<IKeyboard>
{
    internal Keyboards(InputContext ctx) => _devices = new DeviceList<IKeyboard>(ctx);

    /// <summary>
    /// Raised when state pertaining to a pushable key on the keyboard changes (e.g. key up, key down, key repeat).
    /// </summary>
    public event Action<KeyChangedEvent>? KeyChanged
    {
        add => _keyChangedEventHandler.Add(value);
        remove => _keyChangedEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when the user types a character using the keyboard.
    /// </summary>
    public event Action<KeyCharEvent>? KeyChar
    {
        add => _keyCharEventHandler.Add(value);
        remove => _keyCharEventHandler.Remove(value);
    }

    /// <inheritdoc />
    public int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _devices.Count;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<IKeyboard> GetEnumerator() => _devices.GetEnumerator();

    /// <inheritdoc />
    public IKeyboard this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _devices[index];
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleButtonChanged(ButtonChangedEvent<KeyName> @event) =>
        _buttonChangedEventHandler.Invoke(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IButtonInputHandler<KeyName>.HandleButtonChanged(ButtonChangedEvent<KeyName> @event) =>
        HandleButtonChanged(@event);

    /// <inheritdoc cref="IInputHandler.HandleDeviceConnectionChanged"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleDeviceConnectionChanged(ConnectionEvent @event) =>
        _devices.HandleDeviceConnectionChanged(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IInputHandler.HandleDeviceConnectionChanged(ConnectionEvent @event) =>
        HandleDeviceConnectionChanged(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleKeyChanged(KeyChangedEvent @event) =>
        _keyChangedEventHandler.Invoke(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IKeyboardInputHandler.HandleKeyChanged(KeyChangedEvent @event) => HandleKeyChanged(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleKeyChar(KeyCharEvent @event) => _keyCharEventHandler.Invoke(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IKeyboardInputHandler.HandleKeyChar(KeyCharEvent @event) => HandleKeyChar(@event);

    private readonly InputContextEventHandler<
        ButtonChangedEvent<KeyName>
    > _buttonChangedEventHandler = new();
    private readonly InputContextEventHandler<KeyChangedEvent> _keyChangedEventHandler = new();
    private readonly InputContextEventHandler<KeyCharEvent> _keyCharEventHandler = new();
    private readonly DeviceList<IKeyboard> _devices;
}
