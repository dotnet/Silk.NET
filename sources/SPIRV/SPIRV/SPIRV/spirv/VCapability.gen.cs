// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvCapability_")]
public enum VCapability : uint
{
    [NativeName("SpvCapabilityMatrix")]
    Matrix = 0,

    [NativeName("SpvCapabilityShader")]
    Shader = 1,

    [NativeName("SpvCapabilityGeometry")]
    Geometry = 2,

    [NativeName("SpvCapabilityTessellation")]
    Tessellation = 3,

    [NativeName("SpvCapabilityAddresses")]
    Addresses = 4,

    [NativeName("SpvCapabilityLinkage")]
    Linkage = 5,

    [NativeName("SpvCapabilityKernel")]
    Kernel = 6,

    [NativeName("SpvCapabilityVector16")]
    Vector16 = 7,

    [NativeName("SpvCapabilityFloat16Buffer")]
    Float16Buffer = 8,

    [NativeName("SpvCapabilityFloat16")]
    Float16 = 9,

    [NativeName("SpvCapabilityFloat64")]
    Float64 = 10,

    [NativeName("SpvCapabilityInt64")]
    Int64 = 11,

    [NativeName("SpvCapabilityInt64Atomics")]
    Int64Atomics = 12,

    [NativeName("SpvCapabilityImageBasic")]
    ImageBasic = 13,

    [NativeName("SpvCapabilityImageReadWrite")]
    ImageReadWrite = 14,

    [NativeName("SpvCapabilityImageMipmap")]
    ImageMipmap = 15,

    [NativeName("SpvCapabilityPipes")]
    Pipes = 17,

    [NativeName("SpvCapabilityGroups")]
    Groups = 18,

    [NativeName("SpvCapabilityDeviceEnqueue")]
    DeviceEnqueue = 19,

    [NativeName("SpvCapabilityLiteralSampler")]
    LiteralSampler = 20,

    [NativeName("SpvCapabilityAtomicStorage")]
    AtomicStorage = 21,

    [NativeName("SpvCapabilityInt16")]
    Int16 = 22,

    [NativeName("SpvCapabilityTessellationPointSize")]
    TessellationPointSize = 23,

    [NativeName("SpvCapabilityGeometryPointSize")]
    GeometryPointSize = 24,

    [NativeName("SpvCapabilityImageGatherExtended")]
    ImageGatherExtended = 25,

    [NativeName("SpvCapabilityStorageImageMultisample")]
    StorageImageMultisample = 27,

    [NativeName("SpvCapabilityUniformBufferArrayDynamicIndexing")]
    UniformBufferArrayDynamicIndexing = 28,

    [NativeName("SpvCapabilitySampledImageArrayDynamicIndexing")]
    SampledImageArrayDynamicIndexing = 29,

    [NativeName("SpvCapabilityStorageBufferArrayDynamicIndexing")]
    StorageBufferArrayDynamicIndexing = 30,

    [NativeName("SpvCapabilityStorageImageArrayDynamicIndexing")]
    StorageImageArrayDynamicIndexing = 31,

    [NativeName("SpvCapabilityClipDistance")]
    ClipDistance = 32,

    [NativeName("SpvCapabilityCullDistance")]
    CullDistance = 33,

    [NativeName("SpvCapabilityImageCubeArray")]
    ImageCubeArray = 34,

    [NativeName("SpvCapabilitySampleRateShading")]
    SampleRateShading = 35,

    [NativeName("SpvCapabilityImageRect")]
    ImageRect = 36,

    [NativeName("SpvCapabilitySampledRect")]
    SampledRect = 37,

    [NativeName("SpvCapabilityGenericPointer")]
    GenericPointer = 38,

    [NativeName("SpvCapabilityInt8")]
    Int8 = 39,

    [NativeName("SpvCapabilityInputAttachment")]
    InputAttachment = 40,

    [NativeName("SpvCapabilitySparseResidency")]
    SparseResidency = 41,

    [NativeName("SpvCapabilityMinLod")]
    MinLod = 42,

    [NativeName("SpvCapabilitySampled1D")]
    Sampled1D = 43,

    [NativeName("SpvCapabilityImage1D")]
    Image1D = 44,

    [NativeName("SpvCapabilitySampledCubeArray")]
    SampledCubeArray = 45,

    [NativeName("SpvCapabilitySampledBuffer")]
    SampledBuffer = 46,

    [NativeName("SpvCapabilityImageBuffer")]
    ImageBuffer = 47,

    [NativeName("SpvCapabilityImageMSArray")]
    ImageMSArray = 48,

    [NativeName("SpvCapabilityStorageImageExtendedFormats")]
    StorageImageExtendedFormats = 49,

    [NativeName("SpvCapabilityImageQuery")]
    ImageQuery = 50,

    [NativeName("SpvCapabilityDerivativeControl")]
    DerivativeControl = 51,

    [NativeName("SpvCapabilityInterpolationFunction")]
    InterpolationFunction = 52,

    [NativeName("SpvCapabilityTransformFeedback")]
    TransformFeedback = 53,

    [NativeName("SpvCapabilityGeometryStreams")]
    GeometryStreams = 54,

    [NativeName("SpvCapabilityStorageImageReadWithoutFormat")]
    StorageImageReadWithoutFormat = 55,

