// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_optimizer_options_t")]
public readonly unsafe partial struct OptimizerOptionsTHandle : IEquatable<OptimizerOptionsTHandle>
{
    public readonly void* Handle;

    public OptimizerOptionsTHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(OptimizerOptionsTHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) =>
        obj is OptimizerOptionsTHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(OptimizerOptionsTHandle left, OptimizerOptionsTHandle right) =>
        left.Equals(right);

    public static bool operator !=(OptimizerOptionsTHandle left, OptimizerOptionsTHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(OptimizerOptionsTHandle left, NullPtr right) =>
        left.Equals(right);

    public static bool operator !=(OptimizerOptionsTHandle left, NullPtr right) =>
        !left.Equals(right);

    public static implicit operator OptimizerOptionsTHandle(NullPtr _) => default;
}
