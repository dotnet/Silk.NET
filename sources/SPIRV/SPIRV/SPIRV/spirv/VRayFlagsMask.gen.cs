// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvRayFlagsMask_")]
public enum VRayFlagsMask : uint
{
    [NativeName("SpvRayFlagsMaskNone")]
    MaskNone = 0,

    [NativeName("SpvRayFlagsOpaqueKHRMask")]
    OpaqueKhrMask = 1,

    [NativeName("SpvRayFlagsNoOpaqueKHRMask")]
    NoOpaqueKhrMask = 2,

    [NativeName("SpvRayFlagsTerminateOnFirstHitKHRMask")]
    TerminateOnFirstHitKhrMask = 4,

    [NativeName("SpvRayFlagsSkipClosestHitShaderKHRMask")]
    SkipClosestHitShaderKhrMask = 8,

    [NativeName("SpvRayFlagsCullBackFacingTrianglesKHRMask")]
    CullBackFacingTrianglesKhrMask = 16,

    [NativeName("SpvRayFlagsCullFrontFacingTrianglesKHRMask")]
    CullFrontFacingTrianglesKhrMask = 32,

    [NativeName("SpvRayFlagsCullOpaqueKHRMask")]
    CullOpaqueKhrMask = 64,

    [NativeName("SpvRayFlagsCullNoOpaqueKHRMask")]
    CullNoOpaqueKhrMask = 128,

    [NativeName("SpvRayFlagsSkipBuiltinPrimitivesNVMask")]
    SkipBuiltinPrimitivesNVMask = 256,

    [NativeName("SpvRayFlagsSkipTrianglesKHRMask")]
    SkipTrianglesKhrMask = 256,

    [NativeName("SpvRayFlagsSkipAABBsKHRMask")]
    SkipAabBsKhrMask = 512,

    [NativeName("SpvRayFlagsForceOpacityMicromap2StateEXTMask")]
    ForceOpacityMicromap2StateExtMask = 1024,
}
