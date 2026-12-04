// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_hlsl_resource_binding")]
public partial struct CHlslResourceBinding
{
    [NativeName("stage")]
    public SpvExecutionModel_ Stage;

    [NativeName("desc_set")]
    public uint DescSet;

    [NativeName("binding")]
    public uint Binding;

    [NativeName("cbv")]
    public CHlslResourceBindingMapping Cbv;

    [NativeName("uav")]
    public CHlslResourceBindingMapping Uav;

    [NativeName("srv")]
    public CHlslResourceBindingMapping Srv;

    [NativeName("sampler")]
    public CHlslResourceBindingMapping Sampler;
}
