// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_fuzzer_options_t")]
public readonly unsafe partial struct FuzzerOptionsHandle : IEquatable<FuzzerOptionsHandle>
{
    public readonly void* Handle;

    public FuzzerOptionsHandle(void* handle)
    {
        Handle = handle;
    }

    public bool Equals(FuzzerOptionsHandle other) => Handle == other.Handle;

    public override bool Equals(object? obj) => obj is FuzzerOptionsHandle other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((nuint)Handle);

    public static bool operator ==(FuzzerOptionsHandle left, FuzzerOptionsHandle right) =>
        left.Equals(right);

    public static bool operator !=(FuzzerOptionsHandle left, FuzzerOptionsHandle right) =>
        !left.Equals(right);

    public bool Equals(NullPtr _) => Handle is null;

    public static bool operator ==(FuzzerOptionsHandle left, NullPtr right) => left.Equals(right);

    public static bool operator !=(FuzzerOptionsHandle left, NullPtr right) => !left.Equals(right);

    public static implicit operator FuzzerOptionsHandle(NullPtr _) => default;
}
