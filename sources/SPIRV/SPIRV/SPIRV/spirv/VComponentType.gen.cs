// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvComponentType_")]
public enum VComponentType : uint
{
    [NativeName("SpvComponentTypeFloat16NV")]
    Float16NV = 0,

    [NativeName("SpvComponentTypeFloat32NV")]
    Float32NV = 1,

    [NativeName("SpvComponentTypeFloat64NV")]
    Float64NV = 2,

    [NativeName("SpvComponentTypeSignedInt8NV")]
    SignedInt8NV = 3,

    [NativeName("SpvComponentTypeSignedInt16NV")]
    SignedInt16NV = 4,

    [NativeName("SpvComponentTypeSignedInt32NV")]
    SignedInt32NV = 5,

    [NativeName("SpvComponentTypeSignedInt64NV")]
    SignedInt64NV = 6,

    [NativeName("SpvComponentTypeUnsignedInt8NV")]
    UnsignedInt8NV = 7,

    [NativeName("SpvComponentTypeUnsignedInt16NV")]
    UnsignedInt16NV = 8,

    [NativeName("SpvComponentTypeUnsignedInt32NV")]
    UnsignedInt32NV = 9,

    [NativeName("SpvComponentTypeUnsignedInt64NV")]
    UnsignedInt64NV = 10,

    [NativeName("SpvComponentTypeSignedInt8PackedNV")]
    SignedInt8PackedNV = 1000491000,

    [NativeName("SpvComponentTypeUnsignedInt8PackedNV")]
    UnsignedInt8PackedNV = 1000491001,

    [NativeName("SpvComponentTypeFloatE4M3NV")]
    FloatE4M3NV = 1000491002,

    [NativeName("SpvComponentTypeFloatE5M2NV")]
    FloatE5M2NV = 1000491003,

    [NativeName("SpvComponentTypeMax")]
    Max = 2147483647,
}
