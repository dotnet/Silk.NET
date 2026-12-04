// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvRayFlagsShift_")]
public enum VRayFlagsShift : uint
{
    [NativeName("SpvRayFlagsOpaqueKHRShift")]
    OpaqueKhrShift = 0,

    [NativeName("SpvRayFlagsNoOpaqueKHRShift")]
    NoOpaqueKhrShift = 1,

    [NativeName("SpvRayFlagsTerminateOnFirstHitKHRShift")]
    TerminateOnFirstHitKhrShift = 2,

    [NativeName("SpvRayFlagsSkipClosestHitShaderKHRShift")]
    SkipClosestHitShaderKhrShift = 3,

    [NativeName("SpvRayFlagsCullBackFacingTrianglesKHRShift")]
    CullBackFacingTrianglesKhrShift = 4,

    [NativeName("SpvRayFlagsCullFrontFacingTrianglesKHRShift")]
    CullFrontFacingTrianglesKhrShift = 5,

    [NativeName("SpvRayFlagsCullOpaqueKHRShift")]
    CullOpaqueKhrShift = 6,

    [NativeName("SpvRayFlagsCullNoOpaqueKHRShift")]
    CullNoOpaqueKhrShift = 7,

    [NativeName("SpvRayFlagsSkipBuiltinPrimitivesNVShift")]
    SkipBuiltinPrimitivesNVShift = 8,

    [NativeName("SpvRayFlagsSkipTrianglesKHRShift")]
    SkipTrianglesKhrShift = 8,

    [NativeName("SpvRayFlagsSkipAABBsKHRShift")]
    SkipAabBsKhrShift = 9,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateEXTShift")]
    ForceOpacityMicromap2StateExtShift = 10,

    [NativeName("SpvRayFlagsMax")]
    Max = 2147483647,
}
