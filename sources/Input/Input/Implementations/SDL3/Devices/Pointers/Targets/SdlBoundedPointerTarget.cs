// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.Maths;
using Silk.NET.SDL;

namespace Silk.NET.Input.SDL3.Devices.Pointers.Targets;

internal abstract class SdlBoundedPointerTarget : IPointerTarget
{
    protected SdlBoundedPointerTarget(ISdl backend)
    {
        NativeBackend = backend;
    }

    internal ISdl NativeBackend { get; }

    public Box3D<float> Bounds { get; private set; }

    public bool UpdateBounds()
    {
        var previous = Bounds;

        if (TryCalculateBounds(out var newBounds))
        {
            Bounds = newBounds;
        }

        return previous != Bounds;
    }

    protected abstract bool TryCalculateBounds(out Box3D<float> bounds);

    public bool Move(Vector2D<float> newPosXy)
    {
        var currentPos = Bounds.Min;
        if (newPosXy == new Vector2D<float>(currentPos.X, currentPos.Y))
        {
            return false;
        }

        var currentSize = Bounds.Size;
        var newPos = new Vector3D<float>(newPosXy.X, newPosXy.Y, 0);
        Bounds = new Box3D<float>(newPos, newPos + currentSize);
        return true;
    }

    public bool Resize(Vector2D<float> newSize2)
    {
        var box3D = Bounds;
        var currentSize = box3D.Size;
        if (newSize2 == new Vector2D<float>(currentSize.X, currentSize.Y))
        {
            return false;
        }

        var currentPos = box3D.Min;
        var newSize = new Vector3D<float>(newSize2.X, newSize2.Y, 0);
        Bounds = new Box3D<float>(currentPos, currentPos + newSize);
        return true;
    }
}
