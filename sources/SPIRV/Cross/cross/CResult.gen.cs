// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_result")]
public enum CResult
{
    [NativeName("SPVC_ERROR_INVALID_ARGUMENT")]
    ErrorInvalidArgument = -4,

    [NativeName("SPVC_ERROR_OUT_OF_MEMORY")]
    ErrorOutOfMemory = -3,

    [NativeName("SPVC_ERROR_UNSUPPORTED_SPIRV")]
    ErrorUnsupportedSpirv = -2,

    [NativeName("SPVC_ERROR_INVALID_SPIRV")]
    ErrorInvalidSpirv = -1,

    [NativeName("SPVC_SUCCESS")]
    Success = 0,

    [NativeName("SPVC_ERROR_INT_MAX")]
    ErrorIntMax = 2147483647,
}
