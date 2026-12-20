// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvCapability_")]
public enum Capability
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
    CoreBuiltinsARM = 4165,

    [NativeName("SpvCapabilityTileImageColorReadAccessEXT")]
    TileImageColorReadAccessEXT = 4166,

    [NativeName("SpvCapabilityTileImageDepthReadAccessEXT")]
    TileImageDepthReadAccessEXT = 4167,

    [NativeName("SpvCapabilityTileImageStencilReadAccessEXT")]
    TileImageStencilReadAccessEXT = 4168,

    [NativeName("SpvCapabilityTensorsARM")]
    TensorsARM = 4174,

    [NativeName("SpvCapabilityStorageTensorArrayDynamicIndexingARM")]
    StorageTensorArrayDynamicIndexingARM = 4175,

    [NativeName("SpvCapabilityStorageTensorArrayNonUniformIndexingARM")]
    StorageTensorArrayNonUniformIndexingARM = 4176,

    [NativeName("SpvCapabilityGraphARM")]
    GraphARM = 4191,

    [NativeName("SpvCapabilityCooperativeMatrixLayoutsARM")]
    CooperativeMatrixLayoutsARM = 4201,

    [NativeName("SpvCapabilityFloat8EXT")]
    Float8EXT = 4212,

    [NativeName("SpvCapabilityFloat8CooperativeMatrixEXT")]
    Float8CooperativeMatrixEXT = 4213,

    [NativeName("SpvCapabilityFloat6EXT")]
    Float6EXT = 4228,

    [NativeName("SpvCapabilityFloat4EXT")]
    Float4EXT = 4229,

    [NativeName("SpvCapabilityFloat8UnsignedE8M0EXT")]
    Float8UnsignedE8M0EXT = 4230,

    [NativeName("SpvCapabilityMXInt8EXT")]
    MXInt8EXT = 4231,

    [NativeName("SpvCapabilityBitcastExtractEXT")]
    BitcastExtractEXT = 4232,

    [NativeName("SpvCapabilityFragmentShadingRateKHR")]
    FragmentShadingRateKHR = 4422,

    [NativeName("SpvCapabilitySubgroupBallotKHR")]
    SubgroupBallotKHR = 4423,

    [NativeName("SpvCapabilityDrawParameters")]
    DrawParameters = 4427,

    [NativeName("SpvCapabilityWorkgroupMemoryExplicitLayoutKHR")]
    WorkgroupMemoryExplicitLayoutKHR = 4428,

    [NativeName("SpvCapabilityWorkgroupMemoryExplicitLayout8BitAccessKHR")]
    WorkgroupMemoryExplicitLayout8BitAccessKHR = 4429,

    [NativeName("SpvCapabilityWorkgroupMemoryExplicitLayout16BitAccessKHR")]
    WorkgroupMemoryExplicitLayout16BitAccessKHR = 4430,

    [NativeName("SpvCapabilitySubgroupVoteKHR")]
    SubgroupVoteKHR = 4431,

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
    RayQueryProvisionalKHR = 4471,

    [NativeName("SpvCapabilityRayQueryKHR")]
    RayQueryKHR = 4472,

    [NativeName("SpvCapabilityUntypedPointersKHR")]
    UntypedPointersKHR = 4473,

    [NativeName("SpvCapabilityRayTraversalPrimitiveCullingKHR")]
    RayTraversalPrimitiveCullingKHR = 4478,

    [NativeName("SpvCapabilityRayTracingKHR")]
    RayTracingKHR = 4479,

    [NativeName("SpvCapabilityTextureSampleWeightedQCOM")]
    TextureSampleWeightedQCOM = 4484,

    [NativeName("SpvCapabilityTextureBoxFilterQCOM")]
    TextureBoxFilterQCOM = 4485,

    [NativeName("SpvCapabilityTextureBlockMatchQCOM")]
    TextureBlockMatchQCOM = 4486,

    [NativeName("SpvCapabilityTileShadingQCOM")]
    TileShadingQCOM = 4495,

    [NativeName("SpvCapabilityCooperativeMatrixConversionQCOM")]
    CooperativeMatrixConversionQCOM = 4496,

    [NativeName("SpvCapabilityTextureBlockMatch2QCOM")]
    TextureBlockMatch2QCOM = 4498,

    [NativeName("SpvCapabilityBFloat16MulAddQCOM")]
    BFloat16MulAddQCOM = 4504,

    [NativeName("SpvCapabilitySubgroupSizeQCOM")]
    SubgroupSizeQCOM = 4506,

    [NativeName("SpvCapabilityMultipleWaitQueuesQCOM")]
    MultipleWaitQueuesQCOM = 4539,

    [NativeName("SpvCapabilityImageGatherLinearQCOM")]
    ImageGatherLinearQCOM = 4543,

    [NativeName("SpvCapabilityImageGatherExtendedModesQCOM")]
    ImageGatherExtendedModesQCOM = 4544,

    [NativeName("SpvCapabilityFloat16ImageAMD")]
    Float16ImageAMD = 5008,

    [NativeName("SpvCapabilityImageGatherBiasLodAMD")]
    ImageGatherBiasLodAMD = 5009,

    [NativeName("SpvCapabilityFragmentMaskAMD")]
    FragmentAMD = 5010,

    [NativeName("SpvCapabilityStencilExportEXT")]
    StencilExportEXT = 5013,

    [NativeName("SpvCapabilityImageReadWriteLodAMD")]
    ImageReadWriteLodAMD = 5015,

    [NativeName("SpvCapabilityInt64ImageEXT")]
    Int64ImageEXT = 5016,

    [NativeName("SpvCapabilityShaderClockKHR")]
    ShaderClockKHR = 5055,

    [NativeName("SpvCapabilityShaderEnqueueAMDX")]
    ShaderEnqueueAMDX = 5067,

    [NativeName("SpvCapabilityQuadControlKHR")]
    QuadControlKHR = 5087,

    [NativeName("SpvCapabilityInt4TypeINTEL")]
    Int4TypeINTEL = 5112,

    [NativeName("SpvCapabilityInt4CooperativeMatrixINTEL")]
    Int4CooperativeMatrixINTEL = 5114,

    [NativeName("SpvCapabilityBFloat16TypeKHR")]
    BFloat16TypeKHR = 5116,

    [NativeName("SpvCapabilityBFloat16DotProductKHR")]
    BFloat16DotProductKHR = 5117,

    [NativeName("SpvCapabilityBFloat16CooperativeMatrixKHR")]
    BFloat16CooperativeMatrixKHR = 5118,

    [NativeName("SpvCapabilityAbortKHR")]
    AbortKHR = 5120,

    [NativeName("SpvCapabilityDescriptorHeapEXT")]
    DescriptorHeapEXT = 5128,

    [NativeName("SpvCapabilityConstantDataKHR")]
    ConstantDataKHR = 5146,

    [NativeName("SpvCapabilityPoisonFreezeKHR")]
    PoisonFreezeKHR = 5156,

    [NativeName("SpvCapabilityWeakLinkageAMD")]
    WeakLinkageAMD = 5181,

    [NativeName("SpvCapabilityRayTracingMultiLevelAccelerationStructureAMDX")]
    RayTracingMultiLevelAccelerationStructureAMDX = 5191,

    [NativeName("SpvCapabilityRayQueryMultiLevelAccelerationStructureAMDX")]
    RayQueryMultiLevelAccelerationStructureAMDX = 5192,

    [NativeName("SpvCapabilitySampleMaskOverrideCoverageNV")]
    SampleMaskOverrideCoverageNV = 5249,

    [NativeName("SpvCapabilityGeometryShaderPassthroughNV")]
    GeometryShaderPassthroughNV = 5251,

    [NativeName("SpvCapabilityShaderViewportIndexLayerEXT")]
    ShaderViewportIndexLayerEXT = 5254,

    [NativeName("SpvCapabilityShaderViewportIndexLayerNV")]
    ShaderViewportIndexLayerNV = 5254,

    [NativeName("SpvCapabilityShaderViewportMaskNV")]
    ShaderViewportNV = 5255,

    [NativeName("SpvCapabilityShaderStereoViewNV")]
    ShaderStereoViewNV = 5259,

    [NativeName("SpvCapabilityPerViewAttributesNV")]
    PerViewAttributesNV = 5260,

    [NativeName("SpvCapabilityFragmentFullyCoveredEXT")]
    FragmentFullyCoveredEXT = 5265,

    [NativeName("SpvCapabilityMeshShadingNV")]
    MeshShadingNV = 5266,

    [NativeName("SpvCapabilityImageFootprintNV")]
    ImageFootprintNV = 5282,

    [NativeName("SpvCapabilityMeshShadingEXT")]
    MeshShadingEXT = 5283,

    [NativeName("SpvCapabilityFragmentBarycentricKHR")]
    FragmentBarycentricKHR = 5284,

    [NativeName("SpvCapabilityFragmentBarycentricNV")]
    FragmentBarycentricNV = 5284,

    [NativeName("SpvCapabilityComputeDerivativeGroupQuadsKHR")]
    ComputeDerivativeGroupQuadsKHR = 5288,

    [NativeName("SpvCapabilityComputeDerivativeGroupQuadsNV")]
    ComputeDerivativeGroupQuadsNV = 5288,

    [NativeName("SpvCapabilityFragmentDensityEXT")]
    FragmentDensityEXT = 5291,

    [NativeName("SpvCapabilityShadingRateNV")]
    ShadingRateNV = 5291,

    [NativeName("SpvCapabilityGroupNonUniformPartitionedEXT")]
    GroupNonUniformPartitionedEXT = 5297,

    [NativeName("SpvCapabilityGroupNonUniformPartitionedNV")]
    GroupNonUniformPartitionedNV = 5297,

    [NativeName("SpvCapabilityShaderNonUniform")]
    ShaderNonUniform = 5301,

    [NativeName("SpvCapabilityShaderNonUniformEXT")]
    ShaderNonUniformEXT = 5301,

    [NativeName("SpvCapabilityRuntimeDescriptorArray")]
    RuntimeDescriptorArray = 5302,

    [NativeName("SpvCapabilityRuntimeDescriptorArrayEXT")]
    RuntimeDescriptorArrayEXT = 5302,

    [NativeName("SpvCapabilityInputAttachmentArrayDynamicIndexing")]
    InputAttachmentArrayDynamicIndexing = 5303,

    [NativeName("SpvCapabilityInputAttachmentArrayDynamicIndexingEXT")]
    InputAttachmentArrayDynamicIndexingEXT = 5303,

    [NativeName("SpvCapabilityUniformTexelBufferArrayDynamicIndexing")]
    UniformTexelBufferArrayDynamicIndexing = 5304,

    [NativeName("SpvCapabilityUniformTexelBufferArrayDynamicIndexingEXT")]
    UniformTexelBufferArrayDynamicIndexingEXT = 5304,

    [NativeName("SpvCapabilityStorageTexelBufferArrayDynamicIndexing")]
    StorageTexelBufferArrayDynamicIndexing = 5305,

    [NativeName("SpvCapabilityStorageTexelBufferArrayDynamicIndexingEXT")]
    StorageTexelBufferArrayDynamicIndexingEXT = 5305,

    [NativeName("SpvCapabilityUniformBufferArrayNonUniformIndexing")]
    UniformBufferArrayNonUniformIndexing = 5306,

    [NativeName("SpvCapabilityUniformBufferArrayNonUniformIndexingEXT")]
    UniformBufferArrayNonUniformIndexingEXT = 5306,

    [NativeName("SpvCapabilitySampledImageArrayNonUniformIndexing")]
    SampledImageArrayNonUniformIndexing = 5307,

    [NativeName("SpvCapabilitySampledImageArrayNonUniformIndexingEXT")]
    SampledImageArrayNonUniformIndexingEXT = 5307,

    [NativeName("SpvCapabilityStorageBufferArrayNonUniformIndexing")]
    StorageBufferArrayNonUniformIndexing = 5308,

    [NativeName("SpvCapabilityStorageBufferArrayNonUniformIndexingEXT")]
    StorageBufferArrayNonUniformIndexingEXT = 5308,

    [NativeName("SpvCapabilityStorageImageArrayNonUniformIndexing")]
    StorageImageArrayNonUniformIndexing = 5309,

    [NativeName("SpvCapabilityStorageImageArrayNonUniformIndexingEXT")]
    StorageImageArrayNonUniformIndexingEXT = 5309,

    [NativeName("SpvCapabilityInputAttachmentArrayNonUniformIndexing")]
    InputAttachmentArrayNonUniformIndexing = 5310,

    [NativeName("SpvCapabilityInputAttachmentArrayNonUniformIndexingEXT")]
    InputAttachmentArrayNonUniformIndexingEXT = 5310,

    [NativeName("SpvCapabilityUniformTexelBufferArrayNonUniformIndexing")]
    UniformTexelBufferArrayNonUniformIndexing = 5311,

    [NativeName("SpvCapabilityUniformTexelBufferArrayNonUniformIndexingEXT")]
    UniformTexelBufferArrayNonUniformIndexingEXT = 5311,

    [NativeName("SpvCapabilityStorageTexelBufferArrayNonUniformIndexing")]
    StorageTexelBufferArrayNonUniformIndexing = 5312,

    [NativeName("SpvCapabilityStorageTexelBufferArrayNonUniformIndexingEXT")]
    StorageTexelBufferArrayNonUniformIndexingEXT = 5312,

    [NativeName("SpvCapabilityRayTracingPositionFetchKHR")]
    RayTracingPositionFetchKHR = 5336,

    [NativeName("SpvCapabilityRayTracingNV")]
    RayTracingNV = 5340,

    [NativeName("SpvCapabilityRayTracingMotionBlurNV")]
    RayTracingMotionBlurNV = 5341,

    [NativeName("SpvCapabilityVulkanMemoryModel")]
    VulkanMemoryModel = 5345,

    [NativeName("SpvCapabilityVulkanMemoryModelKHR")]
    VulkanMemoryModelKHR = 5345,

    [NativeName("SpvCapabilityVulkanMemoryModelDeviceScope")]
    VulkanMemoryModelDeviceScope = 5346,

    [NativeName("SpvCapabilityVulkanMemoryModelDeviceScopeKHR")]
    VulkanMemoryModelDeviceScopeKHR = 5346,

    [NativeName("SpvCapabilityPhysicalStorageBufferAddresses")]
    PhysicalStorageBufferAddresses = 5347,

    [NativeName("SpvCapabilityPhysicalStorageBufferAddressesEXT")]
    PhysicalStorageBufferAddressesEXT = 5347,

    [NativeName("SpvCapabilityComputeDerivativeGroupLinearKHR")]
    ComputeDerivativeGroupLinearKHR = 5350,

    [NativeName("SpvCapabilityComputeDerivativeGroupLinearNV")]
    ComputeDerivativeGroupLinearNV = 5350,

    [NativeName("SpvCapabilityRayTracingProvisionalKHR")]
    RayTracingProvisionalKHR = 5353,

    [NativeName("SpvCapabilityCooperativeMatrixNV")]
    CooperativeMatrixNV = 5357,

    [NativeName("SpvCapabilityFragmentShaderSampleInterlockEXT")]
    FragmentShaderSampleInterlockEXT = 5363,

    [NativeName("SpvCapabilityFragmentShaderShadingRateInterlockEXT")]
    FragmentShaderShadingRateInterlockEXT = 5372,

    [NativeName("SpvCapabilityShaderSMBuiltinsNV")]
    ShaderSMBuiltinsNV = 5373,

    [NativeName("SpvCapabilityFragmentShaderPixelInterlockEXT")]
    FragmentShaderPixelInterlockEXT = 5378,

    [NativeName("SpvCapabilityDemoteToHelperInvocation")]
    DemoteToHelperInvocation = 5379,

    [NativeName("SpvCapabilityDemoteToHelperInvocationEXT")]
    DemoteToHelperInvocationEXT = 5379,

    [NativeName("SpvCapabilityDisplacementMicromapNV")]
    DisplacementMicromapNV = 5380,

    [NativeName("SpvCapabilityRayTracingOpacityMicromapEXT")]
    RayTracingOpacityMicromapEXT = 5381,

    [NativeName("SpvCapabilityRayTracingOpacityMicromapKHR")]
    RayTracingOpacityMicromapKHR = 5381,

    [NativeName("SpvCapabilityShaderInvocationReorderNV")]
    ShaderInvocationReorderNV = 5383,

    [NativeName("SpvCapabilityShaderInvocationReorderEXT")]
    ShaderInvocationReorderEXT = 5388,

    [NativeName("SpvCapabilityBindlessTextureNV")]
    BindlessTextureNV = 5390,

    [NativeName("SpvCapabilityRayQueryPositionFetchKHR")]
    RayQueryPositionFetchKHR = 5391,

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
    LongVectorEXT = 5425,

    [NativeName("SpvCapabilityShader64BitIndexingEXT")]
    Shader64BitIndexingEXT = 5426,

    [NativeName("SpvCapabilityCooperativeMatrixConversionsEXT")]
    CooperativeMatrixConversionsEXT = 5429,

    [NativeName("SpvCapabilityCooperativeMatrixReductionsEXT")]
    CooperativeMatrixReductionsEXT = 5430,

    [NativeName("SpvCapabilityCooperativeMatrixReductionsNV")]
    CooperativeMatrixReductionsNV = 5430,

    [NativeName("SpvCapabilityCooperativeMatrixConversionsNV")]
    CooperativeMatrixConversionsNV = 5431,

    [NativeName("SpvCapabilityCooperativeMatrixPerElementOperationsEXT")]
    CooperativeMatrixPerElementOperationsEXT = 5432,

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

    [NativeName("SpvCapabilityCooperativeMatrixGetCoordinateEXT")]
    CooperativeMatrixGetCoordinateEXT = 5438,

    [NativeName("SpvCapabilityTensorAddressingNV")]
    TensorAddressingNV = 5439,

    [NativeName("SpvCapabilityCooperativeMatrixDecodeVectorNV")]
    CooperativeMatrixDecodeVectorNV = 5447,

    [NativeName("SpvCapabilitySubgroupShuffleINTEL")]
    SubgroupShuffleINTEL = 5568,

    [NativeName("SpvCapabilitySubgroupBufferBlockIOINTEL")]
    SubgroupBufferBlockIOINTEL = 5569,

    [NativeName("SpvCapabilitySubgroupImageBlockIOINTEL")]
    SubgroupImageBlockIOINTEL = 5570,

    [NativeName("SpvCapabilitySubgroupImageMediaBlockIOINTEL")]
    SubgroupImageMediaBlockIOINTEL = 5579,

    [NativeName("SpvCapabilityRoundToInfinityINTEL")]
    RoundToInfinityINTEL = 5582,

    [NativeName("SpvCapabilityFloatingPointModeINTEL")]
    FloatingPointModeINTEL = 5583,

    [NativeName("SpvCapabilityIntegerFunctions2INTEL")]
    IntegerFunctions2INTEL = 5584,

    [NativeName("SpvCapabilityFunctionPointersINTEL")]
    FunctionPointersINTEL = 5603,

    [NativeName("SpvCapabilityIndirectReferencesINTEL")]
    IndirectReferencesINTEL = 5604,

    [NativeName("SpvCapabilityAsmINTEL")]
    AsmINTEL = 5606,

    [NativeName("SpvCapabilityAtomicFloat32MinMaxEXT")]
    AtomicFloat32MinMaxEXT = 5612,

    [NativeName("SpvCapabilityAtomicFloat64MinMaxEXT")]
    AtomicFloat64MinMaxEXT = 5613,

    [NativeName("SpvCapabilityAtomicFloat16MinMaxEXT")]
    AtomicFloat16MinMaxEXT = 5616,

    [NativeName("SpvCapabilityVectorComputeINTEL")]
    VectorComputeINTEL = 5617,

    [NativeName("SpvCapabilityVectorAnyINTEL")]
    VectorAnyINTEL = 5619,

    [NativeName("SpvCapabilityExpectAssumeKHR")]
    ExpectAssumeKHR = 5629,

    [NativeName("SpvCapabilitySubgroupAvcMotionEstimationINTEL")]
    SubgroupAvcMotionEstimationINTEL = 5696,

    [NativeName("SpvCapabilitySubgroupAvcMotionEstimationIntraINTEL")]
    SubgroupAvcMotionEstimationIntraINTEL = 5697,

    [NativeName("SpvCapabilitySubgroupAvcMotionEstimationChromaINTEL")]
    SubgroupAvcMotionEstimationChromaINTEL = 5698,

    [NativeName("SpvCapabilityVariableLengthArrayINTEL")]
    VariableLengthArrayINTEL = 5817,

    [NativeName("SpvCapabilityFunctionFloatControlINTEL")]
    FunctionFloatControlINTEL = 5821,

    [NativeName("SpvCapabilityFPGAMemoryAttributesALTERA")]
    FpgaMemoryAttributesALTERA = 5824,

    [NativeName("SpvCapabilityFPGAMemoryAttributesINTEL")]
    FpgaMemoryAttributesINTEL = 5824,

    [NativeName("SpvCapabilityFPFastMathModeINTEL")]
    FPFastMathModeINTEL = 5837,

    [NativeName("SpvCapabilityArbitraryPrecisionIntegersALTERA")]
    ArbitraryPrecisionIntegersALTERA = 5844,

    [NativeName("SpvCapabilityArbitraryPrecisionIntegersINTEL")]
    ArbitraryPrecisionIntegersINTEL = 5844,

    [NativeName("SpvCapabilityArbitraryPrecisionFloatingPointALTERA")]
    ArbitraryPrecisionFloatingPointALTERA = 5845,

    [NativeName("SpvCapabilityArbitraryPrecisionFloatingPointINTEL")]
    ArbitraryPrecisionFloatingPointINTEL = 5845,

    [NativeName("SpvCapabilityUnstructuredLoopControlsINTEL")]
    UnstructuredLoopControlsINTEL = 5886,

    [NativeName("SpvCapabilityFPGALoopControlsALTERA")]
    FpgaLoopControlsALTERA = 5888,

    [NativeName("SpvCapabilityFPGALoopControlsINTEL")]
    FpgaLoopControlsINTEL = 5888,

    [NativeName("SpvCapabilityKernelAttributesINTEL")]
    KernelAttributesINTEL = 5892,

    [NativeName("SpvCapabilityFPGAKernelAttributesINTEL")]
    FpgaKernelAttributesINTEL = 5897,

    [NativeName("SpvCapabilityFPGAMemoryAccessesALTERA")]
    FpgaMemoryAccessesALTERA = 5898,

    [NativeName("SpvCapabilityFPGAMemoryAccessesINTEL")]
    FpgaMemoryAccessesINTEL = 5898,

    [NativeName("SpvCapabilityFPGAClusterAttributesALTERA")]
    FpgaClusterAttributesALTERA = 5904,

    [NativeName("SpvCapabilityFPGAClusterAttributesINTEL")]
    FpgaClusterAttributesINTEL = 5904,

    [NativeName("SpvCapabilityLoopFuseALTERA")]
    LoopFuseALTERA = 5906,

    [NativeName("SpvCapabilityLoopFuseINTEL")]
    LoopFuseINTEL = 5906,

    [NativeName("SpvCapabilityFPGADSPControlALTERA")]
    FpgadspControlALTERA = 5908,

    [NativeName("SpvCapabilityFPGADSPControlINTEL")]
    FpgadspControlINTEL = 5908,

    [NativeName("SpvCapabilityMemoryAccessAliasingINTEL")]
    MemoryAccessAliasingINTEL = 5910,

    [NativeName("SpvCapabilityFPGAInvocationPipeliningAttributesALTERA")]
    FpgaInvocationPipeliningAttributesALTERA = 5916,

    [NativeName("SpvCapabilityFPGAInvocationPipeliningAttributesINTEL")]
    FpgaInvocationPipeliningAttributesINTEL = 5916,

    [NativeName("SpvCapabilityFPGABufferLocationALTERA")]
    FpgaBufferLocationALTERA = 5920,

    [NativeName("SpvCapabilityFPGABufferLocationINTEL")]
    FpgaBufferLocationINTEL = 5920,

    [NativeName("SpvCapabilityArbitraryPrecisionFixedPointALTERA")]
    ArbitraryPrecisionFixedPointALTERA = 5922,

    [NativeName("SpvCapabilityArbitraryPrecisionFixedPointINTEL")]
    ArbitraryPrecisionFixedPointINTEL = 5922,

    [NativeName("SpvCapabilityUSMStorageClassesALTERA")]
    UsmStorageClassesALTERA = 5935,

    [NativeName("SpvCapabilityUSMStorageClassesINTEL")]
    UsmStorageClassesINTEL = 5935,

    [NativeName("SpvCapabilityRuntimeAlignedAttributeALTERA")]
    RuntimeAlignedAttributeALTERA = 5939,

    [NativeName("SpvCapabilityRuntimeAlignedAttributeINTEL")]
    RuntimeAlignedAttributeINTEL = 5939,

    [NativeName("SpvCapabilityIOPipesALTERA")]
    IOPipesALTERA = 5943,

    [NativeName("SpvCapabilityIOPipesINTEL")]
    IOPipesINTEL = 5943,

    [NativeName("SpvCapabilityBlockingPipesALTERA")]
    BlockingPipesALTERA = 5945,

    [NativeName("SpvCapabilityBlockingPipesINTEL")]
    BlockingPipesINTEL = 5945,

    [NativeName("SpvCapabilityFPGARegALTERA")]
    FpgaRegALTERA = 5948,

    [NativeName("SpvCapabilityFPGARegINTEL")]
    FpgaRegINTEL = 5948,

    [NativeName("SpvCapabilityDotProductInputAll")]
    DotProductInputAll = 6016,

    [NativeName("SpvCapabilityDotProductInputAllKHR")]
    DotProductInputAllKHR = 6016,

    [NativeName("SpvCapabilityDotProductInput4x8Bit")]
    DotProductInput4x8Bit = 6017,

    [NativeName("SpvCapabilityDotProductInput4x8BitKHR")]
    DotProductInput4x8BitKHR = 6017,

    [NativeName("SpvCapabilityDotProductInput4x8BitPacked")]
    DotProductInput4x8BitPacked = 6018,

    [NativeName("SpvCapabilityDotProductInput4x8BitPackedKHR")]
    DotProductInput4x8BitPackedKHR = 6018,

    [NativeName("SpvCapabilityDotProduct")]
    DotProduct = 6019,

    [NativeName("SpvCapabilityDotProductKHR")]
    DotProductKHR = 6019,

    [NativeName("SpvCapabilityRayCullMaskKHR")]
    RayCullKHR = 6020,

    [NativeName("SpvCapabilityCooperativeMatrixKHR")]
    CooperativeMatrixKHR = 6022,

    [NativeName("SpvCapabilityReplicatedCompositesEXT")]
    ReplicatedCompositesEXT = 6024,

    [NativeName("SpvCapabilityBitInstructions")]
    BitInstructions = 6025,

    [NativeName("SpvCapabilityGroupNonUniformRotateKHR")]
    GroupNonUniformRotateKHR = 6026,

    [NativeName("SpvCapabilityFloatControls2")]
    FloatControls2 = 6029,

    [NativeName("SpvCapabilityFMAKHR")]
    FmaKHR = 6030,

    [NativeName("SpvCapabilityRayTracingOpacityMicromapExecutionModeKHR")]
    RayTracingOpacityMicromapExecutionModeKHR = 6032,

    [NativeName("SpvCapabilityAtomicFloat32AddEXT")]
    AtomicFloat32AddEXT = 6033,

    [NativeName("SpvCapabilityAtomicFloat64AddEXT")]
    AtomicFloat64AddEXT = 6034,

    [NativeName("SpvCapabilityLongCompositesINTEL")]
    LongCompositesINTEL = 6089,

    [NativeName("SpvCapabilityOptNoneEXT")]
    OptNoneEXT = 6094,

    [NativeName("SpvCapabilityOptNoneINTEL")]
    OptNoneINTEL = 6094,

    [NativeName("SpvCapabilityAtomicFloat16AddEXT")]
    AtomicFloat16AddEXT = 6095,

    [NativeName("SpvCapabilityDebugInfoModuleINTEL")]
    DebugInfoModuleINTEL = 6114,

    [NativeName("SpvCapabilityBFloat16ConversionINTEL")]
    BFloat16ConversionINTEL = 6115,

    [NativeName("SpvCapabilitySplitBarrierEXT")]
    SplitBarrierEXT = 6141,

    [NativeName("SpvCapabilitySplitBarrierINTEL")]
    SplitBarrierINTEL = 6141,

    [NativeName("SpvCapabilityArithmeticFenceEXT")]
    ArithmeticFenceEXT = 6144,

    [NativeName("SpvCapabilityFPGAClusterAttributesV2ALTERA")]
    FpgaClusterAttributesV2ALTERA = 6150,

    [NativeName("SpvCapabilityFPGAClusterAttributesV2INTEL")]
    FpgaClusterAttributesV2INTEL = 6150,

    [NativeName("SpvCapabilityFPGAKernelAttributesv2INTEL")]
    FpgaKernelAttributesv2INTEL = 6161,

    [NativeName("SpvCapabilityTaskSequenceALTERA")]
    TaskSequenceALTERA = 6162,

    [NativeName("SpvCapabilityTaskSequenceINTEL")]
    TaskSequenceINTEL = 6162,

    [NativeName("SpvCapabilityFPMaxErrorINTEL")]
    FPMaxErrorINTEL = 6169,

    [NativeName("SpvCapabilityFPGALatencyControlALTERA")]
    FpgaLatencyControlALTERA = 6171,

    [NativeName("SpvCapabilityFPGALatencyControlINTEL")]
    FpgaLatencyControlINTEL = 6171,

    [NativeName("SpvCapabilityFPGAArgumentInterfacesALTERA")]
    FpgaArgumentInterfacesALTERA = 6174,

    [NativeName("SpvCapabilityFPGAArgumentInterfacesINTEL")]
    FpgaArgumentInterfacesINTEL = 6174,

    [NativeName("SpvCapabilityDeviceBarrierINTEL")]
    DeviceBarrierINTEL = 6185,

    [NativeName("SpvCapabilityGlobalVariableHostAccessINTEL")]
    GlobalVariableHostAccessINTEL = 6187,

    [NativeName("SpvCapabilityGlobalVariableFPGADecorationsALTERA")]
    GlobalVariableFpgaDecorationsALTERA = 6189,

    [NativeName("SpvCapabilityGlobalVariableFPGADecorationsINTEL")]
    GlobalVariableFpgaDecorationsINTEL = 6189,

    [NativeName("SpvCapabilitySubgroupBitcastShuffleINTEL")]
    SubgroupBitcastShuffleINTEL = 6207,

    [NativeName("SpvCapabilityFloatConversionsFToFINTEL")]
    FloatConversionsFToFINTEL = 6215,

    [NativeName("SpvCapabilityFloatConversionsFToSINTEL")]
    FloatConversionsFToSINTEL = 6216,

    [NativeName("SpvCapabilitySubgroupBufferPrefetchINTEL")]
    SubgroupBufferPrefetchINTEL = 6220,

    [NativeName("SpvCapabilityBFloat16ArithmeticEXT")]
    BFloat16ArithmeticEXT = 6226,

    [NativeName("SpvCapabilitySubgroup2DBlockIOINTEL")]
    Subgroup2DBlockIOINTEL = 6228,

    [NativeName("SpvCapabilitySubgroup2DBlockTransformINTEL")]
    Subgroup2DBlockTransformINTEL = 6229,

    [NativeName("SpvCapabilitySubgroup2DBlockTransposeINTEL")]
    Subgroup2DBlockTransposeINTEL = 6230,

    [NativeName("SpvCapabilitySubgroupMatrixMultiplyAccumulateINTEL")]
    SubgroupMatrixMultiplyAccumulateINTEL = 6236,

    [NativeName("SpvCapabilityTernaryBitwiseFunctionINTEL")]
    TernaryBitwiseFunctionINTEL = 6241,

    [NativeName("SpvCapabilityUntypedVariableLengthArrayINTEL")]
    UntypedVariableLengthArrayINTEL = 6243,

    [NativeName("SpvCapabilitySpecConditionalINTEL")]
    SpecConditionalINTEL = 6245,

    [NativeName("SpvCapabilityFunctionVariantsINTEL")]
    FunctionVariantsINTEL = 6246,

    [NativeName("SpvCapabilityAtomicBFloat16AddINTEL")]
    AtomicBFloat16AddINTEL = 6255,

    [NativeName("SpvCapabilityAtomicBFloat16MinMaxINTEL")]
    AtomicBFloat16MinMaxINTEL = 6256,

    [NativeName("SpvCapabilityPredicatedIOINTEL")]
    PredicatedIOINTEL = 6257,

    [NativeName("SpvCapabilityAtomicInt16CompareExchangeINTEL")]
    AtomicInt16CompareExchangeINTEL = 6260,

    [NativeName("SpvCapabilityInt16AtomicsINTEL")]
    Int16AtomicsINTEL = 6261,

    [NativeName("SpvCapabilityAtomicBFloat16LoadStoreINTEL")]
    AtomicBFloat16LoadStoreINTEL = 6262,

    [NativeName("SpvCapabilityRoundedDivideSqrtINTEL")]
    RoundedDivideSqrtINTEL = 6265,

    [NativeName("SpvCapabilityPauseINTEL")]
    PauseINTEL = 6266,

    [NativeName("SpvCapabilityGroupUniformArithmeticKHR")]
    GroupUniformArithmeticKHR = 6400,

    [NativeName("SpvCapabilityTensorFloat32RoundingINTEL")]
    TensorFloat32RoundingINTEL = 6425,

    [NativeName("SpvCapabilityMaskedGatherScatterINTEL")]
    MaskedGatherScatterINTEL = 6427,

    [NativeName("SpvCapabilityCacheControlsINTEL")]
    CacheControlsINTEL = 6441,

    [NativeName("SpvCapabilityRegisterLimitsINTEL")]
    RegisterLimitsINTEL = 6460,

    [NativeName("SpvCapabilityBindlessImagesINTEL")]
    BindlessImagesINTEL = 6528,

    [NativeName("SpvCapabilityDotProductFloat16AccFloat32VALVE")]
    DotProductFloat16AccFloat32VALVE = 6912,

    [NativeName("SpvCapabilityDotProductFloat16AccFloat16VALVE")]
    DotProductFloat16AccFloat16VALVE = 6913,

    [NativeName("SpvCapabilityDotProductBFloat16AccVALVE")]
    DotProductBFloat16AccVALVE = 6914,

    [NativeName("SpvCapabilityDotProductFloat8AccFloat32VALVE")]
    DotProductFloat8AccFloat32VALVE = 6915,

    [NativeName("SpvCapabilityIntrinsicSAMSUNG")]
    IntrinsicSamsung = 7041,
}
