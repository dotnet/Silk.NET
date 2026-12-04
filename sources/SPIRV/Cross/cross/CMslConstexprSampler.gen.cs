// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_constexpr_sampler")]
public partial struct CMslConstexprSampler
{
    [NativeName("coord")]
    public CMslSamplerCoord Coord;

    [NativeName("min_filter")]
    public CMslSamplerFilter MinFilter;

    [NativeName("mag_filter")]
    public CMslSamplerFilter MagFilter;

    [NativeName("mip_filter")]
    public CMslSamplerMipFilter MipFilter;

    [NativeName("s_address")]
    public CMslSamplerAddress SAddress;

    [NativeName("t_address")]
    public CMslSamplerAddress TAddress;

    [NativeName("r_address")]
    public CMslSamplerAddress RAddress;

    [NativeName("compare_func")]
    public CMslSamplerCompareFunc CompareFunc;

    [NativeName("border_color")]
    public CMslSamplerBorderColor BorderColor;

    [NativeName("lod_clamp_min")]
    public float LodClampMin;

    [NativeName("lod_clamp_max")]
    public float LodClampMax;

    [NativeName("max_anisotropy")]
    public int MaxAnisotropy;

    [NativeName("compare_enable")]
    public byte CompareEnable;

    [NativeName("lod_clamp_enable")]
    public byte LodClampEnable;

    [NativeName("anisotropy_enable")]
    public byte AnisotropyEnable;
}