    [NativeName("SpvCapabilityStorageImageWriteWithoutFormat")]
    StorageImageWriteWithoutFormat = 56,

    [NativeName("SpvCapabilityMultiViewport")]
    MultiViewport = 57,

    [NativeName("SpvCapabilitySubgroupDispatch")]
    SubgroupDispatch = 58,

    [NativeName("SpvCapabilityNamedBarrier")]
    NamedBarrier = 59,

    [NativeName("SpvCapabilityPipeStorage")]
    PipeStorage = 60,

    [NativeName("SpvCapabilityGroupNonUniform")]
    GroupNonUniform = 61,

    [NativeName("SpvCapabilityGroupNonUniformVote")]
    GroupNonUniformVote = 62,

    [NativeName("SpvCapabilityGroupNonUniformArithmetic")]
    GroupNonUniformArithmetic = 63,

    [NativeName("SpvCapabilityGroupNonUniformBallot")]
    GroupNonUniformBallot = 64,

    [NativeName("SpvCapabilityGroupNonUniformShuffle")]
    GroupNonUniformShuffle = 65,

    [NativeName("SpvCapabilityGroupNonUniformShuffleRelative")]
    GroupNonUniformShuffleRelative = 66,

    [NativeName("SpvCapabilityGroupNonUniformClustered")]
    GroupNonUniformClustered = 67,

    [NativeName("SpvCapabilityGroupNonUniformQuad")]
    GroupNonUniformQuad = 68,

    [NativeName("SpvCapabilityShaderLayer")]
    ShaderLayer = 69,

    [NativeName("SpvCapabilityShaderViewportIndex")]
    ShaderViewportIndex = 70,

    [NativeName("SpvCapabilityUniformDecoration")]
    UniformDecoration = 71,

    [NativeName("SpvCapabilityCoreBuiltinsARM")]
    CoreBuiltinsArm = 4165,

    [NativeName("SpvCapabilityTileImageColorReadAccessEXT")]
    TileImageColorReadAccessExt = 4166,

    [NativeName("SpvCapabilityTileImageDepthReadAccessEXT")]
    TileImageDepthReadAccessExt = 4167,

    [NativeName("SpvCapabilityTileImageStencilReadAccessEXT")]
    TileImageStencilReadAccessExt = 4168,

    [NativeName("SpvCapabilityTensorsARM")]
    TensorsArm = 4174,

    [NativeName("SpvCapabilityStorageTensorArrayDynamicIndexingARM")]
    StorageTensorArrayDynamicIndexingArm = 4175,

    [NativeName("SpvCapabilityStorageTensorArrayNonUniformIndexingARM")]
    StorageTensorArrayNonUniformIndexingArm = 4176,

    [NativeName("SpvCapabilityGraphARM")]
    GraphArm = 4191,

    [NativeName("SpvCapabilityCooperativeMatrixLayoutsARM")]
    CooperativeMatrixLayoutsArm = 4201,

    [NativeName("SpvCapabilityFloat8EXT")]
    Float8Ext = 4212,

    [NativeName("SpvCapabilityFloat8CooperativeMatrixEXT")]
    Float8CooperativeMatrixExt = 4213,

    [NativeName("SpvCapabilityFragmentShadingRateKHR")]
    FragmentShadingRateKhr = 4422,

    [NativeName("SpvCapabilitySubgroupBallotKHR")]
    SubgroupBallotKhr = 4423,

    [NativeName("SpvCapabilityDrawParameters")]
    DrawParameters = 4427,

    [NativeName("SpvCapabilityWorkgroupMemoryExplicitLayoutKHR")]
    WorkgroupMemoryExplicitLayoutKhr = 4428,

    [NativeName("SpvCapabilityWorkgroupMemoryExplicitLayout8BitAccessKHR")]
    WorkgroupMemoryExplicitLayout8BitAccessKhr = 4429,

    [NativeName("SpvCapabilityWorkgroupMemoryExplicitLayout16BitAccessKHR")]
    WorkgroupMemoryExplicitLayout16BitAccessKhr = 4430,

    [NativeName("SpvCapabilitySubgroupVoteKHR")]
    SubgroupVoteKhr = 4431,

    [NativeName("SpvCapabilityStorageBuffer16BitAccess")]
    StorageBuffer16BitAccess = 4433,

    [NativeName("SpvCapabilityStorageUniformBufferBlock16")]
    StorageUniformBufferBlock16 = 4433,

    [NativeName("SpvCapabilityStorageUniform16")]
    StorageUniform16 = 4434,

    [NativeName("SpvCapabilityUniformAndStorageBuffer16BitAccess")]
    UniformAndStorageBuffer16BitAccess = 4434,

    [NativeName("SpvCapabilityStoragePushConstant16")]
    StoragePushConstant16 = 4435,

    [NativeName("SpvCapabilityStorageInputOutput16")]
    StorageInputOutput16 = 4436,

    [NativeName("SpvCapabilityDeviceGroup")]
    DeviceGroup = 4437,

    [NativeName("SpvCapabilityMultiView")]
    MultiView = 4439,

    [NativeName("SpvCapabilityVariablePointersStorageBuffer")]
    VariablePointersStorageBuffer = 4441,

