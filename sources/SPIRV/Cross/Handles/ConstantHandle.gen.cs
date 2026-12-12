// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_constant_s")]
public readonly unsafe partial struct ConstantHandle : IEquatable<ConstantHandle>
{
    public readonly void* Handle;

    public ConstantHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(ConstantHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is ConstantHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(ConstantHandle left, ConstantHandle right) => left.Equals(right);

    public static bool operator !=(ConstantHandle left, ConstantHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(ConstantHandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(ConstantHandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator ConstantHandle(NullPtr _) => default;
}
