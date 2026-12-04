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
        public static extern Result CompilerAddHeaderLine(CompilerSHandle compiler, sbyte* line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerAddHeaderLine(CompilerSHandle compiler, Ref<sbyte> line)
        {
            fixed (sbyte* __dsl_line = line)
            {
                return (Result)CompilerAddHeaderLine(compiler, __dsl_line);
            }
        }

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer"
        )]
        public static extern byte CompilerBufferGetHlslCounterBuffer(
            CompilerSHandle compiler,
            uint id,
            uint* counter_id
        );

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferGetHlslCounterBuffer(
            CompilerSHandle compiler,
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
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_build_combined_image_samplers"
        )]
        public static extern Result CompilerBuildCombinedImageSamplers(CompilerSHandle compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        public static extern Result CompilerBuildDummySamplerForCombinedImages(
            CompilerSHandle compiler,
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
        public static Result CompilerBuildDummySamplerForCombinedImages(
            CompilerSHandle compiler,
            Ref<uint> id
        )
        {
            fixed (uint* __dsl_id = id)
            {
                return (Result)CompilerBuildDummySamplerForCombinedImages(compiler, __dsl_id);
            }
        }

        [NativeName("spvc_compiler_compile")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_compiler_compile")]
        public static extern Result CompilerCompile(CompilerSHandle compiler, sbyte** source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCompile(CompilerSHandle compiler, Ref2D<sbyte> source)
        {
            fixed (sbyte** __dsl_source = source)
            {
                return (Result)CompilerCompile(compiler, __dsl_source);
            }
        }

        [NativeName("spvc_compiler_create_compiler_options")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_create_compiler_options"
        )]
        public static extern Result CompilerCreateCompilerOptions(
            CompilerSHandle compiler,
            CompilerOptionsSHandle* options
        );

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateCompilerOptions(
            CompilerSHandle compiler,
            Ref<CompilerOptionsSHandle> options
        )
        {
            fixed (CompilerOptionsSHandle* __dsl_options = options)
            {
                return (Result)CompilerCreateCompilerOptions(compiler, __dsl_options);
            }
        }

        [NativeName("spvc_compiler_create_shader_resources")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_create_shader_resources"
        )]
        public static extern Result CompilerCreateShaderResources(
            CompilerSHandle compiler,
            ResourcesSHandle* resources
        );

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateShaderResources(
            CompilerSHandle compiler,
            Ref<ResourcesSHandle> resources
        )
        {
            fixed (ResourcesSHandle* __dsl_resources = resources)
            {
                return (Result)CompilerCreateShaderResources(compiler, __dsl_resources);
            }
        }

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        public static extern Result CompilerCreateShaderResourcesForActiveVariables(
            CompilerSHandle compiler,
            ResourcesSHandle* resources,
            SetSHandle active
        );

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateShaderResourcesForActiveVariables(
            CompilerSHandle compiler,
            Ref<ResourcesSHandle> resources,
            SetSHandle active
        )
        {
            fixed (ResourcesSHandle* __dsl_resources = resources)
            {
                return (Result)CompilerCreateShaderResourcesForActiveVariables(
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
        public static extern Result CompilerFlattenBufferBlock(CompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_active_buffer_ranges"
        )]
        public static extern Result CompilerGetActiveBufferRanges(
            CompilerSHandle compiler,
            uint id,
            BufferRange** ranges,
            nuint* num_ranges
        );

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetActiveBufferRanges(
            CompilerSHandle compiler,
            uint id,
            Ref2D<BufferRange> ranges,
            Ref<nuint> num_ranges
        )
        {
            fixed (nuint* __dsl_num_ranges = num_ranges)
            fixed (BufferRange** __dsl_ranges = ranges)
            {
                return (Result)CompilerGetActiveBufferRanges(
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
        public static extern Result CompilerGetActiveInterfaceVariables(
            CompilerSHandle compiler,
            SetSHandle* set
        );

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetActiveInterfaceVariables(
            CompilerSHandle compiler,
            Ref<SetSHandle> set
        )
        {
            fixed (SetSHandle* __dsl_set = set)
            {
                return (Result)CompilerGetActiveInterfaceVariables(compiler, __dsl_set);
            }
        }

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        public static extern byte CompilerGetBinaryOffsetForDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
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
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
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
        public static extern Result CompilerGetBufferBlockDecorations(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration** decorations,
            nuint* num_decorations
        );

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetBufferBlockDecorations(
            CompilerSHandle compiler,
            uint id,
            Ref2D<Silk.NET.SPIRV.Decoration> decorations,
            Ref<nuint> num_decorations
        )
        {
            fixed (nuint* __dsl_num_decorations = num_decorations)
            fixed (Silk.NET.SPIRV.Decoration** __dsl_decorations = decorations)
            {
                return (Result)CompilerGetBufferBlockDecorations(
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
            CompilerSHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CompilerSHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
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
        public static extern Result CompilerGetCombinedImageSamplers(
            CompilerSHandle compiler,
            CombinedImageSampler** samplers,
            nuint* num_samplers
        );

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetCombinedImageSamplers(
            CompilerSHandle compiler,
            Ref2D<CombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        )
        {
            fixed (nuint* __dsl_num_samplers = num_samplers)
            fixed (CombinedImageSampler** __dsl_samplers = samplers)
            {
                return (Result)CompilerGetCombinedImageSamplers(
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
        public static extern ConstantSHandle CompilerGetConstantHandle(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_current_id_bound")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_current_id_bound"
        )]
        public static extern uint CompilerGetCurrentIdBound(CompilerSHandle compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_declared_capabilities"
        )]
        public static extern Result CompilerGetDeclaredCapabilities(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.Capability** capabilities,
            nuint* num_capabilities
        );

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredCapabilities(
            CompilerSHandle compiler,
            Ref2D<Silk.NET.SPIRV.Capability> capabilities,
            Ref<nuint> num_capabilities
        )
        {
            fixed (nuint* __dsl_num_capabilities = num_capabilities)
            fixed (Silk.NET.SPIRV.Capability** __dsl_capabilities = capabilities)
            {
                return (Result)CompilerGetDeclaredCapabilities(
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
        public static extern Result CompilerGetDeclaredExtensions(
            CompilerSHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        );

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredExtensions(
            CompilerSHandle compiler,
            Ref3D<sbyte> extensions,
            Ref<nuint> num_extensions
        )
        {
            fixed (nuint* __dsl_num_extensions = num_extensions)
            fixed (sbyte*** __dsl_extensions = extensions)
            {
                return (Result)CompilerGetDeclaredExtensions(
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
        public static extern Result CompilerGetDeclaredStructMemberSize(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public static Result CompilerGetDeclaredStructMemberSize(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (Result)CompilerGetDeclaredStructMemberSize(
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
        public static extern Result CompilerGetDeclaredStructSize(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            nuint* size
        );

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredStructSize(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (Result)CompilerGetDeclaredStructSize(compiler, struct_type, __dsl_size);
            }
        }

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        public static extern Result CompilerGetDeclaredStructSizeRuntimeArray(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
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
        public static Result CompilerGetDeclaredStructSizeRuntimeArray(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (Result)CompilerGetDeclaredStructSizeRuntimeArray(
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
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => (sbyte*)CompilerGetDecorationStringRaw(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_decoration_string"
        )]
        public static extern sbyte* CompilerGetDecorationStringRaw(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_entry_points"
        )]
        public static extern Result CompilerGetEntryPoints(
            CompilerSHandle compiler,
            EntryPoint** entry_points,
            nuint* num_entry_points
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetEntryPoints(
            CompilerSHandle compiler,
            Ref2D<EntryPoint> entry_points,
            Ref<nuint> num_entry_points
        )
        {
            fixed (nuint* __dsl_num_entry_points = num_entry_points)
            fixed (EntryPoint** __dsl_entry_points = entry_points)
            {
                return (Result)CompilerGetEntryPoints(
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
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
        )]
        public static extern uint CompilerGetExecutionModeArgumentByIndex(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
            uint index
        );

        [NativeName("spvc_compiler_get_execution_model")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_model"
        )]
        public static extern Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(
            CompilerSHandle compiler
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_modes"
        )]
        public static extern Result CompilerGetExecutionModes(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel** modes,
            nuint* num_modes
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetExecutionModes(
            CompilerSHandle compiler,
            Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
            Ref<nuint> num_modes
        )
        {
            fixed (nuint* __dsl_num_modes = num_modes)
            fixed (Silk.NET.SPIRV.ExecutionModel** __dsl_modes = modes)
            {
                return (Result)CompilerGetExecutionModes(compiler, __dsl_modes, __dsl_num_modes);
            }
        }

        [NativeName("spvc_compiler_get_member_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_member_decoration"
        )]
        public static extern uint CompilerGetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => (sbyte*)CompilerGetMemberDecorationStringRaw(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_member_decoration_string"
        )]
        public static extern sbyte* CompilerGetMemberDecorationStringRaw(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetMemberName(
            CompilerSHandle compiler,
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
            CompilerSHandle compiler,
            uint id,
            uint member_index
        );

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetName(CompilerSHandle compiler, uint id) =>
            (sbyte*)CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_compiler_get_name")]
        public static extern sbyte* CompilerGetNameRaw(CompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_num_required_extensions"
        )]
        public static extern nuint CompilerGetNumRequiredExtensions(CompilerSHandle compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
            CompilerSHandle compiler,
            uint id
        ) => (sbyte*)CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        public static extern sbyte* CompilerGetRemappedDeclaredBlockNameRaw(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRequiredExtension(
            CompilerSHandle compiler,
            nuint index
        ) => (sbyte*)CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_required_extension"
        )]
        public static extern sbyte* CompilerGetRequiredExtensionRaw(
            CompilerSHandle compiler,
            nuint index
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_specialization_constants"
        )]
        public static extern Result CompilerGetSpecializationConstants(
            CompilerSHandle compiler,
            SpecializationConstant** constants,
            nuint* num_constants
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetSpecializationConstants(
            CompilerSHandle compiler,
            Ref2D<SpecializationConstant> constants,
            Ref<nuint> num_constants
        )
        {
            fixed (nuint* __dsl_num_constants = num_constants)
            fixed (SpecializationConstant** __dsl_constants = constants)
            {
                return (Result)CompilerGetSpecializationConstants(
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
        public static extern TypeSHandle CompilerGetTypeHandle(CompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        public static extern uint CompilerGetWorkGroupSizeSpecializationConstants(
            CompilerSHandle compiler,
            SpecializationConstant* x,
            SpecializationConstant* y,
            SpecializationConstant* z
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
            CompilerSHandle compiler,
            Ref<SpecializationConstant> x,
            Ref<SpecializationConstant> y,
            Ref<SpecializationConstant> z
        )
        {
            fixed (SpecializationConstant* __dsl_z = z)
            fixed (SpecializationConstant* __dsl_y = y)
            fixed (SpecializationConstant* __dsl_x = x)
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
            CompilerSHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin,
            Silk.NET.SPIRV.StorageClass storage
        );

        [NativeName("spvc_compiler_has_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_has_decoration"
        )]
        public static extern byte CompilerHasDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_has_member_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_has_member_decoration"
        )]
        public static extern byte CompilerHasMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_add_resource_binding"
        )]
        public static extern Result CompilerHlslAddResourceBinding(
            CompilerSHandle compiler,
            HlslResourceBinding* binding
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslAddResourceBinding(
            CompilerSHandle compiler,
            Ref<HlslResourceBinding> binding
        )
        {
            fixed (HlslResourceBinding* __dsl_binding = binding)
            {
                return (Result)CompilerHlslAddResourceBinding(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        public static extern Result CompilerHlslAddVertexAttributeRemap(
            CompilerSHandle compiler,
            HlslVertexAttributeRemap* remap,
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
        public static Result CompilerHlslAddVertexAttributeRemap(
            CompilerSHandle compiler,
            Ref<HlslVertexAttributeRemap> remap,
            nuint remaps
        )
        {
            fixed (HlslVertexAttributeRemap* __dsl_remap = remap)
            {
                return (Result)CompilerHlslAddVertexAttributeRemap(compiler, __dsl_remap, remaps);
            }
        }

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_is_resource_used"
        )]
        public static extern byte CompilerHlslIsResourceUsed(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
            uint set,
            uint binding
        );

        [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin"
        )]
        public static extern uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerSHandle compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        public static extern Result CompilerHlslSetResourceBindingFlags(
            CompilerSHandle compiler,
            uint flags
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout"
        )]
        public static extern Result CompilerHlslSetRootConstantsLayout(
            CompilerSHandle compiler,
            HlslRootConstants* constant_info,
            nuint count
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslSetRootConstantsLayout(
            CompilerSHandle compiler,
            Ref<HlslRootConstants> constant_info,
            nuint count
        )
        {
            fixed (HlslRootConstants* __dsl_constant_info = constant_info)
            {
                return (Result)CompilerHlslSetRootConstantsLayout(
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
        public static extern Result CompilerInstallCompilerOptions(
            CompilerSHandle compiler,
            CompilerOptionsSHandle options
        );

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_mask_stage_output_by_builtin"
        )]
        public static extern Result CompilerMaskStageOutputByBuiltin(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin
        );

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_mask_stage_output_by_location"
        )]
        public static extern Result CompilerMaskStageOutputByLocation(
            CompilerSHandle compiler,
            uint location,
            uint component
        );

        [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set"
        )]
        public static extern Result CompilerMslAddDiscreteDescriptorSet(
            CompilerSHandle compiler,
            uint desc_set
        );

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_dynamic_buffer"
        )]
        public static extern Result CompilerMslAddDynamicBuffer(
            CompilerSHandle compiler,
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
        public static extern Result CompilerMslAddInlineUniformBlock(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_resource_binding"
        )]
        public static extern Result CompilerMslAddResourceBinding(
            CompilerSHandle compiler,
            MslResourceBinding* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding(
            CompilerSHandle compiler,
            Ref<MslResourceBinding> binding
        )
        {
            fixed (MslResourceBinding* __dsl_binding = binding)
            {
                return (Result)CompilerMslAddResourceBinding(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_resource_binding_2"
        )]
        public static extern Result CompilerMslAddResourceBinding2(
            CompilerSHandle compiler,
            MslResourceBinding2* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding2(
            CompilerSHandle compiler,
            Ref<MslResourceBinding2> binding
        )
        {
            fixed (MslResourceBinding2* __dsl_binding = binding)
            {
                return (Result)CompilerMslAddResourceBinding2(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_shader_input"
        )]
        public static extern Result CompilerMslAddShaderInput(
            CompilerSHandle compiler,
            MslShaderInterfaceVar* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar> input
        )
        {
            fixed (MslShaderInterfaceVar* __dsl_input = input)
            {
                return (Result)CompilerMslAddShaderInput(compiler, __dsl_input);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_shader_input_2"
        )]
        public static extern Result CompilerMslAddShaderInput2(
            CompilerSHandle compiler,
            MslShaderInterfaceVar2* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput2(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar2> input
        )
        {
            fixed (MslShaderInterfaceVar2* __dsl_input = input)
            {
                return (Result)CompilerMslAddShaderInput2(compiler, __dsl_input);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_shader_output"
        )]
        public static extern Result CompilerMslAddShaderOutput(
            CompilerSHandle compiler,
            MslShaderInterfaceVar* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar> output
        )
        {
            fixed (MslShaderInterfaceVar* __dsl_output = output)
            {
                return (Result)CompilerMslAddShaderOutput(compiler, __dsl_output);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_shader_output_2"
        )]
        public static extern Result CompilerMslAddShaderOutput2(
            CompilerSHandle compiler,
            MslShaderInterfaceVar2* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput2(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar2> output
        )
        {
            fixed (MslShaderInterfaceVar2* __dsl_output = output)
            {
                return (Result)CompilerMslAddShaderOutput2(compiler, __dsl_output);
            }
        }

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_vertex_attribute"
        )]
        public static extern Result CompilerMslAddVertexAttribute(
            CompilerSHandle compiler,
            MslVertexAttribute* attrs
        );

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddVertexAttribute(
            CompilerSHandle compiler,
            Ref<MslVertexAttribute> attrs
        )
        {
            fixed (MslVertexAttribute* __dsl_attrs = attrs)
            {
                return (Result)CompilerMslAddVertexAttribute(compiler, __dsl_attrs);
            }
        }

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding"
        )]
        public static extern uint CompilerMslGetAutomaticResourceBinding(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
        )]
        public static extern uint CompilerMslGetAutomaticResourceBindingSecondary(
            CompilerSHandle compiler,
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
        public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerSHandle compiler) =>
            (sbyte*)CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        public static extern sbyte* CompilerMslGetCombinedSamplerSuffixRaw(
            CompilerSHandle compiler
        );

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_rasterization_disabled"
        )]
        public static extern byte CompilerMslIsRasterizationDisabled(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_resource_used"
        )]
        public static extern byte CompilerMslIsResourceUsed(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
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
            CompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_shader_output_used"
        )]
        public static extern byte CompilerMslIsShaderOutputUsed(
            CompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used"
        )]
        public static extern byte CompilerMslIsVertexAttributeUsed(
            CompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_aux_buffer"
        )]
        public static extern byte CompilerMslNeedsAuxBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer"
        )]
        public static extern byte CompilerMslNeedsBufferSizeBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        public static extern byte CompilerMslNeedsInputThreadgroupMem(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_output_buffer"
        )]
        public static extern byte CompilerMslNeedsOutputBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer"
        )]
        public static extern byte CompilerMslNeedsPatchOutputBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer"
        )]
        public static extern byte CompilerMslNeedsSwizzleBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler"
        )]
        public static extern Result CompilerMslRemapConstexprSampler(
            CompilerSHandle compiler,
            uint id,
            MslConstexprSampler* sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSampler(
            CompilerSHandle compiler,
            uint id,
            Ref<MslConstexprSampler> sampler
        )
        {
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
            {
                return (Result)CompilerMslRemapConstexprSampler(compiler, id, __dsl_sampler);
            }
        }

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        public static extern Result CompilerMslRemapConstexprSamplerByBinding(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            MslConstexprSampler* sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSamplerByBinding(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<MslConstexprSampler> sampler
        )
        {
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
            {
                return (Result)CompilerMslRemapConstexprSamplerByBinding(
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
        public static extern Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            MslConstexprSampler* sampler,
            MslSamplerYcbcrConversion* conv
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<MslConstexprSampler> sampler,
            Ref<MslSamplerYcbcrConversion> conv
        )
        {
            fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
            {
                return (Result)CompilerMslRemapConstexprSamplerByBindingYcbcr(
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
        public static extern Result CompilerMslRemapConstexprSamplerYcbcr(
            CompilerSHandle compiler,
            uint id,
            MslConstexprSampler* sampler,
            MslSamplerYcbcrConversion* conv
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSamplerYcbcr(
            CompilerSHandle compiler,
            uint id,
            Ref<MslConstexprSampler> sampler,
            Ref<MslSamplerYcbcrConversion> conv
        )
        {
            fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
            {
                return (Result)CompilerMslRemapConstexprSamplerYcbcr(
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
        public static extern Result CompilerMslSetArgumentBufferDeviceAddressSpace(
            CompilerSHandle compiler,
            uint desc_set,
            byte device_address
        );

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        public static extern Result CompilerMslSetCombinedSamplerSuffix(
            CompilerSHandle compiler,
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
        public static Result CompilerMslSetCombinedSamplerSuffix(
            CompilerSHandle compiler,
            Ref<sbyte> suffix
        )
        {
            fixed (sbyte* __dsl_suffix = suffix)
            {
                return (Result)CompilerMslSetCombinedSamplerSuffix(compiler, __dsl_suffix);
            }
        }

        [NativeName("spvc_compiler_msl_set_fragment_output_components")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_set_fragment_output_components"
        )]
        public static extern Result CompilerMslSetFragmentOutputComponents(
            CompilerSHandle compiler,
            uint location,
            uint components
        );

        [NativeName("spvc_compiler_options_set_bool")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_options_set_bool"
        )]
        public static extern Result CompilerOptionsSetBool(
            CompilerOptionsSHandle options,
            CompilerOption option,
            byte value
        );

        [NativeName("spvc_compiler_options_set_uint")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_options_set_uint"
        )]
        public static extern Result CompilerOptionsSetUint(
            CompilerOptionsSHandle options,
            CompilerOption option,
            uint value
        );

        [NativeName("spvc_compiler_rename_entry_point")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_rename_entry_point"
        )]
        public static extern Result CompilerRenameEntryPoint(
            CompilerSHandle compiler,
            sbyte* old_name,
            sbyte* new_name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerRenameEntryPoint(
            CompilerSHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            Silk.NET.SPIRV.ExecutionMode model
        )
        {
            fixed (sbyte* __dsl_new_name = new_name)
            fixed (sbyte* __dsl_old_name = old_name)
            {
                return (Result)CompilerRenameEntryPoint(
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
        public static extern Result CompilerRequireExtension(CompilerSHandle compiler, sbyte* ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerRequireExtension(CompilerSHandle compiler, Ref<sbyte> ext)
        {
            fixed (sbyte* __dsl_ext = ext)
            {
                return (Result)CompilerRequireExtension(compiler, __dsl_ext);
            }
        }

        [NativeName("spvc_compiler_set_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_decoration"
        )]
        public static extern void CompilerSetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            uint argument
        );

        [NativeName("spvc_compiler_set_decoration_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_decoration_string"
        )]
        public static extern void CompilerSetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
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
        public static extern Result CompilerSetEnabledInterfaceVariables(
            CompilerSHandle compiler,
            SetSHandle set
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_entry_point"
        )]
        public static extern Result CompilerSetEntryPoint(
            CompilerSHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerSetEntryPoint(
            CompilerSHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
        )
        {
            fixed (sbyte* __dsl_name = name)
            {
                return (Result)CompilerSetEntryPoint(compiler, __dsl_name, model);
            }
        }

        [NativeName("spvc_compiler_set_execution_mode")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_execution_mode"
        )]
        public static extern void CompilerSetExecutionMode(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_execution_mode_with_arguments"
        )]
        public static extern void CompilerSetExecutionModeWithArguments(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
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
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
            uint argument
        );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_member_decoration_string"
        )]
        public static extern void CompilerSetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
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
            CompilerSHandle compiler,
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
            CompilerSHandle compiler,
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
            CompilerSHandle compiler,
            uint id,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetName(CompilerSHandle compiler, uint id, Ref<sbyte> argument)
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
        public static extern Result CompilerTypeStructMemberArrayStride(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public static Result CompilerTypeStructMemberArrayStride(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> stride
        )
        {
            fixed (uint* __dsl_stride = stride)
            {
                return (Result)CompilerTypeStructMemberArrayStride(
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
        public static extern Result CompilerTypeStructMemberMatrixStride(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public static Result CompilerTypeStructMemberMatrixStride(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> stride
        )
        {
            fixed (uint* __dsl_stride = stride)
            {
                return (Result)CompilerTypeStructMemberMatrixStride(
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
        public static extern Result CompilerTypeStructMemberOffset(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            uint* offset
        );

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerTypeStructMemberOffset(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> offset
        )
        {
            fixed (uint* __dsl_offset = offset)
            {
                return (Result)CompilerTypeStructMemberOffset(compiler, type, index, __dsl_offset);
            }
        }

        [NativeName("spvc_compiler_unset_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_unset_decoration"
        )]
        public static extern void CompilerUnsetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_unset_execution_mode")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_unset_execution_mode"
        )]
        public static extern void CompilerUnsetExecutionMode(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_unset_member_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_unset_member_decoration"
        )]
        public static extern void CompilerUnsetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_update_active_builtins")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_update_active_builtins"
        )]
        public static extern void CompilerUpdateActiveBuiltins(CompilerSHandle compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_variable_is_depth_or_compare"
        )]
        public static extern byte CompilerVariableIsDepthOrCompare(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_constant_get_scalar_fp16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_fp16"
        )]
        public static extern float ConstantGetScalarFp16(
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_i8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_get_scalar_i8")]
        public static extern int ConstantGetScalarI8(
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_u8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_get_scalar_u8")]
        public static extern uint ConstantGetScalarU8(
            ConstantSHandle constant,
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
            ConstantSHandle constant,
            uint** constituents,
            nuint* count
        );

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            ConstantSHandle constant,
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
        public static extern uint ConstantGetType(ConstantSHandle constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_fp16"
        )]
        public static extern void ConstantSetScalarFp16(
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
            uint column,
            uint row,
            long value
        );

        [NativeName("spvc_constant_set_scalar_i8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_set_scalar_i8")]
        public static extern void ConstantSetScalarI8(
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
            uint column,
            uint row,
            ulong value
        );

        [NativeName("spvc_constant_set_scalar_u8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_set_scalar_u8")]
        public static extern void ConstantSetScalarU8(
            ConstantSHandle constant,
            uint column,
            uint row,
            byte value
        );

        [NativeName("spvc_context_create")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_context_create")]
        public static extern Result ContextCreate(ContextSHandle* context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreate(Ref<ContextSHandle> context)
        {
            fixed (ContextSHandle* __dsl_context = context)
            {
                return (Result)ContextCreate(__dsl_context);
            }
        }

        [NativeName("spvc_context_create_compiler")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_create_compiler"
        )]
        public static extern Result ContextCreateCompiler(
            ContextSHandle context,
            Backend backend,
            ParsedIrSHandle parsed_ir,
            CaptureMode mode,
            CompilerSHandle* compiler
        );

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreateCompiler(
            ContextSHandle context,
            Backend backend,
            ParsedIrSHandle parsed_ir,
            CaptureMode mode,
            Ref<CompilerSHandle> compiler
        )
        {
            fixed (CompilerSHandle* __dsl_compiler = compiler)
            {
                return (Result)ContextCreateCompiler(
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
        public static extern void ContextDestroy(ContextSHandle context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ContextGetLastErrorString(ContextSHandle context) =>
            (sbyte*)ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_get_last_error_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_get_last_error_string"
        )]
        public static extern sbyte* ContextGetLastErrorStringRaw(ContextSHandle context);

        [NativeName("spvc_context_parse_spirv")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_context_parse_spirv")]
        public static extern Result ContextParseSpirv(
            ContextSHandle context,
            uint* spirv,
            nuint word_count,
            ParsedIrSHandle* parsed_ir
        );

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextParseSpirv(
            ContextSHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<ParsedIrSHandle> parsed_ir
        )
        {
            fixed (ParsedIrSHandle* __dsl_parsed_ir = parsed_ir)
            fixed (uint* __dsl_spirv = spirv)
            {
                return (Result)ContextParseSpirv(context, __dsl_spirv, word_count, __dsl_parsed_ir);
            }
        }

        [NativeName("spvc_context_release_allocations")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_release_allocations"
        )]
        public static extern void ContextReleaseAllocations(ContextSHandle context);

        [NativeName("spvc_context_set_error_callback")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_set_error_callback"
        )]
        public static extern void ContextSetErrorCallback(
            ContextSHandle context,
            ErrorCallback cb,
            void* userdata
        );

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            ContextSHandle context,
            ErrorCallback cb,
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
        public static extern void HlslResourceBindingInit(HlslResourceBinding* binding);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void HlslResourceBindingInit(Ref<HlslResourceBinding> binding)
        {
            fixed (HlslResourceBinding* __dsl_binding = binding)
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
        public static extern void MslConstexprSamplerInit(MslConstexprSampler* sampler);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslConstexprSamplerInit(Ref<MslConstexprSampler> sampler)
        {
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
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
        public static extern void MslResourceBindingInit(MslResourceBinding* binding);

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit(Ref<MslResourceBinding> binding)
        {
            fixed (MslResourceBinding* __dsl_binding = binding)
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
        public static extern void MslResourceBindingInit2(MslResourceBinding2* binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit2(Ref<MslResourceBinding2> binding)
        {
            fixed (MslResourceBinding2* __dsl_binding = binding)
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
        public static extern void MslSamplerYcbcrConversionInit(MslSamplerYcbcrConversion* conv);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslSamplerYcbcrConversionInit(Ref<MslSamplerYcbcrConversion> conv)
        {
            fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
            {
                MslSamplerYcbcrConversionInit(__dsl_conv);
            }
        }

        [NativeName("spvc_msl_shader_input_init")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_msl_shader_input_init")]
        public static extern void MslShaderInputInit(MslShaderInterfaceVar* input);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInputInit(Ref<MslShaderInterfaceVar> input)
        {
            fixed (MslShaderInterfaceVar* __dsl_input = input)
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
        public static extern void MslShaderInterfaceVarInit(MslShaderInterfaceVar* var);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit(Ref<MslShaderInterfaceVar> var)
        {
            fixed (MslShaderInterfaceVar* __dsl_var = var)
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
        public static extern void MslShaderInterfaceVarInit2(MslShaderInterfaceVar2* var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit2(Ref<MslShaderInterfaceVar2> var)
        {
            fixed (MslShaderInterfaceVar2* __dsl_var = var)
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
        public static extern void MslVertexAttributeInit(MslVertexAttribute* attr);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslVertexAttributeInit(Ref<MslVertexAttribute> attr)
        {
            fixed (MslVertexAttribute* __dsl_attr = attr)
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
        public static extern Result ResourcesGetBuiltinResourceListForType(
            ResourcesSHandle resources,
            BuiltinResourceType type,
            ReflectedBuiltinResource** resource_list,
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
        public static Result ResourcesGetBuiltinResourceListForType(
            ResourcesSHandle resources,
            BuiltinResourceType type,
            Ref2D<ReflectedBuiltinResource> resource_list,
            Ref<nuint> resource_size
        )
        {
            fixed (nuint* __dsl_resource_size = resource_size)
            fixed (ReflectedBuiltinResource** __dsl_resource_list = resource_list)
            {
                return (Result)ResourcesGetBuiltinResourceListForType(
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
        public static extern Result ResourcesGetResourceListForType(
            ResourcesSHandle resources,
            ResourceType type,
            ReflectedResource** resource_list,
            nuint* resource_size
        );

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ResourcesGetResourceListForType(
            ResourcesSHandle resources,
            ResourceType type,
            Ref2D<ReflectedResource> resource_list,
            Ref<nuint> resource_size
        )
        {
            fixed (nuint* __dsl_resource_size = resource_size)
            fixed (ReflectedResource** __dsl_resource_list = resource_list)
            {
                return (Result)ResourcesGetResourceListForType(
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
        public static extern byte TypeArrayDimensionIsLiteral(TypeSHandle type, uint dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_array_dimension"
        )]
        public static extern uint TypeGetArrayDimension(TypeSHandle type, uint dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_base_type_id")]
        public static extern uint TypeGetBaseTypeId(TypeSHandle type);

        [NativeName("spvc_type_get_basetype")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_basetype")]
        public static extern Basetype TypeGetBasetype(TypeSHandle type);

        [NativeName("spvc_type_get_bit_width")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_bit_width")]
        public static extern uint TypeGetBitWidth(TypeSHandle type);

        [NativeName("spvc_type_get_columns")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_columns")]
        public static extern uint TypeGetColumns(TypeSHandle type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_access_qualifier"
        )]
        public static extern Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(
            TypeSHandle type
        );

        [NativeName("spvc_type_get_image_arrayed")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_image_arrayed")]
        public static extern byte TypeGetImageArrayed(TypeSHandle type);

        [NativeName("spvc_type_get_image_dimension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_dimension"
        )]
        public static extern Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeSHandle type);

        [NativeName("spvc_type_get_image_is_depth")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_is_depth"
        )]
        public static extern byte TypeGetImageIsDepth(TypeSHandle type);

        [NativeName("spvc_type_get_image_is_storage")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_is_storage"
        )]
        public static extern byte TypeGetImageIsStorage(TypeSHandle type);

        [NativeName("spvc_type_get_image_multisampled")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_multisampled"
        )]
        public static extern byte TypeGetImageMultisampled(TypeSHandle type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_sampled_type"
        )]
        public static extern uint TypeGetImageSampledType(TypeSHandle type);

        [NativeName("spvc_type_get_image_storage_format")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_storage_format"
        )]
        public static extern Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeSHandle type);

        [NativeName("spvc_type_get_member_type")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_member_type")]
        public static extern uint TypeGetMemberType(TypeSHandle type, uint index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_num_array_dimensions"
        )]
        public static extern uint TypeGetNumArrayDimensions(TypeSHandle type);

        [NativeName("spvc_type_get_num_member_types")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_num_member_types"
        )]
        public static extern uint TypeGetNumMemberTypes(TypeSHandle type);

        [NativeName("spvc_type_get_storage_class")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_storage_class")]
        public static extern Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeSHandle type);

        [NativeName("spvc_type_get_vector_size")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_vector_size")]
        public static extern uint TypeGetVectorSize(TypeSHandle type);
    }

    public partial class StaticWrapper<T> : ICross
        where T : ICross.Static
    {
        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerAddHeaderLine(CompilerSHandle compiler, sbyte* line) =>
            T.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerAddHeaderLine(CompilerSHandle compiler, Ref<sbyte> line) =>
            T.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferGetHlslCounterBuffer(
            CompilerSHandle compiler,
            uint id,
            uint* counter_id
        ) => T.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferGetHlslCounterBuffer(
            CompilerSHandle compiler,
            uint id,
            Ref<uint> counter_id
        ) => T.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferIsHlslCounterBuffer(CompilerSHandle compiler, uint id) =>
            T.CompilerBufferIsHlslCounterBuffer(compiler, id);

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerBuildCombinedImageSamplers(CompilerSHandle compiler) =>
            T.CompilerBuildCombinedImageSamplers(compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerBuildDummySamplerForCombinedImages(
            CompilerSHandle compiler,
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
        public Result CompilerBuildDummySamplerForCombinedImages(
            CompilerSHandle compiler,
            Ref<uint> id
        ) => T.CompilerBuildDummySamplerForCombinedImages(compiler, id);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCompile(CompilerSHandle compiler, sbyte** source) =>
            T.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCompile(CompilerSHandle compiler, Ref2D<sbyte> source) =>
            T.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateCompilerOptions(
            CompilerSHandle compiler,
            CompilerOptionsSHandle* options
        ) => T.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateCompilerOptions(
            CompilerSHandle compiler,
            Ref<CompilerOptionsSHandle> options
        ) => T.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateShaderResources(
            CompilerSHandle compiler,
            ResourcesSHandle* resources
        ) => T.CompilerCreateShaderResources(compiler, resources);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateShaderResources(
            CompilerSHandle compiler,
            Ref<ResourcesSHandle> resources
        ) => T.CompilerCreateShaderResources(compiler, resources);

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateShaderResourcesForActiveVariables(
            CompilerSHandle compiler,
            ResourcesSHandle* resources,
            SetSHandle active
        ) => T.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateShaderResourcesForActiveVariables(
            CompilerSHandle compiler,
            Ref<ResourcesSHandle> resources,
            SetSHandle active
        ) => T.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

        [NativeName("spvc_compiler_flatten_buffer_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerFlattenBufferBlock(CompilerSHandle compiler, uint id) =>
            T.CompilerFlattenBufferBlock(compiler, id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetActiveBufferRanges(
            CompilerSHandle compiler,
            uint id,
            BufferRange** ranges,
            nuint* num_ranges
        ) => T.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetActiveBufferRanges(
            CompilerSHandle compiler,
            uint id,
            Ref2D<BufferRange> ranges,
            Ref<nuint> num_ranges
        ) => T.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetActiveInterfaceVariables(
            CompilerSHandle compiler,
            SetSHandle* set
        ) => T.CompilerGetActiveInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetActiveInterfaceVariables(
            CompilerSHandle compiler,
            Ref<SetSHandle> set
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
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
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
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            Ref<uint> word_offset
        ) => T.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetBufferBlockDecorations(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration** decorations,
            nuint* num_decorations
        ) => T.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetBufferBlockDecorations(
            CompilerSHandle compiler,
            uint id,
            Ref2D<Silk.NET.SPIRV.Decoration> decorations,
            Ref<nuint> num_decorations
        ) => T.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetCleansedEntryPointName(
            CompilerSHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CompilerSHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetCombinedImageSamplers(
            CompilerSHandle compiler,
            CombinedImageSampler** samplers,
            nuint* num_samplers
        ) => T.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetCombinedImageSamplers(
            CompilerSHandle compiler,
            Ref2D<CombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        ) => T.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_constant_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ConstantSHandle CompilerGetConstantHandle(CompilerSHandle compiler, uint id) =>
            T.CompilerGetConstantHandle(compiler, id);

        [NativeName("spvc_compiler_get_current_id_bound")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetCurrentIdBound(CompilerSHandle compiler) =>
            T.CompilerGetCurrentIdBound(compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredCapabilities(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.Capability** capabilities,
            nuint* num_capabilities
        ) => T.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredCapabilities(
            CompilerSHandle compiler,
            Ref2D<Silk.NET.SPIRV.Capability> capabilities,
            Ref<nuint> num_capabilities
        ) => T.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredExtensions(
            CompilerSHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        ) => T.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredExtensions(
            CompilerSHandle compiler,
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
        public Result CompilerGetDeclaredStructMemberSize(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public Result CompilerGetDeclaredStructMemberSize(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<nuint> size
        ) => T.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredStructSize(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            nuint* size
        ) => T.CompilerGetDeclaredStructSize(compiler, struct_type, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredStructSize(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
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
        public Result CompilerGetDeclaredStructSizeRuntimeArray(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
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
        public Result CompilerGetDeclaredStructSizeRuntimeArray(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        ) => T.CompilerGetDeclaredStructSizeRuntimeArray(compiler, struct_type, array_size, size);

        [NativeName("spvc_compiler_get_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetDecorationString(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetDecorationStringRaw(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetDecorationStringRaw(compiler, id, decoration);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetEntryPoints(
            CompilerSHandle compiler,
            EntryPoint** entry_points,
            nuint* num_entry_points
        ) => T.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetEntryPoints(
            CompilerSHandle compiler,
            Ref2D<EntryPoint> entry_points,
            Ref<nuint> num_entry_points
        ) => T.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_execution_mode_argument")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetExecutionModeArgument(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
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
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
            uint index
        ) => T.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

        [NativeName("spvc_compiler_get_execution_model")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(CompilerSHandle compiler) =>
            T.CompilerGetExecutionModel(compiler);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetExecutionModes(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel** modes,
            nuint* num_modes
        ) => T.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetExecutionModes(
            CompilerSHandle compiler,
            Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
            Ref<nuint> num_modes
        ) => T.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetMemberDecorationString(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetMemberDecorationStringRaw(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetMemberDecorationStringRaw(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetMemberName(
            CompilerSHandle compiler,
            uint id,
            uint member_index
        ) => T.CompilerGetMemberName(compiler, id, member_index);

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetMemberNameRaw(
            CompilerSHandle compiler,
            uint id,
            uint member_index
        ) => T.CompilerGetMemberNameRaw(compiler, id, member_index);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetName(CompilerSHandle compiler, uint id) =>
            T.CompilerGetName(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetNameRaw(CompilerSHandle compiler, uint id) =>
            T.CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public nuint CompilerGetNumRequiredExtensions(CompilerSHandle compiler) =>
            T.CompilerGetNumRequiredExtensions(compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(CompilerSHandle compiler, uint id) =>
            T.CompilerGetRemappedDeclaredBlockName(compiler, id);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetRemappedDeclaredBlockNameRaw(CompilerSHandle compiler, uint id) =>
            T.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetRequiredExtension(CompilerSHandle compiler, nuint index) =>
            T.CompilerGetRequiredExtension(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetRequiredExtensionRaw(CompilerSHandle compiler, nuint index) =>
            T.CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetSpecializationConstants(
            CompilerSHandle compiler,
            SpecializationConstant** constants,
            nuint* num_constants
        ) => T.CompilerGetSpecializationConstants(compiler, constants, num_constants);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetSpecializationConstants(
            CompilerSHandle compiler,
            Ref2D<SpecializationConstant> constants,
            Ref<nuint> num_constants
        ) => T.CompilerGetSpecializationConstants(compiler, constants, num_constants);

        [NativeName("spvc_compiler_get_type_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public TypeSHandle CompilerGetTypeHandle(CompilerSHandle compiler, uint id) =>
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
            CompilerSHandle compiler,
            SpecializationConstant* x,
            SpecializationConstant* y,
            SpecializationConstant* z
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
            CompilerSHandle compiler,
            Ref<SpecializationConstant> x,
            Ref<SpecializationConstant> y,
            Ref<SpecializationConstant> z
        ) => T.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

        [NativeName("spvc_compiler_has_active_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHasActiveBuiltin(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin,
            Silk.NET.SPIRV.StorageClass storage
        ) => T.CompilerHasActiveBuiltin(compiler, builtin, storage);

        [NativeName("spvc_compiler_has_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHasDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerHasDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_has_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHasMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerHasMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslAddResourceBinding(
            CompilerSHandle compiler,
            HlslResourceBinding* binding
        ) => T.CompilerHlslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslAddResourceBinding(
            CompilerSHandle compiler,
            Ref<HlslResourceBinding> binding
        ) => T.CompilerHlslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslAddVertexAttributeRemap(
            CompilerSHandle compiler,
            HlslVertexAttributeRemap* remap,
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
        public Result CompilerHlslAddVertexAttributeRemap(
            CompilerSHandle compiler,
            Ref<HlslVertexAttributeRemap> remap,
            nuint remaps
        ) => T.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHlslIsResourceUsed(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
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
        public uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerSHandle compiler) =>
            T.CompilerHlslRemapNumWorkgroupsBuiltin(compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslSetResourceBindingFlags(CompilerSHandle compiler, uint flags) =>
            T.CompilerHlslSetResourceBindingFlags(compiler, flags);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslSetRootConstantsLayout(
            CompilerSHandle compiler,
            HlslRootConstants* constant_info,
            nuint count
        ) => T.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslSetRootConstantsLayout(
            CompilerSHandle compiler,
            Ref<HlslRootConstants> constant_info,
            nuint count
        ) => T.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_install_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerInstallCompilerOptions(
            CompilerSHandle compiler,
            CompilerOptionsSHandle options
        ) => T.CompilerInstallCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMaskStageOutputByBuiltin(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin
        ) => T.CompilerMaskStageOutputByBuiltin(compiler, builtin);

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMaskStageOutputByLocation(
            CompilerSHandle compiler,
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
        public Result CompilerMslAddDiscreteDescriptorSet(
            CompilerSHandle compiler,
            uint desc_set
        ) => T.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddDynamicBuffer(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            uint index
        ) => T.CompilerMslAddDynamicBuffer(compiler, desc_set, binding, index);

        [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddInlineUniformBlock(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding
        ) => T.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddResourceBinding(
            CompilerSHandle compiler,
            MslResourceBinding* binding
        ) => T.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddResourceBinding(
            CompilerSHandle compiler,
            Ref<MslResourceBinding> binding
        ) => T.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddResourceBinding2(
            CompilerSHandle compiler,
            MslResourceBinding2* binding
        ) => T.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddResourceBinding2(
            CompilerSHandle compiler,
            Ref<MslResourceBinding2> binding
        ) => T.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderInput(
            CompilerSHandle compiler,
            MslShaderInterfaceVar* input
        ) => T.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderInput(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar> input
        ) => T.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderInput2(
            CompilerSHandle compiler,
            MslShaderInterfaceVar2* input
        ) => T.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderInput2(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar2> input
        ) => T.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderOutput(
            CompilerSHandle compiler,
            MslShaderInterfaceVar* output
        ) => T.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderOutput(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar> output
        ) => T.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderOutput2(
            CompilerSHandle compiler,
            MslShaderInterfaceVar2* output
        ) => T.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderOutput2(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar2> output
        ) => T.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddVertexAttribute(
            CompilerSHandle compiler,
            MslVertexAttribute* attrs
        ) => T.CompilerMslAddVertexAttribute(compiler, attrs);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddVertexAttribute(
            CompilerSHandle compiler,
            Ref<MslVertexAttribute> attrs
        ) => T.CompilerMslAddVertexAttribute(compiler, attrs);

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerMslGetAutomaticResourceBinding(CompilerSHandle compiler, uint id) =>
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
            CompilerSHandle compiler,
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
        public Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerSHandle compiler) =>
            T.CompilerMslGetCombinedSamplerSuffix(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerSHandle compiler) =>
            T.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsRasterizationDisabled(CompilerSHandle compiler) =>
            T.CompilerMslIsRasterizationDisabled(compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsResourceUsed(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
            uint set,
            uint binding
        ) => T.CompilerMslIsResourceUsed(compiler, model, set, binding);

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsShaderInputUsed(CompilerSHandle compiler, uint location) =>
            T.CompilerMslIsShaderInputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsShaderOutputUsed(CompilerSHandle compiler, uint location) =>
            T.CompilerMslIsShaderOutputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsVertexAttributeUsed(CompilerSHandle compiler, uint location) =>
            T.CompilerMslIsVertexAttributeUsed(compiler, location);

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsAuxBuffer(CompilerSHandle compiler) =>
            T.CompilerMslNeedsAuxBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsBufferSizeBuffer(CompilerSHandle compiler) =>
            T.CompilerMslNeedsBufferSizeBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsInputThreadgroupMem(CompilerSHandle compiler) =>
            T.CompilerMslNeedsInputThreadgroupMem(compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsOutputBuffer(CompilerSHandle compiler) =>
            T.CompilerMslNeedsOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsPatchOutputBuffer(CompilerSHandle compiler) =>
            T.CompilerMslNeedsPatchOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsSwizzleBuffer(CompilerSHandle compiler) =>
            T.CompilerMslNeedsSwizzleBuffer(compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslRemapConstexprSampler(
            CompilerSHandle compiler,
            uint id,
            MslConstexprSampler* sampler
        ) => T.CompilerMslRemapConstexprSampler(compiler, id, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslRemapConstexprSampler(
            CompilerSHandle compiler,
            uint id,
            Ref<MslConstexprSampler> sampler
        ) => T.CompilerMslRemapConstexprSampler(compiler, id, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslRemapConstexprSamplerByBinding(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            MslConstexprSampler* sampler
        ) => T.CompilerMslRemapConstexprSamplerByBinding(compiler, desc_set, binding, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslRemapConstexprSamplerByBinding(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<MslConstexprSampler> sampler
        ) => T.CompilerMslRemapConstexprSamplerByBinding(compiler, desc_set, binding, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            MslConstexprSampler* sampler,
            MslSamplerYcbcrConversion* conv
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
        public Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<MslConstexprSampler> sampler,
            Ref<MslSamplerYcbcrConversion> conv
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
        public Result CompilerMslRemapConstexprSamplerYcbcr(
            CompilerSHandle compiler,
            uint id,
            MslConstexprSampler* sampler,
            MslSamplerYcbcrConversion* conv
        ) => T.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslRemapConstexprSamplerYcbcr(
            CompilerSHandle compiler,
            uint id,
            Ref<MslConstexprSampler> sampler,
            Ref<MslSamplerYcbcrConversion> conv
        ) => T.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

        [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslSetArgumentBufferDeviceAddressSpace(
            CompilerSHandle compiler,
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
        public Result CompilerMslSetCombinedSamplerSuffix(
            CompilerSHandle compiler,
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
        public Result CompilerMslSetCombinedSamplerSuffix(
            CompilerSHandle compiler,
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
        public Result CompilerMslSetFragmentOutputComponents(
            CompilerSHandle compiler,
            uint location,
            uint components
        ) => T.CompilerMslSetFragmentOutputComponents(compiler, location, components);

        [NativeName("spvc_compiler_options_set_bool")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerOptionsSetBool(
            CompilerOptionsSHandle options,
            CompilerOption option,
            byte value
        ) => T.CompilerOptionsSetBool(options, option, value);

        [NativeName("spvc_compiler_options_set_uint")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerOptionsSetUint(
            CompilerOptionsSHandle options,
            CompilerOption option,
            uint value
        ) => T.CompilerOptionsSetUint(options, option, value);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerRenameEntryPoint(
            CompilerSHandle compiler,
            sbyte* old_name,
            sbyte* new_name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerRenameEntryPoint(
            CompilerSHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerRequireExtension(CompilerSHandle compiler, sbyte* ext) =>
            T.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerRequireExtension(CompilerSHandle compiler, Ref<sbyte> ext) =>
            T.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_set_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            uint argument
        ) => T.CompilerSetDecoration(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            sbyte* argument
        ) => T.CompilerSetDecorationString(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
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
        public Result CompilerSetEnabledInterfaceVariables(
            CompilerSHandle compiler,
            SetSHandle set
        ) => T.CompilerSetEnabledInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerSetEntryPoint(
            CompilerSHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerSetEntryPoint(
            CompilerSHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetExecutionMode(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        ) => T.CompilerSetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_execution_mode_with_arguments"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetExecutionModeWithArguments(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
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
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
            uint argument
        ) => T.CompilerSetMemberDecoration(compiler, id, member_index, decoration, argument);

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
            sbyte* argument
        ) => T.CompilerSetMemberDecorationString(compiler, id, member_index, decoration, argument);

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
            Ref<sbyte> argument
        ) => T.CompilerSetMemberDecorationString(compiler, id, member_index, decoration, argument);

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetMemberName(
            CompilerSHandle compiler,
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
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Ref<sbyte> argument
        ) => T.CompilerSetMemberName(compiler, id, member_index, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetName(CompilerSHandle compiler, uint id, sbyte* argument) =>
            T.CompilerSetName(compiler, id, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetName(CompilerSHandle compiler, uint id, Ref<sbyte> argument) =>
            T.CompilerSetName(compiler, id, argument);

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerTypeStructMemberArrayStride(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public Result CompilerTypeStructMemberArrayStride(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public Result CompilerTypeStructMemberMatrixStride(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public Result CompilerTypeStructMemberMatrixStride(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> stride
        ) => T.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerTypeStructMemberOffset(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            uint* offset
        ) => T.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerTypeStructMemberOffset(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> offset
        ) => T.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_unset_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerUnsetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_unset_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetExecutionMode(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        ) => T.CompilerUnsetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_unset_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerUnsetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_update_active_builtins")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUpdateActiveBuiltins(CompilerSHandle compiler) =>
            T.CompilerUpdateActiveBuiltins(compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerVariableIsDepthOrCompare(CompilerSHandle compiler, uint id) =>
            T.CompilerVariableIsDepthOrCompare(compiler, id);

        [NativeName("spvc_constant_get_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float ConstantGetScalarFp16(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float ConstantGetScalarFp32(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public double ConstantGetScalarFp64(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI16(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI32(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public long ConstantGetScalarI64(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI8(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI8(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU16(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU32(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ulong ConstantGetScalarU64(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU8(ConstantSHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU8(constant, column, row);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantGetSubconstants(
            ConstantSHandle constant,
            uint** constituents,
            nuint* count
        ) => T.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantGetSubconstants(
            ConstantSHandle constant,
            Ref2D<uint> constituents,
            Ref<nuint> count
        ) => T.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetType(ConstantSHandle constant) => T.ConstantGetType(constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarFp16(
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
            uint column,
            uint row,
            byte value
        ) => T.ConstantSetScalarU8(constant, column, row, value);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextCreate(ContextSHandle* context) => T.ContextCreate(context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextCreate(Ref<ContextSHandle> context) => T.ContextCreate(context);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextCreateCompiler(
            ContextSHandle context,
            Backend backend,
            ParsedIrSHandle parsed_ir,
            CaptureMode mode,
            CompilerSHandle* compiler
        ) => T.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextCreateCompiler(
            ContextSHandle context,
            Backend backend,
            ParsedIrSHandle parsed_ir,
            CaptureMode mode,
            Ref<CompilerSHandle> compiler
        ) => T.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_destroy")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextDestroy(ContextSHandle context) => T.ContextDestroy(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> ContextGetLastErrorString(ContextSHandle context) =>
            T.ContextGetLastErrorString(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* ContextGetLastErrorStringRaw(ContextSHandle context) =>
            T.ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextParseSpirv(
            ContextSHandle context,
            uint* spirv,
            nuint word_count,
            ParsedIrSHandle* parsed_ir
        ) => T.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextParseSpirv(
            ContextSHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<ParsedIrSHandle> parsed_ir
        ) => T.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_release_allocations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextReleaseAllocations(ContextSHandle context) =>
            T.ContextReleaseAllocations(context);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextSetErrorCallback(
            ContextSHandle context,
            ErrorCallback cb,
            void* userdata
        ) => T.ContextSetErrorCallback(context, cb, userdata);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextSetErrorCallback(
            ContextSHandle context,
            ErrorCallback cb,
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
        public void HlslResourceBindingInit(HlslResourceBinding* binding) =>
            T.HlslResourceBindingInit(binding);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void HlslResourceBindingInit(Ref<HlslResourceBinding> binding) =>
            T.HlslResourceBindingInit(binding);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslConstexprSamplerInit(MslConstexprSampler* sampler) =>
            T.MslConstexprSamplerInit(sampler);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslConstexprSamplerInit(Ref<MslConstexprSampler> sampler) =>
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
        public void MslResourceBindingInit(MslResourceBinding* binding) =>
            T.MslResourceBindingInit(binding);

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslResourceBindingInit(Ref<MslResourceBinding> binding) =>
            T.MslResourceBindingInit(binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslResourceBindingInit2(MslResourceBinding2* binding) =>
            T.MslResourceBindingInit2(binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslResourceBindingInit2(Ref<MslResourceBinding2> binding) =>
            T.MslResourceBindingInit2(binding);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslSamplerYcbcrConversionInit(MslSamplerYcbcrConversion* conv) =>
            T.MslSamplerYcbcrConversionInit(conv);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslSamplerYcbcrConversionInit(Ref<MslSamplerYcbcrConversion> conv) =>
            T.MslSamplerYcbcrConversionInit(conv);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInputInit(MslShaderInterfaceVar* input) => T.MslShaderInputInit(input);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInputInit(Ref<MslShaderInterfaceVar> input) =>
            T.MslShaderInputInit(input);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInterfaceVarInit(MslShaderInterfaceVar* var) =>
            T.MslShaderInterfaceVarInit(var);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInterfaceVarInit(Ref<MslShaderInterfaceVar> var) =>
            T.MslShaderInterfaceVarInit(var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInterfaceVarInit2(MslShaderInterfaceVar2* var) =>
            T.MslShaderInterfaceVarInit2(var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslShaderInterfaceVarInit2(Ref<MslShaderInterfaceVar2> var) =>
            T.MslShaderInterfaceVarInit2(var);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslVertexAttributeInit(MslVertexAttribute* attr) =>
            T.MslVertexAttributeInit(attr);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void MslVertexAttributeInit(Ref<MslVertexAttribute> attr) =>
            T.MslVertexAttributeInit(attr);

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ResourcesGetBuiltinResourceListForType(
            ResourcesSHandle resources,
            BuiltinResourceType type,
            ReflectedBuiltinResource** resource_list,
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
        public Result ResourcesGetBuiltinResourceListForType(
            ResourcesSHandle resources,
            BuiltinResourceType type,
            Ref2D<ReflectedBuiltinResource> resource_list,
            Ref<nuint> resource_size
        ) =>
            T.ResourcesGetBuiltinResourceListForType(resources, type, resource_list, resource_size);

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ResourcesGetResourceListForType(
            ResourcesSHandle resources,
            ResourceType type,
            ReflectedResource** resource_list,
            nuint* resource_size
        ) => T.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ResourcesGetResourceListForType(
            ResourcesSHandle resources,
            ResourceType type,
            Ref2D<ReflectedResource> resource_list,
            Ref<nuint> resource_size
        ) => T.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

        [NativeName("spvc_type_array_dimension_is_literal")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeArrayDimensionIsLiteral(TypeSHandle type, uint dimension) =>
            T.TypeArrayDimensionIsLiteral(type, dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetArrayDimension(TypeSHandle type, uint dimension) =>
            T.TypeGetArrayDimension(type, dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetBaseTypeId(TypeSHandle type) => T.TypeGetBaseTypeId(type);

        [NativeName("spvc_type_get_basetype")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Basetype TypeGetBasetype(TypeSHandle type) => T.TypeGetBasetype(type);

        [NativeName("spvc_type_get_bit_width")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetBitWidth(TypeSHandle type) => T.TypeGetBitWidth(type);

        [NativeName("spvc_type_get_columns")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetColumns(TypeSHandle type) => T.TypeGetColumns(type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(TypeSHandle type) =>
            T.TypeGetImageAccessQualifier(type);

        [NativeName("spvc_type_get_image_arrayed")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageArrayed(TypeSHandle type) => T.TypeGetImageArrayed(type);

        [NativeName("spvc_type_get_image_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeSHandle type) =>
            T.TypeGetImageDimension(type);

        [NativeName("spvc_type_get_image_is_depth")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageIsDepth(TypeSHandle type) => T.TypeGetImageIsDepth(type);

        [NativeName("spvc_type_get_image_is_storage")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageIsStorage(TypeSHandle type) => T.TypeGetImageIsStorage(type);

        [NativeName("spvc_type_get_image_multisampled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageMultisampled(TypeSHandle type) => T.TypeGetImageMultisampled(type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetImageSampledType(TypeSHandle type) => T.TypeGetImageSampledType(type);

        [NativeName("spvc_type_get_image_storage_format")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeSHandle type) =>
            T.TypeGetImageStorageFormat(type);

        [NativeName("spvc_type_get_member_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetMemberType(TypeSHandle type, uint index) =>
            T.TypeGetMemberType(type, index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetNumArrayDimensions(TypeSHandle type) =>
            T.TypeGetNumArrayDimensions(type);

        [NativeName("spvc_type_get_num_member_types")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetNumMemberTypes(TypeSHandle type) => T.TypeGetNumMemberTypes(type);

        [NativeName("spvc_type_get_storage_class")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeSHandle type) =>
            T.TypeGetStorageClass(type);

        [NativeName("spvc_type_get_vector_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetVectorSize(TypeSHandle type) => T.TypeGetVectorSize(type);
    }

    public partial class ThisThread
    {
        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerAddHeaderLine(CompilerSHandle compiler, sbyte* line) =>
            Underlying.Value!.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerAddHeaderLine(CompilerSHandle compiler, Ref<sbyte> line)
        {
            fixed (sbyte* __dsl_line = line)
            {
                return (Result)CompilerAddHeaderLine(compiler, __dsl_line);
            }
        }

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferGetHlslCounterBuffer(
            CompilerSHandle compiler,
            uint id,
            uint* counter_id
        ) => Underlying.Value!.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferGetHlslCounterBuffer(
            CompilerSHandle compiler,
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
        public static byte CompilerBufferIsHlslCounterBuffer(CompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerBufferIsHlslCounterBuffer(compiler, id);

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerBuildCombinedImageSamplers(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerBuildCombinedImageSamplers(compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerBuildDummySamplerForCombinedImages(
            CompilerSHandle compiler,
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
        public static Result CompilerBuildDummySamplerForCombinedImages(
            CompilerSHandle compiler,
            Ref<uint> id
        )
        {
            fixed (uint* __dsl_id = id)
            {
                return (Result)CompilerBuildDummySamplerForCombinedImages(compiler, __dsl_id);
            }
        }

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCompile(CompilerSHandle compiler, sbyte** source) =>
            Underlying.Value!.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCompile(CompilerSHandle compiler, Ref2D<sbyte> source)
        {
            fixed (sbyte** __dsl_source = source)
            {
                return (Result)CompilerCompile(compiler, __dsl_source);
            }
        }

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateCompilerOptions(
            CompilerSHandle compiler,
            CompilerOptionsSHandle* options
        ) => Underlying.Value!.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateCompilerOptions(
            CompilerSHandle compiler,
            Ref<CompilerOptionsSHandle> options
        )
        {
            fixed (CompilerOptionsSHandle* __dsl_options = options)
            {
                return (Result)CompilerCreateCompilerOptions(compiler, __dsl_options);
            }
        }

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateShaderResources(
            CompilerSHandle compiler,
            ResourcesSHandle* resources
        ) => Underlying.Value!.CompilerCreateShaderResources(compiler, resources);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateShaderResources(
            CompilerSHandle compiler,
            Ref<ResourcesSHandle> resources
        )
        {
            fixed (ResourcesSHandle* __dsl_resources = resources)
            {
                return (Result)CompilerCreateShaderResources(compiler, __dsl_resources);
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
        public static Result CompilerCreateShaderResourcesForActiveVariables(
            CompilerSHandle compiler,
            ResourcesSHandle* resources,
            SetSHandle active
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
        public static Result CompilerCreateShaderResourcesForActiveVariables(
            CompilerSHandle compiler,
            Ref<ResourcesSHandle> resources,
            SetSHandle active
        )
        {
            fixed (ResourcesSHandle* __dsl_resources = resources)
            {
                return (Result)CompilerCreateShaderResourcesForActiveVariables(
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
        public static Result CompilerFlattenBufferBlock(CompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerFlattenBufferBlock(compiler, id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetActiveBufferRanges(
            CompilerSHandle compiler,
            uint id,
            BufferRange** ranges,
            nuint* num_ranges
        ) => Underlying.Value!.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetActiveBufferRanges(
            CompilerSHandle compiler,
            uint id,
            Ref2D<BufferRange> ranges,
            Ref<nuint> num_ranges
        )
        {
            fixed (nuint* __dsl_num_ranges = num_ranges)
            fixed (BufferRange** __dsl_ranges = ranges)
            {
                return (Result)CompilerGetActiveBufferRanges(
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
        public static Result CompilerGetActiveInterfaceVariables(
            CompilerSHandle compiler,
            SetSHandle* set
        ) => Underlying.Value!.CompilerGetActiveInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetActiveInterfaceVariables(
            CompilerSHandle compiler,
            Ref<SetSHandle> set
        )
        {
            fixed (SetSHandle* __dsl_set = set)
            {
                return (Result)CompilerGetActiveInterfaceVariables(compiler, __dsl_set);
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
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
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
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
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
        public static Result CompilerGetBufferBlockDecorations(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration** decorations,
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
        public static Result CompilerGetBufferBlockDecorations(
            CompilerSHandle compiler,
            uint id,
            Ref2D<Silk.NET.SPIRV.Decoration> decorations,
            Ref<nuint> num_decorations
        )
        {
            fixed (nuint* __dsl_num_decorations = num_decorations)
            fixed (Silk.NET.SPIRV.Decoration** __dsl_decorations = decorations)
            {
                return (Result)CompilerGetBufferBlockDecorations(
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
            CompilerSHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => Underlying.Value!.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CompilerSHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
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
        public static Result CompilerGetCombinedImageSamplers(
            CompilerSHandle compiler,
            CombinedImageSampler** samplers,
            nuint* num_samplers
        ) => Underlying.Value!.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetCombinedImageSamplers(
            CompilerSHandle compiler,
            Ref2D<CombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        )
        {
            fixed (nuint* __dsl_num_samplers = num_samplers)
            fixed (CombinedImageSampler** __dsl_samplers = samplers)
            {
                return (Result)CompilerGetCombinedImageSamplers(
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
        public static ConstantSHandle CompilerGetConstantHandle(
            CompilerSHandle compiler,
            uint id
        ) => Underlying.Value!.CompilerGetConstantHandle(compiler, id);

        [NativeName("spvc_compiler_get_current_id_bound")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetCurrentIdBound(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerGetCurrentIdBound(compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredCapabilities(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.Capability** capabilities,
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
        public static Result CompilerGetDeclaredCapabilities(
            CompilerSHandle compiler,
            Ref2D<Silk.NET.SPIRV.Capability> capabilities,
            Ref<nuint> num_capabilities
        )
        {
            fixed (nuint* __dsl_num_capabilities = num_capabilities)
            fixed (Silk.NET.SPIRV.Capability** __dsl_capabilities = capabilities)
            {
                return (Result)CompilerGetDeclaredCapabilities(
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
        public static Result CompilerGetDeclaredExtensions(
            CompilerSHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        ) => Underlying.Value!.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredExtensions(
            CompilerSHandle compiler,
            Ref3D<sbyte> extensions,
            Ref<nuint> num_extensions
        )
        {
            fixed (nuint* __dsl_num_extensions = num_extensions)
            fixed (sbyte*** __dsl_extensions = extensions)
            {
                return (Result)CompilerGetDeclaredExtensions(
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
        public static Result CompilerGetDeclaredStructMemberSize(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public static Result CompilerGetDeclaredStructMemberSize(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (Result)CompilerGetDeclaredStructMemberSize(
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
        public static Result CompilerGetDeclaredStructSize(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            nuint* size
        ) => Underlying.Value!.CompilerGetDeclaredStructSize(compiler, struct_type, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredStructSize(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (Result)CompilerGetDeclaredStructSize(compiler, struct_type, __dsl_size);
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
        public static Result CompilerGetDeclaredStructSizeRuntimeArray(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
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
        public static Result CompilerGetDeclaredStructSizeRuntimeArray(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        )
        {
            fixed (nuint* __dsl_size = size)
            {
                return (Result)CompilerGetDeclaredStructSizeRuntimeArray(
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
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerGetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerGetDecorationString(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetDecorationStringRaw(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerGetDecorationStringRaw(compiler, id, decoration);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetEntryPoints(
            CompilerSHandle compiler,
            EntryPoint** entry_points,
            nuint* num_entry_points
        ) => Underlying.Value!.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetEntryPoints(
            CompilerSHandle compiler,
            Ref2D<EntryPoint> entry_points,
            Ref<nuint> num_entry_points
        )
        {
            fixed (nuint* __dsl_num_entry_points = num_entry_points)
            fixed (EntryPoint** __dsl_entry_points = entry_points)
            {
                return (Result)CompilerGetEntryPoints(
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
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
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
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
            uint index
        ) => Underlying.Value!.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

        [NativeName("spvc_compiler_get_execution_model")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(
            CompilerSHandle compiler
        ) => Underlying.Value!.CompilerGetExecutionModel(compiler);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetExecutionModes(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel** modes,
            nuint* num_modes
        ) => Underlying.Value!.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetExecutionModes(
            CompilerSHandle compiler,
            Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
            Ref<nuint> num_modes
        )
        {
            fixed (nuint* __dsl_num_modes = num_modes)
            fixed (Silk.NET.SPIRV.ExecutionModel** __dsl_modes = modes)
            {
                return (Result)CompilerGetExecutionModes(compiler, __dsl_modes, __dsl_num_modes);
            }
        }

        [NativeName("spvc_compiler_get_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerGetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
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
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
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
            CompilerSHandle compiler,
            uint id,
            uint member_index
        ) => Underlying.Value!.CompilerGetMemberName(compiler, id, member_index);

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetMemberNameRaw(
            CompilerSHandle compiler,
            uint id,
            uint member_index
        ) => Underlying.Value!.CompilerGetMemberNameRaw(compiler, id, member_index);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetName(CompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerGetName(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetNameRaw(CompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static nuint CompilerGetNumRequiredExtensions(CompilerSHandle compiler) =>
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
            CompilerSHandle compiler,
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
            CompilerSHandle compiler,
            uint id
        ) => Underlying.Value!.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRequiredExtension(
            CompilerSHandle compiler,
            nuint index
        ) => Underlying.Value!.CompilerGetRequiredExtension(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetRequiredExtensionRaw(
            CompilerSHandle compiler,
            nuint index
        ) => Underlying.Value!.CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetSpecializationConstants(
            CompilerSHandle compiler,
            SpecializationConstant** constants,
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
        public static Result CompilerGetSpecializationConstants(
            CompilerSHandle compiler,
            Ref2D<SpecializationConstant> constants,
            Ref<nuint> num_constants
        )
        {
            fixed (nuint* __dsl_num_constants = num_constants)
            fixed (SpecializationConstant** __dsl_constants = constants)
            {
                return (Result)CompilerGetSpecializationConstants(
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
        public static TypeSHandle CompilerGetTypeHandle(CompilerSHandle compiler, uint id) =>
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
            CompilerSHandle compiler,
            SpecializationConstant* x,
            SpecializationConstant* y,
            SpecializationConstant* z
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
            CompilerSHandle compiler,
            Ref<SpecializationConstant> x,
            Ref<SpecializationConstant> y,
            Ref<SpecializationConstant> z
        )
        {
            fixed (SpecializationConstant* __dsl_z = z)
            fixed (SpecializationConstant* __dsl_y = y)
            fixed (SpecializationConstant* __dsl_x = x)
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
            CompilerSHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin,
            Silk.NET.SPIRV.StorageClass storage
        ) => Underlying.Value!.CompilerHasActiveBuiltin(compiler, builtin, storage);

        [NativeName("spvc_compiler_has_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHasDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerHasDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_has_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHasMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerHasMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslAddResourceBinding(
            CompilerSHandle compiler,
            HlslResourceBinding* binding
        ) => Underlying.Value!.CompilerHlslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslAddResourceBinding(
            CompilerSHandle compiler,
            Ref<HlslResourceBinding> binding
        )
        {
            fixed (HlslResourceBinding* __dsl_binding = binding)
            {
                return (Result)CompilerHlslAddResourceBinding(compiler, __dsl_binding);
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
        public static Result CompilerHlslAddVertexAttributeRemap(
            CompilerSHandle compiler,
            HlslVertexAttributeRemap* remap,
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
        public static Result CompilerHlslAddVertexAttributeRemap(
            CompilerSHandle compiler,
            Ref<HlslVertexAttributeRemap> remap,
            nuint remaps
        )
        {
            fixed (HlslVertexAttributeRemap* __dsl_remap = remap)
            {
                return (Result)CompilerHlslAddVertexAttributeRemap(compiler, __dsl_remap, remaps);
            }
        }

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHlslIsResourceUsed(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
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
        public static uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerHlslRemapNumWorkgroupsBuiltin(compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslSetResourceBindingFlags(
            CompilerSHandle compiler,
            uint flags
        ) => Underlying.Value!.CompilerHlslSetResourceBindingFlags(compiler, flags);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslSetRootConstantsLayout(
            CompilerSHandle compiler,
            HlslRootConstants* constant_info,
            nuint count
        ) => Underlying.Value!.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslSetRootConstantsLayout(
            CompilerSHandle compiler,
            Ref<HlslRootConstants> constant_info,
            nuint count
        )
        {
            fixed (HlslRootConstants* __dsl_constant_info = constant_info)
            {
                return (Result)CompilerHlslSetRootConstantsLayout(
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
        public static Result CompilerInstallCompilerOptions(
            CompilerSHandle compiler,
            CompilerOptionsSHandle options
        ) => Underlying.Value!.CompilerInstallCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMaskStageOutputByBuiltin(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin
        ) => Underlying.Value!.CompilerMaskStageOutputByBuiltin(compiler, builtin);

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMaskStageOutputByLocation(
            CompilerSHandle compiler,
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
        public static Result CompilerMslAddDiscreteDescriptorSet(
            CompilerSHandle compiler,
            uint desc_set
        ) => Underlying.Value!.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddDynamicBuffer(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            uint index
        ) => Underlying.Value!.CompilerMslAddDynamicBuffer(compiler, desc_set, binding, index);

        [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddInlineUniformBlock(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding
        ) => Underlying.Value!.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding(
            CompilerSHandle compiler,
            MslResourceBinding* binding
        ) => Underlying.Value!.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding(
            CompilerSHandle compiler,
            Ref<MslResourceBinding> binding
        )
        {
            fixed (MslResourceBinding* __dsl_binding = binding)
            {
                return (Result)CompilerMslAddResourceBinding(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding2(
            CompilerSHandle compiler,
            MslResourceBinding2* binding
        ) => Underlying.Value!.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding2(
            CompilerSHandle compiler,
            Ref<MslResourceBinding2> binding
        )
        {
            fixed (MslResourceBinding2* __dsl_binding = binding)
            {
                return (Result)CompilerMslAddResourceBinding2(compiler, __dsl_binding);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput(
            CompilerSHandle compiler,
            MslShaderInterfaceVar* input
        ) => Underlying.Value!.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar> input
        )
        {
            fixed (MslShaderInterfaceVar* __dsl_input = input)
            {
                return (Result)CompilerMslAddShaderInput(compiler, __dsl_input);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput2(
            CompilerSHandle compiler,
            MslShaderInterfaceVar2* input
        ) => Underlying.Value!.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput2(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar2> input
        )
        {
            fixed (MslShaderInterfaceVar2* __dsl_input = input)
            {
                return (Result)CompilerMslAddShaderInput2(compiler, __dsl_input);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput(
            CompilerSHandle compiler,
            MslShaderInterfaceVar* output
        ) => Underlying.Value!.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar> output
        )
        {
            fixed (MslShaderInterfaceVar* __dsl_output = output)
            {
                return (Result)CompilerMslAddShaderOutput(compiler, __dsl_output);
            }
        }

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput2(
            CompilerSHandle compiler,
            MslShaderInterfaceVar2* output
        ) => Underlying.Value!.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput2(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar2> output
        )
        {
            fixed (MslShaderInterfaceVar2* __dsl_output = output)
            {
                return (Result)CompilerMslAddShaderOutput2(compiler, __dsl_output);
            }
        }

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddVertexAttribute(
            CompilerSHandle compiler,
            MslVertexAttribute* attrs
        ) => Underlying.Value!.CompilerMslAddVertexAttribute(compiler, attrs);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddVertexAttribute(
            CompilerSHandle compiler,
            Ref<MslVertexAttribute> attrs
        )
        {
            fixed (MslVertexAttribute* __dsl_attrs = attrs)
            {
                return (Result)CompilerMslAddVertexAttribute(compiler, __dsl_attrs);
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
            CompilerSHandle compiler,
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
            CompilerSHandle compiler,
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
        public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslGetCombinedSamplerSuffix(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsRasterizationDisabled(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslIsRasterizationDisabled(compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsResourceUsed(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
            uint set,
            uint binding
        ) => Underlying.Value!.CompilerMslIsResourceUsed(compiler, model, set, binding);

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsShaderInputUsed(CompilerSHandle compiler, uint location) =>
            Underlying.Value!.CompilerMslIsShaderInputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsShaderOutputUsed(CompilerSHandle compiler, uint location) =>
            Underlying.Value!.CompilerMslIsShaderOutputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsVertexAttributeUsed(
            CompilerSHandle compiler,
            uint location
        ) => Underlying.Value!.CompilerMslIsVertexAttributeUsed(compiler, location);

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsAuxBuffer(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsAuxBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsBufferSizeBuffer(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsBufferSizeBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsInputThreadgroupMem(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsInputThreadgroupMem(compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsOutputBuffer(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsPatchOutputBuffer(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsPatchOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsSwizzleBuffer(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsSwizzleBuffer(compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSampler(
            CompilerSHandle compiler,
            uint id,
            MslConstexprSampler* sampler
        ) => Underlying.Value!.CompilerMslRemapConstexprSampler(compiler, id, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSampler(
            CompilerSHandle compiler,
            uint id,
            Ref<MslConstexprSampler> sampler
        )
        {
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
            {
                return (Result)CompilerMslRemapConstexprSampler(compiler, id, __dsl_sampler);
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
        public static Result CompilerMslRemapConstexprSamplerByBinding(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            MslConstexprSampler* sampler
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
        public static Result CompilerMslRemapConstexprSamplerByBinding(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<MslConstexprSampler> sampler
        )
        {
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
            {
                return (Result)CompilerMslRemapConstexprSamplerByBinding(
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
        public static Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            MslConstexprSampler* sampler,
            MslSamplerYcbcrConversion* conv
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
        public static Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<MslConstexprSampler> sampler,
            Ref<MslSamplerYcbcrConversion> conv
        )
        {
            fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
            {
                return (Result)CompilerMslRemapConstexprSamplerByBindingYcbcr(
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
        public static Result CompilerMslRemapConstexprSamplerYcbcr(
            CompilerSHandle compiler,
            uint id,
            MslConstexprSampler* sampler,
            MslSamplerYcbcrConversion* conv
        ) => Underlying.Value!.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSamplerYcbcr(
            CompilerSHandle compiler,
            uint id,
            Ref<MslConstexprSampler> sampler,
            Ref<MslSamplerYcbcrConversion> conv
        )
        {
            fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
            {
                return (Result)CompilerMslRemapConstexprSamplerYcbcr(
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
        public static Result CompilerMslSetArgumentBufferDeviceAddressSpace(
            CompilerSHandle compiler,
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
        public static Result CompilerMslSetCombinedSamplerSuffix(
            CompilerSHandle compiler,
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
        public static Result CompilerMslSetCombinedSamplerSuffix(
            CompilerSHandle compiler,
            Ref<sbyte> suffix
        )
        {
            fixed (sbyte* __dsl_suffix = suffix)
            {
                return (Result)CompilerMslSetCombinedSamplerSuffix(compiler, __dsl_suffix);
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
        public static Result CompilerMslSetFragmentOutputComponents(
            CompilerSHandle compiler,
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
        public static Result CompilerOptionsSetBool(
            CompilerOptionsSHandle options,
            CompilerOption option,
            byte value
        ) => Underlying.Value!.CompilerOptionsSetBool(options, option, value);

        [NativeName("spvc_compiler_options_set_uint")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerOptionsSetUint(
            CompilerOptionsSHandle options,
            CompilerOption option,
            uint value
        ) => Underlying.Value!.CompilerOptionsSetUint(options, option, value);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerRenameEntryPoint(
            CompilerSHandle compiler,
            sbyte* old_name,
            sbyte* new_name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => Underlying.Value!.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerRenameEntryPoint(
            CompilerSHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            Silk.NET.SPIRV.ExecutionMode model
        )
        {
            fixed (sbyte* __dsl_new_name = new_name)
            fixed (sbyte* __dsl_old_name = old_name)
            {
                return (Result)CompilerRenameEntryPoint(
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
        public static Result CompilerRequireExtension(CompilerSHandle compiler, sbyte* ext) =>
            Underlying.Value!.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerRequireExtension(CompilerSHandle compiler, Ref<sbyte> ext)
        {
            fixed (sbyte* __dsl_ext = ext)
            {
                return (Result)CompilerRequireExtension(compiler, __dsl_ext);
            }
        }

        [NativeName("spvc_compiler_set_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            uint argument
        ) => Underlying.Value!.CompilerSetDecoration(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            sbyte* argument
        ) => Underlying.Value!.CompilerSetDecorationString(compiler, id, decoration, argument);

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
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
        public static Result CompilerSetEnabledInterfaceVariables(
            CompilerSHandle compiler,
            SetSHandle set
        ) => Underlying.Value!.CompilerSetEnabledInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerSetEntryPoint(
            CompilerSHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => Underlying.Value!.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerSetEntryPoint(
            CompilerSHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
        )
        {
            fixed (sbyte* __dsl_name = name)
            {
                return (Result)CompilerSetEntryPoint(compiler, __dsl_name, model);
            }
        }

        [NativeName("spvc_compiler_set_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetExecutionMode(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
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
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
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
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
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
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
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
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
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
            CompilerSHandle compiler,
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
            CompilerSHandle compiler,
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
        public static void CompilerSetName(CompilerSHandle compiler, uint id, sbyte* argument) =>
            Underlying.Value!.CompilerSetName(compiler, id, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetName(CompilerSHandle compiler, uint id, Ref<sbyte> argument)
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
        public static Result CompilerTypeStructMemberArrayStride(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public static Result CompilerTypeStructMemberArrayStride(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> stride
        )
        {
            fixed (uint* __dsl_stride = stride)
            {
                return (Result)CompilerTypeStructMemberArrayStride(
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
        public static Result CompilerTypeStructMemberMatrixStride(
            CompilerSHandle compiler,
            TypeSHandle type,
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
        public static Result CompilerTypeStructMemberMatrixStride(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> stride
        )
        {
            fixed (uint* __dsl_stride = stride)
            {
                return (Result)CompilerTypeStructMemberMatrixStride(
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
        public static Result CompilerTypeStructMemberOffset(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            uint* offset
        ) => Underlying.Value!.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerTypeStructMemberOffset(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> offset
        )
        {
            fixed (uint* __dsl_offset = offset)
            {
                return (Result)CompilerTypeStructMemberOffset(compiler, type, index, __dsl_offset);
            }
        }

        [NativeName("spvc_compiler_unset_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUnsetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerUnsetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_unset_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUnsetExecutionMode(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        ) => Underlying.Value!.CompilerUnsetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_unset_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUnsetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) =>
            Underlying.Value!.CompilerUnsetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_update_active_builtins")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUpdateActiveBuiltins(CompilerSHandle compiler) =>
            Underlying.Value!.CompilerUpdateActiveBuiltins(compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerVariableIsDepthOrCompare(CompilerSHandle compiler, uint id) =>
            Underlying.Value!.CompilerVariableIsDepthOrCompare(compiler, id);

        [NativeName("spvc_constant_get_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float ConstantGetScalarFp16(
            ConstantSHandle constant,
            uint column,
            uint row
        ) => Underlying.Value!.ConstantGetScalarFp16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float ConstantGetScalarFp32(
            ConstantSHandle constant,
            uint column,
            uint row
        ) => Underlying.Value!.ConstantGetScalarFp32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static double ConstantGetScalarFp64(
            ConstantSHandle constant,
            uint column,
            uint row
        ) => Underlying.Value!.ConstantGetScalarFp64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI16(ConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI32(ConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static long ConstantGetScalarI64(ConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI8(ConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI8(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU16(ConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU32(ConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ulong ConstantGetScalarU64(ConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU8(ConstantSHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU8(constant, column, row);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            ConstantSHandle constant,
            uint** constituents,
            nuint* count
        ) => Underlying.Value!.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            ConstantSHandle constant,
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
        public static uint ConstantGetType(ConstantSHandle constant) =>
            Underlying.Value!.ConstantGetType(constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarFp16(
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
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
            ConstantSHandle constant,
            uint column,
            uint row,
            byte value
        ) => Underlying.Value!.ConstantSetScalarU8(constant, column, row, value);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreate(ContextSHandle* context) =>
            Underlying.Value!.ContextCreate(context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreate(Ref<ContextSHandle> context)
        {
            fixed (ContextSHandle* __dsl_context = context)
            {
                return (Result)ContextCreate(__dsl_context);
            }
        }

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreateCompiler(
            ContextSHandle context,
            Backend backend,
            ParsedIrSHandle parsed_ir,
            CaptureMode mode,
            CompilerSHandle* compiler
        ) => Underlying.Value!.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreateCompiler(
            ContextSHandle context,
            Backend backend,
            ParsedIrSHandle parsed_ir,
            CaptureMode mode,
            Ref<CompilerSHandle> compiler
        )
        {
            fixed (CompilerSHandle* __dsl_compiler = compiler)
            {
                return (Result)ContextCreateCompiler(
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
        public static void ContextDestroy(ContextSHandle context) =>
            Underlying.Value!.ContextDestroy(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ContextGetLastErrorString(ContextSHandle context) =>
            Underlying.Value!.ContextGetLastErrorString(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* ContextGetLastErrorStringRaw(ContextSHandle context) =>
            Underlying.Value!.ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextParseSpirv(
            ContextSHandle context,
            uint* spirv,
            nuint word_count,
            ParsedIrSHandle* parsed_ir
        ) => Underlying.Value!.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextParseSpirv(
            ContextSHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<ParsedIrSHandle> parsed_ir
        )
        {
            fixed (ParsedIrSHandle* __dsl_parsed_ir = parsed_ir)
            fixed (uint* __dsl_spirv = spirv)
            {
                return (Result)ContextParseSpirv(context, __dsl_spirv, word_count, __dsl_parsed_ir);
            }
        }

        [NativeName("spvc_context_release_allocations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextReleaseAllocations(ContextSHandle context) =>
            Underlying.Value!.ContextReleaseAllocations(context);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            ContextSHandle context,
            ErrorCallback cb,
            void* userdata
        ) => Underlying.Value!.ContextSetErrorCallback(context, cb, userdata);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            ContextSHandle context,
            ErrorCallback cb,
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
        public static void HlslResourceBindingInit(HlslResourceBinding* binding) =>
            Underlying.Value!.HlslResourceBindingInit(binding);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void HlslResourceBindingInit(Ref<HlslResourceBinding> binding)
        {
            fixed (HlslResourceBinding* __dsl_binding = binding)
            {
                HlslResourceBindingInit(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslConstexprSamplerInit(MslConstexprSampler* sampler) =>
            Underlying.Value!.MslConstexprSamplerInit(sampler);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslConstexprSamplerInit(Ref<MslConstexprSampler> sampler)
        {
            fixed (MslConstexprSampler* __dsl_sampler = sampler)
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
        public static void MslResourceBindingInit(MslResourceBinding* binding) =>
            Underlying.Value!.MslResourceBindingInit(binding);

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit(Ref<MslResourceBinding> binding)
        {
            fixed (MslResourceBinding* __dsl_binding = binding)
            {
                MslResourceBindingInit(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit2(MslResourceBinding2* binding) =>
            Underlying.Value!.MslResourceBindingInit2(binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslResourceBindingInit2(Ref<MslResourceBinding2> binding)
        {
            fixed (MslResourceBinding2* __dsl_binding = binding)
            {
                MslResourceBindingInit2(__dsl_binding);
            }
        }

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslSamplerYcbcrConversionInit(MslSamplerYcbcrConversion* conv) =>
            Underlying.Value!.MslSamplerYcbcrConversionInit(conv);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslSamplerYcbcrConversionInit(Ref<MslSamplerYcbcrConversion> conv)
        {
            fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
            {
                MslSamplerYcbcrConversionInit(__dsl_conv);
            }
        }

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInputInit(MslShaderInterfaceVar* input) =>
            Underlying.Value!.MslShaderInputInit(input);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInputInit(Ref<MslShaderInterfaceVar> input)
        {
            fixed (MslShaderInterfaceVar* __dsl_input = input)
            {
                MslShaderInputInit(__dsl_input);
            }
        }

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit(MslShaderInterfaceVar* var) =>
            Underlying.Value!.MslShaderInterfaceVarInit(var);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit(Ref<MslShaderInterfaceVar> var)
        {
            fixed (MslShaderInterfaceVar* __dsl_var = var)
            {
                MslShaderInterfaceVarInit(__dsl_var);
            }
        }

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit2(MslShaderInterfaceVar2* var) =>
            Underlying.Value!.MslShaderInterfaceVarInit2(var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslShaderInterfaceVarInit2(Ref<MslShaderInterfaceVar2> var)
        {
            fixed (MslShaderInterfaceVar2* __dsl_var = var)
            {
                MslShaderInterfaceVarInit2(__dsl_var);
            }
        }

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslVertexAttributeInit(MslVertexAttribute* attr) =>
            Underlying.Value!.MslVertexAttributeInit(attr);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void MslVertexAttributeInit(Ref<MslVertexAttribute> attr)
        {
            fixed (MslVertexAttribute* __dsl_attr = attr)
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
        public static Result ResourcesGetBuiltinResourceListForType(
            ResourcesSHandle resources,
            BuiltinResourceType type,
            ReflectedBuiltinResource** resource_list,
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
        public static Result ResourcesGetBuiltinResourceListForType(
            ResourcesSHandle resources,
            BuiltinResourceType type,
            Ref2D<ReflectedBuiltinResource> resource_list,
            Ref<nuint> resource_size
        )
        {
            fixed (nuint* __dsl_resource_size = resource_size)
            fixed (ReflectedBuiltinResource** __dsl_resource_list = resource_list)
            {
                return (Result)ResourcesGetBuiltinResourceListForType(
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
        public static Result ResourcesGetResourceListForType(
            ResourcesSHandle resources,
            ResourceType type,
            ReflectedResource** resource_list,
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
        public static Result ResourcesGetResourceListForType(
            ResourcesSHandle resources,
            ResourceType type,
            Ref2D<ReflectedResource> resource_list,
            Ref<nuint> resource_size
        )
        {
            fixed (nuint* __dsl_resource_size = resource_size)
            fixed (ReflectedResource** __dsl_resource_list = resource_list)
            {
                return (Result)ResourcesGetResourceListForType(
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
        public static byte TypeArrayDimensionIsLiteral(TypeSHandle type, uint dimension) =>
            Underlying.Value!.TypeArrayDimensionIsLiteral(type, dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetArrayDimension(TypeSHandle type, uint dimension) =>
            Underlying.Value!.TypeGetArrayDimension(type, dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetBaseTypeId(TypeSHandle type) =>
            Underlying.Value!.TypeGetBaseTypeId(type);

        [NativeName("spvc_type_get_basetype")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Basetype TypeGetBasetype(TypeSHandle type) =>
            Underlying.Value!.TypeGetBasetype(type);

        [NativeName("spvc_type_get_bit_width")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetBitWidth(TypeSHandle type) =>
            Underlying.Value!.TypeGetBitWidth(type);

        [NativeName("spvc_type_get_columns")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetColumns(TypeSHandle type) =>
            Underlying.Value!.TypeGetColumns(type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(
            TypeSHandle type
        ) => Underlying.Value!.TypeGetImageAccessQualifier(type);

        [NativeName("spvc_type_get_image_arrayed")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageArrayed(TypeSHandle type) =>
            Underlying.Value!.TypeGetImageArrayed(type);

        [NativeName("spvc_type_get_image_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeSHandle type) =>
            Underlying.Value!.TypeGetImageDimension(type);

        [NativeName("spvc_type_get_image_is_depth")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageIsDepth(TypeSHandle type) =>
            Underlying.Value!.TypeGetImageIsDepth(type);

        [NativeName("spvc_type_get_image_is_storage")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageIsStorage(TypeSHandle type) =>
            Underlying.Value!.TypeGetImageIsStorage(type);

        [NativeName("spvc_type_get_image_multisampled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageMultisampled(TypeSHandle type) =>
            Underlying.Value!.TypeGetImageMultisampled(type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetImageSampledType(TypeSHandle type) =>
            Underlying.Value!.TypeGetImageSampledType(type);

        [NativeName("spvc_type_get_image_storage_format")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeSHandle type) =>
            Underlying.Value!.TypeGetImageStorageFormat(type);

        [NativeName("spvc_type_get_member_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetMemberType(TypeSHandle type, uint index) =>
            Underlying.Value!.TypeGetMemberType(type, index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetNumArrayDimensions(TypeSHandle type) =>
            Underlying.Value!.TypeGetNumArrayDimensions(type);

        [NativeName("spvc_type_get_num_member_types")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetNumMemberTypes(TypeSHandle type) =>
            Underlying.Value!.TypeGetNumMemberTypes(type);

        [NativeName("spvc_type_get_storage_class")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeSHandle type) =>
            Underlying.Value!.TypeGetStorageClass(type);

        [NativeName("spvc_type_get_vector_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetVectorSize(TypeSHandle type) =>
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
    Result ICross.CompilerAddHeaderLine(CompilerSHandle compiler, sbyte* line) =>
        (
            (delegate* unmanaged<CompilerSHandle, sbyte*, Result>)(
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
    public static Result CompilerAddHeaderLine(CompilerSHandle compiler, sbyte* line) =>
        DllImport.CompilerAddHeaderLine(compiler, line);

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerAddHeaderLine(CompilerSHandle compiler, Ref<sbyte> line)
    {
        fixed (sbyte* __dsl_line = line)
        {
            return (Result)((ICross)this).CompilerAddHeaderLine(compiler, __dsl_line);
        }
    }

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerAddHeaderLine(CompilerSHandle compiler, Ref<sbyte> line) =>
        DllImport.CompilerAddHeaderLine(compiler, line);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerBufferGetHlslCounterBuffer(
        CompilerSHandle compiler,
        uint id,
        uint* counter_id
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint*, byte>)(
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
        CompilerSHandle compiler,
        uint id,
        uint* counter_id
    ) => DllImport.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerBufferGetHlslCounterBuffer(
        CompilerSHandle compiler,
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
        CompilerSHandle compiler,
        uint id,
        Ref<uint> counter_id
    ) => DllImport.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

    [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerBufferIsHlslCounterBuffer(CompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, byte>)(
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
    public static byte CompilerBufferIsHlslCounterBuffer(CompilerSHandle compiler, uint id) =>
        DllImport.CompilerBufferIsHlslCounterBuffer(compiler, id);

    [NativeName("spvc_compiler_build_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerBuildCombinedImageSamplers(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, Result>)(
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
    public static Result CompilerBuildCombinedImageSamplers(CompilerSHandle compiler) =>
        DllImport.CompilerBuildCombinedImageSamplers(compiler);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerBuildDummySamplerForCombinedImages(CompilerSHandle compiler, uint* id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint*, Result>)(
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
    public static Result CompilerBuildDummySamplerForCombinedImages(
        CompilerSHandle compiler,
        uint* id
    ) => DllImport.CompilerBuildDummySamplerForCombinedImages(compiler, id);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerBuildDummySamplerForCombinedImages(CompilerSHandle compiler, Ref<uint> id)
    {
        fixed (uint* __dsl_id = id)
        {
            return (Result)
                ((ICross)this).CompilerBuildDummySamplerForCombinedImages(compiler, __dsl_id);
        }
    }

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerBuildDummySamplerForCombinedImages(
        CompilerSHandle compiler,
        Ref<uint> id
    ) => DllImport.CompilerBuildDummySamplerForCombinedImages(compiler, id);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerCompile(CompilerSHandle compiler, sbyte** source) =>
        (
            (delegate* unmanaged<CompilerSHandle, sbyte**, Result>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction("spvc_compiler_compile", "spirv-cross")
            )
        )(compiler, source);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerCompile(CompilerSHandle compiler, sbyte** source) =>
        DllImport.CompilerCompile(compiler, source);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerCompile(CompilerSHandle compiler, Ref2D<sbyte> source)
    {
        fixed (sbyte** __dsl_source = source)
        {
            return (Result)((ICross)this).CompilerCompile(compiler, __dsl_source);
        }
    }

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerCompile(CompilerSHandle compiler, Ref2D<sbyte> source) =>
        DllImport.CompilerCompile(compiler, source);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerCreateCompilerOptions(
        CompilerSHandle compiler,
        CompilerOptionsSHandle* options
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, CompilerOptionsSHandle*, Result>)(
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
    public static Result CompilerCreateCompilerOptions(
        CompilerSHandle compiler,
        CompilerOptionsSHandle* options
    ) => DllImport.CompilerCreateCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerCreateCompilerOptions(
        CompilerSHandle compiler,
        Ref<CompilerOptionsSHandle> options
    )
    {
        fixed (CompilerOptionsSHandle* __dsl_options = options)
        {
            return (Result)((ICross)this).CompilerCreateCompilerOptions(compiler, __dsl_options);
        }
    }

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerCreateCompilerOptions(
        CompilerSHandle compiler,
        Ref<CompilerOptionsSHandle> options
    ) => DllImport.CompilerCreateCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerCreateShaderResources(
        CompilerSHandle compiler,
        ResourcesSHandle* resources
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, ResourcesSHandle*, Result>)(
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
    public static Result CompilerCreateShaderResources(
        CompilerSHandle compiler,
        ResourcesSHandle* resources
    ) => DllImport.CompilerCreateShaderResources(compiler, resources);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerCreateShaderResources(
        CompilerSHandle compiler,
        Ref<ResourcesSHandle> resources
    )
    {
        fixed (ResourcesSHandle* __dsl_resources = resources)
        {
            return (Result)((ICross)this).CompilerCreateShaderResources(compiler, __dsl_resources);
        }
    }

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerCreateShaderResources(
        CompilerSHandle compiler,
        Ref<ResourcesSHandle> resources
    ) => DllImport.CompilerCreateShaderResources(compiler, resources);

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerCreateShaderResourcesForActiveVariables(
        CompilerSHandle compiler,
        ResourcesSHandle* resources,
        SetSHandle active
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, ResourcesSHandle*, SetSHandle, Result>)(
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
    public static Result CompilerCreateShaderResourcesForActiveVariables(
        CompilerSHandle compiler,
        ResourcesSHandle* resources,
        SetSHandle active
    ) => DllImport.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerCreateShaderResourcesForActiveVariables(
        CompilerSHandle compiler,
        Ref<ResourcesSHandle> resources,
        SetSHandle active
    )
    {
        fixed (ResourcesSHandle* __dsl_resources = resources)
        {
            return (Result)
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
    public static Result CompilerCreateShaderResourcesForActiveVariables(
        CompilerSHandle compiler,
        Ref<ResourcesSHandle> resources,
        SetSHandle active
    ) => DllImport.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

    [NativeName("spvc_compiler_flatten_buffer_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerFlattenBufferBlock(CompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Result>)(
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
    public static Result CompilerFlattenBufferBlock(CompilerSHandle compiler, uint id) =>
        DllImport.CompilerFlattenBufferBlock(compiler, id);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetActiveBufferRanges(
        CompilerSHandle compiler,
        uint id,
        BufferRange** ranges,
        nuint* num_ranges
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, BufferRange**, nuint*, Result>)(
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
    public static Result CompilerGetActiveBufferRanges(
        CompilerSHandle compiler,
        uint id,
        BufferRange** ranges,
        nuint* num_ranges
    ) => DllImport.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetActiveBufferRanges(
        CompilerSHandle compiler,
        uint id,
        Ref2D<BufferRange> ranges,
        Ref<nuint> num_ranges
    )
    {
        fixed (nuint* __dsl_num_ranges = num_ranges)
        fixed (BufferRange** __dsl_ranges = ranges)
        {
            return (Result)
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
    public static Result CompilerGetActiveBufferRanges(
        CompilerSHandle compiler,
        uint id,
        Ref2D<BufferRange> ranges,
        Ref<nuint> num_ranges
    ) => DllImport.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetActiveInterfaceVariables(CompilerSHandle compiler, SetSHandle* set) =>
        (
            (delegate* unmanaged<CompilerSHandle, SetSHandle*, Result>)(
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
    public static Result CompilerGetActiveInterfaceVariables(
        CompilerSHandle compiler,
        SetSHandle* set
    ) => DllImport.CompilerGetActiveInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetActiveInterfaceVariables(CompilerSHandle compiler, Ref<SetSHandle> set)
    {
        fixed (SetSHandle* __dsl_set = set)
        {
            return (Result)((ICross)this).CompilerGetActiveInterfaceVariables(compiler, __dsl_set);
        }
    }

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerGetActiveInterfaceVariables(
        CompilerSHandle compiler,
        Ref<SetSHandle> set
    ) => DllImport.CompilerGetActiveInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerGetBinaryOffsetForDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint* word_offset
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Silk.NET.SPIRV.Decoration, uint*, byte>)(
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint* word_offset
    ) => DllImport.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerGetBinaryOffsetForDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<uint> word_offset
    ) => DllImport.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetBufferBlockDecorations(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration** decorations,
        nuint* num_decorations
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                uint,
                Silk.NET.SPIRV.Decoration**,
                nuint*,
                Result>)(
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
    public static Result CompilerGetBufferBlockDecorations(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration** decorations,
        nuint* num_decorations
    ) => DllImport.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetBufferBlockDecorations(
        CompilerSHandle compiler,
        uint id,
        Ref2D<Silk.NET.SPIRV.Decoration> decorations,
        Ref<nuint> num_decorations
    )
    {
        fixed (nuint* __dsl_num_decorations = num_decorations)
        fixed (Silk.NET.SPIRV.Decoration** __dsl_decorations = decorations)
        {
            return (Result)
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
    public static Result CompilerGetBufferBlockDecorations(
        CompilerSHandle compiler,
        uint id,
        Ref2D<Silk.NET.SPIRV.Decoration> decorations,
        Ref<nuint> num_decorations
    ) => DllImport.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetCleansedEntryPointName(
        CompilerSHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, sbyte*, Silk.NET.SPIRV.ExecutionMode, sbyte*>)(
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
        CompilerSHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerGetCleansedEntryPointName(compiler, name, model);

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetCleansedEntryPointName(
        CompilerSHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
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
        CompilerSHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerGetCleansedEntryPointName(compiler, name, model);

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetCombinedImageSamplers(
        CompilerSHandle compiler,
        CombinedImageSampler** samplers,
        nuint* num_samplers
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, CombinedImageSampler**, nuint*, Result>)(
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
    public static Result CompilerGetCombinedImageSamplers(
        CompilerSHandle compiler,
        CombinedImageSampler** samplers,
        nuint* num_samplers
    ) => DllImport.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetCombinedImageSamplers(
        CompilerSHandle compiler,
        Ref2D<CombinedImageSampler> samplers,
        Ref<nuint> num_samplers
    )
    {
        fixed (nuint* __dsl_num_samplers = num_samplers)
        fixed (CombinedImageSampler** __dsl_samplers = samplers)
        {
            return (Result)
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
    public static Result CompilerGetCombinedImageSamplers(
        CompilerSHandle compiler,
        Ref2D<CombinedImageSampler> samplers,
        Ref<nuint> num_samplers
    ) => DllImport.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

    [NativeName("spvc_compiler_get_constant_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ConstantSHandle ICross.CompilerGetConstantHandle(CompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, ConstantSHandle>)(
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
    public static ConstantSHandle CompilerGetConstantHandle(CompilerSHandle compiler, uint id) =>
        DllImport.CompilerGetConstantHandle(compiler, id);

    [NativeName("spvc_compiler_get_current_id_bound")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetCurrentIdBound(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint>)(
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
    public static uint CompilerGetCurrentIdBound(CompilerSHandle compiler) =>
        DllImport.CompilerGetCurrentIdBound(compiler);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredCapabilities(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.Capability** capabilities,
        nuint* num_capabilities
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.Capability**, nuint*, Result>)(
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
    public static Result CompilerGetDeclaredCapabilities(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.Capability** capabilities,
        nuint* num_capabilities
    ) => DllImport.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredCapabilities(
        CompilerSHandle compiler,
        Ref2D<Silk.NET.SPIRV.Capability> capabilities,
        Ref<nuint> num_capabilities
    )
    {
        fixed (nuint* __dsl_num_capabilities = num_capabilities)
        fixed (Silk.NET.SPIRV.Capability** __dsl_capabilities = capabilities)
        {
            return (Result)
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
    public static Result CompilerGetDeclaredCapabilities(
        CompilerSHandle compiler,
        Ref2D<Silk.NET.SPIRV.Capability> capabilities,
        Ref<nuint> num_capabilities
    ) => DllImport.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredExtensions(
        CompilerSHandle compiler,
        sbyte*** extensions,
        nuint* num_extensions
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, sbyte***, nuint*, Result>)(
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
    public static Result CompilerGetDeclaredExtensions(
        CompilerSHandle compiler,
        sbyte*** extensions,
        nuint* num_extensions
    ) => DllImport.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredExtensions(
        CompilerSHandle compiler,
        Ref3D<sbyte> extensions,
        Ref<nuint> num_extensions
    )
    {
        fixed (nuint* __dsl_num_extensions = num_extensions)
        fixed (sbyte*** __dsl_extensions = extensions)
        {
            return (Result)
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
    public static Result CompilerGetDeclaredExtensions(
        CompilerSHandle compiler,
        Ref3D<sbyte> extensions,
        Ref<nuint> num_extensions
    ) => DllImport.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredStructMemberSize(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, TypeSHandle, uint, nuint*, Result>)(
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
    public static Result CompilerGetDeclaredStructMemberSize(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        nuint* size
    ) => DllImport.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredStructMemberSize(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (Result)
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
    public static Result CompilerGetDeclaredStructMemberSize(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<nuint> size
    ) => DllImport.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredStructSize(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, TypeSHandle, nuint*, Result>)(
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
    public static Result CompilerGetDeclaredStructSize(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        nuint* size
    ) => DllImport.CompilerGetDeclaredStructSize(compiler, struct_type, size);

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredStructSize(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (Result)
                ((ICross)this).CompilerGetDeclaredStructSize(compiler, struct_type, __dsl_size);
        }
    }

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerGetDeclaredStructSize(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        Ref<nuint> size
    ) => DllImport.CompilerGetDeclaredStructSize(compiler, struct_type, size);

    [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetDeclaredStructSizeRuntimeArray(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        nuint array_size,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, TypeSHandle, nuint, nuint*, Result>)(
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
    public static Result CompilerGetDeclaredStructSizeRuntimeArray(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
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
    Result ICross.CompilerGetDeclaredStructSizeRuntimeArray(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        nuint array_size,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (Result)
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
    public static Result CompilerGetDeclaredStructSizeRuntimeArray(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Silk.NET.SPIRV.Decoration, uint>)(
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetDecorationString(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => (sbyte*)((ICross)this).CompilerGetDecorationStringRaw(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetDecorationString(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetDecorationString(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetDecorationStringRaw(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Silk.NET.SPIRV.Decoration, sbyte*>)(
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetDecorationStringRaw(compiler, id, decoration);

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetEntryPoints(
        CompilerSHandle compiler,
        EntryPoint** entry_points,
        nuint* num_entry_points
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, EntryPoint**, nuint*, Result>)(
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
    public static Result CompilerGetEntryPoints(
        CompilerSHandle compiler,
        EntryPoint** entry_points,
        nuint* num_entry_points
    ) => DllImport.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetEntryPoints(
        CompilerSHandle compiler,
        Ref2D<EntryPoint> entry_points,
        Ref<nuint> num_entry_points
    )
    {
        fixed (nuint* __dsl_num_entry_points = num_entry_points)
        fixed (EntryPoint** __dsl_entry_points = entry_points)
        {
            return (Result)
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
    public static Result CompilerGetEntryPoints(
        CompilerSHandle compiler,
        Ref2D<EntryPoint> entry_points,
        Ref<nuint> num_entry_points
    ) => DllImport.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

    [NativeName("spvc_compiler_get_execution_mode_argument")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetExecutionModeArgument(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.ExecutionModel, uint>)(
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
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) => DllImport.CompilerGetExecutionModeArgument(compiler, mode);

    [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetExecutionModeArgumentByIndex(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint index
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.ExecutionModel, uint, uint>)(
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
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint index
    ) => DllImport.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

    [NativeName("spvc_compiler_get_execution_model")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.ExecutionMode ICross.CompilerGetExecutionModel(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.ExecutionMode>)(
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
    public static Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(
        CompilerSHandle compiler
    ) => DllImport.CompilerGetExecutionModel(compiler);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetExecutionModes(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel** modes,
        nuint* num_modes
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.ExecutionModel**, nuint*, Result>)(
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
    public static Result CompilerGetExecutionModes(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel** modes,
        nuint* num_modes
    ) => DllImport.CompilerGetExecutionModes(compiler, modes, num_modes);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetExecutionModes(
        CompilerSHandle compiler,
        Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
        Ref<nuint> num_modes
    )
    {
        fixed (nuint* __dsl_num_modes = num_modes)
        fixed (Silk.NET.SPIRV.ExecutionModel** __dsl_modes = modes)
        {
            return (Result)
                ((ICross)this).CompilerGetExecutionModes(compiler, __dsl_modes, __dsl_num_modes);
        }
    }

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerGetExecutionModes(
        CompilerSHandle compiler,
        Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
        Ref<nuint> num_modes
    ) => DllImport.CompilerGetExecutionModes(compiler, modes, num_modes);

    [NativeName("spvc_compiler_get_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetMemberDecoration(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, Silk.NET.SPIRV.Decoration, uint>)(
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetMemberDecorationString(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetMemberDecorationString(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetMemberDecorationStringRaw(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, Silk.NET.SPIRV.Decoration, sbyte*>)(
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetMemberDecorationStringRaw(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetMemberName(CompilerSHandle compiler, uint id, uint member_index) =>
        (sbyte*)((ICross)this).CompilerGetMemberNameRaw(compiler, id, member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetMemberName(
        CompilerSHandle compiler,
        uint id,
        uint member_index
    ) => DllImport.CompilerGetMemberName(compiler, id, member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetMemberNameRaw(CompilerSHandle compiler, uint id, uint member_index) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, sbyte*>)(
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
        CompilerSHandle compiler,
        uint id,
        uint member_index
    ) => DllImport.CompilerGetMemberNameRaw(compiler, id, member_index);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetName(CompilerSHandle compiler, uint id) =>
        (sbyte*)((ICross)this).CompilerGetNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetName(CompilerSHandle compiler, uint id) =>
        DllImport.CompilerGetName(compiler, id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetNameRaw(CompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, sbyte*>)(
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
    public static sbyte* CompilerGetNameRaw(CompilerSHandle compiler, uint id) =>
        DllImport.CompilerGetNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_num_required_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    nuint ICross.CompilerGetNumRequiredExtensions(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, nuint>)(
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
    public static nuint CompilerGetNumRequiredExtensions(CompilerSHandle compiler) =>
        DllImport.CompilerGetNumRequiredExtensions(compiler);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetRemappedDeclaredBlockName(CompilerSHandle compiler, uint id) =>
        (sbyte*)((ICross)this).CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
        CompilerSHandle compiler,
        uint id
    ) => DllImport.CompilerGetRemappedDeclaredBlockName(compiler, id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetRemappedDeclaredBlockNameRaw(CompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, sbyte*>)(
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
        CompilerSHandle compiler,
        uint id
    ) => DllImport.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerGetRequiredExtension(CompilerSHandle compiler, nuint index) =>
        (sbyte*)((ICross)this).CompilerGetRequiredExtensionRaw(compiler, index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetRequiredExtension(CompilerSHandle compiler, nuint index) =>
        DllImport.CompilerGetRequiredExtension(compiler, index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerGetRequiredExtensionRaw(CompilerSHandle compiler, nuint index) =>
        (
            (delegate* unmanaged<CompilerSHandle, nuint, sbyte*>)(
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
    public static sbyte* CompilerGetRequiredExtensionRaw(CompilerSHandle compiler, nuint index) =>
        DllImport.CompilerGetRequiredExtensionRaw(compiler, index);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetSpecializationConstants(
        CompilerSHandle compiler,
        SpecializationConstant** constants,
        nuint* num_constants
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, SpecializationConstant**, nuint*, Result>)(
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
    public static Result CompilerGetSpecializationConstants(
        CompilerSHandle compiler,
        SpecializationConstant** constants,
        nuint* num_constants
    ) => DllImport.CompilerGetSpecializationConstants(compiler, constants, num_constants);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerGetSpecializationConstants(
        CompilerSHandle compiler,
        Ref2D<SpecializationConstant> constants,
        Ref<nuint> num_constants
    )
    {
        fixed (nuint* __dsl_num_constants = num_constants)
        fixed (SpecializationConstant** __dsl_constants = constants)
        {
            return (Result)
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
    public static Result CompilerGetSpecializationConstants(
        CompilerSHandle compiler,
        Ref2D<SpecializationConstant> constants,
        Ref<nuint> num_constants
    ) => DllImport.CompilerGetSpecializationConstants(compiler, constants, num_constants);

    [NativeName("spvc_compiler_get_type_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    TypeSHandle ICross.CompilerGetTypeHandle(CompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, TypeSHandle>)(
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
    public static TypeSHandle CompilerGetTypeHandle(CompilerSHandle compiler, uint id) =>
        DllImport.CompilerGetTypeHandle(compiler, id);

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetWorkGroupSizeSpecializationConstants(
        CompilerSHandle compiler,
        SpecializationConstant* x,
        SpecializationConstant* y,
        SpecializationConstant* z
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                SpecializationConstant*,
                SpecializationConstant*,
                SpecializationConstant*,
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
        CompilerSHandle compiler,
        SpecializationConstant* x,
        SpecializationConstant* y,
        SpecializationConstant* z
    ) => DllImport.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerGetWorkGroupSizeSpecializationConstants(
        CompilerSHandle compiler,
        Ref<SpecializationConstant> x,
        Ref<SpecializationConstant> y,
        Ref<SpecializationConstant> z
    )
    {
        fixed (SpecializationConstant* __dsl_z = z)
        fixed (SpecializationConstant* __dsl_y = y)
        fixed (SpecializationConstant* __dsl_x = x)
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
        CompilerSHandle compiler,
        Ref<SpecializationConstant> x,
        Ref<SpecializationConstant> y,
        Ref<SpecializationConstant> z
    ) => DllImport.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

    [NativeName("spvc_compiler_has_active_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerHasActiveBuiltin(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin,
        Silk.NET.SPIRV.StorageClass storage
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                Silk.NET.SPIRV.BuiltIn,
                Silk.NET.SPIRV.StorageClass,
                byte>)(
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
        CompilerSHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin,
        Silk.NET.SPIRV.StorageClass storage
    ) => DllImport.CompilerHasActiveBuiltin(compiler, builtin, storage);

    [NativeName("spvc_compiler_has_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerHasDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Silk.NET.SPIRV.Decoration, byte>)(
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerHasDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_has_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerHasMemberDecoration(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, Silk.NET.SPIRV.Decoration, byte>)(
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerHasMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerHlslAddResourceBinding(
        CompilerSHandle compiler,
        HlslResourceBinding* binding
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, HlslResourceBinding*, Result>)(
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
    public static Result CompilerHlslAddResourceBinding(
        CompilerSHandle compiler,
        HlslResourceBinding* binding
    ) => DllImport.CompilerHlslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerHlslAddResourceBinding(
        CompilerSHandle compiler,
        Ref<HlslResourceBinding> binding
    )
    {
        fixed (HlslResourceBinding* __dsl_binding = binding)
        {
            return (Result)((ICross)this).CompilerHlslAddResourceBinding(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerHlslAddResourceBinding(
        CompilerSHandle compiler,
        Ref<HlslResourceBinding> binding
    ) => DllImport.CompilerHlslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerHlslAddVertexAttributeRemap(
        CompilerSHandle compiler,
        HlslVertexAttributeRemap* remap,
        nuint remaps
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, HlslVertexAttributeRemap*, nuint, Result>)(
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
    public static Result CompilerHlslAddVertexAttributeRemap(
        CompilerSHandle compiler,
        HlslVertexAttributeRemap* remap,
        nuint remaps
    ) => DllImport.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerHlslAddVertexAttributeRemap(
        CompilerSHandle compiler,
        Ref<HlslVertexAttributeRemap> remap,
        nuint remaps
    )
    {
        fixed (HlslVertexAttributeRemap* __dsl_remap = remap)
        {
            return (Result)
                ((ICross)this).CompilerHlslAddVertexAttributeRemap(compiler, __dsl_remap, remaps);
        }
    }

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerHlslAddVertexAttributeRemap(
        CompilerSHandle compiler,
        Ref<HlslVertexAttributeRemap> remap,
        nuint remaps
    ) => DllImport.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

    [NativeName("spvc_compiler_hlsl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerHlslIsResourceUsed(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.ExecutionMode, uint, uint, byte>)(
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
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    ) => DllImport.CompilerHlslIsResourceUsed(compiler, model, set, binding);

    [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerHlslRemapNumWorkgroupsBuiltin(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint>)(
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
    public static uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerSHandle compiler) =>
        DllImport.CompilerHlslRemapNumWorkgroupsBuiltin(compiler);

    [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerHlslSetResourceBindingFlags(CompilerSHandle compiler, uint flags) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Result>)(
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
    public static Result CompilerHlslSetResourceBindingFlags(
        CompilerSHandle compiler,
        uint flags
    ) => DllImport.CompilerHlslSetResourceBindingFlags(compiler, flags);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerHlslSetRootConstantsLayout(
        CompilerSHandle compiler,
        HlslRootConstants* constant_info,
        nuint count
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, HlslRootConstants*, nuint, Result>)(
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
    public static Result CompilerHlslSetRootConstantsLayout(
        CompilerSHandle compiler,
        HlslRootConstants* constant_info,
        nuint count
    ) => DllImport.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerHlslSetRootConstantsLayout(
        CompilerSHandle compiler,
        Ref<HlslRootConstants> constant_info,
        nuint count
    )
    {
        fixed (HlslRootConstants* __dsl_constant_info = constant_info)
        {
            return (Result)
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
    public static Result CompilerHlslSetRootConstantsLayout(
        CompilerSHandle compiler,
        Ref<HlslRootConstants> constant_info,
        nuint count
    ) => DllImport.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

    [NativeName("spvc_compiler_install_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerInstallCompilerOptions(
        CompilerSHandle compiler,
        CompilerOptionsSHandle options
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, CompilerOptionsSHandle, Result>)(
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
    public static Result CompilerInstallCompilerOptions(
        CompilerSHandle compiler,
        CompilerOptionsSHandle options
    ) => DllImport.CompilerInstallCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMaskStageOutputByBuiltin(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.BuiltIn, Result>)(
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
    public static Result CompilerMaskStageOutputByBuiltin(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin
    ) => DllImport.CompilerMaskStageOutputByBuiltin(compiler, builtin);

    [NativeName("spvc_compiler_mask_stage_output_by_location")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMaskStageOutputByLocation(
        CompilerSHandle compiler,
        uint location,
        uint component
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, Result>)(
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
    public static Result CompilerMaskStageOutputByLocation(
        CompilerSHandle compiler,
        uint location,
        uint component
    ) => DllImport.CompilerMaskStageOutputByLocation(compiler, location, component);

    [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddDiscreteDescriptorSet(CompilerSHandle compiler, uint desc_set) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Result>)(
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
    public static Result CompilerMslAddDiscreteDescriptorSet(
        CompilerSHandle compiler,
        uint desc_set
    ) => DllImport.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

    [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddDynamicBuffer(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        uint index
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, uint, Result>)(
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
    public static Result CompilerMslAddDynamicBuffer(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        uint index
    ) => DllImport.CompilerMslAddDynamicBuffer(compiler, desc_set, binding, index);

    [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddInlineUniformBlock(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, Result>)(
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
    public static Result CompilerMslAddInlineUniformBlock(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding
    ) => DllImport.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddResourceBinding(
        CompilerSHandle compiler,
        MslResourceBinding* binding
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, MslResourceBinding*, Result>)(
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
    public static Result CompilerMslAddResourceBinding(
        CompilerSHandle compiler,
        MslResourceBinding* binding
    ) => DllImport.CompilerMslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddResourceBinding(
        CompilerSHandle compiler,
        Ref<MslResourceBinding> binding
    )
    {
        fixed (MslResourceBinding* __dsl_binding = binding)
        {
            return (Result)((ICross)this).CompilerMslAddResourceBinding(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddResourceBinding(
        CompilerSHandle compiler,
        Ref<MslResourceBinding> binding
    ) => DllImport.CompilerMslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddResourceBinding2(
        CompilerSHandle compiler,
        MslResourceBinding2* binding
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, MslResourceBinding2*, Result>)(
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
    public static Result CompilerMslAddResourceBinding2(
        CompilerSHandle compiler,
        MslResourceBinding2* binding
    ) => DllImport.CompilerMslAddResourceBinding2(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddResourceBinding2(
        CompilerSHandle compiler,
        Ref<MslResourceBinding2> binding
    )
    {
        fixed (MslResourceBinding2* __dsl_binding = binding)
        {
            return (Result)((ICross)this).CompilerMslAddResourceBinding2(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddResourceBinding2(
        CompilerSHandle compiler,
        Ref<MslResourceBinding2> binding
    ) => DllImport.CompilerMslAddResourceBinding2(compiler, binding);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddShaderInput(
        CompilerSHandle compiler,
        MslShaderInterfaceVar* input
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, MslShaderInterfaceVar*, Result>)(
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
    public static Result CompilerMslAddShaderInput(
        CompilerSHandle compiler,
        MslShaderInterfaceVar* input
    ) => DllImport.CompilerMslAddShaderInput(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddShaderInput(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar> input
    )
    {
        fixed (MslShaderInterfaceVar* __dsl_input = input)
        {
            return (Result)((ICross)this).CompilerMslAddShaderInput(compiler, __dsl_input);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddShaderInput(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar> input
    ) => DllImport.CompilerMslAddShaderInput(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddShaderInput2(
        CompilerSHandle compiler,
        MslShaderInterfaceVar2* input
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, MslShaderInterfaceVar2*, Result>)(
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
    public static Result CompilerMslAddShaderInput2(
        CompilerSHandle compiler,
        MslShaderInterfaceVar2* input
    ) => DllImport.CompilerMslAddShaderInput2(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddShaderInput2(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar2> input
    )
    {
        fixed (MslShaderInterfaceVar2* __dsl_input = input)
        {
            return (Result)((ICross)this).CompilerMslAddShaderInput2(compiler, __dsl_input);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddShaderInput2(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar2> input
    ) => DllImport.CompilerMslAddShaderInput2(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddShaderOutput(
        CompilerSHandle compiler,
        MslShaderInterfaceVar* output
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, MslShaderInterfaceVar*, Result>)(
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
    public static Result CompilerMslAddShaderOutput(
        CompilerSHandle compiler,
        MslShaderInterfaceVar* output
    ) => DllImport.CompilerMslAddShaderOutput(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddShaderOutput(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar> output
    )
    {
        fixed (MslShaderInterfaceVar* __dsl_output = output)
        {
            return (Result)((ICross)this).CompilerMslAddShaderOutput(compiler, __dsl_output);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddShaderOutput(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar> output
    ) => DllImport.CompilerMslAddShaderOutput(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddShaderOutput2(
        CompilerSHandle compiler,
        MslShaderInterfaceVar2* output
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, MslShaderInterfaceVar2*, Result>)(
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
    public static Result CompilerMslAddShaderOutput2(
        CompilerSHandle compiler,
        MslShaderInterfaceVar2* output
    ) => DllImport.CompilerMslAddShaderOutput2(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddShaderOutput2(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar2> output
    )
    {
        fixed (MslShaderInterfaceVar2* __dsl_output = output)
        {
            return (Result)((ICross)this).CompilerMslAddShaderOutput2(compiler, __dsl_output);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddShaderOutput2(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar2> output
    ) => DllImport.CompilerMslAddShaderOutput2(compiler, output);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddVertexAttribute(
        CompilerSHandle compiler,
        MslVertexAttribute* attrs
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, MslVertexAttribute*, Result>)(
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
    public static Result CompilerMslAddVertexAttribute(
        CompilerSHandle compiler,
        MslVertexAttribute* attrs
    ) => DllImport.CompilerMslAddVertexAttribute(compiler, attrs);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslAddVertexAttribute(
        CompilerSHandle compiler,
        Ref<MslVertexAttribute> attrs
    )
    {
        fixed (MslVertexAttribute* __dsl_attrs = attrs)
        {
            return (Result)((ICross)this).CompilerMslAddVertexAttribute(compiler, __dsl_attrs);
        }
    }

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddVertexAttribute(
        CompilerSHandle compiler,
        Ref<MslVertexAttribute> attrs
    ) => DllImport.CompilerMslAddVertexAttribute(compiler, attrs);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerMslGetAutomaticResourceBinding(CompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint>)(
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
    public static uint CompilerMslGetAutomaticResourceBinding(CompilerSHandle compiler, uint id) =>
        DllImport.CompilerMslGetAutomaticResourceBinding(compiler, id);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.CompilerMslGetAutomaticResourceBindingSecondary(
        CompilerSHandle compiler,
        uint id
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint>)(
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
        CompilerSHandle compiler,
        uint id
    ) => DllImport.CompilerMslGetAutomaticResourceBindingSecondary(compiler, id);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.CompilerMslGetCombinedSamplerSuffix(CompilerSHandle compiler) =>
        (sbyte*)((ICross)this).CompilerMslGetCombinedSamplerSuffixRaw(compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerSHandle compiler) =>
        DllImport.CompilerMslGetCombinedSamplerSuffix(compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.CompilerMslGetCombinedSamplerSuffixRaw(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, sbyte*>)(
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
    public static sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerSHandle compiler) =>
        DllImport.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

    [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsRasterizationDisabled(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, byte>)(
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
    public static byte CompilerMslIsRasterizationDisabled(CompilerSHandle compiler) =>
        DllImport.CompilerMslIsRasterizationDisabled(compiler);

    [NativeName("spvc_compiler_msl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsResourceUsed(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.ExecutionMode, uint, uint, byte>)(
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
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    ) => DllImport.CompilerMslIsResourceUsed(compiler, model, set, binding);

    [NativeName("spvc_compiler_msl_is_shader_input_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsShaderInputUsed(CompilerSHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, byte>)(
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
    public static byte CompilerMslIsShaderInputUsed(CompilerSHandle compiler, uint location) =>
        DllImport.CompilerMslIsShaderInputUsed(compiler, location);

    [NativeName("spvc_compiler_msl_is_shader_output_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsShaderOutputUsed(CompilerSHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, byte>)(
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
    public static byte CompilerMslIsShaderOutputUsed(CompilerSHandle compiler, uint location) =>
        DllImport.CompilerMslIsShaderOutputUsed(compiler, location);

    [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslIsVertexAttributeUsed(CompilerSHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, byte>)(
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
    public static byte CompilerMslIsVertexAttributeUsed(CompilerSHandle compiler, uint location) =>
        DllImport.CompilerMslIsVertexAttributeUsed(compiler, location);

    [NativeName("spvc_compiler_msl_needs_aux_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsAuxBuffer(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, byte>)(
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
    public static byte CompilerMslNeedsAuxBuffer(CompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsAuxBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsBufferSizeBuffer(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, byte>)(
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
    public static byte CompilerMslNeedsBufferSizeBuffer(CompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsBufferSizeBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsInputThreadgroupMem(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, byte>)(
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
    public static byte CompilerMslNeedsInputThreadgroupMem(CompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsInputThreadgroupMem(compiler);

    [NativeName("spvc_compiler_msl_needs_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsOutputBuffer(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, byte>)(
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
    public static byte CompilerMslNeedsOutputBuffer(CompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsOutputBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsPatchOutputBuffer(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, byte>)(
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
    public static byte CompilerMslNeedsPatchOutputBuffer(CompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsPatchOutputBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerMslNeedsSwizzleBuffer(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, byte>)(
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
    public static byte CompilerMslNeedsSwizzleBuffer(CompilerSHandle compiler) =>
        DllImport.CompilerMslNeedsSwizzleBuffer(compiler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslRemapConstexprSampler(
        CompilerSHandle compiler,
        uint id,
        MslConstexprSampler* sampler
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, MslConstexprSampler*, Result>)(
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
    public static Result CompilerMslRemapConstexprSampler(
        CompilerSHandle compiler,
        uint id,
        MslConstexprSampler* sampler
    ) => DllImport.CompilerMslRemapConstexprSampler(compiler, id, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslRemapConstexprSampler(
        CompilerSHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler
    )
    {
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            return (Result)
                ((ICross)this).CompilerMslRemapConstexprSampler(compiler, id, __dsl_sampler);
        }
    }

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslRemapConstexprSampler(
        CompilerSHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler
    ) => DllImport.CompilerMslRemapConstexprSampler(compiler, id, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslRemapConstexprSamplerByBinding(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        MslConstexprSampler* sampler
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, MslConstexprSampler*, Result>)(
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
    public static Result CompilerMslRemapConstexprSamplerByBinding(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        MslConstexprSampler* sampler
    ) => DllImport.CompilerMslRemapConstexprSamplerByBinding(compiler, desc_set, binding, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslRemapConstexprSamplerByBinding(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<MslConstexprSampler> sampler
    )
    {
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            return (Result)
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
    public static Result CompilerMslRemapConstexprSamplerByBinding(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<MslConstexprSampler> sampler
    ) => DllImport.CompilerMslRemapConstexprSamplerByBinding(compiler, desc_set, binding, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        MslConstexprSampler* sampler,
        MslSamplerYcbcrConversion* conv
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                uint,
                uint,
                MslConstexprSampler*,
                MslSamplerYcbcrConversion*,
                Result>)(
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
    public static Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        MslConstexprSampler* sampler,
        MslSamplerYcbcrConversion* conv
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
    Result ICross.CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<MslConstexprSampler> sampler,
        Ref<MslSamplerYcbcrConversion> conv
    )
    {
        fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            return (Result)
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
    public static Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<MslConstexprSampler> sampler,
        Ref<MslSamplerYcbcrConversion> conv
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
    Result ICross.CompilerMslRemapConstexprSamplerYcbcr(
        CompilerSHandle compiler,
        uint id,
        MslConstexprSampler* sampler,
        MslSamplerYcbcrConversion* conv
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                uint,
                MslConstexprSampler*,
                MslSamplerYcbcrConversion*,
                Result>)(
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
    public static Result CompilerMslRemapConstexprSamplerYcbcr(
        CompilerSHandle compiler,
        uint id,
        MslConstexprSampler* sampler,
        MslSamplerYcbcrConversion* conv
    ) => DllImport.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslRemapConstexprSamplerYcbcr(
        CompilerSHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler,
        Ref<MslSamplerYcbcrConversion> conv
    )
    {
        fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            return (Result)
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
    public static Result CompilerMslRemapConstexprSamplerYcbcr(
        CompilerSHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler,
        Ref<MslSamplerYcbcrConversion> conv
    ) => DllImport.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

    [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslSetArgumentBufferDeviceAddressSpace(
        CompilerSHandle compiler,
        uint desc_set,
        byte device_address
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, byte, Result>)(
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
    public static Result CompilerMslSetArgumentBufferDeviceAddressSpace(
        CompilerSHandle compiler,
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
    Result ICross.CompilerMslSetCombinedSamplerSuffix(CompilerSHandle compiler, sbyte* suffix) =>
        (
            (delegate* unmanaged<CompilerSHandle, sbyte*, Result>)(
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
    public static Result CompilerMslSetCombinedSamplerSuffix(
        CompilerSHandle compiler,
        sbyte* suffix
    ) => DllImport.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslSetCombinedSamplerSuffix(CompilerSHandle compiler, Ref<sbyte> suffix)
    {
        fixed (sbyte* __dsl_suffix = suffix)
        {
            return (Result)
                ((ICross)this).CompilerMslSetCombinedSamplerSuffix(compiler, __dsl_suffix);
        }
    }

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslSetCombinedSamplerSuffix(
        CompilerSHandle compiler,
        Ref<sbyte> suffix
    ) => DllImport.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

    [NativeName("spvc_compiler_msl_set_fragment_output_components")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_fragment_output_components")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerMslSetFragmentOutputComponents(
        CompilerSHandle compiler,
        uint location,
        uint components
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, Result>)(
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
    public static Result CompilerMslSetFragmentOutputComponents(
        CompilerSHandle compiler,
        uint location,
        uint components
    ) => DllImport.CompilerMslSetFragmentOutputComponents(compiler, location, components);

    [NativeName("spvc_compiler_options_set_bool")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerOptionsSetBool(
        CompilerOptionsSHandle options,
        CompilerOption option,
        byte value
    ) =>
        (
            (delegate* unmanaged<CompilerOptionsSHandle, CompilerOption, byte, Result>)(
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
    public static Result CompilerOptionsSetBool(
        CompilerOptionsSHandle options,
        CompilerOption option,
        byte value
    ) => DllImport.CompilerOptionsSetBool(options, option, value);

    [NativeName("spvc_compiler_options_set_uint")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerOptionsSetUint(
        CompilerOptionsSHandle options,
        CompilerOption option,
        uint value
    ) =>
        (
            (delegate* unmanaged<CompilerOptionsSHandle, CompilerOption, uint, Result>)(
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
    public static Result CompilerOptionsSetUint(
        CompilerOptionsSHandle options,
        CompilerOption option,
        uint value
    ) => DllImport.CompilerOptionsSetUint(options, option, value);

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerRenameEntryPoint(
        CompilerSHandle compiler,
        sbyte* old_name,
        sbyte* new_name,
        Silk.NET.SPIRV.ExecutionMode model
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                sbyte*,
                sbyte*,
                Silk.NET.SPIRV.ExecutionMode,
                Result>)(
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
    public static Result CompilerRenameEntryPoint(
        CompilerSHandle compiler,
        sbyte* old_name,
        sbyte* new_name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerRenameEntryPoint(
        CompilerSHandle compiler,
        Ref<sbyte> old_name,
        Ref<sbyte> new_name,
        Silk.NET.SPIRV.ExecutionMode model
    )
    {
        fixed (sbyte* __dsl_new_name = new_name)
        fixed (sbyte* __dsl_old_name = old_name)
        {
            return (Result)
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
    public static Result CompilerRenameEntryPoint(
        CompilerSHandle compiler,
        Ref<sbyte> old_name,
        Ref<sbyte> new_name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerRequireExtension(CompilerSHandle compiler, sbyte* ext) =>
        (
            (delegate* unmanaged<CompilerSHandle, sbyte*, Result>)(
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
    public static Result CompilerRequireExtension(CompilerSHandle compiler, sbyte* ext) =>
        DllImport.CompilerRequireExtension(compiler, ext);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerRequireExtension(CompilerSHandle compiler, Ref<sbyte> ext)
    {
        fixed (sbyte* __dsl_ext = ext)
        {
            return (Result)((ICross)this).CompilerRequireExtension(compiler, __dsl_ext);
        }
    }

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerRequireExtension(CompilerSHandle compiler, Ref<sbyte> ext) =>
        DllImport.CompilerRequireExtension(compiler, ext);

    [NativeName("spvc_compiler_set_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Silk.NET.SPIRV.Decoration, uint, void>)(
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    ) => DllImport.CompilerSetDecoration(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetDecorationString(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Silk.NET.SPIRV.Decoration, sbyte*, void>)(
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        sbyte* argument
    ) => DllImport.CompilerSetDecorationString(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetDecorationString(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<sbyte> argument
    ) => DllImport.CompilerSetDecorationString(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_enabled_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_enabled_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerSetEnabledInterfaceVariables(CompilerSHandle compiler, SetSHandle set) =>
        (
            (delegate* unmanaged<CompilerSHandle, SetSHandle, Result>)(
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
    public static Result CompilerSetEnabledInterfaceVariables(
        CompilerSHandle compiler,
        SetSHandle set
    ) => DllImport.CompilerSetEnabledInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerSetEntryPoint(
        CompilerSHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, sbyte*, Silk.NET.SPIRV.ExecutionMode, Result>)(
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
    public static Result CompilerSetEntryPoint(
        CompilerSHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerSetEntryPoint(compiler, name, model);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerSetEntryPoint(
        CompilerSHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    )
    {
        fixed (sbyte* __dsl_name = name)
        {
            return (Result)((ICross)this).CompilerSetEntryPoint(compiler, __dsl_name, model);
        }
    }

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerSetEntryPoint(
        CompilerSHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerSetEntryPoint(compiler, name, model);

    [NativeName("spvc_compiler_set_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetExecutionMode(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.ExecutionModel, void>)(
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
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) => DllImport.CompilerSetExecutionMode(compiler, mode);

    [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode_with_arguments")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetExecutionModeWithArguments(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint arg0,
        uint arg1,
        uint arg2
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                Silk.NET.SPIRV.ExecutionModel,
                uint,
                uint,
                uint,
                void>)(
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
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint arg0,
        uint arg1,
        uint arg2
    ) => DllImport.CompilerSetExecutionModeWithArguments(compiler, mode, arg0, arg1, arg2);

    [NativeName("spvc_compiler_set_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetMemberDecoration(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                uint,
                uint,
                Silk.NET.SPIRV.Decoration,
                uint,
                void>)(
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    ) => DllImport.CompilerSetMemberDecoration(compiler, id, member_index, decoration, argument);

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetMemberDecorationString(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<
                CompilerSHandle,
                uint,
                uint,
                Silk.NET.SPIRV.Decoration,
                sbyte*,
                void>)(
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, sbyte*, void>)(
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        sbyte* argument
    ) => DllImport.CompilerSetMemberName(compiler, id, member_index, argument);

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetMemberName(
        CompilerSHandle compiler,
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Ref<sbyte> argument
    ) => DllImport.CompilerSetMemberName(compiler, id, member_index, argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetName(CompilerSHandle compiler, uint id, sbyte* argument) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, sbyte*, void>)(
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
    public static void CompilerSetName(CompilerSHandle compiler, uint id, sbyte* argument) =>
        DllImport.CompilerSetName(compiler, id, argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerSetName(CompilerSHandle compiler, uint id, Ref<sbyte> argument)
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ICross)this).CompilerSetName(compiler, id, __dsl_argument);
        }
    }

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetName(CompilerSHandle compiler, uint id, Ref<sbyte> argument) =>
        DllImport.CompilerSetName(compiler, id, argument);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerTypeStructMemberArrayStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* stride
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, TypeSHandle, uint, uint*, Result>)(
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
    public static Result CompilerTypeStructMemberArrayStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* stride
    ) => DllImport.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerTypeStructMemberArrayStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> stride
    )
    {
        fixed (uint* __dsl_stride = stride)
        {
            return (Result)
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
    public static Result CompilerTypeStructMemberArrayStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> stride
    ) => DllImport.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerTypeStructMemberMatrixStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* stride
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, TypeSHandle, uint, uint*, Result>)(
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
    public static Result CompilerTypeStructMemberMatrixStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* stride
    ) => DllImport.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerTypeStructMemberMatrixStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> stride
    )
    {
        fixed (uint* __dsl_stride = stride)
        {
            return (Result)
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
    public static Result CompilerTypeStructMemberMatrixStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> stride
    ) => DllImport.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerTypeStructMemberOffset(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* offset
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, TypeSHandle, uint, uint*, Result>)(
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
    public static Result CompilerTypeStructMemberOffset(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* offset
    ) => DllImport.CompilerTypeStructMemberOffset(compiler, type, index, offset);

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.CompilerTypeStructMemberOffset(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> offset
    )
    {
        fixed (uint* __dsl_offset = offset)
        {
            return (Result)
                ((ICross)this).CompilerTypeStructMemberOffset(compiler, type, index, __dsl_offset);
        }
    }

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerTypeStructMemberOffset(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> offset
    ) => DllImport.CompilerTypeStructMemberOffset(compiler, type, index, offset);

    [NativeName("spvc_compiler_unset_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerUnsetDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, Silk.NET.SPIRV.Decoration, void>)(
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
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerUnsetDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_unset_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerUnsetExecutionMode(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, Silk.NET.SPIRV.ExecutionModel, void>)(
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
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) => DllImport.CompilerUnsetExecutionMode(compiler, mode);

    [NativeName("spvc_compiler_unset_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerUnsetMemberDecoration(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, uint, Silk.NET.SPIRV.Decoration, void>)(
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
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerUnsetMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_update_active_builtins")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.CompilerUpdateActiveBuiltins(CompilerSHandle compiler) =>
        (
            (delegate* unmanaged<CompilerSHandle, void>)(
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
    public static void CompilerUpdateActiveBuiltins(CompilerSHandle compiler) =>
        DllImport.CompilerUpdateActiveBuiltins(compiler);

    [NativeName("spvc_compiler_variable_is_depth_or_compare")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.CompilerVariableIsDepthOrCompare(CompilerSHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerSHandle, uint, byte>)(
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
    public static byte CompilerVariableIsDepthOrCompare(CompilerSHandle compiler, uint id) =>
        DllImport.CompilerVariableIsDepthOrCompare(compiler, id);

    [NativeName("spvc_constant_get_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float ICross.ConstantGetScalarFp16(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, float>)(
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
    public static float ConstantGetScalarFp16(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float ICross.ConstantGetScalarFp32(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, float>)(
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
    public static float ConstantGetScalarFp32(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    double ICross.ConstantGetScalarFp64(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, double>)(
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
    public static double ConstantGetScalarFp64(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ICross.ConstantGetScalarI16(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, int>)(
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
    public static int ConstantGetScalarI16(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ICross.ConstantGetScalarI32(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, int>)(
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
    public static int ConstantGetScalarI32(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    long ICross.ConstantGetScalarI64(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, long>)(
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
    public static long ConstantGetScalarI64(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ICross.ConstantGetScalarI8(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, int>)(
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
    public static int ConstantGetScalarI8(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI8(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.ConstantGetScalarU16(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, uint>)(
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
    public static uint ConstantGetScalarU16(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.ConstantGetScalarU32(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, uint>)(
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
    public static uint ConstantGetScalarU32(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ulong ICross.ConstantGetScalarU64(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, ulong>)(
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
    public static ulong ConstantGetScalarU64(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.ConstantGetScalarU8(ConstantSHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, uint>)(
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
    public static uint ConstantGetScalarU8(ConstantSHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU8(constant, column, row);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantGetSubconstants(
        ConstantSHandle constant,
        uint** constituents,
        nuint* count
    ) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint**, nuint*, void>)(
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
        ConstantSHandle constant,
        uint** constituents,
        nuint* count
    ) => DllImport.ConstantGetSubconstants(constant, constituents, count);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantGetSubconstants(
        ConstantSHandle constant,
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
        ConstantSHandle constant,
        Ref2D<uint> constituents,
        Ref<nuint> count
    ) => DllImport.ConstantGetSubconstants(constant, constituents, count);

    [NativeName("spvc_constant_get_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.ConstantGetType(ConstantSHandle constant) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint>)(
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
    public static uint ConstantGetType(ConstantSHandle constant) =>
        DllImport.ConstantGetType(constant);

    [NativeName("spvc_constant_set_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarFp16(
        ConstantSHandle constant,
        uint column,
        uint row,
        ushort value
    ) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, ushort, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        ushort value
    ) => DllImport.ConstantSetScalarFp16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarFp32(
        ConstantSHandle constant,
        uint column,
        uint row,
        float value
    ) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, float, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        float value
    ) => DllImport.ConstantSetScalarFp32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarFp64(
        ConstantSHandle constant,
        uint column,
        uint row,
        double value
    ) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, double, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        double value
    ) => DllImport.ConstantSetScalarFp64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarI16(
        ConstantSHandle constant,
        uint column,
        uint row,
        short value
    ) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, short, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        short value
    ) => DllImport.ConstantSetScalarI16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarI32(ConstantSHandle constant, uint column, uint row, int value) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, int, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        int value
    ) => DllImport.ConstantSetScalarI32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarI64(ConstantSHandle constant, uint column, uint row, long value) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, long, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        long value
    ) => DllImport.ConstantSetScalarI64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarI8(ConstantSHandle constant, uint column, uint row, sbyte value) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, sbyte, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        sbyte value
    ) => DllImport.ConstantSetScalarI8(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarU16(
        ConstantSHandle constant,
        uint column,
        uint row,
        ushort value
    ) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, ushort, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        ushort value
    ) => DllImport.ConstantSetScalarU16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarU32(ConstantSHandle constant, uint column, uint row, uint value) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, uint, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        uint value
    ) => DllImport.ConstantSetScalarU32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarU64(
        ConstantSHandle constant,
        uint column,
        uint row,
        ulong value
    ) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, ulong, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        ulong value
    ) => DllImport.ConstantSetScalarU64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ConstantSetScalarU8(ConstantSHandle constant, uint column, uint row, byte value) =>
        (
            (delegate* unmanaged<ConstantSHandle, uint, uint, byte, void>)(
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
        ConstantSHandle constant,
        uint column,
        uint row,
        byte value
    ) => DllImport.ConstantSetScalarU8(constant, column, row, value);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.ContextCreate(ContextSHandle* context) =>
        (
            (delegate* unmanaged<ContextSHandle*, Result>)(
                _slots[129] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[129] = nativeContext.LoadFunction("spvc_context_create", "spirv-cross")
            )
        )(context);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ContextCreate(ContextSHandle* context) => DllImport.ContextCreate(context);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.ContextCreate(Ref<ContextSHandle> context)
    {
        fixed (ContextSHandle* __dsl_context = context)
        {
            return (Result)((ICross)this).ContextCreate(__dsl_context);
        }
    }

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ContextCreate(Ref<ContextSHandle> context) =>
        DllImport.ContextCreate(context);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.ContextCreateCompiler(
        ContextSHandle context,
        Backend backend,
        ParsedIrSHandle parsed_ir,
        CaptureMode mode,
        CompilerSHandle* compiler
    ) =>
        (
            (delegate* unmanaged<
                ContextSHandle,
                Backend,
                ParsedIrSHandle,
                CaptureMode,
                CompilerSHandle*,
                Result>)(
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
    public static Result ContextCreateCompiler(
        ContextSHandle context,
        Backend backend,
        ParsedIrSHandle parsed_ir,
        CaptureMode mode,
        CompilerSHandle* compiler
    ) => DllImport.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.ContextCreateCompiler(
        ContextSHandle context,
        Backend backend,
        ParsedIrSHandle parsed_ir,
        CaptureMode mode,
        Ref<CompilerSHandle> compiler
    )
    {
        fixed (CompilerSHandle* __dsl_compiler = compiler)
        {
            return (Result)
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
    public static Result ContextCreateCompiler(
        ContextSHandle context,
        Backend backend,
        ParsedIrSHandle parsed_ir,
        CaptureMode mode,
        Ref<CompilerSHandle> compiler
    ) => DllImport.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

    [NativeName("spvc_context_destroy")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ContextDestroy(ContextSHandle context) =>
        (
            (delegate* unmanaged<ContextSHandle, void>)(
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
    public static void ContextDestroy(ContextSHandle context) => DllImport.ContextDestroy(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ICross.ContextGetLastErrorString(ContextSHandle context) =>
        (sbyte*)((ICross)this).ContextGetLastErrorStringRaw(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> ContextGetLastErrorString(ContextSHandle context) =>
        DllImport.ContextGetLastErrorString(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ICross.ContextGetLastErrorStringRaw(ContextSHandle context) =>
        (
            (delegate* unmanaged<ContextSHandle, sbyte*>)(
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
    public static sbyte* ContextGetLastErrorStringRaw(ContextSHandle context) =>
        DllImport.ContextGetLastErrorStringRaw(context);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.ContextParseSpirv(
        ContextSHandle context,
        uint* spirv,
        nuint word_count,
        ParsedIrSHandle* parsed_ir
    ) =>
        (
            (delegate* unmanaged<ContextSHandle, uint*, nuint, ParsedIrSHandle*, Result>)(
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
    public static Result ContextParseSpirv(
        ContextSHandle context,
        uint* spirv,
        nuint word_count,
        ParsedIrSHandle* parsed_ir
    ) => DllImport.ContextParseSpirv(context, spirv, word_count, parsed_ir);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.ContextParseSpirv(
        ContextSHandle context,
        Ref<uint> spirv,
        nuint word_count,
        Ref<ParsedIrSHandle> parsed_ir
    )
    {
        fixed (ParsedIrSHandle* __dsl_parsed_ir = parsed_ir)
        fixed (uint* __dsl_spirv = spirv)
        {
            return (Result)
                ((ICross)this).ContextParseSpirv(context, __dsl_spirv, word_count, __dsl_parsed_ir);
        }
    }

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ContextParseSpirv(
        ContextSHandle context,
        Ref<uint> spirv,
        nuint word_count,
        Ref<ParsedIrSHandle> parsed_ir
    ) => DllImport.ContextParseSpirv(context, spirv, word_count, parsed_ir);

    [NativeName("spvc_context_release_allocations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ContextReleaseAllocations(ContextSHandle context) =>
        (
            (delegate* unmanaged<ContextSHandle, void>)(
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
    public static void ContextReleaseAllocations(ContextSHandle context) =>
        DllImport.ContextReleaseAllocations(context);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ContextSetErrorCallback(ContextSHandle context, ErrorCallback cb, void* userdata) =>
        (
            (delegate* unmanaged<ContextSHandle, ErrorCallback, void*, void>)(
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
        ContextSHandle context,
        ErrorCallback cb,
        void* userdata
    ) => DllImport.ContextSetErrorCallback(context, cb, userdata);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.ContextSetErrorCallback(ContextSHandle context, ErrorCallback cb, Ref userdata)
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
        ContextSHandle context,
        ErrorCallback cb,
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
    void ICross.HlslResourceBindingInit(HlslResourceBinding* binding) =>
        (
            (delegate* unmanaged<HlslResourceBinding*, void>)(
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
    public static void HlslResourceBindingInit(HlslResourceBinding* binding) =>
        DllImport.HlslResourceBindingInit(binding);

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.HlslResourceBindingInit(Ref<HlslResourceBinding> binding)
    {
        fixed (HlslResourceBinding* __dsl_binding = binding)
        {
            ((ICross)this).HlslResourceBindingInit(__dsl_binding);
        }
    }

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void HlslResourceBindingInit(Ref<HlslResourceBinding> binding) =>
        DllImport.HlslResourceBindingInit(binding);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslConstexprSamplerInit(MslConstexprSampler* sampler) =>
        (
            (delegate* unmanaged<MslConstexprSampler*, void>)(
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
    public static void MslConstexprSamplerInit(MslConstexprSampler* sampler) =>
        DllImport.MslConstexprSamplerInit(sampler);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslConstexprSamplerInit(Ref<MslConstexprSampler> sampler)
    {
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            ((ICross)this).MslConstexprSamplerInit(__dsl_sampler);
        }
    }

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslConstexprSamplerInit(Ref<MslConstexprSampler> sampler) =>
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
    void ICross.MslResourceBindingInit(MslResourceBinding* binding) =>
        (
            (delegate* unmanaged<MslResourceBinding*, void>)(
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
    public static void MslResourceBindingInit(MslResourceBinding* binding) =>
        DllImport.MslResourceBindingInit(binding);

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslResourceBindingInit(Ref<MslResourceBinding> binding)
    {
        fixed (MslResourceBinding* __dsl_binding = binding)
        {
            ((ICross)this).MslResourceBindingInit(__dsl_binding);
        }
    }

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslResourceBindingInit(Ref<MslResourceBinding> binding) =>
        DllImport.MslResourceBindingInit(binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslResourceBindingInit2(MslResourceBinding2* binding) =>
        (
            (delegate* unmanaged<MslResourceBinding2*, void>)(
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
    public static void MslResourceBindingInit2(MslResourceBinding2* binding) =>
        DllImport.MslResourceBindingInit2(binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslResourceBindingInit2(Ref<MslResourceBinding2> binding)
    {
        fixed (MslResourceBinding2* __dsl_binding = binding)
        {
            ((ICross)this).MslResourceBindingInit2(__dsl_binding);
        }
    }

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslResourceBindingInit2(Ref<MslResourceBinding2> binding) =>
        DllImport.MslResourceBindingInit2(binding);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslSamplerYcbcrConversionInit(MslSamplerYcbcrConversion* conv) =>
        (
            (delegate* unmanaged<MslSamplerYcbcrConversion*, void>)(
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
    public static void MslSamplerYcbcrConversionInit(MslSamplerYcbcrConversion* conv) =>
        DllImport.MslSamplerYcbcrConversionInit(conv);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslSamplerYcbcrConversionInit(Ref<MslSamplerYcbcrConversion> conv)
    {
        fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
        {
            ((ICross)this).MslSamplerYcbcrConversionInit(__dsl_conv);
        }
    }

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslSamplerYcbcrConversionInit(Ref<MslSamplerYcbcrConversion> conv) =>
        DllImport.MslSamplerYcbcrConversionInit(conv);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInputInit(MslShaderInterfaceVar* input) =>
        (
            (delegate* unmanaged<MslShaderInterfaceVar*, void>)(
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
    public static void MslShaderInputInit(MslShaderInterfaceVar* input) =>
        DllImport.MslShaderInputInit(input);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInputInit(Ref<MslShaderInterfaceVar> input)
    {
        fixed (MslShaderInterfaceVar* __dsl_input = input)
        {
            ((ICross)this).MslShaderInputInit(__dsl_input);
        }
    }

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInputInit(Ref<MslShaderInterfaceVar> input) =>
        DllImport.MslShaderInputInit(input);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInterfaceVarInit(MslShaderInterfaceVar* var) =>
        (
            (delegate* unmanaged<MslShaderInterfaceVar*, void>)(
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
    public static void MslShaderInterfaceVarInit(MslShaderInterfaceVar* var) =>
        DllImport.MslShaderInterfaceVarInit(var);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInterfaceVarInit(Ref<MslShaderInterfaceVar> var)
    {
        fixed (MslShaderInterfaceVar* __dsl_var = var)
        {
            ((ICross)this).MslShaderInterfaceVarInit(__dsl_var);
        }
    }

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInterfaceVarInit(Ref<MslShaderInterfaceVar> var) =>
        DllImport.MslShaderInterfaceVarInit(var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInterfaceVarInit2(MslShaderInterfaceVar2* var) =>
        (
            (delegate* unmanaged<MslShaderInterfaceVar2*, void>)(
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
    public static void MslShaderInterfaceVarInit2(MslShaderInterfaceVar2* var) =>
        DllImport.MslShaderInterfaceVarInit2(var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslShaderInterfaceVarInit2(Ref<MslShaderInterfaceVar2> var)
    {
        fixed (MslShaderInterfaceVar2* __dsl_var = var)
        {
            ((ICross)this).MslShaderInterfaceVarInit2(__dsl_var);
        }
    }

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslShaderInterfaceVarInit2(Ref<MslShaderInterfaceVar2> var) =>
        DllImport.MslShaderInterfaceVarInit2(var);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslVertexAttributeInit(MslVertexAttribute* attr) =>
        (
            (delegate* unmanaged<MslVertexAttribute*, void>)(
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
    public static void MslVertexAttributeInit(MslVertexAttribute* attr) =>
        DllImport.MslVertexAttributeInit(attr);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ICross.MslVertexAttributeInit(Ref<MslVertexAttribute> attr)
    {
        fixed (MslVertexAttribute* __dsl_attr = attr)
        {
            ((ICross)this).MslVertexAttributeInit(__dsl_attr);
        }
    }

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void MslVertexAttributeInit(Ref<MslVertexAttribute> attr) =>
        DllImport.MslVertexAttributeInit(attr);

    [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.ResourcesGetBuiltinResourceListForType(
        ResourcesSHandle resources,
        BuiltinResourceType type,
        ReflectedBuiltinResource** resource_list,
        nuint* resource_size
    ) =>
        (
            (delegate* unmanaged<
                ResourcesSHandle,
                BuiltinResourceType,
                ReflectedBuiltinResource**,
                nuint*,
                Result>)(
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
    public static Result ResourcesGetBuiltinResourceListForType(
        ResourcesSHandle resources,
        BuiltinResourceType type,
        ReflectedBuiltinResource** resource_list,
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
    Result ICross.ResourcesGetBuiltinResourceListForType(
        ResourcesSHandle resources,
        BuiltinResourceType type,
        Ref2D<ReflectedBuiltinResource> resource_list,
        Ref<nuint> resource_size
    )
    {
        fixed (nuint* __dsl_resource_size = resource_size)
        fixed (ReflectedBuiltinResource** __dsl_resource_list = resource_list)
        {
            return (Result)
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
    public static Result ResourcesGetBuiltinResourceListForType(
        ResourcesSHandle resources,
        BuiltinResourceType type,
        Ref2D<ReflectedBuiltinResource> resource_list,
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
    Result ICross.ResourcesGetResourceListForType(
        ResourcesSHandle resources,
        ResourceType type,
        ReflectedResource** resource_list,
        nuint* resource_size
    ) =>
        (
            (delegate* unmanaged<
                ResourcesSHandle,
                ResourceType,
                ReflectedResource**,
                nuint*,
                Result>)(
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
    public static Result ResourcesGetResourceListForType(
        ResourcesSHandle resources,
        ResourceType type,
        ReflectedResource** resource_list,
        nuint* resource_size
    ) => DllImport.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ICross.ResourcesGetResourceListForType(
        ResourcesSHandle resources,
        ResourceType type,
        Ref2D<ReflectedResource> resource_list,
        Ref<nuint> resource_size
    )
    {
        fixed (nuint* __dsl_resource_size = resource_size)
        fixed (ReflectedResource** __dsl_resource_list = resource_list)
        {
            return (Result)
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
    public static Result ResourcesGetResourceListForType(
        ResourcesSHandle resources,
        ResourceType type,
        Ref2D<ReflectedResource> resource_list,
        Ref<nuint> resource_size
    ) => DllImport.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

    [NativeName("spvc_type_array_dimension_is_literal")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeArrayDimensionIsLiteral(TypeSHandle type, uint dimension) =>
        (
            (delegate* unmanaged<TypeSHandle, uint, byte>)(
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
    public static byte TypeArrayDimensionIsLiteral(TypeSHandle type, uint dimension) =>
        DllImport.TypeArrayDimensionIsLiteral(type, dimension);

    [NativeName("spvc_type_get_array_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetArrayDimension(TypeSHandle type, uint dimension) =>
        (
            (delegate* unmanaged<TypeSHandle, uint, uint>)(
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
    public static uint TypeGetArrayDimension(TypeSHandle type, uint dimension) =>
        DllImport.TypeGetArrayDimension(type, dimension);

    [NativeName("spvc_type_get_base_type_id")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetBaseTypeId(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, uint>)(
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
    public static uint TypeGetBaseTypeId(TypeSHandle type) => DllImport.TypeGetBaseTypeId(type);

    [NativeName("spvc_type_get_basetype")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Basetype ICross.TypeGetBasetype(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, Basetype>)(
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
    public static Basetype TypeGetBasetype(TypeSHandle type) => DllImport.TypeGetBasetype(type);

    [NativeName("spvc_type_get_bit_width")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetBitWidth(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, uint>)(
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
    public static uint TypeGetBitWidth(TypeSHandle type) => DllImport.TypeGetBitWidth(type);

    [NativeName("spvc_type_get_columns")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetColumns(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, uint>)(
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
    public static uint TypeGetColumns(TypeSHandle type) => DllImport.TypeGetColumns(type);

    [NativeName("spvc_type_get_image_access_qualifier")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.AccessQualifier ICross.TypeGetImageAccessQualifier(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, Silk.NET.SPIRV.AccessQualifier>)(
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
    public static Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(TypeSHandle type) =>
        DllImport.TypeGetImageAccessQualifier(type);

    [NativeName("spvc_type_get_image_arrayed")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeGetImageArrayed(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, byte>)(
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
    public static byte TypeGetImageArrayed(TypeSHandle type) => DllImport.TypeGetImageArrayed(type);

    [NativeName("spvc_type_get_image_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.Dim ICross.TypeGetImageDimension(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, Silk.NET.SPIRV.Dim>)(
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
    public static Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeSHandle type) =>
        DllImport.TypeGetImageDimension(type);

    [NativeName("spvc_type_get_image_is_depth")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeGetImageIsDepth(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, byte>)(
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
    public static byte TypeGetImageIsDepth(TypeSHandle type) => DllImport.TypeGetImageIsDepth(type);

    [NativeName("spvc_type_get_image_is_storage")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeGetImageIsStorage(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, byte>)(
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
    public static byte TypeGetImageIsStorage(TypeSHandle type) =>
        DllImport.TypeGetImageIsStorage(type);

    [NativeName("spvc_type_get_image_multisampled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ICross.TypeGetImageMultisampled(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, byte>)(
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
    public static byte TypeGetImageMultisampled(TypeSHandle type) =>
        DllImport.TypeGetImageMultisampled(type);

    [NativeName("spvc_type_get_image_sampled_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetImageSampledType(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, uint>)(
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
    public static uint TypeGetImageSampledType(TypeSHandle type) =>
        DllImport.TypeGetImageSampledType(type);

    [NativeName("spvc_type_get_image_storage_format")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.ImageFormat ICross.TypeGetImageStorageFormat(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, Silk.NET.SPIRV.ImageFormat>)(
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
    public static Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeSHandle type) =>
        DllImport.TypeGetImageStorageFormat(type);

    [NativeName("spvc_type_get_member_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetMemberType(TypeSHandle type, uint index) =>
        (
            (delegate* unmanaged<TypeSHandle, uint, uint>)(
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
    public static uint TypeGetMemberType(TypeSHandle type, uint index) =>
        DllImport.TypeGetMemberType(type, index);

    [NativeName("spvc_type_get_num_array_dimensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetNumArrayDimensions(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, uint>)(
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
    public static uint TypeGetNumArrayDimensions(TypeSHandle type) =>
        DllImport.TypeGetNumArrayDimensions(type);

    [NativeName("spvc_type_get_num_member_types")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetNumMemberTypes(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, uint>)(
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
    public static uint TypeGetNumMemberTypes(TypeSHandle type) =>
        DllImport.TypeGetNumMemberTypes(type);

    [NativeName("spvc_type_get_storage_class")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.StorageClass ICross.TypeGetStorageClass(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, Silk.NET.SPIRV.StorageClass>)(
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
    public static Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeSHandle type) =>
        DllImport.TypeGetStorageClass(type);

    [NativeName("spvc_type_get_vector_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ICross.TypeGetVectorSize(TypeSHandle type) =>
        (
            (delegate* unmanaged<TypeSHandle, uint>)(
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
    public static uint TypeGetVectorSize(TypeSHandle type) => DllImport.TypeGetVectorSize(type);
}
