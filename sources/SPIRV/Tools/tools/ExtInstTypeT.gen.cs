// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_ext_inst_type_t")]
public enum ExtInstTypeT : uint
{
    [NativeName("SPV_EXT_INST_TYPE_NONE")]
    ExtInstTypeNone = 0,

    [NativeName("SPV_EXT_INST_TYPE_GLSL_STD_450")]
    ExtInstTypeGlslStd450 = 1,

    [NativeName("SPV_EXT_INST_TYPE_OPENCL_STD")]
    ExtInstTypeOpenclStd = 2,

    [NativeName("SPV_EXT_INST_TYPE_SPV_AMD_SHADER_EXPLICIT_VERTEX_PARAMETER")]
    ExtInstTypeSpvAmdShaderExplicitVertexParameter = 3,

    [NativeName("SPV_EXT_INST_TYPE_SPV_AMD_SHADER_TRINARY_MINMAX")]
    ExtInstTypeSpvAmdShaderTrinaryMinmax = 4,

    [NativeName("SPV_EXT_INST_TYPE_SPV_AMD_GCN_SHADER")]
    ExtInstTypeSpvAmdGcnShader = 5,

    [NativeName("SPV_EXT_INST_TYPE_SPV_AMD_SHADER_BALLOT")]
    ExtInstTypeSpvAmdShaderBallot = 6,

    [NativeName("SPV_EXT_INST_TYPE_DEBUGINFO")]
    ExtInstTypeDebuginfo = 7,

    [NativeName("SPV_EXT_INST_TYPE_OPENCL_DEBUGINFO_100")]
    ExtInstTypeOpenclDebuginfo100 = 8,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_CLSPVREFLECTION")]
    ExtInstTypeNonsemanticClspvreflection = 9,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_SHADER_DEBUGINFO_100")]
    ExtInstTypeNonsemanticShaderDebuginfo100 = 10,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_VKSPREFLECTION")]
    ExtInstTypeNonsemanticVkspreflection = 11,

    [NativeName("SPV_EXT_INST_TYPE_TOSA_001000_1")]
    ExtInstTypeTosa001000x1 = 12,

    [NativeName("SPV_EXT_INST_TYPE_ARM_MOTION_ENGINE_100")]
    ExtInstTypeArmMotionEngine100 = 13,

    [NativeName("SPV_EXT_INST_TYPE_NONSEMANTIC_UNKNOWN")]
    ExtInstTypeNonsemanticUnknown = 14,

    [NativeName("SPV_FORCE_32BIT_spv_ext_inst_type_t")]
    Force32BitSpvExtInstTypeT = 2147483647,
}
