// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_limit")]
public enum Limit : uint
{
    [NativeName("shaderc_limit_max_lights")]
    MaxLights = 0,

    [NativeName("shaderc_limit_max_clip_planes")]
    MaxClipPlanes = 1,

    [NativeName("shaderc_limit_max_texture_units")]
    MaxTextureUnits = 2,

    [NativeName("shaderc_limit_max_texture_coords")]
    MaxTextureCoords = 3,

    [NativeName("shaderc_limit_max_vertex_attribs")]
    MaxVertexAttribs = 4,

    [NativeName("shaderc_limit_max_vertex_uniform_components")]
    MaxVertexUniformComponents = 5,

    [NativeName("shaderc_limit_max_varying_floats")]
    MaxVaryingFloats = 6,

    [NativeName("shaderc_limit_max_vertex_texture_image_units")]
    MaxVertexTextureImageUnits = 7,

    [NativeName("shaderc_limit_max_combined_texture_image_units")]
    MaxCombinedTextureImageUnits = 8,

    [NativeName("shaderc_limit_max_texture_image_units")]
    MaxTextureImageUnits = 9,

    [NativeName("shaderc_limit_max_fragment_uniform_components")]
    MaxFragmentUniformComponents = 10,

    [NativeName("shaderc_limit_max_draw_buffers")]
    MaxDrawBuffers = 11,

    [NativeName("shaderc_limit_max_vertex_uniform_vectors")]
    MaxVertexUniformVectors = 12,

    [NativeName("shaderc_limit_max_varying_vectors")]
    MaxVaryingVectors = 13,

    [NativeName("shaderc_limit_max_fragment_uniform_vectors")]
    MaxFragmentUniformVectors = 14,

    [NativeName("shaderc_limit_max_vertex_output_vectors")]
    MaxVertexOutputVectors = 15,

    [NativeName("shaderc_limit_max_fragment_input_vectors")]
    MaxFragmentInputVectors = 16,

    [NativeName("shaderc_limit_min_program_texel_offset")]
    MinProgramTexelOffset = 17,

    [NativeName("shaderc_limit_max_program_texel_offset")]
    MaxProgramTexelOffset = 18,

    [NativeName("shaderc_limit_max_clip_distances")]
    MaxClipDistances = 19,

    [NativeName("shaderc_limit_max_compute_work_group_count_x")]
    MaxComputeWorkGroupCountX = 20,

    [NativeName("shaderc_limit_max_compute_work_group_count_y")]
    MaxComputeWorkGroupCountY = 21,

    [NativeName("shaderc_limit_max_compute_work_group_count_z")]
    MaxComputeWorkGroupCountZ = 22,

    [NativeName("shaderc_limit_max_compute_work_group_size_x")]
    MaxComputeWorkGroupSizeX = 23,

    [NativeName("shaderc_limit_max_compute_work_group_size_y")]
    MaxComputeWorkGroupSizeY = 24,

    [NativeName("shaderc_limit_max_compute_work_group_size_z")]
    MaxComputeWorkGroupSizeZ = 25,

    [NativeName("shaderc_limit_max_compute_uniform_components")]
    MaxComputeUniformComponents = 26,

    [NativeName("shaderc_limit_max_compute_texture_image_units")]
    MaxComputeTextureImageUnits = 27,

    [NativeName("shaderc_limit_max_compute_image_uniforms")]
    MaxComputeImageUniforms = 28,

    [NativeName("shaderc_limit_max_compute_atomic_counters")]
    MaxComputeAtomicCounters = 29,

    [NativeName("shaderc_limit_max_compute_atomic_counter_buffers")]
    MaxComputeAtomicCounterBuffers = 30,

    [NativeName("shaderc_limit_max_varying_components")]
    MaxVaryingComponents = 31,

    [NativeName("shaderc_limit_max_vertex_output_components")]
    MaxVertexOutputComponents = 32,

    [NativeName("shaderc_limit_max_geometry_input_components")]
    MaxGeometryInputComponents = 33,

    [NativeName("shaderc_limit_max_geometry_output_components")]
    MaxGeometryOutputComponents = 34,

    [NativeName("shaderc_limit_max_fragment_input_components")]
    MaxFragmentInputComponents = 35,

    [NativeName("shaderc_limit_max_image_units")]
    MaxImageUnits = 36,

