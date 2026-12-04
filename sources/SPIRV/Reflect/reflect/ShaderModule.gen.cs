// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("ShaderModule")]
public unsafe partial struct ShaderModule
{
    [NativeName("m_result")]
    private ReflectResult MResult;

    [NativeName("m_module")]
    private ReflectShaderModule MModule;

    [DllImport(
        "spirv-reflect",
        EntryPoint = "_ZN11spv_reflect12ShaderModuleC1ERKS0_",
        ExactSpelling = true
    )]
    private static extern ShaderModule(ShaderModule* pThis, ShaderModule* param0);

    [NativeName("op_Assign")]
    [DllImport(
        "spirv-reflect",
        EntryPoint = "_ZN11spv_reflect12ShaderModuleaSERKS0_",
        ExactSpelling = true
    )]
    private static extern ShaderModule* OpAssign(ShaderModule* pThis, ShaderModule* param0);
}