    [NativeName("SpvCapabilityVariablePointers")]
    VariablePointers = 4442,

    [NativeName("SpvCapabilityAtomicStorageOps")]
    AtomicStorageOps = 4445,

    [NativeName("SpvCapabilitySampleMaskPostDepthCoverage")]
    SampleMaskPostDepthCoverage = 4447,

    [NativeName("SpvCapabilityStorageBuffer8BitAccess")]
    StorageBuffer8BitAccess = 4448,

    [NativeName("SpvCapabilityUniformAndStorageBuffer8BitAccess")]
    UniformAndStorageBuffer8BitAccess = 4449,

    [NativeName("SpvCapabilityStoragePushConstant8")]
    StoragePushConstant8 = 4450,

    [NativeName("SpvCapabilityDenormPreserve")]
    DenormPreserve = 4464,

    [NativeName("SpvCapabilityDenormFlushToZero")]
    DenormFlushToZero = 4465,

    [NativeName("SpvCapabilitySignedZeroInfNanPreserve")]
    SignedZeroInfNanPreserve = 4466,

    [NativeName("SpvCapabilityRoundingModeRTE")]
    RoundingModeRte = 4467,

    [NativeName("SpvCapabilityRoundingModeRTZ")]
    RoundingModeRtz = 4468,

    [NativeName("SpvCapabilityRayQueryProvisionalKHR")]
    RayQueryProvisionalKhr = 4471,

    [NativeName("SpvCapabilityRayQueryKHR")]
    RayQueryKhr = 4472,

    [NativeName("SpvCapabilityUntypedPointersKHR")]
    UntypedPointersKhr = 4473,

    [NativeName("SpvCapabilityRayTraversalPrimitiveCullingKHR")]
    RayTraversalPrimitiveCullingKhr = 4478,

    [NativeName("SpvCapabilityRayTracingKHR")]
    RayTracingKhr = 4479,

    [NativeName("SpvCapabilityTextureSampleWeightedQCOM")]
    TextureSampleWeightedQcom = 4484,

    [NativeName("SpvCapabilityTextureBoxFilterQCOM")]
    TextureBoxFilterQcom = 4485,

    [NativeName("SpvCapabilityTextureBlockMatchQCOM")]
    TextureBlockMatchQcom = 4486,

    [NativeName("SpvCapabilityTileShadingQCOM")]
    TileShadingQcom = 4495,

    [NativeName("SpvCapabilityCooperativeMatrixConversionQCOM")]
    CooperativeMatrixConversionQcom = 4496,

    [NativeName("SpvCapabilityTextureBlockMatch2QCOM")]
    TextureBlockMatch2Qcom = 4498,

    [NativeName("SpvCapabilityFloat16ImageAMD")]
    Float16ImageAmd = 5008,

    [NativeName("SpvCapabilityImageGatherBiasLodAMD")]
    ImageGatherBiasLodAmd = 5009,

    [NativeName("SpvCapabilityFragmentMaskAMD")]
    FragmentMaskAmd = 5010,

    [NativeName("SpvCapabilityStencilExportEXT")]
    StencilExportExt = 5013,

    [NativeName("SpvCapabilityImageReadWriteLodAMD")]
    ImageReadWriteLodAmd = 5015,

    [NativeName("SpvCapabilityInt64ImageEXT")]
    Int64ImageExt = 5016,

    [NativeName("SpvCapabilityShaderClockKHR")]
    ShaderClockKhr = 5055,

    [NativeName("SpvCapabilityShaderEnqueueAMDX")]
    ShaderEnqueueAmdx = 5067,

    [NativeName("SpvCapabilityQuadControlKHR")]
    QuadControlKhr = 5087,

    [NativeName("SpvCapabilityInt4TypeINTEL")]
    Int4TypeIntel = 5112,

    [NativeName("SpvCapabilityInt4CooperativeMatrixINTEL")]
    Int4CooperativeMatrixIntel = 5114,

    [NativeName("SpvCapabilityBFloat16TypeKHR")]
    BFloat16TypeKhr = 5116,

    [NativeName("SpvCapabilityBFloat16DotProductKHR")]
    BFloat16DotProductKhr = 5117,

    [NativeName("SpvCapabilityBFloat16CooperativeMatrixKHR")]
    BFloat16CooperativeMatrixKhr = 5118,

    [NativeName("SpvCapabilityAbortKHR")]
    AbortKhr = 5120,

    [NativeName("SpvCapabilityDescriptorHeapEXT")]
    DescriptorHeapExt = 5128,

    [NativeName("SpvCapabilityConstantDataKHR")]
    ConstantDataKhr = 5146,

    [NativeName("SpvCapabilityPoisonFreezeKHR")]
    PoisonFreezeKhr = 5156,

    [NativeName("SpvCapabilitySampleMaskOverrideCoverageNV")]
    SampleMaskOverrideCoverageNV = 5249,

    [NativeName("SpvCapabilityGeometryShaderPassthroughNV")]
    GeometryShaderPassthroughNV = 5251,

    [NativeName("SpvCapabilityShaderViewportIndexLayerEXT")]
    ShaderViewportIndexLayerExt = 5254,

    [NativeName("SpvCapabilityShaderViewportIndexLayerNV")]
    ShaderViewportIndexLayerNV = 5254,

