// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemoryAccessShift_")]
[Flags]
public enum MemoryAccessShift : uint
{
    [NativeName("SpvMemoryAccessVolatileShift")]
    VolatileShift = 0x0,

    [NativeName("SpvMemoryAccessAlignedShift")]
    AlignedShift = 0x1,

    [NativeName("SpvMemoryAccessNontemporalShift")]
    NontemporalShift = 0x2,

    [NativeName("SpvMemoryAccessMakePointerAvailableShift")]
    MakePointerAvailableShift = 0x3,

    [NativeName("SpvMemoryAccessMakePointerAvailableKHRShift")]
    MakePointerAvailableKhrShift = 0x3,

    [NativeName("SpvMemoryAccessMakePointerVisibleShift")]
    MakePointerVisibleShift = 0x4,

    [NativeName("SpvMemoryAccessMakePointerVisibleKHRShift")]
    MakePointerVisibleKhrShift = 0x4,

    [NativeName("SpvMemoryAccessNonPrivatePointerShift")]
    NonPrivatePointerShift = 0x5,

    [NativeName("SpvMemoryAccessNonPrivatePointerKHRShift")]
    NonPrivatePointerKhrShift = 0x5,

    [NativeName("SpvMemoryAccessAliasScopeINTELMaskShift")]
    AliasScopeIntelMaskShift = 0x10,

    [NativeName("SpvMemoryAccessNoAliasINTELMaskShift")]
    NoAliasIntelMaskShift = 0x11,

    [NativeName("SpvMemoryAccessMax")]
    Max = 0x7FFFFFFF,
}
