// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvRayFlagsMask_")]
[Flags]
public enum RayFlagsMask
{
    [NativeName("SpvRayFlagsMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvRayFlagsOpaqueKHRMask")]
    OpaqueMaskKHR = 0x1,

    [NativeName("SpvRayFlagsNoOpaqueKHRMask")]
    NoOpaqueMaskKHR = 0x2,

    [NativeName("SpvRayFlagsTerminateOnFirstHitKHRMask")]
    TerminateOnFirstHitMaskKHR = 0x4,

    [NativeName("SpvRayFlagsSkipClosestHitShaderKHRMask")]
    SkipClosestHitShaderMaskKHR = 0x8,

    [NativeName("SpvRayFlagsCullBackFacingTrianglesKHRMask")]
    CullBackFacingTrianglesMaskKHR = 0x10,

    [NativeName("SpvRayFlagsCullFrontFacingTrianglesKHRMask")]
    CullFrontFacingTrianglesMaskKHR = 0x20,

    [NativeName("SpvRayFlagsCullOpaqueKHRMask")]
    CullOpaqueMaskKHR = 0x40,

    [NativeName("SpvRayFlagsCullNoOpaqueKHRMask")]
    CullNoOpaqueMaskKHR = 0x80,

    [NativeName("SpvRayFlagsSkipBuiltinPrimitivesNVMask")]
    SkipBuiltinPrimitivesMaskNV = 0x100,

    [NativeName("SpvRayFlagsSkipTrianglesKHRMask")]
    SkipTrianglesMaskKHR = 0x100,

    [NativeName("SpvRayFlagsSkipAABBsKHRMask")]
    SkipAabBsMaskKHR = 0x200,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateEXTMask")]
    ForceOpacityMicromap2StateMaskEXT = 0x400,
}
