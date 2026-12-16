// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPEncoding_")]
public enum FPEncoding
{
    [NativeName("SpvFPEncodingBFloat16KHR")]
    BFloat16KHR = 0,

    [NativeName("SpvFPEncodingFloat8E4M3EXT")]
    Float8E4M3EXT = 4214,

    [NativeName("SpvFPEncodingFloat8E5M2EXT")]
    Float8E5M2EXT = 4215,

    [NativeName("SpvFPEncodingFloat6E2M3EXT")]
    Float6E2M3EXT = 4223,

    [NativeName("SpvFPEncodingFloat6E3M2EXT")]
    Float6E3M2EXT = 4224,

    [NativeName("SpvFPEncodingFloat4E2M1EXT")]
    Float4E2M1EXT = 4225,

    [NativeName("SpvFPEncodingFloat8UnsignedE8M0EXT")]
    Float8UnsignedE8M0EXT = 4226,

    [NativeName("SpvFPEncodingMXInt8EXT")]
    MXInt8EXT = 4227,
}
