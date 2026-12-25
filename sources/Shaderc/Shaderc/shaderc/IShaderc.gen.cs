// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.Shaderc;

public unsafe partial interface IShaderc
{
    public partial interface Static
    {
        [NativeName("shaderc_assemble_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
        static abstract CompilationResultHandle AssembleIntoSpv(
            CompilerHandle compiler,
            sbyte* source_assembly,
            nuint source_assembly_size,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_assemble_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
        static abstract CompilationResultHandle AssembleIntoSpv(
            CompilerHandle compiler,
            Ref<sbyte> source_assembly,
            nuint source_assembly_size,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_compile_into_preprocessed_text")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
        static abstract CompilationResultHandle CompileIntoPreprocessedText(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_compile_into_preprocessed_text")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
        static abstract CompilationResultHandle CompileIntoPreprocessedText(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_compile_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
        static abstract CompilationResultHandle CompileIntoSpv(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_compile_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
        static abstract CompilationResultHandle CompileIntoSpv(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_compile_into_spv_assembly")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
        static abstract CompilationResultHandle CompileIntoSpvAssembly(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_compile_into_spv_assembly")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
        static abstract CompilationResultHandle CompileIntoSpvAssembly(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_compile_options_add_macro_definition")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_add_macro_definition"
        )]
        static abstract void CompileOptionsAddMacroDefinition(
            CompileOptionsHandle options,
            sbyte* name,
            nuint name_length,
            sbyte* value,
            nuint value_length
        );

        [NativeName("shaderc_compile_options_add_macro_definition")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_add_macro_definition"
        )]
        static abstract void CompileOptionsAddMacroDefinition(
            CompileOptionsHandle options,
            Ref<sbyte> name,
            nuint name_length,
            Ref<sbyte> value,
            nuint value_length
        );

        [NativeName("shaderc_compile_options_clone")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_clone")]
        static abstract CompileOptionsHandle CompileOptionsClone(CompileOptionsHandle options);

        [NativeName("shaderc_compile_options_initialize")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_initialize")]
        static abstract CompileOptionsHandle CompileOptionsInitialize();

        [NativeName("shaderc_compile_options_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_release")]
        static abstract void CompileOptionsRelease(CompileOptionsHandle options);

        [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
        )]
        static abstract void CompileOptionsSetAutoBindUniforms(
            CompileOptionsHandle options,
            byte auto_bind
        );

        [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
        )]
        static abstract void CompileOptionsSetAutoBindUniforms(
            CompileOptionsHandle options,
            MaybeBool<byte> auto_bind
        );

        [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
        )]
        static abstract void CompileOptionsSetAutoCombinedImageSampler(
            CompileOptionsHandle options,
            byte upgrade
        );

        [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
        )]
        static abstract void CompileOptionsSetAutoCombinedImageSampler(
            CompileOptionsHandle options,
            MaybeBool<byte> upgrade
        );

        [NativeName("shaderc_compile_options_set_auto_map_locations")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_map_locations"
        )]
        static abstract void CompileOptionsSetAutoMapLocations(
            CompileOptionsHandle options,
            byte auto_map
        );

        [NativeName("shaderc_compile_options_set_auto_map_locations")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_map_locations"
        )]
        static abstract void CompileOptionsSetAutoMapLocations(
            CompileOptionsHandle options,
            MaybeBool<byte> auto_map
        );

        [NativeName("shaderc_compile_options_set_binding_base")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_binding_base")]
        static abstract void CompileOptionsSetBindingBase(
            CompileOptionsHandle options,
            UniformKind kind,
            uint @base
        );

        [NativeName("shaderc_compile_options_set_binding_base_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_binding_base_for_stage"
        )]
        static abstract void CompileOptionsSetBindingBaseForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            UniformKind kind,
            uint @base
        );

        [NativeName("shaderc_compile_options_set_forced_version_profile")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_forced_version_profile"
        )]
        static abstract void CompileOptionsSetForcedVersionProfile(
            CompileOptionsHandle options,
            int version,
            Profile profile
        );

        [NativeName("shaderc_compile_options_set_generate_debug_info")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_debug_info"
        )]
        static abstract void CompileOptionsSetGenerateDebugInfo(CompileOptionsHandle options);

        [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_info")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_info"
        )]
        static abstract void CompileOptionsSetGenerateNonsemanticDebugInfo(
            CompileOptionsHandle options
        );

