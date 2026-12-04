// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_backend")]
public enum CBackend : uint
{
    [NativeName("SPVC_BACKEND_NONE")]
    None = 0,

    [NativeName("SPVC_BACKEND_GLSL")]
    Glsl = 1,

    [NativeName("SPVC_BACKEND_HLSL")]
    Hlsl = 2,

    [NativeName("SPVC_BACKEND_MSL")]
    Msl = 3,

    [NativeName("SPVC_BACKEND_CPP")]
    Cpp = 4,

    [NativeName("SPVC_BACKEND_JSON")]
    Json = 5,

    [NativeName("SPVC_BACKEND_INT_MAX")]
    IntMax = 2147483647,
}
