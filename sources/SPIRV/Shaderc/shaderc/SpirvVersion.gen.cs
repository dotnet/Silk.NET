// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_spirv_version")]
public enum SpirvVersion : uint
{
    [NativeName("shaderc_spirv_version_1_0")]
    X1x0 = 65536,

    [NativeName("shaderc_spirv_version_1_1")]
    X1x1 = 65792,

    [NativeName("shaderc_spirv_version_1_2")]
    X1x2 = 66048,

    [NativeName("shaderc_spirv_version_1_3")]
    X1x3 = 66304,

    [NativeName("shaderc_spirv_version_1_4")]
    X1x4 = 66560,

    [NativeName("shaderc_spirv_version_1_5")]
    X1x5 = 66816,

    [NativeName("shaderc_spirv_version_1_6")]
    X1x6 = 67072,
}
