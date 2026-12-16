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
    None = 0x0,

    [NativeName("SpvRayFlagsOpaqueKHRMask")]
    OpaqueKHR = 0x1,

    [NativeName("SpvRayFlagsNoOpaqueKHRMask")]
    NoOpaqueKHR = 0x2,

    [NativeName("SpvRayFlagsTerminateOnFirstHitKHRMask")]
    TerminateOnFirstHitKHR = 0x4,

    [NativeName("SpvRayFlagsSkipClosestHitShaderKHRMask")]
    SkipClosestHitShaderKHR = 0x8,

    [NativeName("SpvRayFlagsCullBackFacingTrianglesKHRMask")]
    CullBackFacingTrianglesKHR = 0x10,

    [NativeName("SpvRayFlagsCullFrontFacingTrianglesKHRMask")]
    CullFrontFacingTrianglesKHR = 0x20,

    [NativeName("SpvRayFlagsCullOpaqueKHRMask")]
    CullOpaqueKHR = 0x40,

    [NativeName("SpvRayFlagsCullNoOpaqueKHRMask")]
    CullNoOpaqueKHR = 0x80,

    [NativeName("SpvRayFlagsSkipBuiltinPrimitivesNVMask")]
    SkipBuiltinPrimitivesNV = 0x100,

    [NativeName("SpvRayFlagsSkipTrianglesKHRMask")]
    SkipTrianglesKHR = 0x100,

    [NativeName("SpvRayFlagsSkipAABBsKHRMask")]
    SkipAabBsKHR = 0x200,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateEXTMask")]
    ForceOpacityMicromap2StateEXT = 0x400,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateKHRMask")]
    ForceOpacityMicromap2StateKHR = 0x400,
}
