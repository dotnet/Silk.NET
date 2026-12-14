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
    UnrollShift = 0,

    [NativeName("SpvLoopControlDontUnrollShift")]
    DontUnrollShift = 1,

    [NativeName("SpvLoopControlDependencyInfiniteShift")]
    DependencyInfiniteShift = 2,

    [NativeName("SpvLoopControlDependencyLengthShift")]
    DependencyLengthShift = 3,

    [NativeName("SpvLoopControlMinIterationsShift")]
    MinIterationsShift = 4,

    [NativeName("SpvLoopControlMaxIterationsShift")]
    MaxIterationsShift = 5,

    [NativeName("SpvLoopControlIterationMultipleShift")]
    IterationMultipleShift = 6,

    [NativeName("SpvLoopControlPeelCountShift")]
    PeelCountShift = 7,

    [NativeName("SpvLoopControlPartialCountShift")]
    PartialCountShift = 8,

    [NativeName("SpvLoopControlInitiationIntervalALTERAShift")]
    InitiationIntervalShiftALTERA = 16,

    [NativeName("SpvLoopControlInitiationIntervalINTELShift")]
    InitiationIntervalShiftINTEL = 16,

    [NativeName("SpvLoopControlMaxConcurrencyALTERAShift")]
    MaxConcurrencyShiftALTERA = 17,

    [NativeName("SpvLoopControlMaxConcurrencyINTELShift")]
    MaxConcurrencyShiftINTEL = 17,

    [NativeName("SpvLoopControlDependencyArrayALTERAShift")]
    DependencyArrayShiftALTERA = 18,

    [NativeName("SpvLoopControlDependencyArrayINTELShift")]
    DependencyArrayShiftINTEL = 18,

    [NativeName("SpvLoopControlPipelineEnableALTERAShift")]
    PipelineEnableShiftALTERA = 19,

    [NativeName("SpvLoopControlPipelineEnableINTELShift")]
    PipelineEnableShiftINTEL = 19,

    [NativeName("SpvLoopControlLoopCoalesceALTERAShift")]
    LoopCoalesceShiftALTERA = 20,

    [NativeName("SpvLoopControlLoopCoalesceINTELShift")]
    LoopCoalesceShiftINTEL = 20,

    [NativeName("SpvLoopControlMaxInterleavingALTERAShift")]
    MaxInterleavingShiftALTERA = 21,

    [NativeName("SpvLoopControlMaxInterleavingINTELShift")]
    MaxInterleavingShiftINTEL = 21,

    [NativeName("SpvLoopControlSpeculatedIterationsALTERAShift")]
    SpeculatedIterationsShiftALTERA = 22,

    [NativeName("SpvLoopControlSpeculatedIterationsINTELShift")]
    SpeculatedIterationsShiftINTEL = 22,

    [NativeName("SpvLoopControlNoFusionALTERAShift")]
    NoFusionShiftALTERA = 23,

    [NativeName("SpvLoopControlNoFusionINTELShift")]
    NoFusionShiftINTEL = 23,

    [NativeName("SpvLoopControlLoopCountALTERAShift")]
    LoopCountShiftALTERA = 24,

    [NativeName("SpvLoopControlLoopCountINTELShift")]
    LoopCountShiftINTEL = 24,

    [NativeName("SpvLoopControlMaxReinvocationDelayALTERAShift")]
    MaxReinvocationDelayShiftALTERA = 25,

    [NativeName("SpvLoopControlMaxReinvocationDelayINTELShift")]
    MaxReinvocationDelayShiftINTEL = 25,
}
