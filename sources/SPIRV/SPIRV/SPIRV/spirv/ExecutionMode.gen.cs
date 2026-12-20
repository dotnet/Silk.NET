// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvExecutionMode_")]
public enum ExecutionMode
{
    [NativeName("SpvExecutionModeInvocations")]
    Invocations = 0,

    [NativeName("SpvExecutionModeSpacingEqual")]
    SpacingEqual = 1,

    [NativeName("SpvExecutionModeSpacingFractionalEven")]
    SpacingFractionalEven = 2,

    [NativeName("SpvExecutionModeSpacingFractionalOdd")]
    SpacingFractionalOdd = 3,

    [NativeName("SpvExecutionModeVertexOrderCw")]
    VertexOrderCw = 4,

    [NativeName("SpvExecutionModeVertexOrderCcw")]
    VertexOrderCcw = 5,

    [NativeName("SpvExecutionModePixelCenterInteger")]
    PixelCenterInteger = 6,

    [NativeName("SpvExecutionModeOriginUpperLeft")]
    OriginUpperLeft = 7,

    [NativeName("SpvExecutionModeOriginLowerLeft")]
    OriginLowerLeft = 8,

    [NativeName("SpvExecutionModeEarlyFragmentTests")]
    EarlyFragmentTests = 9,

    [NativeName("SpvExecutionModePointMode")]
    PointMode = 10,

    [NativeName("SpvExecutionModeXfb")]
    Xfb = 11,

    [NativeName("SpvExecutionModeDepthReplacing")]
    DepthReplacing = 12,

    [NativeName("SpvExecutionModeDepthGreater")]
    DepthGreater = 14,

    [NativeName("SpvExecutionModeDepthLess")]
    DepthLess = 15,

    [NativeName("SpvExecutionModeDepthUnchanged")]
    DepthUnchanged = 16,

    [NativeName("SpvExecutionModeLocalSize")]
    LocalSize = 17,

    [NativeName("SpvExecutionModeLocalSizeHint")]
    LocalSizeHint = 18,

    [NativeName("SpvExecutionModeInputPoints")]
    InputPoints = 19,

    [NativeName("SpvExecutionModeInputLines")]
    InputLines = 20,

    [NativeName("SpvExecutionModeInputLinesAdjacency")]
    InputLinesAdjacency = 21,

    [NativeName("SpvExecutionModeTriangles")]
    Triangles = 22,

    [NativeName("SpvExecutionModeInputTrianglesAdjacency")]
    InputTrianglesAdjacency = 23,

    [NativeName("SpvExecutionModeQuads")]
    Quads = 24,

    [NativeName("SpvExecutionModeIsolines")]
    Isolines = 25,

    [NativeName("SpvExecutionModeOutputVertices")]
    OutputVertices = 26,

    [NativeName("SpvExecutionModeOutputPoints")]
    OutputPoints = 27,

    [NativeName("SpvExecutionModeOutputLineStrip")]
    OutputLineStrip = 28,

    [NativeName("SpvExecutionModeOutputTriangleStrip")]
    OutputTriangleStrip = 29,

    [NativeName("SpvExecutionModeVecTypeHint")]
    VecTypeHint = 30,

    [NativeName("SpvExecutionModeContractionOff")]
    ContractionOff = 31,

    [NativeName("SpvExecutionModeInitializer")]
    Initializer = 33,

    [NativeName("SpvExecutionModeFinalizer")]
    Finalizer = 34,

    [NativeName("SpvExecutionModeSubgroupSize")]
    SubgroupSize = 35,

    [NativeName("SpvExecutionModeSubgroupsPerWorkgroup")]
    SubgroupsPerWorkgroup = 36,

    [NativeName("SpvExecutionModeSubgroupsPerWorkgroupId")]
    SubgroupsPerWorkgroupId = 37,

    [NativeName("SpvExecutionModeLocalSizeId")]
    LocalSizeId = 38,

    [NativeName("SpvExecutionModeLocalSizeHintId")]
    LocalSizeHintId = 39,

    [NativeName("SpvExecutionModeNonCoherentColorAttachmentReadEXT")]
    NonCoherentColorAttachmentReadEXT = 4169,

    [NativeName("SpvExecutionModeNonCoherentDepthAttachmentReadEXT")]
    NonCoherentDepthAttachmentReadEXT = 4170,

