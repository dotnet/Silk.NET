// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectGenerator")]
public enum ReflectGenerator : uint
{
    [NativeName("SPV_REFLECT_GENERATOR_KHRONOS_LLVM_SPIRV_TRANSLATOR")]
    KhronosLlvmSpirvTranslator = 6,

    [NativeName("SPV_REFLECT_GENERATOR_KHRONOS_SPIRV_TOOLS_ASSEMBLER")]
    KhronosSpirvToolsAssembler = 7,

    [NativeName("SPV_REFLECT_GENERATOR_KHRONOS_GLSLANG_REFERENCE_FRONT_END")]
    KhronosGlslangReferenceFrontEnd = 8,

    [NativeName("SPV_REFLECT_GENERATOR_GOOGLE_SHADERC_OVER_GLSLANG")]
    GoogleShadercOverGlslang = 13,

    [NativeName("SPV_REFLECT_GENERATOR_GOOGLE_SPIREGG")]
    GoogleSpiregg = 14,

    [NativeName("SPV_REFLECT_GENERATOR_GOOGLE_RSPIRV")]
    GoogleRspirv = 15,

    [NativeName("SPV_REFLECT_GENERATOR_X_LEGEND_MESA_MESAIR_SPIRV_TRANSLATOR")]
    XLegendMesaMesairSpirvTranslator = 16,

    [NativeName("SPV_REFLECT_GENERATOR_KHRONOS_SPIRV_TOOLS_LINKER")]
    KhronosSpirvToolsLinker = 17,

    [NativeName("SPV_REFLECT_GENERATOR_WINE_VKD3D_SHADER_COMPILER")]
    WineVkd3DShaderCompiler = 18,

    [NativeName("SPV_REFLECT_GENERATOR_CLAY_CLAY_SHADER_COMPILER")]
    ClayClayShaderCompiler = 19,

    [NativeName("SPV_REFLECT_GENERATOR_SLANG_SHADER_COMPILER")]
    SlangShaderCompiler = 40,
}
