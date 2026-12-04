// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvKernelEnqueueFlags_")]
public enum VKernelEnqueueFlags : uint
{
    [NativeName("SpvKernelEnqueueFlagsNoWait")]
    NoWait = 0,

    [NativeName("SpvKernelEnqueueFlagsWaitKernel")]
    WaitKernel = 1,

    [NativeName("SpvKernelEnqueueFlagsWaitWorkGroup")]
    WaitWorkGroup = 2,

    [NativeName("SpvKernelEnqueueFlagsMax")]
    Max = 2147483647,
}
