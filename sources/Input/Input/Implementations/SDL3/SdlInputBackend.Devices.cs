// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3;

internal partial class SdlInputBackend
{
    private bool TryAddPointerInputEvent<T>(
        uint deviceId,
        uint windowId,
        long timestamp,
        ref readonly Event evt,
        PointerEventUpdateMethod<T> addEventMethod,
        bool requireWindow
    )
        where T : SdlDevice, ISdlDevice<T>
    {
        if (!TryGetOrCreateDevice<T>(deviceId, timestamp, out var device))
        {
            return false;
        }

        if (!TryGetOrCreatePointerTargetForWindow(windowId, out var target))
        {
            if (requireWindow)
            {
#if DEBUG
                InputLog.Error("Failed to get or create pointer target for window ID: " + windowId);
#endif
                return false;
            }
        }

        try
        {
            addEventMethod(device, timestamp, in evt, this, target);
            return true;
        }
        catch (Exception e)
        {
            InputLog.Error(e.ToString());
            return false;
        }
    }

    private bool TryAddInputEvent<T>(
        ulong deviceId,
        long timestamp,
        ref readonly Event evt,
        InputEventUpdateMethod<T> addEventMethod
    )
        where T : SdlDevice, ISdlDevice<T>
    {
        if (!TryGetOrCreateDevice<T>(deviceId, timestamp, out var device))
        {
            return false;
        }

        try
        {
            addEventMethod(device, timestamp, in evt, backend: this);
            return true;
        }
        catch (Exception e)
        {
            InputLog.Error(e.ToString());
            return false;
        }
    }

    internal bool TryGetOrCreateDevice<T>(
        ulong id,
        long timestamp,
        [NotNullWhen(true)] out T? device,
        bool isSimulated = false
    )
        where T : SdlDevice, ISdlDevice<T>
    {
        // If we already have a device with this ID, return it.
        var sdlDevices = _deviceRegistry.Devices;
        for (var i = 0; i < sdlDevices.Count; i++)
        {
            if (sdlDevices[i] is T typedDevice && typedDevice.SdlDeviceId == id)
            {
                device = typedDevice;
                return true;
            }
        }

        try
        {
            device = T.CreateDevice(id, timestamp, isSimulated, this, _sdlInputEvents);
        }
        catch (Exception e)
        {
            InputLog.Error($"Failed to create device {typeof(T).Name} with id '{id}': {e}");
            device = null;
            return false;
        }

        if (device is null)
        {
            InputLog.Error($"Failed to create device {typeof(T).Name} with id '{id}'");
            return false;
        }

        if (_deviceRegistry.AddDevice(device))
        {
            _sdlInputEvents.ConnectionEvents.Enqueue(new ConnectionEvent(device, timestamp, true));
        }

#if DEBUG
        InputLog.Debug($"DEVICE ADDED: {typeof(T)} (sdl ID: {id})");
#endif
        return true;
    }

    private bool RemoveDevice<T>(uint sdlId, long timestamp)
        where T : SdlDevice, ISdlDevice<T>
    {
        if (_deviceRegistry.RemoveDeviceWithSdlId<T>(sdlId, out var device))
        {
            _sdlInputEvents.ConnectionEvents.Enqueue(new ConnectionEvent(device, timestamp, false));

            // todo - defer disposal for after event invocation
            try
            {
                device.Dispose();
            }
            catch (Exception ex)
            {
                InputLog.Error($"Failed to dispose device {device.Id}: {ex}");
            }

            // device IDs may have changed when a device was removed, so we need to refresh them
            RefreshDeviceIds(_deviceRegistry.Devices);
            return true;
        }

        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ContainsDevice(nint uniqueId) => _deviceRegistry.ContainsDevice(uniqueId);

    /// <summary>
    /// Refreshes the SDL IDs of all devices in the registry with gamepad-like identifiers
    /// </summary>
    /// <param name="devices"></param>
    private static void RefreshDeviceIds(IReadOnlyList<SdlDevice> devices)
    {
        for (var i = 0; i < devices.Count; i++)
        {
            if (devices[i] is IOrderedDevice d)
            {
                d.RefreshSdlId();
            }
        }
    }

    /// <summary>
    /// A small struct encapsulating the device registry - for add, remove, and contains operations.
    /// </summary>
    private readonly struct DeviceRegistry
    {
        public IReadOnlyList<SdlDevice> Devices => _devices;
        private readonly List<SdlDevice> _devices;

        public DeviceRegistry(List<SdlDevice> sdlDevices) => _devices = sdlDevices;

        public bool AddDevice<T>(T device)
            where T : SdlDevice, ISdlDevice<T>
        {
            foreach (var existing in _devices)
            {
                if(existing.SdlDeviceId == device.SdlDeviceId)
                {
                    InputLog.Error(
                        $"Tried to add device with id {device.Id} that was already registered"
                    );
                    return false;
                }
            }

            _devices.Add(device);
            return true;
        }

        public bool RemoveDeviceWithSdlId<T>(uint sdlId, [NotNullWhen(true)] out SdlDevice? device)
            where T : SdlDevice, ISdlDevice<T>
        {
            for (var index = 0; index < _devices.Count; index++)
            {
                var existing = _devices[index];
                if (existing.SdlDeviceId == sdlId)
                {
                    device = existing;
                    _devices.RemoveAt(index);
                    return true;
                }
            }

            // we never used this device to begin with, so just ignore its removal
            device = null;
            return false;
        }

        public bool ContainsDevice(nint uniqueId)
        {
            foreach (var device in _devices)
            {
                if (device.Id == uniqueId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
