// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.SPIRV.Cross;

public unsafe partial class Cross : ICross, ICross.Static
{
    public partial class DllImport : ICross.Static
    {
        [NativeName("spvc_compiler_add_header_line")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_add_header_line"
        )]
        public static extern CResult CompilerAddHeaderLine(CCompilerSHandle compiler, sbyte* line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerAddHeaderLine(CCompilerSHandle compiler, Ref<sbyte> line)
        {
            fixed (sbyte* __dsl_line = line)
            {
                return (CResult)CompilerAddHeaderLine(compiler, __dsl_line);
            }
        }

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer"
        )]
        public static extern byte CompilerBufferGetHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id,
            uint* counter_id
        );

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferGetHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id,
            Ref<uint> counter_id
        )
        {
            fixed (uint* __dsl_counter_id = counter_id)
            {
                return (byte)CompilerBufferGetHlslCounterBuffer(compiler, id, __dsl_counter_id);
            }
        }

        [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer"
        )]
        public static extern byte CompilerBufferIsHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_build_combined_image_samplers"
        )]
        public static extern CResult CompilerBuildCombinedImageSamplers(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        public static extern CResult CompilerBuildDummySamplerForCombinedImages(
            CCompilerSHandle compiler,
            uint* id
        );

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerBuildDummySamplerForCombinedImages(
            CCompilerSHandle compiler,
            Ref<uint> id
        )
        {
            fixed (uint* __dsl_id = id)
            {
                return (CResult)CompilerBuildDummySamplerForCombinedImages(compiler, __dsl_id);
            }
        }

        [NativeName("spvc_compiler_compile")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_compiler_compile")]
        public static extern CResult CompilerCompile(CCompilerSHandle compiler, sbyte** source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCompile(CCompilerSHandle compiler, Ref2D<sbyte> source)
        {
            fixed (sbyte** __dsl_source = source)
            {
                return (CResult)CompilerCompile(compiler, __dsl_source);
            }
        }

        [NativeName("spvc_compiler_create_compiler_options")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_create_compiler_options"
        )]
        public static extern CResult CompilerCreateCompilerOptions(
            CCompilerSHandle compiler,
            CCompilerOptionsSHandle* options
        );

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateCompilerOptions(
            CCompilerSHandle compiler,
            Ref<CCompilerOptionsSHandle> options
        )
        {
            fixed (CCompilerOptionsSHandle* __dsl_options = options)
            {
                return (CResult)CompilerCreateCompilerOptions(compiler, __dsl_options);
            }
        }

        [NativeName("spvc_compiler_create_shader_resources")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_create_shader_resources"
        )]
        public static extern CResult CompilerCreateShaderResources(
            CCompilerSHandle compiler,
            CResourcesSHandle* resources
        );

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateShaderResources(
            CCompilerSHandle compiler,
            Ref<CResourcesSHandle> resources
        )
        {
            fixed (CResourcesSHandle* __dsl_resources = resources)
            {
                return (CResult)CompilerCreateShaderResources(compiler, __dsl_resources);
            }
        }

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        public static extern CResult CompilerCreateShaderResourcesForActiveVariables(
            CCompilerSHandle compiler,
            CResourcesSHandle* resources,
            CSetSHandle active
        );

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateShaderResourcesForActiveVariables(
            CCompilerSHandle compiler,
            Ref<CResourcesSHandle> resources,
            CSetSHandle active
        )
        {
            fixed (CResourcesSHandle* __dsl_resources = resources)
            {
                return (CResult)CompilerCreateShaderResourcesForActiveVariables(
                    compiler,
                    __dsl_resources,
                    active
                );
            }
        }

        [NativeName("spvc_compiler_flatten_buffer_block")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_flatten_buffer_block"
        )]
        public static extern CResult CompilerFlattenBufferBlock(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_active_buffer_ranges"
        )]
        public static extern CResult CompilerGetActiveBufferRanges(
            CCompilerSHandle compiler,
            uint id,
            CBufferRange** ranges,
            nuint* num_ranges
        );

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetActiveBufferRanges(
            CCompilerSHandle compiler,
            uint id,
            Ref2D<CBufferRange> ranges,
            Ref<nuint> num_ranges
        )
        {
            fixed (nuint* __dsl_num_ranges = num_ranges)
            fixed (CBufferRange** __dsl_ranges = ranges)
            {
                return (CResult)CompilerGetActiveBufferRanges(
                    compiler,
                    id,
                    __dsl_ranges,
                    __dsl_num_ranges
                );
            }
        }

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_active_interface_variables"
        )]
        public static extern CResult CompilerGetActiveInterfaceVariables(
            CCompilerSHandle compiler,
            CSetSHandle* set
        );

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetActiveInterfaceVariables(
            CCompilerSHandle compiler,
            Ref<CSetSHandle> set
        )
        {
            fixed (CSetSHandle* __dsl_set = set)
            {
                return (CResult)CompilerGetActiveInterfaceVariables(compiler, __dsl_set);
            }
        }

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        public static extern byte CompilerGetBinaryOffsetForDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            uint* word_offset
        );

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerGetBinaryOffsetForDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            Ref<uint> word_offset
        )
        {
            fixed (uint* __dsl_word_offset = word_offset)
            {
                return (byte)CompilerGetBinaryOffsetForDecoration(
                    compiler,
                    id,
                    decoration,
                    __dsl_word_offset
                );
            }
        }

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_buffer_block_decorations"
        )]
        public static extern CResult CompilerGetBufferBlockDecorations(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_** decorations,
            nuint* num_decorations
        );

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetBufferBlockDecorations(
            CCompilerSHandle compiler,
            uint id,
            Ref2D<SpvDecoration_> decorations,
            Ref<nuint> num_decorations
        )
        {
            fixed (nuint* __dsl_num_decorations = num_decorations)
            fixed (SpvDecoration_** __dsl_decorations = decorations)
            {
                return (CResult)CompilerGetBufferBlockDecorations(
                    compiler,
                    id,
                    __dsl_decorations,
                    __dsl_num_decorations
                );
            }
        }

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_cleansed_entry_point_name"
        )]
        public static extern sbyte* CompilerGetCleansedEntryPointName(
            CCompilerSHandle compiler,
            sbyte* name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CCompilerSHandle compiler,
            Ref<sbyte> name,
            SpvExecutionModel_ model
        )
        {
            fixed (sbyte* __dsl_name = name)
            {
                return (sbyte*)CompilerGetCleansedEntryPointName(compiler, __dsl_name, model);
            }
        }

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_combined_image_samplers"
        )]
        public static extern CResult CompilerGetCombinedImageSamplers(
            CCompilerSHandle compiler,
            CCombinedImageSampler** samplers,
            nuint* num_samplers
        );

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetCombinedImageSamplers(
            CCompilerSHandle compiler,
            Ref2D<CCombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        )
        {
            fixed (nuint* __dsl_num_samplers = num_samplers)
            fixed (CCombinedImageSampler** __dsl_samplers = samplers)
            {
                return (CResult)CompilerGetCombinedImageSamplers(
                    compiler,
                    __dsl_samplers,
                    __dsl_num_samplers
                );
            }
        }

        [NativeName("spvc_compiler_get_constant_handle")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_constant_handle"
        )]
        public static extern CConstantSHandle CompilerGetConstantHandle(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_current_id_bound")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_current_id_bound"
        )]
        public static extern uint CompilerGetCurrentIdBound(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_declared_capabilities"
        )]
        public static extern CResult CompilerGetDeclaredCapabilities(
            CCompilerSHandle compiler,
            CapabilityHandle* capabilities,
            nuint* num_capabilities
        );

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredCapabilities(
            CCompilerSHandle compiler,
            Ref<CapabilityHandle> capabilities,
            Ref<nuint> num_capabilities
        )
        {
            fixed (nuint* __dsl_num_capabilities = num_capabilities)
            fixed (CapabilityHandle* __dsl_capabilities = capabilities)
            {
                return (CResult)CompilerGetDeclaredCapabilities(
                    compiler,
                    __dsl_capabilities,
                    __dsl_num_capabilities
                );
            }
        }

        [NativeName("spvc_compiler_get_declared_extensions")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_declared_extensions"
        )]
        public static extern CResult CompilerGetDeclaredExtensions(
            CCompilerSHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        );

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredExtensions(
            CCompilerSHandle compiler,
            Ref3D<sbyte> extensions,
            Ref<nuint> num_extensions
        )
        {
            fixed (nuint* __dsl_num_extensions = num_extensions)
            fixed (sbyte*** __dsl_extensions = extensions)
            {
                return (CResult)CompilerGetDeclaredExtensions(
                    compiler,
                    __dsl_extensions,
                    __dsl_num_extensions
                );
            }
        }

        [NativeName("spvc_compiler_get_declared_struct_member_size")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_declared_struct_member_size"
        )]
        public static extern CResult CompilerGetDeclaredStructMemberSize(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            nuint* size
        );

        [NativeName("spvc_compiler_get_declared_struct_member_size")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_member_size"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructMemberSize(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (CResult)CompilerGetDeclaredStructMemberSize(
                    compiler,
                    type,
                    index,
                    __dsl_size
                );
            }
        }

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_declared_struct_size"
        )]
        public static extern CResult CompilerGetDeclaredStructSize(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint* size
        );

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructSize(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (CResult)CompilerGetDeclaredStructSize(compiler, struct_type, __dsl_size);
            }
        }

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        public static extern CResult CompilerGetDeclaredStructSizeRuntimeArray(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint array_size,
            nuint* size
        );

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructSizeRuntimeArray(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (CResult)CompilerGetDeclaredStructSizeRuntimeArray(
                    compiler,
                    struct_type,
                    array_size,
                    __dsl_size
                );
            }
        }

        [NativeName("spvc_compiler_get_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_decoration"
        )]
        public static extern uint CompilerGetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => (sbyte*)CompilerGetDecorationStringRaw(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_decoration_string"
        )]
        public static extern sbyte* CompilerGetDecorationStringRaw(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_entry_points"
        )]
        public static extern CResult CompilerGetEntryPoints(
            CCompilerSHandle compiler,
            CEntryPoint** entry_points,
            nuint* num_entry_points
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetEntryPoints(
            CCompilerSHandle compiler,
            Ref2D<CEntryPoint> entry_points,
            Ref<nuint> num_entry_points
        )
        {
            fixed (nuint* __dsl_num_entry_points = num_entry_points)
            fixed (CEntryPoint** __dsl_entry_points = entry_points)
            {
                return (CResult)CompilerGetEntryPoints(
                    compiler,
                    __dsl_entry_points,
                    __dsl_num_entry_points
                );
            }
        }

        [NativeName("spvc_compiler_get_execution_mode_argument")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_mode_argument"
        )]
        public static extern uint CompilerGetExecutionModeArgument(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        );

        [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
        )]
        public static extern uint CompilerGetExecutionModeArgumentByIndex(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode,
            uint index
        );

        [NativeName("spvc_compiler_get_execution_model")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_model"
        )]
        public static extern SpvExecutionModel_ CompilerGetExecutionModel(
            CCompilerSHandle compiler
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_modes"
        )]
        public static extern CResult CompilerGetExecutionModes(
            CCompilerSHandle compiler,
            SpvExecutionMode_** modes,
            nuint* num_modes
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetExecutionModes(
            CCompilerSHandle compiler,
            Ref2D<SpvExecutionMode_> modes,
            Ref<nuint> num_modes
        )
        {
            fixed (nuint* __dsl_num_modes = num_modes)
            fixed (SpvExecutionMode_** __dsl_modes = modes)
            {
                return (CResult)CompilerGetExecutionModes(compiler, __dsl_modes, __dsl_num_modes);
            }
        }

        [NativeName("spvc_compiler_get_member_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_member_decoration"
        )]
        public static extern uint CompilerGetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) => (sbyte*)CompilerGetMemberDecorationStringRaw(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_member_decoration_string"
        )]
        public static extern sbyte* CompilerGetMemberDecorationStringRaw(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index
        ) => (sbyte*)CompilerGetMemberNameRaw(compiler, id, member_index);

        [NativeName("spvc_compiler_get_member_name")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_member_name"
        )]
        public static extern sbyte* CompilerGetMemberNameRaw(
            CCompilerSHandle compiler,
            uint id,
            uint member_index
        );

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetName(CCompilerSHandle compiler, uint id) =>
            (sbyte*)CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_compiler_get_name")]
        public static extern sbyte* CompilerGetNameRaw(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_num_required_extensions"
        )]
        public static extern nuint CompilerGetNumRequiredExtensions(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
            CCompilerSHandle compiler,
            uint id
        ) => (sbyte*)CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        public static extern sbyte* CompilerGetRemappedDeclaredBlockNameRaw(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRequiredExtension(
            CCompilerSHandle compiler,
            nuint index
        ) => (sbyte*)CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_required_extension"
        )]
        public static extern sbyte* CompilerGetRequiredExtensionRaw(
            CCompilerSHandle compiler,
            nuint index
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_specialization_constants"
        )]
        public static extern CResult CompilerGetSpecializationConstants(
            CCompilerSHandle compiler,
            CSpecializationConstant** constants,
            nuint* num_constants
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetSpecializationConstants(
            CCompilerSHandle compiler,
            Ref2D<CSpecializationConstant> constants,
            Ref<nuint> num_constants
        )
        {
            fixed (nuint* __dsl_num_constants = num_constants)
            fixed (CSpecializationConstant** __dsl_constants = constants)
            {
                return (CResult)CompilerGetSpecializationConstants(
                    compiler,
                    __dsl_constants,
                    __dsl_num_constants
                );
            }
        }

        [NativeName("spvc_compiler_get_type_handle")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_type_handle"
        )]
        public static extern CTypeSHandle CompilerGetTypeHandle(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        public static extern uint CompilerGetWorkGroupSizeSpecializationConstants(
            CCompilerSHandle compiler,
            CSpecializationConstant* x,
            CSpecializationConstant* y,
            CSpecializationConstant* z
        );

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetWorkGroupSizeSpecializationConstants(
            CCompilerSHandle compiler,
            Ref<CSpecializationConstant> x,
            Ref<CSpecializationConstant> y,
            Ref<CSpecializationConstant> z
        )
        {
            fixed (CSpecializationConstant* __dsl_z = z)
            fixed (CSpecializationConstant* __dsl_y = y)
            fixed (CSpecializationConstant* __dsl_x = x)
            {
                return (uint)CompilerGetWorkGroupSizeSpecializationConstants(
                    compiler,
                    __dsl_x,
                    __dsl_y,
                    __dsl_z
                );
            }
        }

        [NativeName("spvc_compiler_has_active_builtin")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_has_active_builtin"
        )]
        public static extern byte CompilerHasActiveBuiltin(
            CCompilerSHandle compiler,
            SpvBuiltIn_ builtin,
            SpvStorageClass_ storage
        );

        [NativeName("spvc_compiler_has_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_has_decoration"
        )]
        public static extern byte CompilerHasDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_has_member_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_has_member_decoration"
        )]
        public static extern byte CompilerHasMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_add_resource_binding"
        )]
        public static extern CResult CompilerHlslAddResourceBinding(
            CCompilerSHandle compiler,
            CHlslResourceBinding* binding
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslAddResourceBinding(
            CCompilerSHandle compiler,
            Ref<CHlslResourceBinding> binding
        )
        {
            fixed (CHlslResourceBinding* __dsl_binding = binding)
            {
                return (CResult)CompilerHlslAddResourceBinding(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        public static extern CResult CompilerHlslAddVertexAttributeRemap(
            CCompilerSHandle compiler,
            CHlslVertexAttributeRemap* remap,
            nuint remaps
        );

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslAddVertexAttributeRemap(
            CCompilerSHandle compiler,
            Ref<CHlslVertexAttributeRemap> remap,
            nuint remaps
        )
        {
            fixed (CHlslVertexAttributeRemap* __dsl_remap = remap)
            {
                return (CResult)CompilerHlslAddVertexAttributeRemap(compiler, __dsl_remap, remaps);
            }
        }

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_is_resource_used"
        )]
        public static extern byte CompilerHlslIsResourceUsed(
            CCompilerSHandle compiler,
            SpvExecutionModel_ model,
            uint set,
            uint binding
        );

        [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin"
        )]
        public static extern uint CompilerHlslRemapNumWorkgroupsBuiltin(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        public static extern CResult CompilerHlslSetResourceBindingFlags(
            CCompilerSHandle compiler,
            uint flags
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout"
        )]
        public static extern CResult CompilerHlslSetRootConstantsLayout(
            CCompilerSHandle compiler,
            CHlslRootConstants* constant_info,
            nuint count
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslSetRootConstantsLayout(
            CCompilerSHandle compiler,
            Ref<CHlslRootConstants> constant_info,
            nuint count
        )
        {
            fixed (CHlslRootConstants* __dsl_constant_info = constant_info)
            {
                return (CResult)CompilerHlslSetRootConstantsLayout(
                    compiler,
                    __dsl_constant_info,
                    count
                );
            }
        }

        [NativeName("spvc_compiler_install_compiler_options")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_install_compiler_options"
        )]
        public static extern CResult CompilerInstallCompilerOptions(
            CCompilerSHandle compiler,
            CCompilerOptionsSHandle options
        );

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_mask_stage_output_by_builtin"
        )]
        public static extern CResult CompilerMaskStageOutputByBuiltin(
            CCompilerSHandle compiler,
            SpvBuiltIn_ builtin
        );

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_mask_stage_output_by_location"
        )]
        public static extern CResult CompilerMaskStageOutputByLocation(
            CCompilerSHandle compiler,
            uint location,
            uint component
        );

        [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set"
        )]
        public static extern CResult CompilerMslAddDiscreteDescriptorSet(
            CCompilerSHandle compiler,
            uint desc_set
        );

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_dynamic_buffer"
        )]
        public static extern CResult CompilerMslAddDynamicBuffer(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            uint index
        );

        [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_inline_uniform_block"
        )]
        public static extern CResult CompilerMslAddInlineUniformBlock(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_resource_binding"
        )]
        public static extern CResult CompilerMslAddResourceBinding(
            CCompilerSHandle compiler,
            CMslResourceBinding* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddResourceBinding(
            CCompilerSHandle compiler,
            Ref<CMslResourceBinding> binding
        )
        {
            fixed (CMslResourceBinding* __dsl_binding = binding)
            {
                return (CResult)CompilerMslAddResourceBinding(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_resource_binding_2"
        )]
        public static extern CResult CompilerMslAddResourceBinding2(
            CCompilerSHandle compiler,
            CMslResourceBinding2* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddResourceBinding2(
            CCompilerSHandle compiler,
            Ref<CMslResourceBinding2> binding
        )
        {
            fixed (CMslResourceBinding2* __dsl_binding = binding)
            {
                return (CResult)CompilerMslAddResourceBinding2(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_shader_input"
        )]
        public static extern CResult CompilerMslAddShaderInput(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderInput(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar> input
        )
        {
            fixed (CMslShaderInterfaceVar* __dsl_input = input)
            {
                return (CResult)CompilerMslAddShaderInput(compiler, __dsl_input);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_shader_input_2"
        )]
        public static extern CResult CompilerMslAddShaderInput2(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar2* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderInput2(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar2> input
        )
        {
            fixed (CMslShaderInterfaceVar2* __dsl_input = input)
            {
                return (CResult)CompilerMslAddShaderInput2(compiler, __dsl_input);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_shader_output"
        )]
        public static extern CResult CompilerMslAddShaderOutput(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderOutput(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar> output
        )
        {
            fixed (CMslShaderInterfaceVar* __dsl_output = output)
            {
                return (CResult)CompilerMslAddShaderOutput(compiler, __dsl_output);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_shader_output_2"
        )]
        public static extern CResult CompilerMslAddShaderOutput2(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar2* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderOutput2(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar2> output
        )
        {
            fixed (CMslShaderInterfaceVar2* __dsl_output = output)
            {
                return (CResult)CompilerMslAddShaderOutput2(compiler, __dsl_output);
            }
        }

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_vertex_attribute"
        )]
        public static extern CResult CompilerMslAddVertexAttribute(
            CCompilerSHandle compiler,
            CMslVertexAttribute* attrs
        );

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddVertexAttribute(
            CCompilerSHandle compiler,
            Ref<CMslVertexAttribute> attrs
        )
        {
            fixed (CMslVertexAttribute* __dsl_attrs = attrs)
            {
                return (CResult)CompilerMslAddVertexAttribute(compiler, __dsl_attrs);
            }
        }

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding"
        )]
        public static extern uint CompilerMslGetAutomaticResourceBinding(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
        )]
        public static extern uint CompilerMslGetAutomaticResourceBindingSecondary(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CCompilerSHandle compiler) =>
            (sbyte*)CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        public static extern sbyte* CompilerMslGetCombinedSamplerSuffixRaw(
            CCompilerSHandle compiler
        );

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_rasterization_disabled"
        )]
        public static extern byte CompilerMslIsRasterizationDisabled(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_resource_used"
        )]
        public static extern byte CompilerMslIsResourceUsed(
            CCompilerSHandle compiler,
            SpvExecutionModel_ model,
            uint set,
            uint binding
        );

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_shader_input_used"
        )]
        public static extern byte CompilerMslIsShaderInputUsed(
            CCompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_shader_output_used"
        )]
        public static extern byte CompilerMslIsShaderOutputUsed(
            CCompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used"
        )]
        public static extern byte CompilerMslIsVertexAttributeUsed(
            CCompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_aux_buffer"
        )]
        public static extern byte CompilerMslNeedsAuxBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer"
        )]
        public static extern byte CompilerMslNeedsBufferSizeBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        public static extern byte CompilerMslNeedsInputThreadgroupMem(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_output_buffer"
        )]
        public static extern byte CompilerMslNeedsOutputBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer"
        )]
        public static extern byte CompilerMslNeedsPatchOutputBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer"
        )]
        public static extern byte CompilerMslNeedsSwizzleBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler"
        )]
        public static extern CResult CompilerMslRemapConstexprSampler(
            CCompilerSHandle compiler,
            uint id,
            CMslConstexprSampler* sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSampler(
            CCompilerSHandle compiler,
            uint id,
            Ref<CMslConstexprSampler> sampler
        )
        {
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                return (CResult)CompilerMslRemapConstexprSampler(compiler, id, __dsl_sampler);
            }
        }

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        public static extern CResult CompilerMslRemapConstexprSamplerByBinding(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            CMslConstexprSampler* sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerByBinding(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<CMslConstexprSampler> sampler
        )
        {
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                return (CResult)CompilerMslRemapConstexprSamplerByBinding(
                    compiler,
                    desc_set,
                    binding,
                    __dsl_sampler
                );
            }
        }

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        public static extern CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            CMslConstexprSampler* sampler,
            CMslSamplerYcbcrConversion* conv
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<CMslConstexprSampler> sampler,
            Ref<CMslSamplerYcbcrConversion> conv
        )
        {
            fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                return (CResult)CompilerMslRemapConstexprSamplerByBindingYcbcr(
                    compiler,
                    desc_set,
                    binding,
                    __dsl_sampler,
                    __dsl_conv
                );
            }
        }

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        public static extern CResult CompilerMslRemapConstexprSamplerYcbcr(
            CCompilerSHandle compiler,
            uint id,
            CMslConstexprSampler* sampler,
            CMslSamplerYcbcrConversion* conv
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerYcbcr(
            CCompilerSHandle compiler,
            uint id,
            Ref<CMslConstexprSampler> sampler,
            Ref<CMslSamplerYcbcrConversion> conv
        )
        {
            fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                return (CResult)CompilerMslRemapConstexprSamplerYcbcr(
                    compiler,
                    id,
                    __dsl_sampler,
                    __dsl_conv
                );
            }
        }

        [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
        )]
        public static extern CResult CompilerMslSetArgumentBufferDeviceAddressSpace(
            CCompilerSHandle compiler,
            uint desc_set,
            byte device_address
        );

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        public static extern CResult CompilerMslSetCombinedSamplerSuffix(
            CCompilerSHandle compiler,
            sbyte* suffix
        );

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslSetCombinedSamplerSuffix(
            CCompilerSHandle compiler,
            Ref<sbyte> suffix
        )
        {
            fixed (sbyte* __dsl_suffix = suffix)
            {
                return (CResult)CompilerMslSetCombinedSamplerSuffix(compiler, __dsl_suffix);
            }
        }

        [NativeName("spvc_compiler_msl_set_fragment_output_components")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_set_fragment_output_components"
        )]
        public static extern CResult CompilerMslSetFragmentOutputComponents(
            CCompilerSHandle compiler,
            uint location,
            uint components
        );

        [NativeName("spvc_compiler_options_set_bool")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_options_set_bool"
        )]
        public static extern CResult CompilerOptionsSetBool(
            CCompilerOptionsSHandle options,
            CCompilerOption option,
            byte value
        );

        [NativeName("spvc_compiler_options_set_uint")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_options_set_uint"
        )]
        public static extern CResult CompilerOptionsSetUint(
            CCompilerOptionsSHandle options,
            CCompilerOption option,
            uint value
        );

        [NativeName("spvc_compiler_rename_entry_point")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_rename_entry_point"
        )]
        public static extern CResult CompilerRenameEntryPoint(
            CCompilerSHandle compiler,
            sbyte* old_name,
            sbyte* new_name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerRenameEntryPoint(
            CCompilerSHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            SpvExecutionModel_ model
        )
        {
            fixed (sbyte* __dsl_new_name = new_name)
            fixed (sbyte* __dsl_old_name = old_name)
            {
                return (CResult)CompilerRenameEntryPoint(
                    compiler,
                    __dsl_old_name,
                    __dsl_new_name,
                    model
                );
            }
        }

        [NativeName("spvc_compiler_require_extension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_require_extension"
        )]
        public static extern CResult CompilerRequireExtension(
            CCompilerSHandle compiler,
            sbyte* ext
        );

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerRequireExtension(CCompilerSHandle compiler, Ref<sbyte> ext)
        {
            fixed (sbyte* __dsl_ext = ext)
            {
                return (CResult)CompilerRequireExtension(compiler, __dsl_ext);
            }
        }

        [NativeName("spvc_compiler_set_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_decoration"
        )]
        public static extern void CompilerSetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            uint argument
        );

        [NativeName("spvc_compiler_set_decoration_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_decoration_string"
        )]
        public static extern void CompilerSetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            Ref<sbyte> argument
        )
        {
            fixed (sbyte* __dsl_argument = argument)
            {
                CompilerSetDecorationString(compiler, id, decoration, __dsl_argument);
            }
        }

        [NativeName("spvc_compiler_set_enabled_interface_variables")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_enabled_interface_variables"
        )]
        public static extern CResult CompilerSetEnabledInterfaceVariables(
            CCompilerSHandle compiler,
            CSetSHandle set
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_entry_point"
        )]
        public static extern CResult CompilerSetEntryPoint(
            CCompilerSHandle compiler,
            sbyte* name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerSetEntryPoint(
            CCompilerSHandle compiler,
            Ref<sbyte> name,
            SpvExecutionModel_ model
        )
        {
            fixed (sbyte* __dsl_name = name)
            {
                return (CResult)CompilerSetEntryPoint(compiler, __dsl_name, model);
            }
        }

        [NativeName("spvc_compiler_set_execution_mode")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_execution_mode"
        )]
        public static extern void CompilerSetExecutionMode(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        );

        [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_execution_mode_with_arguments"
        )]
        public static extern void CompilerSetExecutionModeWithArguments(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode,
            uint arg0,
            uint arg1,
            uint arg2
        );

        [NativeName("spvc_compiler_set_member_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_member_decoration"
        )]
        public static extern void CompilerSetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            uint argument
        );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_member_decoration_string"
        )]
        public static extern void CompilerSetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            Ref<sbyte> argument
        )
        {
            fixed (sbyte* __dsl_argument = argument)
            {
                CompilerSetMemberDecorationString(
                    compiler,
                    id,
                    member_index,
                    decoration,
                    __dsl_argument
                );
            }
        }

        [NativeName("spvc_compiler_set_member_name")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_member_name"
        )]
        public static extern void CompilerSetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            Ref<sbyte> argument
        )
        {
            fixed (sbyte* __dsl_argument = argument)
            {
                CompilerSetMemberName(compiler, id, member_index, __dsl_argument);
            }
        }

        [NativeName("spvc_compiler_set_name")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_compiler_set_name")]
        public static extern void CompilerSetName(
            CCompilerSHandle compiler,
            uint id,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetName(CCompilerSHandle compiler, uint id, Ref<sbyte> argument)
        {
            fixed (sbyte* __dsl_argument = argument)
            {
                CompilerSetName(compiler, id, __dsl_argument);
            }
        }

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        public static extern CResult CompilerTypeStructMemberArrayStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* stride
        );

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberArrayStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> stride
        )
        {
            fixed (uint* __dsl_stride = stride)
            {
                return (CResult)CompilerTypeStructMemberArrayStride(
                    compiler,
                    type,
                    index,
                    __dsl_stride
                );
            }
        }

        [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_type_struct_member_matrix_stride"
        )]
        public static extern CResult CompilerTypeStructMemberMatrixStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* stride
        );

        [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_matrix_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberMatrixStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> stride
        )
        {
            fixed (uint* __dsl_stride = stride)
            {
                return (CResult)CompilerTypeStructMemberMatrixStride(
                    compiler,
                    type,
                    index,
                    __dsl_stride
                );
            }
        }

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_type_struct_member_offset"
        )]
        public static extern CResult CompilerTypeStructMemberOffset(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* offset
        );

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberOffset(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> offset
        )
        {
            fixed (uint* __dsl_offset = offset)
            {
                return (CResult)CompilerTypeStructMemberOffset(compiler, type, index, __dsl_offset);
            }
        }

        [NativeName("spvc_compiler_unset_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_unset_decoration"
        )]
        public static extern void CompilerUnsetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_unset_execution_mode")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_unset_execution_mode"
        )]
        public static extern void CompilerUnsetExecutionMode(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        );

        [NativeName("spvc_compiler_unset_member_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_unset_member_decoration"
        )]
        public static extern void CompilerUnsetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_update_active_builtins")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_update_active_builtins"
        )]
        public static extern void CompilerUpdateActiveBuiltins(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_variable_is_depth_or_compare"
        )]
        public static extern byte CompilerVariableIsDepthOrCompare(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_constant_get_scalar_fp16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_fp16"
        )]
        public static extern float ConstantGetScalarFp16(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_fp32")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_fp32"
        )]
        public static extern float ConstantGetScalarFp32(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_fp64")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_fp64"
        )]
        public static extern double ConstantGetScalarFp64(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_i16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_i16"
        )]
        public static extern int ConstantGetScalarI16(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_i32")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_i32"
        )]
        public static extern int ConstantGetScalarI32(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_i64")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_i64"
        )]
        public static extern long ConstantGetScalarI64(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_i8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_get_scalar_i8")]
        public static extern int ConstantGetScalarI8(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_u16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_u16"
        )]
        public static extern uint ConstantGetScalarU16(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_u32")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_u32"
        )]
        public static extern uint ConstantGetScalarU32(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_u64")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_u64"
        )]
        public static extern ulong ConstantGetScalarU64(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_u8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_get_scalar_u8")]
        public static extern uint ConstantGetScalarU8(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_subconstants")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_subconstants"
        )]
        public static extern void ConstantGetSubconstants(
            CConstantSHandle constant,
            uint** constituents,
            nuint* count
        );

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            CConstantSHandle constant,
            Ref2D<uint> constituents,
            Ref<nuint> count
        )
        {
            fixed (nuint* __dsl_count = count)
            fixed (uint** __dsl_constituents = constituents)
            {
                ConstantGetSubconstants(constant, __dsl_constituents, __dsl_count);
            }
        }

        [NativeName("spvc_constant_get_type")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_get_type")]
        public static extern uint ConstantGetType(CConstantSHandle constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_fp16"
        )]
        public static extern void ConstantSetScalarFp16(
            CConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        );

        [NativeName("spvc_constant_set_scalar_fp32")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_fp32"
        )]
        public static extern void ConstantSetScalarFp32(
            CConstantSHandle constant,
            uint column,
            uint row,
            float value
        );

        [NativeName("spvc_constant_set_scalar_fp64")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_fp64"
        )]
        public static extern void ConstantSetScalarFp64(
            CConstantSHandle constant,
            uint column,
            uint row,
            double value
        );

        [NativeName("spvc_constant_set_scalar_i16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_i16"
        )]
        public static extern void ConstantSetScalarI16(
            CConstantSHandle constant,
            uint column,
            uint row,
            short value
        );

        [NativeName("spvc_constant_set_scalar_i32")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_i32"
        )]
        public static extern void ConstantSetScalarI32(
            CConstantSHandle constant,
            uint column,
            uint row,
            int value
        );

        [NativeName("spvc_constant_set_scalar_i64")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_i64"
        )]
        public static extern void ConstantSetScalarI64(
            CConstantSHandle constant,
            uint column,
            uint row,
            long value
        );

        [NativeName("spvc_constant_set_scalar_i8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_set_scalar_i8")]
        public static extern void ConstantSetScalarI8(
            CConstantSHandle constant,
            uint column,
            uint row,
            sbyte value
        );

        [NativeName("spvc_constant_set_scalar_u16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_u16"
        )]
        public static extern void ConstantSetScalarU16(
            CConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        );

        [NativeName("spvc_constant_set_scalar_u32")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_u32"
        )]
        public static extern void ConstantSetScalarU32(
            CConstantSHandle constant,
            uint column,
            uint row,
            uint value
        );

        [NativeName("spvc_constant_set_scalar_u64")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_u64"
        )]
        public static extern void ConstantSetScalarU64(
            CConstantSHandle constant,
            uint column,
            uint row,
            ulong value
        );

        [NativeName("spvc_constant_set_scalar_u8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_set_scalar_u8")]
        public static extern void ConstantSetScalarU8(
            CConstantSHandle constant,
            uint column,
            uint row,
            byte value
        );

        [NativeName("spvc_context_create")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_context_create")]
        public static extern CResult ContextCreate(CContextSHandle* context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextCreate(Ref<CContextSHandle> context)
        {
            fixed (CContextSHandle* __dsl_context = context)
            {
                return (CResult)ContextCreate(__dsl_context);
            }
        }

        [NativeName("spvc_context_create_compiler")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_create_compiler"
        )]
        public static extern CResult ContextCreateCompiler(
            CContextSHandle context,
            CBackend backend,
            CParsedIrSHandle parsed_ir,
            CCaptureMode mode,
            CCompilerSHandle* compiler
        );

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextCreateCompiler(
            CContextSHandle context,
            CBackend backend,
            CParsedIrSHandle parsed_ir,
            CCaptureMode mode,
            Ref<CCompilerSHandle> compiler
        )
        {
            fixed (CCompilerSHandle* __dsl_compiler = compiler)
            {
                return (CResult)ContextCreateCompiler(
                    context,
                    backend,
                    parsed_ir,
                    mode,
                    __dsl_compiler
                );
            }
        }

        [NativeName("spvc_context_destroy")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_context_destroy")]
        public static extern void ContextDestroy(CContextSHandle context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ContextGetLastErrorString(CContextSHandle context) =>
            (sbyte*)ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_get_last_error_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_get_last_error_string"
        )]
        public static extern sbyte* ContextGetLastErrorStringRaw(CContextSHandle context);

        [NativeName("spvc_context_parse_spirv")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_context_parse_spirv")]
        public static extern CResult ContextParseSpirv(
            CContextSHandle context,
            uint* spirv,
            nuint word_count,
            CParsedIrSHandle* parsed_ir
        );

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextParseSpirv(
            CContextSHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<CParsedIrSHandle> parsed_ir
        )
        {
            fixed (CParsedIrSHandle* __dsl_parsed_ir = parsed_ir)
            fixed (uint* __dsl_spirv = spirv)
            {
                return (CResult)ContextParseSpirv(
                    context,
                    __dsl_spirv,
                    word_count,
                    __dsl_parsed_ir
                );
            }
        }

        [NativeName("spvc_context_release_allocations")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_release_allocations"
        )]
        public static extern void ContextReleaseAllocations(CContextSHandle context);

        [NativeName("spvc_context_set_error_callback")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_set_error_callback"
        )]
        public static extern void ContextSetErrorCallback(
            CContextSHandle context,
            CErrorCallback cb,
            void* userdata
        );

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            CContextSHandle context,
            CErrorCallback cb,
            Ref userdata
        )
        {
            fixed (void* __dsl_userdata = userdata)
            {
                ContextSetErrorCallback(context, cb, __dsl_userdata);
            }
        }

        [NativeName("spvc_get_commit_revision_and_timestamp")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> GetCommitRevisionAndTimestamp() =>
            (sbyte*)GetCommitRevisionAndTimestampRaw();

        [NativeName("spvc_get_commit_revision_and_timestamp")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_get_commit_revision_and_timestamp"
        )]
        public static extern sbyte* GetCommitRevisionAndTimestampRaw();

        [NativeName("spvc_get_version")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_get_version")]
        public static extern void GetVersion(uint* major, uint* minor, uint* patch);

        [NativeName("spvc_get_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVersion(Ref<uint> major, Ref<uint> minor, Ref<uint> patch)
        {
            fixed (uint* __dsl_patch = patch)
            fixed (uint* __dsl_minor = minor)
            fixed (uint* __dsl_major = major)
            {
                GetVersion(__dsl_major, __dsl_minor, __dsl_patch);
            }
        }

        [NativeName("spvc_hlsl_resource_binding_init")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_hlsl_resource_binding_init"
        )]
        public static extern void HlslResourceBindingInit(CHlslResourceBinding* binding);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void HlslResourceBindingInit(Ref<CHlslResourceBinding> binding)
        {
            fixed (CHlslResourceBinding* __dsl_binding = binding)
            {
                HlslResourceBindingInit(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_msl_constexpr_sampler_init"
        )]
        public static extern void MslConstexprSamplerInit(CMslConstexprSampler* sampler);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslConstexprSamplerInit(Ref<CMslConstexprSampler> sampler)
        {
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                MslConstexprSamplerInit(__dsl_sampler);
            }
        }

        [NativeName("spvc_msl_get_aux_buffer_struct_version")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_msl_get_aux_buffer_struct_version"
        )]
        public static extern uint MslGetAuxBufferStructVersion();

        [NativeName("spvc_msl_resource_binding_init")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_msl_resource_binding_init"
        )]
        public static extern void MslResourceBindingInit(CMslResourceBinding* binding);

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit(Ref<CMslResourceBinding> binding)
        {
            fixed (CMslResourceBinding* __dsl_binding = binding)
            {
                MslResourceBindingInit(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_resource_binding_init_2")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_msl_resource_binding_init_2"
        )]
        public static extern void MslResourceBindingInit2(CMslResourceBinding2* binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit2(Ref<CMslResourceBinding2> binding)
        {
            fixed (CMslResourceBinding2* __dsl_binding = binding)
            {
                MslResourceBindingInit2(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init"
        )]
        public static extern void MslSamplerYcbcrConversionInit(CMslSamplerYcbcrConversion* conv);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslSamplerYcbcrConversionInit(Ref<CMslSamplerYcbcrConversion> conv)
        {
            fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
            {
                MslSamplerYcbcrConversionInit(__dsl_conv);
            }
        }

        [NativeName("spvc_msl_shader_input_init")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_msl_shader_input_init")]
        public static extern void MslShaderInputInit(CMslShaderInterfaceVar* input);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInputInit(Ref<CMslShaderInterfaceVar> input)
        {
            fixed (CMslShaderInterfaceVar* __dsl_input = input)
            {
                MslShaderInputInit(__dsl_input);
            }
        }

        [NativeName("spvc_msl_shader_interface_var_init")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_msl_shader_interface_var_init"
        )]
        public static extern void MslShaderInterfaceVarInit(CMslShaderInterfaceVar* var);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit(Ref<CMslShaderInterfaceVar> var)
        {
            fixed (CMslShaderInterfaceVar* __dsl_var = var)
            {
                MslShaderInterfaceVarInit(__dsl_var);
            }
        }

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_msl_shader_interface_var_init_2"
        )]
        public static extern void MslShaderInterfaceVarInit2(CMslShaderInterfaceVar2* var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit2(Ref<CMslShaderInterfaceVar2> var)
        {
            fixed (CMslShaderInterfaceVar2* __dsl_var = var)
            {
                MslShaderInterfaceVarInit2(__dsl_var);
            }
        }

        [NativeName("spvc_msl_vertex_attribute_init")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_msl_vertex_attribute_init"
        )]
        public static extern void MslVertexAttributeInit(CMslVertexAttribute* attr);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslVertexAttributeInit(Ref<CMslVertexAttribute> attr)
        {
            fixed (CMslVertexAttribute* __dsl_attr = attr)
            {
                MslVertexAttributeInit(__dsl_attr);
            }
        }

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        public static extern CResult ResourcesGetBuiltinResourceListForType(
            CResourcesSHandle resources,
            CBuiltinResourceType type,
            CReflectedBuiltinResource** resource_list,
            nuint* resource_size
        );

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ResourcesGetBuiltinResourceListForType(
            CResourcesSHandle resources,
            CBuiltinResourceType type,
            Ref2D<CReflectedBuiltinResource> resource_list,
            Ref<nuint> resource_size
        )
        {
            fixed (nuint* __dsl_resource_size = resource_size)
            fixed (CReflectedBuiltinResource** __dsl_resource_list = resource_list)
            {
                return (CResult)ResourcesGetBuiltinResourceListForType(
                    resources,
                    type,
                    __dsl_resource_list,
                    __dsl_resource_size
                );
            }
        }

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_resources_get_resource_list_for_type"
        )]
        public static extern CResult ResourcesGetResourceListForType(
            CResourcesSHandle resources,
            CResourceType type,
            CReflectedResource** resource_list,
            nuint* resource_size
        );

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ResourcesGetResourceListForType(
            CResourcesSHandle resources,
            CResourceType type,
            Ref2D<CReflectedResource> resource_list,
            Ref<nuint> resource_size
        )
        {
            fixed (nuint* __dsl_resource_size = resource_size)
            fixed (CReflectedResource** __dsl_resource_list = resource_list)
            {
                return (CResult)ResourcesGetResourceListForType(
                    resources,
                    type,
                    __dsl_resource_list,
                    __dsl_resource_size
                );
            }
        }

        [NativeName("spvc_type_array_dimension_is_literal")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_array_dimension_is_literal"
        )]
        public static extern byte TypeArrayDimensionIsLiteral(CTypeSHandle type, uint dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_array_dimension"
        )]
        public static extern uint TypeGetArrayDimension(CTypeSHandle type, uint dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_base_type_id")]
        public static extern uint TypeGetBaseTypeId(CTypeSHandle type);

        [NativeName("spvc_type_get_basetype")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_basetype")]
        public static extern CBasetype TypeGetBasetype(CTypeSHandle type);

        [NativeName("spvc_type_get_bit_width")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_bit_width")]
        public static extern uint TypeGetBitWidth(CTypeSHandle type);

        [NativeName("spvc_type_get_columns")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_columns")]
        public static extern uint TypeGetColumns(CTypeSHandle type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_access_qualifier"
        )]
        public static extern SpvAccessQualifier_ TypeGetImageAccessQualifier(CTypeSHandle type);

        [NativeName("spvc_type_get_image_arrayed")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_image_arrayed")]
        public static extern byte TypeGetImageArrayed(CTypeSHandle type);

        [NativeName("spvc_type_get_image_dimension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_dimension"
        )]
        public static extern SpvDim_ TypeGetImageDimension(CTypeSHandle type);

        [NativeName("spvc_type_get_image_is_depth")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_is_depth"
        )]
        public static extern byte TypeGetImageIsDepth(CTypeSHandle type);

        [NativeName("spvc_type_get_image_is_storage")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_is_storage"
        )]
        public static extern byte TypeGetImageIsStorage(CTypeSHandle type);

        [NativeName("spvc_type_get_image_multisampled")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_multisampled"
        )]
        public static extern byte TypeGetImageMultisampled(CTypeSHandle type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_sampled_type"
        )]
        public static extern uint TypeGetImageSampledType(CTypeSHandle type);

        [NativeName("spvc_type_get_image_storage_format")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_storage_format"
        )]
        public static extern SpvImageFormat_ TypeGetImageStorageFormat(CTypeSHandle type);

        [NativeName("spvc_type_get_member_type")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_member_type")]
        public static extern uint TypeGetMemberType(CTypeSHandle type, uint index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_num_array_dimensions"
        )]
        public static extern uint TypeGetNumArrayDimensions(CTypeSHandle type);

        [NativeName("spvc_type_get_num_member_types")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_num_member_types"
        )]
        public static extern uint TypeGetNumMemberTypes(CTypeSHandle type);

        [NativeName("spvc_type_get_storage_class")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_storage_class")]
        public static extern SpvStorageClass_ TypeGetStorageClass(CTypeSHandle type);

        [NativeName("spvc_type_get_vector_size")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_vector_size")]
        public static extern uint TypeGetVectorSize(CTypeSHandle type);
    }

    public partial class StaticWrapper<T> : ICross
        where T : ICross.Static
    {
        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerAddHeaderLine(CCompilerSHandle compiler, sbyte* line) =>
            T.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerAddHeaderLine(CCompilerSHandle compiler, Ref<sbyte> line) =>
            T.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferGetHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id,
            uint* counter_id
        ) => T.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferGetHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id,
            Ref<uint> counter_id
        ) => T.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferIsHlslCounterBuffer(CCompilerSHandle compiler, uint id) =>
            T.CompilerBufferIsHlslCounterBuffer(compiler, id);

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerBuildCombinedImageSamplers(CCompilerSHandle compiler) =>
            T.CompilerBuildCombinedImageSamplers(compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerBuildDummySamplerForCombinedImages(
            CCompilerSHandle compiler,
            uint* id
        ) => T.CompilerBuildDummySamplerForCombinedImages(compiler, id);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerBuildDummySamplerForCombinedImages(
            CCompilerSHandle compiler,
            Ref<uint> id
        ) => T.CompilerBuildDummySamplerForCombinedImages(compiler, id);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerCompile(CCompilerSHandle compiler, sbyte** source) =>
            T.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerCompile(CCompilerSHandle compiler, Ref2D<sbyte> source) =>
            T.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerCreateCompilerOptions(
            CCompilerSHandle compiler,
            CCompilerOptionsSHandle* options
        ) => T.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerCreateCompilerOptions(
            CCompilerSHandle compiler,
            Ref<CCompilerOptionsSHandle> options
        ) => T.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerCreateShaderResources(
            CCompilerSHandle compiler,
            CResourcesSHandle* resources
        ) => T.CompilerCreateShaderResources(compiler, resources);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerCreateShaderResources(
            CCompilerSHandle compiler,
            Ref<CResourcesSHandle> resources
        ) => T.CompilerCreateShaderResources(compiler, resources);

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerCreateShaderResourcesForActiveVariables(
            CCompilerSHandle compiler,
            CResourcesSHandle* resources,
            CSetSHandle active
        ) => T.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerCreateShaderResourcesForActiveVariables(
            CCompilerSHandle compiler,
            Ref<CResourcesSHandle> resources,
            CSetSHandle active
        ) => T.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

        [NativeName("spvc_compiler_flatten_buffer_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerFlattenBufferBlock(CCompilerSHandle compiler, uint id) =>
            T.CompilerFlattenBufferBlock(compiler, id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetActiveBufferRanges(
            CCompilerSHandle compiler,
            uint id,
            CBufferRange** ranges,
            nuint* num_ranges
        ) => T.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetActiveBufferRanges(
            CCompilerSHandle compiler,
            uint id,
            Ref2D<CBufferRange> ranges,
            Ref<nuint> num_ranges
        ) => T.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetActiveInterfaceVariables(
            CCompilerSHandle compiler,
            CSetSHandle* set
        ) => T.CompilerGetActiveInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetActiveInterfaceVariables(
            CCompilerSHandle compiler,
            Ref<CSetSHandle> set
        ) => T.CompilerGetActiveInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerGetBinaryOffsetForDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            uint* word_offset
        ) => T.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerGetBinaryOffsetForDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            Ref<uint> word_offset
        ) => T.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetBufferBlockDecorations(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_** decorations,
            nuint* num_decorations
        ) => T.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetBufferBlockDecorations(
            CCompilerSHandle compiler,
            uint id,
            Ref2D<SpvDecoration_> decorations,
            Ref<nuint> num_decorations
        ) => T.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetCleansedEntryPointName(
            CCompilerSHandle compiler,
            sbyte* name,
            SpvExecutionModel_ model
        ) => T.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CCompilerSHandle compiler,
            Ref<sbyte> name,
            SpvExecutionModel_ model
        ) => T.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetCombinedImageSamplers(
            CCompilerSHandle compiler,
            CCombinedImageSampler** samplers,
            nuint* num_samplers
        ) => T.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetCombinedImageSamplers(
            CCompilerSHandle compiler,
            Ref2D<CCombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        ) => T.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_constant_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CConstantSHandle CompilerGetConstantHandle(CCompilerSHandle compiler, uint id) =>
            T.CompilerGetConstantHandle(compiler, id);

        [NativeName("spvc_compiler_get_current_id_bound")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetCurrentIdBound(CCompilerSHandle compiler) =>
            T.CompilerGetCurrentIdBound(compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredCapabilities(
            CCompilerSHandle compiler,
            CapabilityHandle* capabilities,
            nuint* num_capabilities
        ) => T.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredCapabilities(
            CCompilerSHandle compiler,
            Ref<CapabilityHandle> capabilities,
            Ref<nuint> num_capabilities
        ) => T.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredExtensions(
            CCompilerSHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        ) => T.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredExtensions(
            CCompilerSHandle compiler,
            Ref3D<sbyte> extensions,
            Ref<nuint> num_extensions
        ) => T.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

        [NativeName("spvc_compiler_get_declared_struct_member_size")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_member_size"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredStructMemberSize(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            nuint* size
        ) => T.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

        [NativeName("spvc_compiler_get_declared_struct_member_size")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_member_size"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredStructMemberSize(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<nuint> size
        ) => T.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredStructSize(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint* size
        ) => T.CompilerGetDeclaredStructSize(compiler, struct_type, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredStructSize(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            Ref<nuint> size
        ) => T.CompilerGetDeclaredStructSize(compiler, struct_type, size);

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredStructSizeRuntimeArray(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint array_size,
            nuint* size
        ) => T.CompilerGetDeclaredStructSizeRuntimeArray(compiler, struct_type, array_size, size);

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetDeclaredStructSizeRuntimeArray(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        ) => T.CompilerGetDeclaredStructSizeRuntimeArray(compiler, struct_type, array_size, size);

        [NativeName("spvc_compiler_get_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => T.CompilerGetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => T.CompilerGetDecorationString(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetDecorationStringRaw(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => T.CompilerGetDecorationStringRaw(compiler, id, decoration);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetEntryPoints(
            CCompilerSHandle compiler,
            CEntryPoint** entry_points,
            nuint* num_entry_points
        ) => T.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetEntryPoints(
            CCompilerSHandle compiler,
            Ref2D<CEntryPoint> entry_points,
            Ref<nuint> num_entry_points
        ) => T.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_execution_mode_argument")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetExecutionModeArgument(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        ) => T.CompilerGetExecutionModeArgument(compiler, mode);

        [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetExecutionModeArgumentByIndex(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode,
            uint index
        ) => T.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

        [NativeName("spvc_compiler_get_execution_model")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public SpvExecutionModel_ CompilerGetExecutionModel(CCompilerSHandle compiler) =>
            T.CompilerGetExecutionModel(compiler);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetExecutionModes(
            CCompilerSHandle compiler,
            SpvExecutionMode_** modes,
            nuint* num_modes
        ) => T.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetExecutionModes(
            CCompilerSHandle compiler,
            Ref2D<SpvExecutionMode_> modes,
            Ref<nuint> num_modes
        ) => T.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) => T.CompilerGetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) => T.CompilerGetMemberDecorationString(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetMemberDecorationStringRaw(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) => T.CompilerGetMemberDecorationStringRaw(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index
        ) => T.CompilerGetMemberName(compiler, id, member_index);

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetMemberNameRaw(
            CCompilerSHandle compiler,
            uint id,
            uint member_index
        ) => T.CompilerGetMemberNameRaw(compiler, id, member_index);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetName(CCompilerSHandle compiler, uint id) =>
            T.CompilerGetName(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetNameRaw(CCompilerSHandle compiler, uint id) =>
            T.CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public nuint CompilerGetNumRequiredExtensions(CCompilerSHandle compiler) =>
            T.CompilerGetNumRequiredExtensions(compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
            CCompilerSHandle compiler,
            uint id
        ) => T.CompilerGetRemappedDeclaredBlockName(compiler, id);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetRemappedDeclaredBlockNameRaw(CCompilerSHandle compiler, uint id) =>
            T.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetRequiredExtension(CCompilerSHandle compiler, nuint index) =>
            T.CompilerGetRequiredExtension(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetRequiredExtensionRaw(CCompilerSHandle compiler, nuint index) =>
            T.CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetSpecializationConstants(
            CCompilerSHandle compiler,
            CSpecializationConstant** constants,
            nuint* num_constants
        ) => T.CompilerGetSpecializationConstants(compiler, constants, num_constants);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerGetSpecializationConstants(
            CCompilerSHandle compiler,
            Ref2D<CSpecializationConstant> constants,
            Ref<nuint> num_constants
        ) => T.CompilerGetSpecializationConstants(compiler, constants, num_constants);

        [NativeName("spvc_compiler_get_type_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CTypeSHandle CompilerGetTypeHandle(CCompilerSHandle compiler, uint id) =>
            T.CompilerGetTypeHandle(compiler, id);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetWorkGroupSizeSpecializationConstants(
            CCompilerSHandle compiler,
            CSpecializationConstant* x,
            CSpecializationConstant* y,
            CSpecializationConstant* z
        ) => T.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetWorkGroupSizeSpecializationConstants(
            CCompilerSHandle compiler,
            Ref<CSpecializationConstant> x,
            Ref<CSpecializationConstant> y,
            Ref<CSpecializationConstant> z
        ) => T.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

        [NativeName("spvc_compiler_has_active_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHasActiveBuiltin(
            CCompilerSHandle compiler,
            SpvBuiltIn_ builtin,
            SpvStorageClass_ storage
        ) => T.CompilerHasActiveBuiltin(compiler, builtin, storage);

        [NativeName("spvc_compiler_has_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHasDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => T.CompilerHasDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_has_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHasMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) => T.CompilerHasMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerHlslAddResourceBinding(
            CCompilerSHandle compiler,
            CHlslResourceBinding* binding
        ) => T.CompilerHlslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerHlslAddResourceBinding(
            CCompilerSHandle compiler,
            Ref<CHlslResourceBinding> binding
        ) => T.CompilerHlslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerHlslAddVertexAttributeRemap(
            CCompilerSHandle compiler,
            CHlslVertexAttributeRemap* remap,
            nuint remaps
        ) => T.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerHlslAddVertexAttributeRemap(
            CCompilerSHandle compiler,
            Ref<CHlslVertexAttributeRemap> remap,
            nuint remaps
        ) => T.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHlslIsResourceUsed(
            CCompilerSHandle compiler,
            SpvExecutionModel_ model,
            uint set,
            uint binding
        ) => T.CompilerHlslIsResourceUsed(compiler, model, set, binding);

        [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerHlslRemapNumWorkgroupsBuiltin(CCompilerSHandle compiler) =>
            T.CompilerHlslRemapNumWorkgroupsBuiltin(compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerHlslSetResourceBindingFlags(CCompilerSHandle compiler, uint flags) =>
            T.CompilerHlslSetResourceBindingFlags(compiler, flags);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerHlslSetRootConstantsLayout(
            CCompilerSHandle compiler,
            CHlslRootConstants* constant_info,
            nuint count
        ) => T.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerHlslSetRootConstantsLayout(
            CCompilerSHandle compiler,
            Ref<CHlslRootConstants> constant_info,
            nuint count
        ) => T.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_install_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerInstallCompilerOptions(
            CCompilerSHandle compiler,
            CCompilerOptionsSHandle options
        ) => T.CompilerInstallCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMaskStageOutputByBuiltin(
            CCompilerSHandle compiler,
            SpvBuiltIn_ builtin
        ) => T.CompilerMaskStageOutputByBuiltin(compiler, builtin);

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMaskStageOutputByLocation(
            CCompilerSHandle compiler,
            uint location,
            uint component
        ) => T.CompilerMaskStageOutputByLocation(compiler, location, component);

        [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddDiscreteDescriptorSet(
            CCompilerSHandle compiler,
            uint desc_set
        ) => T.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddDynamicBuffer(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            uint index
        ) => T.CompilerMslAddDynamicBuffer(compiler, desc_set, binding, index);

        [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddInlineUniformBlock(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding
        ) => T.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddResourceBinding(
            CCompilerSHandle compiler,
            CMslResourceBinding* binding
        ) => T.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddResourceBinding(
            CCompilerSHandle compiler,
            Ref<CMslResourceBinding> binding
        ) => T.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddResourceBinding2(
            CCompilerSHandle compiler,
            CMslResourceBinding2* binding
        ) => T.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddResourceBinding2(
            CCompilerSHandle compiler,
            Ref<CMslResourceBinding2> binding
        ) => T.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddShaderInput(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar* input
        ) => T.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddShaderInput(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar> input
        ) => T.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddShaderInput2(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar2* input
        ) => T.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddShaderInput2(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar2> input
        ) => T.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddShaderOutput(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar* output
        ) => T.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddShaderOutput(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar> output
        ) => T.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddShaderOutput2(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar2* output
        ) => T.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddShaderOutput2(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar2> output
        ) => T.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddVertexAttribute(
            CCompilerSHandle compiler,
            CMslVertexAttribute* attrs
        ) => T.CompilerMslAddVertexAttribute(compiler, attrs);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslAddVertexAttribute(
            CCompilerSHandle compiler,
            Ref<CMslVertexAttribute> attrs
        ) => T.CompilerMslAddVertexAttribute(compiler, attrs);

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerMslGetAutomaticResourceBinding(CCompilerSHandle compiler, uint id) =>
            T.CompilerMslGetAutomaticResourceBinding(compiler, id);

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerMslGetAutomaticResourceBindingSecondary(
            CCompilerSHandle compiler,
            uint id
        ) => T.CompilerMslGetAutomaticResourceBindingSecondary(compiler, id);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CCompilerSHandle compiler) =>
            T.CompilerMslGetCombinedSamplerSuffix(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CCompilerSHandle compiler) =>
            T.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsRasterizationDisabled(CCompilerSHandle compiler) =>
            T.CompilerMslIsRasterizationDisabled(compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsResourceUsed(
            CCompilerSHandle compiler,
            SpvExecutionModel_ model,
            uint set,
            uint binding
        ) => T.CompilerMslIsResourceUsed(compiler, model, set, binding);

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsShaderInputUsed(CCompilerSHandle compiler, uint location) =>
            T.CompilerMslIsShaderInputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsShaderOutputUsed(CCompilerSHandle compiler, uint location) =>
            T.CompilerMslIsShaderOutputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsVertexAttributeUsed(CCompilerSHandle compiler, uint location) =>
            T.CompilerMslIsVertexAttributeUsed(compiler, location);

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsAuxBuffer(CCompilerSHandle compiler) =>
            T.CompilerMslNeedsAuxBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsBufferSizeBuffer(CCompilerSHandle compiler) =>
            T.CompilerMslNeedsBufferSizeBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsInputThreadgroupMem(CCompilerSHandle compiler) =>
            T.CompilerMslNeedsInputThreadgroupMem(compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsOutputBuffer(CCompilerSHandle compiler) =>
            T.CompilerMslNeedsOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsPatchOutputBuffer(CCompilerSHandle compiler) =>
            T.CompilerMslNeedsPatchOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsSwizzleBuffer(CCompilerSHandle compiler) =>
            T.CompilerMslNeedsSwizzleBuffer(compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslRemapConstexprSampler(
            CCompilerSHandle compiler,
            uint id,
            CMslConstexprSampler* sampler
        ) => T.CompilerMslRemapConstexprSampler(compiler, id, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslRemapConstexprSampler(
            CCompilerSHandle compiler,
            uint id,
            Ref<CMslConstexprSampler> sampler
        ) => T.CompilerMslRemapConstexprSampler(compiler, id, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslRemapConstexprSamplerByBinding(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            CMslConstexprSampler* sampler
        ) => T.CompilerMslRemapConstexprSamplerByBinding(compiler, desc_set, binding, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslRemapConstexprSamplerByBinding(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<CMslConstexprSampler> sampler
        ) => T.CompilerMslRemapConstexprSamplerByBinding(compiler, desc_set, binding, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            CMslConstexprSampler* sampler,
            CMslSamplerYcbcrConversion* conv
        ) =>
            T.CompilerMslRemapConstexprSamplerByBindingYcbcr(
                compiler,
                desc_set,
                binding,
                sampler,
                conv
            );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<CMslConstexprSampler> sampler,
            Ref<CMslSamplerYcbcrConversion> conv
        ) =>
            T.CompilerMslRemapConstexprSamplerByBindingYcbcr(
                compiler,
                desc_set,
                binding,
                sampler,
                conv
            );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslRemapConstexprSamplerYcbcr(
            CCompilerSHandle compiler,
            uint id,
            CMslConstexprSampler* sampler,
            CMslSamplerYcbcrConversion* conv
        ) => T.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslRemapConstexprSamplerYcbcr(
            CCompilerSHandle compiler,
            uint id,
            Ref<CMslConstexprSampler> sampler,
            Ref<CMslSamplerYcbcrConversion> conv
        ) => T.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

        [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslSetArgumentBufferDeviceAddressSpace(
            CCompilerSHandle compiler,
            uint desc_set,
            byte device_address
        ) => T.CompilerMslSetArgumentBufferDeviceAddressSpace(compiler, desc_set, device_address);

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslSetCombinedSamplerSuffix(
            CCompilerSHandle compiler,
            sbyte* suffix
        ) => T.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslSetCombinedSamplerSuffix(
            CCompilerSHandle compiler,
            Ref<sbyte> suffix
        ) => T.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

        [NativeName("spvc_compiler_msl_set_fragment_output_components")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_fragment_output_components"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerMslSetFragmentOutputComponents(
            CCompilerSHandle compiler,
            uint location,
            uint components
        ) => T.CompilerMslSetFragmentOutputComponents(compiler, location, components);

        [NativeName("spvc_compiler_options_set_bool")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerOptionsSetBool(
            CCompilerOptionsSHandle options,
            CCompilerOption option,
            byte value
        ) => T.CompilerOptionsSetBool(options, option, value);

        [NativeName("spvc_compiler_options_set_uint")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerOptionsSetUint(
            CCompilerOptionsSHandle options,
            CCompilerOption option,
            uint value
        ) => T.CompilerOptionsSetUint(options, option, value);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerRenameEntryPoint(
            CCompilerSHandle compiler,
            sbyte* old_name,
            sbyte* new_name,
            SpvExecutionModel_ model
        ) => T.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerRenameEntryPoint(
            CCompilerSHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            SpvExecutionModel_ model
        ) => T.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerRequireExtension(CCompilerSHandle compiler, sbyte* ext) =>
            T.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerRequireExtension(CCompilerSHandle compiler, Ref<sbyte> ext) =>
            T.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_set_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            uint argument
        ) => T.CompilerSetDecoration(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            sbyte* argument
        ) => T.CompilerSetDecorationString(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            Ref<sbyte> argument
        ) => T.CompilerSetDecorationString(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_enabled_interface_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_enabled_interface_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerSetEnabledInterfaceVariables(
            CCompilerSHandle compiler,
            CSetSHandle set
        ) => T.CompilerSetEnabledInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerSetEntryPoint(
            CCompilerSHandle compiler,
            sbyte* name,
            SpvExecutionModel_ model
        ) => T.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerSetEntryPoint(
            CCompilerSHandle compiler,
            Ref<sbyte> name,
            SpvExecutionModel_ model
        ) => T.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetExecutionMode(CCompilerSHandle compiler, SpvExecutionMode_ mode) =>
            T.CompilerSetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_execution_mode_with_arguments"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetExecutionModeWithArguments(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode,
            uint arg0,
            uint arg1,
            uint arg2
        ) => T.CompilerSetExecutionModeWithArguments(compiler, mode, arg0, arg1, arg2);

        [NativeName("spvc_compiler_set_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            uint argument
        ) => T.CompilerSetMemberDecoration(compiler, id, member_index, decoration, argument);

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            sbyte* argument
        ) => T.CompilerSetMemberDecorationString(compiler, id, member_index, decoration, argument);

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            Ref<sbyte> argument
        ) => T.CompilerSetMemberDecorationString(compiler, id, member_index, decoration, argument);

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            sbyte* argument
        ) => T.CompilerSetMemberName(compiler, id, member_index, argument);

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            Ref<sbyte> argument
        ) => T.CompilerSetMemberName(compiler, id, member_index, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetName(CCompilerSHandle compiler, uint id, sbyte* argument) =>
            T.CompilerSetName(compiler, id, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetName(CCompilerSHandle compiler, uint id, Ref<sbyte> argument) =>
            T.CompilerSetName(compiler, id, argument);

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerTypeStructMemberArrayStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* stride
        ) => T.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerTypeStructMemberArrayStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> stride
        ) => T.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

        [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_matrix_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerTypeStructMemberMatrixStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* stride
        ) => T.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

        [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_matrix_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerTypeStructMemberMatrixStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> stride
        ) => T.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerTypeStructMemberOffset(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* offset
        ) => T.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult CompilerTypeStructMemberOffset(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> offset
        ) => T.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_unset_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => T.CompilerUnsetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_unset_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetExecutionMode(CCompilerSHandle compiler, SpvExecutionMode_ mode) =>
            T.CompilerUnsetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_unset_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) => T.CompilerUnsetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_update_active_builtins")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUpdateActiveBuiltins(CCompilerSHandle compiler) =>
            T.CompilerUpdateActiveBuiltins(compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerVariableIsDepthOrCompare(CCompilerSHandle compiler, uint id) =>
            T.CompilerVariableIsDepthOrCompare(compiler, id);

        [NativeName("spvc_constant_get_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float ConstantGetScalarFp16(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float ConstantGetScalarFp32(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public double ConstantGetScalarFp64(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI16(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI32(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public long ConstantGetScalarI64(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI8(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI8(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU16(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU32(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ulong ConstantGetScalarU64(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU8(CConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU8(constant, column, row);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantGetSubconstants(
            CConstantSHandle constant,
            uint** constituents,
            nuint* count
        ) => T.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantGetSubconstants(
            CConstantSHandle constant,
            Ref2D<uint> constituents,
            Ref<nuint> count
        ) => T.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetType(CConstantSHandle constant) => T.ConstantGetType(constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarFp16(
            CConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        ) => T.ConstantSetScalarFp16(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarFp32(
            CConstantSHandle constant,
            uint column,
            uint row,
            float value
        ) => T.ConstantSetScalarFp32(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarFp64(
            CConstantSHandle constant,
            uint column,
            uint row,
            double value
        ) => T.ConstantSetScalarFp64(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarI16(
            CConstantSHandle constant,
            uint column,
            uint row,
            short value
        ) => T.ConstantSetScalarI16(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarI32(
            CConstantSHandle constant,
            uint column,
            uint row,
            int value
        ) => T.ConstantSetScalarI32(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarI64(
            CConstantSHandle constant,
            uint column,
            uint row,
            long value
        ) => T.ConstantSetScalarI64(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarI8(
            CConstantSHandle constant,
            uint column,
            uint row,
            sbyte value
        ) => T.ConstantSetScalarI8(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarU16(
            CConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        ) => T.ConstantSetScalarU16(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarU32(
            CConstantSHandle constant,
            uint column,
            uint row,
            uint value
        ) => T.ConstantSetScalarU32(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarU64(
            CConstantSHandle constant,
            uint column,
            uint row,
            ulong value
        ) => T.ConstantSetScalarU64(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarU8(
            CConstantSHandle constant,
            uint column,
            uint row,
            byte value
        ) => T.ConstantSetScalarU8(constant, column, row, value);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ContextCreate(CContextSHandle* context) => T.ContextCreate(context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ContextCreate(Ref<CContextSHandle> context) => T.ContextCreate(context);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ContextCreateCompiler(
            CContextSHandle context,
            CBackend backend,
            CParsedIrSHandle parsed_ir,
            CCaptureMode mode,
            CCompilerSHandle* compiler
        ) => T.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ContextCreateCompiler(
            CContextSHandle context,
            CBackend backend,
            CParsedIrSHandle parsed_ir,
            CCaptureMode mode,
            Ref<CCompilerSHandle> compiler
        ) => T.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_destroy")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextDestroy(CContextSHandle context) => T.ContextDestroy(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> ContextGetLastErrorString(CContextSHandle context) =>
            T.ContextGetLastErrorString(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* ContextGetLastErrorStringRaw(CContextSHandle context) =>
            T.ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ContextParseSpirv(
            CContextSHandle context,
            uint* spirv,
            nuint word_count,
            CParsedIrSHandle* parsed_ir
        ) => T.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ContextParseSpirv(
            CContextSHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<CParsedIrSHandle> parsed_ir
        ) => T.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_release_allocations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextReleaseAllocations(CContextSHandle context) =>
            T.ContextReleaseAllocations(context);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextSetErrorCallback(
            CContextSHandle context,
            CErrorCallback cb,
            void* userdata
        ) => T.ContextSetErrorCallback(context, cb, userdata);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextSetErrorCallback(
            CContextSHandle context,
            CErrorCallback cb,
            Ref userdata
        ) => T.ContextSetErrorCallback(context, cb, userdata);

        [NativeName("spvc_get_commit_revision_and_timestamp")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> GetCommitRevisionAndTimestamp() => T.GetCommitRevisionAndTimestamp();

        [NativeName("spvc_get_commit_revision_and_timestamp")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* GetCommitRevisionAndTimestampRaw() => T.GetCommitRevisionAndTimestampRaw();

        [NativeName("spvc_get_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetVersion(uint* major, uint* minor, uint* patch) =>
            T.GetVersion(major, minor, patch);

        [NativeName("spvc_get_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetVersion(Ref<uint> major, Ref<uint> minor, Ref<uint> patch) =>
            T.GetVersion(major, minor, patch);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void HlslResourceBindingInit(CHlslResourceBinding* binding) =>
            T.HlslResourceBindingInit(binding);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void HlslResourceBindingInit(Ref<CHlslResourceBinding> binding) =>
            T.HlslResourceBindingInit(binding);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslConstexprSamplerInit(CMslConstexprSampler* sampler) =>
            T.MslConstexprSamplerInit(sampler);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslConstexprSamplerInit(Ref<CMslConstexprSampler> sampler) =>
            T.MslConstexprSamplerInit(sampler);

        [NativeName("spvc_msl_get_aux_buffer_struct_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_get_aux_buffer_struct_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint MslGetAuxBufferStructVersion() => T.MslGetAuxBufferStructVersion();

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslResourceBindingInit(CMslResourceBinding* binding) =>
            T.MslResourceBindingInit(binding);

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslResourceBindingInit(Ref<CMslResourceBinding> binding) =>
            T.MslResourceBindingInit(binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslResourceBindingInit2(CMslResourceBinding2* binding) =>
            T.MslResourceBindingInit2(binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslResourceBindingInit2(Ref<CMslResourceBinding2> binding) =>
            T.MslResourceBindingInit2(binding);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslSamplerYcbcrConversionInit(CMslSamplerYcbcrConversion* conv) =>
            T.MslSamplerYcbcrConversionInit(conv);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslSamplerYcbcrConversionInit(Ref<CMslSamplerYcbcrConversion> conv) =>
            T.MslSamplerYcbcrConversionInit(conv);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInputInit(CMslShaderInterfaceVar* input) =>
            T.MslShaderInputInit(input);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInputInit(Ref<CMslShaderInterfaceVar> input) =>
            T.MslShaderInputInit(input);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInterfaceVarInit(CMslShaderInterfaceVar* var) =>
            T.MslShaderInterfaceVarInit(var);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInterfaceVarInit(Ref<CMslShaderInterfaceVar> var) =>
            T.MslShaderInterfaceVarInit(var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInterfaceVarInit2(CMslShaderInterfaceVar2* var) =>
            T.MslShaderInterfaceVarInit2(var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInterfaceVarInit2(Ref<CMslShaderInterfaceVar2> var) =>
            T.MslShaderInterfaceVarInit2(var);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslVertexAttributeInit(CMslVertexAttribute* attr) =>
            T.MslVertexAttributeInit(attr);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslVertexAttributeInit(Ref<CMslVertexAttribute> attr) =>
            T.MslVertexAttributeInit(attr);

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ResourcesGetBuiltinResourceListForType(
            CResourcesSHandle resources,
            CBuiltinResourceType type,
            CReflectedBuiltinResource** resource_list,
            nuint* resource_size
        ) =>
            T.ResourcesGetBuiltinResourceListForType(resources, type, resource_list, resource_size);

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ResourcesGetBuiltinResourceListForType(
            CResourcesSHandle resources,
            CBuiltinResourceType type,
            Ref2D<CReflectedBuiltinResource> resource_list,
            Ref<nuint> resource_size
        ) =>
            T.ResourcesGetBuiltinResourceListForType(resources, type, resource_list, resource_size);

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ResourcesGetResourceListForType(
            CResourcesSHandle resources,
            CResourceType type,
            CReflectedResource** resource_list,
            nuint* resource_size
        ) => T.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CResult ResourcesGetResourceListForType(
            CResourcesSHandle resources,
            CResourceType type,
            Ref2D<CReflectedResource> resource_list,
            Ref<nuint> resource_size
        ) => T.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

        [NativeName("spvc_type_array_dimension_is_literal")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeArrayDimensionIsLiteral(CTypeSHandle type, uint dimension) =>
            T.TypeArrayDimensionIsLiteral(type, dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetArrayDimension(CTypeSHandle type, uint dimension) =>
            T.TypeGetArrayDimension(type, dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetBaseTypeId(CTypeSHandle type) => T.TypeGetBaseTypeId(type);

        [NativeName("spvc_type_get_basetype")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public CBasetype TypeGetBasetype(CTypeSHandle type) => T.TypeGetBasetype(type);

        [NativeName("spvc_type_get_bit_width")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetBitWidth(CTypeSHandle type) => T.TypeGetBitWidth(type);

        [NativeName("spvc_type_get_columns")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetColumns(CTypeSHandle type) => T.TypeGetColumns(type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public SpvAccessQualifier_ TypeGetImageAccessQualifier(CTypeSHandle type) =>
            T.TypeGetImageAccessQualifier(type);

        [NativeName("spvc_type_get_image_arrayed")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageArrayed(CTypeSHandle type) => T.TypeGetImageArrayed(type);

        [NativeName("spvc_type_get_image_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public SpvDim_ TypeGetImageDimension(CTypeSHandle type) => T.TypeGetImageDimension(type);

        [NativeName("spvc_type_get_image_is_depth")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageIsDepth(CTypeSHandle type) => T.TypeGetImageIsDepth(type);

        [NativeName("spvc_type_get_image_is_storage")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageIsStorage(CTypeSHandle type) => T.TypeGetImageIsStorage(type);

        [NativeName("spvc_type_get_image_multisampled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageMultisampled(CTypeSHandle type) => T.TypeGetImageMultisampled(type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetImageSampledType(CTypeSHandle type) => T.TypeGetImageSampledType(type);

        [NativeName("spvc_type_get_image_storage_format")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public SpvImageFormat_ TypeGetImageStorageFormat(CTypeSHandle type) =>
            T.TypeGetImageStorageFormat(type);

        [NativeName("spvc_type_get_member_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetMemberType(CTypeSHandle type, uint index) =>
            T.TypeGetMemberType(type, index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetNumArrayDimensions(CTypeSHandle type) =>
            T.TypeGetNumArrayDimensions(type);

        [NativeName("spvc_type_get_num_member_types")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetNumMemberTypes(CTypeSHandle type) => T.TypeGetNumMemberTypes(type);

        [NativeName("spvc_type_get_storage_class")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public SpvStorageClass_ TypeGetStorageClass(CTypeSHandle type) =>
            T.TypeGetStorageClass(type);

        [NativeName("spvc_type_get_vector_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetVectorSize(CTypeSHandle type) => T.TypeGetVectorSize(type);
    }

    public partial class ThisThread
    {
        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerAddHeaderLine(CCompilerSHandle compiler, sbyte* line) =>
            Underlying.Value!.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerAddHeaderLine(CCompilerSHandle compiler, Ref<sbyte> line)
        {
            fixed (sbyte* __dsl_line = line)
            {
                return (CResult)CompilerAddHeaderLine(compiler, __dsl_line);
            }
        }

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferGetHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id,
            uint* counter_id
        ) => Underlying.Value!.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferGetHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id,
            Ref<uint> counter_id
        )
        {
            fixed (uint* __dsl_counter_id = counter_id)
            {
                return (byte)CompilerBufferGetHlslCounterBuffer(compiler, id, __dsl_counter_id);
            }
        }

        [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferIsHlslCounterBuffer(CCompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerBufferIsHlslCounterBuffer(compiler, id);

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerBuildCombinedImageSamplers(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerBuildCombinedImageSamplers(compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerBuildDummySamplerForCombinedImages(
            CCompilerSHandle compiler,
            uint* id
        ) => Underlying.Value!.CompilerBuildDummySamplerForCombinedImages(compiler, id);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerBuildDummySamplerForCombinedImages(
            CCompilerSHandle compiler,
            Ref<uint> id
        )
        {
            fixed (uint* __dsl_id = id)
            {
                return (CResult)CompilerBuildDummySamplerForCombinedImages(compiler, __dsl_id);
            }
        }

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCompile(CCompilerSHandle compiler, sbyte** source) =>
            Underlying.Value!.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCompile(CCompilerSHandle compiler, Ref2D<sbyte> source)
        {
            fixed (sbyte** __dsl_source = source)
            {
                return (CResult)CompilerCompile(compiler, __dsl_source);
            }
        }

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateCompilerOptions(
            CCompilerSHandle compiler,
            CCompilerOptionsSHandle* options
        ) => Underlying.Value!.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateCompilerOptions(
            CCompilerSHandle compiler,
            Ref<CCompilerOptionsSHandle> options
        )
        {
            fixed (CCompilerOptionsSHandle* __dsl_options = options)
            {
                return (CResult)CompilerCreateCompilerOptions(compiler, __dsl_options);
            }
        }

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateShaderResources(
            CCompilerSHandle compiler,
            CResourcesSHandle* resources
        ) => Underlying.Value!.CompilerCreateShaderResources(compiler, resources);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateShaderResources(
            CCompilerSHandle compiler,
            Ref<CResourcesSHandle> resources
        )
        {
            fixed (CResourcesSHandle* __dsl_resources = resources)
            {
                return (CResult)CompilerCreateShaderResources(compiler, __dsl_resources);
            }
        }

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateShaderResourcesForActiveVariables(
            CCompilerSHandle compiler,
            CResourcesSHandle* resources,
            CSetSHandle active
        ) =>
            Underlying.Value!.CompilerCreateShaderResourcesForActiveVariables(
                compiler,
                resources,
                active
            );

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerCreateShaderResourcesForActiveVariables(
            CCompilerSHandle compiler,
            Ref<CResourcesSHandle> resources,
            CSetSHandle active
        )
        {
            fixed (CResourcesSHandle* __dsl_resources = resources)
            {
                return (CResult)CompilerCreateShaderResourcesForActiveVariables(
                    compiler,
                    __dsl_resources,
                    active
                );
            }
        }

        [NativeName("spvc_compiler_flatten_buffer_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerFlattenBufferBlock(CCompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerFlattenBufferBlock(compiler, id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetActiveBufferRanges(
            CCompilerSHandle compiler,
            uint id,
            CBufferRange** ranges,
            nuint* num_ranges
        ) => Underlying.Value!.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetActiveBufferRanges(
            CCompilerSHandle compiler,
            uint id,
            Ref2D<CBufferRange> ranges,
            Ref<nuint> num_ranges
        )
        {
            fixed (nuint* __dsl_num_ranges = num_ranges)
            fixed (CBufferRange** __dsl_ranges = ranges)
            {
                return (CResult)CompilerGetActiveBufferRanges(
                    compiler,
                    id,
                    __dsl_ranges,
                    __dsl_num_ranges
                );
            }
        }

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetActiveInterfaceVariables(
            CCompilerSHandle compiler,
            CSetSHandle* set
        ) => Underlying.Value!.CompilerGetActiveInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetActiveInterfaceVariables(
            CCompilerSHandle compiler,
            Ref<CSetSHandle> set
        )
        {
            fixed (CSetSHandle* __dsl_set = set)
            {
                return (CResult)CompilerGetActiveInterfaceVariables(compiler, __dsl_set);
            }
        }

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerGetBinaryOffsetForDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            uint* word_offset
        ) =>
            Underlying.Value!.CompilerGetBinaryOffsetForDecoration(
                compiler,
                id,
                decoration,
                word_offset
            );

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerGetBinaryOffsetForDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            Ref<uint> word_offset
        )
        {
            fixed (uint* __dsl_word_offset = word_offset)
            {
                return (byte)CompilerGetBinaryOffsetForDecoration(
                    compiler,
                    id,
                    decoration,
                    __dsl_word_offset
                );
            }
        }

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetBufferBlockDecorations(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_** decorations,
            nuint* num_decorations
        ) =>
            Underlying.Value!.CompilerGetBufferBlockDecorations(
                compiler,
                id,
                decorations,
                num_decorations
            );

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetBufferBlockDecorations(
            CCompilerSHandle compiler,
            uint id,
            Ref2D<SpvDecoration_> decorations,
            Ref<nuint> num_decorations
        )
        {
            fixed (nuint* __dsl_num_decorations = num_decorations)
            fixed (SpvDecoration_** __dsl_decorations = decorations)
            {
                return (CResult)CompilerGetBufferBlockDecorations(
                    compiler,
                    id,
                    __dsl_decorations,
                    __dsl_num_decorations
                );
            }
        }

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetCleansedEntryPointName(
            CCompilerSHandle compiler,
            sbyte* name,
            SpvExecutionModel_ model
        ) => Underlying.Value!.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CCompilerSHandle compiler,
            Ref<sbyte> name,
            SpvExecutionModel_ model
        )
        {
            fixed (sbyte* __dsl_name = name)
            {
                return (sbyte*)CompilerGetCleansedEntryPointName(compiler, __dsl_name, model);
            }
        }

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetCombinedImageSamplers(
            CCompilerSHandle compiler,
            CCombinedImageSampler** samplers,
            nuint* num_samplers
        ) => Underlying.Value!.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetCombinedImageSamplers(
            CCompilerSHandle compiler,
            Ref2D<CCombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        )
        {
            fixed (nuint* __dsl_num_samplers = num_samplers)
            fixed (CCombinedImageSampler** __dsl_samplers = samplers)
            {
                return (CResult)CompilerGetCombinedImageSamplers(
                    compiler,
                    __dsl_samplers,
                    __dsl_num_samplers
                );
            }
        }

        [NativeName("spvc_compiler_get_constant_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CConstantSHandle CompilerGetConstantHandle(
            CCompilerSHandle compiler,
            uint id
        ) => Underlying.Value!.CompilerGetConstantHandle(compiler, id);

        [NativeName("spvc_compiler_get_current_id_bound")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetCurrentIdBound(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerGetCurrentIdBound(compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredCapabilities(
            CCompilerSHandle compiler,
            CapabilityHandle* capabilities,
            nuint* num_capabilities
        ) =>
            Underlying.Value!.CompilerGetDeclaredCapabilities(
                compiler,
                capabilities,
                num_capabilities
            );

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredCapabilities(
            CCompilerSHandle compiler,
            Ref<CapabilityHandle> capabilities,
            Ref<nuint> num_capabilities
        )
        {
            fixed (nuint* __dsl_num_capabilities = num_capabilities)
            fixed (CapabilityHandle* __dsl_capabilities = capabilities)
            {
                return (CResult)CompilerGetDeclaredCapabilities(
                    compiler,
                    __dsl_capabilities,
                    __dsl_num_capabilities
                );
            }
        }

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredExtensions(
            CCompilerSHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        ) => Underlying.Value!.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredExtensions(
            CCompilerSHandle compiler,
            Ref3D<sbyte> extensions,
            Ref<nuint> num_extensions
        )
        {
            fixed (nuint* __dsl_num_extensions = num_extensions)
            fixed (sbyte*** __dsl_extensions = extensions)
            {
                return (CResult)CompilerGetDeclaredExtensions(
                    compiler,
                    __dsl_extensions,
                    __dsl_num_extensions
                );
            }
        }

        [NativeName("spvc_compiler_get_declared_struct_member_size")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_member_size"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructMemberSize(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            nuint* size
        ) => Underlying.Value!.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

        [NativeName("spvc_compiler_get_declared_struct_member_size")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_member_size"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructMemberSize(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (CResult)CompilerGetDeclaredStructMemberSize(
                    compiler,
                    type,
                    index,
                    __dsl_size
                );
            }
        }

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructSize(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint* size
        ) => Underlying.Value!.CompilerGetDeclaredStructSize(compiler, struct_type, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructSize(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (CResult)CompilerGetDeclaredStructSize(compiler, struct_type, __dsl_size);
            }
        }

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructSizeRuntimeArray(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint array_size,
            nuint* size
        ) =>
            Underlying.Value!.CompilerGetDeclaredStructSizeRuntimeArray(
                compiler,
                struct_type,
                array_size,
                size
            );

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetDeclaredStructSizeRuntimeArray(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (CResult)CompilerGetDeclaredStructSizeRuntimeArray(
                    compiler,
                    struct_type,
                    array_size,
                    __dsl_size
                );
            }
        }

        [NativeName("spvc_compiler_get_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => Underlying.Value!.CompilerGetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => Underlying.Value!.CompilerGetDecorationString(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetDecorationStringRaw(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => Underlying.Value!.CompilerGetDecorationStringRaw(compiler, id, decoration);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetEntryPoints(
            CCompilerSHandle compiler,
            CEntryPoint** entry_points,
            nuint* num_entry_points
        ) => Underlying.Value!.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetEntryPoints(
            CCompilerSHandle compiler,
            Ref2D<CEntryPoint> entry_points,
            Ref<nuint> num_entry_points
        )
        {
            fixed (nuint* __dsl_num_entry_points = num_entry_points)
            fixed (CEntryPoint** __dsl_entry_points = entry_points)
            {
                return (CResult)CompilerGetEntryPoints(
                    compiler,
                    __dsl_entry_points,
                    __dsl_num_entry_points
                );
            }
        }

        [NativeName("spvc_compiler_get_execution_mode_argument")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetExecutionModeArgument(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        ) => Underlying.Value!.CompilerGetExecutionModeArgument(compiler, mode);

        [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetExecutionModeArgumentByIndex(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode,
            uint index
        ) => Underlying.Value!.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

        [NativeName("spvc_compiler_get_execution_model")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static SpvExecutionModel_ CompilerGetExecutionModel(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerGetExecutionModel(compiler);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetExecutionModes(
            CCompilerSHandle compiler,
            SpvExecutionMode_** modes,
            nuint* num_modes
        ) => Underlying.Value!.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetExecutionModes(
            CCompilerSHandle compiler,
            Ref2D<SpvExecutionMode_> modes,
            Ref<nuint> num_modes
        )
        {
            fixed (nuint* __dsl_num_modes = num_modes)
            fixed (SpvExecutionMode_** __dsl_modes = modes)
            {
                return (CResult)CompilerGetExecutionModes(compiler, __dsl_modes, __dsl_num_modes);
            }
        }

        [NativeName("spvc_compiler_get_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) => Underlying.Value!.CompilerGetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) =>
            Underlying.Value!.CompilerGetMemberDecorationString(
                compiler,
                id,
                member_index,
                decoration
            );

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetMemberDecorationStringRaw(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) =>
            Underlying.Value!.CompilerGetMemberDecorationStringRaw(
                compiler,
                id,
                member_index,
                decoration
            );

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index
        ) => Underlying.Value!.CompilerGetMemberName(compiler, id, member_index);

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetMemberNameRaw(
            CCompilerSHandle compiler,
            uint id,
            uint member_index
        ) => Underlying.Value!.CompilerGetMemberNameRaw(compiler, id, member_index);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetName(CCompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerGetName(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetNameRaw(CCompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static nuint CompilerGetNumRequiredExtensions(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerGetNumRequiredExtensions(compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
            CCompilerSHandle compiler,
            uint id
        ) => Underlying.Value!.CompilerGetRemappedDeclaredBlockName(compiler, id);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetRemappedDeclaredBlockNameRaw(
            CCompilerSHandle compiler,
            uint id
        ) => Underlying.Value!.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRequiredExtension(
            CCompilerSHandle compiler,
            nuint index
        ) => Underlying.Value!.CompilerGetRequiredExtension(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetRequiredExtensionRaw(
            CCompilerSHandle compiler,
            nuint index
        ) => Underlying.Value!.CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetSpecializationConstants(
            CCompilerSHandle compiler,
            CSpecializationConstant** constants,
            nuint* num_constants
        ) =>
            Underlying.Value!.CompilerGetSpecializationConstants(
                compiler,
                constants,
                num_constants
            );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerGetSpecializationConstants(
            CCompilerSHandle compiler,
            Ref2D<CSpecializationConstant> constants,
            Ref<nuint> num_constants
        )
        {
            fixed (nuint* __dsl_num_constants = num_constants)
            fixed (CSpecializationConstant** __dsl_constants = constants)
            {
                return (CResult)CompilerGetSpecializationConstants(
                    compiler,
                    __dsl_constants,
                    __dsl_num_constants
                );
            }
        }

        [NativeName("spvc_compiler_get_type_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CTypeSHandle CompilerGetTypeHandle(CCompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerGetTypeHandle(compiler, id);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetWorkGroupSizeSpecializationConstants(
            CCompilerSHandle compiler,
            CSpecializationConstant* x,
            CSpecializationConstant* y,
            CSpecializationConstant* z
        ) => Underlying.Value!.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetWorkGroupSizeSpecializationConstants(
            CCompilerSHandle compiler,
            Ref<CSpecializationConstant> x,
            Ref<CSpecializationConstant> y,
            Ref<CSpecializationConstant> z
        )
        {
            fixed (CSpecializationConstant* __dsl_z = z)
            fixed (CSpecializationConstant* __dsl_y = y)
            fixed (CSpecializationConstant* __dsl_x = x)
            {
                return (uint)CompilerGetWorkGroupSizeSpecializationConstants(
                    compiler,
                    __dsl_x,
                    __dsl_y,
                    __dsl_z
                );
            }
        }

        [NativeName("spvc_compiler_has_active_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHasActiveBuiltin(
            CCompilerSHandle compiler,
            SpvBuiltIn_ builtin,
            SpvStorageClass_ storage
        ) => Underlying.Value!.CompilerHasActiveBuiltin(compiler, builtin, storage);

        [NativeName("spvc_compiler_has_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHasDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => Underlying.Value!.CompilerHasDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_has_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHasMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) => Underlying.Value!.CompilerHasMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslAddResourceBinding(
            CCompilerSHandle compiler,
            CHlslResourceBinding* binding
        ) => Underlying.Value!.CompilerHlslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslAddResourceBinding(
            CCompilerSHandle compiler,
            Ref<CHlslResourceBinding> binding
        )
        {
            fixed (CHlslResourceBinding* __dsl_binding = binding)
            {
                return (CResult)CompilerHlslAddResourceBinding(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslAddVertexAttributeRemap(
            CCompilerSHandle compiler,
            CHlslVertexAttributeRemap* remap,
            nuint remaps
        ) => Underlying.Value!.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslAddVertexAttributeRemap(
            CCompilerSHandle compiler,
            Ref<CHlslVertexAttributeRemap> remap,
            nuint remaps
        )
        {
            fixed (CHlslVertexAttributeRemap* __dsl_remap = remap)
            {
                return (CResult)CompilerHlslAddVertexAttributeRemap(compiler, __dsl_remap, remaps);
            }
        }

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHlslIsResourceUsed(
            CCompilerSHandle compiler,
            SpvExecutionModel_ model,
            uint set,
            uint binding
        ) => Underlying.Value!.CompilerHlslIsResourceUsed(compiler, model, set, binding);

        [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerHlslRemapNumWorkgroupsBuiltin(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerHlslRemapNumWorkgroupsBuiltin(compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslSetResourceBindingFlags(
            CCompilerSHandle compiler,
            uint flags
        ) => Underlying.Value!.CompilerHlslSetResourceBindingFlags(compiler, flags);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslSetRootConstantsLayout(
            CCompilerSHandle compiler,
            CHlslRootConstants* constant_info,
            nuint count
        ) => Underlying.Value!.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerHlslSetRootConstantsLayout(
            CCompilerSHandle compiler,
            Ref<CHlslRootConstants> constant_info,
            nuint count
        )
        {
            fixed (CHlslRootConstants* __dsl_constant_info = constant_info)
            {
                return (CResult)CompilerHlslSetRootConstantsLayout(
                    compiler,
                    __dsl_constant_info,
                    count
                );
            }
        }

        [NativeName("spvc_compiler_install_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerInstallCompilerOptions(
            CCompilerSHandle compiler,
            CCompilerOptionsSHandle options
        ) => Underlying.Value!.CompilerInstallCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMaskStageOutputByBuiltin(
            CCompilerSHandle compiler,
            SpvBuiltIn_ builtin
        ) => Underlying.Value!.CompilerMaskStageOutputByBuiltin(compiler, builtin);

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMaskStageOutputByLocation(
            CCompilerSHandle compiler,
            uint location,
            uint component
        ) => Underlying.Value!.CompilerMaskStageOutputByLocation(compiler, location, component);

        [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddDiscreteDescriptorSet(
            CCompilerSHandle compiler,
            uint desc_set
        ) => Underlying.Value!.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddDynamicBuffer(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            uint index
        ) => Underlying.Value!.CompilerMslAddDynamicBuffer(compiler, desc_set, binding, index);

        [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddInlineUniformBlock(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding
        ) => Underlying.Value!.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddResourceBinding(
            CCompilerSHandle compiler,
            CMslResourceBinding* binding
        ) => Underlying.Value!.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddResourceBinding(
            CCompilerSHandle compiler,
            Ref<CMslResourceBinding> binding
        )
        {
            fixed (CMslResourceBinding* __dsl_binding = binding)
            {
                return (CResult)CompilerMslAddResourceBinding(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddResourceBinding2(
            CCompilerSHandle compiler,
            CMslResourceBinding2* binding
        ) => Underlying.Value!.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddResourceBinding2(
            CCompilerSHandle compiler,
            Ref<CMslResourceBinding2> binding
        )
        {
            fixed (CMslResourceBinding2* __dsl_binding = binding)
            {
                return (CResult)CompilerMslAddResourceBinding2(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderInput(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar* input
        ) => Underlying.Value!.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderInput(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar> input
        )
        {
            fixed (CMslShaderInterfaceVar* __dsl_input = input)
            {
                return (CResult)CompilerMslAddShaderInput(compiler, __dsl_input);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderInput2(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar2* input
        ) => Underlying.Value!.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderInput2(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar2> input
        )
        {
            fixed (CMslShaderInterfaceVar2* __dsl_input = input)
            {
                return (CResult)CompilerMslAddShaderInput2(compiler, __dsl_input);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderOutput(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar* output
        ) => Underlying.Value!.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderOutput(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar> output
        )
        {
            fixed (CMslShaderInterfaceVar* __dsl_output = output)
            {
                return (CResult)CompilerMslAddShaderOutput(compiler, __dsl_output);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderOutput2(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar2* output
        ) => Underlying.Value!.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddShaderOutput2(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar2> output
        )
        {
            fixed (CMslShaderInterfaceVar2* __dsl_output = output)
            {
                return (CResult)CompilerMslAddShaderOutput2(compiler, __dsl_output);
            }
        }

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddVertexAttribute(
            CCompilerSHandle compiler,
            CMslVertexAttribute* attrs
        ) => Underlying.Value!.CompilerMslAddVertexAttribute(compiler, attrs);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslAddVertexAttribute(
            CCompilerSHandle compiler,
            Ref<CMslVertexAttribute> attrs
        )
        {
            fixed (CMslVertexAttribute* __dsl_attrs = attrs)
            {
                return (CResult)CompilerMslAddVertexAttribute(compiler, __dsl_attrs);
            }
        }

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerMslGetAutomaticResourceBinding(
            CCompilerSHandle compiler,
            uint id
        ) => Underlying.Value!.CompilerMslGetAutomaticResourceBinding(compiler, id);

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerMslGetAutomaticResourceBindingSecondary(
            CCompilerSHandle compiler,
            uint id
        ) => Underlying.Value!.CompilerMslGetAutomaticResourceBindingSecondary(compiler, id);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslGetCombinedSamplerSuffix(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsRasterizationDisabled(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslIsRasterizationDisabled(compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsResourceUsed(
            CCompilerSHandle compiler,
            SpvExecutionModel_ model,
            uint set,
            uint binding
        ) => Underlying.Value!.CompilerMslIsResourceUsed(compiler, model, set, binding);

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsShaderInputUsed(CCompilerSHandle compiler, uint location) =>
            Underlying.Value!.CompilerMslIsShaderInputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsShaderOutputUsed(
            CCompilerSHandle compiler,
            uint location
        ) => Underlying.Value!.CompilerMslIsShaderOutputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsVertexAttributeUsed(
            CCompilerSHandle compiler,
            uint location
        ) => Underlying.Value!.CompilerMslIsVertexAttributeUsed(compiler, location);

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsAuxBuffer(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsAuxBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsBufferSizeBuffer(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsBufferSizeBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsInputThreadgroupMem(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsInputThreadgroupMem(compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsOutputBuffer(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsPatchOutputBuffer(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsPatchOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsSwizzleBuffer(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsSwizzleBuffer(compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSampler(
            CCompilerSHandle compiler,
            uint id,
            CMslConstexprSampler* sampler
        ) => Underlying.Value!.CompilerMslRemapConstexprSampler(compiler, id, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSampler(
            CCompilerSHandle compiler,
            uint id,
            Ref<CMslConstexprSampler> sampler
        )
        {
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                return (CResult)CompilerMslRemapConstexprSampler(compiler, id, __dsl_sampler);
            }
        }

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerByBinding(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            CMslConstexprSampler* sampler
        ) =>
            Underlying.Value!.CompilerMslRemapConstexprSamplerByBinding(
                compiler,
                desc_set,
                binding,
                sampler
            );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerByBinding(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<CMslConstexprSampler> sampler
        )
        {
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                return (CResult)CompilerMslRemapConstexprSamplerByBinding(
                    compiler,
                    desc_set,
                    binding,
                    __dsl_sampler
                );
            }
        }

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            CMslConstexprSampler* sampler,
            CMslSamplerYcbcrConversion* conv
        ) =>
            Underlying.Value!.CompilerMslRemapConstexprSamplerByBindingYcbcr(
                compiler,
                desc_set,
                binding,
                sampler,
                conv
            );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<CMslConstexprSampler> sampler,
            Ref<CMslSamplerYcbcrConversion> conv
        )
        {
            fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                return (CResult)CompilerMslRemapConstexprSamplerByBindingYcbcr(
                    compiler,
                    desc_set,
                    binding,
                    __dsl_sampler,
                    __dsl_conv
                );
            }
        }

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerYcbcr(
            CCompilerSHandle compiler,
            uint id,
            CMslConstexprSampler* sampler,
            CMslSamplerYcbcrConversion* conv
        ) => Underlying.Value!.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslRemapConstexprSamplerYcbcr(
            CCompilerSHandle compiler,
            uint id,
            Ref<CMslConstexprSampler> sampler,
            Ref<CMslSamplerYcbcrConversion> conv
        )
        {
            fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                return (CResult)CompilerMslRemapConstexprSamplerYcbcr(
                    compiler,
                    id,
                    __dsl_sampler,
                    __dsl_conv
                );
            }
        }

        [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslSetArgumentBufferDeviceAddressSpace(
            CCompilerSHandle compiler,
            uint desc_set,
            byte device_address
        ) =>
            Underlying.Value!.CompilerMslSetArgumentBufferDeviceAddressSpace(
                compiler,
                desc_set,
                device_address
            );

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslSetCombinedSamplerSuffix(
            CCompilerSHandle compiler,
            sbyte* suffix
        ) => Underlying.Value!.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslSetCombinedSamplerSuffix(
            CCompilerSHandle compiler,
            Ref<sbyte> suffix
        )
        {
            fixed (sbyte* __dsl_suffix = suffix)
            {
                return (CResult)CompilerMslSetCombinedSamplerSuffix(compiler, __dsl_suffix);
            }
        }

        [NativeName("spvc_compiler_msl_set_fragment_output_components")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_fragment_output_components"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerMslSetFragmentOutputComponents(
            CCompilerSHandle compiler,
            uint location,
            uint components
        ) =>
            Underlying.Value!.CompilerMslSetFragmentOutputComponents(
                compiler,
                location,
                components
            );

        [NativeName("spvc_compiler_options_set_bool")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerOptionsSetBool(
            CCompilerOptionsSHandle options,
            CCompilerOption option,
            byte value
        ) => Underlying.Value!.CompilerOptionsSetBool(options, option, value);

        [NativeName("spvc_compiler_options_set_uint")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerOptionsSetUint(
            CCompilerOptionsSHandle options,
            CCompilerOption option,
            uint value
        ) => Underlying.Value!.CompilerOptionsSetUint(options, option, value);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerRenameEntryPoint(
            CCompilerSHandle compiler,
            sbyte* old_name,
            sbyte* new_name,
            SpvExecutionModel_ model
        ) => Underlying.Value!.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerRenameEntryPoint(
            CCompilerSHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            SpvExecutionModel_ model
        )
        {
            fixed (sbyte* __dsl_new_name = new_name)
            fixed (sbyte* __dsl_old_name = old_name)
            {
                return (CResult)CompilerRenameEntryPoint(
                    compiler,
                    __dsl_old_name,
                    __dsl_new_name,
                    model
                );
            }
        }

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerRequireExtension(CCompilerSHandle compiler, sbyte* ext) =>
            Underlying.Value!.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerRequireExtension(CCompilerSHandle compiler, Ref<sbyte> ext)
        {
            fixed (sbyte* __dsl_ext = ext)
            {
                return (CResult)CompilerRequireExtension(compiler, __dsl_ext);
            }
        }

        [NativeName("spvc_compiler_set_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            uint argument
        ) => Underlying.Value!.CompilerSetDecoration(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            sbyte* argument
        ) => Underlying.Value!.CompilerSetDecorationString(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            Ref<sbyte> argument
        )
        {
            fixed (sbyte* __dsl_argument = argument)
            {
                CompilerSetDecorationString(compiler, id, decoration, __dsl_argument);
            }
        }

        [NativeName("spvc_compiler_set_enabled_interface_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_enabled_interface_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerSetEnabledInterfaceVariables(
            CCompilerSHandle compiler,
            CSetSHandle set
        ) => Underlying.Value!.CompilerSetEnabledInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerSetEntryPoint(
            CCompilerSHandle compiler,
            sbyte* name,
            SpvExecutionModel_ model
        ) => Underlying.Value!.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerSetEntryPoint(
            CCompilerSHandle compiler,
            Ref<sbyte> name,
            SpvExecutionModel_ model
        )
        {
            fixed (sbyte* __dsl_name = name)
            {
                return (CResult)CompilerSetEntryPoint(compiler, __dsl_name, model);
            }
        }

        [NativeName("spvc_compiler_set_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetExecutionMode(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        ) => Underlying.Value!.CompilerSetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_execution_mode_with_arguments"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetExecutionModeWithArguments(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode,
            uint arg0,
            uint arg1,
            uint arg2
        ) =>
            Underlying.Value!.CompilerSetExecutionModeWithArguments(
                compiler,
                mode,
                arg0,
                arg1,
                arg2
            );

        [NativeName("spvc_compiler_set_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            uint argument
        ) =>
            Underlying.Value!.CompilerSetMemberDecoration(
                compiler,
                id,
                member_index,
                decoration,
                argument
            );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            sbyte* argument
        ) =>
            Underlying.Value!.CompilerSetMemberDecorationString(
                compiler,
                id,
                member_index,
                decoration,
                argument
            );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            Ref<sbyte> argument
        )
        {
            fixed (sbyte* __dsl_argument = argument)
            {
                CompilerSetMemberDecorationString(
                    compiler,
                    id,
                    member_index,
                    decoration,
                    __dsl_argument
                );
            }
        }

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            sbyte* argument
        ) => Underlying.Value!.CompilerSetMemberName(compiler, id, member_index, argument);

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            Ref<sbyte> argument
        )
        {
            fixed (sbyte* __dsl_argument = argument)
            {
                CompilerSetMemberName(compiler, id, member_index, __dsl_argument);
            }
        }

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetName(CCompilerSHandle compiler, uint id, sbyte* argument) =>
            Underlying.Value!.CompilerSetName(compiler, id, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetName(CCompilerSHandle compiler, uint id, Ref<sbyte> argument)
        {
            fixed (sbyte* __dsl_argument = argument)
            {
                CompilerSetName(compiler, id, __dsl_argument);
            }
        }

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberArrayStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* stride
        ) => Underlying.Value!.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberArrayStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> stride
        )
        {
            fixed (uint* __dsl_stride = stride)
            {
                return (CResult)CompilerTypeStructMemberArrayStride(
                    compiler,
                    type,
                    index,
                    __dsl_stride
                );
            }
        }

        [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_matrix_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberMatrixStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* stride
        ) => Underlying.Value!.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

        [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_matrix_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberMatrixStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> stride
        )
        {
            fixed (uint* __dsl_stride = stride)
            {
                return (CResult)CompilerTypeStructMemberMatrixStride(
                    compiler,
                    type,
                    index,
                    __dsl_stride
                );
            }
        }

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberOffset(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* offset
        ) => Underlying.Value!.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult CompilerTypeStructMemberOffset(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> offset
        )
        {
            fixed (uint* __dsl_offset = offset)
            {
                return (CResult)CompilerTypeStructMemberOffset(compiler, type, index, __dsl_offset);
            }
        }

        [NativeName("spvc_compiler_unset_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUnsetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        ) => Underlying.Value!.CompilerUnsetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_unset_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUnsetExecutionMode(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        ) => Underlying.Value!.CompilerUnsetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_unset_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUnsetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        ) =>
            Underlying.Value!.CompilerUnsetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_update_active_builtins")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUpdateActiveBuiltins(CCompilerSHandle compiler) =>
            Underlying.Value!.CompilerUpdateActiveBuiltins(compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerVariableIsDepthOrCompare(CCompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerVariableIsDepthOrCompare(compiler, id);

        [NativeName("spvc_constant_get_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float ConstantGetScalarFp16(
            CConstantSHandle constant,
            uint column,
            uint row
        ) => Underlying.Value!.ConstantGetScalarFp16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float ConstantGetScalarFp32(
            CConstantSHandle constant,
            uint column,
            uint row
        ) => Underlying.Value!.ConstantGetScalarFp32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static double ConstantGetScalarFp64(
            CConstantSHandle constant,
            uint column,
            uint row
        ) => Underlying.Value!.ConstantGetScalarFp64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI16(CConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI32(CConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static long ConstantGetScalarI64(CConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI8(CConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI8(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU16(CConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU32(CConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ulong ConstantGetScalarU64(
            CConstantSHandle constant,
            uint column,
            uint row
        ) => Underlying.Value!.ConstantGetScalarU64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU8(CConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU8(constant, column, row);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            CConstantSHandle constant,
            uint** constituents,
            nuint* count
        ) => Underlying.Value!.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            CConstantSHandle constant,
            Ref2D<uint> constituents,
            Ref<nuint> count
        )
        {
            fixed (nuint* __dsl_count = count)
            fixed (uint** __dsl_constituents = constituents)
            {
                ConstantGetSubconstants(constant, __dsl_constituents, __dsl_count);
            }
        }

        [NativeName("spvc_constant_get_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetType(CConstantSHandle constant) =>
            Underlying.Value!.ConstantGetType(constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarFp16(
            CConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        ) => Underlying.Value!.ConstantSetScalarFp16(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarFp32(
            CConstantSHandle constant,
            uint column,
            uint row,
            float value
        ) => Underlying.Value!.ConstantSetScalarFp32(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarFp64(
            CConstantSHandle constant,
            uint column,
            uint row,
            double value
        ) => Underlying.Value!.ConstantSetScalarFp64(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarI16(
            CConstantSHandle constant,
            uint column,
            uint row,
            short value
        ) => Underlying.Value!.ConstantSetScalarI16(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarI32(
            CConstantSHandle constant,
            uint column,
            uint row,
            int value
        ) => Underlying.Value!.ConstantSetScalarI32(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarI64(
            CConstantSHandle constant,
            uint column,
            uint row,
            long value
        ) => Underlying.Value!.ConstantSetScalarI64(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarI8(
            CConstantSHandle constant,
            uint column,
            uint row,
            sbyte value
        ) => Underlying.Value!.ConstantSetScalarI8(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarU16(
            CConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        ) => Underlying.Value!.ConstantSetScalarU16(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarU32(
            CConstantSHandle constant,
            uint column,
            uint row,
            uint value
        ) => Underlying.Value!.ConstantSetScalarU32(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarU64(
            CConstantSHandle constant,
            uint column,
            uint row,
            ulong value
        ) => Underlying.Value!.ConstantSetScalarU64(constant, column, row, value);

        [NativeName("spvc_constant_set_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarU8(
            CConstantSHandle constant,
            uint column,
            uint row,
            byte value
        ) => Underlying.Value!.ConstantSetScalarU8(constant, column, row, value);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextCreate(CContextSHandle* context) =>
            Underlying.Value!.ContextCreate(context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextCreate(Ref<CContextSHandle> context)
        {
            fixed (CContextSHandle* __dsl_context = context)
            {
                return (CResult)ContextCreate(__dsl_context);
            }
        }

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextCreateCompiler(
            CContextSHandle context,
            CBackend backend,
            CParsedIrSHandle parsed_ir,
            CCaptureMode mode,
            CCompilerSHandle* compiler
        ) => Underlying.Value!.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextCreateCompiler(
            CContextSHandle context,
            CBackend backend,
            CParsedIrSHandle parsed_ir,
            CCaptureMode mode,
            Ref<CCompilerSHandle> compiler
        )
        {
            fixed (CCompilerSHandle* __dsl_compiler = compiler)
            {
                return (CResult)ContextCreateCompiler(
                    context,
                    backend,
                    parsed_ir,
                    mode,
                    __dsl_compiler
                );
            }
        }

        [NativeName("spvc_context_destroy")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextDestroy(CContextSHandle context) =>
            Underlying.Value!.ContextDestroy(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ContextGetLastErrorString(CContextSHandle context) =>
            Underlying.Value!.ContextGetLastErrorString(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* ContextGetLastErrorStringRaw(CContextSHandle context) =>
            Underlying.Value!.ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextParseSpirv(
            CContextSHandle context,
            uint* spirv,
            nuint word_count,
            CParsedIrSHandle* parsed_ir
        ) => Underlying.Value!.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ContextParseSpirv(
            CContextSHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<CParsedIrSHandle> parsed_ir
        )
        {
            fixed (CParsedIrSHandle* __dsl_parsed_ir = parsed_ir)
            fixed (uint* __dsl_spirv = spirv)
            {
                return (CResult)ContextParseSpirv(
                    context,
                    __dsl_spirv,
                    word_count,
                    __dsl_parsed_ir
                );
            }
        }

        [NativeName("spvc_context_release_allocations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextReleaseAllocations(CContextSHandle context) =>
            Underlying.Value!.ContextReleaseAllocations(context);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            CContextSHandle context,
            CErrorCallback cb,
            void* userdata
        ) => Underlying.Value!.ContextSetErrorCallback(context, cb, userdata);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            CContextSHandle context,
            CErrorCallback cb,
            Ref userdata
        )
        {
            fixed (void* __dsl_userdata = userdata)
            {
                ContextSetErrorCallback(context, cb, __dsl_userdata);
            }
        }

        [NativeName("spvc_get_commit_revision_and_timestamp")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> GetCommitRevisionAndTimestamp() =>
            Underlying.Value!.GetCommitRevisionAndTimestamp();

        [NativeName("spvc_get_commit_revision_and_timestamp")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* GetCommitRevisionAndTimestampRaw() =>
            Underlying.Value!.GetCommitRevisionAndTimestampRaw();

        [NativeName("spvc_get_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVersion(uint* major, uint* minor, uint* patch) =>
            Underlying.Value!.GetVersion(major, minor, patch);

        [NativeName("spvc_get_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVersion(Ref<uint> major, Ref<uint> minor, Ref<uint> patch)
        {
            fixed (uint* __dsl_patch = patch)
            fixed (uint* __dsl_minor = minor)
            fixed (uint* __dsl_major = major)
            {
                GetVersion(__dsl_major, __dsl_minor, __dsl_patch);
            }
        }

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void HlslResourceBindingInit(CHlslResourceBinding* binding) =>
            Underlying.Value!.HlslResourceBindingInit(binding);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void HlslResourceBindingInit(Ref<CHlslResourceBinding> binding)
        {
            fixed (CHlslResourceBinding* __dsl_binding = binding)
            {
                HlslResourceBindingInit(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslConstexprSamplerInit(CMslConstexprSampler* sampler) =>
            Underlying.Value!.MslConstexprSamplerInit(sampler);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslConstexprSamplerInit(Ref<CMslConstexprSampler> sampler)
        {
            fixed (CMslConstexprSampler* __dsl_sampler = sampler)
            {
                MslConstexprSamplerInit(__dsl_sampler);
            }
        }

        [NativeName("spvc_msl_get_aux_buffer_struct_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_get_aux_buffer_struct_version")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint MslGetAuxBufferStructVersion() =>
            Underlying.Value!.MslGetAuxBufferStructVersion();

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit(CMslResourceBinding* binding) =>
            Underlying.Value!.MslResourceBindingInit(binding);

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit(Ref<CMslResourceBinding> binding)
        {
            fixed (CMslResourceBinding* __dsl_binding = binding)
            {
                MslResourceBindingInit(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit2(CMslResourceBinding2* binding) =>
            Underlying.Value!.MslResourceBindingInit2(binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit2(Ref<CMslResourceBinding2> binding)
        {
            fixed (CMslResourceBinding2* __dsl_binding = binding)
            {
                MslResourceBindingInit2(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslSamplerYcbcrConversionInit(CMslSamplerYcbcrConversion* conv) =>
            Underlying.Value!.MslSamplerYcbcrConversionInit(conv);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslSamplerYcbcrConversionInit(Ref<CMslSamplerYcbcrConversion> conv)
        {
            fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
            {
                MslSamplerYcbcrConversionInit(__dsl_conv);
            }
        }

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInputInit(CMslShaderInterfaceVar* input) =>
            Underlying.Value!.MslShaderInputInit(input);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInputInit(Ref<CMslShaderInterfaceVar> input)
        {
            fixed (CMslShaderInterfaceVar* __dsl_input = input)
            {
                MslShaderInputInit(__dsl_input);
            }
        }

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit(CMslShaderInterfaceVar* var) =>
            Underlying.Value!.MslShaderInterfaceVarInit(var);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit(Ref<CMslShaderInterfaceVar> var)
        {
            fixed (CMslShaderInterfaceVar* __dsl_var = var)
            {
                MslShaderInterfaceVarInit(__dsl_var);
            }
        }

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit2(CMslShaderInterfaceVar2* var) =>
            Underlying.Value!.MslShaderInterfaceVarInit2(var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit2(Ref<CMslShaderInterfaceVar2> var)
        {
            fixed (CMslShaderInterfaceVar2* __dsl_var = var)
            {
                MslShaderInterfaceVarInit2(__dsl_var);
            }
        }

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslVertexAttributeInit(CMslVertexAttribute* attr) =>
            Underlying.Value!.MslVertexAttributeInit(attr);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslVertexAttributeInit(Ref<CMslVertexAttribute> attr)
        {
            fixed (CMslVertexAttribute* __dsl_attr = attr)
            {
                MslVertexAttributeInit(__dsl_attr);
            }
        }

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ResourcesGetBuiltinResourceListForType(
            CResourcesSHandle resources,
            CBuiltinResourceType type,
            CReflectedBuiltinResource** resource_list,
            nuint* resource_size
        ) =>
            Underlying.Value!.ResourcesGetBuiltinResourceListForType(
                resources,
                type,
                resource_list,
                resource_size
            );

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ResourcesGetBuiltinResourceListForType(
            CResourcesSHandle resources,
            CBuiltinResourceType type,
            Ref2D<CReflectedBuiltinResource> resource_list,
            Ref<nuint> resource_size
        )
        {
            fixed (nuint* __dsl_resource_size = resource_size)
            fixed (CReflectedBuiltinResource** __dsl_resource_list = resource_list)
            {
                return (CResult)ResourcesGetBuiltinResourceListForType(
                    resources,
                    type,
                    __dsl_resource_list,
                    __dsl_resource_size
                );
            }
        }

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ResourcesGetResourceListForType(
            CResourcesSHandle resources,
            CResourceType type,
            CReflectedResource** resource_list,
            nuint* resource_size
        ) =>
            Underlying.Value!.ResourcesGetResourceListForType(
                resources,
                type,
                resource_list,
                resource_size
            );

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CResult ResourcesGetResourceListForType(
            CResourcesSHandle resources,
            CResourceType type,
            Ref2D<CReflectedResource> resource_list,
            Ref<nuint> resource_size
        )
        {
            fixed (nuint* __dsl_resource_size = resource_size)
            fixed (CReflectedResource** __dsl_resource_list = resource_list)
            {
                return (CResult)ResourcesGetResourceListForType(
                    resources,
                    type,
                    __dsl_resource_list,
                    __dsl_resource_size
                );
            }
        }

        [NativeName("spvc_type_array_dimension_is_literal")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeArrayDimensionIsLiteral(CTypeSHandle type, uint dimension) =>
            Underlying.Value!.TypeArrayDimensionIsLiteral(type, dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetArrayDimension(CTypeSHandle type, uint dimension) =>
            Underlying.Value!.TypeGetArrayDimension(type, dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetBaseTypeId(CTypeSHandle type) =>
            Underlying.Value!.TypeGetBaseTypeId(type);

        [NativeName("spvc_type_get_basetype")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static CBasetype TypeGetBasetype(CTypeSHandle type) =>
            Underlying.Value!.TypeGetBasetype(type);

        [NativeName("spvc_type_get_bit_width")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetBitWidth(CTypeSHandle type) =>
            Underlying.Value!.TypeGetBitWidth(type);

        [NativeName("spvc_type_get_columns")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetColumns(CTypeSHandle type) =>
            Underlying.Value!.TypeGetColumns(type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static SpvAccessQualifier_ TypeGetImageAccessQualifier(CTypeSHandle type) =>
            Underlying.Value!.TypeGetImageAccessQualifier(type);

        [NativeName("spvc_type_get_image_arrayed")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageArrayed(CTypeSHandle type) =>
            Underlying.Value!.TypeGetImageArrayed(type);

        [NativeName("spvc_type_get_image_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static SpvDim_ TypeGetImageDimension(CTypeSHandle type) =>
            Underlying.Value!.TypeGetImageDimension(type);

        [NativeName("spvc_type_get_image_is_depth")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageIsDepth(CTypeSHandle type) =>
            Underlying.Value!.TypeGetImageIsDepth(type);

        [NativeName("spvc_type_get_image_is_storage")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageIsStorage(CTypeSHandle type) =>
            Underlying.Value!.TypeGetImageIsStorage(type);

        [NativeName("spvc_type_get_image_multisampled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageMultisampled(CTypeSHandle type) =>
            Underlying.Value!.TypeGetImageMultisampled(type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetImageSampledType(CTypeSHandle type) =>
            Underlying.Value!.TypeGetImageSampledType(type);

        [NativeName("spvc_type_get_image_storage_format")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static SpvImageFormat_ TypeGetImageStorageFormat(CTypeSHandle type) =>
            Underlying.Value!.TypeGetImageStorageFormat(type);

        [NativeName("spvc_type_get_member_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetMemberType(CTypeSHandle type, uint index) =>
            Underlying.Value!.TypeGetMemberType(type, index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetNumArrayDimensions(CTypeSHandle type) =>
            Underlying.Value!.TypeGetNumArrayDimensions(type);

        [NativeName("spvc_type_get_num_member_types")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetNumMemberTypes(CTypeSHandle type) =>
            Underlying.Value!.TypeGetNumMemberTypes(type);

        [NativeName("spvc_type_get_storage_class")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static SpvStorageClass_ TypeGetStorageClass(CTypeSHandle type) =>
            Underlying.Value!.TypeGetStorageClass(type);

        [NativeName("spvc_type_get_vector_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetVectorSize(CTypeSHandle type) =>
            Underlying.Value!.TypeGetVectorSize(type);
    }

    [NativeName("SPVC_C_API_VERSION_MAJOR")]
    public const int CApiVersionMajor = 0;

    [NativeName("SPVC_C_API_VERSION_MINOR")]
    public const int CApiVersionMinor = 68;

    [NativeName("SPVC_C_API_VERSION_PATCH")]
    public const int CApiVersionPatch = 0;

    [NativeName("SPVC_TRUE")]
    public const byte True = ((byte)(1));

    [NativeName("SPVC_FALSE")]
    public const byte False = ((byte)(0));

    [NativeName("SPVC_COMPILER_OPTION_COMMON_BIT")]
    public const int CompilerOptionCommonBit = 0x1000000;

    [NativeName("SPVC_COMPILER_OPTION_GLSL_BIT")]
    public const int CompilerOptionGlslBit = 0x2000000;

    [NativeName("SPVC_COMPILER_OPTION_HLSL_BIT")]
    public const int CompilerOptionHlslBit = 0x4000000;

    [NativeName("SPVC_COMPILER_OPTION_MSL_BIT")]
    public const int CompilerOptionMslBit = 0x8000000;

    [NativeName("SPVC_COMPILER_OPTION_LANG_BITS")]
    public const int CompilerOptionLangBits = 0x0f000000;

    [NativeName("SPVC_COMPILER_OPTION_ENUM_BITS")]
    public const int CompilerOptionEnumBits = 0xffffff;

    [NativeName("SPVC_MSL_PUSH_CONSTANT_DESC_SET")]
    public const uint MslPushConstantDescSet = (~(0U));

    [NativeName("SPVC_MSL_PUSH_CONSTANT_BINDING")]
    public const int MslPushConstantBinding = (0);

    [NativeName("SPVC_MSL_SWIZZLE_BUFFER_BINDING")]
    public const uint MslSwizzleBufferBinding = (~(1U));

    [NativeName("SPVC_MSL_BUFFER_SIZE_BUFFER_BINDING")]
    public const uint MslBufferSizeBufferBinding = (~(2U));

    [NativeName("SPVC_MSL_ARGUMENT_BUFFER_BINDING")]
    public const uint MslArgumentBufferBinding = (~(3U));

    [NativeName("SPVC_MSL_AUX_BUFFER_STRUCT_VERSION")]
    public const int MslAuxBufferStructVersion = 1;

    [NativeName("SPVC_HLSL_PUSH_CONSTANT_DESC_SET")]
    public const uint HlslPushConstantDescSet = (~(0U));

    [NativeName("SPVC_HLSL_PUSH_CONSTANT_BINDING")]
    public const int HlslPushConstantBinding = (0);

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerAddHeaderLine(CCompilerSHandle compiler, sbyte* line) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte*, CResult>)(
                _slots[0] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[0] = nativeContext.LoadFunction(
                        "spvc_compiler_add_header_line",
                        "spirv-cross"
                    )
            )
        )(compiler, line);

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerAddHeaderLine(CCompilerSHandle compiler, sbyte* line) =>
        DllImport.CompilerAddHeaderLine(compiler, line);

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerAddHeaderLine(CCompilerSHandle compiler, Ref<sbyte> line)
    {
        fixed (sbyte* __dsl_line = line)
        {
            return (CResult)((ICross)this).CompilerAddHeaderLine(compiler, __dsl_line);
        }
    }

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerAddHeaderLine(CCompilerSHandle compiler, Ref<sbyte> line) =>
        DllImport.CompilerAddHeaderLine(compiler, line);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerBufferGetHlslCounterBuffer(
        CCompilerSHandle compiler,
        uint id,
        uint* counter_id
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint*, byte>)(
                _slots[1] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[1] = nativeContext.LoadFunction(
                        "spvc_compiler_buffer_get_hlsl_counter_buffer",
                        "spirv-cross"
                    )
            )
        )(compiler, id, counter_id);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerBufferGetHlslCounterBuffer(
        CCompilerSHandle compiler,
        uint id,
        uint* counter_id
    ) => DllImport.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerBufferGetHlslCounterBuffer(
        CCompilerSHandle compiler,
        uint id,
        Ref<uint> counter_id
    )
    {
        fixed (uint* __dsl_counter_id = counter_id)
        {
            return (byte)
                ((ICross)this).CompilerBufferGetHlslCounterBuffer(compiler, id, __dsl_counter_id);
        }
    }

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerBufferGetHlslCounterBuffer(
        CCompilerSHandle compiler,
        uint id,
        Ref<uint> counter_id
    ) => DllImport.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

    [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerBufferIsHlslCounterBuffer(CCompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, byte>)(
                _slots[2] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[2] = nativeContext.LoadFunction(
                        "spvc_compiler_buffer_is_hlsl_counter_buffer",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerBufferIsHlslCounterBuffer(CCompilerSHandle compiler, uint id) =>
        DllImport.CompilerBufferIsHlslCounterBuffer(compiler, id);

    [NativeName("spvc_compiler_build_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerBuildCombinedImageSamplers(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CResult>)(
                _slots[3] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[3] = nativeContext.LoadFunction(
                        "spvc_compiler_build_combined_image_samplers",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_build_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerBuildCombinedImageSamplers(CCompilerSHandle compiler) =>
        DllImport.CompilerBuildCombinedImageSamplers(compiler);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerBuildDummySamplerForCombinedImages(
        CCompilerSHandle compiler,
        uint* id
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint*, CResult>)(
                _slots[4] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[4] = nativeContext.LoadFunction(
                        "spvc_compiler_build_dummy_sampler_for_combined_images",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerBuildDummySamplerForCombinedImages(
        CCompilerSHandle compiler,
        uint* id
    ) => DllImport.CompilerBuildDummySamplerForCombinedImages(compiler, id);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerBuildDummySamplerForCombinedImages(
        CCompilerSHandle compiler,
        Ref<uint> id
    )
    {
        fixed (uint* __dsl_id = id)
        {
            return (CResult)
                ((ICross)this).CompilerBuildDummySamplerForCombinedImages(compiler, __dsl_id);
        }
    }

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerBuildDummySamplerForCombinedImages(
        CCompilerSHandle compiler,
        Ref<uint> id
    ) => DllImport.CompilerBuildDummySamplerForCombinedImages(compiler, id);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerCompile(CCompilerSHandle compiler, sbyte** source) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte**, CResult>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction("spvc_compiler_compile", "spirv-cross")
            )
        )(compiler, source);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerCompile(CCompilerSHandle compiler, sbyte** source) =>
        DllImport.CompilerCompile(compiler, source);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerCompile(CCompilerSHandle compiler, Ref2D<sbyte> source)
    {
        fixed (sbyte** __dsl_source = source)
        {
            return (CResult)((ICross)this).CompilerCompile(compiler, __dsl_source);
        }
    }

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerCompile(CCompilerSHandle compiler, Ref2D<sbyte> source) =>
        DllImport.CompilerCompile(compiler, source);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerCreateCompilerOptions(
        CCompilerSHandle compiler,
        CCompilerOptionsSHandle* options
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CCompilerOptionsSHandle*, CResult>)(
                _slots[6] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[6] = nativeContext.LoadFunction(
                        "spvc_compiler_create_compiler_options",
                        "spirv-cross"
                    )
            )
        )(compiler, options);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerCreateCompilerOptions(
        CCompilerSHandle compiler,
        CCompilerOptionsSHandle* options
    ) => DllImport.CompilerCreateCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerCreateCompilerOptions(
        CCompilerSHandle compiler,
        Ref<CCompilerOptionsSHandle> options
    )
    {
        fixed (CCompilerOptionsSHandle* __dsl_options = options)
        {
            return (CResult)((ICross)this).CompilerCreateCompilerOptions(compiler, __dsl_options);
        }
    }

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerCreateCompilerOptions(
        CCompilerSHandle compiler,
        Ref<CCompilerOptionsSHandle> options
    ) => DllImport.CompilerCreateCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerCreateShaderResources(
        CCompilerSHandle compiler,
        CResourcesSHandle* resources
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CResourcesSHandle*, CResult>)(
                _slots[7] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[7] = nativeContext.LoadFunction(
                        "spvc_compiler_create_shader_resources",
                        "spirv-cross"
                    )
            )
        )(compiler, resources);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerCreateShaderResources(
        CCompilerSHandle compiler,
        CResourcesSHandle* resources
    ) => DllImport.CompilerCreateShaderResources(compiler, resources);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerCreateShaderResources(
        CCompilerSHandle compiler,
        Ref<CResourcesSHandle> resources
    )
    {
        fixed (CResourcesSHandle* __dsl_resources = resources)
        {
            return (CResult)((ICross)this).CompilerCreateShaderResources(compiler, __dsl_resources);
        }
    }

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerCreateShaderResources(
        CCompilerSHandle compiler,
        Ref<CResourcesSHandle> resources
    ) => DllImport.CompilerCreateShaderResources(compiler, resources);

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerCreateShaderResourcesForActiveVariables(
        CCompilerSHandle compiler,
        CResourcesSHandle* resources,
        CSetSHandle active
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CResourcesSHandle*, CSetSHandle, CResult>)(
                _slots[8] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[8] = nativeContext.LoadFunction(
                        "spvc_compiler_create_shader_resources_for_active_variables",
                        "spirv-cross"
                    )
            )
        )(compiler, resources, active);

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerCreateShaderResourcesForActiveVariables(
        CCompilerSHandle compiler,
        CResourcesSHandle* resources,
        CSetSHandle active
    ) => DllImport.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerCreateShaderResourcesForActiveVariables(
        CCompilerSHandle compiler,
        Ref<CResourcesSHandle> resources,
        CSetSHandle active
    )
    {
        fixed (CResourcesSHandle* __dsl_resources = resources)
        {
            return (CResult)
                ((ICross)this).CompilerCreateShaderResourcesForActiveVariables(
                    compiler,
                    __dsl_resources,
                    active
                );
        }
    }

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerCreateShaderResourcesForActiveVariables(
        CCompilerSHandle compiler,
        Ref<CResourcesSHandle> resources,
        CSetSHandle active
    ) => DllImport.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

    [NativeName("spvc_compiler_flatten_buffer_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerFlattenBufferBlock(CCompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, CResult>)(
                _slots[9] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[9] = nativeContext.LoadFunction(
                        "spvc_compiler_flatten_buffer_block",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_flatten_buffer_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerFlattenBufferBlock(CCompilerSHandle compiler, uint id) =>
        DllImport.CompilerFlattenBufferBlock(compiler, id);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetActiveBufferRanges(
        CCompilerSHandle compiler,
        uint id,
        CBufferRange** ranges,
        nuint* num_ranges
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, CBufferRange**, nuint*, CResult>)(
                _slots[10] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[10] = nativeContext.LoadFunction(
                        "spvc_compiler_get_active_buffer_ranges",
                        "spirv-cross"
                    )
            )
        )(compiler, id, ranges, num_ranges);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetActiveBufferRanges(
        CCompilerSHandle compiler,
        uint id,
        CBufferRange** ranges,
        nuint* num_ranges
    ) => DllImport.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetActiveBufferRanges(
        CCompilerSHandle compiler,
        uint id,
        Ref2D<CBufferRange> ranges,
        Ref<nuint> num_ranges
    )
    {
        fixed (nuint* __dsl_num_ranges = num_ranges)
        fixed (CBufferRange** __dsl_ranges = ranges)
        {
            return (CResult)
                ((ICross)this).CompilerGetActiveBufferRanges(
                    compiler,
                    id,
                    __dsl_ranges,
                    __dsl_num_ranges
                );
        }
    }

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetActiveBufferRanges(
        CCompilerSHandle compiler,
        uint id,
        Ref2D<CBufferRange> ranges,
        Ref<nuint> num_ranges
    ) => DllImport.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetActiveInterfaceVariables(
        CCompilerSHandle compiler,
        CSetSHandle* set
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CSetSHandle*, CResult>)(
                _slots[11] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[11] = nativeContext.LoadFunction(
                        "spvc_compiler_get_active_interface_variables",
                        "spirv-cross"
                    )
            )
        )(compiler, set);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetActiveInterfaceVariables(
        CCompilerSHandle compiler,
        CSetSHandle* set
    ) => DllImport.CompilerGetActiveInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetActiveInterfaceVariables(
        CCompilerSHandle compiler,
        Ref<CSetSHandle> set
    )
    {
        fixed (CSetSHandle* __dsl_set = set)
        {
            return (CResult)((ICross)this).CompilerGetActiveInterfaceVariables(compiler, __dsl_set);
        }
    }

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetActiveInterfaceVariables(
        CCompilerSHandle compiler,
        Ref<CSetSHandle> set
    ) => DllImport.CompilerGetActiveInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerGetBinaryOffsetForDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        uint* word_offset
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, SpvDecoration_, uint*, byte>)(
                _slots[12] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[12] = nativeContext.LoadFunction(
                        "spvc_compiler_get_binary_offset_for_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, decoration, word_offset);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerGetBinaryOffsetForDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        uint* word_offset
    ) => DllImport.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerGetBinaryOffsetForDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        Ref<uint> word_offset
    )
    {
        fixed (uint* __dsl_word_offset = word_offset)
        {
            return (byte)
                ((ICross)this).CompilerGetBinaryOffsetForDecoration(
                    compiler,
                    id,
                    decoration,
                    __dsl_word_offset
                );
        }
    }

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerGetBinaryOffsetForDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        Ref<uint> word_offset
    ) => DllImport.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetBufferBlockDecorations(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_** decorations,
        nuint* num_decorations
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, SpvDecoration_**, nuint*, CResult>)(
                _slots[13] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[13] = nativeContext.LoadFunction(
                        "spvc_compiler_get_buffer_block_decorations",
                        "spirv-cross"
                    )
            )
        )(compiler, id, decorations, num_decorations);

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetBufferBlockDecorations(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_** decorations,
        nuint* num_decorations
    ) => DllImport.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetBufferBlockDecorations(
        CCompilerSHandle compiler,
        uint id,
        Ref2D<SpvDecoration_> decorations,
        Ref<nuint> num_decorations
    )
    {
        fixed (nuint* __dsl_num_decorations = num_decorations)
        fixed (SpvDecoration_** __dsl_decorations = decorations)
        {
            return (CResult)
                ((ICross)this).CompilerGetBufferBlockDecorations(
                    compiler,
                    id,
                    __dsl_decorations,
                    __dsl_num_decorations
                );
        }
    }

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetBufferBlockDecorations(
        CCompilerSHandle compiler,
        uint id,
        Ref2D<SpvDecoration_> decorations,
        Ref<nuint> num_decorations
    ) => DllImport.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetCleansedEntryPointName(
        CCompilerSHandle compiler,
        sbyte* name,
        SpvExecutionModel_ model
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte*, SpvExecutionModel_, sbyte*>)(
                _slots[14] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[14] = nativeContext.LoadFunction(
                        "spvc_compiler_get_cleansed_entry_point_name",
                        "spirv-cross"
                    )
            )
        )(compiler, name, model);

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* CompilerGetCleansedEntryPointName(
        CCompilerSHandle compiler,
        sbyte* name,
        SpvExecutionModel_ model
    ) => DllImport.CompilerGetCleansedEntryPointName(compiler, name, model);

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetCleansedEntryPointName(
        CCompilerSHandle compiler,
        Ref<sbyte> name,
        SpvExecutionModel_ model
    )
    {
        fixed (sbyte* __dsl_name = name)
        {
            return (sbyte*)
                ((ICross)this).CompilerGetCleansedEntryPointName(compiler, __dsl_name, model);
        }
    }

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetCleansedEntryPointName(
        CCompilerSHandle compiler,
        Ref<sbyte> name,
        SpvExecutionModel_ model
    ) => DllImport.CompilerGetCleansedEntryPointName(compiler, name, model);

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetCombinedImageSamplers(
        CCompilerSHandle compiler,
        CCombinedImageSampler** samplers,
        nuint* num_samplers
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CCombinedImageSampler**, nuint*, CResult>)(
                _slots[15] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[15] = nativeContext.LoadFunction(
                        "spvc_compiler_get_combined_image_samplers",
                        "spirv-cross"
                    )
            )
        )(compiler, samplers, num_samplers);

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetCombinedImageSamplers(
        CCompilerSHandle compiler,
        CCombinedImageSampler** samplers,
        nuint* num_samplers
    ) => DllImport.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetCombinedImageSamplers(
        CCompilerSHandle compiler,
        Ref2D<CCombinedImageSampler> samplers,
        Ref<nuint> num_samplers
    )
    {
        fixed (nuint* __dsl_num_samplers = num_samplers)
        fixed (CCombinedImageSampler** __dsl_samplers = samplers)
        {
            return (CResult)
                ((ICross)this).CompilerGetCombinedImageSamplers(
                    compiler,
                    __dsl_samplers,
                    __dsl_num_samplers
                );
        }
    }

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetCombinedImageSamplers(
        CCompilerSHandle compiler,
        Ref2D<CCombinedImageSampler> samplers,
        Ref<nuint> num_samplers
    ) => DllImport.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

    [NativeName("spvc_compiler_get_constant_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CConstantSHandle ICross.CompilerGetConstantHandle(CCompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, CConstantSHandle>)(
                _slots[16] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[16] = nativeContext.LoadFunction(
                        "spvc_compiler_get_constant_handle",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_get_constant_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CConstantSHandle CompilerGetConstantHandle(CCompilerSHandle compiler, uint id) =>
        DllImport.CompilerGetConstantHandle(compiler, id);

    [NativeName("spvc_compiler_get_current_id_bound")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetCurrentIdBound(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint>)(
                _slots[17] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[17] = nativeContext.LoadFunction(
                        "spvc_compiler_get_current_id_bound",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_get_current_id_bound")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerGetCurrentIdBound(CCompilerSHandle compiler) =>
        DllImport.CompilerGetCurrentIdBound(compiler);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredCapabilities(
        CCompilerSHandle compiler,
        CapabilityHandle* capabilities,
        nuint* num_capabilities
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CapabilityHandle*, nuint*, CResult>)(
                _slots[18] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[18] = nativeContext.LoadFunction(
                        "spvc_compiler_get_declared_capabilities",
                        "spirv-cross"
                    )
            )
        )(compiler, capabilities, num_capabilities);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredCapabilities(
        CCompilerSHandle compiler,
        CapabilityHandle* capabilities,
        nuint* num_capabilities
    ) => DllImport.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredCapabilities(
        CCompilerSHandle compiler,
        Ref<CapabilityHandle> capabilities,
        Ref<nuint> num_capabilities
    )
    {
        fixed (nuint* __dsl_num_capabilities = num_capabilities)
        fixed (CapabilityHandle* __dsl_capabilities = capabilities)
        {
            return (CResult)
                ((ICross)this).CompilerGetDeclaredCapabilities(
                    compiler,
                    __dsl_capabilities,
                    __dsl_num_capabilities
                );
        }
    }

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredCapabilities(
        CCompilerSHandle compiler,
        Ref<CapabilityHandle> capabilities,
        Ref<nuint> num_capabilities
    ) => DllImport.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredExtensions(
        CCompilerSHandle compiler,
        sbyte*** extensions,
        nuint* num_extensions
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte***, nuint*, CResult>)(
                _slots[19] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[19] = nativeContext.LoadFunction(
                        "spvc_compiler_get_declared_extensions",
                        "spirv-cross"
                    )
            )
        )(compiler, extensions, num_extensions);

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredExtensions(
        CCompilerSHandle compiler,
        sbyte*** extensions,
        nuint* num_extensions
    ) => DllImport.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredExtensions(
        CCompilerSHandle compiler,
        Ref3D<sbyte> extensions,
        Ref<nuint> num_extensions
    )
    {
        fixed (nuint* __dsl_num_extensions = num_extensions)
        fixed (sbyte*** __dsl_extensions = extensions)
        {
            return (CResult)
                ((ICross)this).CompilerGetDeclaredExtensions(
                    compiler,
                    __dsl_extensions,
                    __dsl_num_extensions
                );
        }
    }

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredExtensions(
        CCompilerSHandle compiler,
        Ref3D<sbyte> extensions,
        Ref<nuint> num_extensions
    ) => DllImport.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredStructMemberSize(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CTypeSHandle, uint, nuint*, CResult>)(
                _slots[20] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[20] = nativeContext.LoadFunction(
                        "spvc_compiler_get_declared_struct_member_size",
                        "spirv-cross"
                    )
            )
        )(compiler, type, index, size);

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredStructMemberSize(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        nuint* size
    ) => DllImport.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredStructMemberSize(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (CResult)
                ((ICross)this).CompilerGetDeclaredStructMemberSize(
                    compiler,
                    type,
                    index,
                    __dsl_size
                );
        }
    }

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredStructMemberSize(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<nuint> size
    ) => DllImport.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredStructSize(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CTypeSHandle, nuint*, CResult>)(
                _slots[21] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[21] = nativeContext.LoadFunction(
                        "spvc_compiler_get_declared_struct_size",
                        "spirv-cross"
                    )
            )
        )(compiler, struct_type, size);

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredStructSize(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        nuint* size
    ) => DllImport.CompilerGetDeclaredStructSize(compiler, struct_type, size);

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredStructSize(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (CResult)
                ((ICross)this).CompilerGetDeclaredStructSize(compiler, struct_type, __dsl_size);
        }
    }

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredStructSize(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        Ref<nuint> size
    ) => DllImport.CompilerGetDeclaredStructSize(compiler, struct_type, size);

    [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredStructSizeRuntimeArray(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        nuint array_size,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CTypeSHandle, nuint, nuint*, CResult>)(
                _slots[22] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[22] = nativeContext.LoadFunction(
                        "spvc_compiler_get_declared_struct_size_runtime_array",
                        "spirv-cross"
                    )
            )
        )(compiler, struct_type, array_size, size);

    [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredStructSizeRuntimeArray(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        nuint array_size,
        nuint* size
    ) =>
        DllImport.CompilerGetDeclaredStructSizeRuntimeArray(
            compiler,
            struct_type,
            array_size,
            size
        );

    [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetDeclaredStructSizeRuntimeArray(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        nuint array_size,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (CResult)
                ((ICross)this).CompilerGetDeclaredStructSizeRuntimeArray(
                    compiler,
                    struct_type,
                    array_size,
                    __dsl_size
                );
        }
    }

    [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetDeclaredStructSizeRuntimeArray(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        nuint array_size,
        Ref<nuint> size
    ) =>
        DllImport.CompilerGetDeclaredStructSizeRuntimeArray(
            compiler,
            struct_type,
            array_size,
            size
        );

    [NativeName("spvc_compiler_get_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, SpvDecoration_, uint>)(
                _slots[23] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[23] = nativeContext.LoadFunction(
                        "spvc_compiler_get_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerGetDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) => DllImport.CompilerGetDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) => (sbyte*)((ICross)this).CompilerGetDecorationStringRaw(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) => DllImport.CompilerGetDecorationString(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetDecorationStringRaw(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, SpvDecoration_, sbyte*>)(
                _slots[24] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[24] = nativeContext.LoadFunction(
                        "spvc_compiler_get_decoration_string",
                        "spirv-cross"
                    )
            )
        )(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* CompilerGetDecorationStringRaw(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) => DllImport.CompilerGetDecorationStringRaw(compiler, id, decoration);

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetEntryPoints(
        CCompilerSHandle compiler,
        CEntryPoint** entry_points,
        nuint* num_entry_points
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CEntryPoint**, nuint*, CResult>)(
                _slots[25] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[25] = nativeContext.LoadFunction(
                        "spvc_compiler_get_entry_points",
                        "spirv-cross"
                    )
            )
        )(compiler, entry_points, num_entry_points);

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetEntryPoints(
        CCompilerSHandle compiler,
        CEntryPoint** entry_points,
        nuint* num_entry_points
    ) => DllImport.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetEntryPoints(
        CCompilerSHandle compiler,
        Ref2D<CEntryPoint> entry_points,
        Ref<nuint> num_entry_points
    )
    {
        fixed (nuint* __dsl_num_entry_points = num_entry_points)
        fixed (CEntryPoint** __dsl_entry_points = entry_points)
        {
            return (CResult)
                ((ICross)this).CompilerGetEntryPoints(
                    compiler,
                    __dsl_entry_points,
                    __dsl_num_entry_points
                );
        }
    }

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetEntryPoints(
        CCompilerSHandle compiler,
        Ref2D<CEntryPoint> entry_points,
        Ref<nuint> num_entry_points
    ) => DllImport.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

    [NativeName("spvc_compiler_get_execution_mode_argument")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetExecutionModeArgument(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionMode_, uint>)(
                _slots[26] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[26] = nativeContext.LoadFunction(
                        "spvc_compiler_get_execution_mode_argument",
                        "spirv-cross"
                    )
            )
        )(compiler, mode);

    [NativeName("spvc_compiler_get_execution_mode_argument")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerGetExecutionModeArgument(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode
    ) => DllImport.CompilerGetExecutionModeArgument(compiler, mode);

    [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetExecutionModeArgumentByIndex(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode,
        uint index
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionMode_, uint, uint>)(
                _slots[27] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[27] = nativeContext.LoadFunction(
                        "spvc_compiler_get_execution_mode_argument_by_index",
                        "spirv-cross"
                    )
            )
        )(compiler, mode, index);

    [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerGetExecutionModeArgumentByIndex(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode,
        uint index
    ) => DllImport.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

    [NativeName("spvc_compiler_get_execution_model")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    SpvExecutionModel_ ICross.CompilerGetExecutionModel(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionModel_>)(
                _slots[28] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[28] = nativeContext.LoadFunction(
                        "spvc_compiler_get_execution_model",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_get_execution_model")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static SpvExecutionModel_ CompilerGetExecutionModel(CCompilerSHandle compiler) =>
        DllImport.CompilerGetExecutionModel(compiler);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetExecutionModes(
        CCompilerSHandle compiler,
        SpvExecutionMode_** modes,
        nuint* num_modes
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionMode_**, nuint*, CResult>)(
                _slots[29] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[29] = nativeContext.LoadFunction(
                        "spvc_compiler_get_execution_modes",
                        "spirv-cross"
                    )
            )
        )(compiler, modes, num_modes);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetExecutionModes(
        CCompilerSHandle compiler,
        SpvExecutionMode_** modes,
        nuint* num_modes
    ) => DllImport.CompilerGetExecutionModes(compiler, modes, num_modes);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetExecutionModes(
        CCompilerSHandle compiler,
        Ref2D<SpvExecutionMode_> modes,
        Ref<nuint> num_modes
    )
    {
        fixed (nuint* __dsl_num_modes = num_modes)
        fixed (SpvExecutionMode_** __dsl_modes = modes)
        {
            return (CResult)
                ((ICross)this).CompilerGetExecutionModes(compiler, __dsl_modes, __dsl_num_modes);
        }
    }

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetExecutionModes(
        CCompilerSHandle compiler,
        Ref2D<SpvExecutionMode_> modes,
        Ref<nuint> num_modes
    ) => DllImport.CompilerGetExecutionModes(compiler, modes, num_modes);

    [NativeName("spvc_compiler_get_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, SpvDecoration_, uint>)(
                _slots[30] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[30] = nativeContext.LoadFunction(
                        "spvc_compiler_get_member_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerGetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) => DllImport.CompilerGetMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) =>
        (sbyte*)
            ((ICross)this).CompilerGetMemberDecorationStringRaw(
                compiler,
                id,
                member_index,
                decoration
            );

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) => DllImport.CompilerGetMemberDecorationString(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetMemberDecorationStringRaw(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, SpvDecoration_, sbyte*>)(
                _slots[31] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[31] = nativeContext.LoadFunction(
                        "spvc_compiler_get_member_decoration_string",
                        "spirv-cross"
                    )
            )
        )(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* CompilerGetMemberDecorationStringRaw(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) => DllImport.CompilerGetMemberDecorationStringRaw(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetMemberName(
        CCompilerSHandle compiler,
        uint id,
        uint member_index
    ) => (sbyte*)((ICross)this).CompilerGetMemberNameRaw(compiler, id, member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetMemberName(
        CCompilerSHandle compiler,
        uint id,
        uint member_index
    ) => DllImport.CompilerGetMemberName(compiler, id, member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetMemberNameRaw(CCompilerSHandle compiler, uint id, uint member_index) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, sbyte*>)(
                _slots[32] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[32] = nativeContext.LoadFunction(
                        "spvc_compiler_get_member_name",
                        "spirv-cross"
                    )
            )
        )(compiler, id, member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* CompilerGetMemberNameRaw(
        CCompilerSHandle compiler,
        uint id,
        uint member_index
    ) => DllImport.CompilerGetMemberNameRaw(compiler, id, member_index);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetName(CCompilerSHandle compiler, uint id) =>
        (sbyte*)((ICross)this).CompilerGetNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetName(CCompilerSHandle compiler, uint id) =>
        DllImport.CompilerGetName(compiler, id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetNameRaw(CCompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, sbyte*>)(
                _slots[33] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[33] = nativeContext.LoadFunction(
                        "spvc_compiler_get_name",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* CompilerGetNameRaw(CCompilerSHandle compiler, uint id) =>
        DllImport.CompilerGetNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_num_required_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    nuint ICross.CompilerGetNumRequiredExtensions(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, nuint>)(
                _slots[34] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[34] = nativeContext.LoadFunction(
                        "spvc_compiler_get_num_required_extensions",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_get_num_required_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static nuint CompilerGetNumRequiredExtensions(CCompilerSHandle compiler) =>
        DllImport.CompilerGetNumRequiredExtensions(compiler);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetRemappedDeclaredBlockName(CCompilerSHandle compiler, uint id) =>
        (sbyte*)((ICross)this).CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
        CCompilerSHandle compiler,
        uint id
    ) => DllImport.CompilerGetRemappedDeclaredBlockName(compiler, id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetRemappedDeclaredBlockNameRaw(CCompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, sbyte*>)(
                _slots[35] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[35] = nativeContext.LoadFunction(
                        "spvc_compiler_get_remapped_declared_block_name",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* CompilerGetRemappedDeclaredBlockNameRaw(
        CCompilerSHandle compiler,
        uint id
    ) => DllImport.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetRequiredExtension(CCompilerSHandle compiler, nuint index) =>
        (sbyte*)((ICross)this).CompilerGetRequiredExtensionRaw(compiler, index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetRequiredExtension(CCompilerSHandle compiler, nuint index) =>
        DllImport.CompilerGetRequiredExtension(compiler, index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetRequiredExtensionRaw(CCompilerSHandle compiler, nuint index) =>
        (
            (delegate* unmanaged<CCompilerSHandle, nuint, sbyte*>)(
                _slots[36] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[36] = nativeContext.LoadFunction(
                        "spvc_compiler_get_required_extension",
                        "spirv-cross"
                    )
            )
        )(compiler, index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* CompilerGetRequiredExtensionRaw(CCompilerSHandle compiler, nuint index) =>
        DllImport.CompilerGetRequiredExtensionRaw(compiler, index);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetSpecializationConstants(
        CCompilerSHandle compiler,
        CSpecializationConstant** constants,
        nuint* num_constants
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CSpecializationConstant**, nuint*, CResult>)(
                _slots[37] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[37] = nativeContext.LoadFunction(
                        "spvc_compiler_get_specialization_constants",
                        "spirv-cross"
                    )
            )
        )(compiler, constants, num_constants);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetSpecializationConstants(
        CCompilerSHandle compiler,
        CSpecializationConstant** constants,
        nuint* num_constants
    ) => DllImport.CompilerGetSpecializationConstants(compiler, constants, num_constants);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerGetSpecializationConstants(
        CCompilerSHandle compiler,
        Ref2D<CSpecializationConstant> constants,
        Ref<nuint> num_constants
    )
    {
        fixed (nuint* __dsl_num_constants = num_constants)
        fixed (CSpecializationConstant** __dsl_constants = constants)
        {
            return (CResult)
                ((ICross)this).CompilerGetSpecializationConstants(
                    compiler,
                    __dsl_constants,
                    __dsl_num_constants
                );
        }
    }

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerGetSpecializationConstants(
        CCompilerSHandle compiler,
        Ref2D<CSpecializationConstant> constants,
        Ref<nuint> num_constants
    ) => DllImport.CompilerGetSpecializationConstants(compiler, constants, num_constants);

    [NativeName("spvc_compiler_get_type_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CTypeSHandle ICross.CompilerGetTypeHandle(CCompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, CTypeSHandle>)(
                _slots[38] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[38] = nativeContext.LoadFunction(
                        "spvc_compiler_get_type_handle",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_get_type_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CTypeSHandle CompilerGetTypeHandle(CCompilerSHandle compiler, uint id) =>
        DllImport.CompilerGetTypeHandle(compiler, id);

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetWorkGroupSizeSpecializationConstants(
        CCompilerSHandle compiler,
        CSpecializationConstant* x,
        CSpecializationConstant* y,
        CSpecializationConstant* z
    ) =>
        (
            (delegate* unmanaged<
                CCompilerSHandle,
                CSpecializationConstant*,
                CSpecializationConstant*,
                CSpecializationConstant*,
                uint>)(
                _slots[39] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[39] = nativeContext.LoadFunction(
                        "spvc_compiler_get_work_group_size_specialization_constants",
                        "spirv-cross"
                    )
            )
        )(compiler, x, y, z);

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerGetWorkGroupSizeSpecializationConstants(
        CCompilerSHandle compiler,
        CSpecializationConstant* x,
        CSpecializationConstant* y,
        CSpecializationConstant* z
    ) => DllImport.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetWorkGroupSizeSpecializationConstants(
        CCompilerSHandle compiler,
        Ref<CSpecializationConstant> x,
        Ref<CSpecializationConstant> y,
        Ref<CSpecializationConstant> z
    )
    {
        fixed (CSpecializationConstant* __dsl_z = z)
        fixed (CSpecializationConstant* __dsl_y = y)
        fixed (CSpecializationConstant* __dsl_x = x)
        {
            return (uint)
                ((ICross)this).CompilerGetWorkGroupSizeSpecializationConstants(
                    compiler,
                    __dsl_x,
                    __dsl_y,
                    __dsl_z
                );
        }
    }

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerGetWorkGroupSizeSpecializationConstants(
        CCompilerSHandle compiler,
        Ref<CSpecializationConstant> x,
        Ref<CSpecializationConstant> y,
        Ref<CSpecializationConstant> z
    ) => DllImport.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

    [NativeName("spvc_compiler_has_active_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerHasActiveBuiltin(
        CCompilerSHandle compiler,
        SpvBuiltIn_ builtin,
        SpvStorageClass_ storage
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvBuiltIn_, SpvStorageClass_, byte>)(
                _slots[40] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[40] = nativeContext.LoadFunction(
                        "spvc_compiler_has_active_builtin",
                        "spirv-cross"
                    )
            )
        )(compiler, builtin, storage);

    [NativeName("spvc_compiler_has_active_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerHasActiveBuiltin(
        CCompilerSHandle compiler,
        SpvBuiltIn_ builtin,
        SpvStorageClass_ storage
    ) => DllImport.CompilerHasActiveBuiltin(compiler, builtin, storage);

    [NativeName("spvc_compiler_has_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerHasDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, SpvDecoration_, byte>)(
                _slots[41] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[41] = nativeContext.LoadFunction(
                        "spvc_compiler_has_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, decoration);

    [NativeName("spvc_compiler_has_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerHasDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) => DllImport.CompilerHasDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_has_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerHasMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, SpvDecoration_, byte>)(
                _slots[42] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[42] = nativeContext.LoadFunction(
                        "spvc_compiler_has_member_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_has_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerHasMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) => DllImport.CompilerHasMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerHlslAddResourceBinding(
        CCompilerSHandle compiler,
        CHlslResourceBinding* binding
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CHlslResourceBinding*, CResult>)(
                _slots[43] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[43] = nativeContext.LoadFunction(
                        "spvc_compiler_hlsl_add_resource_binding",
                        "spirv-cross"
                    )
            )
        )(compiler, binding);

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerHlslAddResourceBinding(
        CCompilerSHandle compiler,
        CHlslResourceBinding* binding
    ) => DllImport.CompilerHlslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerHlslAddResourceBinding(
        CCompilerSHandle compiler,
        Ref<CHlslResourceBinding> binding
    )
    {
        fixed (CHlslResourceBinding* __dsl_binding = binding)
        {
            return (CResult)((ICross)this).CompilerHlslAddResourceBinding(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerHlslAddResourceBinding(
        CCompilerSHandle compiler,
        Ref<CHlslResourceBinding> binding
    ) => DllImport.CompilerHlslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerHlslAddVertexAttributeRemap(
        CCompilerSHandle compiler,
        CHlslVertexAttributeRemap* remap,
        nuint remaps
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CHlslVertexAttributeRemap*, nuint, CResult>)(
                _slots[44] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[44] = nativeContext.LoadFunction(
                        "spvc_compiler_hlsl_add_vertex_attribute_remap",
                        "spirv-cross"
                    )
            )
        )(compiler, remap, remaps);

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerHlslAddVertexAttributeRemap(
        CCompilerSHandle compiler,
        CHlslVertexAttributeRemap* remap,
        nuint remaps
    ) => DllImport.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerHlslAddVertexAttributeRemap(
        CCompilerSHandle compiler,
        Ref<CHlslVertexAttributeRemap> remap,
        nuint remaps
    )
    {
        fixed (CHlslVertexAttributeRemap* __dsl_remap = remap)
        {
            return (CResult)
                ((ICross)this).CompilerHlslAddVertexAttributeRemap(compiler, __dsl_remap, remaps);
        }
    }

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerHlslAddVertexAttributeRemap(
        CCompilerSHandle compiler,
        Ref<CHlslVertexAttributeRemap> remap,
        nuint remaps
    ) => DllImport.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

    [NativeName("spvc_compiler_hlsl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerHlslIsResourceUsed(
        CCompilerSHandle compiler,
        SpvExecutionModel_ model,
        uint set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionModel_, uint, uint, byte>)(
                _slots[45] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[45] = nativeContext.LoadFunction(
                        "spvc_compiler_hlsl_is_resource_used",
                        "spirv-cross"
                    )
            )
        )(compiler, model, set, binding);

    [NativeName("spvc_compiler_hlsl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerHlslIsResourceUsed(
        CCompilerSHandle compiler,
        SpvExecutionModel_ model,
        uint set,
        uint binding
    ) => DllImport.CompilerHlslIsResourceUsed(compiler, model, set, binding);

    [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerHlslRemapNumWorkgroupsBuiltin(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint>)(
                _slots[46] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[46] = nativeContext.LoadFunction(
                        "spvc_compiler_hlsl_remap_num_workgroups_builtin",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerHlslRemapNumWorkgroupsBuiltin(CCompilerSHandle compiler) =>
        DllImport.CompilerHlslRemapNumWorkgroupsBuiltin(compiler);

    [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerHlslSetResourceBindingFlags(CCompilerSHandle compiler, uint flags) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, CResult>)(
                _slots[47] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[47] = nativeContext.LoadFunction(
                        "spvc_compiler_hlsl_set_resource_binding_flags",
                        "spirv-cross"
                    )
            )
        )(compiler, flags);

    [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerHlslSetResourceBindingFlags(
        CCompilerSHandle compiler,
        uint flags
    ) => DllImport.CompilerHlslSetResourceBindingFlags(compiler, flags);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerHlslSetRootConstantsLayout(
        CCompilerSHandle compiler,
        CHlslRootConstants* constant_info,
        nuint count
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CHlslRootConstants*, nuint, CResult>)(
                _slots[48] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[48] = nativeContext.LoadFunction(
                        "spvc_compiler_hlsl_set_root_constants_layout",
                        "spirv-cross"
                    )
            )
        )(compiler, constant_info, count);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerHlslSetRootConstantsLayout(
        CCompilerSHandle compiler,
        CHlslRootConstants* constant_info,
        nuint count
    ) => DllImport.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerHlslSetRootConstantsLayout(
        CCompilerSHandle compiler,
        Ref<CHlslRootConstants> constant_info,
        nuint count
    )
    {
        fixed (CHlslRootConstants* __dsl_constant_info = constant_info)
        {
            return (CResult)
                ((ICross)this).CompilerHlslSetRootConstantsLayout(
                    compiler,
                    __dsl_constant_info,
                    count
                );
        }
    }

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerHlslSetRootConstantsLayout(
        CCompilerSHandle compiler,
        Ref<CHlslRootConstants> constant_info,
        nuint count
    ) => DllImport.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

    [NativeName("spvc_compiler_install_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerInstallCompilerOptions(
        CCompilerSHandle compiler,
        CCompilerOptionsSHandle options
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CCompilerOptionsSHandle, CResult>)(
                _slots[49] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[49] = nativeContext.LoadFunction(
                        "spvc_compiler_install_compiler_options",
                        "spirv-cross"
                    )
            )
        )(compiler, options);

    [NativeName("spvc_compiler_install_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerInstallCompilerOptions(
        CCompilerSHandle compiler,
        CCompilerOptionsSHandle options
    ) => DllImport.CompilerInstallCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMaskStageOutputByBuiltin(
        CCompilerSHandle compiler,
        SpvBuiltIn_ builtin
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvBuiltIn_, CResult>)(
                _slots[50] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[50] = nativeContext.LoadFunction(
                        "spvc_compiler_mask_stage_output_by_builtin",
                        "spirv-cross"
                    )
            )
        )(compiler, builtin);

    [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMaskStageOutputByBuiltin(
        CCompilerSHandle compiler,
        SpvBuiltIn_ builtin
    ) => DllImport.CompilerMaskStageOutputByBuiltin(compiler, builtin);

    [NativeName("spvc_compiler_mask_stage_output_by_location")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMaskStageOutputByLocation(
        CCompilerSHandle compiler,
        uint location,
        uint component
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, CResult>)(
                _slots[51] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[51] = nativeContext.LoadFunction(
                        "spvc_compiler_mask_stage_output_by_location",
                        "spirv-cross"
                    )
            )
        )(compiler, location, component);

    [NativeName("spvc_compiler_mask_stage_output_by_location")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMaskStageOutputByLocation(
        CCompilerSHandle compiler,
        uint location,
        uint component
    ) => DllImport.CompilerMaskStageOutputByLocation(compiler, location, component);

    [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddDiscreteDescriptorSet(CCompilerSHandle compiler, uint desc_set) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, CResult>)(
                _slots[52] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[52] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_discrete_descriptor_set",
                        "spirv-cross"
                    )
            )
        )(compiler, desc_set);

    [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddDiscreteDescriptorSet(
        CCompilerSHandle compiler,
        uint desc_set
    ) => DllImport.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

    [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddDynamicBuffer(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        uint index
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, uint, CResult>)(
                _slots[53] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[53] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_dynamic_buffer",
                        "spirv-cross"
                    )
            )
        )(compiler, desc_set, binding, index);

    [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddDynamicBuffer(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        uint index
    ) => DllImport.CompilerMslAddDynamicBuffer(compiler, desc_set, binding, index);

    [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddInlineUniformBlock(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, CResult>)(
                _slots[54] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[54] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_inline_uniform_block",
                        "spirv-cross"
                    )
            )
        )(compiler, desc_set, binding);

    [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddInlineUniformBlock(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding
    ) => DllImport.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddResourceBinding(
        CCompilerSHandle compiler,
        CMslResourceBinding* binding
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CMslResourceBinding*, CResult>)(
                _slots[55] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[55] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_resource_binding",
                        "spirv-cross"
                    )
            )
        )(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddResourceBinding(
        CCompilerSHandle compiler,
        CMslResourceBinding* binding
    ) => DllImport.CompilerMslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddResourceBinding(
        CCompilerSHandle compiler,
        Ref<CMslResourceBinding> binding
    )
    {
        fixed (CMslResourceBinding* __dsl_binding = binding)
        {
            return (CResult)((ICross)this).CompilerMslAddResourceBinding(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddResourceBinding(
        CCompilerSHandle compiler,
        Ref<CMslResourceBinding> binding
    ) => DllImport.CompilerMslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddResourceBinding2(
        CCompilerSHandle compiler,
        CMslResourceBinding2* binding
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CMslResourceBinding2*, CResult>)(
                _slots[56] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[56] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_resource_binding_2",
                        "spirv-cross"
                    )
            )
        )(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddResourceBinding2(
        CCompilerSHandle compiler,
        CMslResourceBinding2* binding
    ) => DllImport.CompilerMslAddResourceBinding2(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddResourceBinding2(
        CCompilerSHandle compiler,
        Ref<CMslResourceBinding2> binding
    )
    {
        fixed (CMslResourceBinding2* __dsl_binding = binding)
        {
            return (CResult)((ICross)this).CompilerMslAddResourceBinding2(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddResourceBinding2(
        CCompilerSHandle compiler,
        Ref<CMslResourceBinding2> binding
    ) => DllImport.CompilerMslAddResourceBinding2(compiler, binding);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddShaderInput(
        CCompilerSHandle compiler,
        CMslShaderInterfaceVar* input
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CMslShaderInterfaceVar*, CResult>)(
                _slots[57] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[57] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_shader_input",
                        "spirv-cross"
                    )
            )
        )(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddShaderInput(
        CCompilerSHandle compiler,
        CMslShaderInterfaceVar* input
    ) => DllImport.CompilerMslAddShaderInput(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddShaderInput(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar> input
    )
    {
        fixed (CMslShaderInterfaceVar* __dsl_input = input)
        {
            return (CResult)((ICross)this).CompilerMslAddShaderInput(compiler, __dsl_input);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddShaderInput(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar> input
    ) => DllImport.CompilerMslAddShaderInput(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddShaderInput2(
        CCompilerSHandle compiler,
        CMslShaderInterfaceVar2* input
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CMslShaderInterfaceVar2*, CResult>)(
                _slots[58] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[58] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_shader_input_2",
                        "spirv-cross"
                    )
            )
        )(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddShaderInput2(
        CCompilerSHandle compiler,
        CMslShaderInterfaceVar2* input
    ) => DllImport.CompilerMslAddShaderInput2(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddShaderInput2(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar2> input
    )
    {
        fixed (CMslShaderInterfaceVar2* __dsl_input = input)
        {
            return (CResult)((ICross)this).CompilerMslAddShaderInput2(compiler, __dsl_input);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddShaderInput2(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar2> input
    ) => DllImport.CompilerMslAddShaderInput2(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddShaderOutput(
        CCompilerSHandle compiler,
        CMslShaderInterfaceVar* output
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CMslShaderInterfaceVar*, CResult>)(
                _slots[59] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[59] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_shader_output",
                        "spirv-cross"
                    )
            )
        )(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddShaderOutput(
        CCompilerSHandle compiler,
        CMslShaderInterfaceVar* output
    ) => DllImport.CompilerMslAddShaderOutput(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddShaderOutput(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar> output
    )
    {
        fixed (CMslShaderInterfaceVar* __dsl_output = output)
        {
            return (CResult)((ICross)this).CompilerMslAddShaderOutput(compiler, __dsl_output);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddShaderOutput(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar> output
    ) => DllImport.CompilerMslAddShaderOutput(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddShaderOutput2(
        CCompilerSHandle compiler,
        CMslShaderInterfaceVar2* output
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CMslShaderInterfaceVar2*, CResult>)(
                _slots[60] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[60] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_shader_output_2",
                        "spirv-cross"
                    )
            )
        )(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddShaderOutput2(
        CCompilerSHandle compiler,
        CMslShaderInterfaceVar2* output
    ) => DllImport.CompilerMslAddShaderOutput2(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddShaderOutput2(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar2> output
    )
    {
        fixed (CMslShaderInterfaceVar2* __dsl_output = output)
        {
            return (CResult)((ICross)this).CompilerMslAddShaderOutput2(compiler, __dsl_output);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddShaderOutput2(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar2> output
    ) => DllImport.CompilerMslAddShaderOutput2(compiler, output);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddVertexAttribute(
        CCompilerSHandle compiler,
        CMslVertexAttribute* attrs
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CMslVertexAttribute*, CResult>)(
                _slots[61] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[61] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_add_vertex_attribute",
                        "spirv-cross"
                    )
            )
        )(compiler, attrs);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddVertexAttribute(
        CCompilerSHandle compiler,
        CMslVertexAttribute* attrs
    ) => DllImport.CompilerMslAddVertexAttribute(compiler, attrs);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslAddVertexAttribute(
        CCompilerSHandle compiler,
        Ref<CMslVertexAttribute> attrs
    )
    {
        fixed (CMslVertexAttribute* __dsl_attrs = attrs)
        {
            return (CResult)((ICross)this).CompilerMslAddVertexAttribute(compiler, __dsl_attrs);
        }
    }

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslAddVertexAttribute(
        CCompilerSHandle compiler,
        Ref<CMslVertexAttribute> attrs
    ) => DllImport.CompilerMslAddVertexAttribute(compiler, attrs);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerMslGetAutomaticResourceBinding(CCompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint>)(
                _slots[62] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[62] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_get_automatic_resource_binding",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerMslGetAutomaticResourceBinding(CCompilerSHandle compiler, uint id) =>
        DllImport.CompilerMslGetAutomaticResourceBinding(compiler, id);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerMslGetAutomaticResourceBindingSecondary(
        CCompilerSHandle compiler,
        uint id
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint>)(
                _slots[63] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[63] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_get_automatic_resource_binding_secondary",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint CompilerMslGetAutomaticResourceBindingSecondary(
        CCompilerSHandle compiler,
        uint id
    ) => DllImport.CompilerMslGetAutomaticResourceBindingSecondary(compiler, id);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerMslGetCombinedSamplerSuffix(CCompilerSHandle compiler) =>
        (sbyte*)((ICross)this).CompilerMslGetCombinedSamplerSuffixRaw(compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CCompilerSHandle compiler) =>
        DllImport.CompilerMslGetCombinedSamplerSuffix(compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerMslGetCombinedSamplerSuffixRaw(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte*>)(
                _slots[64] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[64] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_get_combined_sampler_suffix",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CCompilerSHandle compiler) =>
        DllImport.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

    [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsRasterizationDisabled(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, byte>)(
                _slots[65] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[65] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_is_rasterization_disabled",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslIsRasterizationDisabled(CCompilerSHandle compiler) =>
        DllImport.CompilerMslIsRasterizationDisabled(compiler);

    [NativeName("spvc_compiler_msl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsResourceUsed(
        CCompilerSHandle compiler,
        SpvExecutionModel_ model,
        uint set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionModel_, uint, uint, byte>)(
                _slots[66] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[66] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_is_resource_used",
                        "spirv-cross"
                    )
            )
        )(compiler, model, set, binding);

    [NativeName("spvc_compiler_msl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslIsResourceUsed(
        CCompilerSHandle compiler,
        SpvExecutionModel_ model,
        uint set,
        uint binding
    ) => DllImport.CompilerMslIsResourceUsed(compiler, model, set, binding);

    [NativeName("spvc_compiler_msl_is_shader_input_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsShaderInputUsed(CCompilerSHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, byte>)(
                _slots[67] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[67] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_is_shader_input_used",
                        "spirv-cross"
                    )
            )
        )(compiler, location);

    [NativeName("spvc_compiler_msl_is_shader_input_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslIsShaderInputUsed(CCompilerSHandle compiler, uint location) =>
        DllImport.CompilerMslIsShaderInputUsed(compiler, location);

    [NativeName("spvc_compiler_msl_is_shader_output_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsShaderOutputUsed(CCompilerSHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, byte>)(
                _slots[68] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[68] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_is_shader_output_used",
                        "spirv-cross"
                    )
            )
        )(compiler, location);

    [NativeName("spvc_compiler_msl_is_shader_output_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslIsShaderOutputUsed(CCompilerSHandle compiler, uint location) =>
        DllImport.CompilerMslIsShaderOutputUsed(compiler, location);

    [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsVertexAttributeUsed(CCompilerSHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, byte>)(
                _slots[69] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[69] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_is_vertex_attribute_used",
                        "spirv-cross"
                    )
            )
        )(compiler, location);

    [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslIsVertexAttributeUsed(CCompilerSHandle compiler, uint location) =>
        DllImport.CompilerMslIsVertexAttributeUsed(compiler, location);

    [NativeName("spvc_compiler_msl_needs_aux_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsAuxBuffer(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, byte>)(
                _slots[70] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[70] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_needs_aux_buffer",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_msl_needs_aux_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslNeedsAuxBuffer(CCompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsAuxBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsBufferSizeBuffer(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, byte>)(
                _slots[71] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[71] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_needs_buffer_size_buffer",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslNeedsBufferSizeBuffer(CCompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsBufferSizeBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsInputThreadgroupMem(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, byte>)(
                _slots[72] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[72] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_needs_input_threadgroup_mem",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslNeedsInputThreadgroupMem(CCompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsInputThreadgroupMem(compiler);

    [NativeName("spvc_compiler_msl_needs_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsOutputBuffer(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, byte>)(
                _slots[73] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[73] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_needs_output_buffer",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_msl_needs_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslNeedsOutputBuffer(CCompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsOutputBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsPatchOutputBuffer(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, byte>)(
                _slots[74] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[74] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_needs_patch_output_buffer",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslNeedsPatchOutputBuffer(CCompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsPatchOutputBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsSwizzleBuffer(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, byte>)(
                _slots[75] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[75] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_needs_swizzle_buffer",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerMslNeedsSwizzleBuffer(CCompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsSwizzleBuffer(compiler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslRemapConstexprSampler(
        CCompilerSHandle compiler,
        uint id,
        CMslConstexprSampler* sampler
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, CMslConstexprSampler*, CResult>)(
                _slots[76] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[76] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_remap_constexpr_sampler",
                        "spirv-cross"
                    )
            )
        )(compiler, id, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslRemapConstexprSampler(
        CCompilerSHandle compiler,
        uint id,
        CMslConstexprSampler* sampler
    ) => DllImport.CompilerMslRemapConstexprSampler(compiler, id, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslRemapConstexprSampler(
        CCompilerSHandle compiler,
        uint id,
        Ref<CMslConstexprSampler> sampler
    )
    {
        fixed (CMslConstexprSampler* __dsl_sampler = sampler)
        {
            return (CResult)
                ((ICross)this).CompilerMslRemapConstexprSampler(compiler, id, __dsl_sampler);
        }
    }

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslRemapConstexprSampler(
        CCompilerSHandle compiler,
        uint id,
        Ref<CMslConstexprSampler> sampler
    ) => DllImport.CompilerMslRemapConstexprSampler(compiler, id, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslRemapConstexprSamplerByBinding(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        CMslConstexprSampler* sampler
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, CMslConstexprSampler*, CResult>)(
                _slots[77] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[77] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_remap_constexpr_sampler_by_binding",
                        "spirv-cross"
                    )
            )
        )(compiler, desc_set, binding, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslRemapConstexprSamplerByBinding(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        CMslConstexprSampler* sampler
    ) => DllImport.CompilerMslRemapConstexprSamplerByBinding(compiler, desc_set, binding, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslRemapConstexprSamplerByBinding(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<CMslConstexprSampler> sampler
    )
    {
        fixed (CMslConstexprSampler* __dsl_sampler = sampler)
        {
            return (CResult)
                ((ICross)this).CompilerMslRemapConstexprSamplerByBinding(
                    compiler,
                    desc_set,
                    binding,
                    __dsl_sampler
                );
        }
    }

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslRemapConstexprSamplerByBinding(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<CMslConstexprSampler> sampler
    ) => DllImport.CompilerMslRemapConstexprSamplerByBinding(compiler, desc_set, binding, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        CMslConstexprSampler* sampler,
        CMslSamplerYcbcrConversion* conv
    ) =>
        (
            (delegate* unmanaged<
                CCompilerSHandle,
                uint,
                uint,
                CMslConstexprSampler*,
                CMslSamplerYcbcrConversion*,
                CResult>)(
                _slots[78] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[78] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr",
                        "spirv-cross"
                    )
            )
        )(compiler, desc_set, binding, sampler, conv);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        CMslConstexprSampler* sampler,
        CMslSamplerYcbcrConversion* conv
    ) =>
        DllImport.CompilerMslRemapConstexprSamplerByBindingYcbcr(
            compiler,
            desc_set,
            binding,
            sampler,
            conv
        );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<CMslConstexprSampler> sampler,
        Ref<CMslSamplerYcbcrConversion> conv
    )
    {
        fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
        fixed (CMslConstexprSampler* __dsl_sampler = sampler)
        {
            return (CResult)
                ((ICross)this).CompilerMslRemapConstexprSamplerByBindingYcbcr(
                    compiler,
                    desc_set,
                    binding,
                    __dsl_sampler,
                    __dsl_conv
                );
        }
    }

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<CMslConstexprSampler> sampler,
        Ref<CMslSamplerYcbcrConversion> conv
    ) =>
        DllImport.CompilerMslRemapConstexprSamplerByBindingYcbcr(
            compiler,
            desc_set,
            binding,
            sampler,
            conv
        );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslRemapConstexprSamplerYcbcr(
        CCompilerSHandle compiler,
        uint id,
        CMslConstexprSampler* sampler,
        CMslSamplerYcbcrConversion* conv
    ) =>
        (
            (delegate* unmanaged<
                CCompilerSHandle,
                uint,
                CMslConstexprSampler*,
                CMslSamplerYcbcrConversion*,
                CResult>)(
                _slots[79] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[79] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_remap_constexpr_sampler_ycbcr",
                        "spirv-cross"
                    )
            )
        )(compiler, id, sampler, conv);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslRemapConstexprSamplerYcbcr(
        CCompilerSHandle compiler,
        uint id,
        CMslConstexprSampler* sampler,
        CMslSamplerYcbcrConversion* conv
    ) => DllImport.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslRemapConstexprSamplerYcbcr(
        CCompilerSHandle compiler,
        uint id,
        Ref<CMslConstexprSampler> sampler,
        Ref<CMslSamplerYcbcrConversion> conv
    )
    {
        fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
        fixed (CMslConstexprSampler* __dsl_sampler = sampler)
        {
            return (CResult)
                ((ICross)this).CompilerMslRemapConstexprSamplerYcbcr(
                    compiler,
                    id,
                    __dsl_sampler,
                    __dsl_conv
                );
        }
    }

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslRemapConstexprSamplerYcbcr(
        CCompilerSHandle compiler,
        uint id,
        Ref<CMslConstexprSampler> sampler,
        Ref<CMslSamplerYcbcrConversion> conv
    ) => DllImport.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

    [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslSetArgumentBufferDeviceAddressSpace(
        CCompilerSHandle compiler,
        uint desc_set,
        byte device_address
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, byte, CResult>)(
                _slots[80] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[80] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_set_argument_buffer_device_address_space",
                        "spirv-cross"
                    )
            )
        )(compiler, desc_set, device_address);

    [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslSetArgumentBufferDeviceAddressSpace(
        CCompilerSHandle compiler,
        uint desc_set,
        byte device_address
    ) =>
        DllImport.CompilerMslSetArgumentBufferDeviceAddressSpace(
            compiler,
            desc_set,
            device_address
        );

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslSetCombinedSamplerSuffix(CCompilerSHandle compiler, sbyte* suffix) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte*, CResult>)(
                _slots[81] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[81] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_set_combined_sampler_suffix",
                        "spirv-cross"
                    )
            )
        )(compiler, suffix);

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslSetCombinedSamplerSuffix(
        CCompilerSHandle compiler,
        sbyte* suffix
    ) => DllImport.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslSetCombinedSamplerSuffix(CCompilerSHandle compiler, Ref<sbyte> suffix)
    {
        fixed (sbyte* __dsl_suffix = suffix)
        {
            return (CResult)
                ((ICross)this).CompilerMslSetCombinedSamplerSuffix(compiler, __dsl_suffix);
        }
    }

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslSetCombinedSamplerSuffix(
        CCompilerSHandle compiler,
        Ref<sbyte> suffix
    ) => DllImport.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

    [NativeName("spvc_compiler_msl_set_fragment_output_components")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_fragment_output_components")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerMslSetFragmentOutputComponents(
        CCompilerSHandle compiler,
        uint location,
        uint components
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, CResult>)(
                _slots[82] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[82] = nativeContext.LoadFunction(
                        "spvc_compiler_msl_set_fragment_output_components",
                        "spirv-cross"
                    )
            )
        )(compiler, location, components);

    [NativeName("spvc_compiler_msl_set_fragment_output_components")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_fragment_output_components")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerMslSetFragmentOutputComponents(
        CCompilerSHandle compiler,
        uint location,
        uint components
    ) => DllImport.CompilerMslSetFragmentOutputComponents(compiler, location, components);

    [NativeName("spvc_compiler_options_set_bool")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerOptionsSetBool(
        CCompilerOptionsSHandle options,
        CCompilerOption option,
        byte value
    ) =>
        (
            (delegate* unmanaged<CCompilerOptionsSHandle, CCompilerOption, byte, CResult>)(
                _slots[83] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[83] = nativeContext.LoadFunction(
                        "spvc_compiler_options_set_bool",
                        "spirv-cross"
                    )
            )
        )(options, option, value);

    [NativeName("spvc_compiler_options_set_bool")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerOptionsSetBool(
        CCompilerOptionsSHandle options,
        CCompilerOption option,
        byte value
    ) => DllImport.CompilerOptionsSetBool(options, option, value);

    [NativeName("spvc_compiler_options_set_uint")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerOptionsSetUint(
        CCompilerOptionsSHandle options,
        CCompilerOption option,
        uint value
    ) =>
        (
            (delegate* unmanaged<CCompilerOptionsSHandle, CCompilerOption, uint, CResult>)(
                _slots[84] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[84] = nativeContext.LoadFunction(
                        "spvc_compiler_options_set_uint",
                        "spirv-cross"
                    )
            )
        )(options, option, value);

    [NativeName("spvc_compiler_options_set_uint")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerOptionsSetUint(
        CCompilerOptionsSHandle options,
        CCompilerOption option,
        uint value
    ) => DllImport.CompilerOptionsSetUint(options, option, value);

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerRenameEntryPoint(
        CCompilerSHandle compiler,
        sbyte* old_name,
        sbyte* new_name,
        SpvExecutionModel_ model
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte*, sbyte*, SpvExecutionModel_, CResult>)(
                _slots[85] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[85] = nativeContext.LoadFunction(
                        "spvc_compiler_rename_entry_point",
                        "spirv-cross"
                    )
            )
        )(compiler, old_name, new_name, model);

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerRenameEntryPoint(
        CCompilerSHandle compiler,
        sbyte* old_name,
        sbyte* new_name,
        SpvExecutionModel_ model
    ) => DllImport.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerRenameEntryPoint(
        CCompilerSHandle compiler,
        Ref<sbyte> old_name,
        Ref<sbyte> new_name,
        SpvExecutionModel_ model
    )
    {
        fixed (sbyte* __dsl_new_name = new_name)
        fixed (sbyte* __dsl_old_name = old_name)
        {
            return (CResult)
                ((ICross)this).CompilerRenameEntryPoint(
                    compiler,
                    __dsl_old_name,
                    __dsl_new_name,
                    model
                );
        }
    }

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerRenameEntryPoint(
        CCompilerSHandle compiler,
        Ref<sbyte> old_name,
        Ref<sbyte> new_name,
        SpvExecutionModel_ model
    ) => DllImport.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerRequireExtension(CCompilerSHandle compiler, sbyte* ext) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte*, CResult>)(
                _slots[86] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[86] = nativeContext.LoadFunction(
                        "spvc_compiler_require_extension",
                        "spirv-cross"
                    )
            )
        )(compiler, ext);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerRequireExtension(CCompilerSHandle compiler, sbyte* ext) =>
        DllImport.CompilerRequireExtension(compiler, ext);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerRequireExtension(CCompilerSHandle compiler, Ref<sbyte> ext)
    {
        fixed (sbyte* __dsl_ext = ext)
        {
            return (CResult)((ICross)this).CompilerRequireExtension(compiler, __dsl_ext);
        }
    }

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerRequireExtension(CCompilerSHandle compiler, Ref<sbyte> ext) =>
        DllImport.CompilerRequireExtension(compiler, ext);

    [NativeName("spvc_compiler_set_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        uint argument
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, SpvDecoration_, uint, void>)(
                _slots[87] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[87] = nativeContext.LoadFunction(
                        "spvc_compiler_set_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        uint argument
    ) => DllImport.CompilerSetDecoration(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, SpvDecoration_, sbyte*, void>)(
                _slots[88] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[88] = nativeContext.LoadFunction(
                        "spvc_compiler_set_decoration_string",
                        "spirv-cross"
                    )
            )
        )(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        sbyte* argument
    ) => DllImport.CompilerSetDecorationString(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        Ref<sbyte> argument
    )
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ICross)this).CompilerSetDecorationString(compiler, id, decoration, __dsl_argument);
        }
    }

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        Ref<sbyte> argument
    ) => DllImport.CompilerSetDecorationString(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_enabled_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_enabled_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerSetEnabledInterfaceVariables(
        CCompilerSHandle compiler,
        CSetSHandle set
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CSetSHandle, CResult>)(
                _slots[89] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[89] = nativeContext.LoadFunction(
                        "spvc_compiler_set_enabled_interface_variables",
                        "spirv-cross"
                    )
            )
        )(compiler, set);

    [NativeName("spvc_compiler_set_enabled_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_enabled_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerSetEnabledInterfaceVariables(
        CCompilerSHandle compiler,
        CSetSHandle set
    ) => DllImport.CompilerSetEnabledInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerSetEntryPoint(
        CCompilerSHandle compiler,
        sbyte* name,
        SpvExecutionModel_ model
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, sbyte*, SpvExecutionModel_, CResult>)(
                _slots[90] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[90] = nativeContext.LoadFunction(
                        "spvc_compiler_set_entry_point",
                        "spirv-cross"
                    )
            )
        )(compiler, name, model);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerSetEntryPoint(
        CCompilerSHandle compiler,
        sbyte* name,
        SpvExecutionModel_ model
    ) => DllImport.CompilerSetEntryPoint(compiler, name, model);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerSetEntryPoint(
        CCompilerSHandle compiler,
        Ref<sbyte> name,
        SpvExecutionModel_ model
    )
    {
        fixed (sbyte* __dsl_name = name)
        {
            return (CResult)((ICross)this).CompilerSetEntryPoint(compiler, __dsl_name, model);
        }
    }

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerSetEntryPoint(
        CCompilerSHandle compiler,
        Ref<sbyte> name,
        SpvExecutionModel_ model
    ) => DllImport.CompilerSetEntryPoint(compiler, name, model);

    [NativeName("spvc_compiler_set_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetExecutionMode(CCompilerSHandle compiler, SpvExecutionMode_ mode) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionMode_, void>)(
                _slots[91] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[91] = nativeContext.LoadFunction(
                        "spvc_compiler_set_execution_mode",
                        "spirv-cross"
                    )
            )
        )(compiler, mode);

    [NativeName("spvc_compiler_set_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetExecutionMode(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode
    ) => DllImport.CompilerSetExecutionMode(compiler, mode);

    [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode_with_arguments")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetExecutionModeWithArguments(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode,
        uint arg0,
        uint arg1,
        uint arg2
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionMode_, uint, uint, uint, void>)(
                _slots[92] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[92] = nativeContext.LoadFunction(
                        "spvc_compiler_set_execution_mode_with_arguments",
                        "spirv-cross"
                    )
            )
        )(compiler, mode, arg0, arg1, arg2);

    [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode_with_arguments")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetExecutionModeWithArguments(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode,
        uint arg0,
        uint arg1,
        uint arg2
    ) => DllImport.CompilerSetExecutionModeWithArguments(compiler, mode, arg0, arg1, arg2);

    [NativeName("spvc_compiler_set_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        uint argument
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, SpvDecoration_, uint, void>)(
                _slots[93] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[93] = nativeContext.LoadFunction(
                        "spvc_compiler_set_member_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, member_index, decoration, argument);

    [NativeName("spvc_compiler_set_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        uint argument
    ) => DllImport.CompilerSetMemberDecoration(compiler, id, member_index, decoration, argument);

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, SpvDecoration_, sbyte*, void>)(
                _slots[94] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[94] = nativeContext.LoadFunction(
                        "spvc_compiler_set_member_decoration_string",
                        "spirv-cross"
                    )
            )
        )(compiler, id, member_index, decoration, argument);

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        sbyte* argument
    ) =>
        DllImport.CompilerSetMemberDecorationString(
            compiler,
            id,
            member_index,
            decoration,
            argument
        );

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        Ref<sbyte> argument
    )
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ICross)this).CompilerSetMemberDecorationString(
                compiler,
                id,
                member_index,
                decoration,
                __dsl_argument
            );
        }
    }

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        Ref<sbyte> argument
    ) =>
        DllImport.CompilerSetMemberDecorationString(
            compiler,
            id,
            member_index,
            decoration,
            argument
        );

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetMemberName(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, sbyte*, void>)(
                _slots[95] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[95] = nativeContext.LoadFunction(
                        "spvc_compiler_set_member_name",
                        "spirv-cross"
                    )
            )
        )(compiler, id, member_index, argument);

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetMemberName(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        sbyte* argument
    ) => DllImport.CompilerSetMemberName(compiler, id, member_index, argument);

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetMemberName(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        Ref<sbyte> argument
    )
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ICross)this).CompilerSetMemberName(compiler, id, member_index, __dsl_argument);
        }
    }

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetMemberName(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        Ref<sbyte> argument
    ) => DllImport.CompilerSetMemberName(compiler, id, member_index, argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetName(CCompilerSHandle compiler, uint id, sbyte* argument) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, sbyte*, void>)(
                _slots[96] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[96] = nativeContext.LoadFunction(
                        "spvc_compiler_set_name",
                        "spirv-cross"
                    )
            )
        )(compiler, id, argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetName(CCompilerSHandle compiler, uint id, sbyte* argument) =>
        DllImport.CompilerSetName(compiler, id, argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetName(CCompilerSHandle compiler, uint id, Ref<sbyte> argument)
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ICross)this).CompilerSetName(compiler, id, __dsl_argument);
        }
    }

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetName(CCompilerSHandle compiler, uint id, Ref<sbyte> argument) =>
        DllImport.CompilerSetName(compiler, id, argument);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerTypeStructMemberArrayStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* stride
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CTypeSHandle, uint, uint*, CResult>)(
                _slots[97] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[97] = nativeContext.LoadFunction(
                        "spvc_compiler_type_struct_member_array_stride",
                        "spirv-cross"
                    )
            )
        )(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerTypeStructMemberArrayStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* stride
    ) => DllImport.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerTypeStructMemberArrayStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> stride
    )
    {
        fixed (uint* __dsl_stride = stride)
        {
            return (CResult)
                ((ICross)this).CompilerTypeStructMemberArrayStride(
                    compiler,
                    type,
                    index,
                    __dsl_stride
                );
        }
    }

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerTypeStructMemberArrayStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> stride
    ) => DllImport.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerTypeStructMemberMatrixStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* stride
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CTypeSHandle, uint, uint*, CResult>)(
                _slots[98] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[98] = nativeContext.LoadFunction(
                        "spvc_compiler_type_struct_member_matrix_stride",
                        "spirv-cross"
                    )
            )
        )(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerTypeStructMemberMatrixStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* stride
    ) => DllImport.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerTypeStructMemberMatrixStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> stride
    )
    {
        fixed (uint* __dsl_stride = stride)
        {
            return (CResult)
                ((ICross)this).CompilerTypeStructMemberMatrixStride(
                    compiler,
                    type,
                    index,
                    __dsl_stride
                );
        }
    }

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerTypeStructMemberMatrixStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> stride
    ) => DllImport.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerTypeStructMemberOffset(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* offset
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, CTypeSHandle, uint, uint*, CResult>)(
                _slots[99] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[99] = nativeContext.LoadFunction(
                        "spvc_compiler_type_struct_member_offset",
                        "spirv-cross"
                    )
            )
        )(compiler, type, index, offset);

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerTypeStructMemberOffset(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* offset
    ) => DllImport.CompilerTypeStructMemberOffset(compiler, type, index, offset);

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.CompilerTypeStructMemberOffset(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> offset
    )
    {
        fixed (uint* __dsl_offset = offset)
        {
            return (CResult)
                ((ICross)this).CompilerTypeStructMemberOffset(compiler, type, index, __dsl_offset);
        }
    }

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult CompilerTypeStructMemberOffset(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> offset
    ) => DllImport.CompilerTypeStructMemberOffset(compiler, type, index, offset);

    [NativeName("spvc_compiler_unset_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerUnsetDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, SpvDecoration_, void>)(
                _slots[100] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[100] = nativeContext.LoadFunction(
                        "spvc_compiler_unset_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, decoration);

    [NativeName("spvc_compiler_unset_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerUnsetDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    ) => DllImport.CompilerUnsetDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_unset_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerUnsetExecutionMode(CCompilerSHandle compiler, SpvExecutionMode_ mode) =>
        (
            (delegate* unmanaged<CCompilerSHandle, SpvExecutionMode_, void>)(
                _slots[101] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[101] = nativeContext.LoadFunction(
                        "spvc_compiler_unset_execution_mode",
                        "spirv-cross"
                    )
            )
        )(compiler, mode);

    [NativeName("spvc_compiler_unset_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerUnsetExecutionMode(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode
    ) => DllImport.CompilerUnsetExecutionMode(compiler, mode);

    [NativeName("spvc_compiler_unset_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerUnsetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, uint, SpvDecoration_, void>)(
                _slots[102] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[102] = nativeContext.LoadFunction(
                        "spvc_compiler_unset_member_decoration",
                        "spirv-cross"
                    )
            )
        )(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_unset_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerUnsetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    ) => DllImport.CompilerUnsetMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_update_active_builtins")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerUpdateActiveBuiltins(CCompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CCompilerSHandle, void>)(
                _slots[103] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[103] = nativeContext.LoadFunction(
                        "spvc_compiler_update_active_builtins",
                        "spirv-cross"
                    )
            )
        )(compiler);

    [NativeName("spvc_compiler_update_active_builtins")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerUpdateActiveBuiltins(CCompilerSHandle compiler) =>
        DllImport.CompilerUpdateActiveBuiltins(compiler);

    [NativeName("spvc_compiler_variable_is_depth_or_compare")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerVariableIsDepthOrCompare(CCompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CCompilerSHandle, uint, byte>)(
                _slots[104] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[104] = nativeContext.LoadFunction(
                        "spvc_compiler_variable_is_depth_or_compare",
                        "spirv-cross"
                    )
            )
        )(compiler, id);

    [NativeName("spvc_compiler_variable_is_depth_or_compare")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerVariableIsDepthOrCompare(CCompilerSHandle compiler, uint id) =>
        DllImport.CompilerVariableIsDepthOrCompare(compiler, id);

    [NativeName("spvc_constant_get_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float ICross.ConstantGetScalarFp16(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, float>)(
                _slots[105] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[105] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_fp16",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float ConstantGetScalarFp16(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float ICross.ConstantGetScalarFp32(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, float>)(
                _slots[106] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[106] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_fp32",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static float ConstantGetScalarFp32(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    double ICross.ConstantGetScalarFp64(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, double>)(
                _slots[107] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[107] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_fp64",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static double ConstantGetScalarFp64(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ICross.ConstantGetScalarI16(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, int>)(
                _slots[108] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[108] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_i16",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int ConstantGetScalarI16(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ICross.ConstantGetScalarI32(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, int>)(
                _slots[109] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[109] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_i32",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int ConstantGetScalarI32(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    long ICross.ConstantGetScalarI64(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, long>)(
                _slots[110] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[110] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_i64",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static long ConstantGetScalarI64(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ICross.ConstantGetScalarI8(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, int>)(
                _slots[111] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[111] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_i8",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int ConstantGetScalarI8(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI8(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.ConstantGetScalarU16(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, uint>)(
                _slots[112] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[112] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_u16",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint ConstantGetScalarU16(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.ConstantGetScalarU32(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, uint>)(
                _slots[113] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[113] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_u32",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint ConstantGetScalarU32(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ulong ICross.ConstantGetScalarU64(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, ulong>)(
                _slots[114] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[114] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_u64",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ulong ConstantGetScalarU64(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.ConstantGetScalarU8(CConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, uint>)(
                _slots[115] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[115] = nativeContext.LoadFunction(
                        "spvc_constant_get_scalar_u8",
                        "spirv-cross"
                    )
            )
        )(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint ConstantGetScalarU8(CConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU8(constant, column, row);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantGetSubconstants(
        CConstantSHandle constant,
        uint** constituents,
        nuint* count
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint**, nuint*, void>)(
                _slots[116] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[116] = nativeContext.LoadFunction(
                        "spvc_constant_get_subconstants",
                        "spirv-cross"
                    )
            )
        )(constant, constituents, count);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantGetSubconstants(
        CConstantSHandle constant,
        uint** constituents,
        nuint* count
    ) => DllImport.ConstantGetSubconstants(constant, constituents, count);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantGetSubconstants(
        CConstantSHandle constant,
        Ref2D<uint> constituents,
        Ref<nuint> count
    )
    {
        fixed (nuint* __dsl_count = count)
        fixed (uint** __dsl_constituents = constituents)
        {
            ((ICross)this).ConstantGetSubconstants(constant, __dsl_constituents, __dsl_count);
        }
    }

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantGetSubconstants(
        CConstantSHandle constant,
        Ref2D<uint> constituents,
        Ref<nuint> count
    ) => DllImport.ConstantGetSubconstants(constant, constituents, count);

    [NativeName("spvc_constant_get_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.ConstantGetType(CConstantSHandle constant) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint>)(
                _slots[117] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[117] = nativeContext.LoadFunction(
                        "spvc_constant_get_type",
                        "spirv-cross"
                    )
            )
        )(constant);

    [NativeName("spvc_constant_get_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint ConstantGetType(CConstantSHandle constant) =>
        DllImport.ConstantGetType(constant);

    [NativeName("spvc_constant_set_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarFp16(
        CConstantSHandle constant,
        uint column,
        uint row,
        ushort value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, ushort, void>)(
                _slots[118] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[118] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_fp16",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarFp16(
        CConstantSHandle constant,
        uint column,
        uint row,
        ushort value
    ) => DllImport.ConstantSetScalarFp16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarFp32(
        CConstantSHandle constant,
        uint column,
        uint row,
        float value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, float, void>)(
                _slots[119] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[119] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_fp32",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarFp32(
        CConstantSHandle constant,
        uint column,
        uint row,
        float value
    ) => DllImport.ConstantSetScalarFp32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarFp64(
        CConstantSHandle constant,
        uint column,
        uint row,
        double value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, double, void>)(
                _slots[120] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[120] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_fp64",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarFp64(
        CConstantSHandle constant,
        uint column,
        uint row,
        double value
    ) => DllImport.ConstantSetScalarFp64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarI16(
        CConstantSHandle constant,
        uint column,
        uint row,
        short value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, short, void>)(
                _slots[121] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[121] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_i16",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarI16(
        CConstantSHandle constant,
        uint column,
        uint row,
        short value
    ) => DllImport.ConstantSetScalarI16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarI32(CConstantSHandle constant, uint column, uint row, int value) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, int, void>)(
                _slots[122] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[122] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_i32",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarI32(
        CConstantSHandle constant,
        uint column,
        uint row,
        int value
    ) => DllImport.ConstantSetScalarI32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarI64(
        CConstantSHandle constant,
        uint column,
        uint row,
        long value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, long, void>)(
                _slots[123] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[123] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_i64",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarI64(
        CConstantSHandle constant,
        uint column,
        uint row,
        long value
    ) => DllImport.ConstantSetScalarI64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarI8(
        CConstantSHandle constant,
        uint column,
        uint row,
        sbyte value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, sbyte, void>)(
                _slots[124] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[124] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_i8",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarI8(
        CConstantSHandle constant,
        uint column,
        uint row,
        sbyte value
    ) => DllImport.ConstantSetScalarI8(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarU16(
        CConstantSHandle constant,
        uint column,
        uint row,
        ushort value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, ushort, void>)(
                _slots[125] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[125] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_u16",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarU16(
        CConstantSHandle constant,
        uint column,
        uint row,
        ushort value
    ) => DllImport.ConstantSetScalarU16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarU32(
        CConstantSHandle constant,
        uint column,
        uint row,
        uint value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, uint, void>)(
                _slots[126] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[126] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_u32",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarU32(
        CConstantSHandle constant,
        uint column,
        uint row,
        uint value
    ) => DllImport.ConstantSetScalarU32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarU64(
        CConstantSHandle constant,
        uint column,
        uint row,
        ulong value
    ) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, ulong, void>)(
                _slots[127] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[127] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_u64",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarU64(
        CConstantSHandle constant,
        uint column,
        uint row,
        ulong value
    ) => DllImport.ConstantSetScalarU64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarU8(CConstantSHandle constant, uint column, uint row, byte value) =>
        (
            (delegate* unmanaged<CConstantSHandle, uint, uint, byte, void>)(
                _slots[128] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[128] = nativeContext.LoadFunction(
                        "spvc_constant_set_scalar_u8",
                        "spirv-cross"
                    )
            )
        )(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantSetScalarU8(
        CConstantSHandle constant,
        uint column,
        uint row,
        byte value
    ) => DllImport.ConstantSetScalarU8(constant, column, row, value);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ContextCreate(CContextSHandle* context) =>
        (
            (delegate* unmanaged<CContextSHandle*, CResult>)(
                _slots[129] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[129] = nativeContext.LoadFunction("spvc_context_create", "spirv-cross")
            )
        )(context);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ContextCreate(CContextSHandle* context) =>
        DllImport.ContextCreate(context);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ContextCreate(Ref<CContextSHandle> context)
    {
        fixed (CContextSHandle* __dsl_context = context)
        {
            return (CResult)((ICross)this).ContextCreate(__dsl_context);
        }
    }

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ContextCreate(Ref<CContextSHandle> context) =>
        DllImport.ContextCreate(context);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ContextCreateCompiler(
        CContextSHandle context,
        CBackend backend,
        CParsedIrSHandle parsed_ir,
        CCaptureMode mode,
        CCompilerSHandle* compiler
    ) =>
        (
            (delegate* unmanaged<
                CContextSHandle,
                CBackend,
                CParsedIrSHandle,
                CCaptureMode,
                CCompilerSHandle*,
                CResult>)(
                _slots[130] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[130] = nativeContext.LoadFunction(
                        "spvc_context_create_compiler",
                        "spirv-cross"
                    )
            )
        )(context, backend, parsed_ir, mode, compiler);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ContextCreateCompiler(
        CContextSHandle context,
        CBackend backend,
        CParsedIrSHandle parsed_ir,
        CCaptureMode mode,
        CCompilerSHandle* compiler
    ) => DllImport.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ContextCreateCompiler(
        CContextSHandle context,
        CBackend backend,
        CParsedIrSHandle parsed_ir,
        CCaptureMode mode,
        Ref<CCompilerSHandle> compiler
    )
    {
        fixed (CCompilerSHandle* __dsl_compiler = compiler)
        {
            return (CResult)
                ((ICross)this).ContextCreateCompiler(
                    context,
                    backend,
                    parsed_ir,
                    mode,
                    __dsl_compiler
                );
        }
    }

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ContextCreateCompiler(
        CContextSHandle context,
        CBackend backend,
        CParsedIrSHandle parsed_ir,
        CCaptureMode mode,
        Ref<CCompilerSHandle> compiler
    ) => DllImport.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

    [NativeName("spvc_context_destroy")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ContextDestroy(CContextSHandle context) =>
        (
            (delegate* unmanaged<CContextSHandle, void>)(
                _slots[131] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[131] = nativeContext.LoadFunction(
                        "spvc_context_destroy",
                        "spirv-cross"
                    )
            )
        )(context);

    [NativeName("spvc_context_destroy")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ContextDestroy(CContextSHandle context) => DllImport.ContextDestroy(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.ContextGetLastErrorString(CContextSHandle context) =>
        (sbyte*)((ICross)this).ContextGetLastErrorStringRaw(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> ContextGetLastErrorString(CContextSHandle context) =>
        DllImport.ContextGetLastErrorString(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.ContextGetLastErrorStringRaw(CContextSHandle context) =>
        (
            (delegate* unmanaged<CContextSHandle, sbyte*>)(
                _slots[132] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[132] = nativeContext.LoadFunction(
                        "spvc_context_get_last_error_string",
                        "spirv-cross"
                    )
            )
        )(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* ContextGetLastErrorStringRaw(CContextSHandle context) =>
        DllImport.ContextGetLastErrorStringRaw(context);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ContextParseSpirv(
        CContextSHandle context,
        uint* spirv,
        nuint word_count,
        CParsedIrSHandle* parsed_ir
    ) =>
        (
            (delegate* unmanaged<CContextSHandle, uint*, nuint, CParsedIrSHandle*, CResult>)(
                _slots[133] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[133] = nativeContext.LoadFunction(
                        "spvc_context_parse_spirv",
                        "spirv-cross"
                    )
            )
        )(context, spirv, word_count, parsed_ir);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ContextParseSpirv(
        CContextSHandle context,
        uint* spirv,
        nuint word_count,
        CParsedIrSHandle* parsed_ir
    ) => DllImport.ContextParseSpirv(context, spirv, word_count, parsed_ir);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ContextParseSpirv(
        CContextSHandle context,
        Ref<uint> spirv,
        nuint word_count,
        Ref<CParsedIrSHandle> parsed_ir
    )
    {
        fixed (CParsedIrSHandle* __dsl_parsed_ir = parsed_ir)
        fixed (uint* __dsl_spirv = spirv)
        {
            return (CResult)
                ((ICross)this).ContextParseSpirv(context, __dsl_spirv, word_count, __dsl_parsed_ir);
        }
    }

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ContextParseSpirv(
        CContextSHandle context,
        Ref<uint> spirv,
        nuint word_count,
        Ref<CParsedIrSHandle> parsed_ir
    ) => DllImport.ContextParseSpirv(context, spirv, word_count, parsed_ir);

    [NativeName("spvc_context_release_allocations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ContextReleaseAllocations(CContextSHandle context) =>
        (
            (delegate* unmanaged<CContextSHandle, void>)(
                _slots[134] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[134] = nativeContext.LoadFunction(
                        "spvc_context_release_allocations",
                        "spirv-cross"
                    )
            )
        )(context);

    [NativeName("spvc_context_release_allocations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ContextReleaseAllocations(CContextSHandle context) =>
        DllImport.ContextReleaseAllocations(context);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ContextSetErrorCallback(
        CContextSHandle context,
        CErrorCallback cb,
        void* userdata
    ) =>
        (
            (delegate* unmanaged<CContextSHandle, CErrorCallback, void*, void>)(
                _slots[135] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[135] = nativeContext.LoadFunction(
                        "spvc_context_set_error_callback",
                        "spirv-cross"
                    )
            )
        )(context, cb, userdata);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ContextSetErrorCallback(
        CContextSHandle context,
        CErrorCallback cb,
        void* userdata
    ) => DllImport.ContextSetErrorCallback(context, cb, userdata);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ContextSetErrorCallback(CContextSHandle context, CErrorCallback cb, Ref userdata)
    {
        fixed (void* __dsl_userdata = userdata)
        {
            ((ICross)this).ContextSetErrorCallback(context, cb, __dsl_userdata);
        }
    }

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ContextSetErrorCallback(
        CContextSHandle context,
        CErrorCallback cb,
        Ref userdata
    ) => DllImport.ContextSetErrorCallback(context, cb, userdata);

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.GetCommitRevisionAndTimestamp() =>
        (sbyte*)((ICross)this).GetCommitRevisionAndTimestampRaw();

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> GetCommitRevisionAndTimestamp() =>
        DllImport.GetCommitRevisionAndTimestamp();

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.GetCommitRevisionAndTimestampRaw() =>
        (
            (delegate* unmanaged<sbyte*>)(
                _slots[136] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[136] = nativeContext.LoadFunction(
                        "spvc_get_commit_revision_and_timestamp",
                        "spirv-cross"
                    )
            )
        )();

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* GetCommitRevisionAndTimestampRaw() =>
        DllImport.GetCommitRevisionAndTimestampRaw();

    [NativeName("spvc_get_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.GetVersion(uint* major, uint* minor, uint* patch) =>
        (
            (delegate* unmanaged<uint*, uint*, uint*, void>)(
                _slots[137] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[137] = nativeContext.LoadFunction("spvc_get_version", "spirv-cross")
            )
        )(major, minor, patch);

    [NativeName("spvc_get_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetVersion(uint* major, uint* minor, uint* patch) =>
        DllImport.GetVersion(major, minor, patch);

    [NativeName("spvc_get_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.GetVersion(Ref<uint> major, Ref<uint> minor, Ref<uint> patch)
    {
        fixed (uint* __dsl_patch = patch)
        fixed (uint* __dsl_minor = minor)
        fixed (uint* __dsl_major = major)
        {
            ((ICross)this).GetVersion(__dsl_major, __dsl_minor, __dsl_patch);
        }
    }

    [NativeName("spvc_get_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetVersion(Ref<uint> major, Ref<uint> minor, Ref<uint> patch) =>
        DllImport.GetVersion(major, minor, patch);

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.HlslResourceBindingInit(CHlslResourceBinding* binding) =>
        (
            (delegate* unmanaged<CHlslResourceBinding*, void>)(
                _slots[138] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[138] = nativeContext.LoadFunction(
                        "spvc_hlsl_resource_binding_init",
                        "spirv-cross"
                    )
            )
        )(binding);

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void HlslResourceBindingInit(CHlslResourceBinding* binding) =>
        DllImport.HlslResourceBindingInit(binding);

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.HlslResourceBindingInit(Ref<CHlslResourceBinding> binding)
    {
        fixed (CHlslResourceBinding* __dsl_binding = binding)
        {
            ((ICross)this).HlslResourceBindingInit(__dsl_binding);
        }
    }

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void HlslResourceBindingInit(Ref<CHlslResourceBinding> binding) =>
        DllImport.HlslResourceBindingInit(binding);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslConstexprSamplerInit(CMslConstexprSampler* sampler) =>
        (
            (delegate* unmanaged<CMslConstexprSampler*, void>)(
                _slots[139] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[139] = nativeContext.LoadFunction(
                        "spvc_msl_constexpr_sampler_init",
                        "spirv-cross"
                    )
            )
        )(sampler);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslConstexprSamplerInit(CMslConstexprSampler* sampler) =>
        DllImport.MslConstexprSamplerInit(sampler);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslConstexprSamplerInit(Ref<CMslConstexprSampler> sampler)
    {
        fixed (CMslConstexprSampler* __dsl_sampler = sampler)
        {
            ((ICross)this).MslConstexprSamplerInit(__dsl_sampler);
        }
    }

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslConstexprSamplerInit(Ref<CMslConstexprSampler> sampler) =>
        DllImport.MslConstexprSamplerInit(sampler);

    [NativeName("spvc_msl_get_aux_buffer_struct_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_get_aux_buffer_struct_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.MslGetAuxBufferStructVersion() =>
        (
            (delegate* unmanaged<uint>)(
                _slots[140] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[140] = nativeContext.LoadFunction(
                        "spvc_msl_get_aux_buffer_struct_version",
                        "spirv-cross"
                    )
            )
        )();

    [NativeName("spvc_msl_get_aux_buffer_struct_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_get_aux_buffer_struct_version")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint MslGetAuxBufferStructVersion() => DllImport.MslGetAuxBufferStructVersion();

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslResourceBindingInit(CMslResourceBinding* binding) =>
        (
            (delegate* unmanaged<CMslResourceBinding*, void>)(
                _slots[141] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[141] = nativeContext.LoadFunction(
                        "spvc_msl_resource_binding_init",
                        "spirv-cross"
                    )
            )
        )(binding);

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslResourceBindingInit(CMslResourceBinding* binding) =>
        DllImport.MslResourceBindingInit(binding);

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslResourceBindingInit(Ref<CMslResourceBinding> binding)
    {
        fixed (CMslResourceBinding* __dsl_binding = binding)
        {
            ((ICross)this).MslResourceBindingInit(__dsl_binding);
        }
    }

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslResourceBindingInit(Ref<CMslResourceBinding> binding) =>
        DllImport.MslResourceBindingInit(binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslResourceBindingInit2(CMslResourceBinding2* binding) =>
        (
            (delegate* unmanaged<CMslResourceBinding2*, void>)(
                _slots[142] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[142] = nativeContext.LoadFunction(
                        "spvc_msl_resource_binding_init_2",
                        "spirv-cross"
                    )
            )
        )(binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslResourceBindingInit2(CMslResourceBinding2* binding) =>
        DllImport.MslResourceBindingInit2(binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslResourceBindingInit2(Ref<CMslResourceBinding2> binding)
    {
        fixed (CMslResourceBinding2* __dsl_binding = binding)
        {
            ((ICross)this).MslResourceBindingInit2(__dsl_binding);
        }
    }

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslResourceBindingInit2(Ref<CMslResourceBinding2> binding) =>
        DllImport.MslResourceBindingInit2(binding);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslSamplerYcbcrConversionInit(CMslSamplerYcbcrConversion* conv) =>
        (
            (delegate* unmanaged<CMslSamplerYcbcrConversion*, void>)(
                _slots[143] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[143] = nativeContext.LoadFunction(
                        "spvc_msl_sampler_ycbcr_conversion_init",
                        "spirv-cross"
                    )
            )
        )(conv);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslSamplerYcbcrConversionInit(CMslSamplerYcbcrConversion* conv) =>
        DllImport.MslSamplerYcbcrConversionInit(conv);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslSamplerYcbcrConversionInit(Ref<CMslSamplerYcbcrConversion> conv)
    {
        fixed (CMslSamplerYcbcrConversion* __dsl_conv = conv)
        {
            ((ICross)this).MslSamplerYcbcrConversionInit(__dsl_conv);
        }
    }

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslSamplerYcbcrConversionInit(Ref<CMslSamplerYcbcrConversion> conv) =>
        DllImport.MslSamplerYcbcrConversionInit(conv);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInputInit(CMslShaderInterfaceVar* input) =>
        (
            (delegate* unmanaged<CMslShaderInterfaceVar*, void>)(
                _slots[144] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[144] = nativeContext.LoadFunction(
                        "spvc_msl_shader_input_init",
                        "spirv-cross"
                    )
            )
        )(input);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInputInit(CMslShaderInterfaceVar* input) =>
        DllImport.MslShaderInputInit(input);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInputInit(Ref<CMslShaderInterfaceVar> input)
    {
        fixed (CMslShaderInterfaceVar* __dsl_input = input)
        {
            ((ICross)this).MslShaderInputInit(__dsl_input);
        }
    }

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInputInit(Ref<CMslShaderInterfaceVar> input) =>
        DllImport.MslShaderInputInit(input);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInterfaceVarInit(CMslShaderInterfaceVar* var) =>
        (
            (delegate* unmanaged<CMslShaderInterfaceVar*, void>)(
                _slots[145] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[145] = nativeContext.LoadFunction(
                        "spvc_msl_shader_interface_var_init",
                        "spirv-cross"
                    )
            )
        )(var);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInterfaceVarInit(CMslShaderInterfaceVar* var) =>
        DllImport.MslShaderInterfaceVarInit(var);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInterfaceVarInit(Ref<CMslShaderInterfaceVar> var)
    {
        fixed (CMslShaderInterfaceVar* __dsl_var = var)
        {
            ((ICross)this).MslShaderInterfaceVarInit(__dsl_var);
        }
    }

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInterfaceVarInit(Ref<CMslShaderInterfaceVar> var) =>
        DllImport.MslShaderInterfaceVarInit(var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInterfaceVarInit2(CMslShaderInterfaceVar2* var) =>
        (
            (delegate* unmanaged<CMslShaderInterfaceVar2*, void>)(
                _slots[146] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[146] = nativeContext.LoadFunction(
                        "spvc_msl_shader_interface_var_init_2",
                        "spirv-cross"
                    )
            )
        )(var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInterfaceVarInit2(CMslShaderInterfaceVar2* var) =>
        DllImport.MslShaderInterfaceVarInit2(var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInterfaceVarInit2(Ref<CMslShaderInterfaceVar2> var)
    {
        fixed (CMslShaderInterfaceVar2* __dsl_var = var)
        {
            ((ICross)this).MslShaderInterfaceVarInit2(__dsl_var);
        }
    }

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInterfaceVarInit2(Ref<CMslShaderInterfaceVar2> var) =>
        DllImport.MslShaderInterfaceVarInit2(var);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslVertexAttributeInit(CMslVertexAttribute* attr) =>
        (
            (delegate* unmanaged<CMslVertexAttribute*, void>)(
                _slots[147] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[147] = nativeContext.LoadFunction(
                        "spvc_msl_vertex_attribute_init",
                        "spirv-cross"
                    )
            )
        )(attr);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslVertexAttributeInit(CMslVertexAttribute* attr) =>
        DllImport.MslVertexAttributeInit(attr);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslVertexAttributeInit(Ref<CMslVertexAttribute> attr)
    {
        fixed (CMslVertexAttribute* __dsl_attr = attr)
        {
            ((ICross)this).MslVertexAttributeInit(__dsl_attr);
        }
    }

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslVertexAttributeInit(Ref<CMslVertexAttribute> attr) =>
        DllImport.MslVertexAttributeInit(attr);

    [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ResourcesGetBuiltinResourceListForType(
        CResourcesSHandle resources,
        CBuiltinResourceType type,
        CReflectedBuiltinResource** resource_list,
        nuint* resource_size
    ) =>
        (
            (delegate* unmanaged<
                CResourcesSHandle,
                CBuiltinResourceType,
                CReflectedBuiltinResource**,
                nuint*,
                CResult>)(
                _slots[148] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[148] = nativeContext.LoadFunction(
                        "spvc_resources_get_builtin_resource_list_for_type",
                        "spirv-cross"
                    )
            )
        )(resources, type, resource_list, resource_size);

    [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ResourcesGetBuiltinResourceListForType(
        CResourcesSHandle resources,
        CBuiltinResourceType type,
        CReflectedBuiltinResource** resource_list,
        nuint* resource_size
    ) =>
        DllImport.ResourcesGetBuiltinResourceListForType(
            resources,
            type,
            resource_list,
            resource_size
        );

    [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ResourcesGetBuiltinResourceListForType(
        CResourcesSHandle resources,
        CBuiltinResourceType type,
        Ref2D<CReflectedBuiltinResource> resource_list,
        Ref<nuint> resource_size
    )
    {
        fixed (nuint* __dsl_resource_size = resource_size)
        fixed (CReflectedBuiltinResource** __dsl_resource_list = resource_list)
        {
            return (CResult)
                ((ICross)this).ResourcesGetBuiltinResourceListForType(
                    resources,
                    type,
                    __dsl_resource_list,
                    __dsl_resource_size
                );
        }
    }

    [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ResourcesGetBuiltinResourceListForType(
        CResourcesSHandle resources,
        CBuiltinResourceType type,
        Ref2D<CReflectedBuiltinResource> resource_list,
        Ref<nuint> resource_size
    ) =>
        DllImport.ResourcesGetBuiltinResourceListForType(
            resources,
            type,
            resource_list,
            resource_size
        );

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ResourcesGetResourceListForType(
        CResourcesSHandle resources,
        CResourceType type,
        CReflectedResource** resource_list,
        nuint* resource_size
    ) =>
        (
            (delegate* unmanaged<
                CResourcesSHandle,
                CResourceType,
                CReflectedResource**,
                nuint*,
                CResult>)(
                _slots[149] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[149] = nativeContext.LoadFunction(
                        "spvc_resources_get_resource_list_for_type",
                        "spirv-cross"
                    )
            )
        )(resources, type, resource_list, resource_size);

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ResourcesGetResourceListForType(
        CResourcesSHandle resources,
        CResourceType type,
        CReflectedResource** resource_list,
        nuint* resource_size
    ) => DllImport.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CResult ICross.ResourcesGetResourceListForType(
        CResourcesSHandle resources,
        CResourceType type,
        Ref2D<CReflectedResource> resource_list,
        Ref<nuint> resource_size
    )
    {
        fixed (nuint* __dsl_resource_size = resource_size)
        fixed (CReflectedResource** __dsl_resource_list = resource_list)
        {
            return (CResult)
                ((ICross)this).ResourcesGetResourceListForType(
                    resources,
                    type,
                    __dsl_resource_list,
                    __dsl_resource_size
                );
        }
    }

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CResult ResourcesGetResourceListForType(
        CResourcesSHandle resources,
        CResourceType type,
        Ref2D<CReflectedResource> resource_list,
        Ref<nuint> resource_size
    ) => DllImport.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

    [NativeName("spvc_type_array_dimension_is_literal")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeArrayDimensionIsLiteral(CTypeSHandle type, uint dimension) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint, byte>)(
                _slots[150] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[150] = nativeContext.LoadFunction(
                        "spvc_type_array_dimension_is_literal",
                        "spirv-cross"
                    )
            )
        )(type, dimension);

    [NativeName("spvc_type_array_dimension_is_literal")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte TypeArrayDimensionIsLiteral(CTypeSHandle type, uint dimension) =>
        DllImport.TypeArrayDimensionIsLiteral(type, dimension);

    [NativeName("spvc_type_get_array_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetArrayDimension(CTypeSHandle type, uint dimension) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint, uint>)(
                _slots[151] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[151] = nativeContext.LoadFunction(
                        "spvc_type_get_array_dimension",
                        "spirv-cross"
                    )
            )
        )(type, dimension);

    [NativeName("spvc_type_get_array_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetArrayDimension(CTypeSHandle type, uint dimension) =>
        DllImport.TypeGetArrayDimension(type, dimension);

    [NativeName("spvc_type_get_base_type_id")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetBaseTypeId(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint>)(
                _slots[152] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[152] = nativeContext.LoadFunction(
                        "spvc_type_get_base_type_id",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_base_type_id")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetBaseTypeId(CTypeSHandle type) => DllImport.TypeGetBaseTypeId(type);

    [NativeName("spvc_type_get_basetype")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    CBasetype ICross.TypeGetBasetype(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, CBasetype>)(
                _slots[153] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[153] = nativeContext.LoadFunction(
                        "spvc_type_get_basetype",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_basetype")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static CBasetype TypeGetBasetype(CTypeSHandle type) => DllImport.TypeGetBasetype(type);

    [NativeName("spvc_type_get_bit_width")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetBitWidth(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint>)(
                _slots[154] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[154] = nativeContext.LoadFunction(
                        "spvc_type_get_bit_width",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_bit_width")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetBitWidth(CTypeSHandle type) => DllImport.TypeGetBitWidth(type);

    [NativeName("spvc_type_get_columns")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetColumns(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint>)(
                _slots[155] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[155] = nativeContext.LoadFunction(
                        "spvc_type_get_columns",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_columns")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetColumns(CTypeSHandle type) => DllImport.TypeGetColumns(type);

    [NativeName("spvc_type_get_image_access_qualifier")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    SpvAccessQualifier_ ICross.TypeGetImageAccessQualifier(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, SpvAccessQualifier_>)(
                _slots[156] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[156] = nativeContext.LoadFunction(
                        "spvc_type_get_image_access_qualifier",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_image_access_qualifier")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static SpvAccessQualifier_ TypeGetImageAccessQualifier(CTypeSHandle type) =>
        DllImport.TypeGetImageAccessQualifier(type);

    [NativeName("spvc_type_get_image_arrayed")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeGetImageArrayed(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, byte>)(
                _slots[157] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[157] = nativeContext.LoadFunction(
                        "spvc_type_get_image_arrayed",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_image_arrayed")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte TypeGetImageArrayed(CTypeSHandle type) =>
        DllImport.TypeGetImageArrayed(type);

    [NativeName("spvc_type_get_image_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    SpvDim_ ICross.TypeGetImageDimension(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, SpvDim_>)(
                _slots[158] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[158] = nativeContext.LoadFunction(
                        "spvc_type_get_image_dimension",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_image_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static SpvDim_ TypeGetImageDimension(CTypeSHandle type) =>
        DllImport.TypeGetImageDimension(type);

    [NativeName("spvc_type_get_image_is_depth")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeGetImageIsDepth(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, byte>)(
                _slots[159] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[159] = nativeContext.LoadFunction(
                        "spvc_type_get_image_is_depth",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_image_is_depth")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte TypeGetImageIsDepth(CTypeSHandle type) =>
        DllImport.TypeGetImageIsDepth(type);

    [NativeName("spvc_type_get_image_is_storage")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeGetImageIsStorage(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, byte>)(
                _slots[160] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[160] = nativeContext.LoadFunction(
                        "spvc_type_get_image_is_storage",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_image_is_storage")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte TypeGetImageIsStorage(CTypeSHandle type) =>
        DllImport.TypeGetImageIsStorage(type);

    [NativeName("spvc_type_get_image_multisampled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeGetImageMultisampled(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, byte>)(
                _slots[161] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[161] = nativeContext.LoadFunction(
                        "spvc_type_get_image_multisampled",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_image_multisampled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte TypeGetImageMultisampled(CTypeSHandle type) =>
        DllImport.TypeGetImageMultisampled(type);

    [NativeName("spvc_type_get_image_sampled_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetImageSampledType(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint>)(
                _slots[162] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[162] = nativeContext.LoadFunction(
                        "spvc_type_get_image_sampled_type",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_image_sampled_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetImageSampledType(CTypeSHandle type) =>
        DllImport.TypeGetImageSampledType(type);

    [NativeName("spvc_type_get_image_storage_format")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    SpvImageFormat_ ICross.TypeGetImageStorageFormat(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, SpvImageFormat_>)(
                _slots[163] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[163] = nativeContext.LoadFunction(
                        "spvc_type_get_image_storage_format",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_image_storage_format")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static SpvImageFormat_ TypeGetImageStorageFormat(CTypeSHandle type) =>
        DllImport.TypeGetImageStorageFormat(type);

    [NativeName("spvc_type_get_member_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetMemberType(CTypeSHandle type, uint index) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint, uint>)(
                _slots[164] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[164] = nativeContext.LoadFunction(
                        "spvc_type_get_member_type",
                        "spirv-cross"
                    )
            )
        )(type, index);

    [NativeName("spvc_type_get_member_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetMemberType(CTypeSHandle type, uint index) =>
        DllImport.TypeGetMemberType(type, index);

    [NativeName("spvc_type_get_num_array_dimensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetNumArrayDimensions(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint>)(
                _slots[165] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[165] = nativeContext.LoadFunction(
                        "spvc_type_get_num_array_dimensions",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_num_array_dimensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetNumArrayDimensions(CTypeSHandle type) =>
        DllImport.TypeGetNumArrayDimensions(type);

    [NativeName("spvc_type_get_num_member_types")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetNumMemberTypes(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint>)(
                _slots[166] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[166] = nativeContext.LoadFunction(
                        "spvc_type_get_num_member_types",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_num_member_types")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetNumMemberTypes(CTypeSHandle type) =>
        DllImport.TypeGetNumMemberTypes(type);

    [NativeName("spvc_type_get_storage_class")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    SpvStorageClass_ ICross.TypeGetStorageClass(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, SpvStorageClass_>)(
                _slots[167] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[167] = nativeContext.LoadFunction(
                        "spvc_type_get_storage_class",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_storage_class")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static SpvStorageClass_ TypeGetStorageClass(CTypeSHandle type) =>
        DllImport.TypeGetStorageClass(type);

    [NativeName("spvc_type_get_vector_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetVectorSize(CTypeSHandle type) =>
        (
            (delegate* unmanaged<CTypeSHandle, uint>)(
                _slots[168] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[168] = nativeContext.LoadFunction(
                        "spvc_type_get_vector_size",
                        "spirv-cross"
                    )
            )
        )(type);

    [NativeName("spvc_type_get_vector_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint TypeGetVectorSize(CTypeSHandle type) => DllImport.TypeGetVectorSize(type);
}
