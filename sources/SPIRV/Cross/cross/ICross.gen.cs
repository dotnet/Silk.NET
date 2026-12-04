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

public unsafe partial interface ICross
{
    public partial interface Static
    {
        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        static abstract Result CompilerAddHeaderLine(CompilerSHandle compiler, sbyte* line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        static abstract Result CompilerAddHeaderLine(CompilerSHandle compiler, Ref<sbyte> line);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        static abstract byte CompilerBufferGetHlslCounterBuffer(
            CompilerSHandle compiler,
            uint id,
            uint* counter_id
        );

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        static abstract byte CompilerBufferGetHlslCounterBuffer(
            CompilerSHandle compiler,
            uint id,
            Ref<uint> counter_id
        );

        [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
        static abstract byte CompilerBufferIsHlslCounterBuffer(CompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
        static abstract Result CompilerBuildCombinedImageSamplers(CompilerSHandle compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        static abstract Result CompilerBuildDummySamplerForCombinedImages(
            CompilerSHandle compiler,
            uint* id
        );

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        static abstract Result CompilerBuildDummySamplerForCombinedImages(
            CompilerSHandle compiler,
            Ref<uint> id
        );

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        static abstract Result CompilerCompile(CompilerSHandle compiler, sbyte** source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        static abstract Result CompilerCompile(CompilerSHandle compiler, Ref2D<sbyte> source);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        static abstract Result CompilerCreateCompilerOptions(
            CompilerSHandle compiler,
            CompilerOptionsSHandle* options
        );

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        static abstract Result CompilerCreateCompilerOptions(
            CompilerSHandle compiler,
            Ref<CompilerOptionsSHandle> options
        );

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        static abstract Result CompilerCreateShaderResources(
            CompilerSHandle compiler,
            ResourcesSHandle* resources
        );

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        static abstract Result CompilerCreateShaderResources(
            CompilerSHandle compiler,
            Ref<ResourcesSHandle> resources
        );

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        static abstract Result CompilerCreateShaderResourcesForActiveVariables(
            CompilerSHandle compiler,
            ResourcesSHandle* resources,
            SetSHandle active
        );

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        static abstract Result CompilerCreateShaderResourcesForActiveVariables(
            CompilerSHandle compiler,
            Ref<ResourcesSHandle> resources,
            SetSHandle active
        );

        [NativeName("spvc_compiler_flatten_buffer_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
        static abstract Result CompilerFlattenBufferBlock(CompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        static abstract Result CompilerGetActiveBufferRanges(
            CompilerSHandle compiler,
            uint id,
            BufferRange** ranges,
            nuint* num_ranges
        );

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        static abstract Result CompilerGetActiveBufferRanges(
            CompilerSHandle compiler,
            uint id,
            Ref2D<BufferRange> ranges,
            Ref<nuint> num_ranges
        );

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        static abstract Result CompilerGetActiveInterfaceVariables(
            CompilerSHandle compiler,
            SetSHandle* set
        );

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        static abstract Result CompilerGetActiveInterfaceVariables(
            CompilerSHandle compiler,
            Ref<SetSHandle> set
        );

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        static abstract byte CompilerGetBinaryOffsetForDecoration(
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
        static abstract byte CompilerGetBinaryOffsetForDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            Ref<uint> word_offset
        );

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        static abstract Result CompilerGetBufferBlockDecorations(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration** decorations,
            nuint* num_decorations
        );

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        static abstract Result CompilerGetBufferBlockDecorations(
            CompilerSHandle compiler,
            uint id,
            Ref2D<Silk.NET.SPIRV.Decoration> decorations,
            Ref<nuint> num_decorations
        );

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        static abstract sbyte* CompilerGetCleansedEntryPointName(
            CompilerSHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        static abstract Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CompilerSHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        static abstract Result CompilerGetCombinedImageSamplers(
            CompilerSHandle compiler,
            CombinedImageSampler** samplers,
            nuint* num_samplers
        );

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        static abstract Result CompilerGetCombinedImageSamplers(
            CompilerSHandle compiler,
            Ref2D<CombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        );

        [NativeName("spvc_compiler_get_constant_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
        static abstract ConstantSHandle CompilerGetConstantHandle(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_current_id_bound")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
        static abstract uint CompilerGetCurrentIdBound(CompilerSHandle compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        static abstract Result CompilerGetDeclaredCapabilities(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.Capability** capabilities,
            nuint* num_capabilities
        );

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        static abstract Result CompilerGetDeclaredCapabilities(
            CompilerSHandle compiler,
            Ref2D<Silk.NET.SPIRV.Capability> capabilities,
            Ref<nuint> num_capabilities
        );

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        static abstract Result CompilerGetDeclaredExtensions(
            CompilerSHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        );

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        static abstract Result CompilerGetDeclaredExtensions(
            CompilerSHandle compiler,
            Ref3D<sbyte> extensions,
            Ref<nuint> num_extensions
        );

        [NativeName("spvc_compiler_get_declared_struct_member_size")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_member_size"
        )]
        static abstract Result CompilerGetDeclaredStructMemberSize(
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
        static abstract Result CompilerGetDeclaredStructMemberSize(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<nuint> size
        );

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        static abstract Result CompilerGetDeclaredStructSize(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            nuint* size
        );

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        static abstract Result CompilerGetDeclaredStructSize(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            Ref<nuint> size
        );

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        static abstract Result CompilerGetDeclaredStructSizeRuntimeArray(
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
        static abstract Result CompilerGetDeclaredStructSizeRuntimeArray(
            CompilerSHandle compiler,
            TypeSHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        );

        [NativeName("spvc_compiler_get_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
        static abstract uint CompilerGetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        static abstract Ptr<sbyte> CompilerGetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        static abstract sbyte* CompilerGetDecorationStringRaw(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        static abstract Result CompilerGetEntryPoints(
            CompilerSHandle compiler,
            EntryPoint** entry_points,
            nuint* num_entry_points
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        static abstract Result CompilerGetEntryPoints(
            CompilerSHandle compiler,
            Ref2D<EntryPoint> entry_points,
            Ref<nuint> num_entry_points
        );

        [NativeName("spvc_compiler_get_execution_mode_argument")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
        static abstract uint CompilerGetExecutionModeArgument(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
        )]
        static abstract uint CompilerGetExecutionModeArgumentByIndex(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
            uint index
        );

        [NativeName("spvc_compiler_get_execution_model")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
        static abstract Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(
            CompilerSHandle compiler
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        static abstract Result CompilerGetExecutionModes(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel** modes,
            nuint* num_modes
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        static abstract Result CompilerGetExecutionModes(
            CompilerSHandle compiler,
            Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
            Ref<nuint> num_modes
        );

        [NativeName("spvc_compiler_get_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
        static abstract uint CompilerGetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        static abstract Ptr<sbyte> CompilerGetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        static abstract sbyte* CompilerGetMemberDecorationStringRaw(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        static abstract Ptr<sbyte> CompilerGetMemberName(
            CompilerSHandle compiler,
            uint id,
            uint member_index
        );

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        static abstract sbyte* CompilerGetMemberNameRaw(
            CompilerSHandle compiler,
            uint id,
            uint member_index
        );

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        static abstract Ptr<sbyte> CompilerGetName(CompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        static abstract sbyte* CompilerGetNameRaw(CompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
        static abstract nuint CompilerGetNumRequiredExtensions(CompilerSHandle compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        static abstract Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        static abstract sbyte* CompilerGetRemappedDeclaredBlockNameRaw(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        static abstract Ptr<sbyte> CompilerGetRequiredExtension(
            CompilerSHandle compiler,
            nuint index
        );

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        static abstract sbyte* CompilerGetRequiredExtensionRaw(
            CompilerSHandle compiler,
            nuint index
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        static abstract Result CompilerGetSpecializationConstants(
            CompilerSHandle compiler,
            SpecializationConstant** constants,
            nuint* num_constants
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        static abstract Result CompilerGetSpecializationConstants(
            CompilerSHandle compiler,
            Ref2D<SpecializationConstant> constants,
            Ref<nuint> num_constants
        );

        [NativeName("spvc_compiler_get_type_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
        static abstract TypeSHandle CompilerGetTypeHandle(CompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        static abstract uint CompilerGetWorkGroupSizeSpecializationConstants(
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
        static abstract uint CompilerGetWorkGroupSizeSpecializationConstants(
            CompilerSHandle compiler,
            Ref<SpecializationConstant> x,
            Ref<SpecializationConstant> y,
            Ref<SpecializationConstant> z
        );

        [NativeName("spvc_compiler_has_active_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
        static abstract byte CompilerHasActiveBuiltin(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin,
            Silk.NET.SPIRV.StorageClass storage
        );

        [NativeName("spvc_compiler_has_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
        static abstract byte CompilerHasDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_has_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
        static abstract byte CompilerHasMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        static abstract Result CompilerHlslAddResourceBinding(
            CompilerSHandle compiler,
            HlslResourceBinding* binding
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        static abstract Result CompilerHlslAddResourceBinding(
            CompilerSHandle compiler,
            Ref<HlslResourceBinding> binding
        );

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        static abstract Result CompilerHlslAddVertexAttributeRemap(
            CompilerSHandle compiler,
            HlslVertexAttributeRemap* remap,
            nuint remaps
        );

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        static abstract Result CompilerHlslAddVertexAttributeRemap(
            CompilerSHandle compiler,
            Ref<HlslVertexAttributeRemap> remap,
            nuint remaps
        );

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
        static abstract byte CompilerHlslIsResourceUsed(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
            uint set,
            uint binding
        );

        [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin"
        )]
        static abstract uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerSHandle compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        static abstract Result CompilerHlslSetResourceBindingFlags(
            CompilerSHandle compiler,
            uint flags
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        static abstract Result CompilerHlslSetRootConstantsLayout(
            CompilerSHandle compiler,
            HlslRootConstants* constant_info,
            nuint count
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        static abstract Result CompilerHlslSetRootConstantsLayout(
            CompilerSHandle compiler,
            Ref<HlslRootConstants> constant_info,
            nuint count
        );

        [NativeName("spvc_compiler_install_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
        static abstract Result CompilerInstallCompilerOptions(
            CompilerSHandle compiler,
            CompilerOptionsSHandle options
        );

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
        static abstract Result CompilerMaskStageOutputByBuiltin(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.BuiltIn builtin
        );

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
        static abstract Result CompilerMaskStageOutputByLocation(
            CompilerSHandle compiler,
            uint location,
            uint component
        );

        [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set"
        )]
        static abstract Result CompilerMslAddDiscreteDescriptorSet(
            CompilerSHandle compiler,
            uint desc_set
        );

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
        static abstract Result CompilerMslAddDynamicBuffer(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            uint index
        );

        [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
        static abstract Result CompilerMslAddInlineUniformBlock(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        static abstract Result CompilerMslAddResourceBinding(
            CompilerSHandle compiler,
            MslResourceBinding* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        static abstract Result CompilerMslAddResourceBinding(
            CompilerSHandle compiler,
            Ref<MslResourceBinding> binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        static abstract Result CompilerMslAddResourceBinding2(
            CompilerSHandle compiler,
            MslResourceBinding2* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        static abstract Result CompilerMslAddResourceBinding2(
            CompilerSHandle compiler,
            Ref<MslResourceBinding2> binding
        );

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        static abstract Result CompilerMslAddShaderInput(
            CompilerSHandle compiler,
            MslShaderInterfaceVar* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        static abstract Result CompilerMslAddShaderInput(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar> input
        );

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        static abstract Result CompilerMslAddShaderInput2(
            CompilerSHandle compiler,
            MslShaderInterfaceVar2* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        static abstract Result CompilerMslAddShaderInput2(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar2> input
        );

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        static abstract Result CompilerMslAddShaderOutput(
            CompilerSHandle compiler,
            MslShaderInterfaceVar* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        static abstract Result CompilerMslAddShaderOutput(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar> output
        );

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        static abstract Result CompilerMslAddShaderOutput2(
            CompilerSHandle compiler,
            MslShaderInterfaceVar2* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        static abstract Result CompilerMslAddShaderOutput2(
            CompilerSHandle compiler,
            Ref<MslShaderInterfaceVar2> output
        );

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        static abstract Result CompilerMslAddVertexAttribute(
            CompilerSHandle compiler,
            MslVertexAttribute* attrs
        );

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        static abstract Result CompilerMslAddVertexAttribute(
            CompilerSHandle compiler,
            Ref<MslVertexAttribute> attrs
        );

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding"
        )]
        static abstract uint CompilerMslGetAutomaticResourceBinding(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
        )]
        static abstract uint CompilerMslGetAutomaticResourceBindingSecondary(
            CompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        static abstract Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        static abstract sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
        static abstract byte CompilerMslIsRasterizationDisabled(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
        static abstract byte CompilerMslIsResourceUsed(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionMode model,
            uint set,
            uint binding
        );

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
        static abstract byte CompilerMslIsShaderInputUsed(CompilerSHandle compiler, uint location);

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
        static abstract byte CompilerMslIsShaderOutputUsed(CompilerSHandle compiler, uint location);

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
        static abstract byte CompilerMslIsVertexAttributeUsed(
            CompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
        static abstract byte CompilerMslNeedsAuxBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
        static abstract byte CompilerMslNeedsBufferSizeBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        static abstract byte CompilerMslNeedsInputThreadgroupMem(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
        static abstract byte CompilerMslNeedsOutputBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
        static abstract byte CompilerMslNeedsPatchOutputBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
        static abstract byte CompilerMslNeedsSwizzleBuffer(CompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        static abstract Result CompilerMslRemapConstexprSampler(
            CompilerSHandle compiler,
            uint id,
            MslConstexprSampler* sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        static abstract Result CompilerMslRemapConstexprSampler(
            CompilerSHandle compiler,
            uint id,
            Ref<MslConstexprSampler> sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        static abstract Result CompilerMslRemapConstexprSamplerByBinding(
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
        static abstract Result CompilerMslRemapConstexprSamplerByBinding(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<MslConstexprSampler> sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        static abstract Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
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
        static abstract Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<MslConstexprSampler> sampler,
            Ref<MslSamplerYcbcrConversion> conv
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        static abstract Result CompilerMslRemapConstexprSamplerYcbcr(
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
        static abstract Result CompilerMslRemapConstexprSamplerYcbcr(
            CompilerSHandle compiler,
            uint id,
            Ref<MslConstexprSampler> sampler,
            Ref<MslSamplerYcbcrConversion> conv
        );

        [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
        )]
        static abstract Result CompilerMslSetArgumentBufferDeviceAddressSpace(
            CompilerSHandle compiler,
            uint desc_set,
            byte device_address
        );

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        static abstract Result CompilerMslSetCombinedSamplerSuffix(
            CompilerSHandle compiler,
            sbyte* suffix
        );

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        static abstract Result CompilerMslSetCombinedSamplerSuffix(
            CompilerSHandle compiler,
            Ref<sbyte> suffix
        );

        [NativeName("spvc_compiler_msl_set_fragment_output_components")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_fragment_output_components"
        )]
        static abstract Result CompilerMslSetFragmentOutputComponents(
            CompilerSHandle compiler,
            uint location,
            uint components
        );

        [NativeName("spvc_compiler_options_set_bool")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
        static abstract Result CompilerOptionsSetBool(
            CompilerOptionsSHandle options,
            CompilerOption option,
            byte value
        );

        [NativeName("spvc_compiler_options_set_uint")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
        static abstract Result CompilerOptionsSetUint(
            CompilerOptionsSHandle options,
            CompilerOption option,
            uint value
        );

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        static abstract Result CompilerRenameEntryPoint(
            CompilerSHandle compiler,
            sbyte* old_name,
            sbyte* new_name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        static abstract Result CompilerRenameEntryPoint(
            CompilerSHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        static abstract Result CompilerRequireExtension(CompilerSHandle compiler, sbyte* ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        static abstract Result CompilerRequireExtension(CompilerSHandle compiler, Ref<sbyte> ext);

        [NativeName("spvc_compiler_set_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
        static abstract void CompilerSetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            uint argument
        );

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        static abstract void CompilerSetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        static abstract void CompilerSetDecorationString(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration,
            Ref<sbyte> argument
        );

        [NativeName("spvc_compiler_set_enabled_interface_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_enabled_interface_variables"
        )]
        static abstract Result CompilerSetEnabledInterfaceVariables(
            CompilerSHandle compiler,
            SetSHandle set
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        static abstract Result CompilerSetEntryPoint(
            CompilerSHandle compiler,
            sbyte* name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        static abstract Result CompilerSetEntryPoint(
            CompilerSHandle compiler,
            Ref<sbyte> name,
            Silk.NET.SPIRV.ExecutionMode model
        );

        [NativeName("spvc_compiler_set_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
        static abstract void CompilerSetExecutionMode(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_execution_mode_with_arguments"
        )]
        static abstract void CompilerSetExecutionModeWithArguments(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode,
            uint arg0,
            uint arg1,
            uint arg2
        );

        [NativeName("spvc_compiler_set_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
        static abstract void CompilerSetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
            uint argument
        );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        static abstract void CompilerSetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        static abstract void CompilerSetMemberDecorationString(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration,
            Ref<sbyte> argument
        );

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        static abstract void CompilerSetMemberName(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        static abstract void CompilerSetMemberName(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Ref<sbyte> argument
        );

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        static abstract void CompilerSetName(CompilerSHandle compiler, uint id, sbyte* argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        static abstract void CompilerSetName(
            CompilerSHandle compiler,
            uint id,
            Ref<sbyte> argument
        );

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        static abstract Result CompilerTypeStructMemberArrayStride(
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
        static abstract Result CompilerTypeStructMemberArrayStride(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> stride
        );

        [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_matrix_stride"
        )]
        static abstract Result CompilerTypeStructMemberMatrixStride(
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
        static abstract Result CompilerTypeStructMemberMatrixStride(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> stride
        );

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        static abstract Result CompilerTypeStructMemberOffset(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            uint* offset
        );

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        static abstract Result CompilerTypeStructMemberOffset(
            CompilerSHandle compiler,
            TypeSHandle type,
            uint index,
            Ref<uint> offset
        );

        [NativeName("spvc_compiler_unset_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
        static abstract void CompilerUnsetDecoration(
            CompilerSHandle compiler,
            uint id,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_unset_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
        static abstract void CompilerUnsetExecutionMode(
            CompilerSHandle compiler,
            Silk.NET.SPIRV.ExecutionModel mode
        );

        [NativeName("spvc_compiler_unset_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
        static abstract void CompilerUnsetMemberDecoration(
            CompilerSHandle compiler,
            uint id,
            uint member_index,
            Silk.NET.SPIRV.Decoration decoration
        );

        [NativeName("spvc_compiler_update_active_builtins")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
        static abstract void CompilerUpdateActiveBuiltins(CompilerSHandle compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
        static abstract byte CompilerVariableIsDepthOrCompare(CompilerSHandle compiler, uint id);

        [NativeName("spvc_constant_get_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
        static abstract float ConstantGetScalarFp16(
            ConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
        static abstract float ConstantGetScalarFp32(
            ConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
        static abstract double ConstantGetScalarFp64(
            ConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
        static abstract int ConstantGetScalarI16(ConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
        static abstract int ConstantGetScalarI32(ConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
        static abstract long ConstantGetScalarI64(ConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
        static abstract int ConstantGetScalarI8(ConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
        static abstract uint ConstantGetScalarU16(ConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
        static abstract uint ConstantGetScalarU32(ConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
        static abstract ulong ConstantGetScalarU64(ConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
        static abstract uint ConstantGetScalarU8(ConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        static abstract void ConstantGetSubconstants(
            ConstantSHandle constant,
            uint** constituents,
            nuint* count
        );

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        static abstract void ConstantGetSubconstants(
            ConstantSHandle constant,
            Ref2D<uint> constituents,
            Ref<nuint> count
        );

        [NativeName("spvc_constant_get_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
        static abstract uint ConstantGetType(ConstantSHandle constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
        static abstract void ConstantSetScalarFp16(
            ConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        );

        [NativeName("spvc_constant_set_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
        static abstract void ConstantSetScalarFp32(
            ConstantSHandle constant,
            uint column,
            uint row,
            float value
        );

        [NativeName("spvc_constant_set_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
        static abstract void ConstantSetScalarFp64(
            ConstantSHandle constant,
            uint column,
            uint row,
            double value
        );

        [NativeName("spvc_constant_set_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
        static abstract void ConstantSetScalarI16(
            ConstantSHandle constant,
            uint column,
            uint row,
            short value
        );

        [NativeName("spvc_constant_set_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
        static abstract void ConstantSetScalarI32(
            ConstantSHandle constant,
            uint column,
            uint row,
            int value
        );

        [NativeName("spvc_constant_set_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
        static abstract void ConstantSetScalarI64(
            ConstantSHandle constant,
            uint column,
            uint row,
            long value
        );

        [NativeName("spvc_constant_set_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
        static abstract void ConstantSetScalarI8(
            ConstantSHandle constant,
            uint column,
            uint row,
            sbyte value
        );

        [NativeName("spvc_constant_set_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
        static abstract void ConstantSetScalarU16(
            ConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        );

        [NativeName("spvc_constant_set_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
        static abstract void ConstantSetScalarU32(
            ConstantSHandle constant,
            uint column,
            uint row,
            uint value
        );

        [NativeName("spvc_constant_set_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
        static abstract void ConstantSetScalarU64(
            ConstantSHandle constant,
            uint column,
            uint row,
            ulong value
        );

        [NativeName("spvc_constant_set_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
        static abstract void ConstantSetScalarU8(
            ConstantSHandle constant,
            uint column,
            uint row,
            byte value
        );

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        static abstract Result ContextCreate(ContextSHandle* context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        static abstract Result ContextCreate(Ref<ContextSHandle> context);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        static abstract Result ContextCreateCompiler(
            ContextSHandle context,
            Backend backend,
            ParsedIrSHandle parsed_ir,
            CaptureMode mode,
            CompilerSHandle* compiler
        );

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        static abstract Result ContextCreateCompiler(
            ContextSHandle context,
            Backend backend,
            ParsedIrSHandle parsed_ir,
            CaptureMode mode,
            Ref<CompilerSHandle> compiler
        );

        [NativeName("spvc_context_destroy")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
        static abstract void ContextDestroy(ContextSHandle context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        static abstract Ptr<sbyte> ContextGetLastErrorString(ContextSHandle context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        static abstract sbyte* ContextGetLastErrorStringRaw(ContextSHandle context);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        static abstract Result ContextParseSpirv(
            ContextSHandle context,
            uint* spirv,
            nuint word_count,
            ParsedIrSHandle* parsed_ir
        );

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        static abstract Result ContextParseSpirv(
            ContextSHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<ParsedIrSHandle> parsed_ir
        );

        [NativeName("spvc_context_release_allocations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
        static abstract void ContextReleaseAllocations(ContextSHandle context);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        static abstract void ContextSetErrorCallback(
            ContextSHandle context,
            ErrorCallback cb,
            void* userdata
        );

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        static abstract void ContextSetErrorCallback(
            ContextSHandle context,
            ErrorCallback cb,
            Ref userdata
        );

        [NativeName("spvc_get_commit_revision_and_timestamp")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
        static abstract Ptr<sbyte> GetCommitRevisionAndTimestamp();

        [NativeName("spvc_get_commit_revision_and_timestamp")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
        static abstract sbyte* GetCommitRevisionAndTimestampRaw();

        [NativeName("spvc_get_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
        static abstract void GetVersion(uint* major, uint* minor, uint* patch);

        [NativeName("spvc_get_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
        static abstract void GetVersion(Ref<uint> major, Ref<uint> minor, Ref<uint> patch);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        static abstract void HlslResourceBindingInit(HlslResourceBinding* binding);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        static abstract void HlslResourceBindingInit(Ref<HlslResourceBinding> binding);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        static abstract void MslConstexprSamplerInit(MslConstexprSampler* sampler);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        static abstract void MslConstexprSamplerInit(Ref<MslConstexprSampler> sampler);

        [NativeName("spvc_msl_get_aux_buffer_struct_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_get_aux_buffer_struct_version")]
        static abstract uint MslGetAuxBufferStructVersion();

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        static abstract void MslResourceBindingInit(MslResourceBinding* binding);

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        static abstract void MslResourceBindingInit(Ref<MslResourceBinding> binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        static abstract void MslResourceBindingInit2(MslResourceBinding2* binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        static abstract void MslResourceBindingInit2(Ref<MslResourceBinding2> binding);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        static abstract void MslSamplerYcbcrConversionInit(MslSamplerYcbcrConversion* conv);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        static abstract void MslSamplerYcbcrConversionInit(Ref<MslSamplerYcbcrConversion> conv);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        static abstract void MslShaderInputInit(MslShaderInterfaceVar* input);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        static abstract void MslShaderInputInit(Ref<MslShaderInterfaceVar> input);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        static abstract void MslShaderInterfaceVarInit(MslShaderInterfaceVar* var);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        static abstract void MslShaderInterfaceVarInit(Ref<MslShaderInterfaceVar> var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        static abstract void MslShaderInterfaceVarInit2(MslShaderInterfaceVar2* var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        static abstract void MslShaderInterfaceVarInit2(Ref<MslShaderInterfaceVar2> var);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        static abstract void MslVertexAttributeInit(MslVertexAttribute* attr);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        static abstract void MslVertexAttributeInit(Ref<MslVertexAttribute> attr);

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        static abstract Result ResourcesGetBuiltinResourceListForType(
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
        static abstract Result ResourcesGetBuiltinResourceListForType(
            ResourcesSHandle resources,
            BuiltinResourceType type,
            Ref2D<ReflectedBuiltinResource> resource_list,
            Ref<nuint> resource_size
        );

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        static abstract Result ResourcesGetResourceListForType(
            ResourcesSHandle resources,
            ResourceType type,
            ReflectedResource** resource_list,
            nuint* resource_size
        );

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        static abstract Result ResourcesGetResourceListForType(
            ResourcesSHandle resources,
            ResourceType type,
            Ref2D<ReflectedResource> resource_list,
            Ref<nuint> resource_size
        );

        [NativeName("spvc_type_array_dimension_is_literal")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
        static abstract byte TypeArrayDimensionIsLiteral(TypeSHandle type, uint dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
        static abstract uint TypeGetArrayDimension(TypeSHandle type, uint dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
        static abstract uint TypeGetBaseTypeId(TypeSHandle type);

        [NativeName("spvc_type_get_basetype")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
        static abstract Basetype TypeGetBasetype(TypeSHandle type);

        [NativeName("spvc_type_get_bit_width")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
        static abstract uint TypeGetBitWidth(TypeSHandle type);

        [NativeName("spvc_type_get_columns")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
        static abstract uint TypeGetColumns(TypeSHandle type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
        static abstract Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(
            TypeSHandle type
        );

        [NativeName("spvc_type_get_image_arrayed")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
        static abstract byte TypeGetImageArrayed(TypeSHandle type);

        [NativeName("spvc_type_get_image_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
        static abstract Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeSHandle type);

        [NativeName("spvc_type_get_image_is_depth")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
        static abstract byte TypeGetImageIsDepth(TypeSHandle type);

        [NativeName("spvc_type_get_image_is_storage")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
        static abstract byte TypeGetImageIsStorage(TypeSHandle type);

        [NativeName("spvc_type_get_image_multisampled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
        static abstract byte TypeGetImageMultisampled(TypeSHandle type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
        static abstract uint TypeGetImageSampledType(TypeSHandle type);

        [NativeName("spvc_type_get_image_storage_format")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
        static abstract Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeSHandle type);

        [NativeName("spvc_type_get_member_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
        static abstract uint TypeGetMemberType(TypeSHandle type, uint index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
        static abstract uint TypeGetNumArrayDimensions(TypeSHandle type);

        [NativeName("spvc_type_get_num_member_types")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
        static abstract uint TypeGetNumMemberTypes(TypeSHandle type);

        [NativeName("spvc_type_get_storage_class")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
        static abstract Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeSHandle type);

        [NativeName("spvc_type_get_vector_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
        static abstract uint TypeGetVectorSize(TypeSHandle type);
    }

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    Result CompilerAddHeaderLine(CompilerSHandle compiler, sbyte* line);

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    Result CompilerAddHeaderLine(CompilerSHandle compiler, Ref<sbyte> line);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    byte CompilerBufferGetHlslCounterBuffer(CompilerSHandle compiler, uint id, uint* counter_id);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    byte CompilerBufferGetHlslCounterBuffer(
        CompilerSHandle compiler,
        uint id,
        Ref<uint> counter_id
    );

    [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
    byte CompilerBufferIsHlslCounterBuffer(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_build_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
    Result CompilerBuildCombinedImageSamplers(CompilerSHandle compiler);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    Result CompilerBuildDummySamplerForCombinedImages(CompilerSHandle compiler, uint* id);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    Result CompilerBuildDummySamplerForCombinedImages(CompilerSHandle compiler, Ref<uint> id);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    Result CompilerCompile(CompilerSHandle compiler, sbyte** source);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    Result CompilerCompile(CompilerSHandle compiler, Ref2D<sbyte> source);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    Result CompilerCreateCompilerOptions(CompilerSHandle compiler, CompilerOptionsSHandle* options);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    Result CompilerCreateCompilerOptions(
        CompilerSHandle compiler,
        Ref<CompilerOptionsSHandle> options
    );

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    Result CompilerCreateShaderResources(CompilerSHandle compiler, ResourcesSHandle* resources);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    Result CompilerCreateShaderResources(CompilerSHandle compiler, Ref<ResourcesSHandle> resources);

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    Result CompilerCreateShaderResourcesForActiveVariables(
        CompilerSHandle compiler,
        ResourcesSHandle* resources,
        SetSHandle active
    );

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    Result CompilerCreateShaderResourcesForActiveVariables(
        CompilerSHandle compiler,
        Ref<ResourcesSHandle> resources,
        SetSHandle active
    );

    [NativeName("spvc_compiler_flatten_buffer_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
    Result CompilerFlattenBufferBlock(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    Result CompilerGetActiveBufferRanges(
        CompilerSHandle compiler,
        uint id,
        BufferRange** ranges,
        nuint* num_ranges
    );

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    Result CompilerGetActiveBufferRanges(
        CompilerSHandle compiler,
        uint id,
        Ref2D<BufferRange> ranges,
        Ref<nuint> num_ranges
    );

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    Result CompilerGetActiveInterfaceVariables(CompilerSHandle compiler, SetSHandle* set);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    Result CompilerGetActiveInterfaceVariables(CompilerSHandle compiler, Ref<SetSHandle> set);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    byte CompilerGetBinaryOffsetForDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint* word_offset
    );

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    byte CompilerGetBinaryOffsetForDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<uint> word_offset
    );

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    Result CompilerGetBufferBlockDecorations(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration** decorations,
        nuint* num_decorations
    );

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    Result CompilerGetBufferBlockDecorations(
        CompilerSHandle compiler,
        uint id,
        Ref2D<Silk.NET.SPIRV.Decoration> decorations,
        Ref<nuint> num_decorations
    );

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    sbyte* CompilerGetCleansedEntryPointName(
        CompilerSHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    );

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    Ptr<sbyte> CompilerGetCleansedEntryPointName(
        CompilerSHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    );

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    Result CompilerGetCombinedImageSamplers(
        CompilerSHandle compiler,
        CombinedImageSampler** samplers,
        nuint* num_samplers
    );

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    Result CompilerGetCombinedImageSamplers(
        CompilerSHandle compiler,
        Ref2D<CombinedImageSampler> samplers,
        Ref<nuint> num_samplers
    );

    [NativeName("spvc_compiler_get_constant_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
    ConstantSHandle CompilerGetConstantHandle(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_current_id_bound")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
    uint CompilerGetCurrentIdBound(CompilerSHandle compiler);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    Result CompilerGetDeclaredCapabilities(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.Capability** capabilities,
        nuint* num_capabilities
    );

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    Result CompilerGetDeclaredCapabilities(
        CompilerSHandle compiler,
        Ref2D<Silk.NET.SPIRV.Capability> capabilities,
        Ref<nuint> num_capabilities
    );

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    Result CompilerGetDeclaredExtensions(
        CompilerSHandle compiler,
        sbyte*** extensions,
        nuint* num_extensions
    );

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    Result CompilerGetDeclaredExtensions(
        CompilerSHandle compiler,
        Ref3D<sbyte> extensions,
        Ref<nuint> num_extensions
    );

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    Result CompilerGetDeclaredStructMemberSize(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        nuint* size
    );

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    Result CompilerGetDeclaredStructMemberSize(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<nuint> size
    );

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    Result CompilerGetDeclaredStructSize(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        nuint* size
    );

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    Result CompilerGetDeclaredStructSize(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        Ref<nuint> size
    );

    [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
    )]
    Result CompilerGetDeclaredStructSizeRuntimeArray(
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
    Result CompilerGetDeclaredStructSizeRuntimeArray(
        CompilerSHandle compiler,
        TypeSHandle struct_type,
        nuint array_size,
        Ref<nuint> size
    );

    [NativeName("spvc_compiler_get_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
    uint CompilerGetDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    Ptr<sbyte> CompilerGetDecorationString(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    sbyte* CompilerGetDecorationStringRaw(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    Result CompilerGetEntryPoints(
        CompilerSHandle compiler,
        EntryPoint** entry_points,
        nuint* num_entry_points
    );

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    Result CompilerGetEntryPoints(
        CompilerSHandle compiler,
        Ref2D<EntryPoint> entry_points,
        Ref<nuint> num_entry_points
    );

    [NativeName("spvc_compiler_get_execution_mode_argument")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
    uint CompilerGetExecutionModeArgument(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode
    );

    [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
    )]
    uint CompilerGetExecutionModeArgumentByIndex(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint index
    );

    [NativeName("spvc_compiler_get_execution_model")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
    Silk.NET.SPIRV.ExecutionMode CompilerGetExecutionModel(CompilerSHandle compiler);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    Result CompilerGetExecutionModes(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel** modes,
        nuint* num_modes
    );

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    Result CompilerGetExecutionModes(
        CompilerSHandle compiler,
        Ref2D<Silk.NET.SPIRV.ExecutionModel> modes,
        Ref<nuint> num_modes
    );

    [NativeName("spvc_compiler_get_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
    uint CompilerGetMemberDecoration(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    Ptr<sbyte> CompilerGetMemberDecorationString(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    sbyte* CompilerGetMemberDecorationStringRaw(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    Ptr<sbyte> CompilerGetMemberName(CompilerSHandle compiler, uint id, uint member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    sbyte* CompilerGetMemberNameRaw(CompilerSHandle compiler, uint id, uint member_index);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    Ptr<sbyte> CompilerGetName(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    sbyte* CompilerGetNameRaw(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_num_required_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
    nuint CompilerGetNumRequiredExtensions(CompilerSHandle compiler);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    sbyte* CompilerGetRemappedDeclaredBlockNameRaw(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    Ptr<sbyte> CompilerGetRequiredExtension(CompilerSHandle compiler, nuint index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    sbyte* CompilerGetRequiredExtensionRaw(CompilerSHandle compiler, nuint index);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    Result CompilerGetSpecializationConstants(
        CompilerSHandle compiler,
        SpecializationConstant** constants,
        nuint* num_constants
    );

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    Result CompilerGetSpecializationConstants(
        CompilerSHandle compiler,
        Ref2D<SpecializationConstant> constants,
        Ref<nuint> num_constants
    );

    [NativeName("spvc_compiler_get_type_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
    TypeSHandle CompilerGetTypeHandle(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    uint CompilerGetWorkGroupSizeSpecializationConstants(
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
    uint CompilerGetWorkGroupSizeSpecializationConstants(
        CompilerSHandle compiler,
        Ref<SpecializationConstant> x,
        Ref<SpecializationConstant> y,
        Ref<SpecializationConstant> z
    );

    [NativeName("spvc_compiler_has_active_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
    byte CompilerHasActiveBuiltin(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin,
        Silk.NET.SPIRV.StorageClass storage
    );

    [NativeName("spvc_compiler_has_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
    byte CompilerHasDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_has_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
    byte CompilerHasMemberDecoration(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    Result CompilerHlslAddResourceBinding(CompilerSHandle compiler, HlslResourceBinding* binding);

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    Result CompilerHlslAddResourceBinding(
        CompilerSHandle compiler,
        Ref<HlslResourceBinding> binding
    );

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    Result CompilerHlslAddVertexAttributeRemap(
        CompilerSHandle compiler,
        HlslVertexAttributeRemap* remap,
        nuint remaps
    );

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    Result CompilerHlslAddVertexAttributeRemap(
        CompilerSHandle compiler,
        Ref<HlslVertexAttributeRemap> remap,
        nuint remaps
    );

    [NativeName("spvc_compiler_hlsl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
    byte CompilerHlslIsResourceUsed(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    );

    [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    uint CompilerHlslRemapNumWorkgroupsBuiltin(CompilerSHandle compiler);

    [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags")]
    Result CompilerHlslSetResourceBindingFlags(CompilerSHandle compiler, uint flags);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    Result CompilerHlslSetRootConstantsLayout(
        CompilerSHandle compiler,
        HlslRootConstants* constant_info,
        nuint count
    );

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    Result CompilerHlslSetRootConstantsLayout(
        CompilerSHandle compiler,
        Ref<HlslRootConstants> constant_info,
        nuint count
    );

    [NativeName("spvc_compiler_install_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
    Result CompilerInstallCompilerOptions(CompilerSHandle compiler, CompilerOptionsSHandle options);

    [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
    Result CompilerMaskStageOutputByBuiltin(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.BuiltIn builtin
    );

    [NativeName("spvc_compiler_mask_stage_output_by_location")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
    Result CompilerMaskStageOutputByLocation(
        CompilerSHandle compiler,
        uint location,
        uint component
    );

    [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set")]
    Result CompilerMslAddDiscreteDescriptorSet(CompilerSHandle compiler, uint desc_set);

    [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
    Result CompilerMslAddDynamicBuffer(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        uint index
    );

    [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
    Result CompilerMslAddInlineUniformBlock(CompilerSHandle compiler, uint desc_set, uint binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    Result CompilerMslAddResourceBinding(CompilerSHandle compiler, MslResourceBinding* binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    Result CompilerMslAddResourceBinding(CompilerSHandle compiler, Ref<MslResourceBinding> binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    Result CompilerMslAddResourceBinding2(CompilerSHandle compiler, MslResourceBinding2* binding);

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    Result CompilerMslAddResourceBinding2(
        CompilerSHandle compiler,
        Ref<MslResourceBinding2> binding
    );

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    Result CompilerMslAddShaderInput(CompilerSHandle compiler, MslShaderInterfaceVar* input);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    Result CompilerMslAddShaderInput(CompilerSHandle compiler, Ref<MslShaderInterfaceVar> input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    Result CompilerMslAddShaderInput2(CompilerSHandle compiler, MslShaderInterfaceVar2* input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    Result CompilerMslAddShaderInput2(CompilerSHandle compiler, Ref<MslShaderInterfaceVar2> input);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    Result CompilerMslAddShaderOutput(CompilerSHandle compiler, MslShaderInterfaceVar* output);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    Result CompilerMslAddShaderOutput(CompilerSHandle compiler, Ref<MslShaderInterfaceVar> output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    Result CompilerMslAddShaderOutput2(CompilerSHandle compiler, MslShaderInterfaceVar2* output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    Result CompilerMslAddShaderOutput2(
        CompilerSHandle compiler,
        Ref<MslShaderInterfaceVar2> output
    );

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    Result CompilerMslAddVertexAttribute(CompilerSHandle compiler, MslVertexAttribute* attrs);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    Result CompilerMslAddVertexAttribute(CompilerSHandle compiler, Ref<MslVertexAttribute> attrs);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding")]
    uint CompilerMslGetAutomaticResourceBinding(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
    )]
    uint CompilerMslGetAutomaticResourceBindingSecondary(CompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
    byte CompilerMslIsRasterizationDisabled(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
    byte CompilerMslIsResourceUsed(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionMode model,
        uint set,
        uint binding
    );

    [NativeName("spvc_compiler_msl_is_shader_input_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
    byte CompilerMslIsShaderInputUsed(CompilerSHandle compiler, uint location);

    [NativeName("spvc_compiler_msl_is_shader_output_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
    byte CompilerMslIsShaderOutputUsed(CompilerSHandle compiler, uint location);

    [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
    byte CompilerMslIsVertexAttributeUsed(CompilerSHandle compiler, uint location);

    [NativeName("spvc_compiler_msl_needs_aux_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
    byte CompilerMslNeedsAuxBuffer(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
    byte CompilerMslNeedsBufferSizeBuffer(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem")]
    byte CompilerMslNeedsInputThreadgroupMem(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
    byte CompilerMslNeedsOutputBuffer(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
    byte CompilerMslNeedsPatchOutputBuffer(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
    byte CompilerMslNeedsSwizzleBuffer(CompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    Result CompilerMslRemapConstexprSampler(
        CompilerSHandle compiler,
        uint id,
        MslConstexprSampler* sampler
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    Result CompilerMslRemapConstexprSampler(
        CompilerSHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    Result CompilerMslRemapConstexprSamplerByBinding(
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
    Result CompilerMslRemapConstexprSamplerByBinding(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<MslConstexprSampler> sampler
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
    )]
    Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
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
    Result CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<MslConstexprSampler> sampler,
        Ref<MslSamplerYcbcrConversion> conv
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    Result CompilerMslRemapConstexprSamplerYcbcr(
        CompilerSHandle compiler,
        uint id,
        MslConstexprSampler* sampler,
        MslSamplerYcbcrConversion* conv
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    Result CompilerMslRemapConstexprSamplerYcbcr(
        CompilerSHandle compiler,
        uint id,
        Ref<MslConstexprSampler> sampler,
        Ref<MslSamplerYcbcrConversion> conv
    );

    [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
    )]
    Result CompilerMslSetArgumentBufferDeviceAddressSpace(
        CompilerSHandle compiler,
        uint desc_set,
        byte device_address
    );

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    Result CompilerMslSetCombinedSamplerSuffix(CompilerSHandle compiler, sbyte* suffix);

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    Result CompilerMslSetCombinedSamplerSuffix(CompilerSHandle compiler, Ref<sbyte> suffix);

    [NativeName("spvc_compiler_msl_set_fragment_output_components")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_fragment_output_components")]
    Result CompilerMslSetFragmentOutputComponents(
        CompilerSHandle compiler,
        uint location,
        uint components
    );

    [NativeName("spvc_compiler_options_set_bool")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
    Result CompilerOptionsSetBool(
        CompilerOptionsSHandle options,
        CompilerOption option,
        byte value
    );

    [NativeName("spvc_compiler_options_set_uint")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
    Result CompilerOptionsSetUint(
        CompilerOptionsSHandle options,
        CompilerOption option,
        uint value
    );

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    Result CompilerRenameEntryPoint(
        CompilerSHandle compiler,
        sbyte* old_name,
        sbyte* new_name,
        Silk.NET.SPIRV.ExecutionMode model
    );

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    Result CompilerRenameEntryPoint(
        CompilerSHandle compiler,
        Ref<sbyte> old_name,
        Ref<sbyte> new_name,
        Silk.NET.SPIRV.ExecutionMode model
    );

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    Result CompilerRequireExtension(CompilerSHandle compiler, sbyte* ext);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    Result CompilerRequireExtension(CompilerSHandle compiler, Ref<sbyte> ext);

    [NativeName("spvc_compiler_set_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
    void CompilerSetDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    );

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    void CompilerSetDecorationString(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        sbyte* argument
    );

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    void CompilerSetDecorationString(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<sbyte> argument
    );

    [NativeName("spvc_compiler_set_enabled_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_enabled_interface_variables")]
    Result CompilerSetEnabledInterfaceVariables(CompilerSHandle compiler, SetSHandle set);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    Result CompilerSetEntryPoint(
        CompilerSHandle compiler,
        sbyte* name,
        Silk.NET.SPIRV.ExecutionMode model
    );

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    Result CompilerSetEntryPoint(
        CompilerSHandle compiler,
        Ref<sbyte> name,
        Silk.NET.SPIRV.ExecutionMode model
    );

    [NativeName("spvc_compiler_set_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
    void CompilerSetExecutionMode(CompilerSHandle compiler, Silk.NET.SPIRV.ExecutionModel mode);

    [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode_with_arguments")]
    void CompilerSetExecutionModeWithArguments(
        CompilerSHandle compiler,
        Silk.NET.SPIRV.ExecutionModel mode,
        uint arg0,
        uint arg1,
        uint arg2
    );

    [NativeName("spvc_compiler_set_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
    void CompilerSetMemberDecoration(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        uint argument
    );

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    void CompilerSetMemberDecorationString(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        sbyte* argument
    );

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    void CompilerSetMemberDecorationString(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration,
        Ref<sbyte> argument
    );

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    void CompilerSetMemberName(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        sbyte* argument
    );

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    void CompilerSetMemberName(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Ref<sbyte> argument
    );

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    void CompilerSetName(CompilerSHandle compiler, uint id, sbyte* argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    void CompilerSetName(CompilerSHandle compiler, uint id, Ref<sbyte> argument);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    Result CompilerTypeStructMemberArrayStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* stride
    );

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    Result CompilerTypeStructMemberArrayStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> stride
    );

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    Result CompilerTypeStructMemberMatrixStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* stride
    );

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    Result CompilerTypeStructMemberMatrixStride(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> stride
    );

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    Result CompilerTypeStructMemberOffset(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        uint* offset
    );

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    Result CompilerTypeStructMemberOffset(
        CompilerSHandle compiler,
        TypeSHandle type,
        uint index,
        Ref<uint> offset
    );

    [NativeName("spvc_compiler_unset_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
    void CompilerUnsetDecoration(
        CompilerSHandle compiler,
        uint id,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_unset_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
    void CompilerUnsetExecutionMode(CompilerSHandle compiler, Silk.NET.SPIRV.ExecutionModel mode);

    [NativeName("spvc_compiler_unset_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
    void CompilerUnsetMemberDecoration(
        CompilerSHandle compiler,
        uint id,
        uint member_index,
        Silk.NET.SPIRV.Decoration decoration
    );

    [NativeName("spvc_compiler_update_active_builtins")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
    void CompilerUpdateActiveBuiltins(CompilerSHandle compiler);

    [NativeName("spvc_compiler_variable_is_depth_or_compare")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
    byte CompilerVariableIsDepthOrCompare(CompilerSHandle compiler, uint id);

    [NativeName("spvc_constant_get_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
    float ConstantGetScalarFp16(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
    float ConstantGetScalarFp32(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
    double ConstantGetScalarFp64(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
    int ConstantGetScalarI16(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
    int ConstantGetScalarI32(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
    long ConstantGetScalarI64(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
    int ConstantGetScalarI8(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
    uint ConstantGetScalarU16(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
    uint ConstantGetScalarU32(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
    ulong ConstantGetScalarU64(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
    uint ConstantGetScalarU8(ConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    void ConstantGetSubconstants(ConstantSHandle constant, uint** constituents, nuint* count);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    void ConstantGetSubconstants(
        ConstantSHandle constant,
        Ref2D<uint> constituents,
        Ref<nuint> count
    );

    [NativeName("spvc_constant_get_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
    uint ConstantGetType(ConstantSHandle constant);

    [NativeName("spvc_constant_set_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
    void ConstantSetScalarFp16(ConstantSHandle constant, uint column, uint row, ushort value);

    [NativeName("spvc_constant_set_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
    void ConstantSetScalarFp32(ConstantSHandle constant, uint column, uint row, float value);

    [NativeName("spvc_constant_set_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
    void ConstantSetScalarFp64(ConstantSHandle constant, uint column, uint row, double value);

    [NativeName("spvc_constant_set_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
    void ConstantSetScalarI16(ConstantSHandle constant, uint column, uint row, short value);

    [NativeName("spvc_constant_set_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
    void ConstantSetScalarI32(ConstantSHandle constant, uint column, uint row, int value);

    [NativeName("spvc_constant_set_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
    void ConstantSetScalarI64(ConstantSHandle constant, uint column, uint row, long value);

    [NativeName("spvc_constant_set_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
    void ConstantSetScalarI8(ConstantSHandle constant, uint column, uint row, sbyte value);

    [NativeName("spvc_constant_set_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
    void ConstantSetScalarU16(ConstantSHandle constant, uint column, uint row, ushort value);

    [NativeName("spvc_constant_set_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
    void ConstantSetScalarU32(ConstantSHandle constant, uint column, uint row, uint value);

    [NativeName("spvc_constant_set_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
    void ConstantSetScalarU64(ConstantSHandle constant, uint column, uint row, ulong value);

    [NativeName("spvc_constant_set_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
    void ConstantSetScalarU8(ConstantSHandle constant, uint column, uint row, byte value);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    Result ContextCreate(ContextSHandle* context);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    Result ContextCreate(Ref<ContextSHandle> context);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    Result ContextCreateCompiler(
        ContextSHandle context,
        Backend backend,
        ParsedIrSHandle parsed_ir,
        CaptureMode mode,
        CompilerSHandle* compiler
    );

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    Result ContextCreateCompiler(
        ContextSHandle context,
        Backend backend,
        ParsedIrSHandle parsed_ir,
        CaptureMode mode,
        Ref<CompilerSHandle> compiler
    );

    [NativeName("spvc_context_destroy")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
    void ContextDestroy(ContextSHandle context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    Ptr<sbyte> ContextGetLastErrorString(ContextSHandle context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    sbyte* ContextGetLastErrorStringRaw(ContextSHandle context);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    Result ContextParseSpirv(
        ContextSHandle context,
        uint* spirv,
        nuint word_count,
        ParsedIrSHandle* parsed_ir
    );

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    Result ContextParseSpirv(
        ContextSHandle context,
        Ref<uint> spirv,
        nuint word_count,
        Ref<ParsedIrSHandle> parsed_ir
    );

    [NativeName("spvc_context_release_allocations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
    void ContextReleaseAllocations(ContextSHandle context);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    void ContextSetErrorCallback(ContextSHandle context, ErrorCallback cb, void* userdata);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    void ContextSetErrorCallback(ContextSHandle context, ErrorCallback cb, Ref userdata);

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    Ptr<sbyte> GetCommitRevisionAndTimestamp();

    [NativeName("spvc_get_commit_revision_and_timestamp")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_commit_revision_and_timestamp")]
    sbyte* GetCommitRevisionAndTimestampRaw();

    [NativeName("spvc_get_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
    void GetVersion(uint* major, uint* minor, uint* patch);

    [NativeName("spvc_get_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_get_version")]
    void GetVersion(Ref<uint> major, Ref<uint> minor, Ref<uint> patch);

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    void HlslResourceBindingInit(HlslResourceBinding* binding);

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    void HlslResourceBindingInit(Ref<HlslResourceBinding> binding);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    void MslConstexprSamplerInit(MslConstexprSampler* sampler);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    void MslConstexprSamplerInit(Ref<MslConstexprSampler> sampler);

    [NativeName("spvc_msl_get_aux_buffer_struct_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_get_aux_buffer_struct_version")]
    uint MslGetAuxBufferStructVersion();

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    void MslResourceBindingInit(MslResourceBinding* binding);

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    void MslResourceBindingInit(Ref<MslResourceBinding> binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    void MslResourceBindingInit2(MslResourceBinding2* binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    void MslResourceBindingInit2(Ref<MslResourceBinding2> binding);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    void MslSamplerYcbcrConversionInit(MslSamplerYcbcrConversion* conv);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    void MslSamplerYcbcrConversionInit(Ref<MslSamplerYcbcrConversion> conv);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    void MslShaderInputInit(MslShaderInterfaceVar* input);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    void MslShaderInputInit(Ref<MslShaderInterfaceVar> input);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    void MslShaderInterfaceVarInit(MslShaderInterfaceVar* var);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    void MslShaderInterfaceVarInit(Ref<MslShaderInterfaceVar> var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    void MslShaderInterfaceVarInit2(MslShaderInterfaceVar2* var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    void MslShaderInterfaceVarInit2(Ref<MslShaderInterfaceVar2> var);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    void MslVertexAttributeInit(MslVertexAttribute* attr);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    void MslVertexAttributeInit(Ref<MslVertexAttribute> attr);

    [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
    )]
    Result ResourcesGetBuiltinResourceListForType(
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
    Result ResourcesGetBuiltinResourceListForType(
        ResourcesSHandle resources,
        BuiltinResourceType type,
        Ref2D<ReflectedBuiltinResource> resource_list,
        Ref<nuint> resource_size
    );

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    Result ResourcesGetResourceListForType(
        ResourcesSHandle resources,
        ResourceType type,
        ReflectedResource** resource_list,
        nuint* resource_size
    );

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    Result ResourcesGetResourceListForType(
        ResourcesSHandle resources,
        ResourceType type,
        Ref2D<ReflectedResource> resource_list,
        Ref<nuint> resource_size
    );

    [NativeName("spvc_type_array_dimension_is_literal")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
    byte TypeArrayDimensionIsLiteral(TypeSHandle type, uint dimension);

    [NativeName("spvc_type_get_array_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
    uint TypeGetArrayDimension(TypeSHandle type, uint dimension);

    [NativeName("spvc_type_get_base_type_id")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
    uint TypeGetBaseTypeId(TypeSHandle type);

    [NativeName("spvc_type_get_basetype")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
    Basetype TypeGetBasetype(TypeSHandle type);

    [NativeName("spvc_type_get_bit_width")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
    uint TypeGetBitWidth(TypeSHandle type);

    [NativeName("spvc_type_get_columns")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
    uint TypeGetColumns(TypeSHandle type);

    [NativeName("spvc_type_get_image_access_qualifier")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
    Silk.NET.SPIRV.AccessQualifier TypeGetImageAccessQualifier(TypeSHandle type);

    [NativeName("spvc_type_get_image_arrayed")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
    byte TypeGetImageArrayed(TypeSHandle type);

    [NativeName("spvc_type_get_image_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
    Silk.NET.SPIRV.Dim TypeGetImageDimension(TypeSHandle type);

    [NativeName("spvc_type_get_image_is_depth")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
    byte TypeGetImageIsDepth(TypeSHandle type);

    [NativeName("spvc_type_get_image_is_storage")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
    byte TypeGetImageIsStorage(TypeSHandle type);

    [NativeName("spvc_type_get_image_multisampled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
    byte TypeGetImageMultisampled(TypeSHandle type);

    [NativeName("spvc_type_get_image_sampled_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
    uint TypeGetImageSampledType(TypeSHandle type);

    [NativeName("spvc_type_get_image_storage_format")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
    Silk.NET.SPIRV.ImageFormat TypeGetImageStorageFormat(TypeSHandle type);

    [NativeName("spvc_type_get_member_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
    uint TypeGetMemberType(TypeSHandle type, uint index);

    [NativeName("spvc_type_get_num_array_dimensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
    uint TypeGetNumArrayDimensions(TypeSHandle type);

    [NativeName("spvc_type_get_num_member_types")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
    uint TypeGetNumMemberTypes(TypeSHandle type);

    [NativeName("spvc_type_get_storage_class")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
    Silk.NET.SPIRV.StorageClass TypeGetStorageClass(TypeSHandle type);

    [NativeName("spvc_type_get_vector_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
    uint TypeGetVectorSize(TypeSHandle type);
}
