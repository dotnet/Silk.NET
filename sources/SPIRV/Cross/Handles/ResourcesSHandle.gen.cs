// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_resources_s")]
public readonly unsafe partial struct ResourcesSHandle : IEquatable<ResourcesSHandle>
{
    public readonly void* Handle;

    public ResourcesSHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(ResourcesSHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is ResourcesSHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(ResourcesSHandle left, ResourcesSHandle right) =>
        left.Equals(right);

    public static bool operator !=(ResourcesSHandle left, ResourcesSHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(ResourcesSHandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(ResourcesSHandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator ResourcesSHandle(NullPtr _) => default;
}
