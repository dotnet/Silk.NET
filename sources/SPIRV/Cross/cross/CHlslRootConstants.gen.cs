// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_hlsl_root_constants")]
public partial struct CHlslRootConstants
{
    [NativeName("start")]
    public uint Start;

    [NativeName("end")]
    public uint End;

    [NativeName("binding")]
    public uint Binding;

    [NativeName("space")]
    public uint Space;
}