    [NativeName("SpvCapabilityShaderViewportMaskNV")]
    ShaderViewportMaskNV = 5255,

    [NativeName("SpvCapabilityShaderStereoViewNV")]
    ShaderStereoViewNV = 5259,

    [NativeName("SpvCapabilityPerViewAttributesNV")]
    PerViewAttributesNV = 5260,

    [NativeName("SpvCapabilityFragmentFullyCoveredEXT")]
    FragmentFullyCoveredExt = 5265,

    [NativeName("SpvCapabilityMeshShadingNV")]
    MeshShadingNV = 5266,

    [NativeName("SpvCapabilityImageFootprintNV")]
    ImageFootprintNV = 5282,

    [NativeName("SpvCapabilityMeshShadingEXT")]
    MeshShadingExt = 5283,

    [NativeName("SpvCapabilityFragmentBarycentricKHR")]
    FragmentBarycentricKhr = 5284,

    [NativeName("SpvCapabilityFragmentBarycentricNV")]
    FragmentBarycentricNV = 5284,

    [NativeName("SpvCapabilityComputeDerivativeGroupQuadsKHR")]
    ComputeDerivativeGroupQuadsKhr = 5288,

    [NativeName("SpvCapabilityComputeDerivativeGroupQuadsNV")]
    ComputeDerivativeGroupQuadsNV = 5288,

    [NativeName("SpvCapabilityFragmentDensityEXT")]
    FragmentDensityExt = 5291,

    [NativeName("SpvCapabilityShadingRateNV")]
    ShadingRateNV = 5291,

    [NativeName("SpvCapabilityGroupNonUniformPartitionedEXT")]
    GroupNonUniformPartitionedExt = 5297,

    [NativeName("SpvCapabilityGroupNonUniformPartitionedNV")]
    GroupNonUniformPartitionedNV = 5297,

    [NativeName("SpvCapabilityShaderNonUniform")]
    ShaderNonUniform = 5301,

    [NativeName("SpvCapabilityShaderNonUniformEXT")]
    ShaderNonUniformExt = 5301,

    [NativeName("SpvCapabilityRuntimeDescriptorArray")]
    RuntimeDescriptorArray = 5302,

    [NativeName("SpvCapabilityRuntimeDescriptorArrayEXT")]
    RuntimeDescriptorArrayExt = 5302,

    [NativeName("SpvCapabilityInputAttachmentArrayDynamicIndexing")]
    InputAttachmentArrayDynamicIndexing = 5303,

    [NativeName("SpvCapabilityInputAttachmentArrayDynamicIndexingEXT")]
    InputAttachmentArrayDynamicIndexingExt = 5303,

    [NativeName("SpvCapabilityUniformTexelBufferArrayDynamicIndexing")]
    UniformTexelBufferArrayDynamicIndexing = 5304,

    [NativeName("SpvCapabilityUniformTexelBufferArrayDynamicIndexingEXT")]
    UniformTexelBufferArrayDynamicIndexingExt = 5304,

    [NativeName("SpvCapabilityStorageTexelBufferArrayDynamicIndexing")]
    StorageTexelBufferArrayDynamicIndexing = 5305,

    [NativeName("SpvCapabilityStorageTexelBufferArrayDynamicIndexingEXT")]
    StorageTexelBufferArrayDynamicIndexingExt = 5305,

    [NativeName("SpvCapabilityUniformBufferArrayNonUniformIndexing")]
    UniformBufferArrayNonUniformIndexing = 5306,

    [NativeName("SpvCapabilityUniformBufferArrayNonUniformIndexingEXT")]
    UniformBufferArrayNonUniformIndexingExt = 5306,

    [NativeName("SpvCapabilitySampledImageArrayNonUniformIndexing")]
    SampledImageArrayNonUniformIndexing = 5307,

    [NativeName("SpvCapabilitySampledImageArrayNonUniformIndexingEXT")]
    SampledImageArrayNonUniformIndexingExt = 5307,

    [NativeName("SpvCapabilityStorageBufferArrayNonUniformIndexing")]
    StorageBufferArrayNonUniformIndexing = 5308,

    [NativeName("SpvCapabilityStorageBufferArrayNonUniformIndexingEXT")]
    StorageBufferArrayNonUniformIndexingExt = 5308,

    [NativeName("SpvCapabilityStorageImageArrayNonUniformIndexing")]
    StorageImageArrayNonUniformIndexing = 5309,

    [NativeName("SpvCapabilityStorageImageArrayNonUniformIndexingEXT")]
    StorageImageArrayNonUniformIndexingExt = 5309,

    [NativeName("SpvCapabilityInputAttachmentArrayNonUniformIndexing")]
    InputAttachmentArrayNonUniformIndexing = 5310,

    [NativeName("SpvCapabilityInputAttachmentArrayNonUniformIndexingEXT")]
    InputAttachmentArrayNonUniformIndexingExt = 5310,

    [NativeName("SpvCapabilityUniformTexelBufferArrayNonUniformIndexing")]
    UniformTexelBufferArrayNonUniformIndexing = 5311,

    [NativeName("SpvCapabilityUniformTexelBufferArrayNonUniformIndexingEXT")]
    UniformTexelBufferArrayNonUniformIndexingExt = 5311,

