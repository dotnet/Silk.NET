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

public unsafe partial class Shaderc : IShaderc, IShaderc.Static
{
    public partial class DllImport : IShaderc.Static
    {
        [NativeName("shaderc_assemble_into_spv")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_assemble_into_spv"
        )]
        public static extern CompilationResultHandle AssembleIntoSpv(
            CompilerHandle compiler,
            sbyte* source_assembly,
            nuint source_assembly_size,
            CompileOptionsHandle additional_options
        );

        [NativeName("shaderc_assemble_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle AssembleIntoSpv(
            CompilerHandle compiler,
            Ref<sbyte> source_assembly,
            nuint source_assembly_size,
            CompileOptionsHandle additional_options
        )
        {
            fixed (sbyte* __dsl_source_assembly = source_assembly)
            {
                return (CompilationResultHandle)AssembleIntoSpv(
                    compiler,
                    __dsl_source_assembly,
                    source_assembly_size,
                    additional_options
                );
            }
        }

        [NativeName("shaderc_compile_into_preprocessed_text")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_into_preprocessed_text"
        )]
        public static extern CompilationResultHandle CompileIntoPreprocessedText(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoPreprocessedText(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        )
        {
            fixed (sbyte* __dsl_entry_point_name = entry_point_name)
            fixed (sbyte* __dsl_input_file_name = input_file_name)
            fixed (sbyte* __dsl_source_text = source_text)
            {
                return (CompilationResultHandle)CompileIntoPreprocessedText(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
            }
        }

        [NativeName("shaderc_compile_into_spv")]
        [DllImport("shaderc_shared", ExactSpelling = true, EntryPoint = "shaderc_compile_into_spv")]
        public static extern CompilationResultHandle CompileIntoSpv(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoSpv(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        )
        {
            fixed (sbyte* __dsl_entry_point_name = entry_point_name)
            fixed (sbyte* __dsl_input_file_name = input_file_name)
            fixed (sbyte* __dsl_source_text = source_text)
            {
                return (CompilationResultHandle)CompileIntoSpv(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
            }
        }

        [NativeName("shaderc_compile_into_spv_assembly")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_into_spv_assembly"
        )]
        public static extern CompilationResultHandle CompileIntoSpvAssembly(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoSpvAssembly(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        )
        {
            fixed (sbyte* __dsl_entry_point_name = entry_point_name)
            fixed (sbyte* __dsl_input_file_name = input_file_name)
            fixed (sbyte* __dsl_source_text = source_text)
            {
                return (CompilationResultHandle)CompileIntoSpvAssembly(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
            }
        }

        [NativeName("shaderc_compile_options_add_macro_definition")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_add_macro_definition"
        )]
        public static extern void CompileOptionsAddMacroDefinition(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsAddMacroDefinition(
            CompileOptionsHandle options,
            Ref<sbyte> name,
            nuint name_length,
            Ref<sbyte> value,
            nuint value_length
        )
        {
            fixed (sbyte* __dsl_value = value)
            fixed (sbyte* __dsl_name = name)
            {
                CompileOptionsAddMacroDefinition(
                    options,
                    __dsl_name,
                    name_length,
                    __dsl_value,
                    value_length
                );
            }
        }

        [NativeName("shaderc_compile_options_clone")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_clone"
        )]
        public static extern CompileOptionsHandle CompileOptionsClone(CompileOptionsHandle options);

        [NativeName("shaderc_compile_options_initialize")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_initialize"
        )]
        public static extern CompileOptionsHandle CompileOptionsInitialize();

        [NativeName("shaderc_compile_options_release")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_release"
        )]
        public static extern void CompileOptionsRelease(CompileOptionsHandle options);

        [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
        )]
        public static extern void CompileOptionsSetAutoBindUniforms(
            CompileOptionsHandle options,
            byte auto_bind
        );

        [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
        )]
        public static void CompileOptionsSetAutoBindUniforms(
            CompileOptionsHandle options,
            MaybeBool<byte> auto_bind
        ) => CompileOptionsSetAutoBindUniforms(options, (byte)auto_bind);

