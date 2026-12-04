// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectShaderStageFlagBits")]
[Flags]
public enum ShaderStageFlagBits : uint
{
    None = 0x0,

    [NativeName("SPV_REFLECT_SHADER_STAGE_VERTEX_BIT")]
    VertexBit = 0x1,

    [NativeName("SPV_REFLECT_SHADER_STAGE_TESSELLATION_CONTROL_BIT")]
    TessellationControlBit = 0x2,

    [NativeName("SPV_REFLECT_SHADER_STAGE_TESSELLATION_EVALUATION_BIT")]
    TessellationEvaluationBit = 0x4,

    [NativeName("SPV_REFLECT_SHADER_STAGE_GEOMETRY_BIT")]
    GeometryBit = 0x8,

    [NativeName("SPV_REFLECT_SHADER_STAGE_FRAGMENT_BIT")]
    FragmentBit = 0x10,

    [NativeName("SPV_REFLECT_SHADER_STAGE_COMPUTE_BIT")]
    ComputeBit = 0x20,

    [NativeName("SPV_REFLECT_SHADER_STAGE_TASK_BIT_NV")]
    TaskBitNv = 0x40,

    [NativeName("SPV_REFLECT_SHADER_STAGE_TASK_BIT_EXT")]
    TaskBitExt = TaskBitNv,

    [NativeName("SPV_REFLECT_SHADER_STAGE_MESH_BIT_NV")]
    MeshBitNv = 0x80,

    [NativeName("SPV_REFLECT_SHADER_STAGE_MESH_BIT_EXT")]
    MeshBitExt = MeshBitNv,

    [NativeName("SPV_REFLECT_SHADER_STAGE_RAYGEN_BIT_KHR")]
    RaygenBitKhr = 0x100,

    [NativeName("SPV_REFLECT_SHADER_STAGE_ANY_HIT_BIT_KHR")]
    AnyHitBitKhr = 0x200,

    [NativeName("SPV_REFLECT_SHADER_STAGE_CLOSEST_HIT_BIT_KHR")]
    ClosestHitBitKhr = 0x400,

    [NativeName("SPV_REFLECT_SHADER_STAGE_MISS_BIT_KHR")]
    MissBitKhr = 0x800,

    [NativeName("SPV_REFLECT_SHADER_STAGE_INTERSECTION_BIT_KHR")]
    IntersectionBitKhr = 0x1000,

    [NativeName("SPV_REFLECT_SHADER_STAGE_CALLABLE_BIT_KHR")]
    CallableBitKhr = 0x2000,
}