        [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_source")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_source"
        )]
        static abstract void CompileOptionsSetGenerateNonsemanticDebugSource(
            CompileOptionsHandle options
        );

        [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types"
        )]
        static abstract void CompileOptionsSetHlsl16BitTypes(
            CompileOptionsHandle options,
            byte enable
        );

        [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types"
        )]
        static abstract void CompileOptionsSetHlsl16BitTypes(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        );

        [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
        )]
        static abstract void CompileOptionsSetHlslFunctionality1(
            CompileOptionsHandle options,
            byte enable
        );

        [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
        )]
        static abstract void CompileOptionsSetHlslFunctionality1(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        );

        [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping"
        )]
        static abstract void CompileOptionsSetHlslIoMapping(
            CompileOptionsHandle options,
            byte hlsl_iomap
        );

        [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping"
        )]
        static abstract void CompileOptionsSetHlslIoMapping(
            CompileOptionsHandle options,
            MaybeBool<byte> hlsl_iomap
        );

        [NativeName("shaderc_compile_options_set_hlsl_offsets")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
        static abstract void CompileOptionsSetHlslOffsets(
            CompileOptionsHandle options,
            byte hlsl_offsets
        );

        [NativeName("shaderc_compile_options_set_hlsl_offsets")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
        static abstract void CompileOptionsSetHlslOffsets(
            CompileOptionsHandle options,
            MaybeBool<byte> hlsl_offsets
        );

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
        )]
        static abstract void CompileOptionsSetHlslRegisterSetAndBinding(
            CompileOptionsHandle options,
            sbyte* reg,
            sbyte* set,
            sbyte* binding
        );

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
        )]
        static abstract void CompileOptionsSetHlslRegisterSetAndBinding(
            CompileOptionsHandle options,
            Ref<sbyte> reg,
            Ref<sbyte> set,
            Ref<sbyte> binding
        );

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
        )]
        static abstract void CompileOptionsSetHlslRegisterSetAndBindingForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            sbyte* reg,
            sbyte* set,
            sbyte* binding
        );

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
        )]
        static abstract void CompileOptionsSetHlslRegisterSetAndBindingForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            Ref<sbyte> reg,
            Ref<sbyte> set,
            Ref<sbyte> binding
        );

        [NativeName("shaderc_compile_options_set_include_callbacks")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_include_callbacks"
        )]
        static abstract void CompileOptionsSetIncludeCallbacks(
            CompileOptionsHandle options,
            IncludeResolveFn resolver,
            IncludeResultReleaseFn result_releaser,
            void* user_data
        );

        [NativeName("shaderc_compile_options_set_include_callbacks")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_include_callbacks"
        )]
        static abstract void CompileOptionsSetIncludeCallbacks(
            CompileOptionsHandle options,
            IncludeResolveFn resolver,
            IncludeResultReleaseFn result_releaser,
            Ref user_data
        );

        [NativeName("shaderc_compile_options_set_invert_y")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
        static abstract void CompileOptionsSetInvertY(CompileOptionsHandle options, byte enable);

        [NativeName("shaderc_compile_options_set_invert_y")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
        static abstract void CompileOptionsSetInvertY(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        );

        [NativeName("shaderc_compile_options_set_limit")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_limit")]
        static abstract void CompileOptionsSetLimit(
            CompileOptionsHandle options,
            Limit limit,
            int value
        );

        [NativeName("shaderc_compile_options_set_max_id_bound")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_max_id_bound")]
        static abstract void CompileOptionsSetMaxIdBound(
            CompileOptionsHandle options,
            uint max_id_bound
        );

        [NativeName("shaderc_compile_options_set_nan_clamp")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
        static abstract void CompileOptionsSetNanClamp(CompileOptionsHandle options, byte enable);

        [NativeName("shaderc_compile_options_set_nan_clamp")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
        static abstract void CompileOptionsSetNanClamp(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        );

        [NativeName("shaderc_compile_options_set_optimization_level")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_optimization_level"
        )]
        static abstract void CompileOptionsSetOptimizationLevel(
            CompileOptionsHandle options,
            OptimizationLevel level
        );

        [NativeName("shaderc_compile_options_set_preserve_bindings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_preserve_bindings"
        )]
        static abstract void CompileOptionsSetPreserveBindings(
            CompileOptionsHandle options,
            byte preserve_bindings
        );

        [NativeName("shaderc_compile_options_set_preserve_bindings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_preserve_bindings"
        )]
        static abstract void CompileOptionsSetPreserveBindings(
            CompileOptionsHandle options,
            MaybeBool<byte> preserve_bindings
        );

        [NativeName("shaderc_compile_options_set_source_language")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_source_language"
        )]
        static abstract void CompileOptionsSetSourceLanguage(
            CompileOptionsHandle options,
            SourceLanguage lang
        );

        [NativeName("shaderc_compile_options_set_suppress_warnings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_suppress_warnings"
        )]
        static abstract void CompileOptionsSetSuppressWarnings(CompileOptionsHandle options);

        [NativeName("shaderc_compile_options_set_target_env")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_env")]
        static abstract void CompileOptionsSetTargetEnv(
            CompileOptionsHandle options,
            TargetEnv target,
            uint version
        );

        [NativeName("shaderc_compile_options_set_target_spirv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_spirv")]
        static abstract void CompileOptionsSetTargetSpirv(
            CompileOptionsHandle options,
            SpirvVersion version
        );

        [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
        )]
        static abstract void CompileOptionsSetVulkanRulesRelaxed(
            CompileOptionsHandle options,
            byte enable
        );

        [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
        )]
        static abstract void CompileOptionsSetVulkanRulesRelaxed(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        );

        [NativeName("shaderc_compile_options_set_warnings_as_errors")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_warnings_as_errors"
        )]
        static abstract void CompileOptionsSetWarningsAsErrors(CompileOptionsHandle options);

        [NativeName("shaderc_compiler_initialize")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_initialize")]
        static abstract CompilerHandle CompilerInitialize();

        [NativeName("shaderc_compiler_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_release")]
        static abstract void CompilerRelease(CompilerHandle param0);

        [NativeName("shaderc_get_spv_version")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
        static abstract void GetSpvVersion(uint* version, uint* revision);

        [NativeName("shaderc_get_spv_version")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
        static abstract void GetSpvVersion(Ref<uint> version, Ref<uint> revision);

        [NativeName("shaderc_parse_version_profile")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
        static abstract byte ParseVersionProfile(sbyte* str, int* version, Profile* profile);

        [NativeName("shaderc_parse_version_profile")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
        static abstract MaybeBool<byte> ParseVersionProfile(
            Ref<sbyte> str,
            Ref<int> version,
            Ref<Profile> profile
        );

        [NativeName("shaderc_result_get_bytes")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
        static abstract Ptr<sbyte> ResultGetBytes(CompilationResultHandle result);

        [NativeName("shaderc_result_get_bytes")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
        static abstract sbyte* ResultGetBytesRaw(CompilationResultHandle result);

        [NativeName("shaderc_result_get_compilation_status")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_compilation_status")]
        static abstract CompilationStatus ResultGetCompilationStatus(
            CompilationResultHandle param0
        );

        [NativeName("shaderc_result_get_error_message")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
        static abstract Ptr<sbyte> ResultGetErrorMessage(CompilationResultHandle result);

        [NativeName("shaderc_result_get_error_message")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
        static abstract sbyte* ResultGetErrorMessageRaw(CompilationResultHandle result);

        [NativeName("shaderc_result_get_length")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_length")]
        static abstract nuint ResultGetLength(CompilationResultHandle result);

        [NativeName("shaderc_result_get_num_errors")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_errors")]
        static abstract nuint ResultGetNumErrors(CompilationResultHandle result);

        [NativeName("shaderc_result_get_num_warnings")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_warnings")]
        static abstract nuint ResultGetNumWarnings(CompilationResultHandle result);

        [NativeName("shaderc_result_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_release")]
        static abstract void ResultRelease(CompilationResultHandle result);
    }

    [NativeName("shaderc_assemble_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
    CompilationResultHandle AssembleIntoSpv(
        CompilerHandle compiler,
        sbyte* source_assembly,
        nuint source_assembly_size,
        CompileOptionsHandle additional_options
    );

    [NativeName("shaderc_assemble_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
    CompilationResultHandle AssembleIntoSpv(
        CompilerHandle compiler,
        Ref<sbyte> source_assembly,
        nuint source_assembly_size,
        CompileOptionsHandle additional_options
    );

    [NativeName("shaderc_compile_into_preprocessed_text")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
    CompilationResultHandle CompileIntoPreprocessedText(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    );

    [NativeName("shaderc_compile_into_preprocessed_text")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
    CompilationResultHandle CompileIntoPreprocessedText(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    );

    [NativeName("shaderc_compile_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
    CompilationResultHandle CompileIntoSpv(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    );

    [NativeName("shaderc_compile_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
    CompilationResultHandle CompileIntoSpv(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    );

    [NativeName("shaderc_compile_into_spv_assembly")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
    CompilationResultHandle CompileIntoSpvAssembly(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    );

    [NativeName("shaderc_compile_into_spv_assembly")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
    CompilationResultHandle CompileIntoSpvAssembly(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    );

    [NativeName("shaderc_compile_options_add_macro_definition")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_add_macro_definition")]
    void CompileOptionsAddMacroDefinition(
        CompileOptionsHandle options,
        sbyte* name,
        nuint name_length,
        sbyte* value,
        nuint value_length
    );

    [NativeName("shaderc_compile_options_add_macro_definition")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_add_macro_definition")]
    void CompileOptionsAddMacroDefinition(
        CompileOptionsHandle options,
        Ref<sbyte> name,
        nuint name_length,
        Ref<sbyte> value,
        nuint value_length
    );

    [NativeName("shaderc_compile_options_clone")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_clone")]
    CompileOptionsHandle CompileOptionsClone(CompileOptionsHandle options);

    [NativeName("shaderc_compile_options_initialize")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_initialize")]
    CompileOptionsHandle CompileOptionsInitialize();

    [NativeName("shaderc_compile_options_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_release")]
    void CompileOptionsRelease(CompileOptionsHandle options);

    [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
    )]
    void CompileOptionsSetAutoBindUniforms(CompileOptionsHandle options, byte auto_bind);

    [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
    )]
    void CompileOptionsSetAutoBindUniforms(CompileOptionsHandle options, MaybeBool<byte> auto_bind);

    [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
    )]
    void CompileOptionsSetAutoCombinedImageSampler(CompileOptionsHandle options, byte upgrade);

    [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
    )]
    void CompileOptionsSetAutoCombinedImageSampler(
        CompileOptionsHandle options,
        MaybeBool<byte> upgrade
    );

    [NativeName("shaderc_compile_options_set_auto_map_locations")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_map_locations"
    )]
    void CompileOptionsSetAutoMapLocations(CompileOptionsHandle options, byte auto_map);

    [NativeName("shaderc_compile_options_set_auto_map_locations")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_map_locations"
    )]
    void CompileOptionsSetAutoMapLocations(CompileOptionsHandle options, MaybeBool<byte> auto_map);

    [NativeName("shaderc_compile_options_set_binding_base")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_binding_base")]
    void CompileOptionsSetBindingBase(CompileOptionsHandle options, UniformKind kind, uint @base);

    [NativeName("shaderc_compile_options_set_binding_base_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_binding_base_for_stage"
    )]
    void CompileOptionsSetBindingBaseForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        UniformKind kind,
        uint @base
    );

    [NativeName("shaderc_compile_options_set_forced_version_profile")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_forced_version_profile"
    )]
    void CompileOptionsSetForcedVersionProfile(
        CompileOptionsHandle options,
        int version,
        Profile profile
    );

    [NativeName("shaderc_compile_options_set_generate_debug_info")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_debug_info"
    )]
    void CompileOptionsSetGenerateDebugInfo(CompileOptionsHandle options);

    [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_info")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_info"
    )]
    void CompileOptionsSetGenerateNonsemanticDebugInfo(CompileOptionsHandle options);

    [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_source")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_source"
    )]
    void CompileOptionsSetGenerateNonsemanticDebugSource(CompileOptionsHandle options);

    [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types")]
    void CompileOptionsSetHlsl16BitTypes(CompileOptionsHandle options, byte enable);

    [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types")]
    void CompileOptionsSetHlsl16BitTypes(CompileOptionsHandle options, MaybeBool<byte> enable);

    [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
    )]
    void CompileOptionsSetHlslFunctionality1(CompileOptionsHandle options, byte enable);

    [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
    )]
    void CompileOptionsSetHlslFunctionality1(CompileOptionsHandle options, MaybeBool<byte> enable);

    [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping")]
    void CompileOptionsSetHlslIoMapping(CompileOptionsHandle options, byte hlsl_iomap);

    [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping")]
    void CompileOptionsSetHlslIoMapping(CompileOptionsHandle options, MaybeBool<byte> hlsl_iomap);

    [NativeName("shaderc_compile_options_set_hlsl_offsets")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
    void CompileOptionsSetHlslOffsets(CompileOptionsHandle options, byte hlsl_offsets);

    [NativeName("shaderc_compile_options_set_hlsl_offsets")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
    void CompileOptionsSetHlslOffsets(CompileOptionsHandle options, MaybeBool<byte> hlsl_offsets);

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
    )]
    void CompileOptionsSetHlslRegisterSetAndBinding(
        CompileOptionsHandle options,
        sbyte* reg,
        sbyte* set,
        sbyte* binding
    );

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
    )]
    void CompileOptionsSetHlslRegisterSetAndBinding(
        CompileOptionsHandle options,
        Ref<sbyte> reg,
        Ref<sbyte> set,
        Ref<sbyte> binding
    );

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
    )]
    void CompileOptionsSetHlslRegisterSetAndBindingForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        sbyte* reg,
        sbyte* set,
        sbyte* binding
    );

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
    )]
    void CompileOptionsSetHlslRegisterSetAndBindingForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        Ref<sbyte> reg,
        Ref<sbyte> set,
        Ref<sbyte> binding
    );

    [NativeName("shaderc_compile_options_set_include_callbacks")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_include_callbacks")]
    void CompileOptionsSetIncludeCallbacks(
        CompileOptionsHandle options,
        IncludeResolveFn resolver,
        IncludeResultReleaseFn result_releaser,
        void* user_data
    );

    [NativeName("shaderc_compile_options_set_include_callbacks")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_include_callbacks")]
    void CompileOptionsSetIncludeCallbacks(
        CompileOptionsHandle options,
        IncludeResolveFn resolver,
        IncludeResultReleaseFn result_releaser,
        Ref user_data
    );

    [NativeName("shaderc_compile_options_set_invert_y")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
    void CompileOptionsSetInvertY(CompileOptionsHandle options, byte enable);

    [NativeName("shaderc_compile_options_set_invert_y")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
    void CompileOptionsSetInvertY(CompileOptionsHandle options, MaybeBool<byte> enable);

    [NativeName("shaderc_compile_options_set_limit")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_limit")]
    void CompileOptionsSetLimit(CompileOptionsHandle options, Limit limit, int value);

    [NativeName("shaderc_compile_options_set_max_id_bound")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_max_id_bound")]
    void CompileOptionsSetMaxIdBound(CompileOptionsHandle options, uint max_id_bound);

    [NativeName("shaderc_compile_options_set_nan_clamp")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
    void CompileOptionsSetNanClamp(CompileOptionsHandle options, byte enable);

    [NativeName("shaderc_compile_options_set_nan_clamp")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
    void CompileOptionsSetNanClamp(CompileOptionsHandle options, MaybeBool<byte> enable);

    [NativeName("shaderc_compile_options_set_optimization_level")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_optimization_level"
    )]
    void CompileOptionsSetOptimizationLevel(CompileOptionsHandle options, OptimizationLevel level);

    [NativeName("shaderc_compile_options_set_preserve_bindings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_preserve_bindings")]
    void CompileOptionsSetPreserveBindings(CompileOptionsHandle options, byte preserve_bindings);

    [NativeName("shaderc_compile_options_set_preserve_bindings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_preserve_bindings")]
    void CompileOptionsSetPreserveBindings(
        CompileOptionsHandle options,
        MaybeBool<byte> preserve_bindings
    );

    [NativeName("shaderc_compile_options_set_source_language")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_source_language")]
    void CompileOptionsSetSourceLanguage(CompileOptionsHandle options, SourceLanguage lang);

    [NativeName("shaderc_compile_options_set_suppress_warnings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_suppress_warnings")]
    void CompileOptionsSetSuppressWarnings(CompileOptionsHandle options);

    [NativeName("shaderc_compile_options_set_target_env")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_env")]
    void CompileOptionsSetTargetEnv(CompileOptionsHandle options, TargetEnv target, uint version);

    [NativeName("shaderc_compile_options_set_target_spirv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_spirv")]
    void CompileOptionsSetTargetSpirv(CompileOptionsHandle options, SpirvVersion version);

    [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
    )]
    void CompileOptionsSetVulkanRulesRelaxed(CompileOptionsHandle options, byte enable);

    [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
    )]
    void CompileOptionsSetVulkanRulesRelaxed(CompileOptionsHandle options, MaybeBool<byte> enable);

    [NativeName("shaderc_compile_options_set_warnings_as_errors")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_warnings_as_errors"
    )]
    void CompileOptionsSetWarningsAsErrors(CompileOptionsHandle options);

    [NativeName("shaderc_compiler_initialize")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_initialize")]
    CompilerHandle CompilerInitialize();

    [NativeName("shaderc_compiler_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_release")]
    void CompilerRelease(CompilerHandle param0);

    [NativeName("shaderc_get_spv_version")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
    void GetSpvVersion(uint* version, uint* revision);

    [NativeName("shaderc_get_spv_version")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
    void GetSpvVersion(Ref<uint> version, Ref<uint> revision);

    [NativeName("shaderc_parse_version_profile")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
    byte ParseVersionProfile(sbyte* str, int* version, Profile* profile);

    [NativeName("shaderc_parse_version_profile")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
    MaybeBool<byte> ParseVersionProfile(Ref<sbyte> str, Ref<int> version, Ref<Profile> profile);

    [NativeName("shaderc_result_get_bytes")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
    Ptr<sbyte> ResultGetBytes(CompilationResultHandle result);

    [NativeName("shaderc_result_get_bytes")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
    sbyte* ResultGetBytesRaw(CompilationResultHandle result);

    [NativeName("shaderc_result_get_compilation_status")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_compilation_status")]
    CompilationStatus ResultGetCompilationStatus(CompilationResultHandle param0);

    [NativeName("shaderc_result_get_error_message")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
    Ptr<sbyte> ResultGetErrorMessage(CompilationResultHandle result);

    [NativeName("shaderc_result_get_error_message")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
    sbyte* ResultGetErrorMessageRaw(CompilationResultHandle result);

    [NativeName("shaderc_result_get_length")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_length")]
    nuint ResultGetLength(CompilationResultHandle result);

    [NativeName("shaderc_result_get_num_errors")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_errors")]
    nuint ResultGetNumErrors(CompilationResultHandle result);

    [NativeName("shaderc_result_get_num_warnings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_warnings")]
    nuint ResultGetNumWarnings(CompilationResultHandle result);

    [NativeName("shaderc_result_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_release")]
    void ResultRelease(CompilationResultHandle result);
}