    [NativeName("SpvExecutionModeNonCoherentStencilAttachmentReadEXT")]
    NonCoherentStencilAttachmentReadEXT = 4171,

    [NativeName("SpvExecutionModeSubgroupUniformControlFlowKHR")]
    SubgroupUniformControlFlowKHR = 4421,

    [NativeName("SpvExecutionModePostDepthCoverage")]
    PostDepthCoverage = 4446,

    [NativeName("SpvExecutionModeDenormPreserve")]
    DenormPreserve = 4459,

    [NativeName("SpvExecutionModeDenormFlushToZero")]
    DenormFlushToZero = 4460,

    [NativeName("SpvExecutionModeSignedZeroInfNanPreserve")]
    SignedZeroInfNanPreserve = 4461,

    [NativeName("SpvExecutionModeRoundingModeRTE")]
    RoundingModeRte = 4462,

    [NativeName("SpvExecutionModeRoundingModeRTZ")]
    RoundingModeRtz = 4463,

    [NativeName("SpvExecutionModeNonCoherentTileAttachmentReadQCOM")]
    NonCoherentTileAttachmentReadQCOM = 4489,

    [NativeName("SpvExecutionModeTileShadingRateQCOM")]
    TileShadingRateQCOM = 4490,

    [NativeName("SpvExecutionModeSubgroupSizeHalfQCOM")]
    SubgroupSizeHalfQCOM = 4507,

    [NativeName("SpvExecutionModeSubgroupSizeFullQCOM")]
    SubgroupSizeFullQCOM = 4508,

    [NativeName("SpvExecutionModeEarlyAndLateFragmentTestsAMD")]
    EarlyAndLateFragmentTestsAMD = 5017,

    [NativeName("SpvExecutionModeStencilRefReplacingEXT")]
    StencilRefReplacingEXT = 5027,

    [NativeName("SpvExecutionModeCoalescingAMDX")]
    CoalescingAMDX = 5069,

    [NativeName("SpvExecutionModeIsApiEntryAMDX")]
    IsApiEntryAMDX = 5070,

    [NativeName("SpvExecutionModeMaxNodeRecursionAMDX")]
    MaxNodeRecursionAMDX = 5071,

    [NativeName("SpvExecutionModeStaticNumWorkgroupsAMDX")]
    StaticNumWorkgroupsAMDX = 5072,

    [NativeName("SpvExecutionModeShaderIndexAMDX")]
    ShaderIndexAMDX = 5073,

    [NativeName("SpvExecutionModeMaxNumWorkgroupsAMDX")]
    MaxNumWorkgroupsAMDX = 5077,

    [NativeName("SpvExecutionModeStencilRefUnchangedFrontAMD")]
    StencilRefUnchangedFrontAMD = 5079,

    [NativeName("SpvExecutionModeStencilRefGreaterFrontAMD")]
    StencilRefGreaterFrontAMD = 5080,

    [NativeName("SpvExecutionModeStencilRefLessFrontAMD")]
    StencilRefLessFrontAMD = 5081,

    [NativeName("SpvExecutionModeStencilRefUnchangedBackAMD")]
    StencilRefUnchangedBackAMD = 5082,

    [NativeName("SpvExecutionModeStencilRefGreaterBackAMD")]
    StencilRefGreaterBackAMD = 5083,

    [NativeName("SpvExecutionModeStencilRefLessBackAMD")]
    StencilRefLessBackAMD = 5084,

    [NativeName("SpvExecutionModeQuadDerivativesKHR")]
    QuadDerivativesKHR = 5088,

    [NativeName("SpvExecutionModeRequireFullQuadsKHR")]
    RequireFullQuadsKHR = 5089,

    [NativeName("SpvExecutionModeSharesInputWithAMDX")]
    SharesInputWithAMDX = 5102,

    [NativeName("SpvExecutionModeArithmeticPoisonKHR")]
    ArithmeticPoisonKHR = 5157,

    [NativeName("SpvExecutionModeOutputLinesEXT")]
    OutputLinesEXT = 5269,

    [NativeName("SpvExecutionModeOutputLinesNV")]
    OutputLinesNV = 5269,

    [NativeName("SpvExecutionModeOutputPrimitivesEXT")]
    OutputPrimitivesEXT = 5270,

    [NativeName("SpvExecutionModeOutputPrimitivesNV")]
    OutputPrimitivesNV = 5270,

