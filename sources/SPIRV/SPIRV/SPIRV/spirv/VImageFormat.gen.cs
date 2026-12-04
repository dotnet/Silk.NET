// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvImageFormat_")]
public enum VImageFormat : uint
{
    [NativeName("SpvImageFormatUnknown")]
    Unknown = 0,

    [NativeName("SpvImageFormatRgba32f")]
    Rgba32F = 1,

    [NativeName("SpvImageFormatRgba16f")]
    Rgba16F = 2,

    [NativeName("SpvImageFormatR32f")]
    R32F = 3,

    [NativeName("SpvImageFormatRgba8")]
    Rgba8 = 4,

    [NativeName("SpvImageFormatRgba8Snorm")]
    Rgba8Snorm = 5,

    [NativeName("SpvImageFormatRg32f")]
    Rg32F = 6,

    [NativeName("SpvImageFormatRg16f")]
    Rg16F = 7,

    [NativeName("SpvImageFormatR11fG11fB10f")]
    R11FG11FB10F = 8,

    [NativeName("SpvImageFormatR16f")]
    R16F = 9,

    [NativeName("SpvImageFormatRgba16")]
    Rgba16 = 10,

    [NativeName("SpvImageFormatRgb10A2")]
    Rgb10A2 = 11,

    [NativeName("SpvImageFormatRg16")]
    Rg16 = 12,

    [NativeName("SpvImageFormatRg8")]
    Rg8 = 13,

    [NativeName("SpvImageFormatR16")]
    R16 = 14,

    [NativeName("SpvImageFormatR8")]
    R8 = 15,

    [NativeName("SpvImageFormatRgba16Snorm")]
    Rgba16Snorm = 16,

    [NativeName("SpvImageFormatRg16Snorm")]
    Rg16Snorm = 17,

    [NativeName("SpvImageFormatRg8Snorm")]
    Rg8Snorm = 18,

    [NativeName("SpvImageFormatR16Snorm")]
    R16Snorm = 19,

    [NativeName("SpvImageFormatR8Snorm")]
    R8Snorm = 20,

    [NativeName("SpvImageFormatRgba32i")]
    Rgba32I = 21,

    [NativeName("SpvImageFormatRgba16i")]
    Rgba16I = 22,

    [NativeName("SpvImageFormatRgba8i")]
    Rgba8I = 23,

    [NativeName("SpvImageFormatR32i")]
    R32I = 24,

    [NativeName("SpvImageFormatRg32i")]
    Rg32I = 25,

    [NativeName("SpvImageFormatRg16i")]
    Rg16I = 26,

    [NativeName("SpvImageFormatRg8i")]
    Rg8I = 27,

    [NativeName("SpvImageFormatR16i")]
    R16I = 28,

    [NativeName("SpvImageFormatR8i")]
    R8I = 29,

    [NativeName("SpvImageFormatRgba32ui")]
    Rgba32Ui = 30,

    [NativeName("SpvImageFormatRgba16ui")]
    Rgba16Ui = 31,

    [NativeName("SpvImageFormatRgba8ui")]
    Rgba8Ui = 32,

    [NativeName("SpvImageFormatR32ui")]
    R32Ui = 33,

    [NativeName("SpvImageFormatRgb10a2ui")]
    Rgb10A2Ui = 34,

    [NativeName("SpvImageFormatRg32ui")]
    Rg32Ui = 35,

    [NativeName("SpvImageFormatRg16ui")]
    Rg16Ui = 36,

    [NativeName("SpvImageFormatRg8ui")]
    Rg8Ui = 37,

    [NativeName("SpvImageFormatR16ui")]
    R16Ui = 38,

    [NativeName("SpvImageFormatR8ui")]
    R8Ui = 39,

    [NativeName("SpvImageFormatR64ui")]
    R64Ui = 40,

    [NativeName("SpvImageFormatR64i")]
    R64I = 41,

    [NativeName("SpvImageFormatMax")]
    Max = 2147483647,
}
