// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemorySemanticsShift_")]
public enum MemorySemanticsShift
{
    [NativeName("SpvMemorySemanticsAcquireShift")]
    Acquire = 1,

    [NativeName("SpvMemorySemanticsReleaseShift")]
    Release = 2,

    [NativeName("SpvMemorySemanticsAcquireReleaseShift")]
    AcquireRelease = 3,

    [NativeName("SpvMemorySemanticsSequentiallyConsistentShift")]
    SequentiallyConsistent = 4,

    [NativeName("SpvMemorySemanticsUniformMemoryShift")]
    UniformMemory = 6,

    [NativeName("SpvMemorySemanticsSubgroupMemoryShift")]
    SubgroupMemory = 7,

    [NativeName("SpvMemorySemanticsWorkgroupMemoryShift")]
    WorkgroupMemory = 8,

    [NativeName("SpvMemorySemanticsCrossWorkgroupMemoryShift")]
    CrossWorkgroupMemory = 9,

    [NativeName("SpvMemorySemanticsAtomicCounterMemoryShift")]
    AtomicCounterMemory = 10,

    [NativeName("SpvMemorySemanticsImageMemoryShift")]
    ImageMemory = 11,

    [NativeName("SpvMemorySemanticsOutputMemoryShift")]
    OutputMemory = 12,

    [NativeName("SpvMemorySemanticsOutputMemoryKHRShift")]
    OutputMemoryKHR = 12,

    [NativeName("SpvMemorySemanticsMakeAvailableShift")]
    MakeAvailable = 13,

    [NativeName("SpvMemorySemanticsMakeAvailableKHRShift")]
    MakeAvailableKHR = 13,

    [NativeName("SpvMemorySemanticsMakeVisibleShift")]
    MakeVisible = 14,

    [NativeName("SpvMemorySemanticsMakeVisibleKHRShift")]
    MakeVisibleKHR = 14,

    [NativeName("SpvMemorySemanticsVolatileShift")]
    Volatile = 15,
}
