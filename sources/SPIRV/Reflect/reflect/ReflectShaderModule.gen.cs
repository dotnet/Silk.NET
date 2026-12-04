// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectShaderModule")]
public unsafe partial struct ReflectShaderModule
{
    [NativeName("generator")]
    public ReflectGenerator Generator;

    [NativeName("entry_point_name")]
    public sbyte* EntryPointName;

    [NativeName("entry_point_id")]
    public uint EntryPointId;

    [NativeName("entry_point_count")]
    public uint EntryPointCount;

    [NativeName("entry_points")]
    public ReflectEntryPoint* EntryPoints;

    [NativeName("source_language")]
    public SpvSourceLanguage_ SourceLanguage;

    [NativeName("source_language_version")]
    public uint SourceLanguageVersion;

    [NativeName("source_file")]
    public sbyte* SourceFile;

    [NativeName("source_source")]
    public sbyte* SourceSource;

    [NativeName("capability_count")]
    public uint CapabilityCount;

    [NativeName("capabilities")]
    public ReflectCapability* Capabilities;

    [NativeName("spirv_execution_model")]
    public SpvExecutionModel_ SpirvExecutionModel;

    [NativeName("shader_stage")]
    public ReflectShaderStageFlagBits ShaderStage;

    [NativeName("descriptor_binding_count")]
    public uint DescriptorBindingCount;

    [NativeName("descriptor_bindings")]
    public ReflectDescriptorBinding* DescriptorBindings;

    [NativeName("descriptor_set_count")]
    public uint DescriptorSetCount;

    [NativeName("descriptor_sets")]
    public ReflectShaderModuleDescriptorSets DescriptorSets;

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

    [NativeName("push_constant_block_count")]
    public uint PushConstantBlockCount;

    [NativeName("push_constant_blocks")]
    public ReflectBlockVariable* PushConstantBlocks;

    [NativeName("spec_constant_count")]
    public uint SpecConstantCount;

    [NativeName("spec_constants")]
    public ReflectSpecializationConstant* SpecConstants;

    [NativeName("_internal")]
    public Internal* Internal;

    [NativeName("Internal")]
    public unsafe partial struct Internal
    {
        [NativeName("module_flags")]
        public uint ModuleFlags;

        [NativeName("spirv_size")]
        public nuint SpirvSize;

        [NativeName("spirv_code")]
        public uint* SpirvCode;

        [NativeName("spirv_word_count")]
        public uint SpirvWordCount;

        [NativeName("type_description_count")]
        public nuint TypeDescriptionCount;

        [NativeName("type_descriptions")]
        public ReflectTypeDescription* TypeDescriptions;
    }
}
