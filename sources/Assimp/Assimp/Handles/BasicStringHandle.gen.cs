// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("basic_string")]
public readonly unsafe partial struct BasicStringHandle : IEquatable<BasicStringHandle>
{
    public readonly void* Handle;

    public BasicStringHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(BasicStringHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is BasicStringHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(BasicStringHandle left, BasicStringHandle right) =>
        left.Equals(right);

    public static bool operator !=(BasicStringHandle left, BasicStringHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(BasicStringHandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(BasicStringHandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator BasicStringHandle(NullPtr _) => default;
}