    [NativeName("shaderc_limit_max_combined_image_units_and_fragment_outputs")]
    MaxCombinedImageUnitsAndFragmentOutputs = 37,

    [NativeName("shaderc_limit_max_combined_shader_output_resources")]
    MaxCombinedShaderOutputResources = 38,

    [NativeName("shaderc_limit_max_image_samples")]
    MaxImageSamples = 39,

    [NativeName("shaderc_limit_max_vertex_image_uniforms")]
    MaxVertexImageUniforms = 40,

    [NativeName("shaderc_limit_max_tess_control_image_uniforms")]
    MaxTessControlImageUniforms = 41,

    [NativeName("shaderc_limit_max_tess_evaluation_image_uniforms")]
    MaxTessEvaluationImageUniforms = 42,

    [NativeName("shaderc_limit_max_geometry_image_uniforms")]
    MaxGeometryImageUniforms = 43,

    [NativeName("shaderc_limit_max_fragment_image_uniforms")]
    MaxFragmentImageUniforms = 44,

    [NativeName("shaderc_limit_max_combined_image_uniforms")]
    MaxCombinedImageUniforms = 45,

    [NativeName("shaderc_limit_max_geometry_texture_image_units")]
    MaxGeometryTextureImageUnits = 46,

    [NativeName("shaderc_limit_max_geometry_output_vertices")]
    MaxGeometryOutputVertices = 47,

    [NativeName("shaderc_limit_max_geometry_total_output_components")]
    MaxGeometryTotalOutputComponents = 48,

    [NativeName("shaderc_limit_max_geometry_uniform_components")]
    MaxGeometryUniformComponents = 49,

    [NativeName("shaderc_limit_max_geometry_varying_components")]
    MaxGeometryVaryingComponents = 50,

    [NativeName("shaderc_limit_max_tess_control_input_components")]
    MaxTessControlInputComponents = 51,

    [NativeName("shaderc_limit_max_tess_control_output_components")]
    MaxTessControlOutputComponents = 52,

    [NativeName("shaderc_limit_max_tess_control_texture_image_units")]
    MaxTessControlTextureImageUnits = 53,

    [NativeName("shaderc_limit_max_tess_control_uniform_components")]
    MaxTessControlUniformComponents = 54,

    [NativeName("shaderc_limit_max_tess_control_total_output_components")]
    MaxTessControlTotalOutputComponents = 55,

    [NativeName("shaderc_limit_max_tess_evaluation_input_components")]
    MaxTessEvaluationInputComponents = 56,

    [NativeName("shaderc_limit_max_tess_evaluation_output_components")]
    MaxTessEvaluationOutputComponents = 57,

    [NativeName("shaderc_limit_max_tess_evaluation_texture_image_units")]
    MaxTessEvaluationTextureImageUnits = 58,

    [NativeName("shaderc_limit_max_tess_evaluation_uniform_components")]
    MaxTessEvaluationUniformComponents = 59,

    [NativeName("shaderc_limit_max_tess_patch_components")]
    MaxTessPatchComponents = 60,

    [NativeName("shaderc_limit_max_patch_vertices")]
    MaxPatchVertices = 61,

    [NativeName("shaderc_limit_max_tess_gen_level")]
    MaxTessGenLevel = 62,

    [NativeName("shaderc_limit_max_viewports")]
    MaxViewports = 63,

    [NativeName("shaderc_limit_max_vertex_atomic_counters")]
    MaxVertexAtomicCounters = 64,

    [NativeName("shaderc_limit_max_tess_control_atomic_counters")]
    MaxTessControlAtomicCounters = 65,

    [NativeName("shaderc_limit_max_tess_evaluation_atomic_counters")]
    MaxTessEvaluationAtomicCounters = 66,

    [NativeName("shaderc_limit_max_geometry_atomic_counters")]
    MaxGeometryAtomicCounters = 67,

    [NativeName("shaderc_limit_max_fragment_atomic_counters")]
    MaxFragmentAtomicCounters = 68,

    [NativeName("shaderc_limit_max_combined_atomic_counters")]
    MaxCombinedAtomicCounters = 69,

    [NativeName("shaderc_limit_max_atomic_counter_bindings")]
    MaxAtomicCounterBindings = 70,

