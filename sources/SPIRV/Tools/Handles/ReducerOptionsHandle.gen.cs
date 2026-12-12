// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_reducer_options_t")]
public readonly unsafe partial struct ReducerOptionsHandle : IEquatable<ReducerOptionsHandle>
{
    public readonly void* Handle;

    public ReducerOptionsHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(ReducerOptionsHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is ReducerOptionsHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(ReducerOptionsHandle left, ReducerOptionsHandle right) =>
        left.Equals(right);

    public static bool operator !=(ReducerOptionsHandle left, ReducerOptionsHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(ReducerOptionsHandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(ReducerOptionsHandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator ReducerOptionsHandle(NullPtr _) => default;
}
