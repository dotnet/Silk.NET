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
    OpaqueKHR = 0,

    [NativeName("SpvRayFlagsNoOpaqueKHRShift")]
    NoOpaqueKHR = 1,

    [NativeName("SpvRayFlagsTerminateOnFirstHitKHRShift")]
    TerminateOnFirstHitKHR = 2,

    [NativeName("SpvRayFlagsSkipClosestHitShaderKHRShift")]
    SkipClosestHitShaderKHR = 3,

    [NativeName("SpvRayFlagsCullBackFacingTrianglesKHRShift")]
    CullBackFacingTrianglesKHR = 4,

    [NativeName("SpvRayFlagsCullFrontFacingTrianglesKHRShift")]
    CullFrontFacingTrianglesKHR = 5,

    [NativeName("SpvRayFlagsCullOpaqueKHRShift")]
    CullOpaqueKHR = 6,

    [NativeName("SpvRayFlagsCullNoOpaqueKHRShift")]
    CullNoOpaqueKHR = 7,

    [NativeName("SpvRayFlagsSkipBuiltinPrimitivesNVShift")]
    SkipBuiltinPrimitivesNV = 8,

    [NativeName("SpvRayFlagsSkipTrianglesKHRShift")]
    SkipTrianglesKHR = 8,

    [NativeName("SpvRayFlagsSkipAABBsKHRShift")]
    SkipAabBsKHR = 9,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateEXTShift")]
    ForceOpacityMicromap2StateEXT = 10,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateKHRShift")]
    ForceOpacityMicromap2StateKHR = 10,
}
