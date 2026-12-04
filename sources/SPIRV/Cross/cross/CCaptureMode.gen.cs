// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_capture_mode")]
public enum CCaptureMode : uint
{
    [NativeName("SPVC_CAPTURE_MODE_COPY")]
    Copy = 0,

    [NativeName("SPVC_CAPTURE_MODE_TAKE_OWNERSHIP")]
    TakeOwnership = 1,

    [NativeName("SPVC_CAPTURE_MODE_INT_MAX")]
    IntMax = 2147483647,
}
