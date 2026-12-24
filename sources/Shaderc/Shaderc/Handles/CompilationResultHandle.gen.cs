// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_compilation_result")]
public readonly unsafe partial struct CompilationResultHandle : IEquatable<CompilationResultHandle>
{
    public readonly void* Handle;

    public CompilationResultHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(CompilationResultHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) =>
        obj is CompilationResultHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(CompilationResultHandle left, CompilationResultHandle right) =>
        left.Equals(right);

    public static bool operator !=(CompilationResultHandle left, CompilationResultHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(CompilationResultHandle left, NullPtr right) =>
        left.Equals(right);

    public static bool operator !=(CompilationResultHandle left, NullPtr right) =>
        !left.Equals(right);

    public static implicit operator CompilationResultHandle(NullPtr _) => default;
}
