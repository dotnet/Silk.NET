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

public unsafe partial class SpvCross : ISpvCross, ISpvCross.Static
{
    public partial class DllImport : ISpvCross.Static
    {
        [NativeName("spvc_compiler_add_header_line")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_add_header_line"
        )]
        public static extern Result CompilerAddHeaderLine(CompilerHandle compiler, sbyte* line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerAddHeaderLine(CompilerHandle compiler, Ref<sbyte> line)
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
            CompilerHandle compiler,
            uint id,
            uint* counter_id
        );

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferGetHlslCounterBuffer(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_build_combined_image_samplers"
        )]
        public static extern Result CompilerBuildCombinedImageSamplers(CompilerHandle compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        public static extern Result CompilerBuildDummySamplerForCombinedImages(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static extern Result CompilerCompile(CompilerHandle compiler, sbyte** source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCompile(CompilerHandle compiler, Ref2D<sbyte> source)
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
            CompilerHandle compiler,
            CompilerOptionsHandle* options
        );

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateCompilerOptions(
            CompilerHandle compiler,
            Ref<CompilerOptionsHandle> options
        )
        {
            fixed (CompilerOptionsHandle* __dsl_options = options)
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
            CompilerHandle compiler,
            ResourcesHandle* resources
        );

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateShaderResources(
            CompilerHandle compiler,
            Ref<ResourcesHandle> resources
        )
        {
            fixed (ResourcesHandle* __dsl_resources = resources)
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
            CompilerHandle compiler,
            ResourcesHandle* resources,
            SetHandle active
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
            CompilerHandle compiler,
            Ref<ResourcesHandle> resources,
            SetHandle active
        )
        {
            fixed (ResourcesHandle* __dsl_resources = resources)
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
        public static extern Result CompilerFlattenBufferBlock(CompilerHandle compiler, uint id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_active_buffer_ranges"
        )]
        public static extern Result CompilerGetActiveBufferRanges(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            SetHandle* set
        );

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetActiveInterfaceVariables(
            CompilerHandle compiler,
            Ref<SetHandle> set
        )
        {
            fixed (SetHandle* __dsl_set = set)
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            CombinedImageSampler** samplers,
            nuint* num_samplers
        );

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetCombinedImageSamplers(
            CompilerHandle compiler,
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
        public static extern ConstantHandle CompilerGetConstantHandle(
            CompilerHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_current_id_bound")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_current_id_bound"
        )]
        public static extern uint CompilerGetCurrentIdBound(CompilerHandle compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_declared_capabilities"
        )]
        public static extern Result CompilerGetDeclaredCapabilities(
            CompilerHandle compiler,
            Silk.NET.SPIRV.Capability** capabilities,
            nuint* num_capabilities
        );

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredCapabilities(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        );

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredExtensions(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle struct_type,
            nuint* size
        );

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredStructSize(
            CompilerHandle compiler,
            TypeHandle struct_type,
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
            CompilerHandle compiler,
            TypeHandle struct_type,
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
            CompilerHandle compiler,
            TypeHandle struct_type,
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
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetDecorationString(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            EntryPoint** entry_points,
            nuint* num_entry_points
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetEntryPoints(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
        )]
        public static extern uint CompilerGetExecutionModeArgumentByIndex(
            CompilerHandle compiler,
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
            CompilerHandle compiler
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_execution_modes"
        )]
        public static extern Result CompilerGetExecutionModes(
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel** modes,
            nuint* num_modes
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetExecutionModes(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint id,
            uint member_index
        );

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetName(CompilerHandle compiler, uint id) =>
            (sbyte*)CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_compiler_get_name")]
        public static extern sbyte* CompilerGetNameRaw(CompilerHandle compiler, uint id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_num_required_extensions"
        )]
        public static extern nuint CompilerGetNumRequiredExtensions(CompilerHandle compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
            CompilerHandle compiler,
            uint id
        ) => (sbyte*)CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        public static extern sbyte* CompilerGetRemappedDeclaredBlockNameRaw(
            CompilerHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRequiredExtension(
            CompilerHandle compiler,
            nuint index
        ) => (sbyte*)CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_required_extension"
        )]
        public static extern sbyte* CompilerGetRequiredExtensionRaw(
            CompilerHandle compiler,
            nuint index
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_specialization_constants"
        )]
        public static extern Result CompilerGetSpecializationConstants(
            CompilerHandle compiler,
            SpecializationConstant** constants,
            nuint* num_constants
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetSpecializationConstants(
            CompilerHandle compiler,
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
        public static extern TypeHandle CompilerGetTypeHandle(CompilerHandle compiler, uint id);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        public static extern uint CompilerGetWorkGroupSizeSpecializationConstants(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            HlslResourceBinding* binding
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslAddResourceBinding(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static extern uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerHandle compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        public static extern Result CompilerHlslSetResourceBindingFlags(
            CompilerHandle compiler,
            uint flags
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout"
        )]
        public static extern Result CompilerHlslSetRootConstantsLayout(
            CompilerHandle compiler,
            HlslRootConstants* constant_info,
            nuint count
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslSetRootConstantsLayout(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            CompilerOptionsHandle options
        );

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_mask_stage_output_by_builtin"
        )]
        public static extern Result CompilerMaskStageOutputByBuiltin(
            CompilerHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin
        );

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_mask_stage_output_by_location"
        )]
        public static extern Result CompilerMaskStageOutputByLocation(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint desc_set
        );

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_add_dynamic_buffer"
        )]
        public static extern Result CompilerMslAddDynamicBuffer(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslResourceBinding* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslResourceBinding2* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding2(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslShaderInterfaceVar* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslShaderInterfaceVar2* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput2(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslShaderInterfaceVar* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslShaderInterfaceVar2* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput2(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslVertexAttribute* attrs
        );

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddVertexAttribute(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
        )]
        public static extern uint CompilerMslGetAutomaticResourceBindingSecondary(
            CompilerHandle compiler,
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
        public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerHandle compiler) =>
            (sbyte*)CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        public static extern sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerHandle compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_rasterization_disabled"
        )]
        public static extern byte CompilerMslIsRasterizationDisabled(CompilerHandle compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_resource_used"
        )]
        public static extern byte CompilerMslIsResourceUsed(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_shader_output_used"
        )]
        public static extern byte CompilerMslIsShaderOutputUsed(
            CompilerHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used"
        )]
        public static extern byte CompilerMslIsVertexAttributeUsed(
            CompilerHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_aux_buffer"
        )]
        public static extern byte CompilerMslNeedsAuxBuffer(CompilerHandle compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer"
        )]
        public static extern byte CompilerMslNeedsBufferSizeBuffer(CompilerHandle compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        public static extern byte CompilerMslNeedsInputThreadgroupMem(CompilerHandle compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_output_buffer"
        )]
        public static extern byte CompilerMslNeedsOutputBuffer(CompilerHandle compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer"
        )]
        public static extern byte CompilerMslNeedsPatchOutputBuffer(CompilerHandle compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer"
        )]
        public static extern byte CompilerMslNeedsSwizzleBuffer(CompilerHandle compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler"
        )]
        public static extern Result CompilerMslRemapConstexprSampler(
            CompilerHandle compiler,
            uint id,
            MslConstexprSampler* sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSampler(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerOptionsHandle options,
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
            CompilerOptionsHandle options,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static extern Result CompilerRequireExtension(CompilerHandle compiler, sbyte* ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerRequireExtension(CompilerHandle compiler, Ref<sbyte> ext)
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            SetHandle set
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_entry_point"
        )]
        public static extern Result CompilerSetEntryPoint(
            CompilerHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerSetEntryPoint(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_set_execution_mode_with_arguments"
        )]
        public static extern void CompilerSetExecutionModeWithArguments(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint id,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetName(CompilerHandle compiler, uint id, Ref<sbyte> argument)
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
            uint index,
            uint* offset
        );

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerTypeStructMemberOffset(
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_unset_member_decoration")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_unset_member_decoration"
        )]
        public static extern void CompilerUnsetMemberDecoration(
            CompilerHandle compiler,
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
        public static extern void CompilerUpdateActiveBuiltins(CompilerHandle compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_compiler_variable_is_depth_or_compare"
        )]
        public static extern byte CompilerVariableIsDepthOrCompare(
            CompilerHandle compiler,
            uint id
        );

        [NativeName("spvc_constant_get_scalar_fp16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_get_scalar_fp16"
        )]
        public static extern float ConstantGetScalarFp16(
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_i8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_get_scalar_i8")]
        public static extern int ConstantGetScalarI8(
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_u8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_get_scalar_u8")]
        public static extern uint ConstantGetScalarU8(
            ConstantHandle constant,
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
            ConstantHandle constant,
            uint** constituents,
            nuint* count
        );

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            ConstantHandle constant,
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
        public static extern uint ConstantGetType(ConstantHandle constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_constant_set_scalar_fp16"
        )]
        public static extern void ConstantSetScalarFp16(
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
            uint column,
            uint row,
            long value
        );

        [NativeName("spvc_constant_set_scalar_i8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_set_scalar_i8")]
        public static extern void ConstantSetScalarI8(
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
            uint column,
            uint row,
            ulong value
        );

        [NativeName("spvc_constant_set_scalar_u8")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_constant_set_scalar_u8")]
        public static extern void ConstantSetScalarU8(
            ConstantHandle constant,
            uint column,
            uint row,
            byte value
        );

        [NativeName("spvc_context_create")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_context_create")]
        public static extern Result ContextCreate(ContextHandle* context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreate(Ref<ContextHandle> context)
        {
            fixed (ContextHandle* __dsl_context = context)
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
            ContextHandle context,
            Backend backend,
            ParsedIrHandle parsed_ir,
            CaptureMode mode,
            CompilerHandle* compiler
        );

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreateCompiler(
            ContextHandle context,
            Backend backend,
            ParsedIrHandle parsed_ir,
            CaptureMode mode,
            Ref<CompilerHandle> compiler
        )
        {
            fixed (CompilerHandle* __dsl_compiler = compiler)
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
        public static extern void ContextDestroy(ContextHandle context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ContextGetLastErrorString(ContextHandle context) =>
            (sbyte*)ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_get_last_error_string")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_get_last_error_string"
        )]
        public static extern sbyte* ContextGetLastErrorStringRaw(ContextHandle context);

        [NativeName("spvc_context_parse_spirv")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_context_parse_spirv")]
        public static extern Result ContextParseSpirv(
            ContextHandle context,
            uint* spirv,
            nuint word_count,
            ParsedIrHandle* parsed_ir
        );

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextParseSpirv(
            ContextHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<ParsedIrHandle> parsed_ir
        )
        {
            fixed (ParsedIrHandle* __dsl_parsed_ir = parsed_ir)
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
        public static extern void ContextReleaseAllocations(ContextHandle context);

        [NativeName("spvc_context_set_error_callback")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_context_set_error_callback"
        )]
        public static extern void ContextSetErrorCallback(
            ContextHandle context,
            ErrorCallback cb,
            void* userdata
        );

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            ContextHandle context,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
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
        public static extern byte TypeArrayDimensionIsLiteral(TypeHandle type, uint dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_array_dimension"
        )]
        public static extern uint TypeGetArrayDimension(TypeHandle type, uint dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_base_type_id")]
        public static extern uint TypeGetBaseTypeId(TypeHandle type);

        [NativeName("spvc_type_get_basetype")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_basetype")]
        public static extern Basetype TypeGetBasetype(TypeHandle type);

        [NativeName("spvc_type_get_bit_width")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_bit_width")]
        public static extern uint TypeGetBitWidth(TypeHandle type);

        [NativeName("spvc_type_get_columns")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_columns")]
        public static extern uint TypeGetColumns(TypeHandle type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_access_qualifier"
        )]
        public static extern Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(
            TypeHandle type
        );

        [NativeName("spvc_type_get_image_arrayed")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_image_arrayed")]
        public static extern byte TypeGetImageArrayed(TypeHandle type);

        [NativeName("spvc_type_get_image_dimension")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_dimension"
        )]
        public static extern Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeHandle type);

        [NativeName("spvc_type_get_image_is_depth")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_is_depth"
        )]
        public static extern byte TypeGetImageIsDepth(TypeHandle type);

        [NativeName("spvc_type_get_image_is_storage")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_is_storage"
        )]
        public static extern byte TypeGetImageIsStorage(TypeHandle type);

        [NativeName("spvc_type_get_image_multisampled")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_multisampled"
        )]
        public static extern byte TypeGetImageMultisampled(TypeHandle type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_sampled_type"
        )]
        public static extern uint TypeGetImageSampledType(TypeHandle type);

        [NativeName("spvc_type_get_image_storage_format")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_image_storage_format"
        )]
        public static extern Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeHandle type);

        [NativeName("spvc_type_get_member_type")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_member_type")]
        public static extern uint TypeGetMemberType(TypeHandle type, uint index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_num_array_dimensions"
        )]
        public static extern uint TypeGetNumArrayDimensions(TypeHandle type);

        [NativeName("spvc_type_get_num_member_types")]
        [DllImport(
            "spirv-cross",
            ExactSpelling = true,
            EntryPoint = "spvc_type_get_num_member_types"
        )]
        public static extern uint TypeGetNumMemberTypes(TypeHandle type);

        [NativeName("spvc_type_get_storage_class")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_storage_class")]
        public static extern Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeHandle type);

        [NativeName("spvc_type_get_vector_size")]
        [DllImport("spirv-cross", ExactSpelling = true, EntryPoint = "spvc_type_get_vector_size")]
        public static extern uint TypeGetVectorSize(TypeHandle type);
    }

    public partial class StaticWrapper<T> : ISpvCross
        where T : ISpvCross.Static
    {
        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerAddHeaderLine(CompilerHandle compiler, sbyte* line) =>
            T.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerAddHeaderLine(CompilerHandle compiler, Ref<sbyte> line) =>
            T.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferGetHlslCounterBuffer(
            CompilerHandle compiler,
            uint id,
            uint* counter_id
        ) => T.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferGetHlslCounterBuffer(
            CompilerHandle compiler,
            uint id,
            Ref<uint> counter_id
        ) => T.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerBufferIsHlslCounterBuffer(CompilerHandle compiler, uint id) =>
            T.CompilerBufferIsHlslCounterBuffer(compiler, id);

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerBuildCombinedImageSamplers(CompilerHandle compiler) =>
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Ref<uint> id
        ) => T.CompilerBuildDummySamplerForCombinedImages(compiler, id);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCompile(CompilerHandle compiler, sbyte** source) =>
            T.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCompile(CompilerHandle compiler, Ref2D<sbyte> source) =>
            T.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateCompilerOptions(
            CompilerHandle compiler,
            CompilerOptionsHandle* options
        ) => T.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateCompilerOptions(
            CompilerHandle compiler,
            Ref<CompilerOptionsHandle> options
        ) => T.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateShaderResources(
            CompilerHandle compiler,
            ResourcesHandle* resources
        ) => T.CompilerCreateShaderResources(compiler, resources);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerCreateShaderResources(
            CompilerHandle compiler,
            Ref<ResourcesHandle> resources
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
            CompilerHandle compiler,
            ResourcesHandle* resources,
            SetHandle active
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
            CompilerHandle compiler,
            Ref<ResourcesHandle> resources,
            SetHandle active
        ) => T.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

        [NativeName("spvc_compiler_flatten_buffer_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerFlattenBufferBlock(CompilerHandle compiler, uint id) =>
            T.CompilerFlattenBufferBlock(compiler, id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetActiveBufferRanges(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            SetHandle* set
        ) => T.CompilerGetActiveInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetActiveInterfaceVariables(
            CompilerHandle compiler,
            Ref<SetHandle> set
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CompilerHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetCombinedImageSamplers(
            CompilerHandle compiler,
            CombinedImageSampler** samplers,
            nuint* num_samplers
        ) => T.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetCombinedImageSamplers(
            CompilerHandle compiler,
            Ref2D<CombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        ) => T.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_constant_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ConstantHandle CompilerGetConstantHandle(CompilerHandle compiler, uint id) =>
            T.CompilerGetConstantHandle(compiler, id);

        [NativeName("spvc_compiler_get_current_id_bound")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetCurrentIdBound(CompilerHandle compiler) =>
            T.CompilerGetCurrentIdBound(compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredCapabilities(
            CompilerHandle compiler,
            Silk.NET.SPIRV.Capability** capabilities,
            nuint* num_capabilities
        ) => T.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredCapabilities(
            CompilerHandle compiler,
            Ref2D<Silk.NET.SPIRV.Capability> capabilities,
            Ref<nuint> num_capabilities
        ) => T.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredExtensions(
            CompilerHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        ) => T.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredExtensions(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
            uint index,
            Ref<nuint> size
        ) => T.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredStructSize(
            CompilerHandle compiler,
            TypeHandle struct_type,
            nuint* size
        ) => T.CompilerGetDeclaredStructSize(compiler, struct_type, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetDeclaredStructSize(
            CompilerHandle compiler,
            TypeHandle struct_type,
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
            CompilerHandle compiler,
            TypeHandle struct_type,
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
            CompilerHandle compiler,
            TypeHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        ) => T.CompilerGetDeclaredStructSizeRuntimeArray(compiler, struct_type, array_size, size);

        [NativeName("spvc_compiler_get_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetDecoration(
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetDecorationString(
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetDecorationString(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetDecorationStringRaw(
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerGetDecorationStringRaw(compiler, id, decoration);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetEntryPoints(
            CompilerHandle compiler,
            EntryPoint** entry_points,
            nuint* num_entry_points
        ) => T.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetEntryPoints(
            CompilerHandle compiler,
            Ref2D<EntryPoint> entry_points,
            Ref<nuint> num_entry_points
        ) => T.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_execution_mode_argument")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetExecutionModeArgument(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
            uint index
        ) => T.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

        [NativeName("spvc_compiler_get_execution_model")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(CompilerHandle compiler) =>
            T.CompilerGetExecutionModel(compiler);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetExecutionModes(
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel** modes,
            nuint* num_modes
        ) => T.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetExecutionModes(
            CompilerHandle compiler,
            Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
            Ref<nuint> num_modes
        ) => T.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint CompilerGetMemberDecoration(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint id,
            uint member_index
        ) => T.CompilerGetMemberName(compiler, id, member_index);

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetMemberNameRaw(
            CompilerHandle compiler,
            uint id,
            uint member_index
        ) => T.CompilerGetMemberNameRaw(compiler, id, member_index);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetName(CompilerHandle compiler, uint id) =>
            T.CompilerGetName(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetNameRaw(CompilerHandle compiler, uint id) =>
            T.CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public nuint CompilerGetNumRequiredExtensions(CompilerHandle compiler) =>
            T.CompilerGetNumRequiredExtensions(compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(CompilerHandle compiler, uint id) =>
            T.CompilerGetRemappedDeclaredBlockName(compiler, id);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetRemappedDeclaredBlockNameRaw(CompilerHandle compiler, uint id) =>
            T.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> CompilerGetRequiredExtension(CompilerHandle compiler, nuint index) =>
            T.CompilerGetRequiredExtension(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerGetRequiredExtensionRaw(CompilerHandle compiler, nuint index) =>
            T.CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetSpecializationConstants(
            CompilerHandle compiler,
            SpecializationConstant** constants,
            nuint* num_constants
        ) => T.CompilerGetSpecializationConstants(compiler, constants, num_constants);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerGetSpecializationConstants(
            CompilerHandle compiler,
            Ref2D<SpecializationConstant> constants,
            Ref<nuint> num_constants
        ) => T.CompilerGetSpecializationConstants(compiler, constants, num_constants);

        [NativeName("spvc_compiler_get_type_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public TypeHandle CompilerGetTypeHandle(CompilerHandle compiler, uint id) =>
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin,
            Silk.NET.SPIRV.StorageClass storage
        ) => T.CompilerHasActiveBuiltin(compiler, builtin, storage);

        [NativeName("spvc_compiler_has_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHasDecoration(
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerHasDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_has_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHasMemberDecoration(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            HlslResourceBinding* binding
        ) => T.CompilerHlslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslAddResourceBinding(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Ref<HlslVertexAttributeRemap> remap,
            nuint remaps
        ) => T.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerHlslIsResourceUsed(
            CompilerHandle compiler,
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
        public uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerHandle compiler) =>
            T.CompilerHlslRemapNumWorkgroupsBuiltin(compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslSetResourceBindingFlags(CompilerHandle compiler, uint flags) =>
            T.CompilerHlslSetResourceBindingFlags(compiler, flags);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslSetRootConstantsLayout(
            CompilerHandle compiler,
            HlslRootConstants* constant_info,
            nuint count
        ) => T.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerHlslSetRootConstantsLayout(
            CompilerHandle compiler,
            Ref<HlslRootConstants> constant_info,
            nuint count
        ) => T.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_install_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerInstallCompilerOptions(
            CompilerHandle compiler,
            CompilerOptionsHandle options
        ) => T.CompilerInstallCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMaskStageOutputByBuiltin(
            CompilerHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin
        ) => T.CompilerMaskStageOutputByBuiltin(compiler, builtin);

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMaskStageOutputByLocation(
            CompilerHandle compiler,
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
        public Result CompilerMslAddDiscreteDescriptorSet(CompilerHandle compiler, uint desc_set) =>
            T.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddDynamicBuffer(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint desc_set,
            uint binding
        ) => T.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddResourceBinding(
            CompilerHandle compiler,
            MslResourceBinding* binding
        ) => T.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddResourceBinding(
            CompilerHandle compiler,
            Ref<MslResourceBinding> binding
        ) => T.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddResourceBinding2(
            CompilerHandle compiler,
            MslResourceBinding2* binding
        ) => T.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddResourceBinding2(
            CompilerHandle compiler,
            Ref<MslResourceBinding2> binding
        ) => T.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderInput(
            CompilerHandle compiler,
            MslShaderInterfaceVar* input
        ) => T.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderInput(
            CompilerHandle compiler,
            Ref<MslShaderInterfaceVar> input
        ) => T.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderInput2(
            CompilerHandle compiler,
            MslShaderInterfaceVar2* input
        ) => T.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderInput2(
            CompilerHandle compiler,
            Ref<MslShaderInterfaceVar2> input
        ) => T.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderOutput(
            CompilerHandle compiler,
            MslShaderInterfaceVar* output
        ) => T.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderOutput(
            CompilerHandle compiler,
            Ref<MslShaderInterfaceVar> output
        ) => T.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderOutput2(
            CompilerHandle compiler,
            MslShaderInterfaceVar2* output
        ) => T.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddShaderOutput2(
            CompilerHandle compiler,
            Ref<MslShaderInterfaceVar2> output
        ) => T.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddVertexAttribute(
            CompilerHandle compiler,
            MslVertexAttribute* attrs
        ) => T.CompilerMslAddVertexAttribute(compiler, attrs);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslAddVertexAttribute(
            CompilerHandle compiler,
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
        public uint CompilerMslGetAutomaticResourceBinding(CompilerHandle compiler, uint id) =>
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
            CompilerHandle compiler,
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
        public Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerHandle compiler) =>
            T.CompilerMslGetCombinedSamplerSuffix(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerHandle compiler) =>
            T.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsRasterizationDisabled(CompilerHandle compiler) =>
            T.CompilerMslIsRasterizationDisabled(compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsResourceUsed(
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
            uint set,
            uint binding
        ) => T.CompilerMslIsResourceUsed(compiler, model, set, binding);

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsShaderInputUsed(CompilerHandle compiler, uint location) =>
            T.CompilerMslIsShaderInputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsShaderOutputUsed(CompilerHandle compiler, uint location) =>
            T.CompilerMslIsShaderOutputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslIsVertexAttributeUsed(CompilerHandle compiler, uint location) =>
            T.CompilerMslIsVertexAttributeUsed(compiler, location);

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsAuxBuffer(CompilerHandle compiler) =>
            T.CompilerMslNeedsAuxBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsBufferSizeBuffer(CompilerHandle compiler) =>
            T.CompilerMslNeedsBufferSizeBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsInputThreadgroupMem(CompilerHandle compiler) =>
            T.CompilerMslNeedsInputThreadgroupMem(compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsOutputBuffer(CompilerHandle compiler) =>
            T.CompilerMslNeedsOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsPatchOutputBuffer(CompilerHandle compiler) =>
            T.CompilerMslNeedsPatchOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerMslNeedsSwizzleBuffer(CompilerHandle compiler) =>
            T.CompilerMslNeedsSwizzleBuffer(compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslRemapConstexprSampler(
            CompilerHandle compiler,
            uint id,
            MslConstexprSampler* sampler
        ) => T.CompilerMslRemapConstexprSampler(compiler, id, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslRemapConstexprSampler(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public Result CompilerMslSetCombinedSamplerSuffix(CompilerHandle compiler, sbyte* suffix) =>
            T.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerMslSetCombinedSamplerSuffix(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint location,
            uint components
        ) => T.CompilerMslSetFragmentOutputComponents(compiler, location, components);

        [NativeName("spvc_compiler_options_set_bool")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerOptionsSetBool(
            CompilerOptionsHandle options,
            CompilerOption option,
            byte value
        ) => T.CompilerOptionsSetBool(options, option, value);

        [NativeName("spvc_compiler_options_set_uint")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerOptionsSetUint(
            CompilerOptionsHandle options,
            CompilerOption option,
            uint value
        ) => T.CompilerOptionsSetUint(options, option, value);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerRenameEntryPoint(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerRequireExtension(CompilerHandle compiler, sbyte* ext) =>
            T.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerRequireExtension(CompilerHandle compiler, Ref<sbyte> ext) =>
            T.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_set_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetDecoration(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            SetHandle set
        ) => T.CompilerSetEnabledInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerSetEntryPoint(
            CompilerHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerSetEntryPoint(
            CompilerHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => T.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetExecutionMode(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint id,
            uint member_index,
            Ref<sbyte> argument
        ) => T.CompilerSetMemberName(compiler, id, member_index, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetName(CompilerHandle compiler, uint id, sbyte* argument) =>
            T.CompilerSetName(compiler, id, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerSetName(CompilerHandle compiler, uint id, Ref<sbyte> argument) =>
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
            uint index,
            Ref<uint> stride
        ) => T.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerTypeStructMemberOffset(
            CompilerHandle compiler,
            TypeHandle type,
            uint index,
            uint* offset
        ) => T.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result CompilerTypeStructMemberOffset(
            CompilerHandle compiler,
            TypeHandle type,
            uint index,
            Ref<uint> offset
        ) => T.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_unset_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetDecoration(
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerUnsetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_unset_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetExecutionMode(
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        ) => T.CompilerUnsetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_unset_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUnsetMemberDecoration(
            CompilerHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        ) => T.CompilerUnsetMemberDecoration(compiler, id, member_index, decoration);

        [NativeName("spvc_compiler_update_active_builtins")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CompilerUpdateActiveBuiltins(CompilerHandle compiler) =>
            T.CompilerUpdateActiveBuiltins(compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte CompilerVariableIsDepthOrCompare(CompilerHandle compiler, uint id) =>
            T.CompilerVariableIsDepthOrCompare(compiler, id);

        [NativeName("spvc_constant_get_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float ConstantGetScalarFp16(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public float ConstantGetScalarFp32(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public double ConstantGetScalarFp64(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarFp64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI16(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI32(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public long ConstantGetScalarI64(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public int ConstantGetScalarI8(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarI8(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU16(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU32(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ulong ConstantGetScalarU64(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetScalarU8(ConstantHandle constant, uint column, uint row) =>
            T.ConstantGetScalarU8(constant, column, row);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantGetSubconstants(
            ConstantHandle constant,
            uint** constituents,
            nuint* count
        ) => T.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantGetSubconstants(
            ConstantHandle constant,
            Ref2D<uint> constituents,
            Ref<nuint> count
        ) => T.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint ConstantGetType(ConstantHandle constant) => T.ConstantGetType(constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ConstantSetScalarFp16(
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
            uint column,
            uint row,
            byte value
        ) => T.ConstantSetScalarU8(constant, column, row, value);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextCreate(ContextHandle* context) => T.ContextCreate(context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextCreate(Ref<ContextHandle> context) => T.ContextCreate(context);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextCreateCompiler(
            ContextHandle context,
            Backend backend,
            ParsedIrHandle parsed_ir,
            CaptureMode mode,
            CompilerHandle* compiler
        ) => T.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextCreateCompiler(
            ContextHandle context,
            Backend backend,
            ParsedIrHandle parsed_ir,
            CaptureMode mode,
            Ref<CompilerHandle> compiler
        ) => T.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_destroy")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextDestroy(ContextHandle context) => T.ContextDestroy(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> ContextGetLastErrorString(ContextHandle context) =>
            T.ContextGetLastErrorString(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* ContextGetLastErrorStringRaw(ContextHandle context) =>
            T.ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextParseSpirv(
            ContextHandle context,
            uint* spirv,
            nuint word_count,
            ParsedIrHandle* parsed_ir
        ) => T.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ContextParseSpirv(
            ContextHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<ParsedIrHandle> parsed_ir
        ) => T.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_release_allocations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextReleaseAllocations(ContextHandle context) =>
            T.ContextReleaseAllocations(context);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextSetErrorCallback(
            ContextHandle context,
            ErrorCallback cb,
            void* userdata
        ) => T.ContextSetErrorCallback(context, cb, userdata);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextSetErrorCallback(
            ContextHandle context,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
            ResourceType type,
            Ref2D<ReflectedResource> resource_list,
            Ref<nuint> resource_size
        ) => T.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

        [NativeName("spvc_type_array_dimension_is_literal")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeArrayDimensionIsLiteral(TypeHandle type, uint dimension) =>
            T.TypeArrayDimensionIsLiteral(type, dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetArrayDimension(TypeHandle type, uint dimension) =>
            T.TypeGetArrayDimension(type, dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetBaseTypeId(TypeHandle type) => T.TypeGetBaseTypeId(type);

        [NativeName("spvc_type_get_basetype")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Basetype TypeGetBasetype(TypeHandle type) => T.TypeGetBasetype(type);

        [NativeName("spvc_type_get_bit_width")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetBitWidth(TypeHandle type) => T.TypeGetBitWidth(type);

        [NativeName("spvc_type_get_columns")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetColumns(TypeHandle type) => T.TypeGetColumns(type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(TypeHandle type) =>
            T.TypeGetImageAccessQualifier(type);

        [NativeName("spvc_type_get_image_arrayed")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageArrayed(TypeHandle type) => T.TypeGetImageArrayed(type);

        [NativeName("spvc_type_get_image_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeHandle type) =>
            T.TypeGetImageDimension(type);

        [NativeName("spvc_type_get_image_is_depth")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageIsDepth(TypeHandle type) => T.TypeGetImageIsDepth(type);

        [NativeName("spvc_type_get_image_is_storage")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageIsStorage(TypeHandle type) => T.TypeGetImageIsStorage(type);

        [NativeName("spvc_type_get_image_multisampled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte TypeGetImageMultisampled(TypeHandle type) => T.TypeGetImageMultisampled(type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetImageSampledType(TypeHandle type) => T.TypeGetImageSampledType(type);

        [NativeName("spvc_type_get_image_storage_format")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeHandle type) =>
            T.TypeGetImageStorageFormat(type);

        [NativeName("spvc_type_get_member_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetMemberType(TypeHandle type, uint index) =>
            T.TypeGetMemberType(type, index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetNumArrayDimensions(TypeHandle type) => T.TypeGetNumArrayDimensions(type);

        [NativeName("spvc_type_get_num_member_types")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetNumMemberTypes(TypeHandle type) => T.TypeGetNumMemberTypes(type);

        [NativeName("spvc_type_get_storage_class")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeHandle type) =>
            T.TypeGetStorageClass(type);

        [NativeName("spvc_type_get_vector_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint TypeGetVectorSize(TypeHandle type) => T.TypeGetVectorSize(type);
    }

    public partial class ThisThread
    {
        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerAddHeaderLine(CompilerHandle compiler, sbyte* line) =>
            Underlying.Value!.CompilerAddHeaderLine(compiler, line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerAddHeaderLine(CompilerHandle compiler, Ref<sbyte> line)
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
            CompilerHandle compiler,
            uint id,
            uint* counter_id
        ) => Underlying.Value!.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerBufferGetHlslCounterBuffer(
            CompilerHandle compiler,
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
        public static byte CompilerBufferIsHlslCounterBuffer(CompilerHandle compiler, uint id) =>
            Underlying.Value!.CompilerBufferIsHlslCounterBuffer(compiler, id);

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerBuildCombinedImageSamplers(CompilerHandle compiler) =>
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static Result CompilerCompile(CompilerHandle compiler, sbyte** source) =>
            Underlying.Value!.CompilerCompile(compiler, source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCompile(CompilerHandle compiler, Ref2D<sbyte> source)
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
            CompilerHandle compiler,
            CompilerOptionsHandle* options
        ) => Underlying.Value!.CompilerCreateCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateCompilerOptions(
            CompilerHandle compiler,
            Ref<CompilerOptionsHandle> options
        )
        {
            fixed (CompilerOptionsHandle* __dsl_options = options)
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
            CompilerHandle compiler,
            ResourcesHandle* resources
        ) => Underlying.Value!.CompilerCreateShaderResources(compiler, resources);

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerCreateShaderResources(
            CompilerHandle compiler,
            Ref<ResourcesHandle> resources
        )
        {
            fixed (ResourcesHandle* __dsl_resources = resources)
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
            CompilerHandle compiler,
            ResourcesHandle* resources,
            SetHandle active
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
            CompilerHandle compiler,
            Ref<ResourcesHandle> resources,
            SetHandle active
        )
        {
            fixed (ResourcesHandle* __dsl_resources = resources)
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
        public static Result CompilerFlattenBufferBlock(CompilerHandle compiler, uint id) =>
            Underlying.Value!.CompilerFlattenBufferBlock(compiler, id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetActiveBufferRanges(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            SetHandle* set
        ) => Underlying.Value!.CompilerGetActiveInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetActiveInterfaceVariables(
            CompilerHandle compiler,
            Ref<SetHandle> set
        )
        {
            fixed (SetHandle* __dsl_set = set)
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => Underlying.Value!.CompilerGetCleansedEntryPointName(compiler, name, model);

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            CombinedImageSampler** samplers,
            nuint* num_samplers
        ) => Underlying.Value!.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetCombinedImageSamplers(
            CompilerHandle compiler,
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
        public static ConstantHandle CompilerGetConstantHandle(CompilerHandle compiler, uint id) =>
            Underlying.Value!.CompilerGetConstantHandle(compiler, id);

        [NativeName("spvc_compiler_get_current_id_bound")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint CompilerGetCurrentIdBound(CompilerHandle compiler) =>
            Underlying.Value!.CompilerGetCurrentIdBound(compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredCapabilities(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        ) => Underlying.Value!.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredExtensions(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle struct_type,
            nuint* size
        ) => Underlying.Value!.CompilerGetDeclaredStructSize(compiler, struct_type, size);

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetDeclaredStructSize(
            CompilerHandle compiler,
            TypeHandle struct_type,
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
            CompilerHandle compiler,
            TypeHandle struct_type,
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
            CompilerHandle compiler,
            TypeHandle struct_type,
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
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerGetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetDecorationString(
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerGetDecorationString(compiler, id, decoration);

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetDecorationStringRaw(
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerGetDecorationStringRaw(compiler, id, decoration);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetEntryPoints(
            CompilerHandle compiler,
            EntryPoint** entry_points,
            nuint* num_entry_points
        ) => Underlying.Value!.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetEntryPoints(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
            uint index
        ) => Underlying.Value!.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

        [NativeName("spvc_compiler_get_execution_model")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(
            CompilerHandle compiler
        ) => Underlying.Value!.CompilerGetExecutionModel(compiler);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetExecutionModes(
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel** modes,
            nuint* num_modes
        ) => Underlying.Value!.CompilerGetExecutionModes(compiler, modes, num_modes);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetExecutionModes(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint id,
            uint member_index
        ) => Underlying.Value!.CompilerGetMemberName(compiler, id, member_index);

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetMemberNameRaw(
            CompilerHandle compiler,
            uint id,
            uint member_index
        ) => Underlying.Value!.CompilerGetMemberNameRaw(compiler, id, member_index);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetName(CompilerHandle compiler, uint id) =>
            Underlying.Value!.CompilerGetName(compiler, id);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetNameRaw(CompilerHandle compiler, uint id) =>
            Underlying.Value!.CompilerGetNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static nuint CompilerGetNumRequiredExtensions(CompilerHandle compiler) =>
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint id
        ) => Underlying.Value!.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> CompilerGetRequiredExtension(
            CompilerHandle compiler,
            nuint index
        ) => Underlying.Value!.CompilerGetRequiredExtension(compiler, index);

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerGetRequiredExtensionRaw(
            CompilerHandle compiler,
            nuint index
        ) => Underlying.Value!.CompilerGetRequiredExtensionRaw(compiler, index);

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerGetSpecializationConstants(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static TypeHandle CompilerGetTypeHandle(CompilerHandle compiler, uint id) =>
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin,
            Silk.NET.SPIRV.StorageClass storage
        ) => Underlying.Value!.CompilerHasActiveBuiltin(compiler, builtin, storage);

        [NativeName("spvc_compiler_has_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHasDecoration(
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerHasDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_has_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerHasMemberDecoration(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            HlslResourceBinding* binding
        ) => Underlying.Value!.CompilerHlslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslAddResourceBinding(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerHandle compiler) =>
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
            CompilerHandle compiler,
            uint flags
        ) => Underlying.Value!.CompilerHlslSetResourceBindingFlags(compiler, flags);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslSetRootConstantsLayout(
            CompilerHandle compiler,
            HlslRootConstants* constant_info,
            nuint count
        ) => Underlying.Value!.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerHlslSetRootConstantsLayout(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            CompilerOptionsHandle options
        ) => Underlying.Value!.CompilerInstallCompilerOptions(compiler, options);

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMaskStageOutputByBuiltin(
            CompilerHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin
        ) => Underlying.Value!.CompilerMaskStageOutputByBuiltin(compiler, builtin);

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMaskStageOutputByLocation(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint desc_set
        ) => Underlying.Value!.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddDynamicBuffer(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            uint desc_set,
            uint binding
        ) => Underlying.Value!.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding(
            CompilerHandle compiler,
            MslResourceBinding* binding
        ) => Underlying.Value!.CompilerMslAddResourceBinding(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslResourceBinding2* binding
        ) => Underlying.Value!.CompilerMslAddResourceBinding2(compiler, binding);

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddResourceBinding2(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslShaderInterfaceVar* input
        ) => Underlying.Value!.CompilerMslAddShaderInput(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslShaderInterfaceVar2* input
        ) => Underlying.Value!.CompilerMslAddShaderInput2(compiler, input);

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderInput2(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslShaderInterfaceVar* output
        ) => Underlying.Value!.CompilerMslAddShaderOutput(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslShaderInterfaceVar2* output
        ) => Underlying.Value!.CompilerMslAddShaderOutput2(compiler, output);

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddShaderOutput2(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            MslVertexAttribute* attrs
        ) => Underlying.Value!.CompilerMslAddVertexAttribute(compiler, attrs);

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslAddVertexAttribute(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslGetCombinedSamplerSuffix(compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsRasterizationDisabled(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslIsRasterizationDisabled(compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsResourceUsed(
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
            uint set,
            uint binding
        ) => Underlying.Value!.CompilerMslIsResourceUsed(compiler, model, set, binding);

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsShaderInputUsed(CompilerHandle compiler, uint location) =>
            Underlying.Value!.CompilerMslIsShaderInputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsShaderOutputUsed(CompilerHandle compiler, uint location) =>
            Underlying.Value!.CompilerMslIsShaderOutputUsed(compiler, location);

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslIsVertexAttributeUsed(
            CompilerHandle compiler,
            uint location
        ) => Underlying.Value!.CompilerMslIsVertexAttributeUsed(compiler, location);

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsAuxBuffer(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsAuxBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsBufferSizeBuffer(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsBufferSizeBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsInputThreadgroupMem(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsInputThreadgroupMem(compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsOutputBuffer(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsPatchOutputBuffer(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsPatchOutputBuffer(compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerMslNeedsSwizzleBuffer(CompilerHandle compiler) =>
            Underlying.Value!.CompilerMslNeedsSwizzleBuffer(compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSampler(
            CompilerHandle compiler,
            uint id,
            MslConstexprSampler* sampler
        ) => Underlying.Value!.CompilerMslRemapConstexprSampler(compiler, id, sampler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerMslRemapConstexprSampler(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerOptionsHandle options,
            CompilerOption option,
            byte value
        ) => Underlying.Value!.CompilerOptionsSetBool(options, option, value);

        [NativeName("spvc_compiler_options_set_uint")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerOptionsSetUint(
            CompilerOptionsHandle options,
            CompilerOption option,
            uint value
        ) => Underlying.Value!.CompilerOptionsSetUint(options, option, value);

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerRenameEntryPoint(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static Result CompilerRequireExtension(CompilerHandle compiler, sbyte* ext) =>
            Underlying.Value!.CompilerRequireExtension(compiler, ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerRequireExtension(CompilerHandle compiler, Ref<sbyte> ext)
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
            SetHandle set
        ) => Underlying.Value!.CompilerSetEnabledInterfaceVariables(compiler, set);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerSetEntryPoint(
            CompilerHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        ) => Underlying.Value!.CompilerSetEntryPoint(compiler, name, model);

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerSetEntryPoint(
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
            CompilerHandle compiler,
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
        public static void CompilerSetName(CompilerHandle compiler, uint id, sbyte* argument) =>
            Underlying.Value!.CompilerSetName(compiler, id, argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerSetName(CompilerHandle compiler, uint id, Ref<sbyte> argument)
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            TypeHandle type,
            uint index,
            uint* offset
        ) => Underlying.Value!.CompilerTypeStructMemberOffset(compiler, type, index, offset);

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result CompilerTypeStructMemberOffset(
            CompilerHandle compiler,
            TypeHandle type,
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
            CompilerHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        ) => Underlying.Value!.CompilerUnsetDecoration(compiler, id, decoration);

        [NativeName("spvc_compiler_unset_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUnsetExecutionMode(
            CompilerHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        ) => Underlying.Value!.CompilerUnsetExecutionMode(compiler, mode);

        [NativeName("spvc_compiler_unset_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CompilerUnsetMemberDecoration(
            CompilerHandle compiler,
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
        public static void CompilerUpdateActiveBuiltins(CompilerHandle compiler) =>
            Underlying.Value!.CompilerUpdateActiveBuiltins(compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte CompilerVariableIsDepthOrCompare(CompilerHandle compiler, uint id) =>
            Underlying.Value!.CompilerVariableIsDepthOrCompare(compiler, id);

        [NativeName("spvc_constant_get_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float ConstantGetScalarFp16(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarFp16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static float ConstantGetScalarFp32(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarFp32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static double ConstantGetScalarFp64(
            ConstantHandle constant,
            uint column,
            uint row
        ) => Underlying.Value!.ConstantGetScalarFp64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI16(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI32(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static long ConstantGetScalarI64(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static int ConstantGetScalarI8(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarI8(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU16(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU16(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU32(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU32(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ulong ConstantGetScalarU64(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU64(constant, column, row);

        [NativeName("spvc_constant_get_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint ConstantGetScalarU8(ConstantHandle constant, uint column, uint row) =>
            Underlying.Value!.ConstantGetScalarU8(constant, column, row);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            ConstantHandle constant,
            uint** constituents,
            nuint* count
        ) => Underlying.Value!.ConstantGetSubconstants(constant, constituents, count);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantGetSubconstants(
            ConstantHandle constant,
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
        public static uint ConstantGetType(ConstantHandle constant) =>
            Underlying.Value!.ConstantGetType(constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ConstantSetScalarFp16(
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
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
            ConstantHandle constant,
            uint column,
            uint row,
            byte value
        ) => Underlying.Value!.ConstantSetScalarU8(constant, column, row, value);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreate(ContextHandle* context) =>
            Underlying.Value!.ContextCreate(context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreate(Ref<ContextHandle> context)
        {
            fixed (ContextHandle* __dsl_context = context)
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
            ContextHandle context,
            Backend backend,
            ParsedIrHandle parsed_ir,
            CaptureMode mode,
            CompilerHandle* compiler
        ) => Underlying.Value!.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextCreateCompiler(
            ContextHandle context,
            Backend backend,
            ParsedIrHandle parsed_ir,
            CaptureMode mode,
            Ref<CompilerHandle> compiler
        )
        {
            fixed (CompilerHandle* __dsl_compiler = compiler)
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
        public static void ContextDestroy(ContextHandle context) =>
            Underlying.Value!.ContextDestroy(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> ContextGetLastErrorString(ContextHandle context) =>
            Underlying.Value!.ContextGetLastErrorString(context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* ContextGetLastErrorStringRaw(ContextHandle context) =>
            Underlying.Value!.ContextGetLastErrorStringRaw(context);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextParseSpirv(
            ContextHandle context,
            uint* spirv,
            nuint word_count,
            ParsedIrHandle* parsed_ir
        ) => Underlying.Value!.ContextParseSpirv(context, spirv, word_count, parsed_ir);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ContextParseSpirv(
            ContextHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<ParsedIrHandle> parsed_ir
        )
        {
            fixed (ParsedIrHandle* __dsl_parsed_ir = parsed_ir)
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
        public static void ContextReleaseAllocations(ContextHandle context) =>
            Underlying.Value!.ContextReleaseAllocations(context);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            ContextHandle context,
            ErrorCallback cb,
            void* userdata
        ) => Underlying.Value!.ContextSetErrorCallback(context, cb, userdata);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextSetErrorCallback(
            ContextHandle context,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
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
            ResourcesHandle resources,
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
        public static byte TypeArrayDimensionIsLiteral(TypeHandle type, uint dimension) =>
            Underlying.Value!.TypeArrayDimensionIsLiteral(type, dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetArrayDimension(TypeHandle type, uint dimension) =>
            Underlying.Value!.TypeGetArrayDimension(type, dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetBaseTypeId(TypeHandle type) =>
            Underlying.Value!.TypeGetBaseTypeId(type);

        [NativeName("spvc_type_get_basetype")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Basetype TypeGetBasetype(TypeHandle type) =>
            Underlying.Value!.TypeGetBasetype(type);

        [NativeName("spvc_type_get_bit_width")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetBitWidth(TypeHandle type) =>
            Underlying.Value!.TypeGetBitWidth(type);

        [NativeName("spvc_type_get_columns")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetColumns(TypeHandle type) =>
            Underlying.Value!.TypeGetColumns(type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(TypeHandle type) =>
            Underlying.Value!.TypeGetImageAccessQualifier(type);

        [NativeName("spvc_type_get_image_arrayed")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageArrayed(TypeHandle type) =>
            Underlying.Value!.TypeGetImageArrayed(type);

        [NativeName("spvc_type_get_image_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeHandle type) =>
            Underlying.Value!.TypeGetImageDimension(type);

        [NativeName("spvc_type_get_image_is_depth")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageIsDepth(TypeHandle type) =>
            Underlying.Value!.TypeGetImageIsDepth(type);

        [NativeName("spvc_type_get_image_is_storage")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageIsStorage(TypeHandle type) =>
            Underlying.Value!.TypeGetImageIsStorage(type);

        [NativeName("spvc_type_get_image_multisampled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte TypeGetImageMultisampled(TypeHandle type) =>
            Underlying.Value!.TypeGetImageMultisampled(type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetImageSampledType(TypeHandle type) =>
            Underlying.Value!.TypeGetImageSampledType(type);

        [NativeName("spvc_type_get_image_storage_format")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeHandle type) =>
            Underlying.Value!.TypeGetImageStorageFormat(type);

        [NativeName("spvc_type_get_member_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetMemberType(TypeHandle type, uint index) =>
            Underlying.Value!.TypeGetMemberType(type, index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetNumArrayDimensions(TypeHandle type) =>
            Underlying.Value!.TypeGetNumArrayDimensions(type);

        [NativeName("spvc_type_get_num_member_types")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetNumMemberTypes(TypeHandle type) =>
            Underlying.Value!.TypeGetNumMemberTypes(type);

        [NativeName("spvc_type_get_storage_class")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeHandle type) =>
            Underlying.Value!.TypeGetStorageClass(type);

        [NativeName("spvc_type_get_vector_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint TypeGetVectorSize(TypeHandle type) =>
            Underlying.Value!.TypeGetVectorSize(type);
    }

    [NativeName("SPVC_C_API_VERSION_MAJOR")]
    public const int CApiVersionMajor = 0;

    [NativeName("SPVC_C_API_VERSION_MINOR")]
    public const int CApiVersionMinor = 70;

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
    Result ISpvCross.CompilerAddHeaderLine(CompilerHandle compiler, sbyte* line) =>
        (
            (delegate* unmanaged<CompilerHandle, sbyte*, Result>)(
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
    public static Result CompilerAddHeaderLine(CompilerHandle compiler, sbyte* line) =>
        DllImport.CompilerAddHeaderLine(compiler, line);

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerAddHeaderLine(CompilerHandle compiler, Ref<sbyte> line)
    {
        fixed (sbyte* __dsl_line = line)
        {
            return (Result)((ISpvCross)this).CompilerAddHeaderLine(compiler, __dsl_line);
        }
    }

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerAddHeaderLine(CompilerHandle compiler, Ref<sbyte> line) =>
        DllImport.CompilerAddHeaderLine(compiler, line);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerBufferGetHlslCounterBuffer(
        CompilerHandle compiler,
        uint id,
        uint* counter_id
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint*, byte>)(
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
        CompilerHandle compiler,
        uint id,
        uint* counter_id
    ) => DllImport.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerBufferGetHlslCounterBuffer(
        CompilerHandle compiler,
        uint id,
        Ref<uint> counter_id
    )
    {
        fixed (uint* __dsl_counter_id = counter_id)
        {
            return (byte)
                ((ISpvCross)this).CompilerBufferGetHlslCounterBuffer(
                    compiler,
                    id,
                    __dsl_counter_id
                );
        }
    }

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte CompilerBufferGetHlslCounterBuffer(
        CompilerHandle compiler,
        uint id,
        Ref<uint> counter_id
    ) => DllImport.CompilerBufferGetHlslCounterBuffer(compiler, id, counter_id);

    [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerBufferIsHlslCounterBuffer(CompilerHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, byte>)(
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
    public static byte CompilerBufferIsHlslCounterBuffer(CompilerHandle compiler, uint id) =>
        DllImport.CompilerBufferIsHlslCounterBuffer(compiler, id);

    [NativeName("spvc_compiler_build_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerBuildCombinedImageSamplers(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, Result>)(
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
    public static Result CompilerBuildCombinedImageSamplers(CompilerHandle compiler) =>
        DllImport.CompilerBuildCombinedImageSamplers(compiler);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerBuildDummySamplerForCombinedImages(
        CompilerHandle compiler,
        uint* id
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint*, Result>)(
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
        CompilerHandle compiler,
        uint* id
    ) => DllImport.CompilerBuildDummySamplerForCombinedImages(compiler, id);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerBuildDummySamplerForCombinedImages(
        CompilerHandle compiler,
        Ref<uint> id
    )
    {
        fixed (uint* __dsl_id = id)
        {
            return (Result)
                ((ISpvCross)this).CompilerBuildDummySamplerForCombinedImages(compiler, __dsl_id);
        }
    }

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerBuildDummySamplerForCombinedImages(
        CompilerHandle compiler,
        Ref<uint> id
    ) => DllImport.CompilerBuildDummySamplerForCombinedImages(compiler, id);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerCompile(CompilerHandle compiler, sbyte** source) =>
        (
            (delegate* unmanaged<CompilerHandle, sbyte**, Result>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction("spvc_compiler_compile", "spirv-cross")
            )
        )(compiler, source);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerCompile(CompilerHandle compiler, sbyte** source) =>
        DllImport.CompilerCompile(compiler, source);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerCompile(CompilerHandle compiler, Ref2D<sbyte> source)
    {
        fixed (sbyte** __dsl_source = source)
        {
            return (Result)((ISpvCross)this).CompilerCompile(compiler, __dsl_source);
        }
    }

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerCompile(CompilerHandle compiler, Ref2D<sbyte> source) =>
        DllImport.CompilerCompile(compiler, source);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerCreateCompilerOptions(
        CompilerHandle compiler,
        CompilerOptionsHandle* options
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, CompilerOptionsHandle*, Result>)(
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
        CompilerHandle compiler,
        CompilerOptionsHandle* options
    ) => DllImport.CompilerCreateCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerCreateCompilerOptions(
        CompilerHandle compiler,
        Ref<CompilerOptionsHandle> options
    )
    {
        fixed (CompilerOptionsHandle* __dsl_options = options)
        {
            return (Result)((ISpvCross)this).CompilerCreateCompilerOptions(compiler, __dsl_options);
        }
    }

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerCreateCompilerOptions(
        CompilerHandle compiler,
        Ref<CompilerOptionsHandle> options
    ) => DllImport.CompilerCreateCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerCreateShaderResources(
        CompilerHandle compiler,
        ResourcesHandle* resources
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, ResourcesHandle*, Result>)(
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
        CompilerHandle compiler,
        ResourcesHandle* resources
    ) => DllImport.CompilerCreateShaderResources(compiler, resources);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerCreateShaderResources(
        CompilerHandle compiler,
        Ref<ResourcesHandle> resources
    )
    {
        fixed (ResourcesHandle* __dsl_resources = resources)
        {
            return (Result)
                ((ISpvCross)this).CompilerCreateShaderResources(compiler, __dsl_resources);
        }
    }

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerCreateShaderResources(
        CompilerHandle compiler,
        Ref<ResourcesHandle> resources
    ) => DllImport.CompilerCreateShaderResources(compiler, resources);

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerCreateShaderResourcesForActiveVariables(
        CompilerHandle compiler,
        ResourcesHandle* resources,
        SetHandle active
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, ResourcesHandle*, SetHandle, Result>)(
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
        CompilerHandle compiler,
        ResourcesHandle* resources,
        SetHandle active
    ) => DllImport.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerCreateShaderResourcesForActiveVariables(
        CompilerHandle compiler,
        Ref<ResourcesHandle> resources,
        SetHandle active
    )
    {
        fixed (ResourcesHandle* __dsl_resources = resources)
        {
            return (Result)
                ((ISpvCross)this).CompilerCreateShaderResourcesForActiveVariables(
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
        CompilerHandle compiler,
        Ref<ResourcesHandle> resources,
        SetHandle active
    ) => DllImport.CompilerCreateShaderResourcesForActiveVariables(compiler, resources, active);

    [NativeName("spvc_compiler_flatten_buffer_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerFlattenBufferBlock(CompilerHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Result>)(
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
    public static Result CompilerFlattenBufferBlock(CompilerHandle compiler, uint id) =>
        DllImport.CompilerFlattenBufferBlock(compiler, id);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetActiveBufferRanges(
        CompilerHandle compiler,
        uint id,
        BufferRange** ranges,
        nuint* num_ranges
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, BufferRange**, nuint*, Result>)(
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
        CompilerHandle compiler,
        uint id,
        BufferRange** ranges,
        nuint* num_ranges
    ) => DllImport.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetActiveBufferRanges(
        CompilerHandle compiler,
        uint id,
        Ref2D<BufferRange> ranges,
        Ref<nuint> num_ranges
    )
    {
        fixed (nuint* __dsl_num_ranges = num_ranges)
        fixed (BufferRange** __dsl_ranges = ranges)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetActiveBufferRanges(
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
        CompilerHandle compiler,
        uint id,
        Ref2D<BufferRange> ranges,
        Ref<nuint> num_ranges
    ) => DllImport.CompilerGetActiveBufferRanges(compiler, id, ranges, num_ranges);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetActiveInterfaceVariables(CompilerHandle compiler, SetHandle* set) =>
        (
            (delegate* unmanaged<CompilerHandle, SetHandle*, Result>)(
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
        CompilerHandle compiler,
        SetHandle* set
    ) => DllImport.CompilerGetActiveInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetActiveInterfaceVariables(
        CompilerHandle compiler,
        Ref<SetHandle> set
    )
    {
        fixed (SetHandle* __dsl_set = set)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetActiveInterfaceVariables(compiler, __dsl_set);
        }
    }

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerGetActiveInterfaceVariables(
        CompilerHandle compiler,
        Ref<SetHandle> set
    ) => DllImport.CompilerGetActiveInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerGetBinaryOffsetForDecoration(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint* word_offset
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Silk.NET.SPIRV.Decoration, uint*, byte>)(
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint* word_offset
    ) => DllImport.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerGetBinaryOffsetForDecoration(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<uint> word_offset
    )
    {
        fixed (uint* __dsl_word_offset = word_offset)
        {
            return (byte)
                ((ISpvCross)this).CompilerGetBinaryOffsetForDecoration(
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<uint> word_offset
    ) => DllImport.CompilerGetBinaryOffsetForDecoration(compiler, id, decoration, word_offset);

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetBufferBlockDecorations(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration** decorations,
        nuint* num_decorations
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration** decorations,
        nuint* num_decorations
    ) => DllImport.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetBufferBlockDecorations(
        CompilerHandle compiler,
        uint id,
        Ref2D<Silk.NET.SPIRV.Decoration> decorations,
        Ref<nuint> num_decorations
    )
    {
        fixed (nuint* __dsl_num_decorations = num_decorations)
        fixed (Silk.NET.SPIRV.Decoration** __dsl_decorations = decorations)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetBufferBlockDecorations(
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
        CompilerHandle compiler,
        uint id,
        Ref2D<Silk.NET.SPIRV.Decoration> decorations,
        Ref<nuint> num_decorations
    ) => DllImport.CompilerGetBufferBlockDecorations(compiler, id, decorations, num_decorations);

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.CompilerGetCleansedEntryPointName(
        CompilerHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, sbyte*, Silk.NET.SPIRV.ExecutionMode, sbyte*>)(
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
        CompilerHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerGetCleansedEntryPointName(compiler, name, model);

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.CompilerGetCleansedEntryPointName(
        CompilerHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    )
    {
        fixed (sbyte* __dsl_name = name)
        {
            return (sbyte*)
                ((ISpvCross)this).CompilerGetCleansedEntryPointName(compiler, __dsl_name, model);
        }
    }

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetCleansedEntryPointName(
        CompilerHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerGetCleansedEntryPointName(compiler, name, model);

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetCombinedImageSamplers(
        CompilerHandle compiler,
        CombinedImageSampler** samplers,
        nuint* num_samplers
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, CombinedImageSampler**, nuint*, Result>)(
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
        CompilerHandle compiler,
        CombinedImageSampler** samplers,
        nuint* num_samplers
    ) => DllImport.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetCombinedImageSamplers(
        CompilerHandle compiler,
        Ref2D<CombinedImageSampler> samplers,
        Ref<nuint> num_samplers
    )
    {
        fixed (nuint* __dsl_num_samplers = num_samplers)
        fixed (CombinedImageSampler** __dsl_samplers = samplers)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetCombinedImageSamplers(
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
        CompilerHandle compiler,
        Ref2D<CombinedImageSampler> samplers,
        Ref<nuint> num_samplers
    ) => DllImport.CompilerGetCombinedImageSamplers(compiler, samplers, num_samplers);

    [NativeName("spvc_compiler_get_constant_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ConstantHandle ISpvCross.CompilerGetConstantHandle(CompilerHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, ConstantHandle>)(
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
    public static ConstantHandle CompilerGetConstantHandle(CompilerHandle compiler, uint id) =>
        DllImport.CompilerGetConstantHandle(compiler, id);

    [NativeName("spvc_compiler_get_current_id_bound")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.CompilerGetCurrentIdBound(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, uint>)(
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
    public static uint CompilerGetCurrentIdBound(CompilerHandle compiler) =>
        DllImport.CompilerGetCurrentIdBound(compiler);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredCapabilities(
        CompilerHandle compiler,
        Silk.NET.SPIRV.Capability** capabilities,
        nuint* num_capabilities
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.Capability**, nuint*, Result>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.Capability** capabilities,
        nuint* num_capabilities
    ) => DllImport.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredCapabilities(
        CompilerHandle compiler,
        Ref2D<Silk.NET.SPIRV.Capability> capabilities,
        Ref<nuint> num_capabilities
    )
    {
        fixed (nuint* __dsl_num_capabilities = num_capabilities)
        fixed (Silk.NET.SPIRV.Capability** __dsl_capabilities = capabilities)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetDeclaredCapabilities(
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
        CompilerHandle compiler,
        Ref2D<Silk.NET.SPIRV.Capability> capabilities,
        Ref<nuint> num_capabilities
    ) => DllImport.CompilerGetDeclaredCapabilities(compiler, capabilities, num_capabilities);

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredExtensions(
        CompilerHandle compiler,
        sbyte*** extensions,
        nuint* num_extensions
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, sbyte***, nuint*, Result>)(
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
        CompilerHandle compiler,
        sbyte*** extensions,
        nuint* num_extensions
    ) => DllImport.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredExtensions(
        CompilerHandle compiler,
        Ref3D<sbyte> extensions,
        Ref<nuint> num_extensions
    )
    {
        fixed (nuint* __dsl_num_extensions = num_extensions)
        fixed (sbyte*** __dsl_extensions = extensions)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetDeclaredExtensions(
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
        CompilerHandle compiler,
        Ref3D<sbyte> extensions,
        Ref<nuint> num_extensions
    ) => DllImport.CompilerGetDeclaredExtensions(compiler, extensions, num_extensions);

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredStructMemberSize(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, TypeHandle, uint, nuint*, Result>)(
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
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        nuint* size
    ) => DllImport.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredStructMemberSize(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetDeclaredStructMemberSize(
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
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        Ref<nuint> size
    ) => DllImport.CompilerGetDeclaredStructMemberSize(compiler, type, index, size);

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredStructSize(
        CompilerHandle compiler,
        TypeHandle struct_type,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, TypeHandle, nuint*, Result>)(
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
        CompilerHandle compiler,
        TypeHandle struct_type,
        nuint* size
    ) => DllImport.CompilerGetDeclaredStructSize(compiler, struct_type, size);

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredStructSize(
        CompilerHandle compiler,
        TypeHandle struct_type,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetDeclaredStructSize(compiler, struct_type, __dsl_size);
        }
    }

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerGetDeclaredStructSize(
        CompilerHandle compiler,
        TypeHandle struct_type,
        Ref<nuint> size
    ) => DllImport.CompilerGetDeclaredStructSize(compiler, struct_type, size);

    [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetDeclaredStructSizeRuntimeArray(
        CompilerHandle compiler,
        TypeHandle struct_type,
        nuint array_size,
        nuint* size
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, TypeHandle, nuint, nuint*, Result>)(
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
        CompilerHandle compiler,
        TypeHandle struct_type,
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
    Result ISpvCross.CompilerGetDeclaredStructSizeRuntimeArray(
        CompilerHandle compiler,
        TypeHandle struct_type,
        nuint array_size,
        Ref<nuint> size
    )
    {
        fixed (nuint* __dsl_size = size)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetDeclaredStructSizeRuntimeArray(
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
        CompilerHandle compiler,
        TypeHandle struct_type,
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
    uint ISpvCross.CompilerGetDecoration(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Silk.NET.SPIRV.Decoration, uint>)(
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.CompilerGetDecorationString(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => (sbyte*)((ISpvCross)this).CompilerGetDecorationStringRaw(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetDecorationString(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetDecorationString(compiler, id, decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.CompilerGetDecorationStringRaw(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Silk.NET.SPIRV.Decoration, sbyte*>)(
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetDecorationStringRaw(compiler, id, decoration);

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetEntryPoints(
        CompilerHandle compiler,
        EntryPoint** entry_points,
        nuint* num_entry_points
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, EntryPoint**, nuint*, Result>)(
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
        CompilerHandle compiler,
        EntryPoint** entry_points,
        nuint* num_entry_points
    ) => DllImport.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetEntryPoints(
        CompilerHandle compiler,
        Ref2D<EntryPoint> entry_points,
        Ref<nuint> num_entry_points
    )
    {
        fixed (nuint* __dsl_num_entry_points = num_entry_points)
        fixed (EntryPoint** __dsl_entry_points = entry_points)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetEntryPoints(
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
        CompilerHandle compiler,
        Ref2D<EntryPoint> entry_points,
        Ref<nuint> num_entry_points
    ) => DllImport.CompilerGetEntryPoints(compiler, entry_points, num_entry_points);

    [NativeName("spvc_compiler_get_execution_mode_argument")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.CompilerGetExecutionModeArgument(
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.ExecutionModel, uint>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) => DllImport.CompilerGetExecutionModeArgument(compiler, mode);

    [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.CompilerGetExecutionModeArgumentByIndex(
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint index
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.ExecutionModel, uint, uint>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint index
    ) => DllImport.CompilerGetExecutionModeArgumentByIndex(compiler, mode, index);

    [NativeName("spvc_compiler_get_execution_model")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.ExecutionMode ISpvCross.CompilerGetExecutionModel(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.ExecutionMode>)(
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
    public static Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(CompilerHandle compiler) =>
        DllImport.CompilerGetExecutionModel(compiler);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetExecutionModes(
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel** modes,
        nuint* num_modes
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.ExecutionModel**, nuint*, Result>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel** modes,
        nuint* num_modes
    ) => DllImport.CompilerGetExecutionModes(compiler, modes, num_modes);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetExecutionModes(
        CompilerHandle compiler,
        Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
        Ref<nuint> num_modes
    )
    {
        fixed (nuint* __dsl_num_modes = num_modes)
        fixed (Silk.NET.SPIRV.ExecutionModel** __dsl_modes = modes)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetExecutionModes(compiler, __dsl_modes, __dsl_num_modes);
        }
    }

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerGetExecutionModes(
        CompilerHandle compiler,
        Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
        Ref<nuint> num_modes
    ) => DllImport.CompilerGetExecutionModes(compiler, modes, num_modes);

    [NativeName("spvc_compiler_get_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.CompilerGetMemberDecoration(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, Silk.NET.SPIRV.Decoration, uint>)(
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
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.CompilerGetMemberDecorationString(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (sbyte*)
            ((ISpvCross)this).CompilerGetMemberDecorationStringRaw(
                compiler,
                id,
                member_index,
                decoration
            );

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetMemberDecorationString(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetMemberDecorationString(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.CompilerGetMemberDecorationStringRaw(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, Silk.NET.SPIRV.Decoration, sbyte*>)(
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
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerGetMemberDecorationStringRaw(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.CompilerGetMemberName(
        CompilerHandle compiler,
        uint id,
        uint member_index
    ) => (sbyte*)((ISpvCross)this).CompilerGetMemberNameRaw(compiler, id, member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetMemberName(
        CompilerHandle compiler,
        uint id,
        uint member_index
    ) => DllImport.CompilerGetMemberName(compiler, id, member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.CompilerGetMemberNameRaw(
        CompilerHandle compiler,
        uint id,
        uint member_index
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, sbyte*>)(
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
        CompilerHandle compiler,
        uint id,
        uint member_index
    ) => DllImport.CompilerGetMemberNameRaw(compiler, id, member_index);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.CompilerGetName(CompilerHandle compiler, uint id) =>
        (sbyte*)((ISpvCross)this).CompilerGetNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetName(CompilerHandle compiler, uint id) =>
        DllImport.CompilerGetName(compiler, id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.CompilerGetNameRaw(CompilerHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, sbyte*>)(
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
    public static sbyte* CompilerGetNameRaw(CompilerHandle compiler, uint id) =>
        DllImport.CompilerGetNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_num_required_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    nuint ISpvCross.CompilerGetNumRequiredExtensions(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, nuint>)(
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
    public static nuint CompilerGetNumRequiredExtensions(CompilerHandle compiler) =>
        DllImport.CompilerGetNumRequiredExtensions(compiler);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.CompilerGetRemappedDeclaredBlockName(CompilerHandle compiler, uint id) =>
        (sbyte*)((ISpvCross)this).CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
        CompilerHandle compiler,
        uint id
    ) => DllImport.CompilerGetRemappedDeclaredBlockName(compiler, id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.CompilerGetRemappedDeclaredBlockNameRaw(CompilerHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, sbyte*>)(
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
        CompilerHandle compiler,
        uint id
    ) => DllImport.CompilerGetRemappedDeclaredBlockNameRaw(compiler, id);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.CompilerGetRequiredExtension(CompilerHandle compiler, nuint index) =>
        (sbyte*)((ISpvCross)this).CompilerGetRequiredExtensionRaw(compiler, index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerGetRequiredExtension(CompilerHandle compiler, nuint index) =>
        DllImport.CompilerGetRequiredExtension(compiler, index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.CompilerGetRequiredExtensionRaw(CompilerHandle compiler, nuint index) =>
        (
            (delegate* unmanaged<CompilerHandle, nuint, sbyte*>)(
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
    public static sbyte* CompilerGetRequiredExtensionRaw(CompilerHandle compiler, nuint index) =>
        DllImport.CompilerGetRequiredExtensionRaw(compiler, index);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetSpecializationConstants(
        CompilerHandle compiler,
        SpecializationConstant** constants,
        nuint* num_constants
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, SpecializationConstant**, nuint*, Result>)(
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
        CompilerHandle compiler,
        SpecializationConstant** constants,
        nuint* num_constants
    ) => DllImport.CompilerGetSpecializationConstants(compiler, constants, num_constants);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerGetSpecializationConstants(
        CompilerHandle compiler,
        Ref2D<SpecializationConstant> constants,
        Ref<nuint> num_constants
    )
    {
        fixed (nuint* __dsl_num_constants = num_constants)
        fixed (SpecializationConstant** __dsl_constants = constants)
        {
            return (Result)
                ((ISpvCross)this).CompilerGetSpecializationConstants(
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
        CompilerHandle compiler,
        Ref2D<SpecializationConstant> constants,
        Ref<nuint> num_constants
    ) => DllImport.CompilerGetSpecializationConstants(compiler, constants, num_constants);

    [NativeName("spvc_compiler_get_type_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    TypeHandle ISpvCross.CompilerGetTypeHandle(CompilerHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, TypeHandle>)(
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
    public static TypeHandle CompilerGetTypeHandle(CompilerHandle compiler, uint id) =>
        DllImport.CompilerGetTypeHandle(compiler, id);

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.CompilerGetWorkGroupSizeSpecializationConstants(
        CompilerHandle compiler,
        SpecializationConstant* x,
        SpecializationConstant* y,
        SpecializationConstant* z
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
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
    uint ISpvCross.CompilerGetWorkGroupSizeSpecializationConstants(
        CompilerHandle compiler,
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
                ((ISpvCross)this).CompilerGetWorkGroupSizeSpecializationConstants(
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
        CompilerHandle compiler,
        Ref<SpecializationConstant> x,
        Ref<SpecializationConstant> y,
        Ref<SpecializationConstant> z
    ) => DllImport.CompilerGetWorkGroupSizeSpecializationConstants(compiler, x, y, z);

    [NativeName("spvc_compiler_has_active_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerHasActiveBuiltin(
        CompilerHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin,
        Silk.NET.SPIRV.StorageClass storage
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin,
        Silk.NET.SPIRV.StorageClass storage
    ) => DllImport.CompilerHasActiveBuiltin(compiler, builtin, storage);

    [NativeName("spvc_compiler_has_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerHasDecoration(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Silk.NET.SPIRV.Decoration, byte>)(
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerHasDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_has_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerHasMemberDecoration(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, Silk.NET.SPIRV.Decoration, byte>)(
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
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerHasMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerHlslAddResourceBinding(
        CompilerHandle compiler,
        HlslResourceBinding* binding
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, HlslResourceBinding*, Result>)(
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
        CompilerHandle compiler,
        HlslResourceBinding* binding
    ) => DllImport.CompilerHlslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerHlslAddResourceBinding(
        CompilerHandle compiler,
        Ref<HlslResourceBinding> binding
    )
    {
        fixed (HlslResourceBinding* __dsl_binding = binding)
        {
            return (Result)
                ((ISpvCross)this).CompilerHlslAddResourceBinding(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerHlslAddResourceBinding(
        CompilerHandle compiler,
        Ref<HlslResourceBinding> binding
    ) => DllImport.CompilerHlslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerHlslAddVertexAttributeRemap(
        CompilerHandle compiler,
        HlslVertexAttributeRemap* remap,
        nuint remaps
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, HlslVertexAttributeRemap*, nuint, Result>)(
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
        CompilerHandle compiler,
        HlslVertexAttributeRemap* remap,
        nuint remaps
    ) => DllImport.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerHlslAddVertexAttributeRemap(
        CompilerHandle compiler,
        Ref<HlslVertexAttributeRemap> remap,
        nuint remaps
    )
    {
        fixed (HlslVertexAttributeRemap* __dsl_remap = remap)
        {
            return (Result)
                ((ISpvCross)this).CompilerHlslAddVertexAttributeRemap(
                    compiler,
                    __dsl_remap,
                    remaps
                );
        }
    }

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerHlslAddVertexAttributeRemap(
        CompilerHandle compiler,
        Ref<HlslVertexAttributeRemap> remap,
        nuint remaps
    ) => DllImport.CompilerHlslAddVertexAttributeRemap(compiler, remap, remaps);

    [NativeName("spvc_compiler_hlsl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerHlslIsResourceUsed(
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.ExecutionMode, uint, uint, byte>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    ) => DllImport.CompilerHlslIsResourceUsed(compiler, model, set, binding);

    [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.CompilerHlslRemapNumWorkgroupsBuiltin(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, uint>)(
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
    public static uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerHandle compiler) =>
        DllImport.CompilerHlslRemapNumWorkgroupsBuiltin(compiler);

    [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerHlslSetResourceBindingFlags(CompilerHandle compiler, uint flags) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Result>)(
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
    public static Result CompilerHlslSetResourceBindingFlags(CompilerHandle compiler, uint flags) =>
        DllImport.CompilerHlslSetResourceBindingFlags(compiler, flags);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerHlslSetRootConstantsLayout(
        CompilerHandle compiler,
        HlslRootConstants* constant_info,
        nuint count
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, HlslRootConstants*, nuint, Result>)(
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
        CompilerHandle compiler,
        HlslRootConstants* constant_info,
        nuint count
    ) => DllImport.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerHlslSetRootConstantsLayout(
        CompilerHandle compiler,
        Ref<HlslRootConstants> constant_info,
        nuint count
    )
    {
        fixed (HlslRootConstants* __dsl_constant_info = constant_info)
        {
            return (Result)
                ((ISpvCross)this).CompilerHlslSetRootConstantsLayout(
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
        CompilerHandle compiler,
        Ref<HlslRootConstants> constant_info,
        nuint count
    ) => DllImport.CompilerHlslSetRootConstantsLayout(compiler, constant_info, count);

    [NativeName("spvc_compiler_install_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerInstallCompilerOptions(
        CompilerHandle compiler,
        CompilerOptionsHandle options
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, CompilerOptionsHandle, Result>)(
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
        CompilerHandle compiler,
        CompilerOptionsHandle options
    ) => DllImport.CompilerInstallCompilerOptions(compiler, options);

    [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMaskStageOutputByBuiltin(
        CompilerHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.BuiltIn, Result>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin
    ) => DllImport.CompilerMaskStageOutputByBuiltin(compiler, builtin);

    [NativeName("spvc_compiler_mask_stage_output_by_location")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMaskStageOutputByLocation(
        CompilerHandle compiler,
        uint location,
        uint component
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, Result>)(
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
        CompilerHandle compiler,
        uint location,
        uint component
    ) => DllImport.CompilerMaskStageOutputByLocation(compiler, location, component);

    [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddDiscreteDescriptorSet(CompilerHandle compiler, uint desc_set) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Result>)(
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
        CompilerHandle compiler,
        uint desc_set
    ) => DllImport.CompilerMslAddDiscreteDescriptorSet(compiler, desc_set);

    [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddDynamicBuffer(
        CompilerHandle compiler,
        uint desc_set,
        uint binding,
        uint index
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, uint, Result>)(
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
        CompilerHandle compiler,
        uint desc_set,
        uint binding,
        uint index
    ) => DllImport.CompilerMslAddDynamicBuffer(compiler, desc_set, binding, index);

    [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddInlineUniformBlock(
        CompilerHandle compiler,
        uint desc_set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, Result>)(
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
        CompilerHandle compiler,
        uint desc_set,
        uint binding
    ) => DllImport.CompilerMslAddInlineUniformBlock(compiler, desc_set, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddResourceBinding(
        CompilerHandle compiler,
        MslResourceBinding* binding
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, MslResourceBinding*, Result>)(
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
        CompilerHandle compiler,
        MslResourceBinding* binding
    ) => DllImport.CompilerMslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddResourceBinding(
        CompilerHandle compiler,
        Ref<MslResourceBinding> binding
    )
    {
        fixed (MslResourceBinding* __dsl_binding = binding)
        {
            return (Result)((ISpvCross)this).CompilerMslAddResourceBinding(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddResourceBinding(
        CompilerHandle compiler,
        Ref<MslResourceBinding> binding
    ) => DllImport.CompilerMslAddResourceBinding(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddResourceBinding2(
        CompilerHandle compiler,
        MslResourceBinding2* binding
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, MslResourceBinding2*, Result>)(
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
        CompilerHandle compiler,
        MslResourceBinding2* binding
    ) => DllImport.CompilerMslAddResourceBinding2(compiler, binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddResourceBinding2(
        CompilerHandle compiler,
        Ref<MslResourceBinding2> binding
    )
    {
        fixed (MslResourceBinding2* __dsl_binding = binding)
        {
            return (Result)
                ((ISpvCross)this).CompilerMslAddResourceBinding2(compiler, __dsl_binding);
        }
    }

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddResourceBinding2(
        CompilerHandle compiler,
        Ref<MslResourceBinding2> binding
    ) => DllImport.CompilerMslAddResourceBinding2(compiler, binding);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddShaderInput(
        CompilerHandle compiler,
        MslShaderInterfaceVar* input
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, MslShaderInterfaceVar*, Result>)(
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
        CompilerHandle compiler,
        MslShaderInterfaceVar* input
    ) => DllImport.CompilerMslAddShaderInput(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddShaderInput(
        CompilerHandle compiler,
        Ref<MslShaderInterfaceVar> input
    )
    {
        fixed (MslShaderInterfaceVar* __dsl_input = input)
        {
            return (Result)((ISpvCross)this).CompilerMslAddShaderInput(compiler, __dsl_input);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddShaderInput(
        CompilerHandle compiler,
        Ref<MslShaderInterfaceVar> input
    ) => DllImport.CompilerMslAddShaderInput(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddShaderInput2(
        CompilerHandle compiler,
        MslShaderInterfaceVar2* input
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, MslShaderInterfaceVar2*, Result>)(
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
        CompilerHandle compiler,
        MslShaderInterfaceVar2* input
    ) => DllImport.CompilerMslAddShaderInput2(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddShaderInput2(
        CompilerHandle compiler,
        Ref<MslShaderInterfaceVar2> input
    )
    {
        fixed (MslShaderInterfaceVar2* __dsl_input = input)
        {
            return (Result)((ISpvCross)this).CompilerMslAddShaderInput2(compiler, __dsl_input);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddShaderInput2(
        CompilerHandle compiler,
        Ref<MslShaderInterfaceVar2> input
    ) => DllImport.CompilerMslAddShaderInput2(compiler, input);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddShaderOutput(
        CompilerHandle compiler,
        MslShaderInterfaceVar* output
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, MslShaderInterfaceVar*, Result>)(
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
        CompilerHandle compiler,
        MslShaderInterfaceVar* output
    ) => DllImport.CompilerMslAddShaderOutput(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddShaderOutput(
        CompilerHandle compiler,
        Ref<MslShaderInterfaceVar> output
    )
    {
        fixed (MslShaderInterfaceVar* __dsl_output = output)
        {
            return (Result)((ISpvCross)this).CompilerMslAddShaderOutput(compiler, __dsl_output);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddShaderOutput(
        CompilerHandle compiler,
        Ref<MslShaderInterfaceVar> output
    ) => DllImport.CompilerMslAddShaderOutput(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddShaderOutput2(
        CompilerHandle compiler,
        MslShaderInterfaceVar2* output
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, MslShaderInterfaceVar2*, Result>)(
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
        CompilerHandle compiler,
        MslShaderInterfaceVar2* output
    ) => DllImport.CompilerMslAddShaderOutput2(compiler, output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddShaderOutput2(
        CompilerHandle compiler,
        Ref<MslShaderInterfaceVar2> output
    )
    {
        fixed (MslShaderInterfaceVar2* __dsl_output = output)
        {
            return (Result)((ISpvCross)this).CompilerMslAddShaderOutput2(compiler, __dsl_output);
        }
    }

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddShaderOutput2(
        CompilerHandle compiler,
        Ref<MslShaderInterfaceVar2> output
    ) => DllImport.CompilerMslAddShaderOutput2(compiler, output);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddVertexAttribute(
        CompilerHandle compiler,
        MslVertexAttribute* attrs
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, MslVertexAttribute*, Result>)(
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
        CompilerHandle compiler,
        MslVertexAttribute* attrs
    ) => DllImport.CompilerMslAddVertexAttribute(compiler, attrs);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslAddVertexAttribute(
        CompilerHandle compiler,
        Ref<MslVertexAttribute> attrs
    )
    {
        fixed (MslVertexAttribute* __dsl_attrs = attrs)
        {
            return (Result)((ISpvCross)this).CompilerMslAddVertexAttribute(compiler, __dsl_attrs);
        }
    }

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslAddVertexAttribute(
        CompilerHandle compiler,
        Ref<MslVertexAttribute> attrs
    ) => DllImport.CompilerMslAddVertexAttribute(compiler, attrs);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.CompilerMslGetAutomaticResourceBinding(CompilerHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint>)(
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
    public static uint CompilerMslGetAutomaticResourceBinding(CompilerHandle compiler, uint id) =>
        DllImport.CompilerMslGetAutomaticResourceBinding(compiler, id);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.CompilerMslGetAutomaticResourceBindingSecondary(
        CompilerHandle compiler,
        uint id
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint>)(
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
        CompilerHandle compiler,
        uint id
    ) => DllImport.CompilerMslGetAutomaticResourceBindingSecondary(compiler, id);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.CompilerMslGetCombinedSamplerSuffix(CompilerHandle compiler) =>
        (sbyte*)((ISpvCross)this).CompilerMslGetCombinedSamplerSuffixRaw(compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerHandle compiler) =>
        DllImport.CompilerMslGetCombinedSamplerSuffix(compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.CompilerMslGetCombinedSamplerSuffixRaw(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, sbyte*>)(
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
    public static sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerHandle compiler) =>
        DllImport.CompilerMslGetCombinedSamplerSuffixRaw(compiler);

    [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslIsRasterizationDisabled(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, byte>)(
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
    public static byte CompilerMslIsRasterizationDisabled(CompilerHandle compiler) =>
        DllImport.CompilerMslIsRasterizationDisabled(compiler);

    [NativeName("spvc_compiler_msl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslIsResourceUsed(
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.ExecutionMode, uint, uint, byte>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    ) => DllImport.CompilerMslIsResourceUsed(compiler, model, set, binding);

    [NativeName("spvc_compiler_msl_is_shader_input_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslIsShaderInputUsed(CompilerHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, byte>)(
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
    public static byte CompilerMslIsShaderInputUsed(CompilerHandle compiler, uint location) =>
        DllImport.CompilerMslIsShaderInputUsed(compiler, location);

    [NativeName("spvc_compiler_msl_is_shader_output_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslIsShaderOutputUsed(CompilerHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, byte>)(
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
    public static byte CompilerMslIsShaderOutputUsed(CompilerHandle compiler, uint location) =>
        DllImport.CompilerMslIsShaderOutputUsed(compiler, location);

    [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslIsVertexAttributeUsed(CompilerHandle compiler, uint location) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, byte>)(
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
    public static byte CompilerMslIsVertexAttributeUsed(CompilerHandle compiler, uint location) =>
        DllImport.CompilerMslIsVertexAttributeUsed(compiler, location);

    [NativeName("spvc_compiler_msl_needs_aux_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslNeedsAuxBuffer(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, byte>)(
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
    public static byte CompilerMslNeedsAuxBuffer(CompilerHandle compiler) =>
        DllImport.CompilerMslNeedsAuxBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslNeedsBufferSizeBuffer(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, byte>)(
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
    public static byte CompilerMslNeedsBufferSizeBuffer(CompilerHandle compiler) =>
        DllImport.CompilerMslNeedsBufferSizeBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslNeedsInputThreadgroupMem(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, byte>)(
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
    public static byte CompilerMslNeedsInputThreadgroupMem(CompilerHandle compiler) =>
        DllImport.CompilerMslNeedsInputThreadgroupMem(compiler);

    [NativeName("spvc_compiler_msl_needs_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslNeedsOutputBuffer(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, byte>)(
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
    public static byte CompilerMslNeedsOutputBuffer(CompilerHandle compiler) =>
        DllImport.CompilerMslNeedsOutputBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslNeedsPatchOutputBuffer(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, byte>)(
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
    public static byte CompilerMslNeedsPatchOutputBuffer(CompilerHandle compiler) =>
        DllImport.CompilerMslNeedsPatchOutputBuffer(compiler);

    [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerMslNeedsSwizzleBuffer(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, byte>)(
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
    public static byte CompilerMslNeedsSwizzleBuffer(CompilerHandle compiler) =>
        DllImport.CompilerMslNeedsSwizzleBuffer(compiler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslRemapConstexprSampler(
        CompilerHandle compiler,
        uint id,
        MslConstexprSampler* sampler
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, MslConstexprSampler*, Result>)(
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
        CompilerHandle compiler,
        uint id,
        MslConstexprSampler* sampler
    ) => DllImport.CompilerMslRemapConstexprSampler(compiler, id, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslRemapConstexprSampler(
        CompilerHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler
    )
    {
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            return (Result)
                ((ISpvCross)this).CompilerMslRemapConstexprSampler(compiler, id, __dsl_sampler);
        }
    }

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslRemapConstexprSampler(
        CompilerHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler
    ) => DllImport.CompilerMslRemapConstexprSampler(compiler, id, sampler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslRemapConstexprSamplerByBinding(
        CompilerHandle compiler,
        uint desc_set,
        uint binding,
        MslConstexprSampler* sampler
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, MslConstexprSampler*, Result>)(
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
        CompilerHandle compiler,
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
    Result ISpvCross.CompilerMslRemapConstexprSamplerByBinding(
        CompilerHandle compiler,
        uint desc_set,
        uint binding,
        Ref<MslConstexprSampler> sampler
    )
    {
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            return (Result)
                ((ISpvCross)this).CompilerMslRemapConstexprSamplerByBinding(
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
        CompilerHandle compiler,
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
    Result ISpvCross.CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CompilerHandle compiler,
        uint desc_set,
        uint binding,
        MslConstexprSampler* sampler,
        MslSamplerYcbcrConversion* conv
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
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
    Result ISpvCross.CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CompilerHandle compiler,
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
                ((ISpvCross)this).CompilerMslRemapConstexprSamplerByBindingYcbcr(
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
        CompilerHandle compiler,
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
    Result ISpvCross.CompilerMslRemapConstexprSamplerYcbcr(
        CompilerHandle compiler,
        uint id,
        MslConstexprSampler* sampler,
        MslSamplerYcbcrConversion* conv
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
        uint id,
        MslConstexprSampler* sampler,
        MslSamplerYcbcrConversion* conv
    ) => DllImport.CompilerMslRemapConstexprSamplerYcbcr(compiler, id, sampler, conv);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslRemapConstexprSamplerYcbcr(
        CompilerHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler,
        Ref<MslSamplerYcbcrConversion> conv
    )
    {
        fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            return (Result)
                ((ISpvCross)this).CompilerMslRemapConstexprSamplerYcbcr(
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
        CompilerHandle compiler,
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
    Result ISpvCross.CompilerMslSetArgumentBufferDeviceAddressSpace(
        CompilerHandle compiler,
        uint desc_set,
        byte device_address
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, byte, Result>)(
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
        CompilerHandle compiler,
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
    Result ISpvCross.CompilerMslSetCombinedSamplerSuffix(CompilerHandle compiler, sbyte* suffix) =>
        (
            (delegate* unmanaged<CompilerHandle, sbyte*, Result>)(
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
        CompilerHandle compiler,
        sbyte* suffix
    ) => DllImport.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslSetCombinedSamplerSuffix(CompilerHandle compiler, Ref<sbyte> suffix)
    {
        fixed (sbyte* __dsl_suffix = suffix)
        {
            return (Result)
                ((ISpvCross)this).CompilerMslSetCombinedSamplerSuffix(compiler, __dsl_suffix);
        }
    }

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerMslSetCombinedSamplerSuffix(
        CompilerHandle compiler,
        Ref<sbyte> suffix
    ) => DllImport.CompilerMslSetCombinedSamplerSuffix(compiler, suffix);

    [NativeName("spvc_compiler_msl_set_fragment_output_components")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_fragment_output_components")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerMslSetFragmentOutputComponents(
        CompilerHandle compiler,
        uint location,
        uint components
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, Result>)(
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
        CompilerHandle compiler,
        uint location,
        uint components
    ) => DllImport.CompilerMslSetFragmentOutputComponents(compiler, location, components);

    [NativeName("spvc_compiler_options_set_bool")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerOptionsSetBool(
        CompilerOptionsHandle options,
        CompilerOption option,
        byte value
    ) =>
        (
            (delegate* unmanaged<CompilerOptionsHandle, CompilerOption, byte, Result>)(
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
        CompilerOptionsHandle options,
        CompilerOption option,
        byte value
    ) => DllImport.CompilerOptionsSetBool(options, option, value);

    [NativeName("spvc_compiler_options_set_uint")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerOptionsSetUint(
        CompilerOptionsHandle options,
        CompilerOption option,
        uint value
    ) =>
        (
            (delegate* unmanaged<CompilerOptionsHandle, CompilerOption, uint, Result>)(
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
        CompilerOptionsHandle options,
        CompilerOption option,
        uint value
    ) => DllImport.CompilerOptionsSetUint(options, option, value);

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerRenameEntryPoint(
        CompilerHandle compiler,
        sbyte* old_name,
        sbyte* new_name,
        Silk.NET.SPIRV.ExecutionMode model
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
        sbyte* old_name,
        sbyte* new_name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerRenameEntryPoint(
        CompilerHandle compiler,
        Ref<sbyte> old_name,
        Ref<sbyte> new_name,
        Silk.NET.SPIRV.ExecutionMode model
    )
    {
        fixed (sbyte* __dsl_new_name = new_name)
        fixed (sbyte* __dsl_old_name = old_name)
        {
            return (Result)
                ((ISpvCross)this).CompilerRenameEntryPoint(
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
        CompilerHandle compiler,
        Ref<sbyte> old_name,
        Ref<sbyte> new_name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerRenameEntryPoint(compiler, old_name, new_name, model);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerRequireExtension(CompilerHandle compiler, sbyte* ext) =>
        (
            (delegate* unmanaged<CompilerHandle, sbyte*, Result>)(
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
    public static Result CompilerRequireExtension(CompilerHandle compiler, sbyte* ext) =>
        DllImport.CompilerRequireExtension(compiler, ext);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerRequireExtension(CompilerHandle compiler, Ref<sbyte> ext)
    {
        fixed (sbyte* __dsl_ext = ext)
        {
            return (Result)((ISpvCross)this).CompilerRequireExtension(compiler, __dsl_ext);
        }
    }

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerRequireExtension(CompilerHandle compiler, Ref<sbyte> ext) =>
        DllImport.CompilerRequireExtension(compiler, ext);

    [NativeName("spvc_compiler_set_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetDecoration(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Silk.NET.SPIRV.Decoration, uint, void>)(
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    ) => DllImport.CompilerSetDecoration(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetDecorationString(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Silk.NET.SPIRV.Decoration, sbyte*, void>)(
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        sbyte* argument
    ) => DllImport.CompilerSetDecorationString(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetDecorationString(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<sbyte> argument
    )
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ISpvCross)this).CompilerSetDecorationString(compiler, id, decoration, __dsl_argument);
        }
    }

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetDecorationString(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<sbyte> argument
    ) => DllImport.CompilerSetDecorationString(compiler, id, decoration, argument);

    [NativeName("spvc_compiler_set_enabled_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_enabled_interface_variables")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerSetEnabledInterfaceVariables(CompilerHandle compiler, SetHandle set) =>
        (
            (delegate* unmanaged<CompilerHandle, SetHandle, Result>)(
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
        CompilerHandle compiler,
        SetHandle set
    ) => DllImport.CompilerSetEnabledInterfaceVariables(compiler, set);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerSetEntryPoint(
        CompilerHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, sbyte*, Silk.NET.SPIRV.ExecutionMode, Result>)(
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
        CompilerHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerSetEntryPoint(compiler, name, model);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerSetEntryPoint(
        CompilerHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    )
    {
        fixed (sbyte* __dsl_name = name)
        {
            return (Result)((ISpvCross)this).CompilerSetEntryPoint(compiler, __dsl_name, model);
        }
    }

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerSetEntryPoint(
        CompilerHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    ) => DllImport.CompilerSetEntryPoint(compiler, name, model);

    [NativeName("spvc_compiler_set_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetExecutionMode(
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.ExecutionModel, void>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) => DllImport.CompilerSetExecutionMode(compiler, mode);

    [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode_with_arguments")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetExecutionModeWithArguments(
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint arg0,
        uint arg1,
        uint arg2
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint arg0,
        uint arg1,
        uint arg2
    ) => DllImport.CompilerSetExecutionModeWithArguments(compiler, mode, arg0, arg1, arg2);

    [NativeName("spvc_compiler_set_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetMemberDecoration(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    ) => DllImport.CompilerSetMemberDecoration(compiler, id, member_index, decoration, argument);

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetMemberDecorationString(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<
                CompilerHandle,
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
        CompilerHandle compiler,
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
    void ISpvCross.CompilerSetMemberDecorationString(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<sbyte> argument
    )
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ISpvCross)this).CompilerSetMemberDecorationString(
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
        CompilerHandle compiler,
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
    void ISpvCross.CompilerSetMemberName(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        sbyte* argument
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, sbyte*, void>)(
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
        CompilerHandle compiler,
        uint id,
        uint member_index,
        sbyte* argument
    ) => DllImport.CompilerSetMemberName(compiler, id, member_index, argument);

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetMemberName(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Ref<sbyte> argument
    )
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ISpvCross)this).CompilerSetMemberName(compiler, id, member_index, __dsl_argument);
        }
    }

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetMemberName(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Ref<sbyte> argument
    ) => DllImport.CompilerSetMemberName(compiler, id, member_index, argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetName(CompilerHandle compiler, uint id, sbyte* argument) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, sbyte*, void>)(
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
    public static void CompilerSetName(CompilerHandle compiler, uint id, sbyte* argument) =>
        DllImport.CompilerSetName(compiler, id, argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerSetName(CompilerHandle compiler, uint id, Ref<sbyte> argument)
    {
        fixed (sbyte* __dsl_argument = argument)
        {
            ((ISpvCross)this).CompilerSetName(compiler, id, __dsl_argument);
        }
    }

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CompilerSetName(CompilerHandle compiler, uint id, Ref<sbyte> argument) =>
        DllImport.CompilerSetName(compiler, id, argument);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerTypeStructMemberArrayStride(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        uint* stride
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, TypeHandle, uint, uint*, Result>)(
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
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        uint* stride
    ) => DllImport.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerTypeStructMemberArrayStride(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        Ref<uint> stride
    )
    {
        fixed (uint* __dsl_stride = stride)
        {
            return (Result)
                ((ISpvCross)this).CompilerTypeStructMemberArrayStride(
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
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        Ref<uint> stride
    ) => DllImport.CompilerTypeStructMemberArrayStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerTypeStructMemberMatrixStride(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        uint* stride
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, TypeHandle, uint, uint*, Result>)(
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
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        uint* stride
    ) => DllImport.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerTypeStructMemberMatrixStride(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        Ref<uint> stride
    )
    {
        fixed (uint* __dsl_stride = stride)
        {
            return (Result)
                ((ISpvCross)this).CompilerTypeStructMemberMatrixStride(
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
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        Ref<uint> stride
    ) => DllImport.CompilerTypeStructMemberMatrixStride(compiler, type, index, stride);

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerTypeStructMemberOffset(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        uint* offset
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, TypeHandle, uint, uint*, Result>)(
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
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        uint* offset
    ) => DllImport.CompilerTypeStructMemberOffset(compiler, type, index, offset);

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.CompilerTypeStructMemberOffset(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        Ref<uint> offset
    )
    {
        fixed (uint* __dsl_offset = offset)
        {
            return (Result)
                ((ISpvCross)this).CompilerTypeStructMemberOffset(
                    compiler,
                    type,
                    index,
                    __dsl_offset
                );
        }
    }

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result CompilerTypeStructMemberOffset(
        CompilerHandle compiler,
        TypeHandle type,
        uint index,
        Ref<uint> offset
    ) => DllImport.CompilerTypeStructMemberOffset(compiler, type, index, offset);

    [NativeName("spvc_compiler_unset_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerUnsetDecoration(
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, Silk.NET.SPIRV.Decoration, void>)(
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
        CompilerHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerUnsetDecoration(compiler, id, decoration);

    [NativeName("spvc_compiler_unset_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerUnsetExecutionMode(
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, Silk.NET.SPIRV.ExecutionModel, void>)(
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
        CompilerHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    ) => DllImport.CompilerUnsetExecutionMode(compiler, mode);

    [NativeName("spvc_compiler_unset_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerUnsetMemberDecoration(
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, uint, Silk.NET.SPIRV.Decoration, void>)(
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
        CompilerHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    ) => DllImport.CompilerUnsetMemberDecoration(compiler, id, member_index, decoration);

    [NativeName("spvc_compiler_update_active_builtins")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.CompilerUpdateActiveBuiltins(CompilerHandle compiler) =>
        (
            (delegate* unmanaged<CompilerHandle, void>)(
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
    public static void CompilerUpdateActiveBuiltins(CompilerHandle compiler) =>
        DllImport.CompilerUpdateActiveBuiltins(compiler);

    [NativeName("spvc_compiler_variable_is_depth_or_compare")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.CompilerVariableIsDepthOrCompare(CompilerHandle compiler, uint id) =>
        (
            (delegate* unmanaged<CompilerHandle, uint, byte>)(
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
    public static byte CompilerVariableIsDepthOrCompare(CompilerHandle compiler, uint id) =>
        DllImport.CompilerVariableIsDepthOrCompare(compiler, id);

    [NativeName("spvc_constant_get_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float ISpvCross.ConstantGetScalarFp16(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, float>)(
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
    public static float ConstantGetScalarFp16(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    float ISpvCross.ConstantGetScalarFp32(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, float>)(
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
    public static float ConstantGetScalarFp32(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    double ISpvCross.ConstantGetScalarFp64(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, double>)(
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
    public static double ConstantGetScalarFp64(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarFp64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ISpvCross.ConstantGetScalarI16(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, int>)(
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
    public static int ConstantGetScalarI16(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ISpvCross.ConstantGetScalarI32(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, int>)(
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
    public static int ConstantGetScalarI32(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    long ISpvCross.ConstantGetScalarI64(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, long>)(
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
    public static long ConstantGetScalarI64(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    int ISpvCross.ConstantGetScalarI8(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, int>)(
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
    public static int ConstantGetScalarI8(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarI8(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.ConstantGetScalarU16(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, uint>)(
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
    public static uint ConstantGetScalarU16(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU16(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.ConstantGetScalarU32(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, uint>)(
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
    public static uint ConstantGetScalarU32(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU32(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ulong ISpvCross.ConstantGetScalarU64(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, ulong>)(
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
    public static ulong ConstantGetScalarU64(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU64(constant, column, row);

    [NativeName("spvc_constant_get_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.ConstantGetScalarU8(ConstantHandle constant, uint column, uint row) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, uint>)(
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
    public static uint ConstantGetScalarU8(ConstantHandle constant, uint column, uint row) =>
        DllImport.ConstantGetScalarU8(constant, column, row);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantGetSubconstants(
        ConstantHandle constant,
        uint** constituents,
        nuint* count
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint**, nuint*, void>)(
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
        ConstantHandle constant,
        uint** constituents,
        nuint* count
    ) => DllImport.ConstantGetSubconstants(constant, constituents, count);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantGetSubconstants(
        ConstantHandle constant,
        Ref2D<uint> constituents,
        Ref<nuint> count
    )
    {
        fixed (nuint* __dsl_count = count)
        fixed (uint** __dsl_constituents = constituents)
        {
            ((ISpvCross)this).ConstantGetSubconstants(constant, __dsl_constituents, __dsl_count);
        }
    }

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ConstantGetSubconstants(
        ConstantHandle constant,
        Ref2D<uint> constituents,
        Ref<nuint> count
    ) => DllImport.ConstantGetSubconstants(constant, constituents, count);

    [NativeName("spvc_constant_get_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.ConstantGetType(ConstantHandle constant) =>
        (
            (delegate* unmanaged<ConstantHandle, uint>)(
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
    public static uint ConstantGetType(ConstantHandle constant) =>
        DllImport.ConstantGetType(constant);

    [NativeName("spvc_constant_set_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarFp16(
        ConstantHandle constant,
        uint column,
        uint row,
        ushort value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, ushort, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        ushort value
    ) => DllImport.ConstantSetScalarFp16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarFp32(
        ConstantHandle constant,
        uint column,
        uint row,
        float value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, float, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        float value
    ) => DllImport.ConstantSetScalarFp32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarFp64(
        ConstantHandle constant,
        uint column,
        uint row,
        double value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, double, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        double value
    ) => DllImport.ConstantSetScalarFp64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarI16(
        ConstantHandle constant,
        uint column,
        uint row,
        short value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, short, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        short value
    ) => DllImport.ConstantSetScalarI16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarI32(
        ConstantHandle constant,
        uint column,
        uint row,
        int value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, int, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        int value
    ) => DllImport.ConstantSetScalarI32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarI64(
        ConstantHandle constant,
        uint column,
        uint row,
        long value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, long, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        long value
    ) => DllImport.ConstantSetScalarI64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarI8(
        ConstantHandle constant,
        uint column,
        uint row,
        sbyte value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, sbyte, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        sbyte value
    ) => DllImport.ConstantSetScalarI8(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarU16(
        ConstantHandle constant,
        uint column,
        uint row,
        ushort value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, ushort, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        ushort value
    ) => DllImport.ConstantSetScalarU16(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarU32(
        ConstantHandle constant,
        uint column,
        uint row,
        uint value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, uint, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        uint value
    ) => DllImport.ConstantSetScalarU32(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarU64(
        ConstantHandle constant,
        uint column,
        uint row,
        ulong value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, ulong, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        ulong value
    ) => DllImport.ConstantSetScalarU64(constant, column, row, value);

    [NativeName("spvc_constant_set_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ConstantSetScalarU8(
        ConstantHandle constant,
        uint column,
        uint row,
        byte value
    ) =>
        (
            (delegate* unmanaged<ConstantHandle, uint, uint, byte, void>)(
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
        ConstantHandle constant,
        uint column,
        uint row,
        byte value
    ) => DllImport.ConstantSetScalarU8(constant, column, row, value);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.ContextCreate(ContextHandle* context) =>
        (
            (delegate* unmanaged<ContextHandle*, Result>)(
                _slots[129] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[129] = nativeContext.LoadFunction("spvc_context_create", "spirv-cross")
            )
        )(context);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ContextCreate(ContextHandle* context) => DllImport.ContextCreate(context);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.ContextCreate(Ref<ContextHandle> context)
    {
        fixed (ContextHandle* __dsl_context = context)
        {
            return (Result)((ISpvCross)this).ContextCreate(__dsl_context);
        }
    }

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ContextCreate(Ref<ContextHandle> context) =>
        DllImport.ContextCreate(context);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.ContextCreateCompiler(
        ContextHandle context,
        Backend backend,
        ParsedIrHandle parsed_ir,
        CaptureMode mode,
        CompilerHandle* compiler
    ) =>
        (
            (delegate* unmanaged<
                ContextHandle,
                Backend,
                ParsedIrHandle,
                CaptureMode,
                CompilerHandle*,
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
        ContextHandle context,
        Backend backend,
        ParsedIrHandle parsed_ir,
        CaptureMode mode,
        CompilerHandle* compiler
    ) => DllImport.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.ContextCreateCompiler(
        ContextHandle context,
        Backend backend,
        ParsedIrHandle parsed_ir,
        CaptureMode mode,
        Ref<CompilerHandle> compiler
    )
    {
        fixed (CompilerHandle* __dsl_compiler = compiler)
        {
            return (Result)
                ((ISpvCross)this).ContextCreateCompiler(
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
        ContextHandle context,
        Backend backend,
        ParsedIrHandle parsed_ir,
        CaptureMode mode,
        Ref<CompilerHandle> compiler
    ) => DllImport.ContextCreateCompiler(context, backend, parsed_ir, mode, compiler);

    [NativeName("spvc_context_destroy")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ContextDestroy(ContextHandle context) =>
        (
            (delegate* unmanaged<ContextHandle, void>)(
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
    public static void ContextDestroy(ContextHandle context) => DllImport.ContextDestroy(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.ContextGetLastErrorString(ContextHandle context) =>
        (sbyte*)((ISpvCross)this).ContextGetLastErrorStringRaw(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> ContextGetLastErrorString(ContextHandle context) =>
        DllImport.ContextGetLastErrorString(context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.ContextGetLastErrorStringRaw(ContextHandle context) =>
        (
            (delegate* unmanaged<ContextHandle, sbyte*>)(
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
    public static sbyte* ContextGetLastErrorStringRaw(ContextHandle context) =>
        DllImport.ContextGetLastErrorStringRaw(context);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.ContextParseSpirv(
        ContextHandle context,
        uint* spirv,
        nuint word_count,
        ParsedIrHandle* parsed_ir
    ) =>
        (
            (delegate* unmanaged<ContextHandle, uint*, nuint, ParsedIrHandle*, Result>)(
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
        ContextHandle context,
        uint* spirv,
        nuint word_count,
        ParsedIrHandle* parsed_ir
    ) => DllImport.ContextParseSpirv(context, spirv, word_count, parsed_ir);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.ContextParseSpirv(
        ContextHandle context,
        Ref<uint> spirv,
        nuint word_count,
        Ref<ParsedIrHandle> parsed_ir
    )
    {
        fixed (ParsedIrHandle* __dsl_parsed_ir = parsed_ir)
        fixed (uint* __dsl_spirv = spirv)
        {
            return (Result)
                ((ISpvCross)this).ContextParseSpirv(
                    context,
                    __dsl_spirv,
                    word_count,
                    __dsl_parsed_ir
                );
        }
    }

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ContextParseSpirv(
        ContextHandle context,
        Ref<uint> spirv,
        nuint word_count,
        Ref<ParsedIrHandle> parsed_ir
    ) => DllImport.ContextParseSpirv(context, spirv, word_count, parsed_ir);

    [NativeName("spvc_context_release_allocations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ContextReleaseAllocations(ContextHandle context) =>
        (
            (delegate* unmanaged<ContextHandle, void>)(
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
    public static void ContextReleaseAllocations(ContextHandle context) =>
        DllImport.ContextReleaseAllocations(context);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ContextSetErrorCallback(
        ContextHandle context,
        ErrorCallback cb,
        void* userdata
    ) =>
        (
            (delegate* unmanaged<ContextHandle, ErrorCallback, void*, void>)(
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
        ContextHandle context,
        ErrorCallback cb,
        void* userdata
    ) => DllImport.ContextSetErrorCallback(context, cb, userdata);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvCross.ContextSetErrorCallback(ContextHandle context, ErrorCallback cb, Ref userdata)
    {
        fixed (void* __dsl_userdata = userdata)
        {
            ((ISpvCross)this).ContextSetErrorCallback(context, cb, __dsl_userdata);
        }
    }

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ContextSetErrorCallback(
        ContextHandle context,
        ErrorCallback cb,
        Ref userdata
    ) => DllImport.ContextSetErrorCallback(context, cb, userdata);

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvCross.GetCommitRevisionAndTimestamp() =>
        (sbyte*)((ISpvCross)this).GetCommitRevisionAndTimestampRaw();

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> GetCommitRevisionAndTimestamp() =>
        DllImport.GetCommitRevisionAndTimestamp();

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvCross.GetCommitRevisionAndTimestampRaw() =>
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
    void ISpvCross.GetVersion(uint* major, uint* minor, uint* patch) =>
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
    void ISpvCross.GetVersion(Ref<uint> major, Ref<uint> minor, Ref<uint> patch)
    {
        fixed (uint* __dsl_patch = patch)
        fixed (uint* __dsl_minor = minor)
        fixed (uint* __dsl_major = major)
        {
            ((ISpvCross)this).GetVersion(__dsl_major, __dsl_minor, __dsl_patch);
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
    void ISpvCross.HlslResourceBindingInit(HlslResourceBinding* binding) =>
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
    void ISpvCross.HlslResourceBindingInit(Ref<HlslResourceBinding> binding)
    {
        fixed (HlslResourceBinding* __dsl_binding = binding)
        {
            ((ISpvCross)this).HlslResourceBindingInit(__dsl_binding);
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
    void ISpvCross.MslConstexprSamplerInit(MslConstexprSampler* sampler) =>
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
    void ISpvCross.MslConstexprSamplerInit(Ref<MslConstexprSampler> sampler)
    {
        fixed (MslConstexprSampler* __dsl_sampler = sampler)
        {
            ((ISpvCross)this).MslConstexprSamplerInit(__dsl_sampler);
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
    uint ISpvCross.MslGetAuxBufferStructVersion() =>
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
    void ISpvCross.MslResourceBindingInit(MslResourceBinding* binding) =>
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
    void ISpvCross.MslResourceBindingInit(Ref<MslResourceBinding> binding)
    {
        fixed (MslResourceBinding* __dsl_binding = binding)
        {
            ((ISpvCross)this).MslResourceBindingInit(__dsl_binding);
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
    void ISpvCross.MslResourceBindingInit2(MslResourceBinding2* binding) =>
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
    void ISpvCross.MslResourceBindingInit2(Ref<MslResourceBinding2> binding)
    {
        fixed (MslResourceBinding2* __dsl_binding = binding)
        {
            ((ISpvCross)this).MslResourceBindingInit2(__dsl_binding);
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
    void ISpvCross.MslSamplerYcbcrConversionInit(MslSamplerYcbcrConversion* conv) =>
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
    void ISpvCross.MslSamplerYcbcrConversionInit(Ref<MslSamplerYcbcrConversion> conv)
    {
        fixed (MslSamplerYcbcrConversion* __dsl_conv = conv)
        {
            ((ISpvCross)this).MslSamplerYcbcrConversionInit(__dsl_conv);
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
    void ISpvCross.MslShaderInputInit(MslShaderInterfaceVar* input) =>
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
    void ISpvCross.MslShaderInputInit(Ref<MslShaderInterfaceVar> input)
    {
        fixed (MslShaderInterfaceVar* __dsl_input = input)
        {
            ((ISpvCross)this).MslShaderInputInit(__dsl_input);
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
    void ISpvCross.MslShaderInterfaceVarInit(MslShaderInterfaceVar* var) =>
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
    void ISpvCross.MslShaderInterfaceVarInit(Ref<MslShaderInterfaceVar> var)
    {
        fixed (MslShaderInterfaceVar* __dsl_var = var)
        {
            ((ISpvCross)this).MslShaderInterfaceVarInit(__dsl_var);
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
    void ISpvCross.MslShaderInterfaceVarInit2(MslShaderInterfaceVar2* var) =>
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
    void ISpvCross.MslShaderInterfaceVarInit2(Ref<MslShaderInterfaceVar2> var)
    {
        fixed (MslShaderInterfaceVar2* __dsl_var = var)
        {
            ((ISpvCross)this).MslShaderInterfaceVarInit2(__dsl_var);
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
    void ISpvCross.MslVertexAttributeInit(MslVertexAttribute* attr) =>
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
    void ISpvCross.MslVertexAttributeInit(Ref<MslVertexAttribute> attr)
    {
        fixed (MslVertexAttribute* __dsl_attr = attr)
        {
            ((ISpvCross)this).MslVertexAttributeInit(__dsl_attr);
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
    Result ISpvCross.ResourcesGetBuiltinResourceListForType(
        ResourcesHandle resources,
        BuiltinResourceType type,
        ReflectedBuiltinResource** resource_list,
        nuint* resource_size
    ) =>
        (
            (delegate* unmanaged<
                ResourcesHandle,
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
        ResourcesHandle resources,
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
    Result ISpvCross.ResourcesGetBuiltinResourceListForType(
        ResourcesHandle resources,
        BuiltinResourceType type,
        Ref2D<ReflectedBuiltinResource> resource_list,
        Ref<nuint> resource_size
    )
    {
        fixed (nuint* __dsl_resource_size = resource_size)
        fixed (ReflectedBuiltinResource** __dsl_resource_list = resource_list)
        {
            return (Result)
                ((ISpvCross)this).ResourcesGetBuiltinResourceListForType(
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
        ResourcesHandle resources,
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
    Result ISpvCross.ResourcesGetResourceListForType(
        ResourcesHandle resources,
        ResourceType type,
        ReflectedResource** resource_list,
        nuint* resource_size
    ) =>
        (
            (delegate* unmanaged<
                ResourcesHandle,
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
        ResourcesHandle resources,
        ResourceType type,
        ReflectedResource** resource_list,
        nuint* resource_size
    ) => DllImport.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvCross.ResourcesGetResourceListForType(
        ResourcesHandle resources,
        ResourceType type,
        Ref2D<ReflectedResource> resource_list,
        Ref<nuint> resource_size
    )
    {
        fixed (nuint* __dsl_resource_size = resource_size)
        fixed (ReflectedResource** __dsl_resource_list = resource_list)
        {
            return (Result)
                ((ISpvCross)this).ResourcesGetResourceListForType(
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
        ResourcesHandle resources,
        ResourceType type,
        Ref2D<ReflectedResource> resource_list,
        Ref<nuint> resource_size
    ) => DllImport.ResourcesGetResourceListForType(resources, type, resource_list, resource_size);

    [NativeName("spvc_type_array_dimension_is_literal")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.TypeArrayDimensionIsLiteral(TypeHandle type, uint dimension) =>
        (
            (delegate* unmanaged<TypeHandle, uint, byte>)(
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
    public static byte TypeArrayDimensionIsLiteral(TypeHandle type, uint dimension) =>
        DllImport.TypeArrayDimensionIsLiteral(type, dimension);

    [NativeName("spvc_type_get_array_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetArrayDimension(TypeHandle type, uint dimension) =>
        (
            (delegate* unmanaged<TypeHandle, uint, uint>)(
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
    public static uint TypeGetArrayDimension(TypeHandle type, uint dimension) =>
        DllImport.TypeGetArrayDimension(type, dimension);

    [NativeName("spvc_type_get_base_type_id")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetBaseTypeId(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, uint>)(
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
    public static uint TypeGetBaseTypeId(TypeHandle type) => DllImport.TypeGetBaseTypeId(type);

    [NativeName("spvc_type_get_basetype")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Basetype ISpvCross.TypeGetBasetype(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, Basetype>)(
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
    public static Basetype TypeGetBasetype(TypeHandle type) => DllImport.TypeGetBasetype(type);

    [NativeName("spvc_type_get_bit_width")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetBitWidth(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, uint>)(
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
    public static uint TypeGetBitWidth(TypeHandle type) => DllImport.TypeGetBitWidth(type);

    [NativeName("spvc_type_get_columns")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetColumns(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, uint>)(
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
    public static uint TypeGetColumns(TypeHandle type) => DllImport.TypeGetColumns(type);

    [NativeName("spvc_type_get_image_access_qualifier")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.AccessQualifier ISpvCross.TypeGetImageAccessQualifier(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, Silk.NET.SPIRV.AccessQualifier>)(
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
    public static Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(TypeHandle type) =>
        DllImport.TypeGetImageAccessQualifier(type);

    [NativeName("spvc_type_get_image_arrayed")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.TypeGetImageArrayed(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, byte>)(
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
    public static byte TypeGetImageArrayed(TypeHandle type) => DllImport.TypeGetImageArrayed(type);

    [NativeName("spvc_type_get_image_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.Dim ISpvCross.TypeGetImageDimension(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, Silk.NET.SPIRV.Dim>)(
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
    public static Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeHandle type) =>
        DllImport.TypeGetImageDimension(type);

    [NativeName("spvc_type_get_image_is_depth")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.TypeGetImageIsDepth(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, byte>)(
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
    public static byte TypeGetImageIsDepth(TypeHandle type) => DllImport.TypeGetImageIsDepth(type);

    [NativeName("spvc_type_get_image_is_storage")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.TypeGetImageIsStorage(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, byte>)(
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
    public static byte TypeGetImageIsStorage(TypeHandle type) =>
        DllImport.TypeGetImageIsStorage(type);

    [NativeName("spvc_type_get_image_multisampled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvCross.TypeGetImageMultisampled(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, byte>)(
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
    public static byte TypeGetImageMultisampled(TypeHandle type) =>
        DllImport.TypeGetImageMultisampled(type);

    [NativeName("spvc_type_get_image_sampled_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetImageSampledType(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, uint>)(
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
    public static uint TypeGetImageSampledType(TypeHandle type) =>
        DllImport.TypeGetImageSampledType(type);

    [NativeName("spvc_type_get_image_storage_format")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.ImageFormat ISpvCross.TypeGetImageStorageFormat(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, Silk.NET.SPIRV.ImageFormat>)(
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
    public static Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeHandle type) =>
        DllImport.TypeGetImageStorageFormat(type);

    [NativeName("spvc_type_get_member_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetMemberType(TypeHandle type, uint index) =>
        (
            (delegate* unmanaged<TypeHandle, uint, uint>)(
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
    public static uint TypeGetMemberType(TypeHandle type, uint index) =>
        DllImport.TypeGetMemberType(type, index);

    [NativeName("spvc_type_get_num_array_dimensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetNumArrayDimensions(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, uint>)(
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
    public static uint TypeGetNumArrayDimensions(TypeHandle type) =>
        DllImport.TypeGetNumArrayDimensions(type);

    [NativeName("spvc_type_get_num_member_types")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetNumMemberTypes(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, uint>)(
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
    public static uint TypeGetNumMemberTypes(TypeHandle type) =>
        DllImport.TypeGetNumMemberTypes(type);

    [NativeName("spvc_type_get_storage_class")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.SPIRV.StorageClass ISpvCross.TypeGetStorageClass(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, Silk.NET.SPIRV.StorageClass>)(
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
    public static Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeHandle type) =>
        DllImport.TypeGetStorageClass(type);

    [NativeName("spvc_type_get_vector_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint ISpvCross.TypeGetVectorSize(TypeHandle type) =>
        (
            (delegate* unmanaged<TypeHandle, uint>)(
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
    public static uint TypeGetVectorSize(TypeHandle type) => DllImport.TypeGetVectorSize(type);
}
