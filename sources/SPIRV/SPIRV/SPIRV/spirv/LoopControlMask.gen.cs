// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvLoopControlMask_")]
[Flags]
public enum LoopControlMask : uint
{
    [NativeName("SpvLoopControlMaskNone")]
    MaskNone = 0x0,

    [NativeName("SpvLoopControlUnrollMask")]
    UnrollMask = 0x1,

    [NativeName("SpvLoopControlDontUnrollMask")]
    DontUnrollMask = 0x2,

    [NativeName("SpvLoopControlDependencyInfiniteMask")]
    DependencyInfiniteMask = 0x4,

    [NativeName("SpvLoopControlDependencyLengthMask")]
    DependencyLengthMask = 0x8,

    [NativeName("SpvLoopControlMinIterationsMask")]
    MinIterationsMask = 0x10,

    [NativeName("SpvLoopControlMaxIterationsMask")]
    MaxIterationsMask = 0x20,

    [NativeName("SpvLoopControlIterationMultipleMask")]
    IterationMultipleMask = 0x40,

    [NativeName("SpvLoopControlPeelCountMask")]
    PeelCountMask = 0x80,

    [NativeName("SpvLoopControlPartialCountMask")]
    PartialCountMask = 0x100,

    [NativeName("SpvLoopControlInitiationIntervalALTERAMask")]
    InitiationIntervalAlteraMask = 0x10000,

    [NativeName("SpvLoopControlInitiationIntervalINTELMask")]
    InitiationIntervalIntelMask = 0x10000,

    [NativeName("SpvLoopControlMaxConcurrencyALTERAMask")]
    MaxConcurrencyAlteraMask = 0x20000,

    [NativeName("SpvLoopControlMaxConcurrencyINTELMask")]
    MaxConcurrencyIntelMask = 0x20000,

    [NativeName("SpvLoopControlDependencyArrayALTERAMask")]
    DependencyArrayAlteraMask = 0x40000,

    [NativeName("SpvLoopControlDependencyArrayINTELMask")]
    DependencyArrayIntelMask = 0x40000,

    [NativeName("SpvLoopControlPipelineEnableALTERAMask")]
    PipelineEnableAlteraMask = 0x80000,

    [NativeName("SpvLoopControlPipelineEnableINTELMask")]
    PipelineEnableIntelMask = 0x80000,

    [NativeName("SpvLoopControlLoopCoalesceALTERAMask")]
    LoopCoalesceAlteraMask = 0x100000,

    [NativeName("SpvLoopControlLoopCoalesceINTELMask")]
    LoopCoalesceIntelMask = 0x100000,

    [NativeName("SpvLoopControlMaxInterleavingALTERAMask")]
    MaxInterleavingAlteraMask = 0x200000,

    [NativeName("SpvLoopControlMaxInterleavingINTELMask")]
    MaxInterleavingIntelMask = 0x200000,

    [NativeName("SpvLoopControlSpeculatedIterationsALTERAMask")]
    SpeculatedIterationsAlteraMask = 0x400000,

    [NativeName("SpvLoopControlSpeculatedIterationsINTELMask")]
    SpeculatedIterationsIntelMask = 0x400000,

    [NativeName("SpvLoopControlNoFusionALTERAMask")]
    NoFusionAlteraMask = 0x800000,

    [NativeName("SpvLoopControlNoFusionINTELMask")]
    NoFusionIntelMask = 0x800000,

    [NativeName("SpvLoopControlLoopCountALTERAMask")]
    LoopCountAlteraMask = 0x1000000,

    [NativeName("SpvLoopControlLoopCountINTELMask")]
    LoopCountIntelMask = 0x1000000,

    [NativeName("SpvLoopControlMaxReinvocationDelayALTERAMask")]
    MaxReinvocationDelayAlteraMask = 0x2000000,

    [NativeName("SpvLoopControlMaxReinvocationDelayINTELMask")]
    MaxReinvocationDelayIntelMask = 0x2000000,
}
