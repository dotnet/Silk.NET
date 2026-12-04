// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_vertex_attribute")]
public partial struct MslVertexAttribute
{
    [NativeName("location")]
    public uint Location;

    [NativeName("msl_buffer")]
    public uint MslBuffer;

    [NativeName("msl_offset")]
    public uint MslOffset;

    [NativeName("msl_stride")]
    public uint MslStride;

    [NativeName("per_instance")]
    public byte PerInstance;

    [NativeName("format")]
    public MslShaderVariableFormat Format;

    [NativeName("builtin")]
    public Silk.NET.SPIRV.BuiltIn Builtin;
}
