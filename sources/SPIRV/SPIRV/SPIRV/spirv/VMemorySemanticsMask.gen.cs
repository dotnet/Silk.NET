// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemorySemanticsMask_")]
public enum VMemorySemanticsMask : uint
{
    [NativeName("SpvMemorySemanticsMaskNone")]
    MaskNone = 0,

    [NativeName("SpvMemorySemanticsAcquireMask")]
    AcquireMask = 2,

    [NativeName("SpvMemorySemanticsReleaseMask")]
    ReleaseMask = 4,

    [NativeName("SpvMemorySemanticsAcquireReleaseMask")]
    AcquireReleaseMask = 8,

    [NativeName("SpvMemorySemanticsSequentiallyConsistentMask")]
    SequentiallyConsistentMask = 16,

    [NativeName("SpvMemorySemanticsUniformMemoryMask")]
    UniformMemoryMask = 64,

    [NativeName("SpvMemorySemanticsSubgroupMemoryMask")]
    SubgroupMemoryMask = 128,

    [NativeName("SpvMemorySemanticsWorkgroupMemoryMask")]
    WorkgroupMemoryMask = 256,

    [NativeName("SpvMemorySemanticsCrossWorkgroupMemoryMask")]
    CrossWorkgroupMemoryMask = 512,

    [NativeName("SpvMemorySemanticsAtomicCounterMemoryMask")]
    AtomicCounterMemoryMask = 1024,

    [NativeName("SpvMemorySemanticsImageMemoryMask")]
    ImageMemoryMask = 2048,

    [NativeName("SpvMemorySemanticsOutputMemoryMask")]
    OutputMemoryMask = 4096,

    [NativeName("SpvMemorySemanticsOutputMemoryKHRMask")]
    OutputMemoryKhrMask = 4096,

    [NativeName("SpvMemorySemanticsMakeAvailableMask")]
    MakeAvailableMask = 8192,

    [NativeName("SpvMemorySemanticsMakeAvailableKHRMask")]
    MakeAvailableKhrMask = 8192,

    [NativeName("SpvMemorySemanticsMakeVisibleMask")]
    MakeVisibleMask = 16384,

    [NativeName("SpvMemorySemanticsMakeVisibleKHRMask")]
    MakeVisibleKhrMask = 16384,

    [NativeName("SpvMemorySemanticsVolatileMask")]
    VolatileMask = 32768,
}
