// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;
using Silk.NET.Maths;

namespace Silk.NET.Input.SDL3.Extensions;

internal static class MathExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Box2D<float> ExtendBy(this Box2D<float> box, Box2D<float> other) =>
        new(Vector2D.Min(box.Min, other.Min), Vector2D.Max(box.Max, other.Max));
}
