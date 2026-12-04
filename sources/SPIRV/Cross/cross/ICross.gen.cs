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
        static abstract CResult CompilerAddHeaderLine(CCompilerSHandle compiler, sbyte* line);

        [NativeName("spvc_compiler_add_header_line")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
        static abstract CResult CompilerAddHeaderLine(CCompilerSHandle compiler, Ref<sbyte> line);

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        static abstract byte CompilerBufferGetHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id,
            uint* counter_id
        );

        [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
        static abstract byte CompilerBufferGetHlslCounterBuffer(
            CCompilerSHandle compiler,
            uint id,
            Ref<uint> counter_id
        );

        [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
        static abstract byte CompilerBufferIsHlslCounterBuffer(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_build_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
        static abstract CResult CompilerBuildCombinedImageSamplers(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        static abstract CResult CompilerBuildDummySamplerForCombinedImages(
            CCompilerSHandle compiler,
            uint* id
        );

        [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
        )]
        static abstract CResult CompilerBuildDummySamplerForCombinedImages(
            CCompilerSHandle compiler,
            Ref<uint> id
        );

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        static abstract CResult CompilerCompile(CCompilerSHandle compiler, sbyte** source);

        [NativeName("spvc_compiler_compile")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
        static abstract CResult CompilerCompile(CCompilerSHandle compiler, Ref2D<sbyte> source);

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        static abstract CResult CompilerCreateCompilerOptions(
            CCompilerSHandle compiler,
            CCompilerOptionsSHandle* options
        );

        [NativeName("spvc_compiler_create_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
        static abstract CResult CompilerCreateCompilerOptions(
            CCompilerSHandle compiler,
            Ref<CCompilerOptionsSHandle> options
        );

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        static abstract CResult CompilerCreateShaderResources(
            CCompilerSHandle compiler,
            CResourcesSHandle* resources
        );

        [NativeName("spvc_compiler_create_shader_resources")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
        static abstract CResult CompilerCreateShaderResources(
            CCompilerSHandle compiler,
            Ref<CResourcesSHandle> resources
        );

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        static abstract CResult CompilerCreateShaderResourcesForActiveVariables(
            CCompilerSHandle compiler,
            CResourcesSHandle* resources,
            CSetSHandle active
        );

        [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
        )]
        static abstract CResult CompilerCreateShaderResourcesForActiveVariables(
            CCompilerSHandle compiler,
            Ref<CResourcesSHandle> resources,
            CSetSHandle active
        );

        [NativeName("spvc_compiler_flatten_buffer_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
        static abstract CResult CompilerFlattenBufferBlock(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        static abstract CResult CompilerGetActiveBufferRanges(
            CCompilerSHandle compiler,
            uint id,
            CBufferRange** ranges,
            nuint* num_ranges
        );

        [NativeName("spvc_compiler_get_active_buffer_ranges")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
        static abstract CResult CompilerGetActiveBufferRanges(
            CCompilerSHandle compiler,
            uint id,
            Ref2D<CBufferRange> ranges,
            Ref<nuint> num_ranges
        );

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        static abstract CResult CompilerGetActiveInterfaceVariables(
            CCompilerSHandle compiler,
            CSetSHandle* set
        );

        [NativeName("spvc_compiler_get_active_interface_variables")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
        static abstract CResult CompilerGetActiveInterfaceVariables(
            CCompilerSHandle compiler,
            Ref<CSetSHandle> set
        );

        [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_binary_offset_for_decoration"
        )]
        static abstract byte CompilerGetBinaryOffsetForDecoration(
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
        static abstract byte CompilerGetBinaryOffsetForDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            Ref<uint> word_offset
        );

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        static abstract CResult CompilerGetBufferBlockDecorations(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_** decorations,
            nuint* num_decorations
        );

        [NativeName("spvc_compiler_get_buffer_block_decorations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
        static abstract CResult CompilerGetBufferBlockDecorations(
            CCompilerSHandle compiler,
            uint id,
            Ref2D<SpvDecoration_> decorations,
            Ref<nuint> num_decorations
        );

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        static abstract sbyte* CompilerGetCleansedEntryPointName(
            CCompilerSHandle compiler,
            sbyte* name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
        static abstract Ptr<sbyte> CompilerGetCleansedEntryPointName(
            CCompilerSHandle compiler,
            Ref<sbyte> name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        static abstract CResult CompilerGetCombinedImageSamplers(
            CCompilerSHandle compiler,
            CCombinedImageSampler** samplers,
            nuint* num_samplers
        );

        [NativeName("spvc_compiler_get_combined_image_samplers")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
        static abstract CResult CompilerGetCombinedImageSamplers(
            CCompilerSHandle compiler,
            Ref2D<CCombinedImageSampler> samplers,
            Ref<nuint> num_samplers
        );

        [NativeName("spvc_compiler_get_constant_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
        static abstract CConstantSHandle CompilerGetConstantHandle(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_current_id_bound")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
        static abstract uint CompilerGetCurrentIdBound(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        static abstract CResult CompilerGetDeclaredCapabilities(
            CCompilerSHandle compiler,
            CapabilityHandle* capabilities,
            nuint* num_capabilities
        );

        [NativeName("spvc_compiler_get_declared_capabilities")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
        static abstract CResult CompilerGetDeclaredCapabilities(
            CCompilerSHandle compiler,
            Ref<CapabilityHandle> capabilities,
            Ref<nuint> num_capabilities
        );

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        static abstract CResult CompilerGetDeclaredExtensions(
            CCompilerSHandle compiler,
            sbyte*** extensions,
            nuint* num_extensions
        );

        [NativeName("spvc_compiler_get_declared_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
        static abstract CResult CompilerGetDeclaredExtensions(
            CCompilerSHandle compiler,
            Ref3D<sbyte> extensions,
            Ref<nuint> num_extensions
        );

        [NativeName("spvc_compiler_get_declared_struct_member_size")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_member_size"
        )]
        static abstract CResult CompilerGetDeclaredStructMemberSize(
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
        static abstract CResult CompilerGetDeclaredStructMemberSize(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<nuint> size
        );

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        static abstract CResult CompilerGetDeclaredStructSize(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint* size
        );

        [NativeName("spvc_compiler_get_declared_struct_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
        static abstract CResult CompilerGetDeclaredStructSize(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            Ref<nuint> size
        );

        [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
        )]
        static abstract CResult CompilerGetDeclaredStructSizeRuntimeArray(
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
        static abstract CResult CompilerGetDeclaredStructSizeRuntimeArray(
            CCompilerSHandle compiler,
            CTypeSHandle struct_type,
            nuint array_size,
            Ref<nuint> size
        );

        [NativeName("spvc_compiler_get_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
        static abstract uint CompilerGetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        static abstract Ptr<sbyte> CompilerGetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
        static abstract sbyte* CompilerGetDecorationStringRaw(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        static abstract CResult CompilerGetEntryPoints(
            CCompilerSHandle compiler,
            CEntryPoint** entry_points,
            nuint* num_entry_points
        );

        [NativeName("spvc_compiler_get_entry_points")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
        static abstract CResult CompilerGetEntryPoints(
            CCompilerSHandle compiler,
            Ref2D<CEntryPoint> entry_points,
            Ref<nuint> num_entry_points
        );

        [NativeName("spvc_compiler_get_execution_mode_argument")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
        static abstract uint CompilerGetExecutionModeArgument(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        );

        [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
        )]
        static abstract uint CompilerGetExecutionModeArgumentByIndex(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode,
            uint index
        );

        [NativeName("spvc_compiler_get_execution_model")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
        static abstract SpvExecutionModel_ CompilerGetExecutionModel(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        static abstract CResult CompilerGetExecutionModes(
            CCompilerSHandle compiler,
            SpvExecutionMode_** modes,
            nuint* num_modes
        );

        [NativeName("spvc_compiler_get_execution_modes")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
        static abstract CResult CompilerGetExecutionModes(
            CCompilerSHandle compiler,
            Ref2D<SpvExecutionMode_> modes,
            Ref<nuint> num_modes
        );

        [NativeName("spvc_compiler_get_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
        static abstract uint CompilerGetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        static abstract Ptr<sbyte> CompilerGetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
        static abstract sbyte* CompilerGetMemberDecorationStringRaw(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        static abstract Ptr<sbyte> CompilerGetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index
        );

        [NativeName("spvc_compiler_get_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
        static abstract sbyte* CompilerGetMemberNameRaw(
            CCompilerSHandle compiler,
            uint id,
            uint member_index
        );

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        static abstract Ptr<sbyte> CompilerGetName(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
        static abstract sbyte* CompilerGetNameRaw(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_num_required_extensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
        static abstract nuint CompilerGetNumRequiredExtensions(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        static abstract Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_remapped_declared_block_name")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_remapped_declared_block_name"
        )]
        static abstract sbyte* CompilerGetRemappedDeclaredBlockNameRaw(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        static abstract Ptr<sbyte> CompilerGetRequiredExtension(
            CCompilerSHandle compiler,
            nuint index
        );

        [NativeName("spvc_compiler_get_required_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
        static abstract sbyte* CompilerGetRequiredExtensionRaw(
            CCompilerSHandle compiler,
            nuint index
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        static abstract CResult CompilerGetSpecializationConstants(
            CCompilerSHandle compiler,
            CSpecializationConstant** constants,
            nuint* num_constants
        );

        [NativeName("spvc_compiler_get_specialization_constants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
        static abstract CResult CompilerGetSpecializationConstants(
            CCompilerSHandle compiler,
            Ref2D<CSpecializationConstant> constants,
            Ref<nuint> num_constants
        );

        [NativeName("spvc_compiler_get_type_handle")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
        static abstract CTypeSHandle CompilerGetTypeHandle(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
        )]
        static abstract uint CompilerGetWorkGroupSizeSpecializationConstants(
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
        static abstract uint CompilerGetWorkGroupSizeSpecializationConstants(
            CCompilerSHandle compiler,
            Ref<CSpecializationConstant> x,
            Ref<CSpecializationConstant> y,
            Ref<CSpecializationConstant> z
        );

        [NativeName("spvc_compiler_has_active_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
        static abstract byte CompilerHasActiveBuiltin(
            CCompilerSHandle compiler,
            SpvBuiltIn_ builtin,
            SpvStorageClass_ storage
        );

        [NativeName("spvc_compiler_has_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
        static abstract byte CompilerHasDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_has_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
        static abstract byte CompilerHasMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        static abstract CResult CompilerHlslAddResourceBinding(
            CCompilerSHandle compiler,
            CHlslResourceBinding* binding
        );

        [NativeName("spvc_compiler_hlsl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
        static abstract CResult CompilerHlslAddResourceBinding(
            CCompilerSHandle compiler,
            Ref<CHlslResourceBinding> binding
        );

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        static abstract CResult CompilerHlslAddVertexAttributeRemap(
            CCompilerSHandle compiler,
            CHlslVertexAttributeRemap* remap,
            nuint remaps
        );

        [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap"
        )]
        static abstract CResult CompilerHlslAddVertexAttributeRemap(
            CCompilerSHandle compiler,
            Ref<CHlslVertexAttributeRemap> remap,
            nuint remaps
        );

        [NativeName("spvc_compiler_hlsl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
        static abstract byte CompilerHlslIsResourceUsed(
            CCompilerSHandle compiler,
            SpvExecutionModel_ model,
            uint set,
            uint binding
        );

        [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin"
        )]
        static abstract uint CompilerHlslRemapNumWorkgroupsBuiltin(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags"
        )]
        static abstract CResult CompilerHlslSetResourceBindingFlags(
            CCompilerSHandle compiler,
            uint flags
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        static abstract CResult CompilerHlslSetRootConstantsLayout(
            CCompilerSHandle compiler,
            CHlslRootConstants* constant_info,
            nuint count
        );

        [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
        static abstract CResult CompilerHlslSetRootConstantsLayout(
            CCompilerSHandle compiler,
            Ref<CHlslRootConstants> constant_info,
            nuint count
        );

        [NativeName("spvc_compiler_install_compiler_options")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
        static abstract CResult CompilerInstallCompilerOptions(
            CCompilerSHandle compiler,
            CCompilerOptionsSHandle options
        );

        [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
        static abstract CResult CompilerMaskStageOutputByBuiltin(
            CCompilerSHandle compiler,
            SpvBuiltIn_ builtin
        );

        [NativeName("spvc_compiler_mask_stage_output_by_location")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
        static abstract CResult CompilerMaskStageOutputByLocation(
            CCompilerSHandle compiler,
            uint location,
            uint component
        );

        [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set"
        )]
        static abstract CResult CompilerMslAddDiscreteDescriptorSet(
            CCompilerSHandle compiler,
            uint desc_set
        );

        [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
        static abstract CResult CompilerMslAddDynamicBuffer(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            uint index
        );

        [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
        static abstract CResult CompilerMslAddInlineUniformBlock(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        static abstract CResult CompilerMslAddResourceBinding(
            CCompilerSHandle compiler,
            CMslResourceBinding* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
        static abstract CResult CompilerMslAddResourceBinding(
            CCompilerSHandle compiler,
            Ref<CMslResourceBinding> binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        static abstract CResult CompilerMslAddResourceBinding2(
            CCompilerSHandle compiler,
            CMslResourceBinding2* binding
        );

        [NativeName("spvc_compiler_msl_add_resource_binding_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
        static abstract CResult CompilerMslAddResourceBinding2(
            CCompilerSHandle compiler,
            Ref<CMslResourceBinding2> binding
        );

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        static abstract CResult CompilerMslAddShaderInput(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
        static abstract CResult CompilerMslAddShaderInput(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar> input
        );

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        static abstract CResult CompilerMslAddShaderInput2(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar2* input
        );

        [NativeName("spvc_compiler_msl_add_shader_input_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
        static abstract CResult CompilerMslAddShaderInput2(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar2> input
        );

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        static abstract CResult CompilerMslAddShaderOutput(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
        static abstract CResult CompilerMslAddShaderOutput(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar> output
        );

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        static abstract CResult CompilerMslAddShaderOutput2(
            CCompilerSHandle compiler,
            CMslShaderInterfaceVar2* output
        );

        [NativeName("spvc_compiler_msl_add_shader_output_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
        static abstract CResult CompilerMslAddShaderOutput2(
            CCompilerSHandle compiler,
            Ref<CMslShaderInterfaceVar2> output
        );

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        static abstract CResult CompilerMslAddVertexAttribute(
            CCompilerSHandle compiler,
            CMslVertexAttribute* attrs
        );

        [NativeName("spvc_compiler_msl_add_vertex_attribute")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
        static abstract CResult CompilerMslAddVertexAttribute(
            CCompilerSHandle compiler,
            Ref<CMslVertexAttribute> attrs
        );

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding"
        )]
        static abstract uint CompilerMslGetAutomaticResourceBinding(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
        )]
        static abstract uint CompilerMslGetAutomaticResourceBindingSecondary(
            CCompilerSHandle compiler,
            uint id
        );

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        static abstract Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix"
        )]
        static abstract sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
        static abstract byte CompilerMslIsRasterizationDisabled(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_is_resource_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
        static abstract byte CompilerMslIsResourceUsed(
            CCompilerSHandle compiler,
            SpvExecutionModel_ model,
            uint set,
            uint binding
        );

        [NativeName("spvc_compiler_msl_is_shader_input_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
        static abstract byte CompilerMslIsShaderInputUsed(CCompilerSHandle compiler, uint location);

        [NativeName("spvc_compiler_msl_is_shader_output_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
        static abstract byte CompilerMslIsShaderOutputUsed(
            CCompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
        static abstract byte CompilerMslIsVertexAttributeUsed(
            CCompilerSHandle compiler,
            uint location
        );

        [NativeName("spvc_compiler_msl_needs_aux_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
        static abstract byte CompilerMslNeedsAuxBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
        static abstract byte CompilerMslNeedsBufferSizeBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem"
        )]
        static abstract byte CompilerMslNeedsInputThreadgroupMem(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
        static abstract byte CompilerMslNeedsOutputBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
        static abstract byte CompilerMslNeedsPatchOutputBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
        static abstract byte CompilerMslNeedsSwizzleBuffer(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        static abstract CResult CompilerMslRemapConstexprSampler(
            CCompilerSHandle compiler,
            uint id,
            CMslConstexprSampler* sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
        static abstract CResult CompilerMslRemapConstexprSampler(
            CCompilerSHandle compiler,
            uint id,
            Ref<CMslConstexprSampler> sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
        )]
        static abstract CResult CompilerMslRemapConstexprSamplerByBinding(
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
        static abstract CResult CompilerMslRemapConstexprSamplerByBinding(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<CMslConstexprSampler> sampler
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
        )]
        static abstract CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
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
        static abstract CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
            CCompilerSHandle compiler,
            uint desc_set,
            uint binding,
            Ref<CMslConstexprSampler> sampler,
            Ref<CMslSamplerYcbcrConversion> conv
        );

        [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr"
        )]
        static abstract CResult CompilerMslRemapConstexprSamplerYcbcr(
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
        static abstract CResult CompilerMslRemapConstexprSamplerYcbcr(
            CCompilerSHandle compiler,
            uint id,
            Ref<CMslConstexprSampler> sampler,
            Ref<CMslSamplerYcbcrConversion> conv
        );

        [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
        )]
        static abstract CResult CompilerMslSetArgumentBufferDeviceAddressSpace(
            CCompilerSHandle compiler,
            uint desc_set,
            byte device_address
        );

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        static abstract CResult CompilerMslSetCombinedSamplerSuffix(
            CCompilerSHandle compiler,
            sbyte* suffix
        );

        [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix"
        )]
        static abstract CResult CompilerMslSetCombinedSamplerSuffix(
            CCompilerSHandle compiler,
            Ref<sbyte> suffix
        );

        [NativeName("spvc_compiler_msl_set_fragment_output_components")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_msl_set_fragment_output_components"
        )]
        static abstract CResult CompilerMslSetFragmentOutputComponents(
            CCompilerSHandle compiler,
            uint location,
            uint components
        );

        [NativeName("spvc_compiler_options_set_bool")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
        static abstract CResult CompilerOptionsSetBool(
            CCompilerOptionsSHandle options,
            CCompilerOption option,
            byte value
        );

        [NativeName("spvc_compiler_options_set_uint")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
        static abstract CResult CompilerOptionsSetUint(
            CCompilerOptionsSHandle options,
            CCompilerOption option,
            uint value
        );

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        static abstract CResult CompilerRenameEntryPoint(
            CCompilerSHandle compiler,
            sbyte* old_name,
            sbyte* new_name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_rename_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
        static abstract CResult CompilerRenameEntryPoint(
            CCompilerSHandle compiler,
            Ref<sbyte> old_name,
            Ref<sbyte> new_name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        static abstract CResult CompilerRequireExtension(CCompilerSHandle compiler, sbyte* ext);

        [NativeName("spvc_compiler_require_extension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
        static abstract CResult CompilerRequireExtension(CCompilerSHandle compiler, Ref<sbyte> ext);

        [NativeName("spvc_compiler_set_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
        static abstract void CompilerSetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            uint argument
        );

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        static abstract void CompilerSetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
        static abstract void CompilerSetDecorationString(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration,
            Ref<sbyte> argument
        );

        [NativeName("spvc_compiler_set_enabled_interface_variables")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_enabled_interface_variables"
        )]
        static abstract CResult CompilerSetEnabledInterfaceVariables(
            CCompilerSHandle compiler,
            CSetSHandle set
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        static abstract CResult CompilerSetEntryPoint(
            CCompilerSHandle compiler,
            sbyte* name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_set_entry_point")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
        static abstract CResult CompilerSetEntryPoint(
            CCompilerSHandle compiler,
            Ref<sbyte> name,
            SpvExecutionModel_ model
        );

        [NativeName("spvc_compiler_set_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
        static abstract void CompilerSetExecutionMode(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        );

        [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_set_execution_mode_with_arguments"
        )]
        static abstract void CompilerSetExecutionModeWithArguments(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode,
            uint arg0,
            uint arg1,
            uint arg2
        );

        [NativeName("spvc_compiler_set_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
        static abstract void CompilerSetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            uint argument
        );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        static abstract void CompilerSetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_member_decoration_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
        static abstract void CompilerSetMemberDecorationString(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration,
            Ref<sbyte> argument
        );

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        static abstract void CompilerSetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            sbyte* argument
        );

        [NativeName("spvc_compiler_set_member_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
        static abstract void CompilerSetMemberName(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            Ref<sbyte> argument
        );

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        static abstract void CompilerSetName(CCompilerSHandle compiler, uint id, sbyte* argument);

        [NativeName("spvc_compiler_set_name")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
        static abstract void CompilerSetName(
            CCompilerSHandle compiler,
            uint id,
            Ref<sbyte> argument
        );

        [NativeName("spvc_compiler_type_struct_member_array_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_array_stride"
        )]
        static abstract CResult CompilerTypeStructMemberArrayStride(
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
        static abstract CResult CompilerTypeStructMemberArrayStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> stride
        );

        [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_compiler_type_struct_member_matrix_stride"
        )]
        static abstract CResult CompilerTypeStructMemberMatrixStride(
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
        static abstract CResult CompilerTypeStructMemberMatrixStride(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> stride
        );

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        static abstract CResult CompilerTypeStructMemberOffset(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            uint* offset
        );

        [NativeName("spvc_compiler_type_struct_member_offset")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
        static abstract CResult CompilerTypeStructMemberOffset(
            CCompilerSHandle compiler,
            CTypeSHandle type,
            uint index,
            Ref<uint> offset
        );

        [NativeName("spvc_compiler_unset_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
        static abstract void CompilerUnsetDecoration(
            CCompilerSHandle compiler,
            uint id,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_unset_execution_mode")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
        static abstract void CompilerUnsetExecutionMode(
            CCompilerSHandle compiler,
            SpvExecutionMode_ mode
        );

        [NativeName("spvc_compiler_unset_member_decoration")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
        static abstract void CompilerUnsetMemberDecoration(
            CCompilerSHandle compiler,
            uint id,
            uint member_index,
            SpvDecoration_ decoration
        );

        [NativeName("spvc_compiler_update_active_builtins")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
        static abstract void CompilerUpdateActiveBuiltins(CCompilerSHandle compiler);

        [NativeName("spvc_compiler_variable_is_depth_or_compare")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
        static abstract byte CompilerVariableIsDepthOrCompare(CCompilerSHandle compiler, uint id);

        [NativeName("spvc_constant_get_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
        static abstract float ConstantGetScalarFp16(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
        static abstract float ConstantGetScalarFp32(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
        static abstract double ConstantGetScalarFp64(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
        static abstract int ConstantGetScalarI16(CConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
        static abstract int ConstantGetScalarI32(CConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
        static abstract long ConstantGetScalarI64(CConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
        static abstract int ConstantGetScalarI8(CConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
        static abstract uint ConstantGetScalarU16(CConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
        static abstract uint ConstantGetScalarU32(CConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
        static abstract ulong ConstantGetScalarU64(
            CConstantSHandle constant,
            uint column,
            uint row
        );

        [NativeName("spvc_constant_get_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
        static abstract uint ConstantGetScalarU8(CConstantSHandle constant, uint column, uint row);

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        static abstract void ConstantGetSubconstants(
            CConstantSHandle constant,
            uint** constituents,
            nuint* count
        );

        [NativeName("spvc_constant_get_subconstants")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
        static abstract void ConstantGetSubconstants(
            CConstantSHandle constant,
            Ref2D<uint> constituents,
            Ref<nuint> count
        );

        [NativeName("spvc_constant_get_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
        static abstract uint ConstantGetType(CConstantSHandle constant);

        [NativeName("spvc_constant_set_scalar_fp16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
        static abstract void ConstantSetScalarFp16(
            CConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        );

        [NativeName("spvc_constant_set_scalar_fp32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
        static abstract void ConstantSetScalarFp32(
            CConstantSHandle constant,
            uint column,
            uint row,
            float value
        );

        [NativeName("spvc_constant_set_scalar_fp64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
        static abstract void ConstantSetScalarFp64(
            CConstantSHandle constant,
            uint column,
            uint row,
            double value
        );

        [NativeName("spvc_constant_set_scalar_i16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
        static abstract void ConstantSetScalarI16(
            CConstantSHandle constant,
            uint column,
            uint row,
            short value
        );

        [NativeName("spvc_constant_set_scalar_i32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
        static abstract void ConstantSetScalarI32(
            CConstantSHandle constant,
            uint column,
            uint row,
            int value
        );

        [NativeName("spvc_constant_set_scalar_i64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
        static abstract void ConstantSetScalarI64(
            CConstantSHandle constant,
            uint column,
            uint row,
            long value
        );

        [NativeName("spvc_constant_set_scalar_i8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
        static abstract void ConstantSetScalarI8(
            CConstantSHandle constant,
            uint column,
            uint row,
            sbyte value
        );

        [NativeName("spvc_constant_set_scalar_u16")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
        static abstract void ConstantSetScalarU16(
            CConstantSHandle constant,
            uint column,
            uint row,
            ushort value
        );

        [NativeName("spvc_constant_set_scalar_u32")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
        static abstract void ConstantSetScalarU32(
            CConstantSHandle constant,
            uint column,
            uint row,
            uint value
        );

        [NativeName("spvc_constant_set_scalar_u64")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
        static abstract void ConstantSetScalarU64(
            CConstantSHandle constant,
            uint column,
            uint row,
            ulong value
        );

        [NativeName("spvc_constant_set_scalar_u8")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
        static abstract void ConstantSetScalarU8(
            CConstantSHandle constant,
            uint column,
            uint row,
            byte value
        );

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        static abstract CResult ContextCreate(CContextSHandle* context);

        [NativeName("spvc_context_create")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
        static abstract CResult ContextCreate(Ref<CContextSHandle> context);

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        static abstract CResult ContextCreateCompiler(
            CContextSHandle context,
            CBackend backend,
            CParsedIrSHandle parsed_ir,
            CCaptureMode mode,
            CCompilerSHandle* compiler
        );

        [NativeName("spvc_context_create_compiler")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
        static abstract CResult ContextCreateCompiler(
            CContextSHandle context,
            CBackend backend,
            CParsedIrSHandle parsed_ir,
            CCaptureMode mode,
            Ref<CCompilerSHandle> compiler
        );

        [NativeName("spvc_context_destroy")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
        static abstract void ContextDestroy(CContextSHandle context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        static abstract Ptr<sbyte> ContextGetLastErrorString(CContextSHandle context);

        [NativeName("spvc_context_get_last_error_string")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
        static abstract sbyte* ContextGetLastErrorStringRaw(CContextSHandle context);

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        static abstract CResult ContextParseSpirv(
            CContextSHandle context,
            uint* spirv,
            nuint word_count,
            CParsedIrSHandle* parsed_ir
        );

        [NativeName("spvc_context_parse_spirv")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
        static abstract CResult ContextParseSpirv(
            CContextSHandle context,
            Ref<uint> spirv,
            nuint word_count,
            Ref<CParsedIrSHandle> parsed_ir
        );

        [NativeName("spvc_context_release_allocations")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
        static abstract void ContextReleaseAllocations(CContextSHandle context);

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        static abstract void ContextSetErrorCallback(
            CContextSHandle context,
            CErrorCallback cb,
            void* userdata
        );

        [NativeName("spvc_context_set_error_callback")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
        static abstract void ContextSetErrorCallback(
            CContextSHandle context,
            CErrorCallback cb,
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
        static abstract void HlslResourceBindingInit(CHlslResourceBinding* binding);

        [NativeName("spvc_hlsl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
        static abstract void HlslResourceBindingInit(Ref<CHlslResourceBinding> binding);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        static abstract void MslConstexprSamplerInit(CMslConstexprSampler* sampler);

        [NativeName("spvc_msl_constexpr_sampler_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
        static abstract void MslConstexprSamplerInit(Ref<CMslConstexprSampler> sampler);

        [NativeName("spvc_msl_get_aux_buffer_struct_version")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_get_aux_buffer_struct_version")]
        static abstract uint MslGetAuxBufferStructVersion();

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        static abstract void MslResourceBindingInit(CMslResourceBinding* binding);

        [NativeName("spvc_msl_resource_binding_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
        static abstract void MslResourceBindingInit(Ref<CMslResourceBinding> binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        static abstract void MslResourceBindingInit2(CMslResourceBinding2* binding);

        [NativeName("spvc_msl_resource_binding_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
        static abstract void MslResourceBindingInit2(Ref<CMslResourceBinding2> binding);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        static abstract void MslSamplerYcbcrConversionInit(CMslSamplerYcbcrConversion* conv);

        [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
        static abstract void MslSamplerYcbcrConversionInit(Ref<CMslSamplerYcbcrConversion> conv);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        static abstract void MslShaderInputInit(CMslShaderInterfaceVar* input);

        [NativeName("spvc_msl_shader_input_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
        static abstract void MslShaderInputInit(Ref<CMslShaderInterfaceVar> input);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        static abstract void MslShaderInterfaceVarInit(CMslShaderInterfaceVar* var);

        [NativeName("spvc_msl_shader_interface_var_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
        static abstract void MslShaderInterfaceVarInit(Ref<CMslShaderInterfaceVar> var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        static abstract void MslShaderInterfaceVarInit2(CMslShaderInterfaceVar2* var);

        [NativeName("spvc_msl_shader_interface_var_init_2")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
        static abstract void MslShaderInterfaceVarInit2(Ref<CMslShaderInterfaceVar2> var);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        static abstract void MslVertexAttributeInit(CMslVertexAttribute* attr);

        [NativeName("spvc_msl_vertex_attribute_init")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
        static abstract void MslVertexAttributeInit(Ref<CMslVertexAttribute> attr);

        [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
        [NativeFunction(
            "spirv-cross",
            EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
        )]
        static abstract CResult ResourcesGetBuiltinResourceListForType(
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
        static abstract CResult ResourcesGetBuiltinResourceListForType(
            CResourcesSHandle resources,
            CBuiltinResourceType type,
            Ref2D<CReflectedBuiltinResource> resource_list,
            Ref<nuint> resource_size
        );

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        static abstract CResult ResourcesGetResourceListForType(
            CResourcesSHandle resources,
            CResourceType type,
            CReflectedResource** resource_list,
            nuint* resource_size
        );

        [NativeName("spvc_resources_get_resource_list_for_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
        static abstract CResult ResourcesGetResourceListForType(
            CResourcesSHandle resources,
            CResourceType type,
            Ref2D<CReflectedResource> resource_list,
            Ref<nuint> resource_size
        );

        [NativeName("spvc_type_array_dimension_is_literal")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
        static abstract byte TypeArrayDimensionIsLiteral(CTypeSHandle type, uint dimension);

        [NativeName("spvc_type_get_array_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
        static abstract uint TypeGetArrayDimension(CTypeSHandle type, uint dimension);

        [NativeName("spvc_type_get_base_type_id")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
        static abstract uint TypeGetBaseTypeId(CTypeSHandle type);

        [NativeName("spvc_type_get_basetype")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
        static abstract CBasetype TypeGetBasetype(CTypeSHandle type);

        [NativeName("spvc_type_get_bit_width")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
        static abstract uint TypeGetBitWidth(CTypeSHandle type);

        [NativeName("spvc_type_get_columns")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
        static abstract uint TypeGetColumns(CTypeSHandle type);

        [NativeName("spvc_type_get_image_access_qualifier")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
        static abstract SpvAccessQualifier_ TypeGetImageAccessQualifier(CTypeSHandle type);

        [NativeName("spvc_type_get_image_arrayed")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
        static abstract byte TypeGetImageArrayed(CTypeSHandle type);

        [NativeName("spvc_type_get_image_dimension")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
        static abstract SpvDim_ TypeGetImageDimension(CTypeSHandle type);

        [NativeName("spvc_type_get_image_is_depth")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
        static abstract byte TypeGetImageIsDepth(CTypeSHandle type);

        [NativeName("spvc_type_get_image_is_storage")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
        static abstract byte TypeGetImageIsStorage(CTypeSHandle type);

        [NativeName("spvc_type_get_image_multisampled")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
        static abstract byte TypeGetImageMultisampled(CTypeSHandle type);

        [NativeName("spvc_type_get_image_sampled_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
        static abstract uint TypeGetImageSampledType(CTypeSHandle type);

        [NativeName("spvc_type_get_image_storage_format")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
        static abstract SpvImageFormat_ TypeGetImageStorageFormat(CTypeSHandle type);

        [NativeName("spvc_type_get_member_type")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
        static abstract uint TypeGetMemberType(CTypeSHandle type, uint index);

        [NativeName("spvc_type_get_num_array_dimensions")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
        static abstract uint TypeGetNumArrayDimensions(CTypeSHandle type);

        [NativeName("spvc_type_get_num_member_types")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
        static abstract uint TypeGetNumMemberTypes(CTypeSHandle type);

        [NativeName("spvc_type_get_storage_class")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
        static abstract SpvStorageClass_ TypeGetStorageClass(CTypeSHandle type);

        [NativeName("spvc_type_get_vector_size")]
        [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
        static abstract uint TypeGetVectorSize(CTypeSHandle type);
    }

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    CResult CompilerAddHeaderLine(CCompilerSHandle compiler, sbyte* line);

    [NativeName("spvc_compiler_add_header_line")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_add_header_line")]
    CResult CompilerAddHeaderLine(CCompilerSHandle compiler, Ref<sbyte> line);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    byte CompilerBufferGetHlslCounterBuffer(CCompilerSHandle compiler, uint id, uint* counter_id);

    [NativeName("spvc_compiler_buffer_get_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_get_hlsl_counter_buffer")]
    byte CompilerBufferGetHlslCounterBuffer(
        CCompilerSHandle compiler,
        uint id,
        Ref<uint> counter_id
    );

    [NativeName("spvc_compiler_buffer_is_hlsl_counter_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_buffer_is_hlsl_counter_buffer")]
    byte CompilerBufferIsHlslCounterBuffer(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_build_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_build_combined_image_samplers")]
    CResult CompilerBuildCombinedImageSamplers(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    CResult CompilerBuildDummySamplerForCombinedImages(CCompilerSHandle compiler, uint* id);

    [NativeName("spvc_compiler_build_dummy_sampler_for_combined_images")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_build_dummy_sampler_for_combined_images"
    )]
    CResult CompilerBuildDummySamplerForCombinedImages(CCompilerSHandle compiler, Ref<uint> id);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    CResult CompilerCompile(CCompilerSHandle compiler, sbyte** source);

    [NativeName("spvc_compiler_compile")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_compile")]
    CResult CompilerCompile(CCompilerSHandle compiler, Ref2D<sbyte> source);

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    CResult CompilerCreateCompilerOptions(
        CCompilerSHandle compiler,
        CCompilerOptionsSHandle* options
    );

    [NativeName("spvc_compiler_create_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_compiler_options")]
    CResult CompilerCreateCompilerOptions(
        CCompilerSHandle compiler,
        Ref<CCompilerOptionsSHandle> options
    );

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    CResult CompilerCreateShaderResources(CCompilerSHandle compiler, CResourcesSHandle* resources);

    [NativeName("spvc_compiler_create_shader_resources")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_create_shader_resources")]
    CResult CompilerCreateShaderResources(
        CCompilerSHandle compiler,
        Ref<CResourcesSHandle> resources
    );

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    CResult CompilerCreateShaderResourcesForActiveVariables(
        CCompilerSHandle compiler,
        CResourcesSHandle* resources,
        CSetSHandle active
    );

    [NativeName("spvc_compiler_create_shader_resources_for_active_variables")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_create_shader_resources_for_active_variables"
    )]
    CResult CompilerCreateShaderResourcesForActiveVariables(
        CCompilerSHandle compiler,
        Ref<CResourcesSHandle> resources,
        CSetSHandle active
    );

    [NativeName("spvc_compiler_flatten_buffer_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_flatten_buffer_block")]
    CResult CompilerFlattenBufferBlock(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    CResult CompilerGetActiveBufferRanges(
        CCompilerSHandle compiler,
        uint id,
        CBufferRange** ranges,
        nuint* num_ranges
    );

    [NativeName("spvc_compiler_get_active_buffer_ranges")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_buffer_ranges")]
    CResult CompilerGetActiveBufferRanges(
        CCompilerSHandle compiler,
        uint id,
        Ref2D<CBufferRange> ranges,
        Ref<nuint> num_ranges
    );

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    CResult CompilerGetActiveInterfaceVariables(CCompilerSHandle compiler, CSetSHandle* set);

    [NativeName("spvc_compiler_get_active_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_active_interface_variables")]
    CResult CompilerGetActiveInterfaceVariables(CCompilerSHandle compiler, Ref<CSetSHandle> set);

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    byte CompilerGetBinaryOffsetForDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        uint* word_offset
    );

    [NativeName("spvc_compiler_get_binary_offset_for_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_binary_offset_for_decoration")]
    byte CompilerGetBinaryOffsetForDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        Ref<uint> word_offset
    );

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    CResult CompilerGetBufferBlockDecorations(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_** decorations,
        nuint* num_decorations
    );

    [NativeName("spvc_compiler_get_buffer_block_decorations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_buffer_block_decorations")]
    CResult CompilerGetBufferBlockDecorations(
        CCompilerSHandle compiler,
        uint id,
        Ref2D<SpvDecoration_> decorations,
        Ref<nuint> num_decorations
    );

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    sbyte* CompilerGetCleansedEntryPointName(
        CCompilerSHandle compiler,
        sbyte* name,
        SpvExecutionModel_ model
    );

    [NativeName("spvc_compiler_get_cleansed_entry_point_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_cleansed_entry_point_name")]
    Ptr<sbyte> CompilerGetCleansedEntryPointName(
        CCompilerSHandle compiler,
        Ref<sbyte> name,
        SpvExecutionModel_ model
    );

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    CResult CompilerGetCombinedImageSamplers(
        CCompilerSHandle compiler,
        CCombinedImageSampler** samplers,
        nuint* num_samplers
    );

    [NativeName("spvc_compiler_get_combined_image_samplers")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_combined_image_samplers")]
    CResult CompilerGetCombinedImageSamplers(
        CCompilerSHandle compiler,
        Ref2D<CCombinedImageSampler> samplers,
        Ref<nuint> num_samplers
    );

    [NativeName("spvc_compiler_get_constant_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_constant_handle")]
    CConstantSHandle CompilerGetConstantHandle(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_current_id_bound")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_current_id_bound")]
    uint CompilerGetCurrentIdBound(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    CResult CompilerGetDeclaredCapabilities(
        CCompilerSHandle compiler,
        CapabilityHandle* capabilities,
        nuint* num_capabilities
    );

    [NativeName("spvc_compiler_get_declared_capabilities")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_capabilities")]
    CResult CompilerGetDeclaredCapabilities(
        CCompilerSHandle compiler,
        Ref<CapabilityHandle> capabilities,
        Ref<nuint> num_capabilities
    );

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    CResult CompilerGetDeclaredExtensions(
        CCompilerSHandle compiler,
        sbyte*** extensions,
        nuint* num_extensions
    );

    [NativeName("spvc_compiler_get_declared_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_extensions")]
    CResult CompilerGetDeclaredExtensions(
        CCompilerSHandle compiler,
        Ref3D<sbyte> extensions,
        Ref<nuint> num_extensions
    );

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    CResult CompilerGetDeclaredStructMemberSize(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        nuint* size
    );

    [NativeName("spvc_compiler_get_declared_struct_member_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_member_size")]
    CResult CompilerGetDeclaredStructMemberSize(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<nuint> size
    );

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    CResult CompilerGetDeclaredStructSize(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        nuint* size
    );

    [NativeName("spvc_compiler_get_declared_struct_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_declared_struct_size")]
    CResult CompilerGetDeclaredStructSize(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        Ref<nuint> size
    );

    [NativeName("spvc_compiler_get_declared_struct_size_runtime_array")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_declared_struct_size_runtime_array"
    )]
    CResult CompilerGetDeclaredStructSizeRuntimeArray(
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
    CResult CompilerGetDeclaredStructSizeRuntimeArray(
        CCompilerSHandle compiler,
        CTypeSHandle struct_type,
        nuint array_size,
        Ref<nuint> size
    );

    [NativeName("spvc_compiler_get_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration")]
    uint CompilerGetDecoration(CCompilerSHandle compiler, uint id, SpvDecoration_ decoration);

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    Ptr<sbyte> CompilerGetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    );

    [NativeName("spvc_compiler_get_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_decoration_string")]
    sbyte* CompilerGetDecorationStringRaw(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration
    );

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    CResult CompilerGetEntryPoints(
        CCompilerSHandle compiler,
        CEntryPoint** entry_points,
        nuint* num_entry_points
    );

    [NativeName("spvc_compiler_get_entry_points")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_entry_points")]
    CResult CompilerGetEntryPoints(
        CCompilerSHandle compiler,
        Ref2D<CEntryPoint> entry_points,
        Ref<nuint> num_entry_points
    );

    [NativeName("spvc_compiler_get_execution_mode_argument")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_mode_argument")]
    uint CompilerGetExecutionModeArgument(CCompilerSHandle compiler, SpvExecutionMode_ mode);

    [NativeName("spvc_compiler_get_execution_mode_argument_by_index")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_execution_mode_argument_by_index"
    )]
    uint CompilerGetExecutionModeArgumentByIndex(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode,
        uint index
    );

    [NativeName("spvc_compiler_get_execution_model")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_model")]
    SpvExecutionModel_ CompilerGetExecutionModel(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    CResult CompilerGetExecutionModes(
        CCompilerSHandle compiler,
        SpvExecutionMode_** modes,
        nuint* num_modes
    );

    [NativeName("spvc_compiler_get_execution_modes")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_execution_modes")]
    CResult CompilerGetExecutionModes(
        CCompilerSHandle compiler,
        Ref2D<SpvExecutionMode_> modes,
        Ref<nuint> num_modes
    );

    [NativeName("spvc_compiler_get_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration")]
    uint CompilerGetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    );

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    Ptr<sbyte> CompilerGetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    );

    [NativeName("spvc_compiler_get_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_decoration_string")]
    sbyte* CompilerGetMemberDecorationStringRaw(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    );

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    Ptr<sbyte> CompilerGetMemberName(CCompilerSHandle compiler, uint id, uint member_index);

    [NativeName("spvc_compiler_get_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_member_name")]
    sbyte* CompilerGetMemberNameRaw(CCompilerSHandle compiler, uint id, uint member_index);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    Ptr<sbyte> CompilerGetName(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_name")]
    sbyte* CompilerGetNameRaw(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_num_required_extensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_num_required_extensions")]
    nuint CompilerGetNumRequiredExtensions(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    Ptr<sbyte> CompilerGetRemappedDeclaredBlockName(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_remapped_declared_block_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_remapped_declared_block_name")]
    sbyte* CompilerGetRemappedDeclaredBlockNameRaw(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    Ptr<sbyte> CompilerGetRequiredExtension(CCompilerSHandle compiler, nuint index);

    [NativeName("spvc_compiler_get_required_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_required_extension")]
    sbyte* CompilerGetRequiredExtensionRaw(CCompilerSHandle compiler, nuint index);

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    CResult CompilerGetSpecializationConstants(
        CCompilerSHandle compiler,
        CSpecializationConstant** constants,
        nuint* num_constants
    );

    [NativeName("spvc_compiler_get_specialization_constants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_specialization_constants")]
    CResult CompilerGetSpecializationConstants(
        CCompilerSHandle compiler,
        Ref2D<CSpecializationConstant> constants,
        Ref<nuint> num_constants
    );

    [NativeName("spvc_compiler_get_type_handle")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_get_type_handle")]
    CTypeSHandle CompilerGetTypeHandle(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_get_work_group_size_specialization_constants")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_get_work_group_size_specialization_constants"
    )]
    uint CompilerGetWorkGroupSizeSpecializationConstants(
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
    uint CompilerGetWorkGroupSizeSpecializationConstants(
        CCompilerSHandle compiler,
        Ref<CSpecializationConstant> x,
        Ref<CSpecializationConstant> y,
        Ref<CSpecializationConstant> z
    );

    [NativeName("spvc_compiler_has_active_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_active_builtin")]
    byte CompilerHasActiveBuiltin(
        CCompilerSHandle compiler,
        SpvBuiltIn_ builtin,
        SpvStorageClass_ storage
    );

    [NativeName("spvc_compiler_has_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_decoration")]
    byte CompilerHasDecoration(CCompilerSHandle compiler, uint id, SpvDecoration_ decoration);

    [NativeName("spvc_compiler_has_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_has_member_decoration")]
    byte CompilerHasMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    );

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    CResult CompilerHlslAddResourceBinding(
        CCompilerSHandle compiler,
        CHlslResourceBinding* binding
    );

    [NativeName("spvc_compiler_hlsl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_resource_binding")]
    CResult CompilerHlslAddResourceBinding(
        CCompilerSHandle compiler,
        Ref<CHlslResourceBinding> binding
    );

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    CResult CompilerHlslAddVertexAttributeRemap(
        CCompilerSHandle compiler,
        CHlslVertexAttributeRemap* remap,
        nuint remaps
    );

    [NativeName("spvc_compiler_hlsl_add_vertex_attribute_remap")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_add_vertex_attribute_remap")]
    CResult CompilerHlslAddVertexAttributeRemap(
        CCompilerSHandle compiler,
        Ref<CHlslVertexAttributeRemap> remap,
        nuint remaps
    );

    [NativeName("spvc_compiler_hlsl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_is_resource_used")]
    byte CompilerHlslIsResourceUsed(
        CCompilerSHandle compiler,
        SpvExecutionModel_ model,
        uint set,
        uint binding
    );

    [NativeName("spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_remap_num_workgroups_builtin")]
    uint CompilerHlslRemapNumWorkgroupsBuiltin(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_hlsl_set_resource_binding_flags")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_resource_binding_flags")]
    CResult CompilerHlslSetResourceBindingFlags(CCompilerSHandle compiler, uint flags);

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    CResult CompilerHlslSetRootConstantsLayout(
        CCompilerSHandle compiler,
        CHlslRootConstants* constant_info,
        nuint count
    );

    [NativeName("spvc_compiler_hlsl_set_root_constants_layout")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_hlsl_set_root_constants_layout")]
    CResult CompilerHlslSetRootConstantsLayout(
        CCompilerSHandle compiler,
        Ref<CHlslRootConstants> constant_info,
        nuint count
    );

    [NativeName("spvc_compiler_install_compiler_options")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_install_compiler_options")]
    CResult CompilerInstallCompilerOptions(
        CCompilerSHandle compiler,
        CCompilerOptionsSHandle options
    );

    [NativeName("spvc_compiler_mask_stage_output_by_builtin")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_builtin")]
    CResult CompilerMaskStageOutputByBuiltin(CCompilerSHandle compiler, SpvBuiltIn_ builtin);

    [NativeName("spvc_compiler_mask_stage_output_by_location")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_mask_stage_output_by_location")]
    CResult CompilerMaskStageOutputByLocation(
        CCompilerSHandle compiler,
        uint location,
        uint component
    );

    [NativeName("spvc_compiler_msl_add_discrete_descriptor_set")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_discrete_descriptor_set")]
    CResult CompilerMslAddDiscreteDescriptorSet(CCompilerSHandle compiler, uint desc_set);

    [NativeName("spvc_compiler_msl_add_dynamic_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_dynamic_buffer")]
    CResult CompilerMslAddDynamicBuffer(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        uint index
    );

    [NativeName("spvc_compiler_msl_add_inline_uniform_block")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_inline_uniform_block")]
    CResult CompilerMslAddInlineUniformBlock(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding
    );

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    CResult CompilerMslAddResourceBinding(CCompilerSHandle compiler, CMslResourceBinding* binding);

    [NativeName("spvc_compiler_msl_add_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding")]
    CResult CompilerMslAddResourceBinding(
        CCompilerSHandle compiler,
        Ref<CMslResourceBinding> binding
    );

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    CResult CompilerMslAddResourceBinding2(
        CCompilerSHandle compiler,
        CMslResourceBinding2* binding
    );

    [NativeName("spvc_compiler_msl_add_resource_binding_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_resource_binding_2")]
    CResult CompilerMslAddResourceBinding2(
        CCompilerSHandle compiler,
        Ref<CMslResourceBinding2> binding
    );

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    CResult CompilerMslAddShaderInput(CCompilerSHandle compiler, CMslShaderInterfaceVar* input);

    [NativeName("spvc_compiler_msl_add_shader_input")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input")]
    CResult CompilerMslAddShaderInput(CCompilerSHandle compiler, Ref<CMslShaderInterfaceVar> input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    CResult CompilerMslAddShaderInput2(CCompilerSHandle compiler, CMslShaderInterfaceVar2* input);

    [NativeName("spvc_compiler_msl_add_shader_input_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_input_2")]
    CResult CompilerMslAddShaderInput2(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar2> input
    );

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    CResult CompilerMslAddShaderOutput(CCompilerSHandle compiler, CMslShaderInterfaceVar* output);

    [NativeName("spvc_compiler_msl_add_shader_output")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output")]
    CResult CompilerMslAddShaderOutput(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar> output
    );

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    CResult CompilerMslAddShaderOutput2(CCompilerSHandle compiler, CMslShaderInterfaceVar2* output);

    [NativeName("spvc_compiler_msl_add_shader_output_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_shader_output_2")]
    CResult CompilerMslAddShaderOutput2(
        CCompilerSHandle compiler,
        Ref<CMslShaderInterfaceVar2> output
    );

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    CResult CompilerMslAddVertexAttribute(CCompilerSHandle compiler, CMslVertexAttribute* attrs);

    [NativeName("spvc_compiler_msl_add_vertex_attribute")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_add_vertex_attribute")]
    CResult CompilerMslAddVertexAttribute(
        CCompilerSHandle compiler,
        Ref<CMslVertexAttribute> attrs
    );

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding")]
    uint CompilerMslGetAutomaticResourceBinding(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_msl_get_automatic_resource_binding_secondary")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_get_automatic_resource_binding_secondary"
    )]
    uint CompilerMslGetAutomaticResourceBindingSecondary(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    Ptr<sbyte> CompilerMslGetCombinedSamplerSuffix(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_get_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_get_combined_sampler_suffix")]
    sbyte* CompilerMslGetCombinedSamplerSuffixRaw(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_is_rasterization_disabled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_rasterization_disabled")]
    byte CompilerMslIsRasterizationDisabled(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_is_resource_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_resource_used")]
    byte CompilerMslIsResourceUsed(
        CCompilerSHandle compiler,
        SpvExecutionModel_ model,
        uint set,
        uint binding
    );

    [NativeName("spvc_compiler_msl_is_shader_input_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_input_used")]
    byte CompilerMslIsShaderInputUsed(CCompilerSHandle compiler, uint location);

    [NativeName("spvc_compiler_msl_is_shader_output_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_shader_output_used")]
    byte CompilerMslIsShaderOutputUsed(CCompilerSHandle compiler, uint location);

    [NativeName("spvc_compiler_msl_is_vertex_attribute_used")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_is_vertex_attribute_used")]
    byte CompilerMslIsVertexAttributeUsed(CCompilerSHandle compiler, uint location);

    [NativeName("spvc_compiler_msl_needs_aux_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_aux_buffer")]
    byte CompilerMslNeedsAuxBuffer(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_buffer_size_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_buffer_size_buffer")]
    byte CompilerMslNeedsBufferSizeBuffer(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_input_threadgroup_mem")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_input_threadgroup_mem")]
    byte CompilerMslNeedsInputThreadgroupMem(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_output_buffer")]
    byte CompilerMslNeedsOutputBuffer(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_patch_output_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_patch_output_buffer")]
    byte CompilerMslNeedsPatchOutputBuffer(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_needs_swizzle_buffer")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_needs_swizzle_buffer")]
    byte CompilerMslNeedsSwizzleBuffer(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    CResult CompilerMslRemapConstexprSampler(
        CCompilerSHandle compiler,
        uint id,
        CMslConstexprSampler* sampler
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler")]
    CResult CompilerMslRemapConstexprSampler(
        CCompilerSHandle compiler,
        uint id,
        Ref<CMslConstexprSampler> sampler
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding"
    )]
    CResult CompilerMslRemapConstexprSamplerByBinding(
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
    CResult CompilerMslRemapConstexprSamplerByBinding(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<CMslConstexprSampler> sampler
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_by_binding_ycbcr"
    )]
    CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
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
    CResult CompilerMslRemapConstexprSamplerByBindingYcbcr(
        CCompilerSHandle compiler,
        uint desc_set,
        uint binding,
        Ref<CMslConstexprSampler> sampler,
        Ref<CMslSamplerYcbcrConversion> conv
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    CResult CompilerMslRemapConstexprSamplerYcbcr(
        CCompilerSHandle compiler,
        uint id,
        CMslConstexprSampler* sampler,
        CMslSamplerYcbcrConversion* conv
    );

    [NativeName("spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_remap_constexpr_sampler_ycbcr")]
    CResult CompilerMslRemapConstexprSamplerYcbcr(
        CCompilerSHandle compiler,
        uint id,
        Ref<CMslConstexprSampler> sampler,
        Ref<CMslSamplerYcbcrConversion> conv
    );

    [NativeName("spvc_compiler_msl_set_argument_buffer_device_address_space")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_compiler_msl_set_argument_buffer_device_address_space"
    )]
    CResult CompilerMslSetArgumentBufferDeviceAddressSpace(
        CCompilerSHandle compiler,
        uint desc_set,
        byte device_address
    );

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    CResult CompilerMslSetCombinedSamplerSuffix(CCompilerSHandle compiler, sbyte* suffix);

    [NativeName("spvc_compiler_msl_set_combined_sampler_suffix")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_combined_sampler_suffix")]
    CResult CompilerMslSetCombinedSamplerSuffix(CCompilerSHandle compiler, Ref<sbyte> suffix);

    [NativeName("spvc_compiler_msl_set_fragment_output_components")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_msl_set_fragment_output_components")]
    CResult CompilerMslSetFragmentOutputComponents(
        CCompilerSHandle compiler,
        uint location,
        uint components
    );

    [NativeName("spvc_compiler_options_set_bool")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_bool")]
    CResult CompilerOptionsSetBool(
        CCompilerOptionsSHandle options,
        CCompilerOption option,
        byte value
    );

    [NativeName("spvc_compiler_options_set_uint")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_options_set_uint")]
    CResult CompilerOptionsSetUint(
        CCompilerOptionsSHandle options,
        CCompilerOption option,
        uint value
    );

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    CResult CompilerRenameEntryPoint(
        CCompilerSHandle compiler,
        sbyte* old_name,
        sbyte* new_name,
        SpvExecutionModel_ model
    );

    [NativeName("spvc_compiler_rename_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_rename_entry_point")]
    CResult CompilerRenameEntryPoint(
        CCompilerSHandle compiler,
        Ref<sbyte> old_name,
        Ref<sbyte> new_name,
        SpvExecutionModel_ model
    );

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    CResult CompilerRequireExtension(CCompilerSHandle compiler, sbyte* ext);

    [NativeName("spvc_compiler_require_extension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_require_extension")]
    CResult CompilerRequireExtension(CCompilerSHandle compiler, Ref<sbyte> ext);

    [NativeName("spvc_compiler_set_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration")]
    void CompilerSetDecoration(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        uint argument
    );

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    void CompilerSetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        sbyte* argument
    );

    [NativeName("spvc_compiler_set_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_decoration_string")]
    void CompilerSetDecorationString(
        CCompilerSHandle compiler,
        uint id,
        SpvDecoration_ decoration,
        Ref<sbyte> argument
    );

    [NativeName("spvc_compiler_set_enabled_interface_variables")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_enabled_interface_variables")]
    CResult CompilerSetEnabledInterfaceVariables(CCompilerSHandle compiler, CSetSHandle set);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    CResult CompilerSetEntryPoint(CCompilerSHandle compiler, sbyte* name, SpvExecutionModel_ model);

    [NativeName("spvc_compiler_set_entry_point")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_entry_point")]
    CResult CompilerSetEntryPoint(
        CCompilerSHandle compiler,
        Ref<sbyte> name,
        SpvExecutionModel_ model
    );

    [NativeName("spvc_compiler_set_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode")]
    void CompilerSetExecutionMode(CCompilerSHandle compiler, SpvExecutionMode_ mode);

    [NativeName("spvc_compiler_set_execution_mode_with_arguments")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_execution_mode_with_arguments")]
    void CompilerSetExecutionModeWithArguments(
        CCompilerSHandle compiler,
        SpvExecutionMode_ mode,
        uint arg0,
        uint arg1,
        uint arg2
    );

    [NativeName("spvc_compiler_set_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration")]
    void CompilerSetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        uint argument
    );

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    void CompilerSetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        sbyte* argument
    );

    [NativeName("spvc_compiler_set_member_decoration_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_decoration_string")]
    void CompilerSetMemberDecorationString(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration,
        Ref<sbyte> argument
    );

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    void CompilerSetMemberName(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        sbyte* argument
    );

    [NativeName("spvc_compiler_set_member_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_member_name")]
    void CompilerSetMemberName(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        Ref<sbyte> argument
    );

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    void CompilerSetName(CCompilerSHandle compiler, uint id, sbyte* argument);

    [NativeName("spvc_compiler_set_name")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_set_name")]
    void CompilerSetName(CCompilerSHandle compiler, uint id, Ref<sbyte> argument);

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    CResult CompilerTypeStructMemberArrayStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* stride
    );

    [NativeName("spvc_compiler_type_struct_member_array_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_array_stride")]
    CResult CompilerTypeStructMemberArrayStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> stride
    );

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    CResult CompilerTypeStructMemberMatrixStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* stride
    );

    [NativeName("spvc_compiler_type_struct_member_matrix_stride")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_matrix_stride")]
    CResult CompilerTypeStructMemberMatrixStride(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> stride
    );

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    CResult CompilerTypeStructMemberOffset(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        uint* offset
    );

    [NativeName("spvc_compiler_type_struct_member_offset")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_type_struct_member_offset")]
    CResult CompilerTypeStructMemberOffset(
        CCompilerSHandle compiler,
        CTypeSHandle type,
        uint index,
        Ref<uint> offset
    );

    [NativeName("spvc_compiler_unset_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_decoration")]
    void CompilerUnsetDecoration(CCompilerSHandle compiler, uint id, SpvDecoration_ decoration);

    [NativeName("spvc_compiler_unset_execution_mode")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_execution_mode")]
    void CompilerUnsetExecutionMode(CCompilerSHandle compiler, SpvExecutionMode_ mode);

    [NativeName("spvc_compiler_unset_member_decoration")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_unset_member_decoration")]
    void CompilerUnsetMemberDecoration(
        CCompilerSHandle compiler,
        uint id,
        uint member_index,
        SpvDecoration_ decoration
    );

    [NativeName("spvc_compiler_update_active_builtins")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_update_active_builtins")]
    void CompilerUpdateActiveBuiltins(CCompilerSHandle compiler);

    [NativeName("spvc_compiler_variable_is_depth_or_compare")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_compiler_variable_is_depth_or_compare")]
    byte CompilerVariableIsDepthOrCompare(CCompilerSHandle compiler, uint id);

    [NativeName("spvc_constant_get_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp16")]
    float ConstantGetScalarFp16(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp32")]
    float ConstantGetScalarFp32(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_fp64")]
    double ConstantGetScalarFp64(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i16")]
    int ConstantGetScalarI16(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i32")]
    int ConstantGetScalarI32(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i64")]
    long ConstantGetScalarI64(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_i8")]
    int ConstantGetScalarI8(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u16")]
    uint ConstantGetScalarU16(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u32")]
    uint ConstantGetScalarU32(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u64")]
    ulong ConstantGetScalarU64(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_scalar_u8")]
    uint ConstantGetScalarU8(CConstantSHandle constant, uint column, uint row);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    void ConstantGetSubconstants(CConstantSHandle constant, uint** constituents, nuint* count);

    [NativeName("spvc_constant_get_subconstants")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_subconstants")]
    void ConstantGetSubconstants(
        CConstantSHandle constant,
        Ref2D<uint> constituents,
        Ref<nuint> count
    );

    [NativeName("spvc_constant_get_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_get_type")]
    uint ConstantGetType(CConstantSHandle constant);

    [NativeName("spvc_constant_set_scalar_fp16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp16")]
    void ConstantSetScalarFp16(CConstantSHandle constant, uint column, uint row, ushort value);

    [NativeName("spvc_constant_set_scalar_fp32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp32")]
    void ConstantSetScalarFp32(CConstantSHandle constant, uint column, uint row, float value);

    [NativeName("spvc_constant_set_scalar_fp64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_fp64")]
    void ConstantSetScalarFp64(CConstantSHandle constant, uint column, uint row, double value);

    [NativeName("spvc_constant_set_scalar_i16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i16")]
    void ConstantSetScalarI16(CConstantSHandle constant, uint column, uint row, short value);

    [NativeName("spvc_constant_set_scalar_i32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i32")]
    void ConstantSetScalarI32(CConstantSHandle constant, uint column, uint row, int value);

    [NativeName("spvc_constant_set_scalar_i64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i64")]
    void ConstantSetScalarI64(CConstantSHandle constant, uint column, uint row, long value);

    [NativeName("spvc_constant_set_scalar_i8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_i8")]
    void ConstantSetScalarI8(CConstantSHandle constant, uint column, uint row, sbyte value);

    [NativeName("spvc_constant_set_scalar_u16")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u16")]
    void ConstantSetScalarU16(CConstantSHandle constant, uint column, uint row, ushort value);

    [NativeName("spvc_constant_set_scalar_u32")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u32")]
    void ConstantSetScalarU32(CConstantSHandle constant, uint column, uint row, uint value);

    [NativeName("spvc_constant_set_scalar_u64")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u64")]
    void ConstantSetScalarU64(CConstantSHandle constant, uint column, uint row, ulong value);

    [NativeName("spvc_constant_set_scalar_u8")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_constant_set_scalar_u8")]
    void ConstantSetScalarU8(CConstantSHandle constant, uint column, uint row, byte value);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    CResult ContextCreate(CContextSHandle* context);

    [NativeName("spvc_context_create")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create")]
    CResult ContextCreate(Ref<CContextSHandle> context);

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    CResult ContextCreateCompiler(
        CContextSHandle context,
        CBackend backend,
        CParsedIrSHandle parsed_ir,
        CCaptureMode mode,
        CCompilerSHandle* compiler
    );

    [NativeName("spvc_context_create_compiler")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_create_compiler")]
    CResult ContextCreateCompiler(
        CContextSHandle context,
        CBackend backend,
        CParsedIrSHandle parsed_ir,
        CCaptureMode mode,
        Ref<CCompilerSHandle> compiler
    );

    [NativeName("spvc_context_destroy")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_destroy")]
    void ContextDestroy(CContextSHandle context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    Ptr<sbyte> ContextGetLastErrorString(CContextSHandle context);

    [NativeName("spvc_context_get_last_error_string")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_get_last_error_string")]
    sbyte* ContextGetLastErrorStringRaw(CContextSHandle context);

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    CResult ContextParseSpirv(
        CContextSHandle context,
        uint* spirv,
        nuint word_count,
        CParsedIrSHandle* parsed_ir
    );

    [NativeName("spvc_context_parse_spirv")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_parse_spirv")]
    CResult ContextParseSpirv(
        CContextSHandle context,
        Ref<uint> spirv,
        nuint word_count,
        Ref<CParsedIrSHandle> parsed_ir
    );

    [NativeName("spvc_context_release_allocations")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_release_allocations")]
    void ContextReleaseAllocations(CContextSHandle context);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    void ContextSetErrorCallback(CContextSHandle context, CErrorCallback cb, void* userdata);

    [NativeName("spvc_context_set_error_callback")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_context_set_error_callback")]
    void ContextSetErrorCallback(CContextSHandle context, CErrorCallback cb, Ref userdata);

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
    void HlslResourceBindingInit(CHlslResourceBinding* binding);

    [NativeName("spvc_hlsl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_hlsl_resource_binding_init")]
    void HlslResourceBindingInit(Ref<CHlslResourceBinding> binding);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    void MslConstexprSamplerInit(CMslConstexprSampler* sampler);

    [NativeName("spvc_msl_constexpr_sampler_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_constexpr_sampler_init")]
    void MslConstexprSamplerInit(Ref<CMslConstexprSampler> sampler);

    [NativeName("spvc_msl_get_aux_buffer_struct_version")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_get_aux_buffer_struct_version")]
    uint MslGetAuxBufferStructVersion();

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    void MslResourceBindingInit(CMslResourceBinding* binding);

    [NativeName("spvc_msl_resource_binding_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init")]
    void MslResourceBindingInit(Ref<CMslResourceBinding> binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    void MslResourceBindingInit2(CMslResourceBinding2* binding);

    [NativeName("spvc_msl_resource_binding_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_resource_binding_init_2")]
    void MslResourceBindingInit2(Ref<CMslResourceBinding2> binding);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    void MslSamplerYcbcrConversionInit(CMslSamplerYcbcrConversion* conv);

    [NativeName("spvc_msl_sampler_ycbcr_conversion_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_sampler_ycbcr_conversion_init")]
    void MslSamplerYcbcrConversionInit(Ref<CMslSamplerYcbcrConversion> conv);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    void MslShaderInputInit(CMslShaderInterfaceVar* input);

    [NativeName("spvc_msl_shader_input_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_input_init")]
    void MslShaderInputInit(Ref<CMslShaderInterfaceVar> input);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    void MslShaderInterfaceVarInit(CMslShaderInterfaceVar* var);

    [NativeName("spvc_msl_shader_interface_var_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init")]
    void MslShaderInterfaceVarInit(Ref<CMslShaderInterfaceVar> var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    void MslShaderInterfaceVarInit2(CMslShaderInterfaceVar2* var);

    [NativeName("spvc_msl_shader_interface_var_init_2")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_shader_interface_var_init_2")]
    void MslShaderInterfaceVarInit2(Ref<CMslShaderInterfaceVar2> var);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    void MslVertexAttributeInit(CMslVertexAttribute* attr);

    [NativeName("spvc_msl_vertex_attribute_init")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_msl_vertex_attribute_init")]
    void MslVertexAttributeInit(Ref<CMslVertexAttribute> attr);

    [NativeName("spvc_resources_get_builtin_resource_list_for_type")]
    [NativeFunction(
        "spirv-cross",
        EntryPoint = "spvc_resources_get_builtin_resource_list_for_type"
    )]
    CResult ResourcesGetBuiltinResourceListForType(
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
    CResult ResourcesGetBuiltinResourceListForType(
        CResourcesSHandle resources,
        CBuiltinResourceType type,
        Ref2D<CReflectedBuiltinResource> resource_list,
        Ref<nuint> resource_size
    );

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    CResult ResourcesGetResourceListForType(
        CResourcesSHandle resources,
        CResourceType type,
        CReflectedResource** resource_list,
        nuint* resource_size
    );

    [NativeName("spvc_resources_get_resource_list_for_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_resources_get_resource_list_for_type")]
    CResult ResourcesGetResourceListForType(
        CResourcesSHandle resources,
        CResourceType type,
        Ref2D<CReflectedResource> resource_list,
        Ref<nuint> resource_size
    );

    [NativeName("spvc_type_array_dimension_is_literal")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_array_dimension_is_literal")]
    byte TypeArrayDimensionIsLiteral(CTypeSHandle type, uint dimension);

    [NativeName("spvc_type_get_array_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_array_dimension")]
    uint TypeGetArrayDimension(CTypeSHandle type, uint dimension);

    [NativeName("spvc_type_get_base_type_id")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_base_type_id")]
    uint TypeGetBaseTypeId(CTypeSHandle type);

    [NativeName("spvc_type_get_basetype")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_basetype")]
    CBasetype TypeGetBasetype(CTypeSHandle type);

    [NativeName("spvc_type_get_bit_width")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_bit_width")]
    uint TypeGetBitWidth(CTypeSHandle type);

    [NativeName("spvc_type_get_columns")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_columns")]
    uint TypeGetColumns(CTypeSHandle type);

    [NativeName("spvc_type_get_image_access_qualifier")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_access_qualifier")]
    SpvAccessQualifier_ TypeGetImageAccessQualifier(CTypeSHandle type);

    [NativeName("spvc_type_get_image_arrayed")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_arrayed")]
    byte TypeGetImageArrayed(CTypeSHandle type);

    [NativeName("spvc_type_get_image_dimension")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_dimension")]
    SpvDim_ TypeGetImageDimension(CTypeSHandle type);

    [NativeName("spvc_type_get_image_is_depth")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_depth")]
    byte TypeGetImageIsDepth(CTypeSHandle type);

    [NativeName("spvc_type_get_image_is_storage")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_is_storage")]
    byte TypeGetImageIsStorage(CTypeSHandle type);

    [NativeName("spvc_type_get_image_multisampled")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_multisampled")]
    byte TypeGetImageMultisampled(CTypeSHandle type);

    [NativeName("spvc_type_get_image_sampled_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_sampled_type")]
    uint TypeGetImageSampledType(CTypeSHandle type);

    [NativeName("spvc_type_get_image_storage_format")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_image_storage_format")]
    SpvImageFormat_ TypeGetImageStorageFormat(CTypeSHandle type);

    [NativeName("spvc_type_get_member_type")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_member_type")]
    uint TypeGetMemberType(CTypeSHandle type, uint index);

    [NativeName("spvc_type_get_num_array_dimensions")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_array_dimensions")]
    uint TypeGetNumArrayDimensions(CTypeSHandle type);

    [NativeName("spvc_type_get_num_member_types")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_num_member_types")]
    uint TypeGetNumMemberTypes(CTypeSHandle type);

    [NativeName("spvc_type_get_storage_class")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_storage_class")]
    SpvStorageClass_ TypeGetStorageClass(CTypeSHandle type);

    [NativeName("spvc_type_get_vector_size")]
    [NativeFunction("spirv-cross", EntryPoint = "spvc_type_get_vector_size")]
    uint TypeGetVectorSize(CTypeSHandle type);
}
