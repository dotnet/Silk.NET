// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Silk.NET.Input.SDL3.Devices.Pointers;
using Silk.NET.Input.SDL3.Devices.Pointers.Targets;
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3;

internal unsafe partial class SdlInputBackend
{
    // private static uint? GetDisplayId(SilkSdlDisplayHandle x) => x.Id;

    public bool TryGetFocusedWindowHandle(out WindowHandle handle)
    {
        if (_focusedWindow is { } windowHandle)
        {
            handle = windowHandle;
            return true;
        }

        var focusedWindow = Sdl.GetMouseFocus();
        if (focusedWindow != default)
        {
            InputLog.Warn("Backend has not yet updated its focused window prior to input event");
            _focusedWindow = handle = focusedWindow;
            return true;
        }

        handle = default;
        return false;
    }

    private static uint? GetWindowId(WindowHandle x)
    {
        if (x.Handle == null)
        {
            return null;
        }

        var windowId = SDL.Sdl.GetWindowID(x);
        if (windowId == 0)
        {
            SdlLog.Error("Failed to get window ID");
            return null;
        }

        return windowId;
    }

    public bool TryGetVirtualTouchpad(
        nint ownerId,
        int touchpadId,
        long timestamp,
        [NotNullWhen(true)] out SdlTouchSurface? device,
        [NotNullWhen(true)] out ISimulatedPointerTarget? target
    )
    {
        var hash = HashCode.Combine(ownerId, touchpadId);
        ulong id = Unsafe.As<int, uint>(ref hash);
        if (!TryGetOrCreateDevice(id, timestamp, out device, isSimulated: true))
        {
            target = null;
            return false;
        }

        target = device.ApplySimulatedTarget(CreateSimulatedTarget);

#if DEBUG
        System.Diagnostics.Debug.Assert(device.IsSimulated);
        System.Diagnostics.Debug.Assert(device.Targets.Count == 1);
        System.Diagnostics.Debug.Assert(device.Targets[0] == target);
#endif
        return true;

        static ISimulatedPointerTarget CreateSimulatedTarget(ISdl backend) =>
            new SimulatedPointerTarget(backend);
    }

    internal bool TryGetOrCreatePointerTargetForWindow(
        WindowHandle window,
        [NotNullWhen(true)] out SdlWindowTarget? target
    )
    {
        if (window.Handle is null)
        {
            target = null;
            return false;
        }

        var id = GetWindowId(window);

        if (id is null)
        {
            SdlLog.Error("Failed to get id for window");
            target = null;
            return false;
        }

        if (TryGetPointerTargetForWindowId(id.Value, _sdlWindowTargets, out target))
        {
            return true;
        }

        target = AddWindowTargetWithId(Sdl, _sdlWindowTargets, id.Value, window);
        return true;
    }

    private bool TryGetOrCreatePointerTargetForWindow(
        uint windowId,
        [NotNullWhen(true)] out SdlWindowTarget? target
    )
    {
        if (TryGetPointerTargetForWindowId(windowId, _sdlWindowTargets, out target))
        {
            return true;
        }

        var id = Sdl.GetWindowFromID(windowId);
        if (id.Handle is null)
        {
            SdlLog.Error("Failed to get id for window");
            target = null;
            return false;
        }

        var handle = Sdl.GetWindowFromID(windowId);
        if (handle.Handle is null)
        {
            SdlLog.Error("Failed to get id for new window target");
            target = null;
            return false;
        }

        target = AddWindowTargetWithId(Sdl, _sdlWindowTargets, windowId, handle);
        return true;
    }

    private static SdlWindowTarget AddWindowTargetWithId(
        ISdl backend,
        List<SdlWindowTarget> targets,
        uint id,
        WindowHandle window
    )
    {
        var newTarget = SdlWindowTarget.Create(backend, id, window);
        newTarget.UpdateBounds();
        targets.Add(newTarget);
        return newTarget;
    }

    private static bool TryGetPointerTargetForWindowId(
        uint id,
        List<SdlWindowTarget> targets,
        [NotNullWhen(true)] out SdlWindowTarget? target
    )
    {
        if (id == 0)
        {
            target = null;
            return false;
        }

        for (var i = 0; i < targets.Count; ++i)
        {
            var t = targets[i];
            if (t.Id == id)
            {
                target = t;
                return true;
            }
        }

        target = null;
        return false;
    }

    private void OnWindowMove(in WindowEvent evt, long timestamp)
    {
        if (!TryGetOrCreatePointerTargetForWindow(evt.WindowID, out var target))
        {
            return;
        }

        var bounds = target.Bounds;
        if (!target.Move(new Vector2D<float>(evt.Data1, evt.Data2)))
        {
            return;
        }

        SdlLog.Debug("Window move");

        for (var index = 0; index < _deviceRegistry.Devices.Count; index++)
        {
            if (_deviceRegistry.Devices[index] is SdlPointerDevice pointerDevice)
            {
                pointerDevice.TargetChanged(target, timestamp, oldBounds: bounds);
            }
        }
    }

    private void OnWindowDestroyed(in WindowEvent evt, long timestamp)
    {
        if (!TryGetPointerTargetForWindowId(evt.WindowID, _sdlWindowTargets, out var target))
        {
            return;
        }

        SdlLog.Debug("Window destroyed");
        for (var index = 0; index < _deviceRegistry.Devices.Count; index++)
        {
            if (_deviceRegistry.Devices[index] is SdlPointerDevice pointerDevice)
            {
                pointerDevice.TargetDestroyed(target, timestamp);
            }
        }
    }

    private void OnWindowUnclearMotion(in WindowEvent evt, long timestamp)
    {
        if (!TryGetPointerTargetForWindowId(evt.WindowID, _sdlWindowTargets, out var target))
        {
            return;
        }

        var previous = target.Bounds;
        if (!target.UpdateBounds())
        {
            return; // nothing has changed
        }

        SdlLog.Debug("Window unclear motion");

        for (var index = 0; index < _deviceRegistry.Devices.Count; index++)
        {
            if (_deviceRegistry.Devices[index] is SdlPointerDevice pointerDevice)
            {
                pointerDevice.TargetChanged(target, timestamp, oldBounds: previous);
            }
        }
    }

    private void OnWindowResized(in WindowEvent evt, long timestamp)
    {
        if (!TryGetOrCreatePointerTargetForWindow(evt.WindowID, out var target))
        {
            return;
        }

        var previous = target.Bounds;
        if (!target.Resize(new Vector2D<float>(evt.Data1, evt.Data2)))
        {
            return;
        }

        var devices = _deviceRegistry.Devices;
        for (var index = 0; index < devices.Count; index++)
        {
            if (devices[index] is SdlPointerDevice pointerDevice)
            {
                pointerDevice.TargetChanged(target, timestamp, oldBounds: previous);
            }
        }
    }

    private readonly List<SdlWindowTarget> _sdlWindowTargets = new();
    // private readonly List<SdlDisplayTarget> _sdlDisplayTargets = new();
}
