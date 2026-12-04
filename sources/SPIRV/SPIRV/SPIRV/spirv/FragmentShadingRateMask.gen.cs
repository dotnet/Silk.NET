// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvFragmentShadingRateMask_")]
[Flags]
public enum FragmentShadingRateMask : uint
{
    [NativeName("SpvFragmentShadingRateMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvFragmentShadingRateVertical2PixelsMask")]
    Vertical2PixelsMask = 0x1,

    [NativeName("SpvFragmentShadingRateVertical4PixelsMask")]
    Vertical4PixelsMask = 0x2,

    [NativeName("SpvFragmentShadingRateHorizontal2PixelsMask")]
    Horizontal2PixelsMask = 0x4,

    [NativeName("SpvFragmentShadingRateHorizontal4PixelsMask")]
    Horizontal4PixelsMask = 0x8,
}