    [NativeName("SpvCapabilityStorageTexelBufferArrayNonUniformIndexing")]
    StorageTexelBufferArrayNonUniformIndexing = 5312,

    [NativeName("SpvCapabilityStorageTexelBufferArrayNonUniformIndexingEXT")]
    StorageTexelBufferArrayNonUniformIndexingExt = 5312,

    [NativeName("SpvCapabilityRayTracingPositionFetchKHR")]
    RayTracingPositionFetchKhr = 5336,

    [NativeName("SpvCapabilityRayTracingNV")]
    RayTracingNV = 5340,

    [NativeName("SpvCapabilityRayTracingMotionBlurNV")]
    RayTracingMotionBlurNV = 5341,

    [NativeName("SpvCapabilityVulkanMemoryModel")]
    VulkanMemoryModel = 5345,

    [NativeName("SpvCapabilityVulkanMemoryModelKHR")]
    VulkanMemoryModelKhr = 5345,

    [NativeName("SpvCapabilityVulkanMemoryModelDeviceScope")]
    VulkanMemoryModelDeviceScope = 5346,

    [NativeName("SpvCapabilityVulkanMemoryModelDeviceScopeKHR")]
    VulkanMemoryModelDeviceScopeKhr = 5346,

    [NativeName("SpvCapabilityPhysicalStorageBufferAddresses")]
    PhysicalStorageBufferAddresses = 5347,

    [NativeName("SpvCapabilityPhysicalStorageBufferAddressesEXT")]
    PhysicalStorageBufferAddressesExt = 5347,

    [NativeName("SpvCapabilityComputeDerivativeGroupLinearKHR")]
    ComputeDerivativeGroupLinearKhr = 5350,

    [NativeName("SpvCapabilityComputeDerivativeGroupLinearNV")]
    ComputeDerivativeGroupLinearNV = 5350,

    [NativeName("SpvCapabilityRayTracingProvisionalKHR")]
    RayTracingProvisionalKhr = 5353,

    [NativeName("SpvCapabilityCooperativeMatrixNV")]
    CooperativeMatrixNV = 5357,

    [NativeName("SpvCapabilityFragmentShaderSampleInterlockEXT")]
    FragmentShaderSampleInterlockExt = 5363,

    [NativeName("SpvCapabilityFragmentShaderShadingRateInterlockEXT")]
    FragmentShaderShadingRateInterlockExt = 5372,

    [NativeName("SpvCapabilityShaderSMBuiltinsNV")]
    ShaderSMBuiltinsNV = 5373,

    [NativeName("SpvCapabilityFragmentShaderPixelInterlockEXT")]
    FragmentShaderPixelInterlockExt = 5378,

    [NativeName("SpvCapabilityDemoteToHelperInvocation")]
    DemoteToHelperInvocation = 5379,

    [NativeName("SpvCapabilityDemoteToHelperInvocationEXT")]
    DemoteToHelperInvocationExt = 5379,

    [NativeName("SpvCapabilityDisplacementMicromapNV")]
    DisplacementMicromapNV = 5380,

    [NativeName("SpvCapabilityRayTracingOpacityMicromapEXT")]
    RayTracingOpacityMicromapExt = 5381,

    [NativeName("SpvCapabilityShaderInvocationReorderNV")]
    ShaderInvocationReorderNV = 5383,

    [NativeName("SpvCapabilityShaderInvocationReorderEXT")]
    ShaderInvocationReorderExt = 5388,

    [NativeName("SpvCapabilityBindlessTextureNV")]
    BindlessTextureNV = 5390,

    [NativeName("SpvCapabilityRayQueryPositionFetchKHR")]
    RayQueryPositionFetchKhr = 5391,

    [NativeName("SpvCapabilityCooperativeVectorNV")]
    CooperativeVectorNV = 5394,

    [NativeName("SpvCapabilityAtomicFloat16VectorNV")]
    AtomicFloat16VectorNV = 5404,

    [NativeName("SpvCapabilityRayTracingDisplacementMicromapNV")]
    RayTracingDisplacementMicromapNV = 5409,

    [NativeName("SpvCapabilityRawAccessChainsNV")]
    RawAccessChainsNV = 5414,

    [NativeName("SpvCapabilityRayTracingSpheresGeometryNV")]
    RayTracingSpheresGeometryNV = 5418,

    [NativeName("SpvCapabilityRayTracingLinearSweptSpheresGeometryNV")]
    RayTracingLinearSweptSpheresGeometryNV = 5419,

    [NativeName("SpvCapabilityPushConstantBanksNV")]
    PushConstantBanksNV = 5423,

    [NativeName("SpvCapabilityLongVectorEXT")]
    LongVectorExt = 5425,

    [NativeName("SpvCapabilityShader64BitIndexingEXT")]
    Shader64BitIndexingExt = 5426,

    [NativeName("SpvCapabilityCooperativeMatrixReductionsNV")]
    CooperativeMatrixReductionsNV = 5430,

    [NativeName("SpvCapabilityCooperativeMatrixConversionsNV")]
    CooperativeMatrixConversionsNV = 5431,

    [NativeName("SpvCapabilityCooperativeMatrixPerElementOperationsNV")]
    CooperativeMatrixPerElementOperationsNV = 5432,

