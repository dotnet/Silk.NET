// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_builtin_resource_type")]
public enum CBuiltinResourceType : uint
{
    [NativeName("SPVC_BUILTIN_RESOURCE_TYPE_UNKNOWN")]
    Unknown = 0,

    [NativeName("SPVC_BUILTIN_RESOURCE_TYPE_STAGE_INPUT")]
    StageInput = 1,

    [NativeName("SPVC_BUILTIN_RESOURCE_TYPE_STAGE_OUTPUT")]
    StageOutput = 2,

    [NativeName("SPVC_BUILTIN_RESOURCE_TYPE_INT_MAX")]
    IntMax = 2147483647,
}