    [NativeName("shaderc_limit_max_vertex_atomic_counter_buffers")]
    MaxVertexAtomicCounterBuffers = 71,

    [NativeName("shaderc_limit_max_tess_control_atomic_counter_buffers")]
    MaxTessControlAtomicCounterBuffers = 72,

    [NativeName("shaderc_limit_max_tess_evaluation_atomic_counter_buffers")]
    MaxTessEvaluationAtomicCounterBuffers = 73,

    [NativeName("shaderc_limit_max_geometry_atomic_counter_buffers")]
    MaxGeometryAtomicCounterBuffers = 74,

    [NativeName("shaderc_limit_max_fragment_atomic_counter_buffers")]
    MaxFragmentAtomicCounterBuffers = 75,

    [NativeName("shaderc_limit_max_combined_atomic_counter_buffers")]
    MaxCombinedAtomicCounterBuffers = 76,

    [NativeName("shaderc_limit_max_atomic_counter_buffer_size")]
    MaxAtomicCounterBufferSize = 77,

    [NativeName("shaderc_limit_max_transform_feedback_buffers")]
    MaxTransformFeedbackBuffers = 78,

    [NativeName("shaderc_limit_max_transform_feedback_interleaved_components")]
    MaxTransformFeedbackInterleavedComponents = 79,

    [NativeName("shaderc_limit_max_cull_distances")]
    MaxCullDistances = 80,

    [NativeName("shaderc_limit_max_combined_clip_and_cull_distances")]
    MaxCombinedClipAndCullDistances = 81,

    [NativeName("shaderc_limit_max_samples")]
    MaxSamples = 82,

    [NativeName("shaderc_limit_max_mesh_output_vertices_nv")]
    MaxMeshOutputVerticesNv = 83,

    [NativeName("shaderc_limit_max_mesh_output_primitives_nv")]
    MaxMeshOutputPrimitivesNv = 84,

    [NativeName("shaderc_limit_max_mesh_work_group_size_x_nv")]
    MaxMeshWorkGroupSizeXNv = 85,

    [NativeName("shaderc_limit_max_mesh_work_group_size_y_nv")]
    MaxMeshWorkGroupSizeYNv = 86,

    [NativeName("shaderc_limit_max_mesh_work_group_size_z_nv")]
    MaxMeshWorkGroupSizeZNv = 87,

    [NativeName("shaderc_limit_max_task_work_group_size_x_nv")]
    MaxTaskWorkGroupSizeXNv = 88,

    [NativeName("shaderc_limit_max_task_work_group_size_y_nv")]
    MaxTaskWorkGroupSizeYNv = 89,

    [NativeName("shaderc_limit_max_task_work_group_size_z_nv")]
    MaxTaskWorkGroupSizeZNv = 90,

    [NativeName("shaderc_limit_max_mesh_view_count_nv")]
    MaxMeshViewCountNv = 91,

    [NativeName("shaderc_limit_max_mesh_output_vertices_ext")]
    MaxMeshOutputVerticesExt = 92,

    [NativeName("shaderc_limit_max_mesh_output_primitives_ext")]
    MaxMeshOutputPrimitivesExt = 93,

    [NativeName("shaderc_limit_max_mesh_work_group_size_x_ext")]
    MaxMeshWorkGroupSizeXExt = 94,

    [NativeName("shaderc_limit_max_mesh_work_group_size_y_ext")]
    MaxMeshWorkGroupSizeYExt = 95,

    [NativeName("shaderc_limit_max_mesh_work_group_size_z_ext")]
    MaxMeshWorkGroupSizeZExt = 96,

    [NativeName("shaderc_limit_max_task_work_group_size_x_ext")]
    MaxTaskWorkGroupSizeXExt = 97,

    [NativeName("shaderc_limit_max_task_work_group_size_y_ext")]
    MaxTaskWorkGroupSizeYExt = 98,

    [NativeName("shaderc_limit_max_task_work_group_size_z_ext")]
    MaxTaskWorkGroupSizeZExt = 99,

    [NativeName("shaderc_limit_max_mesh_view_count_ext")]
    MaxMeshViewCountExt = 100,

    [NativeName("shaderc_limit_max_dual_source_draw_buffers_ext")]
    MaxDualSourceDrawBuffersExt = 101,
}
