// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_shader_kind")]
public enum ShaderKind : uint
{
    [NativeName("shaderc_vertex_shader")]
    VertexShader = 0,

    [NativeName("shaderc_glsl_vertex_shader")]
    GlslVertexShader = VertexShader,

    [NativeName("shaderc_fragment_shader")]
    FragmentShader = 1,

    [NativeName("shaderc_glsl_fragment_shader")]
    GlslFragmentShader = FragmentShader,

    [NativeName("shaderc_compute_shader")]
    ComputeShader = 2,

    [NativeName("shaderc_glsl_compute_shader")]
    GlslComputeShader = ComputeShader,

    [NativeName("shaderc_geometry_shader")]
    GeometryShader = 3,

    [NativeName("shaderc_glsl_geometry_shader")]
    GlslGeometryShader = GeometryShader,

    [NativeName("shaderc_tess_control_shader")]
    TessControlShader = 4,

    [NativeName("shaderc_glsl_tess_control_shader")]
    GlslTessControlShader = TessControlShader,

    [NativeName("shaderc_tess_evaluation_shader")]
    TessEvaluationShader = 5,

    [NativeName("shaderc_glsl_tess_evaluation_shader")]
    GlslTessEvaluationShader = TessEvaluationShader,

    [NativeName("shaderc_glsl_infer_from_source")]
    GlslInferFromSource = 6,

    [NativeName("shaderc_glsl_default_vertex_shader")]
    GlslDefaultVertexShader = 7,

    [NativeName("shaderc_glsl_default_fragment_shader")]
    GlslDefaultFragmentShader = 8,

    [NativeName("shaderc_glsl_default_compute_shader")]
    GlslDefaultComputeShader = 9,

    [NativeName("shaderc_glsl_default_geometry_shader")]
    GlslDefaultGeometryShader = 10,

    [NativeName("shaderc_glsl_default_tess_control_shader")]
    GlslDefaultTessControlShader = 11,

    [NativeName("shaderc_glsl_default_tess_evaluation_shader")]
    GlslDefaultTessEvaluationShader = 12,

    [NativeName("shaderc_spirv_assembly")]
    SpirvAssembly = 13,

    [NativeName("shaderc_raygen_shader")]
    RaygenShader = 14,

    [NativeName("shaderc_glsl_raygen_shader")]
    GlslRaygenShader = RaygenShader,

    [NativeName("shaderc_anyhit_shader")]
    AnyhitShader = 15,

    [NativeName("shaderc_glsl_anyhit_shader")]
    GlslAnyhitShader = AnyhitShader,

    [NativeName("shaderc_closesthit_shader")]
    ClosesthitShader = 16,

    [NativeName("shaderc_glsl_closesthit_shader")]
    GlslClosesthitShader = ClosesthitShader,

    [NativeName("shaderc_miss_shader")]
    MissShader = 17,

    [NativeName("shaderc_glsl_miss_shader")]
    GlslMissShader = MissShader,

    [NativeName("shaderc_intersection_shader")]
    IntersectionShader = 18,

    [NativeName("shaderc_glsl_intersection_shader")]
    GlslIntersectionShader = IntersectionShader,

    [NativeName("shaderc_callable_shader")]
    CallableShader = 19,

    [NativeName("shaderc_glsl_callable_shader")]
    GlslCallableShader = CallableShader,

    [NativeName("shaderc_glsl_default_raygen_shader")]
    GlslDefaultRaygenShader = 20,

    [NativeName("shaderc_glsl_default_anyhit_shader")]
    GlslDefaultAnyhitShader = 21,

    [NativeName("shaderc_glsl_default_closesthit_shader")]
    GlslDefaultClosesthitShader = 22,

    [NativeName("shaderc_glsl_default_miss_shader")]
    GlslDefaultMissShader = 23,

    [NativeName("shaderc_glsl_default_intersection_shader")]
    GlslDefaultIntersectionShader = 24,

    [NativeName("shaderc_glsl_default_callable_shader")]
    GlslDefaultCallableShader = 25,

    [NativeName("shaderc_task_shader")]
    TaskShader = 26,

    [NativeName("shaderc_glsl_task_shader")]
    GlslTaskShader = TaskShader,

    [NativeName("shaderc_mesh_shader")]
    MeshShader = 27,

    [NativeName("shaderc_glsl_mesh_shader")]
    GlslMeshShader = MeshShader,

    [NativeName("shaderc_glsl_default_task_shader")]
    GlslDefaultTaskShader = 28,

    [NativeName("shaderc_glsl_default_mesh_shader")]
    GlslDefaultMeshShader = 29,
}
