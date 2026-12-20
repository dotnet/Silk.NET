// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Cross;

[NativeName("spvc_compiler_option")]
public enum CompilerOption
{
    [NativeName("SPVC_COMPILER_OPTION_UNKNOWN")]
    Unknown = 0,

    [NativeName("SPVC_COMPILER_OPTION_FORCE_TEMPORARY")]
    ForceTemporary = 16777217,

    [NativeName("SPVC_COMPILER_OPTION_FLATTEN_MULTIDIMENSIONAL_ARRAYS")]
    FlattenMultidimensionalArrays = 16777218,

    [NativeName("SPVC_COMPILER_OPTION_FIXUP_DEPTH_CONVENTION")]
    FixupDepthConvention = 16777219,

    [NativeName("SPVC_COMPILER_OPTION_FLIP_VERTEX_Y")]
    FlipVertexY = 16777220,

    [NativeName("SPVC_COMPILER_OPTION_EMIT_LINE_DIRECTIVES")]
    EmitLineDirectives = 16777253,

    [NativeName("SPVC_COMPILER_OPTION_ENABLE_STORAGE_IMAGE_QUALIFIER_DEDUCTION")]
    EnableStorageImageQualifierDeduction = 16777268,

    [NativeName("SPVC_COMPILER_OPTION_FORCE_ZERO_INITIALIZED_VARIABLES")]
    ForceZeroInitializedVariables = 16777270,

    [NativeName("SPVC_COMPILER_OPTION_RELAX_NAN_CHECKS")]
    RelaxNanChecks = 16777294,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_SUPPORT_NONZERO_BASE_INSTANCE")]
    GlslSupportNonzeroBaseInstance = 33554437,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_SEPARATE_SHADER_OBJECTS")]
    GlslSeparateShaderObjects = 33554438,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_ENABLE_420PACK_EXTENSION")]
    GlslEnable420PackExtension = 33554439,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_VERSION")]
    GlslVersion = 33554440,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_ES")]
    GlslEs = 33554441,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_VULKAN_SEMANTICS")]
    GlslVulkanSemantics = 33554442,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_ES_DEFAULT_FLOAT_PRECISION_HIGHP")]
    GlslEsDefaultFloatPrecisionHighp = 33554443,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_ES_DEFAULT_INT_PRECISION_HIGHP")]
    GlslEsDefaultIntPrecisionHighp = 33554444,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_EMIT_PUSH_CONSTANT_AS_UNIFORM_BUFFER")]
    GlslEmitPushConstantAsUniformBuffer = 33554465,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_EMIT_UNIFORM_BUFFER_AS_PLAIN_UNIFORMS")]
    GlslEmitUniformBufferAsPlainUniforms = 33554467,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_FORCE_FLATTENED_IO_BLOCKS")]
    GlslForceFlattenedIoBlocks = 33554498,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_OVR_MULTIVIEW_VIEW_COUNT")]
    GlslOvrMultiviewViewCount = 33554509,

    [NativeName("SPVC_COMPILER_OPTION_GLSL_ENABLE_ROW_MAJOR_LOAD_WORKAROUND")]
    GlslEnableRowMajorLoadWorkaround = 33554515,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_SHADER_MODEL")]
    HlslShaderModel = 67108877,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_POINT_SIZE_COMPAT")]
    HlslPointSizeCompat = 67108878,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_POINT_COORD_COMPAT")]
    HlslPointCoordCompat = 67108879,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_SUPPORT_NONZERO_BASE_VERTEX_BASE_INSTANCE")]
    HlslSupportNonzeroBaseVertexBaseInstance = 67108880,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_FORCE_STORAGE_BUFFER_AS_UAV")]
    HlslForceStorageBufferAsUav = 67108917,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_NONWRITABLE_UAV_TEXTURE_AS_SRV")]
    HlslNonwritableUavTextureAsSrv = 67108919,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_ENABLE_16BIT_TYPES")]
    HlslEnable16BitTypes = 67108924,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_FLATTEN_MATRIX_VERTEX_INPUT_SEMANTICS")]
    HlslFlattenMatrixVertexInputSemantics = 67108935,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_USE_ENTRY_POINT_NAME")]
    HlslUseEntryPointName = 67108954,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_PRESERVE_STRUCTURED_BUFFERS")]
    HlslPreserveStructuredBuffers = 67108955,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_USER_SEMANTIC")]
    HlslUserSemantic = 67108958,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_TESS_DOMAIN_ORIGIN_LOWER_LEFT")]
    HlslTessDomainOriginLowerLeft = 67108960,

    [NativeName("SPVC_COMPILER_OPTION_HLSL_TESS_INPUT_CONTROL_POINTS")]
    HlslTessInputControlPoints = 67108961,

    [NativeName("SPVC_COMPILER_OPTION_MSL_VERSION")]
    MslVersion = 134217745,

    [NativeName("SPVC_COMPILER_OPTION_MSL_TEXEL_BUFFER_TEXTURE_WIDTH")]
    MslTexelBufferTextureWidth = 134217746,

