// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectEntryPoint")]
public unsafe partial struct ReflectEntryPoint
{
    [NativeName("name")]
    public sbyte* Name;

    [NativeName("id")]
    public uint Id;

    [NativeName("spirv_execution_model")]
    public SpvExecutionModel_ SpirvExecutionModel;

    [NativeName("shader_stage")]
    public ReflectShaderStageFlagBits ShaderStage;

    [NativeName("input_variable_count")]
    public uint InputVariableCount;

    [NativeName("input_variables")]
    public ReflectInterfaceVariable** InputVariables;

    [NativeName("output_variable_count")]
    public uint OutputVariableCount;

    [NativeName("output_variables")]
    public ReflectInterfaceVariable** OutputVariables;

    [NativeName("interface_variable_count")]
    public uint InterfaceVariableCount;

    [NativeName("interface_variables")]
    public ReflectInterfaceVariable* InterfaceVariables;

    [NativeName("descriptor_set_count")]
    public uint DescriptorSetCount;

    [NativeName("descriptor_sets")]
    public ReflectDescriptorSet* DescriptorSets;

    [NativeName("used_uniform_count")]
    public uint UsedUniformCount;

    [NativeName("used_uniforms")]
    public uint* UsedUniforms;

    [NativeName("used_push_constant_count")]
    public uint UsedPushConstantCount;

    [NativeName("used_push_constants")]
    public uint* UsedPushConstants;

    [NativeName("execution_mode_count")]
    public uint ExecutionModeCount;

    [NativeName("execution_modes")]
    public ExecutionModeHandle ExecutionModes;

    [NativeName("local_size")]
    public LocalSize LocalSize;

    [NativeName("invocations")]
    public uint Invocations;

    [NativeName("output_vertices")]
    public uint OutputVertices;

    [NativeName("LocalSize")]
    public partial struct LocalSize
    {
        [NativeName("x")]
        public uint X;

        [NativeName("y")]
        public uint Y;

        [NativeName("z")]
        public uint Z;
    }
}
