// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_sampler_ycbcr_conversion")]
public partial struct MslSamplerYcbcrConversion
{
    [NativeName("planes")]
    public uint Planes;

    [NativeName("resolution")]
    public MslFormatResolution Resolution;

    [NativeName("chroma_filter")]
    public MslSamplerFilter ChromaFilter;

    [NativeName("x_chroma_offset")]
    public MslChromaLocation XChromaOffset;

    [NativeName("y_chroma_offset")]
    public MslChromaLocation YChromaOffset;

    [NativeName("swizzle")]
    public MslSamplerYcbcrConversionSwizzle Swizzle;

    [NativeName("ycbcr_model")]
    public MslSamplerYcbcrModelConversion YcbcrModel;

    [NativeName("ycbcr_range")]
    public MslSamplerYcbcrRange YcbcrRange;

    [NativeName("bpc")]
    public uint Bpc;
}
