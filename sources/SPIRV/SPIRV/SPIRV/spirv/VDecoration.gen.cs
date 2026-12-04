// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvDecoration_")]
public enum VDecoration : uint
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
    SaturatedToLargestFloat8NormalConversionExt = 4216,

    [NativeName("SpvDecorationNoSignedWrap")]
    NoSignedWrap = 4469,

    [NativeName("SpvDecorationNoUnsignedWrap")]
    NoUnsignedWrap = 4470,

    [NativeName("SpvDecorationWeightTextureQCOM")]
    WeightTextureQcom = 4487,

    [NativeName("SpvDecorationBlockMatchTextureQCOM")]
    BlockMatchTextureQcom = 4488,

    [NativeName("SpvDecorationBlockMatchSamplerQCOM")]
    BlockMatchSamplerQcom = 4499,

    [NativeName("SpvDecorationExplicitInterpAMD")]
    ExplicitInterpAmd = 4999,

    [NativeName("SpvDecorationNodeSharesPayloadLimitsWithAMDX")]
    NodeSharesPayloadLimitsWithAmdx = 5019,

    [NativeName("SpvDecorationNodeMaxPayloadsAMDX")]
    NodeMaxPayloadsAmdx = 5020,

    [NativeName("SpvDecorationTrackFinishWritingAMDX")]
    TrackFinishWritingAmdx = 5078,

    [NativeName("SpvDecorationPayloadNodeNameAMDX")]
    PayloadNodeNameAmdx = 5091,

    [NativeName("SpvDecorationPayloadNodeBaseIndexAMDX")]
    PayloadNodeBaseIndexAmdx = 5098,

    [NativeName("SpvDecorationPayloadNodeSparseArrayAMDX")]
    PayloadNodeSparseArrayAmdx = 5099,

    [NativeName("SpvDecorationPayloadNodeArraySizeAMDX")]
    PayloadNodeArraySizeAmdx = 5100,

    [NativeName("SpvDecorationPayloadDispatchIndirectAMDX")]
    PayloadDispatchIndirectAmdx = 5105,

    [NativeName("SpvDecorationArrayStrideIdEXT")]
    ArrayStrideIdExt = 5124,

    [NativeName("SpvDecorationOffsetIdEXT")]
    OffsetIdExt = 5125,

    [NativeName("SpvDecorationUTFEncodedKHR")]
    UtfEncodedKhr = 5145,

    [NativeName("SpvDecorationOverrideCoverageNV")]
    OverrideCoverageNV = 5248,

    [NativeName("SpvDecorationPassthroughNV")]
    PassthroughNV = 5250,

    [NativeName("SpvDecorationViewportRelativeNV")]
    ViewportRelativeNV = 5252,

    [NativeName("SpvDecorationSecondaryViewportRelativeNV")]
    SecondaryViewportRelativeNV = 5256,

    [NativeName("SpvDecorationPerPrimitiveEXT")]
    PerPrimitiveExt = 5271,

    [NativeName("SpvDecorationPerPrimitiveNV")]
    PerPrimitiveNV = 5271,

    [NativeName("SpvDecorationPerViewNV")]
    PerViewNV = 5272,

    [NativeName("SpvDecorationPerTaskNV")]
    PerTaskNV = 5273,

    [NativeName("SpvDecorationPerVertexKHR")]
    PerVertexKhr = 5285,

    [NativeName("SpvDecorationPerVertexNV")]
    PerVertexNV = 5285,

    [NativeName("SpvDecorationNonUniform")]
    NonUniform = 5300,

    [NativeName("SpvDecorationNonUniformEXT")]
    NonUniformExt = 5300,

    [NativeName("SpvDecorationRestrictPointer")]
    RestrictPointer = 5355,

    [NativeName("SpvDecorationRestrictPointerEXT")]
    RestrictPointerExt = 5355,

    [NativeName("SpvDecorationAliasedPointer")]
    AliasedPointer = 5356,

    [NativeName("SpvDecorationAliasedPointerEXT")]
    AliasedPointerExt = 5356,

    [NativeName("SpvDecorationMemberOffsetNV")]
    MemberOffsetNV = 5358,

    [NativeName("SpvDecorationHitObjectShaderRecordBufferNV")]
    HitObjectShaderRecordBufferNV = 5386,

    [NativeName("SpvDecorationHitObjectShaderRecordBufferEXT")]
    HitObjectShaderRecordBufferExt = 5389,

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

    [NativeName("SpvDecorationSIMTCallINTEL")]
    SimtCallIntel = 5599,

    [NativeName("SpvDecorationReferencedIndirectlyINTEL")]
    ReferencedIndirectlyIntel = 5602,

    [NativeName("SpvDecorationClobberINTEL")]
    ClobberIntel = 5607,

    [NativeName("SpvDecorationSideEffectsINTEL")]
    SideEffectsIntel = 5608,

    [NativeName("SpvDecorationVectorComputeVariableINTEL")]
    VectorComputeVariableIntel = 5624,

    [NativeName("SpvDecorationFuncParamIOKindINTEL")]
    FuncParamIOKindIntel = 5625,

    [NativeName("SpvDecorationVectorComputeFunctionINTEL")]
    VectorComputeFunctionIntel = 5626,

    [NativeName("SpvDecorationStackCallINTEL")]
    StackCallIntel = 5627,

    [NativeName("SpvDecorationGlobalVariableOffsetINTEL")]
    GlobalVariableOffsetIntel = 5628,

    [NativeName("SpvDecorationCounterBuffer")]
    CounterBuffer = 5634,

    [NativeName("SpvDecorationHlslCounterBufferGOOGLE")]
    HlslCounterBufferGoogle = 5634,

    [NativeName("SpvDecorationHlslSemanticGOOGLE")]
    HlslSemanticGoogle = 5635,

    [NativeName("SpvDecorationUserSemantic")]
    UserSemantic = 5635,

    [NativeName("SpvDecorationUserTypeGOOGLE")]
    UserTypeGoogle = 5636,

    [NativeName("SpvDecorationFunctionRoundingModeINTEL")]
    FunctionRoundingModeIntel = 5822,

    [NativeName("SpvDecorationFunctionDenormModeINTEL")]
    FunctionDenormModeIntel = 5823,

    [NativeName("SpvDecorationRegisterALTERA")]
    RegisterAltera = 5825,

    [NativeName("SpvDecorationRegisterINTEL")]
    RegisterIntel = 5825,

    [NativeName("SpvDecorationMemoryALTERA")]
    MemoryAltera = 5826,

    [NativeName("SpvDecorationMemoryINTEL")]
    MemoryIntel = 5826,

    [NativeName("SpvDecorationNumbanksALTERA")]
    NumbanksAltera = 5827,

    [NativeName("SpvDecorationNumbanksINTEL")]
    NumbanksIntel = 5827,

    [NativeName("SpvDecorationBankwidthALTERA")]
    BankwidthAltera = 5828,

    [NativeName("SpvDecorationBankwidthINTEL")]
    BankwidthIntel = 5828,

    [NativeName("SpvDecorationMaxPrivateCopiesALTERA")]
    MaxPrivateCopiesAltera = 5829,

    [NativeName("SpvDecorationMaxPrivateCopiesINTEL")]
    MaxPrivateCopiesIntel = 5829,

    [NativeName("SpvDecorationSinglepumpALTERA")]
    SinglepumpAltera = 5830,

    [NativeName("SpvDecorationSinglepumpINTEL")]
    SinglepumpIntel = 5830,

    [NativeName("SpvDecorationDoublepumpALTERA")]
    DoublepumpAltera = 5831,

    [NativeName("SpvDecorationDoublepumpINTEL")]
    DoublepumpIntel = 5831,

    [NativeName("SpvDecorationMaxReplicatesALTERA")]
    MaxReplicatesAltera = 5832,

    [NativeName("SpvDecorationMaxReplicatesINTEL")]
    MaxReplicatesIntel = 5832,

    [NativeName("SpvDecorationSimpleDualPortALTERA")]
    SimpleDualPortAltera = 5833,

    [NativeName("SpvDecorationSimpleDualPortINTEL")]
    SimpleDualPortIntel = 5833,

    [NativeName("SpvDecorationMergeALTERA")]
    MergeAltera = 5834,

    [NativeName("SpvDecorationMergeINTEL")]
    MergeIntel = 5834,

    [NativeName("SpvDecorationBankBitsALTERA")]
    BankBitsAltera = 5835,

    [NativeName("SpvDecorationBankBitsINTEL")]
    BankBitsIntel = 5835,

    [NativeName("SpvDecorationForcePow2DepthALTERA")]
    ForcePow2DepthAltera = 5836,

    [NativeName("SpvDecorationForcePow2DepthINTEL")]
    ForcePow2DepthIntel = 5836,

    [NativeName("SpvDecorationStridesizeALTERA")]
    StridesizeAltera = 5883,

    [NativeName("SpvDecorationStridesizeINTEL")]
    StridesizeIntel = 5883,

    [NativeName("SpvDecorationWordsizeALTERA")]
    WordsizeAltera = 5884,

    [NativeName("SpvDecorationWordsizeINTEL")]
    WordsizeIntel = 5884,

    [NativeName("SpvDecorationTrueDualPortALTERA")]
    TrueDualPortAltera = 5885,

    [NativeName("SpvDecorationTrueDualPortINTEL")]
    TrueDualPortIntel = 5885,

    [NativeName("SpvDecorationBurstCoalesceALTERA")]
    BurstCoalesceAltera = 5899,

    [NativeName("SpvDecorationBurstCoalesceINTEL")]
    BurstCoalesceIntel = 5899,

    [NativeName("SpvDecorationCacheSizeALTERA")]
    CacheSizeAltera = 5900,

    [NativeName("SpvDecorationCacheSizeINTEL")]
    CacheSizeIntel = 5900,

    [NativeName("SpvDecorationDontStaticallyCoalesceALTERA")]
    DontStaticallyCoalesceAltera = 5901,

    [NativeName("SpvDecorationDontStaticallyCoalesceINTEL")]
    DontStaticallyCoalesceIntel = 5901,

    [NativeName("SpvDecorationPrefetchALTERA")]
    PrefetchAltera = 5902,

    [NativeName("SpvDecorationPrefetchINTEL")]
    PrefetchIntel = 5902,

    [NativeName("SpvDecorationStallEnableALTERA")]
    StallEnableAltera = 5905,

    [NativeName("SpvDecorationStallEnableINTEL")]
    StallEnableIntel = 5905,

    [NativeName("SpvDecorationFuseLoopsInFunctionALTERA")]
    FuseLoopsInFunctionAltera = 5907,

    [NativeName("SpvDecorationFuseLoopsInFunctionINTEL")]
    FuseLoopsInFunctionIntel = 5907,

    [NativeName("SpvDecorationMathOpDSPModeALTERA")]
    MathOpDspModeAltera = 5909,

    [NativeName("SpvDecorationMathOpDSPModeINTEL")]
    MathOpDspModeIntel = 5909,

    [NativeName("SpvDecorationAliasScopeINTEL")]
    AliasScopeIntel = 5914,

    [NativeName("SpvDecorationNoAliasINTEL")]
    NoAliasIntel = 5915,

    [NativeName("SpvDecorationInitiationIntervalALTERA")]
    InitiationIntervalAltera = 5917,

    [NativeName("SpvDecorationInitiationIntervalINTEL")]
    InitiationIntervalIntel = 5917,

    [NativeName("SpvDecorationMaxConcurrencyALTERA")]
    MaxConcurrencyAltera = 5918,

    [NativeName("SpvDecorationMaxConcurrencyINTEL")]
    MaxConcurrencyIntel = 5918,

    [NativeName("SpvDecorationPipelineEnableALTERA")]
    PipelineEnableAltera = 5919,

    [NativeName("SpvDecorationPipelineEnableINTEL")]
    PipelineEnableIntel = 5919,

    [NativeName("SpvDecorationBufferLocationALTERA")]
    BufferLocationAltera = 5921,

    [NativeName("SpvDecorationBufferLocationINTEL")]
    BufferLocationIntel = 5921,

    [NativeName("SpvDecorationIOPipeStorageALTERA")]
    IOPipeStorageAltera = 5944,

    [NativeName("SpvDecorationIOPipeStorageINTEL")]
    IOPipeStorageIntel = 5944,

    [NativeName("SpvDecorationFunctionFloatingPointModeINTEL")]
    FunctionFloatingPointModeIntel = 6080,

    [NativeName("SpvDecorationSingleElementVectorINTEL")]
    SingleElementVectorIntel = 6085,

    [NativeName("SpvDecorationVectorComputeCallableFunctionINTEL")]
    VectorComputeCallableFunctionIntel = 6087,

    [NativeName("SpvDecorationMediaBlockIOINTEL")]
    MediaBlockIointel = 6140,

    [NativeName("SpvDecorationStallFreeALTERA")]
    StallFreeAltera = 6151,

    [NativeName("SpvDecorationStallFreeINTEL")]
    StallFreeIntel = 6151,

    [NativeName("SpvDecorationFPMaxErrorDecorationINTEL")]
    FPMaxErrorDecorationIntel = 6170,

    [NativeName("SpvDecorationLatencyControlLabelALTERA")]
    LatencyControlLabelAltera = 6172,

    [NativeName("SpvDecorationLatencyControlLabelINTEL")]
    LatencyControlLabelIntel = 6172,

    [NativeName("SpvDecorationLatencyControlConstraintALTERA")]
    LatencyControlConstraintAltera = 6173,

    [NativeName("SpvDecorationLatencyControlConstraintINTEL")]
    LatencyControlConstraintIntel = 6173,

    [NativeName("SpvDecorationConduitKernelArgumentALTERA")]
    ConduitKernelArgumentAltera = 6175,

    [NativeName("SpvDecorationConduitKernelArgumentINTEL")]
    ConduitKernelArgumentIntel = 6175,

    [NativeName("SpvDecorationRegisterMapKernelArgumentALTERA")]
    RegisterMapKernelArgumentAltera = 6176,

    [NativeName("SpvDecorationRegisterMapKernelArgumentINTEL")]
    RegisterMapKernelArgumentIntel = 6176,

    [NativeName("SpvDecorationMMHostInterfaceAddressWidthALTERA")]
    MMHostInterfaceAddressWidthAltera = 6177,

    [NativeName("SpvDecorationMMHostInterfaceAddressWidthINTEL")]
    MMHostInterfaceAddressWidthIntel = 6177,

    [NativeName("SpvDecorationMMHostInterfaceDataWidthALTERA")]
    MMHostInterfaceDataWidthAltera = 6178,

    [NativeName("SpvDecorationMMHostInterfaceDataWidthINTEL")]
    MMHostInterfaceDataWidthIntel = 6178,

    [NativeName("SpvDecorationMMHostInterfaceLatencyALTERA")]
    MMHostInterfaceLatencyAltera = 6179,

    [NativeName("SpvDecorationMMHostInterfaceLatencyINTEL")]
    MMHostInterfaceLatencyIntel = 6179,

    [NativeName("SpvDecorationMMHostInterfaceReadWriteModeALTERA")]
    MMHostInterfaceReadWriteModeAltera = 6180,

    [NativeName("SpvDecorationMMHostInterfaceReadWriteModeINTEL")]
    MMHostInterfaceReadWriteModeIntel = 6180,

    [NativeName("SpvDecorationMMHostInterfaceMaxBurstALTERA")]
    MMHostInterfaceMaxBurstAltera = 6181,

    [NativeName("SpvDecorationMMHostInterfaceMaxBurstINTEL")]
    MMHostInterfaceMaxBurstIntel = 6181,

    [NativeName("SpvDecorationMMHostInterfaceWaitRequestALTERA")]
    MMHostInterfaceWaitRequestAltera = 6182,

    [NativeName("SpvDecorationMMHostInterfaceWaitRequestINTEL")]
    MMHostInterfaceWaitRequestIntel = 6182,

    [NativeName("SpvDecorationStableKernelArgumentALTERA")]
    StableKernelArgumentAltera = 6183,

    [NativeName("SpvDecorationStableKernelArgumentINTEL")]
    StableKernelArgumentIntel = 6183,

    [NativeName("SpvDecorationHostAccessINTEL")]
    HostAccessIntel = 6188,

    [NativeName("SpvDecorationInitModeALTERA")]
    InitModeAltera = 6190,

    [NativeName("SpvDecorationInitModeINTEL")]
    InitModeIntel = 6190,

    [NativeName("SpvDecorationImplementInRegisterMapALTERA")]
    ImplementInRegisterMapAltera = 6191,

    [NativeName("SpvDecorationImplementInRegisterMapINTEL")]
    ImplementInRegisterMapIntel = 6191,

    [NativeName("SpvDecorationConditionalINTEL")]
    ConditionalIntel = 6247,

    [NativeName("SpvDecorationCacheControlLoadINTEL")]
    CacheControlLoadIntel = 6442,

    [NativeName("SpvDecorationCacheControlStoreINTEL")]
    CacheControlStoreIntel = 6443,

    [NativeName("SpvDecorationMax")]
    Max = 2147483647,
}
