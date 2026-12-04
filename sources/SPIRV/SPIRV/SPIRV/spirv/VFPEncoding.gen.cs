// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFPEncoding_")]
public enum VFPEncoding : uint
{
    [NativeName("SpvFPEncodingBFloat16KHR")]
    BFloat16Khr = 0,

    [NativeName("SpvFPEncodingFloat8E4M3EXT")]
    Float8E4M3Ext = 4214,

    [NativeName("SpvFPEncodingFloat8E5M2EXT")]
    Float8E5M2Ext = 4215,

    [NativeName("SpvFPEncodingMax")]
    Max = 2147483647,
}
