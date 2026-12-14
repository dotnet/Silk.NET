// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemorySemanticsMask_")]
[Flags]
public enum MemorySemanticsMask
{
    [NativeName("SpvMemorySemanticsMaskNone")]
    None = 0x0,

    [NativeName("SpvMemorySemanticsAcquireMask")]
    Acquire = 0x2,

    [NativeName("SpvMemorySemanticsReleaseMask")]
    Release = 0x4,

    [NativeName("SpvMemorySemanticsAcquireReleaseMask")]
    AcquireRelease = 0x8,

    [NativeName("SpvMemorySemanticsSequentiallyConsistentMask")]
    SequentiallyConsistent = 0x10,

    [NativeName("SpvMemorySemanticsUniformMemoryMask")]
    UniformMemory = 0x40,

    [NativeName("SpvMemorySemanticsSubgroupMemoryMask")]
    SubgroupMemory = 0x80,

    [NativeName("SpvMemorySemanticsWorkgroupMemoryMask")]
    WorkgroupMemory = 0x100,

    [NativeName("SpvMemorySemanticsCrossWorkgroupMemoryMask")]
    CrossWorkgroupMemory = 0x200,

    [NativeName("SpvMemorySemanticsAtomicCounterMemoryMask")]
    AtomicCounterMemory = 0x400,

    [NativeName("SpvMemorySemanticsImageMemoryMask")]
    ImageMemory = 0x800,

    [NativeName("SpvMemorySemanticsOutputMemoryMask")]
    OutputMemory = 0x1000,

    [NativeName("SpvMemorySemanticsOutputMemoryKHRMask")]
    OutputMemoryKHR = 0x1000,

    [NativeName("SpvMemorySemanticsMakeAvailableMask")]
    MakeAvailable = 0x2000,

    [NativeName("SpvMemorySemanticsMakeAvailableKHRMask")]
    MakeAvailableKHR = 0x2000,

    [NativeName("SpvMemorySemanticsMakeVisibleMask")]
    MakeVisible = 0x4000,

    [NativeName("SpvMemorySemanticsMakeVisibleKHRMask")]
    MakeVisibleKHR = 0x4000,

    [NativeName("SpvMemorySemanticsVolatileMask")]
    Volatile = 0x8000,
}