    [NativeName("SpvCapabilityCooperativeMatrixTensorAddressingNV")]
    CooperativeMatrixTensorAddressingNV = 5433,

    [NativeName("SpvCapabilityCooperativeMatrixBlockLoadsNV")]
    CooperativeMatrixBlockLoadsNV = 5434,

    [NativeName("SpvCapabilityCooperativeVectorTrainingNV")]
    CooperativeVectorTrainingNV = 5435,

    [NativeName("SpvCapabilityRayTracingClusterAccelerationStructureNV")]
    RayTracingClusterAccelerationStructureNV = 5437,

    [NativeName("SpvCapabilityTensorAddressingNV")]
    TensorAddressingNV = 5439,

    [NativeName("SpvCapabilitySubgroupShuffleINTEL")]
    SubgroupShuffleIntel = 5568,

    [NativeName("SpvCapabilitySubgroupBufferBlockIOINTEL")]
    SubgroupBufferBlockIointel = 5569,

    [NativeName("SpvCapabilitySubgroupImageBlockIOINTEL")]
    SubgroupImageBlockIointel = 5570,

    [NativeName("SpvCapabilitySubgroupImageMediaBlockIOINTEL")]
    SubgroupImageMediaBlockIointel = 5579,

    [NativeName("SpvCapabilityRoundToInfinityINTEL")]
    RoundToInfinityIntel = 5582,

    [NativeName("SpvCapabilityFloatingPointModeINTEL")]
    FloatingPointModeIntel = 5583,

    [NativeName("SpvCapabilityIntegerFunctions2INTEL")]
    IntegerFunctions2Intel = 5584,

    [NativeName("SpvCapabilityFunctionPointersINTEL")]
    FunctionPointersIntel = 5603,

    [NativeName("SpvCapabilityIndirectReferencesINTEL")]
    IndirectReferencesIntel = 5604,

    [NativeName("SpvCapabilityAsmINTEL")]
    AsmIntel = 5606,

    [NativeName("SpvCapabilityAtomicFloat32MinMaxEXT")]
    AtomicFloat32MinMaxExt = 5612,

    [NativeName("SpvCapabilityAtomicFloat64MinMaxEXT")]
    AtomicFloat64MinMaxExt = 5613,

    [NativeName("SpvCapabilityAtomicFloat16MinMaxEXT")]
    AtomicFloat16MinMaxExt = 5616,

    [NativeName("SpvCapabilityVectorComputeINTEL")]
    VectorComputeIntel = 5617,

    [NativeName("SpvCapabilityVectorAnyINTEL")]
    VectorAnyIntel = 5619,

    [NativeName("SpvCapabilityExpectAssumeKHR")]
    ExpectAssumeKhr = 5629,

    [NativeName("SpvCapabilitySubgroupAvcMotionEstimationINTEL")]
    SubgroupAvcMotionEstimationIntel = 5696,

    [NativeName("SpvCapabilitySubgroupAvcMotionEstimationIntraINTEL")]
    SubgroupAvcMotionEstimationIntraIntel = 5697,

    [NativeName("SpvCapabilitySubgroupAvcMotionEstimationChromaINTEL")]
    SubgroupAvcMotionEstimationChromaIntel = 5698,

    [NativeName("SpvCapabilityVariableLengthArrayINTEL")]
    VariableLengthArrayIntel = 5817,

    [NativeName("SpvCapabilityFunctionFloatControlINTEL")]
    FunctionFloatControlIntel = 5821,

    [NativeName("SpvCapabilityFPGAMemoryAttributesALTERA")]
    FpgaMemoryAttributesAltera = 5824,

    [NativeName("SpvCapabilityFPGAMemoryAttributesINTEL")]
    FpgaMemoryAttributesIntel = 5824,

    [NativeName("SpvCapabilityFPFastMathModeINTEL")]
    FPFastMathModeIntel = 5837,

    [NativeName("SpvCapabilityArbitraryPrecisionIntegersALTERA")]
    ArbitraryPrecisionIntegersAltera = 5844,

    [NativeName("SpvCapabilityArbitraryPrecisionIntegersINTEL")]
    ArbitraryPrecisionIntegersIntel = 5844,

    [NativeName("SpvCapabilityArbitraryPrecisionFloatingPointALTERA")]
    ArbitraryPrecisionFloatingPointAltera = 5845,

    [NativeName("SpvCapabilityArbitraryPrecisionFloatingPointINTEL")]
    ArbitraryPrecisionFloatingPointIntel = 5845,

    [NativeName("SpvCapabilityUnstructuredLoopControlsINTEL")]
    UnstructuredLoopControlsIntel = 5886,

    [NativeName("SpvCapabilityFPGALoopControlsALTERA")]
    FpgaLoopControlsAltera = 5888,

    [NativeName("SpvCapabilityFPGALoopControlsINTEL")]
    FpgaLoopControlsIntel = 5888,

    [NativeName("SpvCapabilityKernelAttributesINTEL")]
    KernelAttributesIntel = 5892,

    [NativeName("SpvCapabilityFPGAKernelAttributesINTEL")]
    FpgaKernelAttributesIntel = 5897,

    [NativeName("SpvCapabilityFPGAMemoryAccessesALTERA")]
    FpgaMemoryAccessesAltera = 5898,