    [NativeName("SPVC_COMPILER_OPTION_MSL_AUX_BUFFER_INDEX")]
    MslAuxBufferIndex = 134217747,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SWIZZLE_BUFFER_INDEX")]
    MslSwizzleBufferIndex = 134217747,

    [NativeName("SPVC_COMPILER_OPTION_MSL_INDIRECT_PARAMS_BUFFER_INDEX")]
    MslIndirectParamsBufferIndex = 134217748,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SHADER_OUTPUT_BUFFER_INDEX")]
    MslShaderOutputBufferIndex = 134217749,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SHADER_PATCH_OUTPUT_BUFFER_INDEX")]
    MslShaderPatchOutputBufferIndex = 134217750,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SHADER_TESS_FACTOR_OUTPUT_BUFFER_INDEX")]
    MslShaderTessFactorOutputBufferIndex = 134217751,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SHADER_INPUT_WORKGROUP_INDEX")]
    MslShaderInputWorkgroupIndex = 134217752,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ENABLE_POINT_SIZE_BUILTIN")]
    MslEnablePointSizeBuiltin = 134217753,

    [NativeName("SPVC_COMPILER_OPTION_MSL_DISABLE_RASTERIZATION")]
    MslDisableRasterization = 134217754,

    [NativeName("SPVC_COMPILER_OPTION_MSL_CAPTURE_OUTPUT_TO_BUFFER")]
    MslCaptureOutputToBuffer = 134217755,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SWIZZLE_TEXTURE_SAMPLES")]
    MslSwizzleTextureSamples = 134217756,

    [NativeName("SPVC_COMPILER_OPTION_MSL_PAD_FRAGMENT_OUTPUT_COMPONENTS")]
    MslPadFragmentOutputComponents = 134217757,

    [NativeName("SPVC_COMPILER_OPTION_MSL_TESS_DOMAIN_ORIGIN_LOWER_LEFT")]
    MslTessDomainOriginLowerLeft = 134217758,

    [NativeName("SPVC_COMPILER_OPTION_MSL_PLATFORM")]
    MslPlatform = 134217759,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ARGUMENT_BUFFERS")]
    MslArgumentBuffers = 134217760,

    [NativeName("SPVC_COMPILER_OPTION_MSL_TEXTURE_BUFFER_NATIVE")]
    MslTextureBufferNative = 134217762,

    [NativeName("SPVC_COMPILER_OPTION_MSL_BUFFER_SIZE_BUFFER_INDEX")]
    MslBufferSizeBufferIndex = 134217764,

    [NativeName("SPVC_COMPILER_OPTION_MSL_MULTIVIEW")]
    MslMultiview = 134217766,

    [NativeName("SPVC_COMPILER_OPTION_MSL_VIEW_MASK_BUFFER_INDEX")]
    MslViewMaskBufferIndex = 134217767,

    [NativeName("SPVC_COMPILER_OPTION_MSL_DEVICE_INDEX")]
    MslDeviceIndex = 134217768,

    [NativeName("SPVC_COMPILER_OPTION_MSL_VIEW_INDEX_FROM_DEVICE_INDEX")]
    MslViewIndexFromDeviceIndex = 134217769,

    [NativeName("SPVC_COMPILER_OPTION_MSL_DISPATCH_BASE")]
    MslDispatchBase = 134217770,

    [NativeName("SPVC_COMPILER_OPTION_MSL_DYNAMIC_OFFSETS_BUFFER_INDEX")]
    MslDynamicOffsetsBufferIndex = 134217771,

    [NativeName("SPVC_COMPILER_OPTION_MSL_TEXTURE_1D_AS_2D")]
    MslTexture1DAs2D = 134217772,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ENABLE_BASE_INDEX_ZERO")]
    MslEnableBaseIndexZero = 134217773,

    [NativeName("SPVC_COMPILER_OPTION_MSL_IOS_FRAMEBUFFER_FETCH_SUBPASS")]
    MslIosFramebufferFetchSubpass = 134217774,

    [NativeName("SPVC_COMPILER_OPTION_MSL_FRAMEBUFFER_FETCH_SUBPASS")]
    MslFramebufferFetchSubpass = 134217774,

    [NativeName("SPVC_COMPILER_OPTION_MSL_INVARIANT_FP_MATH")]
    MslInvariantFpMath = 134217775,

    [NativeName("SPVC_COMPILER_OPTION_MSL_EMULATE_CUBEMAP_ARRAY")]
    MslEmulateCubemapArray = 134217776,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ENABLE_DECORATION_BINDING")]
    MslEnableDecorationBinding = 134217777,

    [NativeName("SPVC_COMPILER_OPTION_MSL_FORCE_ACTIVE_ARGUMENT_BUFFER_RESOURCES")]
    MslForceActiveArgumentBufferResources = 134217778,

