// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_msl_shader_variable_format")]
public enum CMslShaderVariableFormat : uint
{
    [NativeName("SPVC_MSL_SHADER_VARIABLE_FORMAT_OTHER")]
    ShaderVariableFormatOther = 0,

    [NativeName("SPVC_MSL_VERTEX_FORMAT_OTHER")]
    VertexFormatOther = ShaderVariableFormatOther,

    [NativeName("SPVC_MSL_SHADER_INPUT_FORMAT_OTHER")]
    ShaderInputFormatOther = ShaderVariableFormatOther,

    [NativeName("SPVC_MSL_SHADER_VARIABLE_FORMAT_UINT8")]
    ShaderVariableFormatUint8 = 1,

    [NativeName("SPVC_MSL_VERTEX_FORMAT_UINT8")]
    VertexFormatUint8 = ShaderVariableFormatUint8,

    [NativeName("SPVC_MSL_SHADER_INPUT_FORMAT_UINT8")]
    ShaderInputFormatUint8 = ShaderVariableFormatUint8,

    [NativeName("SPVC_MSL_SHADER_VARIABLE_FORMAT_UINT16")]
    ShaderVariableFormatUint16 = 2,

    [NativeName("SPVC_MSL_VERTEX_FORMAT_UINT16")]
    VertexFormatUint16 = ShaderVariableFormatUint16,

    [NativeName("SPVC_MSL_SHADER_INPUT_FORMAT_UINT16")]
    ShaderInputFormatUint16 = ShaderVariableFormatUint16,

    [NativeName("SPVC_MSL_SHADER_VARIABLE_FORMAT_ANY16")]
    ShaderVariableFormatAny16 = 3,

    [NativeName("SPVC_MSL_SHADER_INPUT_FORMAT_ANY16")]
    ShaderInputFormatAny16 = ShaderVariableFormatAny16,

    [NativeName("SPVC_MSL_SHADER_VARIABLE_FORMAT_ANY32")]
    ShaderVariableFormatAny32 = 4,

    [NativeName("SPVC_MSL_SHADER_INPUT_FORMAT_ANY32")]
    ShaderInputFormatAny32 = ShaderVariableFormatAny32,

    [NativeName("SPVC_MSL_SHADER_INPUT_FORMAT_INT_MAX")]
    ShaderInputFormatIntMax = 2147483647,
}
