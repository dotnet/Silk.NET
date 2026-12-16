// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvLoopControlShift_")]
public enum LoopControlShift
{
    [NativeName("SpvLoopControlUnrollShift")]
    Unroll = 0,

    [NativeName("SpvLoopControlDontUnrollShift")]
    DontUnroll = 1,

    [NativeName("SpvLoopControlDependencyInfiniteShift")]
    DependencyInfinite = 2,

    [NativeName("SpvLoopControlDependencyLengthShift")]
    DependencyLength = 3,

    [NativeName("SpvLoopControlMinIterationsShift")]
    MinIterations = 4,

    [NativeName("SpvLoopControlMaxIterationsShift")]
    MaxIterations = 5,

    [NativeName("SpvLoopControlIterationMultipleShift")]
    IterationMultiple = 6,

    [NativeName("SpvLoopControlPeelCountShift")]
    PeelCount = 7,

    [NativeName("SpvLoopControlPartialCountShift")]
    PartialCount = 8,

    [NativeName("SpvLoopControlInitiationIntervalALTERAShift")]
    InitiationIntervalALTERA = 16,

    [NativeName("SpvLoopControlInitiationIntervalINTELShift")]
    InitiationIntervalINTEL = 16,

    [NativeName("SpvLoopControlMaxConcurrencyALTERAShift")]
    MaxConcurrencyALTERA = 17,

    [NativeName("SpvLoopControlMaxConcurrencyINTELShift")]
    MaxConcurrencyINTEL = 17,

    [NativeName("SpvLoopControlDependencyArrayALTERAShift")]
    DependencyArrayALTERA = 18,

    [NativeName("SpvLoopControlDependencyArrayINTELShift")]
    DependencyArrayINTEL = 18,

    [NativeName("SpvLoopControlPipelineEnableALTERAShift")]
    PipelineEnableALTERA = 19,

    [NativeName("SpvLoopControlPipelineEnableINTELShift")]
    PipelineEnableINTEL = 19,

    [NativeName("SpvLoopControlLoopCoalesceALTERAShift")]
    LoopCoalesceALTERA = 20,

    [NativeName("SpvLoopControlLoopCoalesceINTELShift")]
    LoopCoalesceINTEL = 20,

    [NativeName("SpvLoopControlMaxInterleavingALTERAShift")]
    MaxInterleavingALTERA = 21,

    [NativeName("SpvLoopControlMaxInterleavingINTELShift")]
    MaxInterleavingINTEL = 21,

    [NativeName("SpvLoopControlSpeculatedIterationsALTERAShift")]
    SpeculatedIterationsALTERA = 22,

    [NativeName("SpvLoopControlSpeculatedIterationsINTELShift")]
    SpeculatedIterationsINTEL = 22,

    [NativeName("SpvLoopControlNoFusionALTERAShift")]
    NoFusionALTERA = 23,

    [NativeName("SpvLoopControlNoFusionINTELShift")]
    NoFusionINTEL = 23,

    [NativeName("SpvLoopControlLoopCountALTERAShift")]
    LoopCountALTERA = 24,

    [NativeName("SpvLoopControlLoopCountINTELShift")]
    LoopCountINTEL = 24,

    [NativeName("SpvLoopControlMaxReinvocationDelayALTERAShift")]
    MaxReinvocationDelayALTERA = 25,

    [NativeName("SpvLoopControlMaxReinvocationDelayINTELShift")]
    MaxReinvocationDelayINTEL = 25,

    [NativeName("SpvLoopControlMultipleWaitQueuesQCOMShift")]
    MultipleWaitQueuesQCOM = 28,
}
