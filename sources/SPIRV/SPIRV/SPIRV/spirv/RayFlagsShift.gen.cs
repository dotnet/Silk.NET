// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvRayFlagsShift_")]
public enum RayFlagsShift
{
    [NativeName("SpvRayFlagsOpaqueKHRShift")]
    OpaqueShiftKHR = 0,

    [NativeName("SpvRayFlagsNoOpaqueKHRShift")]
    NoOpaqueShiftKHR = 1,

    [NativeName("SpvRayFlagsTerminateOnFirstHitKHRShift")]
    TerminateOnFirstHitShiftKHR = 2,

    [NativeName("SpvRayFlagsSkipClosestHitShaderKHRShift")]
    SkipClosestHitShaderShiftKHR = 3,

    [NativeName("SpvRayFlagsCullBackFacingTrianglesKHRShift")]
    CullBackFacingTrianglesShiftKHR = 4,

    [NativeName("SpvRayFlagsCullFrontFacingTrianglesKHRShift")]
    CullFrontFacingTrianglesShiftKHR = 5,

    [NativeName("SpvRayFlagsCullOpaqueKHRShift")]
    CullOpaqueShiftKHR = 6,

    [NativeName("SpvRayFlagsCullNoOpaqueKHRShift")]
    CullNoOpaqueShiftKHR = 7,

    [NativeName("SpvRayFlagsSkipBuiltinPrimitivesNVShift")]
    SkipBuiltinPrimitivesShiftNV = 8,

    [NativeName("SpvRayFlagsSkipTrianglesKHRShift")]
    SkipTrianglesShiftKHR = 8,

    [NativeName("SpvRayFlagsSkipAABBsKHRShift")]
    SkipAabBsShiftKHR = 9,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateEXTShift")]
    ForceOpacityMicromap2StateShiftEXT = 10,
}
