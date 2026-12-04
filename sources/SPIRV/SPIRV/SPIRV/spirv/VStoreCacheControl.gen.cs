// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvStoreCacheControl_")]
public enum VStoreCacheControl : uint
{
    [NativeName("SpvStoreCacheControlUncachedINTEL")]
    UncachedIntel = 0,

    [NativeName("SpvStoreCacheControlWriteThroughINTEL")]
    WriteThroughIntel = 1,

    [NativeName("SpvStoreCacheControlWriteBackINTEL")]
    WriteBackIntel = 2,

    [NativeName("SpvStoreCacheControlStreamingINTEL")]
    StreamingIntel = 3,

    [NativeName("SpvStoreCacheControlMax")]
    Max = 2147483647,
}
