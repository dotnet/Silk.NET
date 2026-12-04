// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvMemorySemanticsShift_")]
public enum VMemorySemanticsShift : uint
{
    [NativeName("SpvMemorySemanticsAcquireShift")]
    AcquireShift = 1,

    [NativeName("SpvMemorySemanticsReleaseShift")]
    ReleaseShift = 2,

    [NativeName("SpvMemorySemanticsAcquireReleaseShift")]
    AcquireReleaseShift = 3,

    [NativeName("SpvMemorySemanticsSequentiallyConsistentShift")]
    SequentiallyConsistentShift = 4,

    [NativeName("SpvMemorySemanticsUniformMemoryShift")]
    UniformMemoryShift = 6,

    [NativeName("SpvMemorySemanticsSubgroupMemoryShift")]
    SubgroupMemoryShift = 7,

    [NativeName("SpvMemorySemanticsWorkgroupMemoryShift")]
    WorkgroupMemoryShift = 8,

    [NativeName("SpvMemorySemanticsCrossWorkgroupMemoryShift")]
    CrossWorkgroupMemoryShift = 9,

    [NativeName("SpvMemorySemanticsAtomicCounterMemoryShift")]
    AtomicCounterMemoryShift = 10,

    [NativeName("SpvMemorySemanticsImageMemoryShift")]
    ImageMemoryShift = 11,

    [NativeName("SpvMemorySemanticsOutputMemoryShift")]
    OutputMemoryShift = 12,

    [NativeName("SpvMemorySemanticsOutputMemoryKHRShift")]
    OutputMemoryKhrShift = 12,

    [NativeName("SpvMemorySemanticsMakeAvailableShift")]
    MakeAvailableShift = 13,

    [NativeName("SpvMemorySemanticsMakeAvailableKHRShift")]
    MakeAvailableKhrShift = 13,

    [NativeName("SpvMemorySemanticsMakeVisibleShift")]
    MakeVisibleShift = 14,

    [NativeName("SpvMemorySemanticsMakeVisibleKHRShift")]
    MakeVisibleKhrShift = 14,

    [NativeName("SpvMemorySemanticsVolatileShift")]
    VolatileShift = 15,

    [NativeName("SpvMemorySemanticsMax")]
    Max = 2147483647,
}
