// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_index_type")]
public enum CMslIndexType : uint
{
    [NativeName("SPVC_MSL_INDEX_TYPE_NONE")]
    None = 0,

    [NativeName("SPVC_MSL_INDEX_TYPE_UINT16")]
    Uint16 = 1,

    [NativeName("SPVC_MSL_INDEX_TYPE_UINT32")]
    Uint32 = 2,

    [NativeName("SPVC_MSL_INDEX_TYPE_MAX_INT")]
    MaxInt = 2147483647,
}
