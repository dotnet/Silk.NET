// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemoryAccessMask_")]
[Flags]
public enum MemoryAccessMask
{
    [NativeName("SpvMemoryAccessMaskNone")]
    None = 0x0,

    [NativeName("SpvMemoryAccessVolatileMask")]
    Volatile = 0x1,

    [NativeName("SpvMemoryAccessAlignedMask")]
    Aligned = 0x2,

    [NativeName("SpvMemoryAccessNontemporalMask")]
    Nontemporal = 0x4,

    [NativeName("SpvMemoryAccessMakePointerAvailableMask")]
    MakePointerAvailable = 0x8,

    [NativeName("SpvMemoryAccessMakePointerAvailableKHRMask")]
    MakePointerAvailableKHR = 0x8,

    [NativeName("SpvMemoryAccessMakePointerVisibleMask")]
    MakePointerVisible = 0x10,

    [NativeName("SpvMemoryAccessMakePointerVisibleKHRMask")]
    MakePointerVisibleKHR = 0x10,

    [NativeName("SpvMemoryAccessNonPrivatePointerMask")]
    NonPrivatePointer = 0x20,

    [NativeName("SpvMemoryAccessNonPrivatePointerKHRMask")]
    NonPrivatePointerKHR = 0x20,

    [NativeName("SpvMemoryAccessAliasScopeINTELMaskMask")]
    AliasScopeINTEL = 0x10000,

    [NativeName("SpvMemoryAccessNoAliasINTELMaskMask")]
    NoAliasINTEL = 0x20000,
}