        [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
        )]
        public static extern void CompileOptionsSetAutoCombinedImageSampler(
            CompileOptionsHandle options,
            byte upgrade
        );

        [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
        )]
        public static void CompileOptionsSetAutoCombinedImageSampler(
            CompileOptionsHandle options,
            MaybeBool<byte> upgrade
        ) => CompileOptionsSetAutoCombinedImageSampler(options, (byte)upgrade);

        [NativeName("shaderc_compile_options_set_auto_map_locations")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_auto_map_locations"
        )]
        public static extern void CompileOptionsSetAutoMapLocations(
            CompileOptionsHandle options,
            byte auto_map
        );

        [NativeName("shaderc_compile_options_set_auto_map_locations")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_map_locations"
        )]
        public static void CompileOptionsSetAutoMapLocations(
            CompileOptionsHandle options,
            MaybeBool<byte> auto_map
        ) => CompileOptionsSetAutoMapLocations(options, (byte)auto_map);

        [NativeName("shaderc_compile_options_set_binding_base")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_binding_base"
        )]
        public static extern void CompileOptionsSetBindingBase(
            CompileOptionsHandle options,
            UniformKind kind,
            uint @base
        );

        [NativeName("shaderc_compile_options_set_binding_base_for_stage")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_binding_base_for_stage"
        )]
        public static extern void CompileOptionsSetBindingBaseForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            UniformKind kind,
            uint @base
        );

        [NativeName("shaderc_compile_options_set_forced_version_profile")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_forced_version_profile"
        )]
        public static extern void CompileOptionsSetForcedVersionProfile(
            CompileOptionsHandle options,
            int version,
            Profile profile
        );

        [NativeName("shaderc_compile_options_set_generate_debug_info")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_generate_debug_info"
        )]
        public static extern void CompileOptionsSetGenerateDebugInfo(CompileOptionsHandle options);

        [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_info")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_info"
        )]
        public static extern void CompileOptionsSetGenerateNonsemanticDebugInfo(
            CompileOptionsHandle options
        );

        [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_source")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_source"
        )]
        public static extern void CompileOptionsSetGenerateNonsemanticDebugSource(
            CompileOptionsHandle options
        );

        [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types"
        )]
        public static extern void CompileOptionsSetHlsl16BitTypes(
            CompileOptionsHandle options,
            byte enable
        );

        [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types"
        )]
        public static void CompileOptionsSetHlsl16BitTypes(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => CompileOptionsSetHlsl16BitTypes(options, (byte)enable);

        [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
        )]
        public static extern void CompileOptionsSetHlslFunctionality1(
            CompileOptionsHandle options,
            byte enable
        );

        [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
        )]
        public static void CompileOptionsSetHlslFunctionality1(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => CompileOptionsSetHlslFunctionality1(options, (byte)enable);

        [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping"
        )]
        public static extern void CompileOptionsSetHlslIoMapping(
            CompileOptionsHandle options,
            byte hlsl_iomap
        );

        [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping"
        )]
        public static void CompileOptionsSetHlslIoMapping(
            CompileOptionsHandle options,
            MaybeBool<byte> hlsl_iomap
        ) => CompileOptionsSetHlslIoMapping(options, (byte)hlsl_iomap);

        [NativeName("shaderc_compile_options_set_hlsl_offsets")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_hlsl_offsets"
        )]
        public static extern void CompileOptionsSetHlslOffsets(
            CompileOptionsHandle options,
            byte hlsl_offsets
        );

        [NativeName("shaderc_compile_options_set_hlsl_offsets")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
        public static void CompileOptionsSetHlslOffsets(
            CompileOptionsHandle options,
            MaybeBool<byte> hlsl_offsets
        ) => CompileOptionsSetHlslOffsets(options, (byte)hlsl_offsets);

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
        )]
        public static extern void CompileOptionsSetHlslRegisterSetAndBinding(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslRegisterSetAndBinding(
            CompileOptionsHandle options,
            Ref<sbyte> reg,
            Ref<sbyte> set,
            Ref<sbyte> binding
        )
        {
            fixed (sbyte* __dsl_binding = binding)
            fixed (sbyte* __dsl_set = set)
            fixed (sbyte* __dsl_reg = reg)
            {
                CompileOptionsSetHlslRegisterSetAndBinding(
                    options,
                    __dsl_reg,
                    __dsl_set,
                    __dsl_binding
                );
            }
        }

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
        )]
        public static extern void CompileOptionsSetHlslRegisterSetAndBindingForStage(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslRegisterSetAndBindingForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            Ref<sbyte> reg,
            Ref<sbyte> set,
            Ref<sbyte> binding
        )
        {
            fixed (sbyte* __dsl_binding = binding)
            fixed (sbyte* __dsl_set = set)
            fixed (sbyte* __dsl_reg = reg)
            {
                CompileOptionsSetHlslRegisterSetAndBindingForStage(
                    options,
                    shader_kind,
                    __dsl_reg,
                    __dsl_set,
                    __dsl_binding
                );
            }
        }

        [NativeName("shaderc_compile_options_set_include_callbacks")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_include_callbacks"
        )]
        public static extern void CompileOptionsSetIncludeCallbacks(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetIncludeCallbacks(
            CompileOptionsHandle options,
            IncludeResolveFn resolver,
            IncludeResultReleaseFn result_releaser,
            Ref user_data
        )
        {
            fixed (void* __dsl_user_data = user_data)
            {
                CompileOptionsSetIncludeCallbacks(
                    options,
                    resolver,
                    result_releaser,
                    __dsl_user_data
                );
            }
        }

        [NativeName("shaderc_compile_options_set_invert_y")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_invert_y"
        )]
        public static extern void CompileOptionsSetInvertY(
            CompileOptionsHandle options,
            byte enable
        );

        [NativeName("shaderc_compile_options_set_invert_y")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
        public static void CompileOptionsSetInvertY(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => CompileOptionsSetInvertY(options, (byte)enable);

        [NativeName("shaderc_compile_options_set_limit")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_limit"
        )]
        public static extern void CompileOptionsSetLimit(
            CompileOptionsHandle options,
            Limit limit,
            int value
        );

        [NativeName("shaderc_compile_options_set_max_id_bound")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_max_id_bound"
        )]
        public static extern void CompileOptionsSetMaxIdBound(
            CompileOptionsHandle options,
            uint max_id_bound
        );

        [NativeName("shaderc_compile_options_set_nan_clamp")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_nan_clamp"
        )]
        public static extern void CompileOptionsSetNanClamp(
            CompileOptionsHandle options,
            byte enable
        );

        [NativeName("shaderc_compile_options_set_nan_clamp")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
        public static void CompileOptionsSetNanClamp(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => CompileOptionsSetNanClamp(options, (byte)enable);

        [NativeName("shaderc_compile_options_set_optimization_level")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_optimization_level"
        )]
        public static extern void CompileOptionsSetOptimizationLevel(
            CompileOptionsHandle options,
            OptimizationLevel level
        );

        [NativeName("shaderc_compile_options_set_preserve_bindings")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_preserve_bindings"
        )]
        public static extern void CompileOptionsSetPreserveBindings(
            CompileOptionsHandle options,
            byte preserve_bindings
        );

        [NativeName("shaderc_compile_options_set_preserve_bindings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_preserve_bindings"
        )]
        public static void CompileOptionsSetPreserveBindings(
            CompileOptionsHandle options,
            MaybeBool<byte> preserve_bindings
        ) => CompileOptionsSetPreserveBindings(options, (byte)preserve_bindings);

        [NativeName("shaderc_compile_options_set_source_language")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_source_language"
        )]
        public static extern void CompileOptionsSetSourceLanguage(
            CompileOptionsHandle options,
            SourceLanguage lang
        );

        [NativeName("shaderc_compile_options_set_suppress_warnings")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_suppress_warnings"
        )]
        public static extern void CompileOptionsSetSuppressWarnings(CompileOptionsHandle options);

        [NativeName("shaderc_compile_options_set_target_env")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_target_env"
        )]
        public static extern void CompileOptionsSetTargetEnv(
            CompileOptionsHandle options,
            TargetEnv target,
            uint version
        );

        [NativeName("shaderc_compile_options_set_target_spirv")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_target_spirv"
        )]
        public static extern void CompileOptionsSetTargetSpirv(
            CompileOptionsHandle options,
            SpirvVersion version
        );

        [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
        )]
        public static extern void CompileOptionsSetVulkanRulesRelaxed(
            CompileOptionsHandle options,
            byte enable
        );

        [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
        )]
        public static void CompileOptionsSetVulkanRulesRelaxed(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => CompileOptionsSetVulkanRulesRelaxed(options, (byte)enable);

        [NativeName("shaderc_compile_options_set_warnings_as_errors")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compile_options_set_warnings_as_errors"
        )]
        public static extern void CompileOptionsSetWarningsAsErrors(CompileOptionsHandle options);

        [NativeName("shaderc_compiler_initialize")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_compiler_initialize"
        )]
        public static extern CompilerHandle CompilerInitialize();

        [NativeName("shaderc_compiler_release")]
        [DllImport("shaderc_shared", ExactSpelling = true, EntryPoint = "shaderc_compiler_release")]
        public static extern void CompilerRelease(CompilerHandle param0);

        [NativeName("shaderc_get_spv_version")]
        [DllImport("shaderc_shared", ExactSpelling = true, EntryPoint = "shaderc_get_spv_version")]
        public static extern void GetSpvVersion(uint* version, uint* revision);

        [NativeName("shaderc_get_spv_version")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetSpvVersion(Ref<uint> version, Ref<uint> revision)
        {
            fixed (uint* __dsl_revision = revision)
            fixed (uint* __dsl_version = version)
            {
                GetSpvVersion(__dsl_version, __dsl_revision);
            }
        }

        [NativeName("shaderc_parse_version_profile")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_parse_version_profile"
        )]
        public static extern byte ParseVersionProfile(sbyte* str, int* version, Profile* profile);

        [NativeName("shaderc_parse_version_profile")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> ParseVersionProfile(
            Ref<sbyte> str,
            Ref<int> version,
            Ref<Profile> profile
        )
        {
            fixed (Profile* __dsl_profile = profile)
            fixed (int* __dsl_version = version)
            fixed (sbyte* __dsl_str = str)
            {
                return (MaybeBool<byte>)
                    (byte)ParseVersionProfile(__dsl_str, __dsl_version, __dsl_profile);
            }
        }

        [NativeName("shaderc_result_get_bytes")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ResultGetBytes(CompilationResultHandle result) =>
            (sbyte*)ResultGetBytesRaw(result);

        [NativeName("shaderc_result_get_bytes")]
        [DllImport("shaderc_shared", ExactSpelling = true, EntryPoint = "shaderc_result_get_bytes")]
        public static extern sbyte* ResultGetBytesRaw(CompilationResultHandle result);

        [NativeName("shaderc_result_get_compilation_status")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_result_get_compilation_status"
        )]
        public static extern CompilationStatus ResultGetCompilationStatus(
            CompilationResultHandle param0
        );

        [NativeName("shaderc_result_get_error_message")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ResultGetErrorMessage(CompilationResultHandle result) =>
            (sbyte*)ResultGetErrorMessageRaw(result);

        [NativeName("shaderc_result_get_error_message")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_result_get_error_message"
        )]
        public static extern sbyte* ResultGetErrorMessageRaw(CompilationResultHandle result);

        [NativeName("shaderc_result_get_length")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_result_get_length"
        )]
        public static extern nuint ResultGetLength(CompilationResultHandle result);

        [NativeName("shaderc_result_get_num_errors")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_result_get_num_errors"
        )]
        public static extern nuint ResultGetNumErrors(CompilationResultHandle result);

        [NativeName("shaderc_result_get_num_warnings")]
        [DllImport(
            "shaderc_shared",
            ExactSpelling = true,
            EntryPoint = "shaderc_result_get_num_warnings"
        )]
        public static extern nuint ResultGetNumWarnings(CompilationResultHandle result);

        [NativeName("shaderc_result_release")]
        [DllImport("shaderc_shared", ExactSpelling = true, EntryPoint = "shaderc_result_release")]
        public static extern void ResultRelease(CompilationResultHandle result);
    }

    public partial class StaticWrapper<T> : IShaderc
        where T : IShaderc.Static
    {
        [NativeName("shaderc_assemble_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationResultHandle AssembleIntoSpv(
            CompilerHandle compiler,
            sbyte* source_assembly,
            nuint source_assembly_size,
            CompileOptionsHandle additional_options
        ) => T.AssembleIntoSpv(compiler, source_assembly, source_assembly_size, additional_options);

        [NativeName("shaderc_assemble_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationResultHandle AssembleIntoSpv(
            CompilerHandle compiler,
            Ref<sbyte> source_assembly,
            nuint source_assembly_size,
            CompileOptionsHandle additional_options
        ) => T.AssembleIntoSpv(compiler, source_assembly, source_assembly_size, additional_options);

        [NativeName("shaderc_compile_into_preprocessed_text")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationResultHandle CompileIntoPreprocessedText(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            T.CompileIntoPreprocessedText(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_into_preprocessed_text")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationResultHandle CompileIntoPreprocessedText(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            T.CompileIntoPreprocessedText(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationResultHandle CompileIntoSpv(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            T.CompileIntoSpv(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationResultHandle CompileIntoSpv(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            T.CompileIntoSpv(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_into_spv_assembly")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationResultHandle CompileIntoSpvAssembly(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            T.CompileIntoSpvAssembly(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_into_spv_assembly")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationResultHandle CompileIntoSpvAssembly(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            T.CompileIntoSpvAssembly(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_options_add_macro_definition")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_add_macro_definition"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsAddMacroDefinition(
            CompileOptionsHandle options,
            sbyte* name,
            nuint name_length,
            sbyte* value,
            nuint value_length
        ) => T.CompileOptionsAddMacroDefinition(options, name, name_length, value, value_length);

        [NativeName("shaderc_compile_options_add_macro_definition")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_add_macro_definition"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsAddMacroDefinition(
            CompileOptionsHandle options,
            Ref<sbyte> name,
            nuint name_length,
            Ref<sbyte> value,
            nuint value_length
        ) => T.CompileOptionsAddMacroDefinition(options, name, name_length, value, value_length);

        [NativeName("shaderc_compile_options_clone")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_clone")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompileOptionsHandle CompileOptionsClone(CompileOptionsHandle options) =>
            T.CompileOptionsClone(options);

        [NativeName("shaderc_compile_options_initialize")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_initialize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompileOptionsHandle CompileOptionsInitialize() => T.CompileOptionsInitialize();

        [NativeName("shaderc_compile_options_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_release")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsRelease(CompileOptionsHandle options) =>
            T.CompileOptionsRelease(options);

        [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetAutoBindUniforms(
            CompileOptionsHandle options,
            byte auto_bind
        ) => T.CompileOptionsSetAutoBindUniforms(options, auto_bind);

        [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetAutoBindUniforms(
            CompileOptionsHandle options,
            MaybeBool<byte> auto_bind
        ) => T.CompileOptionsSetAutoBindUniforms(options, auto_bind);

        [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetAutoCombinedImageSampler(
            CompileOptionsHandle options,
            byte upgrade
        ) => T.CompileOptionsSetAutoCombinedImageSampler(options, upgrade);

        [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetAutoCombinedImageSampler(
            CompileOptionsHandle options,
            MaybeBool<byte> upgrade
        ) => T.CompileOptionsSetAutoCombinedImageSampler(options, upgrade);

        [NativeName("shaderc_compile_options_set_auto_map_locations")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_map_locations"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetAutoMapLocations(
            CompileOptionsHandle options,
            byte auto_map
        ) => T.CompileOptionsSetAutoMapLocations(options, auto_map);

        [NativeName("shaderc_compile_options_set_auto_map_locations")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_map_locations"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetAutoMapLocations(
            CompileOptionsHandle options,
            MaybeBool<byte> auto_map
        ) => T.CompileOptionsSetAutoMapLocations(options, auto_map);

        [NativeName("shaderc_compile_options_set_binding_base")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_binding_base")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetBindingBase(
            CompileOptionsHandle options,
            UniformKind kind,
            uint @base
        ) => T.CompileOptionsSetBindingBase(options, kind, @base);

        [NativeName("shaderc_compile_options_set_binding_base_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_binding_base_for_stage"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetBindingBaseForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            UniformKind kind,
            uint @base
        ) => T.CompileOptionsSetBindingBaseForStage(options, shader_kind, kind, @base);

        [NativeName("shaderc_compile_options_set_forced_version_profile")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_forced_version_profile"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetForcedVersionProfile(
            CompileOptionsHandle options,
            int version,
            Profile profile
        ) => T.CompileOptionsSetForcedVersionProfile(options, version, profile);

        [NativeName("shaderc_compile_options_set_generate_debug_info")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_debug_info"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetGenerateDebugInfo(CompileOptionsHandle options) =>
            T.CompileOptionsSetGenerateDebugInfo(options);

        [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_info")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_info"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetGenerateNonsemanticDebugInfo(CompileOptionsHandle options) =>
            T.CompileOptionsSetGenerateNonsemanticDebugInfo(options);

        [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_source")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_source"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetGenerateNonsemanticDebugSource(CompileOptionsHandle options) =>
            T.CompileOptionsSetGenerateNonsemanticDebugSource(options);

        [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlsl16BitTypes(CompileOptionsHandle options, byte enable) =>
            T.CompileOptionsSetHlsl16BitTypes(options, enable);

        [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlsl16BitTypes(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => T.CompileOptionsSetHlsl16BitTypes(options, enable);

        [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslFunctionality1(
            CompileOptionsHandle options,
            byte enable
        ) => T.CompileOptionsSetHlslFunctionality1(options, enable);

        [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslFunctionality1(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => T.CompileOptionsSetHlslFunctionality1(options, enable);

        [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslIoMapping(CompileOptionsHandle options, byte hlsl_iomap) =>
            T.CompileOptionsSetHlslIoMapping(options, hlsl_iomap);

        [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslIoMapping(
            CompileOptionsHandle options,
            MaybeBool<byte> hlsl_iomap
        ) => T.CompileOptionsSetHlslIoMapping(options, hlsl_iomap);

        [NativeName("shaderc_compile_options_set_hlsl_offsets")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslOffsets(CompileOptionsHandle options, byte hlsl_offsets) =>
            T.CompileOptionsSetHlslOffsets(options, hlsl_offsets);

        [NativeName("shaderc_compile_options_set_hlsl_offsets")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslOffsets(
            CompileOptionsHandle options,
            MaybeBool<byte> hlsl_offsets
        ) => T.CompileOptionsSetHlslOffsets(options, hlsl_offsets);

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslRegisterSetAndBinding(
            CompileOptionsHandle options,
            sbyte* reg,
            sbyte* set,
            sbyte* binding
        ) => T.CompileOptionsSetHlslRegisterSetAndBinding(options, reg, set, binding);

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslRegisterSetAndBinding(
            CompileOptionsHandle options,
            Ref<sbyte> reg,
            Ref<sbyte> set,
            Ref<sbyte> binding
        ) => T.CompileOptionsSetHlslRegisterSetAndBinding(options, reg, set, binding);

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslRegisterSetAndBindingForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            sbyte* reg,
            sbyte* set,
            sbyte* binding
        ) =>
            T.CompileOptionsSetHlslRegisterSetAndBindingForStage(
                options,
                shader_kind,
                reg,
                set,
                binding
            );

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetHlslRegisterSetAndBindingForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            Ref<sbyte> reg,
            Ref<sbyte> set,
            Ref<sbyte> binding
        ) =>
            T.CompileOptionsSetHlslRegisterSetAndBindingForStage(
                options,
                shader_kind,
                reg,
                set,
                binding
            );

        [NativeName("shaderc_compile_options_set_include_callbacks")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_include_callbacks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetIncludeCallbacks(
            CompileOptionsHandle options,
            IncludeResolveFn resolver,
            IncludeResultReleaseFn result_releaser,
            void* user_data
        ) => T.CompileOptionsSetIncludeCallbacks(options, resolver, result_releaser, user_data);

        [NativeName("shaderc_compile_options_set_include_callbacks")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_include_callbacks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetIncludeCallbacks(
            CompileOptionsHandle options,
            IncludeResolveFn resolver,
            IncludeResultReleaseFn result_releaser,
            Ref user_data
        ) => T.CompileOptionsSetIncludeCallbacks(options, resolver, result_releaser, user_data);

        [NativeName("shaderc_compile_options_set_invert_y")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetInvertY(CompileOptionsHandle options, byte enable) =>
            T.CompileOptionsSetInvertY(options, enable);

        [NativeName("shaderc_compile_options_set_invert_y")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetInvertY(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => T.CompileOptionsSetInvertY(options, enable);

        [NativeName("shaderc_compile_options_set_limit")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_limit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetLimit(CompileOptionsHandle options, Limit limit, int value) =>
            T.CompileOptionsSetLimit(options, limit, value);

        [NativeName("shaderc_compile_options_set_max_id_bound")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_max_id_bound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetMaxIdBound(CompileOptionsHandle options, uint max_id_bound) =>
            T.CompileOptionsSetMaxIdBound(options, max_id_bound);

        [NativeName("shaderc_compile_options_set_nan_clamp")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetNanClamp(CompileOptionsHandle options, byte enable) =>
            T.CompileOptionsSetNanClamp(options, enable);

        [NativeName("shaderc_compile_options_set_nan_clamp")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetNanClamp(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => T.CompileOptionsSetNanClamp(options, enable);

        [NativeName("shaderc_compile_options_set_optimization_level")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_optimization_level"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetOptimizationLevel(
            CompileOptionsHandle options,
            OptimizationLevel level
        ) => T.CompileOptionsSetOptimizationLevel(options, level);

        [NativeName("shaderc_compile_options_set_preserve_bindings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_preserve_bindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetPreserveBindings(
            CompileOptionsHandle options,
            byte preserve_bindings
        ) => T.CompileOptionsSetPreserveBindings(options, preserve_bindings);

        [NativeName("shaderc_compile_options_set_preserve_bindings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_preserve_bindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetPreserveBindings(
            CompileOptionsHandle options,
            MaybeBool<byte> preserve_bindings
        ) => T.CompileOptionsSetPreserveBindings(options, preserve_bindings);

        [NativeName("shaderc_compile_options_set_source_language")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_source_language"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetSourceLanguage(
            CompileOptionsHandle options,
            SourceLanguage lang
        ) => T.CompileOptionsSetSourceLanguage(options, lang);

        [NativeName("shaderc_compile_options_set_suppress_warnings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_suppress_warnings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetSuppressWarnings(CompileOptionsHandle options) =>
            T.CompileOptionsSetSuppressWarnings(options);

        [NativeName("shaderc_compile_options_set_target_env")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_env")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetTargetEnv(
            CompileOptionsHandle options,
            TargetEnv target,
            uint version
        ) => T.CompileOptionsSetTargetEnv(options, target, version);

        [NativeName("shaderc_compile_options_set_target_spirv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetTargetSpirv(
            CompileOptionsHandle options,
            SpirvVersion version
        ) => T.CompileOptionsSetTargetSpirv(options, version);

        [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetVulkanRulesRelaxed(
            CompileOptionsHandle options,
            byte enable
        ) => T.CompileOptionsSetVulkanRulesRelaxed(options, enable);

        [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetVulkanRulesRelaxed(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => T.CompileOptionsSetVulkanRulesRelaxed(options, enable);

        [NativeName("shaderc_compile_options_set_warnings_as_errors")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_warnings_as_errors"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompileOptionsSetWarningsAsErrors(CompileOptionsHandle options) =>
            T.CompileOptionsSetWarningsAsErrors(options);

        [NativeName("shaderc_compiler_initialize")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_initialize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilerHandle CompilerInitialize() => T.CompilerInitialize();

        [NativeName("shaderc_compiler_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_release")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerRelease(CompilerHandle param0) => T.CompilerRelease(param0);

        [NativeName("shaderc_get_spv_version")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetSpvVersion(uint* version, uint* revision) =>
            T.GetSpvVersion(version, revision);

        [NativeName("shaderc_get_spv_version")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetSpvVersion(Ref<uint> version, Ref<uint> revision) =>
            T.GetSpvVersion(version, revision);

        [NativeName("shaderc_parse_version_profile")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte ParseVersionProfile(sbyte* str, int* version, Profile* profile) =>
            T.ParseVersionProfile(str, version, profile);

        [NativeName("shaderc_parse_version_profile")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> ParseVersionProfile(
            Ref<sbyte> str,
            Ref<int> version,
            Ref<Profile> profile
        ) => T.ParseVersionProfile(str, version, profile);

        [NativeName("shaderc_result_get_bytes")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> ResultGetBytes(CompilationResultHandle result) =>
            T.ResultGetBytes(result);

        [NativeName("shaderc_result_get_bytes")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* ResultGetBytesRaw(CompilationResultHandle result) =>
            T.ResultGetBytesRaw(result);

        [NativeName("shaderc_result_get_compilation_status")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_compilation_status")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CompilationStatus ResultGetCompilationStatus(CompilationResultHandle param0) =>
            T.ResultGetCompilationStatus(param0);

        [NativeName("shaderc_result_get_error_message")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> ResultGetErrorMessage(CompilationResultHandle result) =>
            T.ResultGetErrorMessage(result);

        [NativeName("shaderc_result_get_error_message")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* ResultGetErrorMessageRaw(CompilationResultHandle result) =>
            T.ResultGetErrorMessageRaw(result);

        [NativeName("shaderc_result_get_length")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public nuint ResultGetLength(CompilationResultHandle result) => T.ResultGetLength(result);

        [NativeName("shaderc_result_get_num_errors")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_errors")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public nuint ResultGetNumErrors(CompilationResultHandle result) =>
            T.ResultGetNumErrors(result);

        [NativeName("shaderc_result_get_num_warnings")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_warnings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public nuint ResultGetNumWarnings(CompilationResultHandle result) =>
            T.ResultGetNumWarnings(result);

        [NativeName("shaderc_result_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_release")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ResultRelease(CompilationResultHandle result) => T.ResultRelease(result);
    }

    public partial class ThisThread
    {
        [NativeName("shaderc_assemble_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle AssembleIntoSpv(
            CompilerHandle compiler,
            sbyte* source_assembly,
            nuint source_assembly_size,
            CompileOptionsHandle additional_options
        ) =>
            Underlying.Value!.AssembleIntoSpv(
                compiler,
                source_assembly,
                source_assembly_size,
                additional_options
            );

        [NativeName("shaderc_assemble_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle AssembleIntoSpv(
            CompilerHandle compiler,
            Ref<sbyte> source_assembly,
            nuint source_assembly_size,
            CompileOptionsHandle additional_options
        )
        {
            fixed (sbyte* __dsl_source_assembly = source_assembly)
            {
                return (CompilationResultHandle)AssembleIntoSpv(
                    compiler,
                    __dsl_source_assembly,
                    source_assembly_size,
                    additional_options
                );
            }
        }

        [NativeName("shaderc_compile_into_preprocessed_text")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoPreprocessedText(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            Underlying.Value!.CompileIntoPreprocessedText(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_into_preprocessed_text")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoPreprocessedText(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        )
        {
            fixed (sbyte* __dsl_entry_point_name = entry_point_name)
            fixed (sbyte* __dsl_input_file_name = input_file_name)
            fixed (sbyte* __dsl_source_text = source_text)
            {
                return (CompilationResultHandle)CompileIntoPreprocessedText(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
            }
        }

        [NativeName("shaderc_compile_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoSpv(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            Underlying.Value!.CompileIntoSpv(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_into_spv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoSpv(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        )
        {
            fixed (sbyte* __dsl_entry_point_name = entry_point_name)
            fixed (sbyte* __dsl_input_file_name = input_file_name)
            fixed (sbyte* __dsl_source_text = source_text)
            {
                return (CompilationResultHandle)CompileIntoSpv(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
            }
        }

        [NativeName("shaderc_compile_into_spv_assembly")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoSpvAssembly(
            CompilerHandle compiler,
            sbyte* source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            sbyte* input_file_name,
            sbyte* entry_point_name,
            CompileOptionsHandle additional_options
        ) =>
            Underlying.Value!.CompileIntoSpvAssembly(
                compiler,
                source_text,
                source_text_size,
                shader_kind,
                input_file_name,
                entry_point_name,
                additional_options
            );

        [NativeName("shaderc_compile_into_spv_assembly")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationResultHandle CompileIntoSpvAssembly(
            CompilerHandle compiler,
            Ref<sbyte> source_text,
            nuint source_text_size,
            ShaderKind shader_kind,
            Ref<sbyte> input_file_name,
            Ref<sbyte> entry_point_name,
            CompileOptionsHandle additional_options
        )
        {
            fixed (sbyte* __dsl_entry_point_name = entry_point_name)
            fixed (sbyte* __dsl_input_file_name = input_file_name)
            fixed (sbyte* __dsl_source_text = source_text)
            {
                return (CompilationResultHandle)CompileIntoSpvAssembly(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
            }
        }

        [NativeName("shaderc_compile_options_add_macro_definition")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_add_macro_definition"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsAddMacroDefinition(
            CompileOptionsHandle options,
            sbyte* name,
            nuint name_length,
            sbyte* value,
            nuint value_length
        ) =>
            Underlying.Value!.CompileOptionsAddMacroDefinition(
                options,
                name,
                name_length,
                value,
                value_length
            );

        [NativeName("shaderc_compile_options_add_macro_definition")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_add_macro_definition"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsAddMacroDefinition(
            CompileOptionsHandle options,
            Ref<sbyte> name,
            nuint name_length,
            Ref<sbyte> value,
            nuint value_length
        )
        {
            fixed (sbyte* __dsl_value = value)
            fixed (sbyte* __dsl_name = name)
            {
                CompileOptionsAddMacroDefinition(
                    options,
                    __dsl_name,
                    name_length,
                    __dsl_value,
                    value_length
                );
            }
        }

        [NativeName("shaderc_compile_options_clone")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_clone")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompileOptionsHandle CompileOptionsClone(CompileOptionsHandle options) =>
            Underlying.Value!.CompileOptionsClone(options);

        [NativeName("shaderc_compile_options_initialize")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_initialize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompileOptionsHandle CompileOptionsInitialize() =>
            Underlying.Value!.CompileOptionsInitialize();

        [NativeName("shaderc_compile_options_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_release")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsRelease(CompileOptionsHandle options) =>
            Underlying.Value!.CompileOptionsRelease(options);

        [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetAutoBindUniforms(
            CompileOptionsHandle options,
            byte auto_bind
        ) => Underlying.Value!.CompileOptionsSetAutoBindUniforms(options, auto_bind);

        [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetAutoBindUniforms(
            CompileOptionsHandle options,
            MaybeBool<byte> auto_bind
        ) => Underlying.Value!.CompileOptionsSetAutoBindUniforms(options, auto_bind);

        [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetAutoCombinedImageSampler(
            CompileOptionsHandle options,
            byte upgrade
        ) => Underlying.Value!.CompileOptionsSetAutoCombinedImageSampler(options, upgrade);

        [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetAutoCombinedImageSampler(
            CompileOptionsHandle options,
            MaybeBool<byte> upgrade
        ) => Underlying.Value!.CompileOptionsSetAutoCombinedImageSampler(options, upgrade);

        [NativeName("shaderc_compile_options_set_auto_map_locations")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_map_locations"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetAutoMapLocations(
            CompileOptionsHandle options,
            byte auto_map
        ) => Underlying.Value!.CompileOptionsSetAutoMapLocations(options, auto_map);

        [NativeName("shaderc_compile_options_set_auto_map_locations")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_auto_map_locations"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetAutoMapLocations(
            CompileOptionsHandle options,
            MaybeBool<byte> auto_map
        ) => Underlying.Value!.CompileOptionsSetAutoMapLocations(options, auto_map);

        [NativeName("shaderc_compile_options_set_binding_base")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_binding_base")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetBindingBase(
            CompileOptionsHandle options,
            UniformKind kind,
            uint @base
        ) => Underlying.Value!.CompileOptionsSetBindingBase(options, kind, @base);

        [NativeName("shaderc_compile_options_set_binding_base_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_binding_base_for_stage"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetBindingBaseForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            UniformKind kind,
            uint @base
        ) =>
            Underlying.Value!.CompileOptionsSetBindingBaseForStage(
                options,
                shader_kind,
                kind,
                @base
            );

        [NativeName("shaderc_compile_options_set_forced_version_profile")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_forced_version_profile"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetForcedVersionProfile(
            CompileOptionsHandle options,
            int version,
            Profile profile
        ) => Underlying.Value!.CompileOptionsSetForcedVersionProfile(options, version, profile);

        [NativeName("shaderc_compile_options_set_generate_debug_info")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_debug_info"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetGenerateDebugInfo(CompileOptionsHandle options) =>
            Underlying.Value!.CompileOptionsSetGenerateDebugInfo(options);

        [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_info")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_info"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetGenerateNonsemanticDebugInfo(
            CompileOptionsHandle options
        ) => Underlying.Value!.CompileOptionsSetGenerateNonsemanticDebugInfo(options);

        [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_source")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_source"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetGenerateNonsemanticDebugSource(
            CompileOptionsHandle options
        ) => Underlying.Value!.CompileOptionsSetGenerateNonsemanticDebugSource(options);

        [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlsl16BitTypes(
            CompileOptionsHandle options,
            byte enable
        ) => Underlying.Value!.CompileOptionsSetHlsl16BitTypes(options, enable);

        [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlsl16BitTypes(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => Underlying.Value!.CompileOptionsSetHlsl16BitTypes(options, enable);

        [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslFunctionality1(
            CompileOptionsHandle options,
            byte enable
        ) => Underlying.Value!.CompileOptionsSetHlslFunctionality1(options, enable);

        [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslFunctionality1(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => Underlying.Value!.CompileOptionsSetHlslFunctionality1(options, enable);

        [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslIoMapping(
            CompileOptionsHandle options,
            byte hlsl_iomap
        ) => Underlying.Value!.CompileOptionsSetHlslIoMapping(options, hlsl_iomap);

        [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslIoMapping(
            CompileOptionsHandle options,
            MaybeBool<byte> hlsl_iomap
        ) => Underlying.Value!.CompileOptionsSetHlslIoMapping(options, hlsl_iomap);

        [NativeName("shaderc_compile_options_set_hlsl_offsets")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslOffsets(
            CompileOptionsHandle options,
            byte hlsl_offsets
        ) => Underlying.Value!.CompileOptionsSetHlslOffsets(options, hlsl_offsets);

        [NativeName("shaderc_compile_options_set_hlsl_offsets")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslOffsets(
            CompileOptionsHandle options,
            MaybeBool<byte> hlsl_offsets
        ) => Underlying.Value!.CompileOptionsSetHlslOffsets(options, hlsl_offsets);

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslRegisterSetAndBinding(
            CompileOptionsHandle options,
            sbyte* reg,
            sbyte* set,
            sbyte* binding
        ) =>
            Underlying.Value!.CompileOptionsSetHlslRegisterSetAndBinding(
                options,
                reg,
                set,
                binding
            );

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslRegisterSetAndBinding(
            CompileOptionsHandle options,
            Ref<sbyte> reg,
            Ref<sbyte> set,
            Ref<sbyte> binding
        )
        {
            fixed (sbyte* __dsl_binding = binding)
            fixed (sbyte* __dsl_set = set)
            fixed (sbyte* __dsl_reg = reg)
            {
                CompileOptionsSetHlslRegisterSetAndBinding(
                    options,
                    __dsl_reg,
                    __dsl_set,
                    __dsl_binding
                );
            }
        }

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslRegisterSetAndBindingForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            sbyte* reg,
            sbyte* set,
            sbyte* binding
        ) =>
            Underlying.Value!.CompileOptionsSetHlslRegisterSetAndBindingForStage(
                options,
                shader_kind,
                reg,
                set,
                binding
            );

        [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetHlslRegisterSetAndBindingForStage(
            CompileOptionsHandle options,
            ShaderKind shader_kind,
            Ref<sbyte> reg,
            Ref<sbyte> set,
            Ref<sbyte> binding
        )
        {
            fixed (sbyte* __dsl_binding = binding)
            fixed (sbyte* __dsl_set = set)
            fixed (sbyte* __dsl_reg = reg)
            {
                CompileOptionsSetHlslRegisterSetAndBindingForStage(
                    options,
                    shader_kind,
                    __dsl_reg,
                    __dsl_set,
                    __dsl_binding
                );
            }
        }

        [NativeName("shaderc_compile_options_set_include_callbacks")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_include_callbacks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetIncludeCallbacks(
            CompileOptionsHandle options,
            IncludeResolveFn resolver,
            IncludeResultReleaseFn result_releaser,
            void* user_data
        ) =>
            Underlying.Value!.CompileOptionsSetIncludeCallbacks(
                options,
                resolver,
                result_releaser,
                user_data
            );

        [NativeName("shaderc_compile_options_set_include_callbacks")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_include_callbacks"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetIncludeCallbacks(
            CompileOptionsHandle options,
            IncludeResolveFn resolver,
            IncludeResultReleaseFn result_releaser,
            Ref user_data
        )
        {
            fixed (void* __dsl_user_data = user_data)
            {
                CompileOptionsSetIncludeCallbacks(
                    options,
                    resolver,
                    result_releaser,
                    __dsl_user_data
                );
            }
        }

        [NativeName("shaderc_compile_options_set_invert_y")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetInvertY(CompileOptionsHandle options, byte enable) =>
            Underlying.Value!.CompileOptionsSetInvertY(options, enable);

        [NativeName("shaderc_compile_options_set_invert_y")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetInvertY(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => Underlying.Value!.CompileOptionsSetInvertY(options, enable);

        [NativeName("shaderc_compile_options_set_limit")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_limit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetLimit(
            CompileOptionsHandle options,
            Limit limit,
            int value
        ) => Underlying.Value!.CompileOptionsSetLimit(options, limit, value);

        [NativeName("shaderc_compile_options_set_max_id_bound")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_max_id_bound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetMaxIdBound(
            CompileOptionsHandle options,
            uint max_id_bound
        ) => Underlying.Value!.CompileOptionsSetMaxIdBound(options, max_id_bound);

        [NativeName("shaderc_compile_options_set_nan_clamp")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetNanClamp(CompileOptionsHandle options, byte enable) =>
            Underlying.Value!.CompileOptionsSetNanClamp(options, enable);

        [NativeName("shaderc_compile_options_set_nan_clamp")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetNanClamp(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => Underlying.Value!.CompileOptionsSetNanClamp(options, enable);

        [NativeName("shaderc_compile_options_set_optimization_level")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_optimization_level"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetOptimizationLevel(
            CompileOptionsHandle options,
            OptimizationLevel level
        ) => Underlying.Value!.CompileOptionsSetOptimizationLevel(options, level);

        [NativeName("shaderc_compile_options_set_preserve_bindings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_preserve_bindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetPreserveBindings(
            CompileOptionsHandle options,
            byte preserve_bindings
        ) => Underlying.Value!.CompileOptionsSetPreserveBindings(options, preserve_bindings);

        [NativeName("shaderc_compile_options_set_preserve_bindings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_preserve_bindings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetPreserveBindings(
            CompileOptionsHandle options,
            MaybeBool<byte> preserve_bindings
        ) => Underlying.Value!.CompileOptionsSetPreserveBindings(options, preserve_bindings);

        [NativeName("shaderc_compile_options_set_source_language")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_source_language"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetSourceLanguage(
            CompileOptionsHandle options,
            SourceLanguage lang
        ) => Underlying.Value!.CompileOptionsSetSourceLanguage(options, lang);

        [NativeName("shaderc_compile_options_set_suppress_warnings")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_suppress_warnings"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetSuppressWarnings(CompileOptionsHandle options) =>
            Underlying.Value!.CompileOptionsSetSuppressWarnings(options);

        [NativeName("shaderc_compile_options_set_target_env")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_env")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetTargetEnv(
            CompileOptionsHandle options,
            TargetEnv target,
            uint version
        ) => Underlying.Value!.CompileOptionsSetTargetEnv(options, target, version);

        [NativeName("shaderc_compile_options_set_target_spirv")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetTargetSpirv(
            CompileOptionsHandle options,
            SpirvVersion version
        ) => Underlying.Value!.CompileOptionsSetTargetSpirv(options, version);

        [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetVulkanRulesRelaxed(
            CompileOptionsHandle options,
            byte enable
        ) => Underlying.Value!.CompileOptionsSetVulkanRulesRelaxed(options, enable);

        [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetVulkanRulesRelaxed(
            CompileOptionsHandle options,
            MaybeBool<byte> enable
        ) => Underlying.Value!.CompileOptionsSetVulkanRulesRelaxed(options, enable);

        [NativeName("shaderc_compile_options_set_warnings_as_errors")]
        [NativeFunction(
            "shaderc_shared",
            EntryPoint = "shaderc_compile_options_set_warnings_as_errors"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompileOptionsSetWarningsAsErrors(CompileOptionsHandle options) =>
            Underlying.Value!.CompileOptionsSetWarningsAsErrors(options);

        [NativeName("shaderc_compiler_initialize")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_initialize")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilerHandle CompilerInitialize() => Underlying.Value!.CompilerInitialize();

        [NativeName("shaderc_compiler_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_release")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerRelease(CompilerHandle param0) =>
            Underlying.Value!.CompilerRelease(param0);

        [NativeName("shaderc_get_spv_version")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetSpvVersion(uint* version, uint* revision) =>
            Underlying.Value!.GetSpvVersion(version, revision);

        [NativeName("shaderc_get_spv_version")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetSpvVersion(Ref<uint> version, Ref<uint> revision)
        {
            fixed (uint* __dsl_revision = revision)
            fixed (uint* __dsl_version = version)
            {
                GetSpvVersion(__dsl_version, __dsl_revision);
            }
        }

        [NativeName("shaderc_parse_version_profile")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte ParseVersionProfile(sbyte* str, int* version, Profile* profile) =>
            Underlying.Value!.ParseVersionProfile(str, version, profile);

        [NativeName("shaderc_parse_version_profile")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> ParseVersionProfile(
            Ref<sbyte> str,
            Ref<int> version,
            Ref<Profile> profile
        )
        {
            fixed (Profile* __dsl_profile = profile)
            fixed (int* __dsl_version = version)
            fixed (sbyte* __dsl_str = str)
            {
                return (MaybeBool<byte>)
                    (byte)ParseVersionProfile(__dsl_str, __dsl_version, __dsl_profile);
            }
        }

        [NativeName("shaderc_result_get_bytes")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ResultGetBytes(CompilationResultHandle result) =>
            Underlying.Value!.ResultGetBytes(result);

        [NativeName("shaderc_result_get_bytes")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* ResultGetBytesRaw(CompilationResultHandle result) =>
            Underlying.Value!.ResultGetBytesRaw(result);

        [NativeName("shaderc_result_get_compilation_status")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_compilation_status")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CompilationStatus ResultGetCompilationStatus(
            CompilationResultHandle param0
        ) => Underlying.Value!.ResultGetCompilationStatus(param0);

        [NativeName("shaderc_result_get_error_message")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ResultGetErrorMessage(CompilationResultHandle result) =>
            Underlying.Value!.ResultGetErrorMessage(result);

        [NativeName("shaderc_result_get_error_message")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* ResultGetErrorMessageRaw(CompilationResultHandle result) =>
            Underlying.Value!.ResultGetErrorMessageRaw(result);

        [NativeName("shaderc_result_get_length")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_length")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static nuint ResultGetLength(CompilationResultHandle result) =>
            Underlying.Value!.ResultGetLength(result);

        [NativeName("shaderc_result_get_num_errors")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_errors")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static nuint ResultGetNumErrors(CompilationResultHandle result) =>
            Underlying.Value!.ResultGetNumErrors(result);

        [NativeName("shaderc_result_get_num_warnings")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_warnings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static nuint ResultGetNumWarnings(CompilationResultHandle result) =>
            Underlying.Value!.ResultGetNumWarnings(result);

        [NativeName("shaderc_result_release")]
        [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_release")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ResultRelease(CompilationResultHandle result) =>
            Underlying.Value!.ResultRelease(result);
    }

    [NativeName("shaderc_assemble_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationResultHandle IShaderc.AssembleIntoSpv(
        CompilerHandle compiler,
        sbyte* source_assembly,
        nuint source_assembly_size,
        CompileOptionsHandle additional_options
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
                sbyte*,
                nuint,
                CompileOptionsHandle,
                CompilationResultHandle>)(
                _slots[0] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[0] = nativeContext.LoadFunction(
                        "shaderc_assemble_into_spv",
                        "shaderc_shared"
                    )
            )
        )(compiler, source_assembly, source_assembly_size, additional_options);

    [NativeName("shaderc_assemble_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationResultHandle AssembleIntoSpv(
        CompilerHandle compiler,
        sbyte* source_assembly,
        nuint source_assembly_size,
        CompileOptionsHandle additional_options
    ) =>
        DllImport.AssembleIntoSpv(
            compiler,
            source_assembly,
            source_assembly_size,
            additional_options
        );

    [NativeName("shaderc_assemble_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationResultHandle IShaderc.AssembleIntoSpv(
        CompilerHandle compiler,
        Ref<sbyte> source_assembly,
        nuint source_assembly_size,
        CompileOptionsHandle additional_options
    )
    {
        fixed (sbyte* __dsl_source_assembly = source_assembly)
        {
            return (CompilationResultHandle)
                ((IShaderc)this).AssembleIntoSpv(
                    compiler,
                    __dsl_source_assembly,
                    source_assembly_size,
                    additional_options
                );
        }
    }

    [NativeName("shaderc_assemble_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_assemble_into_spv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationResultHandle AssembleIntoSpv(
        CompilerHandle compiler,
        Ref<sbyte> source_assembly,
        nuint source_assembly_size,
        CompileOptionsHandle additional_options
    ) =>
        DllImport.AssembleIntoSpv(
            compiler,
            source_assembly,
            source_assembly_size,
            additional_options
        );

    [NativeName("shaderc_compile_into_preprocessed_text")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationResultHandle IShaderc.CompileIntoPreprocessedText(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
                sbyte*,
                nuint,
                ShaderKind,
                sbyte*,
                sbyte*,
                CompileOptionsHandle,
                CompilationResultHandle>)(
                _slots[1] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[1] = nativeContext.LoadFunction(
                        "shaderc_compile_into_preprocessed_text",
                        "shaderc_shared"
                    )
            )
        )(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_into_preprocessed_text")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationResultHandle CompileIntoPreprocessedText(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        DllImport.CompileIntoPreprocessedText(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_into_preprocessed_text")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationResultHandle IShaderc.CompileIntoPreprocessedText(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    )
    {
        fixed (sbyte* __dsl_entry_point_name = entry_point_name)
        fixed (sbyte* __dsl_input_file_name = input_file_name)
        fixed (sbyte* __dsl_source_text = source_text)
        {
            return (CompilationResultHandle)
                ((IShaderc)this).CompileIntoPreprocessedText(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
        }
    }

    [NativeName("shaderc_compile_into_preprocessed_text")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_preprocessed_text")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationResultHandle CompileIntoPreprocessedText(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        DllImport.CompileIntoPreprocessedText(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationResultHandle IShaderc.CompileIntoSpv(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
                sbyte*,
                nuint,
                ShaderKind,
                sbyte*,
                sbyte*,
                CompileOptionsHandle,
                CompilationResultHandle>)(
                _slots[2] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[2] = nativeContext.LoadFunction(
                        "shaderc_compile_into_spv",
                        "shaderc_shared"
                    )
            )
        )(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationResultHandle CompileIntoSpv(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        DllImport.CompileIntoSpv(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationResultHandle IShaderc.CompileIntoSpv(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    )
    {
        fixed (sbyte* __dsl_entry_point_name = entry_point_name)
        fixed (sbyte* __dsl_input_file_name = input_file_name)
        fixed (sbyte* __dsl_source_text = source_text)
        {
            return (CompilationResultHandle)
                ((IShaderc)this).CompileIntoSpv(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
        }
    }

    [NativeName("shaderc_compile_into_spv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationResultHandle CompileIntoSpv(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        DllImport.CompileIntoSpv(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_into_spv_assembly")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationResultHandle IShaderc.CompileIntoSpvAssembly(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
                sbyte*,
                nuint,
                ShaderKind,
                sbyte*,
                sbyte*,
                CompileOptionsHandle,
                CompilationResultHandle>)(
                _slots[3] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[3] = nativeContext.LoadFunction(
                        "shaderc_compile_into_spv_assembly",
                        "shaderc_shared"
                    )
            )
        )(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_into_spv_assembly")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationResultHandle CompileIntoSpvAssembly(
        CompilerHandle compiler,
        sbyte* source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        sbyte* input_file_name,
        sbyte* entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        DllImport.CompileIntoSpvAssembly(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_into_spv_assembly")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationResultHandle IShaderc.CompileIntoSpvAssembly(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    )
    {
        fixed (sbyte* __dsl_entry_point_name = entry_point_name)
        fixed (sbyte* __dsl_input_file_name = input_file_name)
        fixed (sbyte* __dsl_source_text = source_text)
        {
            return (CompilationResultHandle)
                ((IShaderc)this).CompileIntoSpvAssembly(
                    compiler,
                    __dsl_source_text,
                    source_text_size,
                    shader_kind,
                    __dsl_input_file_name,
                    __dsl_entry_point_name,
                    additional_options
                );
        }
    }

    [NativeName("shaderc_compile_into_spv_assembly")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_into_spv_assembly")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationResultHandle CompileIntoSpvAssembly(
        CompilerHandle compiler,
        Ref<sbyte> source_text,
        nuint source_text_size,
        ShaderKind shader_kind,
        Ref<sbyte> input_file_name,
        Ref<sbyte> entry_point_name,
        CompileOptionsHandle additional_options
    ) =>
        DllImport.CompileIntoSpvAssembly(
            compiler,
            source_text,
            source_text_size,
            shader_kind,
            input_file_name,
            entry_point_name,
            additional_options
        );

    [NativeName("shaderc_compile_options_add_macro_definition")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_add_macro_definition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsAddMacroDefinition(
        CompileOptionsHandle options,
        sbyte* name,
        nuint name_length,
        sbyte* value,
        nuint value_length
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, sbyte*, nuint, sbyte*, nuint, void>)(
                _slots[4] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[4] = nativeContext.LoadFunction(
                        "shaderc_compile_options_add_macro_definition",
                        "shaderc_shared"
                    )
            )
        )(options, name, name_length, value, value_length);

    [NativeName("shaderc_compile_options_add_macro_definition")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_add_macro_definition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsAddMacroDefinition(
        CompileOptionsHandle options,
        sbyte* name,
        nuint name_length,
        sbyte* value,
        nuint value_length
    ) =>
        DllImport.CompileOptionsAddMacroDefinition(options, name, name_length, value, value_length);

    [NativeName("shaderc_compile_options_add_macro_definition")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_add_macro_definition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsAddMacroDefinition(
        CompileOptionsHandle options,
        Ref<sbyte> name,
        nuint name_length,
        Ref<sbyte> value,
        nuint value_length
    )
    {
        fixed (sbyte* __dsl_value = value)
        fixed (sbyte* __dsl_name = name)
        {
            ((IShaderc)this).CompileOptionsAddMacroDefinition(
                options,
                __dsl_name,
                name_length,
                __dsl_value,
                value_length
            );
        }
    }

    [NativeName("shaderc_compile_options_add_macro_definition")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_add_macro_definition")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsAddMacroDefinition(
        CompileOptionsHandle options,
        Ref<sbyte> name,
        nuint name_length,
        Ref<sbyte> value,
        nuint value_length
    ) =>
        DllImport.CompileOptionsAddMacroDefinition(options, name, name_length, value, value_length);

    [NativeName("shaderc_compile_options_clone")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_clone")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompileOptionsHandle IShaderc.CompileOptionsClone(CompileOptionsHandle options) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, CompileOptionsHandle>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction(
                        "shaderc_compile_options_clone",
                        "shaderc_shared"
                    )
            )
        )(options);

    [NativeName("shaderc_compile_options_clone")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_clone")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompileOptionsHandle CompileOptionsClone(CompileOptionsHandle options) =>
        DllImport.CompileOptionsClone(options);

    [NativeName("shaderc_compile_options_initialize")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_initialize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompileOptionsHandle IShaderc.CompileOptionsInitialize() =>
        (
            (delegate* unmanaged<CompileOptionsHandle>)(
                _slots[6] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[6] = nativeContext.LoadFunction(
                        "shaderc_compile_options_initialize",
                        "shaderc_shared"
                    )
            )
        )();

    [NativeName("shaderc_compile_options_initialize")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_initialize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompileOptionsHandle CompileOptionsInitialize() =>
        DllImport.CompileOptionsInitialize();

    [NativeName("shaderc_compile_options_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_release")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsRelease(CompileOptionsHandle options) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, void>)(
                _slots[7] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[7] = nativeContext.LoadFunction(
                        "shaderc_compile_options_release",
                        "shaderc_shared"
                    )
            )
        )(options);

    [NativeName("shaderc_compile_options_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_release")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsRelease(CompileOptionsHandle options) =>
        DllImport.CompileOptionsRelease(options);

    [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetAutoBindUniforms(CompileOptionsHandle options, byte auto_bind) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[8] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[8] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_auto_bind_uniforms",
                        "shaderc_shared"
                    )
            )
        )(options, auto_bind);

    [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetAutoBindUniforms(
        CompileOptionsHandle options,
        byte auto_bind
    ) => DllImport.CompileOptionsSetAutoBindUniforms(options, auto_bind);

    [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetAutoBindUniforms(
        CompileOptionsHandle options,
        MaybeBool<byte> auto_bind
    ) => ((IShaderc)this).CompileOptionsSetAutoBindUniforms(options, (byte)auto_bind);

    [NativeName("shaderc_compile_options_set_auto_bind_uniforms")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_bind_uniforms"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetAutoBindUniforms(
        CompileOptionsHandle options,
        MaybeBool<byte> auto_bind
    ) => DllImport.CompileOptionsSetAutoBindUniforms(options, auto_bind);

    [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetAutoCombinedImageSampler(
        CompileOptionsHandle options,
        byte upgrade
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[9] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[9] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_auto_combined_image_sampler",
                        "shaderc_shared"
                    )
            )
        )(options, upgrade);

    [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetAutoCombinedImageSampler(
        CompileOptionsHandle options,
        byte upgrade
    ) => DllImport.CompileOptionsSetAutoCombinedImageSampler(options, upgrade);

    [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetAutoCombinedImageSampler(
        CompileOptionsHandle options,
        MaybeBool<byte> upgrade
    ) => ((IShaderc)this).CompileOptionsSetAutoCombinedImageSampler(options, (byte)upgrade);

    [NativeName("shaderc_compile_options_set_auto_combined_image_sampler")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_combined_image_sampler"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetAutoCombinedImageSampler(
        CompileOptionsHandle options,
        MaybeBool<byte> upgrade
    ) => DllImport.CompileOptionsSetAutoCombinedImageSampler(options, upgrade);

    [NativeName("shaderc_compile_options_set_auto_map_locations")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_map_locations"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetAutoMapLocations(CompileOptionsHandle options, byte auto_map) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[10] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[10] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_auto_map_locations",
                        "shaderc_shared"
                    )
            )
        )(options, auto_map);

    [NativeName("shaderc_compile_options_set_auto_map_locations")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_map_locations"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetAutoMapLocations(
        CompileOptionsHandle options,
        byte auto_map
    ) => DllImport.CompileOptionsSetAutoMapLocations(options, auto_map);

    [NativeName("shaderc_compile_options_set_auto_map_locations")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_map_locations"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetAutoMapLocations(
        CompileOptionsHandle options,
        MaybeBool<byte> auto_map
    ) => ((IShaderc)this).CompileOptionsSetAutoMapLocations(options, (byte)auto_map);

    [NativeName("shaderc_compile_options_set_auto_map_locations")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_auto_map_locations"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetAutoMapLocations(
        CompileOptionsHandle options,
        MaybeBool<byte> auto_map
    ) => DllImport.CompileOptionsSetAutoMapLocations(options, auto_map);

    [NativeName("shaderc_compile_options_set_binding_base")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_binding_base")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetBindingBase(
        CompileOptionsHandle options,
        UniformKind kind,
        uint @base
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, UniformKind, uint, void>)(
                _slots[11] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[11] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_binding_base",
                        "shaderc_shared"
                    )
            )
        )(options, kind, @base);

    [NativeName("shaderc_compile_options_set_binding_base")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_binding_base")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetBindingBase(
        CompileOptionsHandle options,
        UniformKind kind,
        uint @base
    ) => DllImport.CompileOptionsSetBindingBase(options, kind, @base);

    [NativeName("shaderc_compile_options_set_binding_base_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_binding_base_for_stage"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetBindingBaseForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        UniformKind kind,
        uint @base
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, ShaderKind, UniformKind, uint, void>)(
                _slots[12] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[12] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_binding_base_for_stage",
                        "shaderc_shared"
                    )
            )
        )(options, shader_kind, kind, @base);

    [NativeName("shaderc_compile_options_set_binding_base_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_binding_base_for_stage"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetBindingBaseForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        UniformKind kind,
        uint @base
    ) => DllImport.CompileOptionsSetBindingBaseForStage(options, shader_kind, kind, @base);

    [NativeName("shaderc_compile_options_set_forced_version_profile")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_forced_version_profile"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetForcedVersionProfile(
        CompileOptionsHandle options,
        int version,
        Profile profile
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, int, Profile, void>)(
                _slots[13] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[13] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_forced_version_profile",
                        "shaderc_shared"
                    )
            )
        )(options, version, profile);

    [NativeName("shaderc_compile_options_set_forced_version_profile")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_forced_version_profile"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetForcedVersionProfile(
        CompileOptionsHandle options,
        int version,
        Profile profile
    ) => DllImport.CompileOptionsSetForcedVersionProfile(options, version, profile);

    [NativeName("shaderc_compile_options_set_generate_debug_info")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_debug_info"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetGenerateDebugInfo(CompileOptionsHandle options) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, void>)(
                _slots[14] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[14] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_generate_debug_info",
                        "shaderc_shared"
                    )
            )
        )(options);

    [NativeName("shaderc_compile_options_set_generate_debug_info")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_debug_info"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetGenerateDebugInfo(CompileOptionsHandle options) =>
        DllImport.CompileOptionsSetGenerateDebugInfo(options);

    [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_info")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_info"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetGenerateNonsemanticDebugInfo(CompileOptionsHandle options) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, void>)(
                _slots[15] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[15] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_generate_nonsemantic_debug_info",
                        "shaderc_shared"
                    )
            )
        )(options);

    [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_info")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_info"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetGenerateNonsemanticDebugInfo(
        CompileOptionsHandle options
    ) => DllImport.CompileOptionsSetGenerateNonsemanticDebugInfo(options);

    [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_source")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_source"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetGenerateNonsemanticDebugSource(CompileOptionsHandle options) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, void>)(
                _slots[16] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[16] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_generate_nonsemantic_debug_source",
                        "shaderc_shared"
                    )
            )
        )(options);

    [NativeName("shaderc_compile_options_set_generate_nonsemantic_debug_source")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_generate_nonsemantic_debug_source"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetGenerateNonsemanticDebugSource(
        CompileOptionsHandle options
    ) => DllImport.CompileOptionsSetGenerateNonsemanticDebugSource(options);

    [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlsl16BitTypes(CompileOptionsHandle options, byte enable) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[17] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[17] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_hlsl_16bit_types",
                        "shaderc_shared"
                    )
            )
        )(options, enable);

    [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlsl16BitTypes(CompileOptionsHandle options, byte enable) =>
        DllImport.CompileOptionsSetHlsl16BitTypes(options, enable);

    [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlsl16BitTypes(
        CompileOptionsHandle options,
        MaybeBool<byte> enable
    ) => ((IShaderc)this).CompileOptionsSetHlsl16BitTypes(options, (byte)enable);

    [NativeName("shaderc_compile_options_set_hlsl_16bit_types")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_16bit_types")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlsl16BitTypes(
        CompileOptionsHandle options,
        MaybeBool<byte> enable
    ) => DllImport.CompileOptionsSetHlsl16BitTypes(options, enable);

    [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslFunctionality1(CompileOptionsHandle options, byte enable) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[18] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[18] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_hlsl_functionality1",
                        "shaderc_shared"
                    )
            )
        )(options, enable);

    [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslFunctionality1(
        CompileOptionsHandle options,
        byte enable
    ) => DllImport.CompileOptionsSetHlslFunctionality1(options, enable);

    [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslFunctionality1(
        CompileOptionsHandle options,
        MaybeBool<byte> enable
    ) => ((IShaderc)this).CompileOptionsSetHlslFunctionality1(options, (byte)enable);

    [NativeName("shaderc_compile_options_set_hlsl_functionality1")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_functionality1"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslFunctionality1(
        CompileOptionsHandle options,
        MaybeBool<byte> enable
    ) => DllImport.CompileOptionsSetHlslFunctionality1(options, enable);

    [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslIoMapping(CompileOptionsHandle options, byte hlsl_iomap) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[19] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[19] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_hlsl_io_mapping",
                        "shaderc_shared"
                    )
            )
        )(options, hlsl_iomap);

    [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslIoMapping(
        CompileOptionsHandle options,
        byte hlsl_iomap
    ) => DllImport.CompileOptionsSetHlslIoMapping(options, hlsl_iomap);

    [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslIoMapping(
        CompileOptionsHandle options,
        MaybeBool<byte> hlsl_iomap
    ) => ((IShaderc)this).CompileOptionsSetHlslIoMapping(options, (byte)hlsl_iomap);

    [NativeName("shaderc_compile_options_set_hlsl_io_mapping")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_io_mapping")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslIoMapping(
        CompileOptionsHandle options,
        MaybeBool<byte> hlsl_iomap
    ) => DllImport.CompileOptionsSetHlslIoMapping(options, hlsl_iomap);

    [NativeName("shaderc_compile_options_set_hlsl_offsets")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslOffsets(CompileOptionsHandle options, byte hlsl_offsets) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[20] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[20] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_hlsl_offsets",
                        "shaderc_shared"
                    )
            )
        )(options, hlsl_offsets);

    [NativeName("shaderc_compile_options_set_hlsl_offsets")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslOffsets(
        CompileOptionsHandle options,
        byte hlsl_offsets
    ) => DllImport.CompileOptionsSetHlslOffsets(options, hlsl_offsets);

    [NativeName("shaderc_compile_options_set_hlsl_offsets")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslOffsets(
        CompileOptionsHandle options,
        MaybeBool<byte> hlsl_offsets
    ) => ((IShaderc)this).CompileOptionsSetHlslOffsets(options, (byte)hlsl_offsets);

    [NativeName("shaderc_compile_options_set_hlsl_offsets")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_hlsl_offsets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslOffsets(
        CompileOptionsHandle options,
        MaybeBool<byte> hlsl_offsets
    ) => DllImport.CompileOptionsSetHlslOffsets(options, hlsl_offsets);

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslRegisterSetAndBinding(
        CompileOptionsHandle options,
        sbyte* reg,
        sbyte* set,
        sbyte* binding
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, sbyte*, sbyte*, sbyte*, void>)(
                _slots[21] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[21] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_hlsl_register_set_and_binding",
                        "shaderc_shared"
                    )
            )
        )(options, reg, set, binding);

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslRegisterSetAndBinding(
        CompileOptionsHandle options,
        sbyte* reg,
        sbyte* set,
        sbyte* binding
    ) => DllImport.CompileOptionsSetHlslRegisterSetAndBinding(options, reg, set, binding);

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslRegisterSetAndBinding(
        CompileOptionsHandle options,
        Ref<sbyte> reg,
        Ref<sbyte> set,
        Ref<sbyte> binding
    )
    {
        fixed (sbyte* __dsl_binding = binding)
        fixed (sbyte* __dsl_set = set)
        fixed (sbyte* __dsl_reg = reg)
        {
            ((IShaderc)this).CompileOptionsSetHlslRegisterSetAndBinding(
                options,
                __dsl_reg,
                __dsl_set,
                __dsl_binding
            );
        }
    }

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslRegisterSetAndBinding(
        CompileOptionsHandle options,
        Ref<sbyte> reg,
        Ref<sbyte> set,
        Ref<sbyte> binding
    ) => DllImport.CompileOptionsSetHlslRegisterSetAndBinding(options, reg, set, binding);

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslRegisterSetAndBindingForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        sbyte* reg,
        sbyte* set,
        sbyte* binding
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, ShaderKind, sbyte*, sbyte*, sbyte*, void>)(
                _slots[22] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[22] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage",
                        "shaderc_shared"
                    )
            )
        )(options, shader_kind, reg, set, binding);

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslRegisterSetAndBindingForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        sbyte* reg,
        sbyte* set,
        sbyte* binding
    ) =>
        DllImport.CompileOptionsSetHlslRegisterSetAndBindingForStage(
            options,
            shader_kind,
            reg,
            set,
            binding
        );

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetHlslRegisterSetAndBindingForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        Ref<sbyte> reg,
        Ref<sbyte> set,
        Ref<sbyte> binding
    )
    {
        fixed (sbyte* __dsl_binding = binding)
        fixed (sbyte* __dsl_set = set)
        fixed (sbyte* __dsl_reg = reg)
        {
            ((IShaderc)this).CompileOptionsSetHlslRegisterSetAndBindingForStage(
                options,
                shader_kind,
                __dsl_reg,
                __dsl_set,
                __dsl_binding
            );
        }
    }

    [NativeName("shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_hlsl_register_set_and_binding_for_stage"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetHlslRegisterSetAndBindingForStage(
        CompileOptionsHandle options,
        ShaderKind shader_kind,
        Ref<sbyte> reg,
        Ref<sbyte> set,
        Ref<sbyte> binding
    ) =>
        DllImport.CompileOptionsSetHlslRegisterSetAndBindingForStage(
            options,
            shader_kind,
            reg,
            set,
            binding
        );

    [NativeName("shaderc_compile_options_set_include_callbacks")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_include_callbacks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetIncludeCallbacks(
        CompileOptionsHandle options,
        IncludeResolveFn resolver,
        IncludeResultReleaseFn result_releaser,
        void* user_data
    ) =>
        (
            (delegate* unmanaged<
                CompileOptionsHandle,
                IncludeResolveFn,
                IncludeResultReleaseFn,
                void*,
                void>)(
                _slots[23] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[23] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_include_callbacks",
                        "shaderc_shared"
                    )
            )
        )(options, resolver, result_releaser, user_data);

    [NativeName("shaderc_compile_options_set_include_callbacks")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_include_callbacks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetIncludeCallbacks(
        CompileOptionsHandle options,
        IncludeResolveFn resolver,
        IncludeResultReleaseFn result_releaser,
        void* user_data
    ) => DllImport.CompileOptionsSetIncludeCallbacks(options, resolver, result_releaser, user_data);

    [NativeName("shaderc_compile_options_set_include_callbacks")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_include_callbacks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetIncludeCallbacks(
        CompileOptionsHandle options,
        IncludeResolveFn resolver,
        IncludeResultReleaseFn result_releaser,
        Ref user_data
    )
    {
        fixed (void* __dsl_user_data = user_data)
        {
            ((IShaderc)this).CompileOptionsSetIncludeCallbacks(
                options,
                resolver,
                result_releaser,
                __dsl_user_data
            );
        }
    }

    [NativeName("shaderc_compile_options_set_include_callbacks")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_include_callbacks")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetIncludeCallbacks(
        CompileOptionsHandle options,
        IncludeResolveFn resolver,
        IncludeResultReleaseFn result_releaser,
        Ref user_data
    ) => DllImport.CompileOptionsSetIncludeCallbacks(options, resolver, result_releaser, user_data);

    [NativeName("shaderc_compile_options_set_invert_y")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetInvertY(CompileOptionsHandle options, byte enable) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[24] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[24] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_invert_y",
                        "shaderc_shared"
                    )
            )
        )(options, enable);

    [NativeName("shaderc_compile_options_set_invert_y")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetInvertY(CompileOptionsHandle options, byte enable) =>
        DllImport.CompileOptionsSetInvertY(options, enable);

    [NativeName("shaderc_compile_options_set_invert_y")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetInvertY(CompileOptionsHandle options, MaybeBool<byte> enable) =>
        ((IShaderc)this).CompileOptionsSetInvertY(options, (byte)enable);

    [NativeName("shaderc_compile_options_set_invert_y")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_invert_y")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetInvertY(
        CompileOptionsHandle options,
        MaybeBool<byte> enable
    ) => DllImport.CompileOptionsSetInvertY(options, enable);

    [NativeName("shaderc_compile_options_set_limit")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_limit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetLimit(CompileOptionsHandle options, Limit limit, int value) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, Limit, int, void>)(
                _slots[25] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[25] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_limit",
                        "shaderc_shared"
                    )
            )
        )(options, limit, value);

    [NativeName("shaderc_compile_options_set_limit")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_limit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetLimit(
        CompileOptionsHandle options,
        Limit limit,
        int value
    ) => DllImport.CompileOptionsSetLimit(options, limit, value);

    [NativeName("shaderc_compile_options_set_max_id_bound")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_max_id_bound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetMaxIdBound(CompileOptionsHandle options, uint max_id_bound) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, uint, void>)(
                _slots[26] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[26] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_max_id_bound",
                        "shaderc_shared"
                    )
            )
        )(options, max_id_bound);

    [NativeName("shaderc_compile_options_set_max_id_bound")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_max_id_bound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetMaxIdBound(
        CompileOptionsHandle options,
        uint max_id_bound
    ) => DllImport.CompileOptionsSetMaxIdBound(options, max_id_bound);

    [NativeName("shaderc_compile_options_set_nan_clamp")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetNanClamp(CompileOptionsHandle options, byte enable) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[27] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[27] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_nan_clamp",
                        "shaderc_shared"
                    )
            )
        )(options, enable);

    [NativeName("shaderc_compile_options_set_nan_clamp")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetNanClamp(CompileOptionsHandle options, byte enable) =>
        DllImport.CompileOptionsSetNanClamp(options, enable);

    [NativeName("shaderc_compile_options_set_nan_clamp")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetNanClamp(CompileOptionsHandle options, MaybeBool<byte> enable) =>
        ((IShaderc)this).CompileOptionsSetNanClamp(options, (byte)enable);

    [NativeName("shaderc_compile_options_set_nan_clamp")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_nan_clamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetNanClamp(
        CompileOptionsHandle options,
        MaybeBool<byte> enable
    ) => DllImport.CompileOptionsSetNanClamp(options, enable);

    [NativeName("shaderc_compile_options_set_optimization_level")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_optimization_level"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetOptimizationLevel(
        CompileOptionsHandle options,
        OptimizationLevel level
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, OptimizationLevel, void>)(
                _slots[28] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[28] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_optimization_level",
                        "shaderc_shared"
                    )
            )
        )(options, level);

    [NativeName("shaderc_compile_options_set_optimization_level")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_optimization_level"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetOptimizationLevel(
        CompileOptionsHandle options,
        OptimizationLevel level
    ) => DllImport.CompileOptionsSetOptimizationLevel(options, level);

    [NativeName("shaderc_compile_options_set_preserve_bindings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_preserve_bindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetPreserveBindings(
        CompileOptionsHandle options,
        byte preserve_bindings
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[29] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[29] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_preserve_bindings",
                        "shaderc_shared"
                    )
            )
        )(options, preserve_bindings);

    [NativeName("shaderc_compile_options_set_preserve_bindings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_preserve_bindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetPreserveBindings(
        CompileOptionsHandle options,
        byte preserve_bindings
    ) => DllImport.CompileOptionsSetPreserveBindings(options, preserve_bindings);

    [NativeName("shaderc_compile_options_set_preserve_bindings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_preserve_bindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetPreserveBindings(
        CompileOptionsHandle options,
        MaybeBool<byte> preserve_bindings
    ) => ((IShaderc)this).CompileOptionsSetPreserveBindings(options, (byte)preserve_bindings);

    [NativeName("shaderc_compile_options_set_preserve_bindings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_preserve_bindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetPreserveBindings(
        CompileOptionsHandle options,
        MaybeBool<byte> preserve_bindings
    ) => DllImport.CompileOptionsSetPreserveBindings(options, preserve_bindings);

    [NativeName("shaderc_compile_options_set_source_language")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_source_language")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetSourceLanguage(
        CompileOptionsHandle options,
        SourceLanguage lang
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, SourceLanguage, void>)(
                _slots[30] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[30] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_source_language",
                        "shaderc_shared"
                    )
            )
        )(options, lang);

    [NativeName("shaderc_compile_options_set_source_language")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_source_language")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetSourceLanguage(
        CompileOptionsHandle options,
        SourceLanguage lang
    ) => DllImport.CompileOptionsSetSourceLanguage(options, lang);

    [NativeName("shaderc_compile_options_set_suppress_warnings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_suppress_warnings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetSuppressWarnings(CompileOptionsHandle options) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, void>)(
                _slots[31] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[31] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_suppress_warnings",
                        "shaderc_shared"
                    )
            )
        )(options);

    [NativeName("shaderc_compile_options_set_suppress_warnings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_suppress_warnings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetSuppressWarnings(CompileOptionsHandle options) =>
        DllImport.CompileOptionsSetSuppressWarnings(options);

    [NativeName("shaderc_compile_options_set_target_env")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_env")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetTargetEnv(
        CompileOptionsHandle options,
        TargetEnv target,
        uint version
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, TargetEnv, uint, void>)(
                _slots[32] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[32] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_target_env",
                        "shaderc_shared"
                    )
            )
        )(options, target, version);

    [NativeName("shaderc_compile_options_set_target_env")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_env")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetTargetEnv(
        CompileOptionsHandle options,
        TargetEnv target,
        uint version
    ) => DllImport.CompileOptionsSetTargetEnv(options, target, version);

    [NativeName("shaderc_compile_options_set_target_spirv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetTargetSpirv(
        CompileOptionsHandle options,
        SpirvVersion version
    ) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, SpirvVersion, void>)(
                _slots[33] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[33] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_target_spirv",
                        "shaderc_shared"
                    )
            )
        )(options, version);

    [NativeName("shaderc_compile_options_set_target_spirv")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compile_options_set_target_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetTargetSpirv(
        CompileOptionsHandle options,
        SpirvVersion version
    ) => DllImport.CompileOptionsSetTargetSpirv(options, version);

    [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetVulkanRulesRelaxed(CompileOptionsHandle options, byte enable) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, byte, void>)(
                _slots[34] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[34] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_vulkan_rules_relaxed",
                        "shaderc_shared"
                    )
            )
        )(options, enable);

    [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetVulkanRulesRelaxed(
        CompileOptionsHandle options,
        byte enable
    ) => DllImport.CompileOptionsSetVulkanRulesRelaxed(options, enable);

    [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetVulkanRulesRelaxed(
        CompileOptionsHandle options,
        MaybeBool<byte> enable
    ) => ((IShaderc)this).CompileOptionsSetVulkanRulesRelaxed(options, (byte)enable);

    [NativeName("shaderc_compile_options_set_vulkan_rules_relaxed")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_vulkan_rules_relaxed"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetVulkanRulesRelaxed(
        CompileOptionsHandle options,
        MaybeBool<byte> enable
    ) => DllImport.CompileOptionsSetVulkanRulesRelaxed(options, enable);

    [NativeName("shaderc_compile_options_set_warnings_as_errors")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_warnings_as_errors"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompileOptionsSetWarningsAsErrors(CompileOptionsHandle options) =>
        (
            (delegate* unmanaged<CompileOptionsHandle, void>)(
                _slots[35] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[35] = nativeContext.LoadFunction(
                        "shaderc_compile_options_set_warnings_as_errors",
                        "shaderc_shared"
                    )
            )
        )(options);

    [NativeName("shaderc_compile_options_set_warnings_as_errors")]
    [NativeFunction(
        "shaderc_shared",
        EntryPoint = "shaderc_compile_options_set_warnings_as_errors"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompileOptionsSetWarningsAsErrors(CompileOptionsHandle options) =>
        DllImport.CompileOptionsSetWarningsAsErrors(options);

    [NativeName("shaderc_compiler_initialize")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_initialize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilerHandle IShaderc.CompilerInitialize() =>
        (
            (delegate* unmanaged<CompilerHandle>)(
                _slots[36] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[36] = nativeContext.LoadFunction(
                        "shaderc_compiler_initialize",
                        "shaderc_shared"
                    )
            )
        )();

    [NativeName("shaderc_compiler_initialize")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_initialize")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilerHandle CompilerInitialize() => DllImport.CompilerInitialize();

    [NativeName("shaderc_compiler_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_release")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.CompilerRelease(CompilerHandle param0) =>
        (
            (delegate* unmanaged<CompilerHandle, void>)(
                _slots[37] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[37] = nativeContext.LoadFunction(
                        "shaderc_compiler_release",
                        "shaderc_shared"
                    )
            )
        )(param0);

    [NativeName("shaderc_compiler_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_compiler_release")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerRelease(CompilerHandle param0) => DllImport.CompilerRelease(param0);

    [NativeName("shaderc_get_spv_version")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.GetSpvVersion(uint* version, uint* revision) =>
        (
            (delegate* unmanaged<uint*, uint*, void>)(
                _slots[38] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[38] = nativeContext.LoadFunction(
                        "shaderc_get_spv_version",
                        "shaderc_shared"
                    )
            )
        )(version, revision);

    [NativeName("shaderc_get_spv_version")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetSpvVersion(uint* version, uint* revision) =>
        DllImport.GetSpvVersion(version, revision);

    [NativeName("shaderc_get_spv_version")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.GetSpvVersion(Ref<uint> version, Ref<uint> revision)
    {
        fixed (uint* __dsl_revision = revision)
        fixed (uint* __dsl_version = version)
        {
            ((IShaderc)this).GetSpvVersion(__dsl_version, __dsl_revision);
        }
    }

    [NativeName("shaderc_get_spv_version")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_get_spv_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetSpvVersion(Ref<uint> version, Ref<uint> revision) =>
        DllImport.GetSpvVersion(version, revision);

    [NativeName("shaderc_parse_version_profile")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte IShaderc.ParseVersionProfile(sbyte* str, int* version, Profile* profile) =>
        (
            (delegate* unmanaged<sbyte*, int*, Profile*, byte>)(
                _slots[39] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[39] = nativeContext.LoadFunction(
                        "shaderc_parse_version_profile",
                        "shaderc_shared"
                    )
            )
        )(str, version, profile);

    [NativeName("shaderc_parse_version_profile")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte ParseVersionProfile(sbyte* str, int* version, Profile* profile) =>
        DllImport.ParseVersionProfile(str, version, profile);

    [NativeName("shaderc_parse_version_profile")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> IShaderc.ParseVersionProfile(
        Ref<sbyte> str,
        Ref<int> version,
        Ref<Profile> profile
    )
    {
        fixed (Profile* __dsl_profile = profile)
        fixed (int* __dsl_version = version)
        fixed (sbyte* __dsl_str = str)
        {
            return (MaybeBool<byte>)
                (byte)((IShaderc)this).ParseVersionProfile(__dsl_str, __dsl_version, __dsl_profile);
        }
    }

    [NativeName("shaderc_parse_version_profile")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_parse_version_profile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> ParseVersionProfile(
        Ref<sbyte> str,
        Ref<int> version,
        Ref<Profile> profile
    ) => DllImport.ParseVersionProfile(str, version, profile);

    [NativeName("shaderc_result_get_bytes")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> IShaderc.ResultGetBytes(CompilationResultHandle result) =>
        (sbyte*)((IShaderc)this).ResultGetBytesRaw(result);

    [NativeName("shaderc_result_get_bytes")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> ResultGetBytes(CompilationResultHandle result) =>
        DllImport.ResultGetBytes(result);

    [NativeName("shaderc_result_get_bytes")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* IShaderc.ResultGetBytesRaw(CompilationResultHandle result) =>
        (
            (delegate* unmanaged<CompilationResultHandle, sbyte*>)(
                _slots[40] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[40] = nativeContext.LoadFunction(
                        "shaderc_result_get_bytes",
                        "shaderc_shared"
                    )
            )
        )(result);

    [NativeName("shaderc_result_get_bytes")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_bytes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* ResultGetBytesRaw(CompilationResultHandle result) =>
        DllImport.ResultGetBytesRaw(result);

    [NativeName("shaderc_result_get_compilation_status")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_compilation_status")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CompilationStatus IShaderc.ResultGetCompilationStatus(CompilationResultHandle param0) =>
        (
            (delegate* unmanaged<CompilationResultHandle, CompilationStatus>)(
                _slots[41] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[41] = nativeContext.LoadFunction(
                        "shaderc_result_get_compilation_status",
                        "shaderc_shared"
                    )
            )
        )(param0);

    [NativeName("shaderc_result_get_compilation_status")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_compilation_status")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CompilationStatus ResultGetCompilationStatus(CompilationResultHandle param0) =>
        DllImport.ResultGetCompilationStatus(param0);

    [NativeName("shaderc_result_get_error_message")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> IShaderc.ResultGetErrorMessage(CompilationResultHandle result) =>
        (sbyte*)((IShaderc)this).ResultGetErrorMessageRaw(result);

    [NativeName("shaderc_result_get_error_message")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> ResultGetErrorMessage(CompilationResultHandle result) =>
        DllImport.ResultGetErrorMessage(result);

    [NativeName("shaderc_result_get_error_message")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* IShaderc.ResultGetErrorMessageRaw(CompilationResultHandle result) =>
        (
            (delegate* unmanaged<CompilationResultHandle, sbyte*>)(
                _slots[42] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[42] = nativeContext.LoadFunction(
                        "shaderc_result_get_error_message",
                        "shaderc_shared"
                    )
            )
        )(result);

    [NativeName("shaderc_result_get_error_message")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_error_message")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* ResultGetErrorMessageRaw(CompilationResultHandle result) =>
        DllImport.ResultGetErrorMessageRaw(result);

    [NativeName("shaderc_result_get_length")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    nuint IShaderc.ResultGetLength(CompilationResultHandle result) =>
        (
            (delegate* unmanaged<CompilationResultHandle, nuint>)(
                _slots[43] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[43] = nativeContext.LoadFunction(
                        "shaderc_result_get_length",
                        "shaderc_shared"
                    )
            )
        )(result);

    [NativeName("shaderc_result_get_length")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_length")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static nuint ResultGetLength(CompilationResultHandle result) =>
        DllImport.ResultGetLength(result);

    [NativeName("shaderc_result_get_num_errors")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_errors")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    nuint IShaderc.ResultGetNumErrors(CompilationResultHandle result) =>
        (
            (delegate* unmanaged<CompilationResultHandle, nuint>)(
                _slots[44] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[44] = nativeContext.LoadFunction(
                        "shaderc_result_get_num_errors",
                        "shaderc_shared"
                    )
            )
        )(result);

    [NativeName("shaderc_result_get_num_errors")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_errors")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static nuint ResultGetNumErrors(CompilationResultHandle result) =>
        DllImport.ResultGetNumErrors(result);

    [NativeName("shaderc_result_get_num_warnings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_warnings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    nuint IShaderc.ResultGetNumWarnings(CompilationResultHandle result) =>
        (
            (delegate* unmanaged<CompilationResultHandle, nuint>)(
                _slots[45] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[45] = nativeContext.LoadFunction(
                        "shaderc_result_get_num_warnings",
                        "shaderc_shared"
                    )
            )
        )(result);

    [NativeName("shaderc_result_get_num_warnings")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_get_num_warnings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static nuint ResultGetNumWarnings(CompilationResultHandle result) =>
        DllImport.ResultGetNumWarnings(result);

    [NativeName("shaderc_result_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_release")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IShaderc.ResultRelease(CompilationResultHandle result) =>
        (
            (delegate* unmanaged<CompilationResultHandle, void>)(
                _slots[46] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[46] = nativeContext.LoadFunction(
                        "shaderc_result_release",
                        "shaderc_shared"
                    )
            )
        )(result);

    [NativeName("shaderc_result_release")]
    [NativeFunction("shaderc_shared", EntryPoint = "shaderc_result_release")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ResultRelease(CompilationResultHandle result) =>
        DllImport.ResultRelease(result);
}
