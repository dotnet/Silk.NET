// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_resource_type")]
public enum CResourceType : uint
{
    [NativeName("SPVC_RESOURCE_TYPE_UNKNOWN")]
    Unknown = 0,

    [NativeName("SPVC_RESOURCE_TYPE_UNIFORM_BUFFER")]
    UniformBuffer = 1,

    [NativeName("SPVC_RESOURCE_TYPE_STORAGE_BUFFER")]
    StorageBuffer = 2,

    [NativeName("SPVC_RESOURCE_TYPE_STAGE_INPUT")]
    StageInput = 3,

    [NativeName("SPVC_RESOURCE_TYPE_STAGE_OUTPUT")]
    StageOutput = 4,

    [NativeName("SPVC_RESOURCE_TYPE_SUBPASS_INPUT")]
    SubpassInput = 5,

    [NativeName("SPVC_RESOURCE_TYPE_STORAGE_IMAGE")]
    StorageImage = 6,

    [NativeName("SPVC_RESOURCE_TYPE_SAMPLED_IMAGE")]
    SampledImage = 7,

    [NativeName("SPVC_RESOURCE_TYPE_ATOMIC_COUNTER")]
    AtomicCounter = 8,

    [NativeName("SPVC_RESOURCE_TYPE_PUSH_CONSTANT")]
    PushConstant = 9,

    [NativeName("SPVC_RESOURCE_TYPE_SEPARATE_IMAGE")]
    SeparateImage = 10,

    [NativeName("SPVC_RESOURCE_TYPE_SEPARATE_SAMPLERS")]
    SeparateSamplers = 11,

    [NativeName("SPVC_RESOURCE_TYPE_ACCELERATION_STRUCTURE")]
    AccelerationStructure = 12,

    [NativeName("SPVC_RESOURCE_TYPE_RAY_QUERY")]
    RayQuery = 13,

    [NativeName("SPVC_RESOURCE_TYPE_SHADER_RECORD_BUFFER")]
    ShaderRecordBuffer = 14,

    [NativeName("SPVC_RESOURCE_TYPE_GL_PLAIN_UNIFORM")]
    GlPlainUniform = 15,

    [NativeName("SPVC_RESOURCE_TYPE_TENSOR")]
    Tensor = 16,

    [NativeName("SPVC_RESOURCE_TYPE_INT_MAX")]
    IntMax = 2147483647,
}
