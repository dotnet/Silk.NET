// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvDecoration_")]
public enum Decoration
{
    [NativeName("SpvDecorationRelaxedPrecision")]
    RelaxedPrecision = 0,

    [NativeName("SpvDecorationSpecId")]
    SpecId = 1,

    [NativeName("SpvDecorationBlock")]
    Block = 2,

    [NativeName("SpvDecorationBufferBlock")]
    BufferBlock = 3,

    [NativeName("SpvDecorationRowMajor")]
    RowMajor = 4,

    [NativeName("SpvDecorationColMajor")]
    ColMajor = 5,

    [NativeName("SpvDecorationArrayStride")]
    ArrayStride = 6,

    [NativeName("SpvDecorationMatrixStride")]
    MatrixStride = 7,

    [NativeName("SpvDecorationGLSLShared")]
    GlslShared = 8,

    [NativeName("SpvDecorationGLSLPacked")]
    GlslPacked = 9,

    [NativeName("SpvDecorationCPacked")]
    CPacked = 10,

    [NativeName("SpvDecorationBuiltIn")]
    BuiltIn = 11,

    [NativeName("SpvDecorationNoPerspective")]
    NoPerspective = 13,

    [NativeName("SpvDecorationFlat")]
    Flat = 14,

    [NativeName("SpvDecorationPatch")]
    Patch = 15,

    [NativeName("SpvDecorationCentroid")]
    Centroid = 16,

    [NativeName("SpvDecorationSample")]
    Sample = 17,

    [NativeName("SpvDecorationInvariant")]
    Invariant = 18,

    [NativeName("SpvDecorationRestrict")]
    Restrict = 19,

    [NativeName("SpvDecorationAliased")]
    Aliased = 20,

    [NativeName("SpvDecorationVolatile")]
    Volatile = 21,

    [NativeName("SpvDecorationConstant")]
    Constant = 22,

    [NativeName("SpvDecorationCoherent")]
    Coherent = 23,

    [NativeName("SpvDecorationNonWritable")]
    NonWritable = 24,

    [NativeName("SpvDecorationNonReadable")]
    NonReadable = 25,

    [NativeName("SpvDecorationUniform")]
    Uniform = 26,

    [NativeName("SpvDecorationUniformId")]
    UniformId = 27,

    [NativeName("SpvDecorationSaturatedConversion")]
    SaturatedConversion = 28,

    [NativeName("SpvDecorationStream")]
    Stream = 29,

    [NativeName("SpvDecorationLocation")]
    Location = 30,

    [NativeName("SpvDecorationComponent")]
    Component = 31,

    [NativeName("SpvDecorationIndex")]
    Index = 32,

    [NativeName("SpvDecorationBinding")]
    Binding = 33,

    [NativeName("SpvDecorationDescriptorSet")]
    DescriptorSet = 34,

    [NativeName("SpvDecorationOffset")]
    Offset = 35,

    [NativeName("SpvDecorationXfbBuffer")]
    XfbBuffer = 36,

    [NativeName("SpvDecorationXfbStride")]
    XfbStride = 37,

    [NativeName("SpvDecorationFuncParamAttr")]
    FuncParamAttr = 38,

    [NativeName("SpvDecorationFPRoundingMode")]
    FPRoundingMode = 39,

    [NativeName("SpvDecorationFPFastMathMode")]
    FPFastMathMode = 40,

    [NativeName("SpvDecorationLinkageAttributes")]
    LinkageAttributes = 41,

    [NativeName("SpvDecorationNoContraction")]
    NoContraction = 42,

    [NativeName("SpvDecorationInputAttachmentIndex")]
    InputAttachmentIndex = 43,

    [NativeName("SpvDecorationAlignment")]
    Alignment = 44,

    [NativeName("SpvDecorationMaxByteOffset")]
    MaxByteOffset = 45,

    [NativeName("SpvDecorationAlignmentId")]
    AlignmentId = 46,

    [NativeName("SpvDecorationMaxByteOffsetId")]
    MaxByteOffsetId = 47,

    [NativeName("SpvDecorationSaturatedToLargestFloat8NormalConversionEXT")]
    SaturatedToLargestFloat8NormalConversionEXT = 4216,

    [NativeName("SpvDecorationNoSignedWrap")]
    NoSignedWrap = 4469,

    [NativeName("SpvDecorationNoUnsignedWrap")]
    NoUnsignedWrap = 4470,

    [NativeName("SpvDecorationWeightTextureQCOM")]
    WeightTextureQCOM = 4487,

