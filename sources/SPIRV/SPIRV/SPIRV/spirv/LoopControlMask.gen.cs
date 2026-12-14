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
    InitiationIntervalMaskALTERA = 0x10000,

    [NativeName("SpvLoopControlInitiationIntervalINTELMask")]
    InitiationIntervalMaskINTEL = 0x10000,

    [NativeName("SpvLoopControlMaxConcurrencyALTERAMask")]
    MaxConcurrencyMaskALTERA = 0x20000,

    [NativeName("SpvLoopControlMaxConcurrencyINTELMask")]
    MaxConcurrencyMaskINTEL = 0x20000,

    [NativeName("SpvLoopControlDependencyArrayALTERAMask")]
    DependencyArrayMaskALTERA = 0x40000,

    [NativeName("SpvLoopControlDependencyArrayINTELMask")]
    DependencyArrayMaskINTEL = 0x40000,

    [NativeName("SpvLoopControlPipelineEnableALTERAMask")]
    PipelineEnableMaskALTERA = 0x80000,

    [NativeName("SpvLoopControlPipelineEnableINTELMask")]
    PipelineEnableMaskINTEL = 0x80000,

    [NativeName("SpvLoopControlLoopCoalesceALTERAMask")]
    LoopCoalesceMaskALTERA = 0x100000,

    [NativeName("SpvLoopControlLoopCoalesceINTELMask")]
    LoopCoalesceMaskINTEL = 0x100000,

    [NativeName("SpvLoopControlMaxInterleavingALTERAMask")]
    MaxInterleavingMaskALTERA = 0x200000,

    [NativeName("SpvLoopControlMaxInterleavingINTELMask")]
    MaxInterleavingMaskINTEL = 0x200000,

    [NativeName("SpvLoopControlSpeculatedIterationsALTERAMask")]
    SpeculatedIterationsMaskALTERA = 0x400000,

    [NativeName("SpvLoopControlSpeculatedIterationsINTELMask")]
    SpeculatedIterationsMaskINTEL = 0x400000,

    [NativeName("SpvLoopControlNoFusionALTERAMask")]
    NoFusionMaskALTERA = 0x800000,

    [NativeName("SpvLoopControlNoFusionINTELMask")]
    NoFusionMaskINTEL = 0x800000,

    [NativeName("SpvLoopControlLoopCountALTERAMask")]
    LoopCountMaskALTERA = 0x1000000,

    [NativeName("SpvLoopControlLoopCountINTELMask")]
    LoopCountMaskINTEL = 0x1000000,

    [NativeName("SpvLoopControlMaxReinvocationDelayALTERAMask")]
    MaxReinvocationDelayMaskALTERA = 0x2000000,

    [NativeName("SpvLoopControlMaxReinvocationDelayINTELMask")]
    MaxReinvocationDelayMaskINTEL = 0x2000000,
}
