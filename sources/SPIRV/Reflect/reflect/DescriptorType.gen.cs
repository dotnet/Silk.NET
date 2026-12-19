// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectDescriptorType")]
public enum DescriptorType
{
    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_SAMPLER")]
    Sampler = 0,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_COMBINED_IMAGE_SAMPLER")]
    CombinedImageSampler = 1,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_SAMPLED_IMAGE")]
    SampledImage = 2,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_STORAGE_IMAGE")]
    StorageImage = 3,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_UNIFORM_TEXEL_BUFFER")]
    UniformTexelBuffer = 4,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_STORAGE_TEXEL_BUFFER")]
    StorageTexelBuffer = 5,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_UNIFORM_BUFFER")]
    UniformBuffer = 6,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_STORAGE_BUFFER")]
    StorageBuffer = 7,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_UNIFORM_BUFFER_DYNAMIC")]
    UniformBufferDynamic = 8,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_STORAGE_BUFFER_DYNAMIC")]
    StorageBufferDynamic = 9,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_INPUT_ATTACHMENT")]
    InputAttachment = 10,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_ACCELERATION_STRUCTURE_KHR")]
    AccelerationStructureKHR = 1000150000,

    [NativeName("SPV_REFLECT_DESCRIPTOR_TYPE_TENSOR_ARM")]
    TensorARM = 1000460000,
}