    [NativeName("SPVC_COMPILER_OPTION_MSL_FORCE_NATIVE_ARRAYS")]
    MslForceNativeArrays = 134217779,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ENABLE_FRAG_OUTPUT_MASK")]
    MslEnableFragOutputMask = 134217784,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ENABLE_FRAG_DEPTH_BUILTIN")]
    MslEnableFragDepthBuiltin = 134217785,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ENABLE_FRAG_STENCIL_REF_BUILTIN")]
    MslEnableFragStencilRefBuiltin = 134217786,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ENABLE_CLIP_DISTANCE_USER_VARYING")]
    MslEnableClipDistanceUserVarying = 134217787,

    [NativeName("SPVC_COMPILER_OPTION_MSL_MULTI_PATCH_WORKGROUP")]
    MslMultiPatchWorkgroup = 134217789,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SHADER_INPUT_BUFFER_INDEX")]
    MslShaderInputBufferIndex = 134217790,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SHADER_INDEX_BUFFER_INDEX")]
    MslShaderIndexBufferIndex = 134217791,

    [NativeName("SPVC_COMPILER_OPTION_MSL_VERTEX_FOR_TESSELLATION")]
    MslVertexForTessellation = 134217792,

    [NativeName("SPVC_COMPILER_OPTION_MSL_VERTEX_INDEX_TYPE")]
    MslVertexIndexType = 134217793,

    [NativeName("SPVC_COMPILER_OPTION_MSL_MULTIVIEW_LAYERED_RENDERING")]
    MslMultiviewLayeredRendering = 134217795,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ARRAYED_SUBPASS_INPUT")]
    MslArrayedSubpassInput = 134217796,

    [NativeName("SPVC_COMPILER_OPTION_MSL_R32UI_LINEAR_TEXTURE_ALIGNMENT")]
    MslR32UiLinearTextureAlignment = 134217797,

    [NativeName("SPVC_COMPILER_OPTION_MSL_R32UI_ALIGNMENT_CONSTANT_ID")]
    MslR32UiAlignmentConstantId = 134217798,

    [NativeName("SPVC_COMPILER_OPTION_MSL_IOS_USE_SIMDGROUP_FUNCTIONS")]
    MslIosUseSimdgroupFunctions = 134217800,

    [NativeName("SPVC_COMPILER_OPTION_MSL_EMULATE_SUBGROUPS")]
    MslEmulateSubgroups = 134217801,

    [NativeName("SPVC_COMPILER_OPTION_MSL_FIXED_SUBGROUP_SIZE")]
    MslFixedSubgroupSize = 134217802,

    [NativeName("SPVC_COMPILER_OPTION_MSL_FORCE_SAMPLE_RATE_SHADING")]
    MslForceSampleRateShading = 134217803,

    [NativeName("SPVC_COMPILER_OPTION_MSL_IOS_SUPPORT_BASE_VERTEX_INSTANCE")]
    MslIosSupportBaseVertexInstance = 134217804,

    [NativeName("SPVC_COMPILER_OPTION_MSL_RAW_BUFFER_TESE_INPUT")]
    MslRawBufferTeseInput = 134217807,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SHADER_PATCH_INPUT_BUFFER_INDEX")]
    MslShaderPatchInputBufferIndex = 134217808,

    [NativeName("SPVC_COMPILER_OPTION_MSL_MANUAL_HELPER_INVOCATION_UPDATES")]
    MslManualHelperInvocationUpdates = 134217809,

    [NativeName("SPVC_COMPILER_OPTION_MSL_CHECK_DISCARDED_FRAG_STORES")]
    MslCheckDiscardedFragStores = 134217810,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ARGUMENT_BUFFERS_TIER")]
    MslArgumentBuffersTier = 134217812,

    [NativeName("SPVC_COMPILER_OPTION_MSL_SAMPLE_DREF_LOD_ARRAY_AS_GRAD")]
    MslSampleDrefLodArrayAsGrad = 134217813,

    [NativeName("SPVC_COMPILER_OPTION_MSL_READWRITE_TEXTURE_FENCES")]
    MslReadwriteTextureFences = 134217814,

    [NativeName("SPVC_COMPILER_OPTION_MSL_REPLACE_RECURSIVE_INPUTS")]
    MslReplaceRecursiveInputs = 134217815,

    [NativeName("SPVC_COMPILER_OPTION_MSL_AGX_MANUAL_CUBE_GRAD_FIXUP")]
    MslAgxManualCubeGradFixup = 134217816,

    [NativeName("SPVC_COMPILER_OPTION_MSL_FORCE_FRAGMENT_WITH_SIDE_EFFECTS_EXECUTION")]
    MslForceFragmentWithSideEffectsExecution = 134217817,

    [NativeName("SPVC_COMPILER_OPTION_MSL_AUTO_DISABLE_RASTERIZATION")]
    MslAutoDisableRasterization = 134217820,

    [NativeName("SPVC_COMPILER_OPTION_MSL_ENABLE_POINT_SIZE_DEFAULT")]
    MslEnablePointSizeDefault = 134217821,

    [NativeName("SPVC_COMPILER_OPTION_MSL_INSTANCE_RELATIVE_PATCH_ID")]
    MslInstanceRelativePatchId = 134217823,
}
