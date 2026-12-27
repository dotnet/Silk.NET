using System.Collections;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Input;

/// <summary>
/// Represents a collection of <see cref="IPointerDevice"/>s from which input events can be received.
/// </summary>
public sealed class Pointers
    : IMouseInputHandler,
        IPointerInputHandler,
        IReadOnlyList<IPointerDevice>
{
    internal Pointers(InputContext ctx)
    {
        ClickConfiguration = PointerClickConfiguration.Default;
        _devices = new DeviceList<IPointerDevice>(ctx);
    }

    /// <summary>
    /// Raised when state pertaining to a pushable button on the pointer device changes (e.g. button up, button down).
    /// </summary>
    public event Action<ButtonChangedEvent<PointerButton>>? ButtonChanged
    {
        add => _buttonChangedEventHandler.Add(value);
        remove => _buttonChangedEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when one or more <see cref="ButtonChanged"/> events indicate a single click as defined by the
    /// <see cref="ClickConfiguration"/>.
    /// </summary>
    public event Action<PointerClickEvent>? Click
    {
        add => _clickEventHandler.Add(value);
        remove => _clickEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when one or more <see cref="ButtonChanged"/> events indicate a double click as defined by the
    /// <see cref="ClickConfiguration"/>.
    /// </summary>
    public event Action<PointerClickEvent>? DoubleClick
    {
        add => _doubleClickEventHandler.Add(value);
        remove => _doubleClickEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when a <see cref="TargetPoint"/>'s state changes (e.g. mouse move).
    /// </summary>
    public event Action<PointChangedEvent>? PointChanged
    {
        add => _pointChangedEventHandler.Add(value);
        remove => _pointChangedEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when a user scrolls using a pointer device's mouse wheel.
    /// </summary>
    public event Action<MouseScrollEvent>? MouseScroll
    {
        add => _mouseScrollEventHandler.Add(value);
        remove => _mouseScrollEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when a "target" at which the user can point using a pointer device changes.
    /// </summary>
    public event Action<PointerTargetChangedEvent>? TargetChanged
    {
        add => _targetChangedEventHandler.Add(value);
        remove => _targetChangedEventHandler.Remove(value);
    }

    /// <summary>
    /// Raised when the user adjusts their grip on the pointer device.
    /// </summary>
    public event Action<PointerGripChangedEvent>? GripChanged
    {
        add => _gripChangedEventHandler.Add(value);
        remove => _gripChangedEventHandler.Remove(value);
    }

    /// <summary>
    /// Gets or sets the configuration that denotes the behaviour of <see cref="Click"/>/<see cref="DoubleClick"/>.
    /// </summary>
    public PointerClickConfiguration ClickConfiguration
    {
        get => new((int)((double)_doubleClickTime / Stopwatch.Frequency * 1000), _doubleClickRange);
        set =>
            (_doubleClickTime, _doubleClickRange) = (
                (long)((double)value.DoubleClickTime / 1000 * Stopwatch.Frequency),
                value.DoubleClickRange
            );
    }

    /// <inheritdoc />
    public int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _devices.Count;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<IPointerDevice> GetEnumerator() => _devices.GetEnumerator();

    /// <inheritdoc />
    public IPointerDevice this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _devices[index];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    internal void HandleButtonChanged(ButtonChangedEvent<PointerButton> @event)
    {
        if (@event.Device is not IPointerDevice device)
        {
            return;
        }

        _buttonChangedEventHandler.Invoke(@event);

        if (@event.Previous.IsDown || !@event.Button.IsDown)
        {
            return;
        }

        foreach (var target in device.Targets)
        {
            var pointCnt = target.GetPointCount(device);
            for (var i = 0; i < pointCnt; i++)
            {
                HandlePointerDown(
                    device,
                    target.GetPoint(device, i),
                    @event.Button.Name,
                    @event.Timestamp
                );
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IButtonInputHandler<PointerButton>.HandleButtonChanged(
        ButtonChangedEvent<PointerButton> @event
    ) => HandleButtonChanged(@event);

    /// <inheritdoc />
    internal void HandleDeviceConnectionChanged(ConnectionEvent @event)
    {
        _devices.HandleDeviceConnectionChanged(@event);

        if (_clicks is null || @event.IsConnected)
        {
            return;
        }

        for (var i = 0; i < _clicks.Count; i++)
        {
            if (!ReferenceEquals(_clicks[i].Device, @event.Device))
            {
                continue;
            }

            _clicks.RemoveAt(i--);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IInputHandler.HandleDeviceConnectionChanged(ConnectionEvent @event) =>
        HandleDeviceConnectionChanged(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleScroll(MouseScrollEvent @event) => _mouseScrollEventHandler.Invoke(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IMouseInputHandler.HandleScroll(MouseScrollEvent @event) => HandleScroll(@event);

    internal void HandleTargetChanged(PointerTargetChangedEvent @event)
    {
        _targetChangedEventHandler.Invoke(@event);

        if (_clicks is null || @event.IsAdded is not false)
        {
            return;
        }

        var clicks = CollectionsMarshal.AsSpan(_clicks);
        for (var i = 0; i < clicks.Length; i++)
        {
            ref var click = ref clicks[i];
            if (click.FirstClickPosition.Target != @event.Target)
            {
                continue;
            }

            // Raise a click event for posterity.
            HandleDoubleClickExceedsParameters(ref click);
            _clicks.RemoveAt(i--);

            // SAFETY: We have to replace the span now as the RemoveAt could've in theory reallocated.
            clicks = CollectionsMarshal.AsSpan(_clicks);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IPointerInputHandler.HandleTargetChanged(PointerTargetChangedEvent @event) =>
        HandleTargetChanged(@event);

    internal void HandlePointChanged(PointChangedEvent @event)
    {
        _pointChangedEventHandler.Invoke(@event);

        if (_clicks is null || @event is not { OldPoint: not null, NewPoint: { } @new })
        {
            return;
        }

        var span = CollectionsMarshal.AsSpan(_clicks);
        for (var i = 0; i < _clicks.Count; i++)
        {
            ref var click = ref span[i];
            if (!click.IsMatch(@event.Pointer, in @new))
            {
                continue;
            }

            if (!click.HasMovedTooFar(_doubleClickRange, @new.Position))
            {
                return;
            }

            HandleDoubleClickExceedsParameters(ref click);
            _clicks.RemoveAt(i);
            return;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IPointerInputHandler.HandlePointChanged(PointChangedEvent @event) =>
        HandlePointChanged(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void HandleGripChanged(PointerGripChangedEvent @event) =>
        _gripChangedEventHandler.Invoke(@event);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IPointerInputHandler.HandleGripChanged(PointerGripChangedEvent @event) =>
        HandleGripChanged(@event);

    internal void ProcessClicks()
    {
        if (_clicks is null)
        {
            return;
        }

        var updateTime = Stopwatch.GetTimestamp();
        var clicks = CollectionsMarshal.AsSpan(_clicks);
        for (var i = 0; i < clicks.Length; i++)
        {
            ref var click = ref clicks[i];
            if (
                click.FirstClickTime is not { } firstTime
                || updateTime - firstTime <= _doubleClickTime
            )
            {
                continue;
            }

            // No second click in maximum double click time.
            HandleDoubleClickExceedsParameters(ref click);
            _clicks.RemoveAt(i--);

            // SAFETY: We have to replace the span now as the RemoveAt could've in theory reallocated.
            clicks = CollectionsMarshal.AsSpan(_clicks);
        }
    }

    private record struct ClickData(
        IPointerDevice Device,
        PointerButton? FirstClickButton,
        TargetPoint FirstClickPosition,
        long? FirstClickTime,
        bool IsFirstClick
    )
    {
        public bool IsMatch(IPointerDevice device, ref readonly TargetPoint point) =>
            point.Id == FirstClickPosition.Id
            && Device == device
            && point.Target == FirstClickPosition.Target;

        public bool HasMovedTooFar(float range, Vector3 position)
        {
            var fcp = FirstClickPosition.Position;
            return MathF.Abs(position.X - fcp.X) >= range
                && MathF.Abs(position.Y - fcp.Y) >= range
                && MathF.Abs(position.Z - fcp.Z) >= range;
        }
    }

    [MemberNotNull(nameof(_clicks))]
    private ref ClickData GetClickData(
        IPointerDevice device,
        ref readonly TargetPoint point,
        out int idx
    )
    {
        idx = 0;
        foreach (ref var ret in CollectionsMarshal.AsSpan(_clicks ??= []))
        {
            if (ret.IsMatch(device, in point))
            {
                return ref ret;
            }

            idx++;
        }

        _clicks.Add(
            new ClickData(
                device,
                null,
                default(TargetPoint) with
                {
                    Target = point.Target,
                    Id = point.Id,
                },
                null,
                true
            )
        );
        return ref CollectionsMarshal.AsSpan(_clicks)[idx];
    }

    private void HandlePointerDown(
        IPointerDevice device,
        TargetPoint point,
        PointerButton button,
        long timestamp
    )
    {
        if (
            (_clicks is null && !_doubleClickEventHandler.Any() && !_clickEventHandler.Any())
            || point.Target is null
        )
        {
            return;
        }

        ref var click = ref GetClickData(device, in point, out var idx);
        if (click.IsFirstClick || (click.FirstClickButton is { } firstBtn && firstBtn != button))
        {
            // This is the first click with the given mouse button.
            var time = click.FirstClickTime;
            click.FirstClickTime = null;

            if (
                click is { IsFirstClick: false, FirstClickButton: { } prevBtn }
                && time is { } clickTime
            )
            {
                // Only the mouse buttons differ so treat last click as a single click.
                _clickEventHandler.Invoke(
                    new PointerClickEvent(device, clickTime, click.FirstClickPosition, prevBtn)
                );
            }
        }
        else
        {
            // This is the second click with the same mouse button.
            if (click.FirstClickTime is { } fct && timestamp - fct <= _doubleClickTime)
            {
                // Within the maximum double click time.
                click.FirstClickTime = null;
                if (!click.HasMovedTooFar(_doubleClickRange, point.Position))
                {
                    // Second click was in time and in range -> double click.
                    _doubleClickEventHandler?.Invoke(
                        new PointerClickEvent(device, timestamp, point, button)
                    );

                    // SAFETY: Must not use the click ref from now on! Returning instantly.
                    _clicks.RemoveAt(idx);
                    return;
                }

                // Second click was in time but outside range -> single click.
                // The second click is another "first click".
                _clickEventHandler.Invoke(new PointerClickEvent(device, timestamp, point, button));
            }
            else
            {
                // The double click time elapsed.

                // If Update() would have detected the time elapse before,
                // it would have set _firstClick back to true and we won't be here.
                // Therefore Update() has not detected time elapse here and we have
                // to handle it.
                HandleDoubleClickExceedsParameters(ref click);
            }
        }

        // Process the first click. We process the second click as another "first click" if:
        // - the double click time elapsed
        // - the pointer moved too much before doing the second click
        ProcessFirstClick(ref click, button, point, timestamp);
    }

    private static void ProcessFirstClick(
        ref ClickData click,
        PointerButton button,
        TargetPoint point,
        long timestamp
    )
    {
        click.IsFirstClick = false; // for next time...
        click.FirstClickButton = button;
        click.FirstClickPosition = point;
        click.FirstClickTime = timestamp;
    }

    private void HandleDoubleClickExceedsParameters(ref ClickData click)
    {
        if (click is { FirstClickButton: { } fcb, FirstClickTime: { } fct })
        {
            _clickEventHandler.Invoke(
                new PointerClickEvent(click.Device, fct, click.FirstClickPosition, fcb)
            );
        }

        click.FirstClickTime = null;
        click.IsFirstClick = true;
    }

    private long _doubleClickTime;
    private float _doubleClickRange;
    private List<ClickData>? _clicks;
    private readonly InputContextEventHandler<
        ButtonChangedEvent<PointerButton>
    > _buttonChangedEventHandler = new();
    private readonly InputContextEventHandler<PointerClickEvent> _clickEventHandler = new();
    private readonly InputContextEventHandler<PointerClickEvent> _doubleClickEventHandler = new();
    private readonly InputContextEventHandler<PointChangedEvent> _pointChangedEventHandler = new();
    private readonly InputContextEventHandler<MouseScrollEvent> _mouseScrollEventHandler = new();
    private readonly InputContextEventHandler<PointerTargetChangedEvent> _targetChangedEventHandler =
        new();
    private readonly InputContextEventHandler<PointerGripChangedEvent> _gripChangedEventHandler =
        new();
    private readonly DeviceList<IPointerDevice> _devices;
}
