// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvLoadCacheControl_")]
public enum VLoadCacheControl : uint
{
    [NativeName("SpvLoadCacheControlUncachedINTEL")]
    UncachedIntel = 0,

    [NativeName("SpvLoadCacheControlCachedINTEL")]
    CachedIntel = 1,

    [NativeName("SpvLoadCacheControlStreamingINTEL")]
    StreamingIntel = 2,

    [NativeName("SpvLoadCacheControlInvalidateAfterReadINTEL")]
    InvalidateAfterReadIntel = 3,

    [NativeName("SpvLoadCacheControlConstCachedINTEL")]
    ConstCachedIntel = 4,

    [NativeName("SpvLoadCacheControlMax")]
    Max = 2147483647,
}