    [NativeName("SpvDecorationBlockMatchTextureQCOM")]
    BlockMatchTextureQCOM = 4488,

    [NativeName("SpvDecorationBlockMatchSamplerQCOM")]
    BlockMatchSamplerQCOM = 4499,

    [NativeName("SpvDecorationExplicitInterpAMD")]
    ExplicitInterpAMD = 4999,

    [NativeName("SpvDecorationNodeSharesPayloadLimitsWithAMDX")]
    NodeSharesPayloadLimitsWithAMDX = 5019,

    [NativeName("SpvDecorationNodeMaxPayloadsAMDX")]
    NodeMaxPayloadsAMDX = 5020,

    [NativeName("SpvDecorationTrackFinishWritingAMDX")]
    TrackFinishWritingAMDX = 5078,

    [NativeName("SpvDecorationPayloadNodeNameAMDX")]
    PayloadNodeNameAMDX = 5091,

    [NativeName("SpvDecorationPayloadNodeBaseIndexAMDX")]
    PayloadNodeBaseIndexAMDX = 5098,

    [NativeName("SpvDecorationPayloadNodeSparseArrayAMDX")]
    PayloadNodeSparseArrayAMDX = 5099,

    [NativeName("SpvDecorationPayloadNodeArraySizeAMDX")]
    PayloadNodeArraySizeAMDX = 5100,

    [NativeName("SpvDecorationPayloadDispatchIndirectAMDX")]
    PayloadDispatchIndirectAMDX = 5105,

    [NativeName("SpvDecorationArrayStrideIdEXT")]
    ArrayStrideIdEXT = 5124,

    [NativeName("SpvDecorationOffsetIdEXT")]
    OffsetIdEXT = 5125,

    [NativeName("SpvDecorationUTFEncodedKHR")]
    UtfEncodedKHR = 5145,

    [NativeName("SpvDecorationOverrideCoverageNV")]
    OverrideCoverageNV = 5248,

    [NativeName("SpvDecorationPassthroughNV")]
    PassthroughNV = 5250,

    [NativeName("SpvDecorationViewportRelativeNV")]
    ViewportRelativeNV = 5252,

    [NativeName("SpvDecorationSecondaryViewportRelativeNV")]
    SecondaryViewportRelativeNV = 5256,

    [NativeName("SpvDecorationPerPrimitiveEXT")]
    PerPrimitiveEXT = 5271,

    [NativeName("SpvDecorationPerPrimitiveNV")]
    PerPrimitiveNV = 5271,

    [NativeName("SpvDecorationPerViewNV")]
    PerViewNV = 5272,

    [NativeName("SpvDecorationPerTaskNV")]
    PerTaskNV = 5273,

    [NativeName("SpvDecorationPerVertexKHR")]
    PerVertexKHR = 5285,

    [NativeName("SpvDecorationPerVertexNV")]
    PerVertexNV = 5285,

    [NativeName("SpvDecorationNonUniform")]
    NonUniform = 5300,

    [NativeName("SpvDecorationNonUniformEXT")]
    NonUniformEXT = 5300,

    [NativeName("SpvDecorationRestrictPointer")]
    RestrictPointer = 5355,

    [NativeName("SpvDecorationRestrictPointerEXT")]
    RestrictPointerEXT = 5355,

    [NativeName("SpvDecorationAliasedPointer")]
    AliasedPointer = 5356,

    [NativeName("SpvDecorationAliasedPointerEXT")]
    AliasedPointerEXT = 5356,

    [NativeName("SpvDecorationMemberOffsetNV")]
    MemberOffsetNV = 5358,

    [NativeName("SpvDecorationHitObjectShaderRecordBufferNV")]
    HitObjectShaderRecordBufferNV = 5386,

    [NativeName("SpvDecorationHitObjectShaderRecordBufferEXT")]
    HitObjectShaderRecordBufferEXT = 5389,

    [NativeName("SpvDecorationBankNV")]
    BankNV = 5397,

    [NativeName("SpvDecorationBindlessSamplerNV")]
    BindlessSamplerNV = 5398,

    [NativeName("SpvDecorationBindlessImageNV")]
    BindlessImageNV = 5399,

    [NativeName("SpvDecorationBoundSamplerNV")]
    BoundSamplerNV = 5400,

    [NativeName("SpvDecorationBoundImageNV")]
    BoundImageNV = 5401,

    [NativeName("SpvDecorationCooperativeMatrixTransposeEXT")]
    CooperativeMatrixTransposeEXT = 5440,

