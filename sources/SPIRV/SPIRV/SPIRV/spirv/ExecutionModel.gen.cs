// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvExecutionModel_")]
public enum ExecutionModel
{
    [NativeName("SpvExecutionModelVertex")]
    Vertex = 0,

    [NativeName("SpvExecutionModelTessellationControl")]
    TessellationControl = 1,

    [NativeName("SpvExecutionModelTessellationEvaluation")]
    TessellationEvaluation = 2,

    [NativeName("SpvExecutionModelGeometry")]
    Geometry = 3,

    [NativeName("SpvExecutionModelFragment")]
    Fragment = 4,

    [NativeName("SpvExecutionModelGLCompute")]
    GLCompute = 5,

    [NativeName("SpvExecutionModelKernel")]
    Kernel = 6,

    [NativeName("SpvExecutionModelTaskNV")]
    TaskNV = 5267,

    [NativeName("SpvExecutionModelMeshNV")]
    MeshNV = 5268,

    [NativeName("SpvExecutionModelRayGenerationKHR")]
    RayGenerationKHR = 5313,

    [NativeName("SpvExecutionModelRayGenerationNV")]
    RayGenerationNV = 5313,

    [NativeName("SpvExecutionModelIntersectionKHR")]
    IntersectionKHR = 5314,

    [NativeName("SpvExecutionModelIntersectionNV")]
    IntersectionNV = 5314,

    [NativeName("SpvExecutionModelAnyHitKHR")]
    AnyHitKHR = 5315,

    [NativeName("SpvExecutionModelAnyHitNV")]
    AnyHitNV = 5315,

    [NativeName("SpvExecutionModelClosestHitKHR")]
    ClosestHitKHR = 5316,

    [NativeName("SpvExecutionModelClosestHitNV")]
    ClosestHitNV = 5316,

    [NativeName("SpvExecutionModelMissKHR")]
    MissKHR = 5317,

    [NativeName("SpvExecutionModelMissNV")]
    MissNV = 5317,

    [NativeName("SpvExecutionModelCallableKHR")]
    CallableKHR = 5318,

    [NativeName("SpvExecutionModelCallableNV")]
    CallableNV = 5318,

    [NativeName("SpvExecutionModelTaskEXT")]
    TaskEXT = 5364,

    [NativeName("SpvExecutionModelMeshEXT")]
    MeshEXT = 5365,
}
