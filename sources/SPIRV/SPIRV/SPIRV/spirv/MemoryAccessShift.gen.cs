// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemoryAccessShift_")]
[Flags]
public enum MemoryAccessShift
{
    [NativeName("SpvMemoryAccessVolatileShift")]
    Volatile = 0x0,

    [NativeName("SpvMemoryAccessAlignedShift")]
    Aligned = 0x1,

    [NativeName("SpvMemoryAccessNontemporalShift")]
    Nontemporal = 0x2,

    [NativeName("SpvMemoryAccessMakePointerAvailableShift")]
    MakePointerAvailable = 0x3,

    [NativeName("SpvMemoryAccessMakePointerAvailableKHRShift")]
    MakePointerAvailableKHR = 0x3,

    [NativeName("SpvMemoryAccessMakePointerVisibleShift")]
    MakePointerVisible = 0x4,

    [NativeName("SpvMemoryAccessMakePointerVisibleKHRShift")]
    MakePointerVisibleKHR = 0x4,

    [NativeName("SpvMemoryAccessNonPrivatePointerShift")]
    NonPrivatePointer = 0x5,

    [NativeName("SpvMemoryAccessNonPrivatePointerKHRShift")]
    NonPrivatePointerKHR = 0x5,

    [NativeName("SpvMemoryAccessAliasScopeINTELMaskShift")]
    AliasScopeIntelMask = 0x10,

    [NativeName("SpvMemoryAccessNoAliasINTELMaskShift")]
    NoAliasIntelMask = 0x11,
}
