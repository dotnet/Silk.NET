// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemoryAccessMask_")]
[Flags]
public enum MemoryAccessMask : uint
{
    [NativeName("SpvMemoryAccessMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvMemoryAccessVolatileMask")]
    VolatileMask = 0x1,

    [NativeName("SpvMemoryAccessAlignedMask")]
    AlignedMask = 0x2,

    [NativeName("SpvMemoryAccessNontemporalMask")]
    NontemporalMask = 0x4,

    [NativeName("SpvMemoryAccessMakePointerAvailableMask")]
    MakePointerAvailableMask = 0x8,

    [NativeName("SpvMemoryAccessMakePointerAvailableKHRMask")]
    MakePointerAvailableKhrMask = 0x8,

    [NativeName("SpvMemoryAccessMakePointerVisibleMask")]
    MakePointerVisibleMask = 0x10,

    [NativeName("SpvMemoryAccessMakePointerVisibleKHRMask")]
    MakePointerVisibleKhrMask = 0x10,

    [NativeName("SpvMemoryAccessNonPrivatePointerMask")]
    NonPrivatePointerMask = 0x20,

    [NativeName("SpvMemoryAccessNonPrivatePointerKHRMask")]
    NonPrivatePointerKhrMask = 0x20,

    [NativeName("SpvMemoryAccessAliasScopeINTELMaskMask")]
    AliasScopeIntelMaskMask = 0x10000,

    [NativeName("SpvMemoryAccessNoAliasINTELMaskMask")]
    NoAliasIntelMaskMask = 0x20000,
}
