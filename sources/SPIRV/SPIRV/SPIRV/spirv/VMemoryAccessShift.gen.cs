// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemoryAccessShift_")]
public enum VMemoryAccessShift : uint
{
    [NativeName("SpvMemoryAccessVolatileShift")]
    VolatileShift = 0,

    [NativeName("SpvMemoryAccessAlignedShift")]
    AlignedShift = 1,

    [NativeName("SpvMemoryAccessNontemporalShift")]
    NontemporalShift = 2,

    [NativeName("SpvMemoryAccessMakePointerAvailableShift")]
    MakePointerAvailableShift = 3,

    [NativeName("SpvMemoryAccessMakePointerAvailableKHRShift")]
    MakePointerAvailableKhrShift = 3,

    [NativeName("SpvMemoryAccessMakePointerVisibleShift")]
    MakePointerVisibleShift = 4,

    [NativeName("SpvMemoryAccessMakePointerVisibleKHRShift")]
    MakePointerVisibleKhrShift = 4,

    [NativeName("SpvMemoryAccessNonPrivatePointerShift")]
    NonPrivatePointerShift = 5,

    [NativeName("SpvMemoryAccessNonPrivatePointerKHRShift")]
    NonPrivatePointerKhrShift = 5,

    [NativeName("SpvMemoryAccessAliasScopeINTELMaskShift")]
    AliasScopeIntelMaskShift = 16,

    [NativeName("SpvMemoryAccessNoAliasINTELMaskShift")]
    NoAliasIntelMaskShift = 17,

    [NativeName("SpvMemoryAccessMax")]
    Max = 2147483647,
}
