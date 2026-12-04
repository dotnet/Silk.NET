// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_endianness_t")]
public enum EndiannessT : uint
{
    [NativeName("SPV_ENDIANNESS_LITTLE")]
    EndiannessLittle = 0,

    [NativeName("SPV_ENDIANNESS_BIG")]
    EndiannessBig = 1,

    [NativeName("SPV_FORCE_32BIT_spv_endianness_t")]
    Force32BitSpvEndiannessT = 2147483647,
}
