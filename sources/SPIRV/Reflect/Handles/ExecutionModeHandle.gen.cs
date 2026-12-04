// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvExecutionMode_")]
public readonly unsafe partial struct ExecutionModeHandle : IEquatable<ExecutionModeHandle>
{
    public readonly void* Handle;

    public ExecutionModeHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(ExecutionModeHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is ExecutionModeHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(ExecutionModeHandle left, ExecutionModeHandle right) =>
        left.Equals(right);

    public static bool operator !=(ExecutionModeHandle left, ExecutionModeHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(ExecutionModeHandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(ExecutionModeHandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator ExecutionModeHandle(NullPtr _) => default;
}
