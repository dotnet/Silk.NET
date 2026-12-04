// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectFormat")]
public enum ReflectFormat : uint
{
    [NativeName("SPV_REFLECT_FORMAT_UNDEFINED")]
    Undefined = 0,

    [NativeName("SPV_REFLECT_FORMAT_R16_UINT")]
    R16Uint = 74,

    [NativeName("SPV_REFLECT_FORMAT_R16_SINT")]
    R16Sint = 75,

    [NativeName("SPV_REFLECT_FORMAT_R16_SFLOAT")]
    R16Sfloat = 76,

    [NativeName("SPV_REFLECT_FORMAT_R16G16_UINT")]
    R16G16Uint = 81,

    [NativeName("SPV_REFLECT_FORMAT_R16G16_SINT")]
    R16G16Sint = 82,

    [NativeName("SPV_REFLECT_FORMAT_R16G16_SFLOAT")]
    R16G16Sfloat = 83,

    [NativeName("SPV_REFLECT_FORMAT_R16G16B16_UINT")]
    R16G16B16Uint = 88,

    [NativeName("SPV_REFLECT_FORMAT_R16G16B16_SINT")]
    R16G16B16Sint = 89,

    [NativeName("SPV_REFLECT_FORMAT_R16G16B16_SFLOAT")]
    R16G16B16Sfloat = 90,

    [NativeName("SPV_REFLECT_FORMAT_R16G16B16A16_UINT")]
    R16G16B16A16Uint = 95,

    [NativeName("SPV_REFLECT_FORMAT_R16G16B16A16_SINT")]
    R16G16B16A16Sint = 96,

    [NativeName("SPV_REFLECT_FORMAT_R16G16B16A16_SFLOAT")]
    R16G16B16A16Sfloat = 97,

    [NativeName("SPV_REFLECT_FORMAT_R32_UINT")]
    R32Uint = 98,

    [NativeName("SPV_REFLECT_FORMAT_R32_SINT")]
    R32Sint = 99,

    [NativeName("SPV_REFLECT_FORMAT_R32_SFLOAT")]
    R32Sfloat = 100,

    [NativeName("SPV_REFLECT_FORMAT_R32G32_UINT")]
    R32G32Uint = 101,

    [NativeName("SPV_REFLECT_FORMAT_R32G32_SINT")]
    R32G32Sint = 102,

    [NativeName("SPV_REFLECT_FORMAT_R32G32_SFLOAT")]
    R32G32Sfloat = 103,

    [NativeName("SPV_REFLECT_FORMAT_R32G32B32_UINT")]
    R32G32B32Uint = 104,

    [NativeName("SPV_REFLECT_FORMAT_R32G32B32_SINT")]
    R32G32B32Sint = 105,

    [NativeName("SPV_REFLECT_FORMAT_R32G32B32_SFLOAT")]
    R32G32B32Sfloat = 106,

    [NativeName("SPV_REFLECT_FORMAT_R32G32B32A32_UINT")]
    R32G32B32A32Uint = 107,

    [NativeName("SPV_REFLECT_FORMAT_R32G32B32A32_SINT")]
    R32G32B32A32Sint = 108,

    [NativeName("SPV_REFLECT_FORMAT_R32G32B32A32_SFLOAT")]
    R32G32B32A32Sfloat = 109,

    [NativeName("SPV_REFLECT_FORMAT_R64_UINT")]
    R64Uint = 110,

    [NativeName("SPV_REFLECT_FORMAT_R64_SINT")]
    R64Sint = 111,

    [NativeName("SPV_REFLECT_FORMAT_R64_SFLOAT")]
    R64Sfloat = 112,

    [NativeName("SPV_REFLECT_FORMAT_R64G64_UINT")]
    R64G64Uint = 113,

    [NativeName("SPV_REFLECT_FORMAT_R64G64_SINT")]
    R64G64Sint = 114,

    [NativeName("SPV_REFLECT_FORMAT_R64G64_SFLOAT")]
    R64G64Sfloat = 115,

    [NativeName("SPV_REFLECT_FORMAT_R64G64B64_UINT")]
    R64G64B64Uint = 116,

    [NativeName("SPV_REFLECT_FORMAT_R64G64B64_SINT")]
    R64G64B64Sint = 117,

    [NativeName("SPV_REFLECT_FORMAT_R64G64B64_SFLOAT")]
    R64G64B64Sfloat = 118,

    [NativeName("SPV_REFLECT_FORMAT_R64G64B64A64_UINT")]
    R64G64B64A64Uint = 119,

    [NativeName("SPV_REFLECT_FORMAT_R64G64B64A64_SINT")]
    R64G64B64A64Sint = 120,

    [NativeName("SPV_REFLECT_FORMAT_R64G64B64A64_SFLOAT")]
    R64G64B64A64Sfloat = 121,
}
