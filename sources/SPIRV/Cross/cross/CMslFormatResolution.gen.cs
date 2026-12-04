// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_format_resolution")]
public enum CMslFormatResolution : uint
{
    [NativeName("SPVC_MSL_FORMAT_RESOLUTION_444")]
    Resolution444 = 0,

    [NativeName("SPVC_MSL_FORMAT_RESOLUTION_422")]
    Resolution422 = 1,

    [NativeName("SPVC_MSL_FORMAT_RESOLUTION_420")]
    Resolution420 = 2,

    [NativeName("SPVC_MSL_FORMAT_RESOLUTION_INT_MAX")]
    ResolutionIntMax = 2147483647,
}