    [NativeName("SpvDecorationSIMTCallINTEL")]
    SimtCallINTEL = 5599,

    [NativeName("SpvDecorationReferencedIndirectlyINTEL")]
    ReferencedIndirectlyINTEL = 5602,

    [NativeName("SpvDecorationClobberINTEL")]
    ClobberINTEL = 5607,

    [NativeName("SpvDecorationSideEffectsINTEL")]
    SideEffectsINTEL = 5608,

    [NativeName("SpvDecorationVectorComputeVariableINTEL")]
    VectorComputeVariableINTEL = 5624,

    [NativeName("SpvDecorationFuncParamIOKindINTEL")]
    FuncParamIOKindINTEL = 5625,

    [NativeName("SpvDecorationVectorComputeFunctionINTEL")]
    VectorComputeFunctionINTEL = 5626,

    [NativeName("SpvDecorationStackCallINTEL")]
    StackCallINTEL = 5627,

    [NativeName("SpvDecorationGlobalVariableOffsetINTEL")]
    GlobalVariableOffsetINTEL = 5628,

    [NativeName("SpvDecorationCounterBuffer")]
    CounterBuffer = 5634,

    [NativeName("SpvDecorationHlslCounterBufferGOOGLE")]
    HlslCounterBufferGOOGLE = 5634,

    [NativeName("SpvDecorationHlslSemanticGOOGLE")]
    HlslSemanticGOOGLE = 5635,

    [NativeName("SpvDecorationUserSemantic")]
    UserSemantic = 5635,

    [NativeName("SpvDecorationUserTypeGOOGLE")]
    UserTypeGOOGLE = 5636,

    [NativeName("SpvDecorationFunctionRoundingModeINTEL")]
    FunctionRoundingModeINTEL = 5822,

    [NativeName("SpvDecorationFunctionDenormModeINTEL")]
    FunctionDenormModeINTEL = 5823,

    [NativeName("SpvDecorationRegisterALTERA")]
    RegisterALTERA = 5825,

    [NativeName("SpvDecorationRegisterINTEL")]
    RegisterINTEL = 5825,

    [NativeName("SpvDecorationMemoryALTERA")]
    MemoryALTERA = 5826,

    [NativeName("SpvDecorationMemoryINTEL")]
    MemoryINTEL = 5826,

    [NativeName("SpvDecorationNumbanksALTERA")]
    NumbanksALTERA = 5827,

    [NativeName("SpvDecorationNumbanksINTEL")]
    NumbanksINTEL = 5827,

    [NativeName("SpvDecorationBankwidthALTERA")]
    BankwidthALTERA = 5828,

    [NativeName("SpvDecorationBankwidthINTEL")]
    BankwidthINTEL = 5828,

    [NativeName("SpvDecorationMaxPrivateCopiesALTERA")]
    MaxPrivateCopiesALTERA = 5829,

    [NativeName("SpvDecorationMaxPrivateCopiesINTEL")]
    MaxPrivateCopiesINTEL = 5829,

    [NativeName("SpvDecorationSinglepumpALTERA")]
    SinglepumpALTERA = 5830,

    [NativeName("SpvDecorationSinglepumpINTEL")]
    SinglepumpINTEL = 5830,

    [NativeName("SpvDecorationDoublepumpALTERA")]
    DoublepumpALTERA = 5831,

    [NativeName("SpvDecorationDoublepumpINTEL")]
    DoublepumpINTEL = 5831,

    [NativeName("SpvDecorationMaxReplicatesALTERA")]
    MaxReplicatesALTERA = 5832,

    [NativeName("SpvDecorationMaxReplicatesINTEL")]
    MaxReplicatesINTEL = 5832,

    [NativeName("SpvDecorationSimpleDualPortALTERA")]
    SimpleDualPortALTERA = 5833,

    [NativeName("SpvDecorationSimpleDualPortINTEL")]
    SimpleDualPortINTEL = 5833,

    [NativeName("SpvDecorationMergeALTERA")]
    MergeALTERA = 5834,

    [NativeName("SpvDecorationMergeINTEL")]
    MergeINTEL = 5834,

    [NativeName("SpvDecorationBankBitsALTERA")]
    BankBitsALTERA = 5835,

    [NativeName("SpvDecorationBankBitsINTEL")]
    BankBitsINTEL = 5835,

    [NativeName("SpvDecorationForcePow2DepthALTERA")]
    ForcePow2DepthALTERA = 5836,