    [NativeName("SpvCapabilityFPGAMemoryAccessesINTEL")]
    FpgaMemoryAccessesIntel = 5898,

    [NativeName("SpvCapabilityFPGAClusterAttributesALTERA")]
    FpgaClusterAttributesAltera = 5904,

    [NativeName("SpvCapabilityFPGAClusterAttributesINTEL")]
    FpgaClusterAttributesIntel = 5904,

    [NativeName("SpvCapabilityLoopFuseALTERA")]
    LoopFuseAltera = 5906,

    [NativeName("SpvCapabilityLoopFuseINTEL")]
    LoopFuseIntel = 5906,

    [NativeName("SpvCapabilityFPGADSPControlALTERA")]
    FpgadspControlAltera = 5908,

    [NativeName("SpvCapabilityFPGADSPControlINTEL")]
    FpgadspControlIntel = 5908,

    [NativeName("SpvCapabilityMemoryAccessAliasingINTEL")]
    MemoryAccessAliasingIntel = 5910,

    [NativeName("SpvCapabilityFPGAInvocationPipeliningAttributesALTERA")]
    FpgaInvocationPipeliningAttributesAltera = 5916,

    [NativeName("SpvCapabilityFPGAInvocationPipeliningAttributesINTEL")]
    FpgaInvocationPipeliningAttributesIntel = 5916,

    [NativeName("SpvCapabilityFPGABufferLocationALTERA")]
    FpgaBufferLocationAltera = 5920,

    [NativeName("SpvCapabilityFPGABufferLocationINTEL")]
    FpgaBufferLocationIntel = 5920,

    [NativeName("SpvCapabilityArbitraryPrecisionFixedPointALTERA")]
    ArbitraryPrecisionFixedPointAltera = 5922,

    [NativeName("SpvCapabilityArbitraryPrecisionFixedPointINTEL")]
    ArbitraryPrecisionFixedPointIntel = 5922,

    [NativeName("SpvCapabilityUSMStorageClassesALTERA")]
    UsmStorageClassesAltera = 5935,

    [NativeName("SpvCapabilityUSMStorageClassesINTEL")]
    UsmStorageClassesIntel = 5935,

    [NativeName("SpvCapabilityRuntimeAlignedAttributeALTERA")]
    RuntimeAlignedAttributeAltera = 5939,

    [NativeName("SpvCapabilityRuntimeAlignedAttributeINTEL")]
    RuntimeAlignedAttributeIntel = 5939,

    [NativeName("SpvCapabilityIOPipesALTERA")]
    IOPipesAltera = 5943,

    [NativeName("SpvCapabilityIOPipesINTEL")]
    IOPipesIntel = 5943,

    [NativeName("SpvCapabilityBlockingPipesALTERA")]
    BlockingPipesAltera = 5945,

    [NativeName("SpvCapabilityBlockingPipesINTEL")]
    BlockingPipesIntel = 5945,

    [NativeName("SpvCapabilityFPGARegALTERA")]
    FpgaRegAltera = 5948,

    [NativeName("SpvCapabilityFPGARegINTEL")]
    FpgaRegIntel = 5948,

    [NativeName("SpvCapabilityDotProductInputAll")]
    DotProductInputAll = 6016,

    [NativeName("SpvCapabilityDotProductInputAllKHR")]
    DotProductInputAllKhr = 6016,

    [NativeName("SpvCapabilityDotProductInput4x8Bit")]
    DotProductInput4x8Bit = 6017,

    [NativeName("SpvCapabilityDotProductInput4x8BitKHR")]
    DotProductInput4x8BitKhr = 6017,

    [NativeName("SpvCapabilityDotProductInput4x8BitPacked")]
    DotProductInput4x8BitPacked = 6018,

    [NativeName("SpvCapabilityDotProductInput4x8BitPackedKHR")]
    DotProductInput4x8BitPackedKhr = 6018,

    [NativeName("SpvCapabilityDotProduct")]
    DotProduct = 6019,

    [NativeName("SpvCapabilityDotProductKHR")]
    DotProductKhr = 6019,

    [NativeName("SpvCapabilityRayCullMaskKHR")]
    RayCullMaskKhr = 6020,

    [NativeName("SpvCapabilityCooperativeMatrixKHR")]
    CooperativeMatrixKhr = 6022,

    [NativeName("SpvCapabilityReplicatedCompositesEXT")]
    ReplicatedCompositesExt = 6024,

    [NativeName("SpvCapabilityBitInstructions")]
    BitInstructions = 6025,

    [NativeName("SpvCapabilityGroupNonUniformRotateKHR")]
    GroupNonUniformRotateKhr = 6026,

    [NativeName("SpvCapabilityFloatControls2")]
    FloatControls2 = 6029,

    [NativeName("SpvCapabilityFMAKHR")]
    Fmakhr = 6030,

    [NativeName("SpvCapabilityAtomicFloat32AddEXT")]
    AtomicFloat32AddExt = 6033,

    [NativeName("SpvCapabilityAtomicFloat64AddEXT")]
    AtomicFloat64AddExt = 6034,

    [NativeName("SpvCapabilityLongCompositesINTEL")]
    LongCompositesIntel = 6089,

