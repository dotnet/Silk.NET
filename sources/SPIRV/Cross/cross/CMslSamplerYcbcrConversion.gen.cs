// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_sampler_ycbcr_conversion")]
public partial struct CMslSamplerYcbcrConversion
{
    [NativeName("planes")]
    public uint Planes;

    [NativeName("resolution")]
    public CMslFormatResolution Resolution;

    [NativeName("chroma_filter")]
    public CMslSamplerFilter ChromaFilter;

    [NativeName("x_chroma_offset")]
    public CMslChromaLocation XChromaOffset;

    [NativeName("y_chroma_offset")]
    public CMslChromaLocation YChromaOffset;

    [NativeName("swizzle")]
    public CMslSamplerYcbcrConversionSwizzle Swizzle;

    [NativeName("ycbcr_model")]
    public CMslSamplerYcbcrModelConversion YcbcrModel;

    [NativeName("ycbcr_range")]
    public CMslSamplerYcbcrRange YcbcrRange;

    [NativeName("bpc")]
    public uint Bpc;
}
