// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectEntryPoint")]
public unsafe partial struct EntryPoint
{
    [NativeName("name")]
    public sbyte* Name;

    [NativeName("id")]
    public uint Id;

    [NativeName("spirv_execution_model")]
    public Silk.NET.SPIRV.ExecutionMode SpirvExecutionModel;

    [NativeName("shader_stage")]
    public ShaderStageFlags ShaderStage;

    [NativeName("input_variable_count")]
    public uint InputVariableCount;

    [NativeName("input_variables")]
    public InterfaceVariable** InputVariables;

    [NativeName("output_variable_count")]
    public uint OutputVariableCount;

    [NativeName("output_variables")]
    public InterfaceVariable** OutputVariables;

    [NativeName("interface_variable_count")]
    public uint InterfaceVariableCount;

    [NativeName("interface_variables")]
    public InterfaceVariable* InterfaceVariables;

    [NativeName("descriptor_set_count")]
    public uint DescriptorSetCount;

    [NativeName("descriptor_sets")]
    public DescriptorSet* DescriptorSets;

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
    public Silk.NET.SPIRV.ExecutionModel* ExecutionModes;

    [NativeName("local_size")]
    public EntryPointLocalSize LocalSize;

    [NativeName("invocations")]
    public uint Invocations;

    [NativeName("output_vertices")]
    public uint OutputVertices;

    [NativeName("resource_heap_access_count")]
    public uint ResourceHeapAccessCount;

    [NativeName("resource_heap_accesses")]
    public EntryPointResourceHeapAccess* ResourceHeapAccesses;

    [NativeName("sampler_heap_access_count")]
    public uint SamplerHeapAccessCount;

    [NativeName("sampler_heap_accesses")]
    public EntryPointSamplerHeapAccess* SamplerHeapAccesses;
}