    [NativeName("SpvDecorationForcePow2DepthINTEL")]
    ForcePow2DepthINTEL = 5836,

    [NativeName("SpvDecorationStridesizeALTERA")]
    StridesizeALTERA = 5883,

    [NativeName("SpvDecorationStridesizeINTEL")]
    StridesizeINTEL = 5883,

    [NativeName("SpvDecorationWordsizeALTERA")]
    WordsizeALTERA = 5884,

    [NativeName("SpvDecorationWordsizeINTEL")]
    WordsizeINTEL = 5884,

    [NativeName("SpvDecorationTrueDualPortALTERA")]
    TrueDualPortALTERA = 5885,

    [NativeName("SpvDecorationTrueDualPortINTEL")]
    TrueDualPortINTEL = 5885,

    [NativeName("SpvDecorationBurstCoalesceALTERA")]
    BurstCoalesceALTERA = 5899,

    [NativeName("SpvDecorationBurstCoalesceINTEL")]
    BurstCoalesceINTEL = 5899,

    [NativeName("SpvDecorationCacheSizeALTERA")]
    CacheSizeALTERA = 5900,

    [NativeName("SpvDecorationCacheSizeINTEL")]
    CacheSizeINTEL = 5900,

    [NativeName("SpvDecorationDontStaticallyCoalesceALTERA")]
    DontStaticallyCoalesceALTERA = 5901,

    [NativeName("SpvDecorationDontStaticallyCoalesceINTEL")]
    DontStaticallyCoalesceINTEL = 5901,

    [NativeName("SpvDecorationPrefetchALTERA")]
    PrefetchALTERA = 5902,

    [NativeName("SpvDecorationPrefetchINTEL")]
    PrefetchINTEL = 5902,

    [NativeName("SpvDecorationStallEnableALTERA")]
    StallEnableALTERA = 5905,

    [NativeName("SpvDecorationStallEnableINTEL")]
    StallEnableINTEL = 5905,

    [NativeName("SpvDecorationFuseLoopsInFunctionALTERA")]
    FuseLoopsInFunctionALTERA = 5907,

    [NativeName("SpvDecorationFuseLoopsInFunctionINTEL")]
    FuseLoopsInFunctionINTEL = 5907,

    [NativeName("SpvDecorationMathOpDSPModeALTERA")]
    MathOpDspModeALTERA = 5909,

    [NativeName("SpvDecorationMathOpDSPModeINTEL")]
    MathOpDspModeINTEL = 5909,

    [NativeName("SpvDecorationAliasScopeINTEL")]
    AliasScopeINTEL = 5914,

    [NativeName("SpvDecorationNoAliasINTEL")]
    NoAliasINTEL = 5915,

    [NativeName("SpvDecorationInitiationIntervalALTERA")]
    InitiationIntervalALTERA = 5917,

    [NativeName("SpvDecorationInitiationIntervalINTEL")]
    InitiationIntervalINTEL = 5917,

    [NativeName("SpvDecorationMaxConcurrencyALTERA")]
    MaxConcurrencyALTERA = 5918,

    [NativeName("SpvDecorationMaxConcurrencyINTEL")]
    MaxConcurrencyINTEL = 5918,

    [NativeName("SpvDecorationPipelineEnableALTERA")]
    PipelineEnableALTERA = 5919,

    [NativeName("SpvDecorationPipelineEnableINTEL")]
    PipelineEnableINTEL = 5919,

    [NativeName("SpvDecorationBufferLocationALTERA")]
    BufferLocationALTERA = 5921,

    [NativeName("SpvDecorationBufferLocationINTEL")]
    BufferLocationINTEL = 5921,

    [NativeName("SpvDecorationIOPipeStorageALTERA")]
    IOPipeStorageALTERA = 5944,

    [NativeName("SpvDecorationIOPipeStorageINTEL")]
    IOPipeStorageINTEL = 5944,

    [NativeName("SpvDecorationFunctionFloatingPointModeINTEL")]
    FunctionFloatingPointModeINTEL = 6080,

    [NativeName("SpvDecorationSingleElementVectorINTEL")]
    SingleElementVectorINTEL = 6085,

    [NativeName("SpvDecorationVectorComputeCallableFunctionINTEL")]
    VectorComputeCallableFunctionINTEL = 6087,

    [NativeName("SpvDecorationMediaBlockIOINTEL")]
    MediaBlockIOINTEL = 6140,

    [NativeName("SpvDecorationStallFreeALTERA")]
    StallFreeALTERA = 6151,

