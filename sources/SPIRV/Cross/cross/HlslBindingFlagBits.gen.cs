// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_hlsl_binding_flag_bits")]
[Flags]
public enum HlslBindingFlagBits : uint
{
    [NativeName("SPVC_HLSL_BINDING_AUTO_NONE_BIT")]
    NoneBit = 0x0,

    [NativeName("SPVC_HLSL_BINDING_AUTO_PUSH_CONSTANT_BIT")]
    PushConstantBit = 0x1,

    [NativeName("SPVC_HLSL_BINDING_AUTO_CBV_BIT")]
    CbvBit = 0x2,

    [NativeName("SPVC_HLSL_BINDING_AUTO_SRV_BIT")]
    SrvBit = 0x4,

    [NativeName("SPVC_HLSL_BINDING_AUTO_UAV_BIT")]
    UavBit = 0x8,

    [NativeName("SPVC_HLSL_BINDING_AUTO_SAMPLER_BIT")]
    SamplerBit = 0x10,

    [NativeName("SPVC_HLSL_BINDING_AUTO_ALL")]
    All = 0x7FFFFFFF,
}
