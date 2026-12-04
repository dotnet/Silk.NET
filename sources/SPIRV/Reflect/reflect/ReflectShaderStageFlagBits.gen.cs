// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectShaderStageFlagBits")]
public enum ReflectShaderStageFlagBits : uint
{
    [NativeName("SPV_REFLECT_SHADER_STAGE_VERTEX_BIT")]
    VertexBit = 1,

    [NativeName("SPV_REFLECT_SHADER_STAGE_TESSELLATION_CONTROL_BIT")]
    TessellationControlBit = 2,

    [NativeName("SPV_REFLECT_SHADER_STAGE_TESSELLATION_EVALUATION_BIT")]
    TessellationEvaluationBit = 4,

    [NativeName("SPV_REFLECT_SHADER_STAGE_GEOMETRY_BIT")]
    GeometryBit = 8,

    [NativeName("SPV_REFLECT_SHADER_STAGE_FRAGMENT_BIT")]
    FragmentBit = 16,

    [NativeName("SPV_REFLECT_SHADER_STAGE_COMPUTE_BIT")]
    ComputeBit = 32,

    [NativeName("SPV_REFLECT_SHADER_STAGE_TASK_BIT_NV")]
    TaskBitNv = 64,

    [NativeName("SPV_REFLECT_SHADER_STAGE_TASK_BIT_EXT")]
    TaskBitExt = TaskBitNv,

    [NativeName("SPV_REFLECT_SHADER_STAGE_MESH_BIT_NV")]
    MeshBitNv = 128,

    [NativeName("SPV_REFLECT_SHADER_STAGE_MESH_BIT_EXT")]
    MeshBitExt = MeshBitNv,

    [NativeName("SPV_REFLECT_SHADER_STAGE_RAYGEN_BIT_KHR")]
    RaygenBitKhr = 256,

    [NativeName("SPV_REFLECT_SHADER_STAGE_ANY_HIT_BIT_KHR")]
    AnyHitBitKhr = 512,

    [NativeName("SPV_REFLECT_SHADER_STAGE_CLOSEST_HIT_BIT_KHR")]
    ClosestHitBitKhr = 1024,

    [NativeName("SPV_REFLECT_SHADER_STAGE_MISS_BIT_KHR")]
    MissBitKhr = 2048,

    [NativeName("SPV_REFLECT_SHADER_STAGE_INTERSECTION_BIT_KHR")]
    IntersectionBitKhr = 4096,

    [NativeName("SPV_REFLECT_SHADER_STAGE_CALLABLE_BIT_KHR")]
    CallableBitKhr = 8192,
}
