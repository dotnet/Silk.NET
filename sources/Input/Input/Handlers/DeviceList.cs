// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections;
using System.Runtime.CompilerServices;

namespace Silk.NET.Input;

/// <summary>
/// The common logic underpinning a collection of input devices of a given type <see typeparamref="T"/>
/// </summary>
/// <typeparam name="T">The type of device this list tracks</typeparam>
internal sealed class DeviceList<T> : IReadOnlyList<T>
{
    private readonly InputContext _ctx;
    private List<T>? _list;

    public DeviceList(InputContext ctx) => _ctx = ctx;

    private List<T> List
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _list ??= _ctx.Devices.OfType<T>().ToList();
    }

    public int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => List.Count;
    }

    public T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => List[index];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<T> GetEnumerator() => List.GetEnumerator();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void HandleDeviceConnectionChanged(ConnectionEvent @event)
    {
        if (_list is null || @event.Device is not T device)
        {
            return;
        }

        if (@event.IsConnected)
        {
            if (!_list.Contains(device))
            {
                _list.Add(device);
            }
        }
        else
        {
            _list.Remove(device);
        }
    }
}
