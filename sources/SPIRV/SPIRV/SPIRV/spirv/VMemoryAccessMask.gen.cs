// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemoryAccessMask_")]
public enum VMemoryAccessMask : uint
{
    [NativeName("SpvMemoryAccessMaskNone")]
    MaskNone = 0,

    [NativeName("SpvMemoryAccessVolatileMask")]
    VolatileMask = 1,

    [NativeName("SpvMemoryAccessAlignedMask")]
    AlignedMask = 2,

    [NativeName("SpvMemoryAccessNontemporalMask")]
    NontemporalMask = 4,

    [NativeName("SpvMemoryAccessMakePointerAvailableMask")]
    MakePointerAvailableMask = 8,

    [NativeName("SpvMemoryAccessMakePointerAvailableKHRMask")]
    MakePointerAvailableKhrMask = 8,

    [NativeName("SpvMemoryAccessMakePointerVisibleMask")]
    MakePointerVisibleMask = 16,

    [NativeName("SpvMemoryAccessMakePointerVisibleKHRMask")]
    MakePointerVisibleKhrMask = 16,

    [NativeName("SpvMemoryAccessNonPrivatePointerMask")]
    NonPrivatePointerMask = 32,

    [NativeName("SpvMemoryAccessNonPrivatePointerKHRMask")]
    NonPrivatePointerKhrMask = 32,

    [NativeName("SpvMemoryAccessAliasScopeINTELMaskMask")]
    AliasScopeIntelMaskMask = 65536,

    [NativeName("SpvMemoryAccessNoAliasINTELMaskMask")]
    NoAliasIntelMaskMask = 131072,
}
