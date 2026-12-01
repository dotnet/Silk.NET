// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiColor4t")]
public readonly unsafe partial struct Color4THandle : IEquatable<Color4THandle>
{
    public readonly void* Handle;

    public Color4THandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(Color4THandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is Color4THandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(Color4THandle left, Color4THandle right) => left.Equals(right);

    public static bool operator !=(Color4THandle left, Color4THandle right) => !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(Color4THandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(Color4THandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator Color4THandle(NullPtr _) => default;
}