    [NativeName("SpvDecorationStallFreeINTEL")]
    StallFreeINTEL = 6151,

    [NativeName("SpvDecorationFPMaxErrorDecorationINTEL")]
    FPMaxErrorDecorationINTEL = 6170,

    [NativeName("SpvDecorationLatencyControlLabelALTERA")]
    LatencyControlLabelALTERA = 6172,

    [NativeName("SpvDecorationLatencyControlLabelINTEL")]
    LatencyControlLabelINTEL = 6172,

    [NativeName("SpvDecorationLatencyControlConstraintALTERA")]
    LatencyControlConstraintALTERA = 6173,

    [NativeName("SpvDecorationLatencyControlConstraintINTEL")]
    LatencyControlConstraintINTEL = 6173,

    [NativeName("SpvDecorationConduitKernelArgumentALTERA")]
    ConduitKernelArgumentALTERA = 6175,

    [NativeName("SpvDecorationConduitKernelArgumentINTEL")]
    ConduitKernelArgumentINTEL = 6175,

    [NativeName("SpvDecorationRegisterMapKernelArgumentALTERA")]
    RegisterMapKernelArgumentALTERA = 6176,

    [NativeName("SpvDecorationRegisterMapKernelArgumentINTEL")]
    RegisterMapKernelArgumentINTEL = 6176,

    [NativeName("SpvDecorationMMHostInterfaceAddressWidthALTERA")]
    MMHostInterfaceAddressWidthALTERA = 6177,

    [NativeName("SpvDecorationMMHostInterfaceAddressWidthINTEL")]
    MMHostInterfaceAddressWidthINTEL = 6177,

    [NativeName("SpvDecorationMMHostInterfaceDataWidthALTERA")]
    MMHostInterfaceDataWidthALTERA = 6178,

    [NativeName("SpvDecorationMMHostInterfaceDataWidthINTEL")]
    MMHostInterfaceDataWidthINTEL = 6178,

    [NativeName("SpvDecorationMMHostInterfaceLatencyALTERA")]
    MMHostInterfaceLatencyALTERA = 6179,

    [NativeName("SpvDecorationMMHostInterfaceLatencyINTEL")]
    MMHostInterfaceLatencyINTEL = 6179,

    [NativeName("SpvDecorationMMHostInterfaceReadWriteModeALTERA")]
    MMHostInterfaceReadWriteModeALTERA = 6180,

    [NativeName("SpvDecorationMMHostInterfaceReadWriteModeINTEL")]
    MMHostInterfaceReadWriteModeINTEL = 6180,

    [NativeName("SpvDecorationMMHostInterfaceMaxBurstALTERA")]
    MMHostInterfaceMaxBurstALTERA = 6181,

    [NativeName("SpvDecorationMMHostInterfaceMaxBurstINTEL")]
    MMHostInterfaceMaxBurstINTEL = 6181,

    [NativeName("SpvDecorationMMHostInterfaceWaitRequestALTERA")]
    MMHostInterfaceWaitRequestALTERA = 6182,

    [NativeName("SpvDecorationMMHostInterfaceWaitRequestINTEL")]
    MMHostInterfaceWaitRequestINTEL = 6182,

    [NativeName("SpvDecorationStableKernelArgumentALTERA")]
    StableKernelArgumentALTERA = 6183,

    [NativeName("SpvDecorationStableKernelArgumentINTEL")]
    StableKernelArgumentINTEL = 6183,

    [NativeName("SpvDecorationHostAccessINTEL")]
    HostAccessINTEL = 6188,

    [NativeName("SpvDecorationInitModeALTERA")]
    InitModeALTERA = 6190,

    [NativeName("SpvDecorationInitModeINTEL")]
    InitModeINTEL = 6190,

    [NativeName("SpvDecorationImplementInRegisterMapALTERA")]
    ImplementInRegisterMapALTERA = 6191,

    [NativeName("SpvDecorationImplementInRegisterMapINTEL")]
    ImplementInRegisterMapINTEL = 6191,

    [NativeName("SpvDecorationConditionalINTEL")]
    ConditionalINTEL = 6247,

    [NativeName("SpvDecorationCacheControlLoadINTEL")]
    CacheControlLoadINTEL = 6442,

    [NativeName("SpvDecorationCacheControlStoreINTEL")]
    CacheControlStoreINTEL = 6443,

    [NativeName("SpvDecorationIntrinsicSAMSUNG")]
    IntrinsicSamsung = 7040,
}
