// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFragmentShadingRateShift_")]
public enum VFragmentShadingRateShift : uint
{
    [NativeName("SpvFragmentShadingRateVertical2PixelsShift")]
    Vertical2PixelsShift = 0,

    [NativeName("SpvFragmentShadingRateVertical4PixelsShift")]
    Vertical4PixelsShift = 1,

    [NativeName("SpvFragmentShadingRateHorizontal2PixelsShift")]
    Horizontal2PixelsShift = 2,

    [NativeName("SpvFragmentShadingRateHorizontal4PixelsShift")]
    Horizontal4PixelsShift = 3,

    [NativeName("SpvFragmentShadingRateMax")]
    Max = 2147483647,
}