    [NativeName("SpvCapabilityOptNoneEXT")]
    OptNoneExt = 6094,

    [NativeName("SpvCapabilityOptNoneINTEL")]
    OptNoneIntel = 6094,

    [NativeName("SpvCapabilityAtomicFloat16AddEXT")]
    AtomicFloat16AddExt = 6095,

    [NativeName("SpvCapabilityDebugInfoModuleINTEL")]
    DebugInfoModuleIntel = 6114,

    [NativeName("SpvCapabilityBFloat16ConversionINTEL")]
    BFloat16ConversionIntel = 6115,

    [NativeName("SpvCapabilitySplitBarrierINTEL")]
    SplitBarrierIntel = 6141,

    [NativeName("SpvCapabilityArithmeticFenceEXT")]
    ArithmeticFenceExt = 6144,

    [NativeName("SpvCapabilityFPGAClusterAttributesV2ALTERA")]
    FpgaClusterAttributesV2Altera = 6150,

    [NativeName("SpvCapabilityFPGAClusterAttributesV2INTEL")]
    FpgaClusterAttributesV2Intel = 6150,

    [NativeName("SpvCapabilityFPGAKernelAttributesv2INTEL")]
    FpgaKernelAttributesv2Intel = 6161,

    [NativeName("SpvCapabilityTaskSequenceALTERA")]
    TaskSequenceAltera = 6162,

    [NativeName("SpvCapabilityTaskSequenceINTEL")]
    TaskSequenceIntel = 6162,

    [NativeName("SpvCapabilityFPMaxErrorINTEL")]
    FPMaxErrorIntel = 6169,

    [NativeName("SpvCapabilityFPGALatencyControlALTERA")]
    FpgaLatencyControlAltera = 6171,

    [NativeName("SpvCapabilityFPGALatencyControlINTEL")]
    FpgaLatencyControlIntel = 6171,

    [NativeName("SpvCapabilityFPGAArgumentInterfacesALTERA")]
    FpgaArgumentInterfacesAltera = 6174,

    [NativeName("SpvCapabilityFPGAArgumentInterfacesINTEL")]
    FpgaArgumentInterfacesIntel = 6174,

    [NativeName("SpvCapabilityGlobalVariableHostAccessINTEL")]
    GlobalVariableHostAccessIntel = 6187,

    [NativeName("SpvCapabilityGlobalVariableFPGADecorationsALTERA")]
    GlobalVariableFpgaDecorationsAltera = 6189,

    [NativeName("SpvCapabilityGlobalVariableFPGADecorationsINTEL")]
    GlobalVariableFpgaDecorationsIntel = 6189,

    [NativeName("SpvCapabilitySubgroupBufferPrefetchINTEL")]
    SubgroupBufferPrefetchIntel = 6220,

    [NativeName("SpvCapabilitySubgroup2DBlockIOINTEL")]
    Subgroup2DBlockIointel = 6228,

    [NativeName("SpvCapabilitySubgroup2DBlockTransformINTEL")]
    Subgroup2DBlockTransformIntel = 6229,

    [NativeName("SpvCapabilitySubgroup2DBlockTransposeINTEL")]
    Subgroup2DBlockTransposeIntel = 6230,

    [NativeName("SpvCapabilitySubgroupMatrixMultiplyAccumulateINTEL")]
    SubgroupMatrixMultiplyAccumulateIntel = 6236,

    [NativeName("SpvCapabilityTernaryBitwiseFunctionINTEL")]
    TernaryBitwiseFunctionIntel = 6241,

    [NativeName("SpvCapabilityUntypedVariableLengthArrayINTEL")]
    UntypedVariableLengthArrayIntel = 6243,

    [NativeName("SpvCapabilitySpecConditionalINTEL")]
    SpecConditionalIntel = 6245,

    [NativeName("SpvCapabilityFunctionVariantsINTEL")]
    FunctionVariantsIntel = 6246,

    [NativeName("SpvCapabilityGroupUniformArithmeticKHR")]
    GroupUniformArithmeticKhr = 6400,

    [NativeName("SpvCapabilityTensorFloat32RoundingINTEL")]
    TensorFloat32RoundingIntel = 6425,

    [NativeName("SpvCapabilityMaskedGatherScatterINTEL")]
    MaskedGatherScatterIntel = 6427,

    [NativeName("SpvCapabilityCacheControlsINTEL")]
    CacheControlsIntel = 6441,

    [NativeName("SpvCapabilityRegisterLimitsINTEL")]
    RegisterLimitsIntel = 6460,

    [NativeName("SpvCapabilityBindlessImagesINTEL")]
    BindlessImagesIntel = 6528,

    [NativeName("SpvCapabilityDotProductFloat16AccFloat32VALVE")]
    DotProductFloat16AccFloat32Valve = 6912,

    [NativeName("SpvCapabilityDotProductFloat16AccFloat16VALVE")]
    DotProductFloat16AccFloat16Valve = 6913,

    [NativeName("SpvCapabilityDotProductBFloat16AccVALVE")]
    DotProductBFloat16AccValve = 6914,

    [NativeName("SpvCapabilityDotProductFloat8AccFloat32VALVE")]
    DotProductFloat8AccFloat32Valve = 6915,

    [NativeName("SpvCapabilityMax")]
    Max = 2147483647,
}
