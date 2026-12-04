// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvLoopControlMask_")]
public enum VLoopControlMask : uint
{
    [NativeName("SpvLoopControlMaskNone")]
    MaskNone = 0,

    [NativeName("SpvLoopControlUnrollMask")]
    UnrollMask = 1,

    [NativeName("SpvLoopControlDontUnrollMask")]
    DontUnrollMask = 2,

    [NativeName("SpvLoopControlDependencyInfiniteMask")]
    DependencyInfiniteMask = 4,

    [NativeName("SpvLoopControlDependencyLengthMask")]
    DependencyLengthMask = 8,

    [NativeName("SpvLoopControlMinIterationsMask")]
    MinIterationsMask = 16,

    [NativeName("SpvLoopControlMaxIterationsMask")]
    MaxIterationsMask = 32,

    [NativeName("SpvLoopControlIterationMultipleMask")]
    IterationMultipleMask = 64,

    [NativeName("SpvLoopControlPeelCountMask")]
    PeelCountMask = 128,

    [NativeName("SpvLoopControlPartialCountMask")]
    PartialCountMask = 256,

    [NativeName("SpvLoopControlInitiationIntervalALTERAMask")]
    InitiationIntervalAlteraMask = 65536,

    [NativeName("SpvLoopControlInitiationIntervalINTELMask")]
    InitiationIntervalIntelMask = 65536,

    [NativeName("SpvLoopControlMaxConcurrencyALTERAMask")]
    MaxConcurrencyAlteraMask = 131072,

    [NativeName("SpvLoopControlMaxConcurrencyINTELMask")]
    MaxConcurrencyIntelMask = 131072,

    [NativeName("SpvLoopControlDependencyArrayALTERAMask")]
    DependencyArrayAlteraMask = 262144,

    [NativeName("SpvLoopControlDependencyArrayINTELMask")]
    DependencyArrayIntelMask = 262144,

    [NativeName("SpvLoopControlPipelineEnableALTERAMask")]
    PipelineEnableAlteraMask = 524288,

    [NativeName("SpvLoopControlPipelineEnableINTELMask")]
    PipelineEnableIntelMask = 524288,

    [NativeName("SpvLoopControlLoopCoalesceALTERAMask")]
    LoopCoalesceAlteraMask = 1048576,

    [NativeName("SpvLoopControlLoopCoalesceINTELMask")]
    LoopCoalesceIntelMask = 1048576,

    [NativeName("SpvLoopControlMaxInterleavingALTERAMask")]
    MaxInterleavingAlteraMask = 2097152,

    [NativeName("SpvLoopControlMaxInterleavingINTELMask")]
    MaxInterleavingIntelMask = 2097152,

    [NativeName("SpvLoopControlSpeculatedIterationsALTERAMask")]
    SpeculatedIterationsAlteraMask = 4194304,

    [NativeName("SpvLoopControlSpeculatedIterationsINTELMask")]
    SpeculatedIterationsIntelMask = 4194304,

    [NativeName("SpvLoopControlNoFusionALTERAMask")]
    NoFusionAlteraMask = 8388608,

    [NativeName("SpvLoopControlNoFusionINTELMask")]
    NoFusionIntelMask = 8388608,

    [NativeName("SpvLoopControlLoopCountALTERAMask")]
    LoopCountAlteraMask = 16777216,

    [NativeName("SpvLoopControlLoopCountINTELMask")]
    LoopCountIntelMask = 16777216,

    [NativeName("SpvLoopControlMaxReinvocationDelayALTERAMask")]
    MaxReinvocationDelayAlteraMask = 33554432,

    [NativeName("SpvLoopControlMaxReinvocationDelayINTELMask")]
    MaxReinvocationDelayIntelMask = 33554432,
}
