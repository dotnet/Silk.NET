// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_ext_inst_type_t")]
public enum ExtInstType
{
    [NativeName("SPV_EXT_INST_TYPE_NONE")]
    None = 0,

    [NativeName("SPV_EXT_INST_TYPE_GLSL_STD_450")]
    GlslStd450 = 1,

    [NativeName("SPV_EXT_INST_TYPE_OPENCL_STD")]
    OpenclStd = 2,

    [NativeName("SPV_EXT_INST_TYPE_SPV_AMD_SHADER_EXPLICIT_VERTEX_PARAMETER")]
    SpvAmdShaderExplicitVertexParameter = 3,

    [NativeName("SPV_EXT_INST_TYPE_SPV_AMD_SHADER_TRINARY_MINMAX")]
    SpvAmdShaderTrinaryMinmax = 4,

    [NativeName("SPV_EXT_INST_TYPE_SPV_AMD_GCN_SHADER")]
    SpvAmdGcnShader = 5,

    [NativeName("SPV_EXT_INST_TYPE_SPV_AMD_SHADER_BALLOT")]
    SpvAmdShaderBallot = 6,

    [NativeName("SPV_EXT_INST_TYPE_DEBUGINFO")]
    Debuginfo = 7,

    [NativeName("SPV_EXT_INST_TYPE_OPENCL_DEBUGINFO_100")]
    OpenclDebuginfo100 = 8,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_CLSPVREFLECTION")]
    NonsemanticClspvreflection = 9,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_GRAPH_DEBUGINFO")]
    NonsemanticGraphDebuginfo = 10,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_SHADER_DEBUGINFO_100")]
    NonsemanticShaderDebuginfo100 = 11,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_VKSPREFLECTION")]
    NonsemanticVkspreflection = 12,

    [NativeName("SPV_EXT_INST_TYPE_TOSA_001000_1")]
    Tosa001000x1 = 13,

    [NativeName("SPV_EXT_INST_TYPE_ARM_MOTION_ENGINE_100")]
    ArmMotionEngine100 = 14,

    [NativeName("SPV_EXT_INST_TYPE_ARM_EXPERIMENTAL_ML_OPERATIONS")]
    ArmExperimentalMlOperations = 15,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_DEBUGPRINTF")]
    NonsemanticDebugprintf = 16,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_UNKNOWN")]
    NonsemanticUnknown = 17,
}
