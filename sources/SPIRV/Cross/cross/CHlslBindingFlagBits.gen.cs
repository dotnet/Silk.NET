// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_hlsl_binding_flag_bits")]
public enum CHlslBindingFlagBits : uint
{
    [NativeName("SPVC_HLSL_BINDING_AUTO_NONE_BIT")]
    NoneBit = 0,

    [NativeName("SPVC_HLSL_BINDING_AUTO_PUSH_CONSTANT_BIT")]
    PushConstantBit = 1,

    [NativeName("SPVC_HLSL_BINDING_AUTO_CBV_BIT")]
    CbvBit = 2,

    [NativeName("SPVC_HLSL_BINDING_AUTO_SRV_BIT")]
    SrvBit = 4,

    [NativeName("SPVC_HLSL_BINDING_AUTO_UAV_BIT")]
    UavBit = 8,

    [NativeName("SPVC_HLSL_BINDING_AUTO_SAMPLER_BIT")]
    SamplerBit = 16,

    [NativeName("SPVC_HLSL_BINDING_AUTO_ALL")]
    All = 2147483647,
}
