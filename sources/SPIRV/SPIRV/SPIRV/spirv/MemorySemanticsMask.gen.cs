// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemorySemanticsMask_")]
[Flags]
public enum MemorySemanticsMask : uint
{
    [NativeName("SpvMemorySemanticsMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvMemorySemanticsAcquireMask")]
    AcquireMask = 0x2,

    [NativeName("SpvMemorySemanticsReleaseMask")]
    ReleaseMask = 0x4,

    [NativeName("SpvMemorySemanticsAcquireReleaseMask")]
    AcquireReleaseMask = 0x8,

    [NativeName("SpvMemorySemanticsSequentiallyConsistentMask")]
    SequentiallyConsistentMask = 0x10,

    [NativeName("SpvMemorySemanticsUniformMemoryMask")]
    UniformMemoryMask = 0x40,

    [NativeName("SpvMemorySemanticsSubgroupMemoryMask")]
    SubgroupMemoryMask = 0x80,

    [NativeName("SpvMemorySemanticsWorkgroupMemoryMask")]
    WorkgroupMemoryMask = 0x100,

    [NativeName("SpvMemorySemanticsCrossWorkgroupMemoryMask")]
    CrossWorkgroupMemoryMask = 0x200,

    [NativeName("SpvMemorySemanticsAtomicCounterMemoryMask")]
    AtomicCounterMemoryMask = 0x400,

    [NativeName("SpvMemorySemanticsImageMemoryMask")]
    ImageMemoryMask = 0x800,

    [NativeName("SpvMemorySemanticsOutputMemoryMask")]
    OutputMemoryMask = 0x1000,

    [NativeName("SpvMemorySemanticsOutputMemoryKHRMask")]
    OutputMemoryKhrMask = 0x1000,

    [NativeName("SpvMemorySemanticsMakeAvailableMask")]
    MakeAvailableMask = 0x2000,

    [NativeName("SpvMemorySemanticsMakeAvailableKHRMask")]
    MakeAvailableKhrMask = 0x2000,

    [NativeName("SpvMemorySemanticsMakeVisibleMask")]
    MakeVisibleMask = 0x4000,

    [NativeName("SpvMemorySemanticsMakeVisibleKHRMask")]
    MakeVisibleKhrMask = 0x4000,

    [NativeName("SpvMemorySemanticsVolatileMask")]
    VolatileMask = 0x8000,
}
