// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiMatrix3x3t")]
public readonly unsafe partial struct Matrix3x3THandle : IEquatable<Matrix3x3THandle>
{
    public readonly void* Handle;

    public Matrix3x3THandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(Matrix3x3THandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is Matrix3x3THandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(Matrix3x3THandle left, Matrix3x3THandle right) =>
        left.Equals(right);

    public static bool operator !=(Matrix3x3THandle left, Matrix3x3THandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(Matrix3x3THandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(Matrix3x3THandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator Matrix3x3THandle(NullPtr _) => default;
}
