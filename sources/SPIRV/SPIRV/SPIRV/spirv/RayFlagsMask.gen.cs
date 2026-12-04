// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvRayFlagsMask_")]
[Flags]
public enum RayFlagsMask : uint
{
    [NativeName("SpvRayFlagsMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvRayFlagsOpaqueKHRMask")]
    OpaqueKhrMask = 0x1,

    [NativeName("SpvRayFlagsNoOpaqueKHRMask")]
    NoOpaqueKhrMask = 0x2,

    [NativeName("SpvRayFlagsTerminateOnFirstHitKHRMask")]
    TerminateOnFirstHitKhrMask = 0x4,

    [NativeName("SpvRayFlagsSkipClosestHitShaderKHRMask")]
    SkipClosestHitShaderKhrMask = 0x8,

    [NativeName("SpvRayFlagsCullBackFacingTrianglesKHRMask")]
    CullBackFacingTrianglesKhrMask = 0x10,

    [NativeName("SpvRayFlagsCullFrontFacingTrianglesKHRMask")]
    CullFrontFacingTrianglesKhrMask = 0x20,

    [NativeName("SpvRayFlagsCullOpaqueKHRMask")]
    CullOpaqueKhrMask = 0x40,

    [NativeName("SpvRayFlagsCullNoOpaqueKHRMask")]
    CullNoOpaqueKhrMask = 0x80,

    [NativeName("SpvRayFlagsSkipBuiltinPrimitivesNVMask")]
    SkipBuiltinPrimitivesNVMask = 0x100,

    [NativeName("SpvRayFlagsSkipTrianglesKHRMask")]
    SkipTrianglesKhrMask = 0x100,

    [NativeName("SpvRayFlagsSkipAABBsKHRMask")]
    SkipAabBsKhrMask = 0x200,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateEXTMask")]
    ForceOpacityMicromap2StateExtMask = 0x400,
}
