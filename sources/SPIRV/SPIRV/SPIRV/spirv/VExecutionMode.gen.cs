// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvExecutionMode_")]
public enum VExecutionMode : uint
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
    NonCoherentColorAttachmentReadExt = 4169,

    [NativeName("SpvExecutionModeNonCoherentDepthAttachmentReadEXT")]
    NonCoherentDepthAttachmentReadExt = 4170,

    [NativeName("SpvExecutionModeNonCoherentStencilAttachmentReadEXT")]
    NonCoherentStencilAttachmentReadExt = 4171,

    [NativeName("SpvExecutionModeSubgroupUniformControlFlowKHR")]
    SubgroupUniformControlFlowKhr = 4421,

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
    NonCoherentTileAttachmentReadQcom = 4489,

    [NativeName("SpvExecutionModeTileShadingRateQCOM")]
    TileShadingRateQcom = 4490,

    [NativeName("SpvExecutionModeEarlyAndLateFragmentTestsAMD")]
    EarlyAndLateFragmentTestsAmd = 5017,

    [NativeName("SpvExecutionModeStencilRefReplacingEXT")]
    StencilRefReplacingExt = 5027,

    [NativeName("SpvExecutionModeCoalescingAMDX")]
    CoalescingAmdx = 5069,

    [NativeName("SpvExecutionModeIsApiEntryAMDX")]
    IsApiEntryAmdx = 5070,

    [NativeName("SpvExecutionModeMaxNodeRecursionAMDX")]
    MaxNodeRecursionAmdx = 5071,

    [NativeName("SpvExecutionModeStaticNumWorkgroupsAMDX")]
    StaticNumWorkgroupsAmdx = 5072,

    [NativeName("SpvExecutionModeShaderIndexAMDX")]
    ShaderIndexAmdx = 5073,

    [NativeName("SpvExecutionModeMaxNumWorkgroupsAMDX")]
    MaxNumWorkgroupsAmdx = 5077,

    [NativeName("SpvExecutionModeStencilRefUnchangedFrontAMD")]
    StencilRefUnchangedFrontAmd = 5079,

    [NativeName("SpvExecutionModeStencilRefGreaterFrontAMD")]
    StencilRefGreaterFrontAmd = 5080,

    [NativeName("SpvExecutionModeStencilRefLessFrontAMD")]
    StencilRefLessFrontAmd = 5081,

    [NativeName("SpvExecutionModeStencilRefUnchangedBackAMD")]
    StencilRefUnchangedBackAmd = 5082,

    [NativeName("SpvExecutionModeStencilRefGreaterBackAMD")]
    StencilRefGreaterBackAmd = 5083,

    [NativeName("SpvExecutionModeStencilRefLessBackAMD")]
    StencilRefLessBackAmd = 5084,

    [NativeName("SpvExecutionModeQuadDerivativesKHR")]
    QuadDerivativesKhr = 5088,

    [NativeName("SpvExecutionModeRequireFullQuadsKHR")]
    RequireFullQuadsKhr = 5089,

    [NativeName("SpvExecutionModeSharesInputWithAMDX")]
    SharesInputWithAmdx = 5102,

    [NativeName("SpvExecutionModeArithmeticPoisonKHR")]
    ArithmeticPoisonKhr = 5157,

    [NativeName("SpvExecutionModeOutputLinesEXT")]
    OutputLinesExt = 5269,

    [NativeName("SpvExecutionModeOutputLinesNV")]
    OutputLinesNV = 5269,

    [NativeName("SpvExecutionModeOutputPrimitivesEXT")]
    OutputPrimitivesExt = 5270,

    [NativeName("SpvExecutionModeOutputPrimitivesNV")]
    OutputPrimitivesNV = 5270,

    [NativeName("SpvExecutionModeDerivativeGroupQuadsKHR")]
    DerivativeGroupQuadsKhr = 5289,

    [NativeName("SpvExecutionModeDerivativeGroupQuadsNV")]
    DerivativeGroupQuadsNV = 5289,

    [NativeName("SpvExecutionModeDerivativeGroupLinearKHR")]
    DerivativeGroupLinearKhr = 5290,

    [NativeName("SpvExecutionModeDerivativeGroupLinearNV")]
    DerivativeGroupLinearNV = 5290,

    [NativeName("SpvExecutionModeOutputTrianglesEXT")]
    OutputTrianglesExt = 5298,

    [NativeName("SpvExecutionModeOutputTrianglesNV")]
    OutputTrianglesNV = 5298,

    [NativeName("SpvExecutionModePixelInterlockOrderedEXT")]
    PixelInterlockOrderedExt = 5366,

    [NativeName("SpvExecutionModePixelInterlockUnorderedEXT")]
    PixelInterlockUnorderedExt = 5367,

    [NativeName("SpvExecutionModeSampleInterlockOrderedEXT")]
    SampleInterlockOrderedExt = 5368,

    [NativeName("SpvExecutionModeSampleInterlockUnorderedEXT")]
    SampleInterlockUnorderedExt = 5369,

    [NativeName("SpvExecutionModeShadingRateInterlockOrderedEXT")]
    ShadingRateInterlockOrderedExt = 5370,

    [NativeName("SpvExecutionModeShadingRateInterlockUnorderedEXT")]
    ShadingRateInterlockUnorderedExt = 5371,

    [NativeName("SpvExecutionModeShader64BitIndexingEXT")]
    Shader64BitIndexingExt = 5427,

    [NativeName("SpvExecutionModeSharedLocalMemorySizeINTEL")]
    SharedLocalMemorySizeIntel = 5618,

    [NativeName("SpvExecutionModeRoundingModeRTPINTEL")]
    RoundingModeRtpintel = 5620,

    [NativeName("SpvExecutionModeRoundingModeRTNINTEL")]
    RoundingModeRtnintel = 5621,

    [NativeName("SpvExecutionModeFloatingPointModeALTINTEL")]
    FloatingPointModeAltintel = 5622,

    [NativeName("SpvExecutionModeFloatingPointModeIEEEINTEL")]
    FloatingPointModeIeeeintel = 5623,

    [NativeName("SpvExecutionModeMaxWorkgroupSizeINTEL")]
    MaxWorkgroupSizeIntel = 5893,

    [NativeName("SpvExecutionModeMaxWorkDimINTEL")]
    MaxWorkDimIntel = 5894,

    [NativeName("SpvExecutionModeNoGlobalOffsetINTEL")]
    NoGlobalOffsetIntel = 5895,

    [NativeName("SpvExecutionModeNumSIMDWorkitemsINTEL")]
    NumSimdWorkitemsIntel = 5896,

    [NativeName("SpvExecutionModeSchedulerTargetFmaxMhzINTEL")]
    SchedulerTargetFmaxMhzIntel = 5903,

    [NativeName("SpvExecutionModeMaximallyReconvergesKHR")]
    MaximallyReconvergesKhr = 6023,

    [NativeName("SpvExecutionModeFPFastMathDefault")]
    FPFastMathDefault = 6028,

    [NativeName("SpvExecutionModeStreamingInterfaceINTEL")]
    StreamingInterfaceIntel = 6154,

    [NativeName("SpvExecutionModeRegisterMapInterfaceINTEL")]
    RegisterMapInterfaceIntel = 6160,

    [NativeName("SpvExecutionModeNamedBarrierCountINTEL")]
    NamedBarrierCountIntel = 6417,

    [NativeName("SpvExecutionModeMaximumRegistersINTEL")]
    MaximumRegistersIntel = 6461,

    [NativeName("SpvExecutionModeMaximumRegistersIdINTEL")]
    MaximumRegistersIdIntel = 6462,

    [NativeName("SpvExecutionModeNamedMaximumRegistersINTEL")]
    NamedMaximumRegistersIntel = 6463,

    [NativeName("SpvExecutionModeMax")]
    Max = 2147483647,
}
