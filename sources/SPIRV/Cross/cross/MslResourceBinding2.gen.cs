// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_resource_binding_2")]
public partial struct MslResourceBinding2
{
    [NativeName("stage")]
    public Silk.NET.SPIRV.ExecutionMode Stage;

    [NativeName("desc_set")]
    public uint DescSet;

    [NativeName("binding")]
    public uint Binding;

    [NativeName("count")]
    public uint Count;

    [NativeName("msl_buffer")]
    public uint MslBuffer;

    [NativeName("msl_texture")]
    public uint MslTexture;

    [NativeName("msl_sampler")]
    public uint MslSampler;
}
