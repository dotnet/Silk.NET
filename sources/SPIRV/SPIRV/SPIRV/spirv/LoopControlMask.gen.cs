// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvLoopControlMask_")]
[Flags]
public enum LoopControlMask
{
    [NativeName("SpvLoopControlMaskNone")]
    None = 0x0,

    [NativeName("SpvLoopControlUnrollMask")]
    Unroll = 0x1,

    [NativeName("SpvLoopControlDontUnrollMask")]
    DontUnroll = 0x2,

    [NativeName("SpvLoopControlDependencyInfiniteMask")]
    DependencyInfinite = 0x4,

    [NativeName("SpvLoopControlDependencyLengthMask")]
    DependencyLength = 0x8,

    [NativeName("SpvLoopControlMinIterationsMask")]
    MinIterations = 0x10,

    [NativeName("SpvLoopControlMaxIterationsMask")]
    MaxIterations = 0x20,

    [NativeName("SpvLoopControlIterationMultipleMask")]
    IterationMultiple = 0x40,

    [NativeName("SpvLoopControlPeelCountMask")]
    PeelCount = 0x80,

    [NativeName("SpvLoopControlPartialCountMask")]
    PartialCount = 0x100,

    [NativeName("SpvLoopControlInitiationIntervalALTERAMask")]
    InitiationIntervalALTERA = 0x10000,

    [NativeName("SpvLoopControlInitiationIntervalINTELMask")]
    InitiationIntervalINTEL = 0x10000,

    [NativeName("SpvLoopControlMaxConcurrencyALTERAMask")]
    MaxConcurrencyALTERA = 0x20000,

    [NativeName("SpvLoopControlMaxConcurrencyINTELMask")]
    MaxConcurrencyINTEL = 0x20000,

    [NativeName("SpvLoopControlDependencyArrayALTERAMask")]
    DependencyArrayALTERA = 0x40000,

    [NativeName("SpvLoopControlDependencyArrayINTELMask")]
    DependencyArrayINTEL = 0x40000,

    [NativeName("SpvLoopControlPipelineEnableALTERAMask")]
    PipelineEnableALTERA = 0x80000,

    [NativeName("SpvLoopControlPipelineEnableINTELMask")]
    PipelineEnableINTEL = 0x80000,

    [NativeName("SpvLoopControlLoopCoalesceALTERAMask")]
    LoopCoalesceALTERA = 0x100000,

    [NativeName("SpvLoopControlLoopCoalesceINTELMask")]
    LoopCoalesceINTEL = 0x100000,

    [NativeName("SpvLoopControlMaxInterleavingALTERAMask")]
    MaxInterleavingALTERA = 0x200000,

    [NativeName("SpvLoopControlMaxInterleavingINTELMask")]
    MaxInterleavingINTEL = 0x200000,

    [NativeName("SpvLoopControlSpeculatedIterationsALTERAMask")]
    SpeculatedIterationsALTERA = 0x400000,

    [NativeName("SpvLoopControlSpeculatedIterationsINTELMask")]
    SpeculatedIterationsINTEL = 0x400000,

    [NativeName("SpvLoopControlNoFusionALTERAMask")]
    NoFusionALTERA = 0x800000,

    [NativeName("SpvLoopControlNoFusionINTELMask")]
    NoFusionINTEL = 0x800000,

    [NativeName("SpvLoopControlLoopCountALTERAMask")]
    LoopCountALTERA = 0x1000000,

    [NativeName("SpvLoopControlLoopCountINTELMask")]
    LoopCountINTEL = 0x1000000,

    [NativeName("SpvLoopControlMaxReinvocationDelayALTERAMask")]
    MaxReinvocationDelayALTERA = 0x2000000,

    [NativeName("SpvLoopControlMaxReinvocationDelayINTELMask")]
    MaxReinvocationDelayINTEL = 0x2000000,

    [NativeName("SpvLoopControlMultipleWaitQueuesQCOMMask")]
    MultipleWaitQueuesQCOM = 0x10000000,
}