    [NativeName("SpvExecutionModeDerivativeGroupQuadsKHR")]
    DerivativeGroupQuadsKHR = 5289,

    [NativeName("SpvExecutionModeDerivativeGroupQuadsNV")]
    DerivativeGroupQuadsNV = 5289,

    [NativeName("SpvExecutionModeDerivativeGroupLinearKHR")]
    DerivativeGroupLinearKHR = 5290,

    [NativeName("SpvExecutionModeDerivativeGroupLinearNV")]
    DerivativeGroupLinearNV = 5290,

    [NativeName("SpvExecutionModeOutputTrianglesEXT")]
    OutputTrianglesEXT = 5298,

    [NativeName("SpvExecutionModeOutputTrianglesNV")]
    OutputTrianglesNV = 5298,

    [NativeName("SpvExecutionModePixelInterlockOrderedEXT")]
    PixelInterlockOrderedEXT = 5366,

    [NativeName("SpvExecutionModePixelInterlockUnorderedEXT")]
    PixelInterlockUnorderedEXT = 5367,

    [NativeName("SpvExecutionModeSampleInterlockOrderedEXT")]
    SampleInterlockOrderedEXT = 5368,

    [NativeName("SpvExecutionModeSampleInterlockUnorderedEXT")]
    SampleInterlockUnorderedEXT = 5369,

    [NativeName("SpvExecutionModeShadingRateInterlockOrderedEXT")]
    ShadingRateInterlockOrderedEXT = 5370,

    [NativeName("SpvExecutionModeShadingRateInterlockUnorderedEXT")]
    ShadingRateInterlockUnorderedEXT = 5371,

    [NativeName("SpvExecutionModeShader64BitIndexingEXT")]
    Shader64BitIndexingEXT = 5427,

    [NativeName("SpvExecutionModeSharedLocalMemorySizeINTEL")]
    SharedLocalMemorySizeINTEL = 5618,

    [NativeName("SpvExecutionModeRoundingModeRTPINTEL")]
    RoundingModeRtpINTEL = 5620,

    [NativeName("SpvExecutionModeRoundingModeRTNINTEL")]
    RoundingModeRtnINTEL = 5621,

    [NativeName("SpvExecutionModeFloatingPointModeALTINTEL")]
    FloatingPointModeAltINTEL = 5622,

    [NativeName("SpvExecutionModeFloatingPointModeIEEEINTEL")]
    FloatingPointModeIeeeINTEL = 5623,

    [NativeName("SpvExecutionModeMaxWorkgroupSizeINTEL")]
    MaxWorkgroupSizeINTEL = 5893,

    [NativeName("SpvExecutionModeMaxWorkDimINTEL")]
    MaxWorkDimINTEL = 5894,

    [NativeName("SpvExecutionModeNoGlobalOffsetINTEL")]
    NoGlobalOffsetINTEL = 5895,

    [NativeName("SpvExecutionModeNumSIMDWorkitemsINTEL")]
    NumSimdWorkitemsINTEL = 5896,

    [NativeName("SpvExecutionModeSchedulerTargetFmaxMhzINTEL")]
    SchedulerTargetFmaxMhzINTEL = 5903,

    [NativeName("SpvExecutionModeMaximallyReconvergesKHR")]
    MaximallyReconvergesKHR = 6023,

    [NativeName("SpvExecutionModeFPFastMathDefault")]
    FPFastMathDefault = 6028,

    [NativeName("SpvExecutionModeOpacityMicromapIdKHR")]
    OpacityMicromapIdKHR = 6031,

    [NativeName("SpvExecutionModeStreamingInterfaceINTEL")]
    StreamingInterfaceINTEL = 6154,

    [NativeName("SpvExecutionModeRegisterMapInterfaceINTEL")]
    RegisterMapInterfaceINTEL = 6160,

    [NativeName("SpvExecutionModeNamedBarrierCountINTEL")]
    NamedBarrierCountINTEL = 6417,

    [NativeName("SpvExecutionModeMaximumRegistersINTEL")]
    MaximumRegistersINTEL = 6461,

    [NativeName("SpvExecutionModeMaximumRegistersIdINTEL")]
    MaximumRegistersIdINTEL = 6462,

    [NativeName("SpvExecutionModeNamedMaximumRegistersINTEL")]
    NamedMaximumRegistersINTEL = 6463,
}
