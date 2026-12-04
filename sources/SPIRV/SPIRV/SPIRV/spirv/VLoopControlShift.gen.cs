// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvLoopControlShift_")]
public enum VLoopControlShift : uint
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
    InitiationIntervalAlteraShift = 16,

    [NativeName("SpvLoopControlInitiationIntervalINTELShift")]
    InitiationIntervalIntelShift = 16,

    [NativeName("SpvLoopControlMaxConcurrencyALTERAShift")]
    MaxConcurrencyAlteraShift = 17,

    [NativeName("SpvLoopControlMaxConcurrencyINTELShift")]
    MaxConcurrencyIntelShift = 17,

    [NativeName("SpvLoopControlDependencyArrayALTERAShift")]
    DependencyArrayAlteraShift = 18,

    [NativeName("SpvLoopControlDependencyArrayINTELShift")]
    DependencyArrayIntelShift = 18,

    [NativeName("SpvLoopControlPipelineEnableALTERAShift")]
    PipelineEnableAlteraShift = 19,

    [NativeName("SpvLoopControlPipelineEnableINTELShift")]
    PipelineEnableIntelShift = 19,

    [NativeName("SpvLoopControlLoopCoalesceALTERAShift")]
    LoopCoalesceAlteraShift = 20,

    [NativeName("SpvLoopControlLoopCoalesceINTELShift")]
    LoopCoalesceIntelShift = 20,

    [NativeName("SpvLoopControlMaxInterleavingALTERAShift")]
    MaxInterleavingAlteraShift = 21,

    [NativeName("SpvLoopControlMaxInterleavingINTELShift")]
    MaxInterleavingIntelShift = 21,

    [NativeName("SpvLoopControlSpeculatedIterationsALTERAShift")]
    SpeculatedIterationsAlteraShift = 22,

    [NativeName("SpvLoopControlSpeculatedIterationsINTELShift")]
    SpeculatedIterationsIntelShift = 22,

    [NativeName("SpvLoopControlNoFusionALTERAShift")]
    NoFusionAlteraShift = 23,

    [NativeName("SpvLoopControlNoFusionINTELShift")]
    NoFusionIntelShift = 23,

    [NativeName("SpvLoopControlLoopCountALTERAShift")]
    LoopCountAlteraShift = 24,

    [NativeName("SpvLoopControlLoopCountINTELShift")]
    LoopCountIntelShift = 24,

    [NativeName("SpvLoopControlMaxReinvocationDelayALTERAShift")]
    MaxReinvocationDelayAlteraShift = 25,

    [NativeName("SpvLoopControlMaxReinvocationDelayINTELShift")]
    MaxReinvocationDelayIntelShift = 25,

    [NativeName("SpvLoopControlMax")]
    Max = 2147483647,
}
