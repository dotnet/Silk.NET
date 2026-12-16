// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvOp_")]
public enum Op
{
    [NativeName("SpvOpNop")]
    Nop = 0,

    [NativeName("SpvOpUndef")]
    Undef = 1,

    [NativeName("SpvOpSourceContinued")]
    SourceContinued = 2,

    [NativeName("SpvOpSource")]
    Source = 3,

    [NativeName("SpvOpSourceExtension")]
    SourceExtension = 4,

    [NativeName("SpvOpName")]
    Name = 5,

    [NativeName("SpvOpMemberName")]
    MemberName = 6,

    [NativeName("SpvOpString")]
    String = 7,

    [NativeName("SpvOpLine")]
    Line = 8,

    [NativeName("SpvOpExtension")]
    Extension = 10,

    [NativeName("SpvOpExtInstImport")]
    ExtInstImport = 11,

    [NativeName("SpvOpExtInst")]
    ExtInst = 12,

    [NativeName("SpvOpMemoryModel")]
    MemoryModel = 14,

    [NativeName("SpvOpEntryPoint")]
    EntryPoint = 15,

    [NativeName("SpvOpExecutionMode")]
    ExecutionMode = 16,

    [NativeName("SpvOpCapability")]
    Capability = 17,

    [NativeName("SpvOpTypeVoid")]
    TypeVoid = 19,

    [NativeName("SpvOpTypeBool")]
    TypeBool = 20,

    [NativeName("SpvOpTypeInt")]
    TypeInt = 21,

    [NativeName("SpvOpTypeFloat")]
    TypeFloat = 22,

    [NativeName("SpvOpTypeVector")]
    TypeVector = 23,

    [NativeName("SpvOpTypeMatrix")]
    TypeMatrix = 24,

    [NativeName("SpvOpTypeImage")]
    TypeImage = 25,

    [NativeName("SpvOpTypeSampler")]
    TypeSampler = 26,

    [NativeName("SpvOpTypeSampledImage")]
    TypeSampledImage = 27,

    [NativeName("SpvOpTypeArray")]
    TypeArray = 28,

    [NativeName("SpvOpTypeRuntimeArray")]
    TypeRuntimeArray = 29,

    [NativeName("SpvOpTypeStruct")]
    TypeStruct = 30,

    [NativeName("SpvOpTypeOpaque")]
    TypeOpaque = 31,

    [NativeName("SpvOpTypePointer")]
    TypePointer = 32,

    [NativeName("SpvOpTypeFunction")]
    TypeFunction = 33,

    [NativeName("SpvOpTypeEvent")]
    TypeEvent = 34,

    [NativeName("SpvOpTypeDeviceEvent")]
    TypeDeviceEvent = 35,

    [NativeName("SpvOpTypeReserveId")]
    TypeReserveId = 36,

    [NativeName("SpvOpTypeQueue")]
    TypeQueue = 37,

    [NativeName("SpvOpTypePipe")]
    TypePipe = 38,

    [NativeName("SpvOpTypeForwardPointer")]
    TypeForwardPointer = 39,

    [NativeName("SpvOpConstantTrue")]
    ConstantTrue = 41,

    [NativeName("SpvOpConstantFalse")]
    ConstantFalse = 42,

    [NativeName("SpvOpConstant")]
    Constant = 43,

    [NativeName("SpvOpConstantComposite")]
    ConstantComposite = 44,

    [NativeName("SpvOpConstantSampler")]
    ConstantSampler = 45,

    [NativeName("SpvOpConstantNull")]
    ConstantNull = 46,

    [NativeName("SpvOpSpecConstantTrue")]
    SpecConstantTrue = 48,

    [NativeName("SpvOpSpecConstantFalse")]
    SpecConstantFalse = 49,

    [NativeName("SpvOpSpecConstant")]
    SpecConstant = 50,

    [NativeName("SpvOpSpecConstantComposite")]
    SpecConstantComposite = 51,

    [NativeName("SpvOpSpecConstantOp")]
    SpecConstantOp = 52,

    [NativeName("SpvOpFunction")]
    Function = 54,

    [NativeName("SpvOpFunctionParameter")]
    FunctionParameter = 55,

    [NativeName("SpvOpFunctionEnd")]
    FunctionEnd = 56,

    [NativeName("SpvOpFunctionCall")]
    FunctionCall = 57,

    [NativeName("SpvOpVariable")]
    Variable = 59,

    [NativeName("SpvOpImageTexelPointer")]
    ImageTexelPointer = 60,

    [NativeName("SpvOpLoad")]
    Load = 61,

    [NativeName("SpvOpStore")]
    Store = 62,

    [NativeName("SpvOpCopyMemory")]
    CopyMemory = 63,

    [NativeName("SpvOpCopyMemorySized")]
    CopyMemorySized = 64,

    [NativeName("SpvOpAccessChain")]
    AccessChain = 65,

    [NativeName("SpvOpInBoundsAccessChain")]
    InBoundsAccessChain = 66,

    [NativeName("SpvOpPtrAccessChain")]
    PtrAccessChain = 67,

    [NativeName("SpvOpArrayLength")]
    ArrayLength = 68,

    [NativeName("SpvOpGenericPtrMemSemantics")]
    GenericPtrMemSemantics = 69,

    [NativeName("SpvOpInBoundsPtrAccessChain")]
    InBoundsPtrAccessChain = 70,

    [NativeName("SpvOpDecorate")]
    Decorate = 71,

    [NativeName("SpvOpMemberDecorate")]
    MemberDecorate = 72,

    [NativeName("SpvOpDecorationGroup")]
    DecorationGroup = 73,

    [NativeName("SpvOpGroupDecorate")]
    GroupDecorate = 74,

    [NativeName("SpvOpGroupMemberDecorate")]
    GroupMemberDecorate = 75,

    [NativeName("SpvOpVectorExtractDynamic")]
    VectorExtractDynamic = 77,

    [NativeName("SpvOpVectorInsertDynamic")]
    VectorInsertDynamic = 78,

    [NativeName("SpvOpVectorShuffle")]
    VectorShuffle = 79,

    [NativeName("SpvOpCompositeConstruct")]
    CompositeConstruct = 80,

    [NativeName("SpvOpCompositeExtract")]
    CompositeExtract = 81,

    [NativeName("SpvOpCompositeInsert")]
    CompositeInsert = 82,

    [NativeName("SpvOpCopyObject")]
    CopyObject = 83,

    [NativeName("SpvOpTranspose")]
    Transpose = 84,

    [NativeName("SpvOpSampledImage")]
    SampledImage = 86,

    [NativeName("SpvOpImageSampleImplicitLod")]
    ImageSampleImplicitLod = 87,

    [NativeName("SpvOpImageSampleExplicitLod")]
    ImageSampleExplicitLod = 88,

    [NativeName("SpvOpImageSampleDrefImplicitLod")]
    ImageSampleDrefImplicitLod = 89,

    [NativeName("SpvOpImageSampleDrefExplicitLod")]
    ImageSampleDrefExplicitLod = 90,

    [NativeName("SpvOpImageSampleProjImplicitLod")]
    ImageSampleProjImplicitLod = 91,

    [NativeName("SpvOpImageSampleProjExplicitLod")]
    ImageSampleProjExplicitLod = 92,

    [NativeName("SpvOpImageSampleProjDrefImplicitLod")]
    ImageSampleProjDrefImplicitLod = 93,

    [NativeName("SpvOpImageSampleProjDrefExplicitLod")]
    ImageSampleProjDrefExplicitLod = 94,

    [NativeName("SpvOpImageFetch")]
    ImageFetch = 95,

    [NativeName("SpvOpImageGather")]
    ImageGather = 96,

    [NativeName("SpvOpImageDrefGather")]
    ImageDrefGather = 97,

    [NativeName("SpvOpImageRead")]
    ImageRead = 98,

    [NativeName("SpvOpImageWrite")]
    ImageWrite = 99,

    [NativeName("SpvOpImage")]
    Image = 100,

    [NativeName("SpvOpImageQueryFormat")]
    ImageQueryFormat = 101,

    [NativeName("SpvOpImageQueryOrder")]
    ImageQueryOrder = 102,

    [NativeName("SpvOpImageQuerySizeLod")]
    ImageQuerySizeLod = 103,

    [NativeName("SpvOpImageQuerySize")]
    ImageQuerySize = 104,

    [NativeName("SpvOpImageQueryLod")]
    ImageQueryLod = 105,

    [NativeName("SpvOpImageQueryLevels")]
    ImageQueryLevels = 106,

    [NativeName("SpvOpImageQuerySamples")]
    ImageQuerySamples = 107,

    [NativeName("SpvOpConvertFToU")]
    ConvertFToU = 109,

    [NativeName("SpvOpConvertFToS")]
    ConvertFToS = 110,

    [NativeName("SpvOpConvertSToF")]
    ConvertSToF = 111,

    [NativeName("SpvOpConvertUToF")]
    ConvertUToF = 112,

    [NativeName("SpvOpUConvert")]
    UConvert = 113,

    [NativeName("SpvOpSConvert")]
    SConvert = 114,

    [NativeName("SpvOpFConvert")]
    FConvert = 115,

    [NativeName("SpvOpQuantizeToF16")]
    QuantizeToF16 = 116,

    [NativeName("SpvOpConvertPtrToU")]
    ConvertPtrToU = 117,

    [NativeName("SpvOpSatConvertSToU")]
    SatConvertSToU = 118,

    [NativeName("SpvOpSatConvertUToS")]
    SatConvertUToS = 119,

    [NativeName("SpvOpConvertUToPtr")]
    ConvertUToPtr = 120,

    [NativeName("SpvOpPtrCastToGeneric")]
    PtrCastToGeneric = 121,

    [NativeName("SpvOpGenericCastToPtr")]
    GenericCastToPtr = 122,

    [NativeName("SpvOpGenericCastToPtrExplicit")]
    GenericCastToPtrExplicit = 123,

    [NativeName("SpvOpBitcast")]
    Bitcast = 124,

    [NativeName("SpvOpSNegate")]
    SNegate = 126,

    [NativeName("SpvOpFNegate")]
    FNegate = 127,

    [NativeName("SpvOpIAdd")]
    IAdd = 128,

    [NativeName("SpvOpFAdd")]
    FAdd = 129,

    [NativeName("SpvOpISub")]
    ISub = 130,

    [NativeName("SpvOpFSub")]
    FSub = 131,

    [NativeName("SpvOpIMul")]
    IMul = 132,

    [NativeName("SpvOpFMul")]
    FMul = 133,

    [NativeName("SpvOpUDiv")]
    UDiv = 134,

    [NativeName("SpvOpSDiv")]
    SDiv = 135,

    [NativeName("SpvOpFDiv")]
    FDiv = 136,

    [NativeName("SpvOpUMod")]
    UMod = 137,

    [NativeName("SpvOpSRem")]
    SRem = 138,

    [NativeName("SpvOpSMod")]
    SMod = 139,

    [NativeName("SpvOpFRem")]
    FRem = 140,

    [NativeName("SpvOpFMod")]
    FMod = 141,

    [NativeName("SpvOpVectorTimesScalar")]
    VectorTimesScalar = 142,

    [NativeName("SpvOpMatrixTimesScalar")]
    MatrixTimesScalar = 143,

    [NativeName("SpvOpVectorTimesMatrix")]
    VectorTimesMatrix = 144,

    [NativeName("SpvOpMatrixTimesVector")]
    MatrixTimesVector = 145,

    [NativeName("SpvOpMatrixTimesMatrix")]
    MatrixTimesMatrix = 146,

    [NativeName("SpvOpOuterProduct")]
    OuterProduct = 147,

    [NativeName("SpvOpDot")]
    Dot = 148,

    [NativeName("SpvOpIAddCarry")]
    IAddCarry = 149,

    [NativeName("SpvOpISubBorrow")]
    ISubBorrow = 150,

    [NativeName("SpvOpUMulExtended")]
    UMulExtended = 151,

    [NativeName("SpvOpSMulExtended")]
    SMulExtended = 152,

    [NativeName("SpvOpAny")]
    Any = 154,

    [NativeName("SpvOpAll")]
    All = 155,

    [NativeName("SpvOpIsNan")]
    IsNan = 156,

    [NativeName("SpvOpIsInf")]
    IsInf = 157,

    [NativeName("SpvOpIsFinite")]
    IsFinite = 158,

    [NativeName("SpvOpIsNormal")]
    IsNormal = 159,

    [NativeName("SpvOpSignBitSet")]
    SignBitSet = 160,

    [NativeName("SpvOpLessOrGreater")]
    LessOrGreater = 161,

    [NativeName("SpvOpOrdered")]
    Ordered = 162,

    [NativeName("SpvOpUnordered")]
    Unordered = 163,

    [NativeName("SpvOpLogicalEqual")]
    LogicalEqual = 164,

    [NativeName("SpvOpLogicalNotEqual")]
    LogicalNotEqual = 165,

    [NativeName("SpvOpLogicalOr")]
    LogicalOr = 166,

    [NativeName("SpvOpLogicalAnd")]
    LogicalAnd = 167,

    [NativeName("SpvOpLogicalNot")]
    LogicalNot = 168,

    [NativeName("SpvOpSelect")]
    Select = 169,

    [NativeName("SpvOpIEqual")]
    IEqual = 170,

    [NativeName("SpvOpINotEqual")]
    INotEqual = 171,

    [NativeName("SpvOpUGreaterThan")]
    UGreaterThan = 172,

    [NativeName("SpvOpSGreaterThan")]
    SGreaterThan = 173,

    [NativeName("SpvOpUGreaterThanEqual")]
    UGreaterThanEqual = 174,

    [NativeName("SpvOpSGreaterThanEqual")]
    SGreaterThanEqual = 175,

    [NativeName("SpvOpULessThan")]
    ULessThan = 176,

    [NativeName("SpvOpSLessThan")]
    SLessThan = 177,

    [NativeName("SpvOpULessThanEqual")]
    ULessThanEqual = 178,

    [NativeName("SpvOpSLessThanEqual")]
    SLessThanEqual = 179,

    [NativeName("SpvOpFOrdEqual")]
    FOrdEqual = 180,

    [NativeName("SpvOpFUnordEqual")]
    FUnordEqual = 181,

    [NativeName("SpvOpFOrdNotEqual")]
    FOrdNotEqual = 182,

    [NativeName("SpvOpFUnordNotEqual")]
    FUnordNotEqual = 183,

    [NativeName("SpvOpFOrdLessThan")]
    FOrdLessThan = 184,

    [NativeName("SpvOpFUnordLessThan")]
    FUnordLessThan = 185,

    [NativeName("SpvOpFOrdGreaterThan")]
    FOrdGreaterThan = 186,

    [NativeName("SpvOpFUnordGreaterThan")]
    FUnordGreaterThan = 187,

    [NativeName("SpvOpFOrdLessThanEqual")]
    FOrdLessThanEqual = 188,

    [NativeName("SpvOpFUnordLessThanEqual")]
    FUnordLessThanEqual = 189,

    [NativeName("SpvOpFOrdGreaterThanEqual")]
    FOrdGreaterThanEqual = 190,

    [NativeName("SpvOpFUnordGreaterThanEqual")]
    FUnordGreaterThanEqual = 191,

    [NativeName("SpvOpShiftRightLogical")]
    ShiftRightLogical = 194,

    [NativeName("SpvOpShiftRightArithmetic")]
    ShiftRightArithmetic = 195,

    [NativeName("SpvOpShiftLeftLogical")]
    ShiftLeftLogical = 196,

    [NativeName("SpvOpBitwiseOr")]
    BitwiseOr = 197,

    [NativeName("SpvOpBitwiseXor")]
    BitwiseXor = 198,

    [NativeName("SpvOpBitwiseAnd")]
    BitwiseAnd = 199,

    [NativeName("SpvOpNot")]
    Not = 200,

    [NativeName("SpvOpBitFieldInsert")]
    BitFieldInsert = 201,

    [NativeName("SpvOpBitFieldSExtract")]
    BitFieldSExtract = 202,

    [NativeName("SpvOpBitFieldUExtract")]
    BitFieldUExtract = 203,

    [NativeName("SpvOpBitReverse")]
    BitReverse = 204,

    [NativeName("SpvOpBitCount")]
    BitCount = 205,

    [NativeName("SpvOpDPdx")]
    DPdx = 207,

    [NativeName("SpvOpDPdy")]
    DPdy = 208,

    [NativeName("SpvOpFwidth")]
    Fwidth = 209,

    [NativeName("SpvOpDPdxFine")]
    DPdxFine = 210,

    [NativeName("SpvOpDPdyFine")]
    DPdyFine = 211,

    [NativeName("SpvOpFwidthFine")]
    FwidthFine = 212,

    [NativeName("SpvOpDPdxCoarse")]
    DPdxCoarse = 213,

    [NativeName("SpvOpDPdyCoarse")]
    DPdyCoarse = 214,

    [NativeName("SpvOpFwidthCoarse")]
    FwidthCoarse = 215,

    [NativeName("SpvOpEmitVertex")]
    EmitVertex = 218,

    [NativeName("SpvOpEndPrimitive")]
    EndPrimitive = 219,

    [NativeName("SpvOpEmitStreamVertex")]
    EmitStreamVertex = 220,

    [NativeName("SpvOpEndStreamPrimitive")]
    EndStreamPrimitive = 221,

    [NativeName("SpvOpControlBarrier")]
    ControlBarrier = 224,

    [NativeName("SpvOpMemoryBarrier")]
    MemoryBarrier = 225,

    [NativeName("SpvOpAtomicLoad")]
    AtomicLoad = 227,

    [NativeName("SpvOpAtomicStore")]
    AtomicStore = 228,

    [NativeName("SpvOpAtomicExchange")]
    AtomicExchange = 229,

    [NativeName("SpvOpAtomicCompareExchange")]
    AtomicCompareExchange = 230,

    [NativeName("SpvOpAtomicCompareExchangeWeak")]
    AtomicCompareExchangeWeak = 231,

    [NativeName("SpvOpAtomicIIncrement")]
    AtomicIIncrement = 232,

    [NativeName("SpvOpAtomicIDecrement")]
    AtomicIDecrement = 233,

    [NativeName("SpvOpAtomicIAdd")]
    AtomicIAdd = 234,

    [NativeName("SpvOpAtomicISub")]
    AtomicISub = 235,

    [NativeName("SpvOpAtomicSMin")]
    AtomicSMin = 236,

    [NativeName("SpvOpAtomicUMin")]
    AtomicUMin = 237,

    [NativeName("SpvOpAtomicSMax")]
    AtomicSMax = 238,

    [NativeName("SpvOpAtomicUMax")]
    AtomicUMax = 239,

    [NativeName("SpvOpAtomicAnd")]
    AtomicAnd = 240,

    [NativeName("SpvOpAtomicOr")]
    AtomicOr = 241,

    [NativeName("SpvOpAtomicXor")]
    AtomicXor = 242,

    [NativeName("SpvOpPhi")]
    Phi = 245,

    [NativeName("SpvOpLoopMerge")]
    LoopMerge = 246,

    [NativeName("SpvOpSelectionMerge")]
    SelectionMerge = 247,

    [NativeName("SpvOpLabel")]
    Label = 248,

    [NativeName("SpvOpBranch")]
    Branch = 249,

    [NativeName("SpvOpBranchConditional")]
    BranchConditional = 250,

    [NativeName("SpvOpSwitch")]
    Switch = 251,

    [NativeName("SpvOpKill")]
    Kill = 252,

    [NativeName("SpvOpReturn")]
    Return = 253,

    [NativeName("SpvOpReturnValue")]
    ReturnValue = 254,

    [NativeName("SpvOpUnreachable")]
    Unreachable = 255,

    [NativeName("SpvOpLifetimeStart")]
    LifetimeStart = 256,

    [NativeName("SpvOpLifetimeStop")]
    LifetimeStop = 257,

    [NativeName("SpvOpGroupAsyncCopy")]
    GroupAsyncCopy = 259,

    [NativeName("SpvOpGroupWaitEvents")]
    GroupWaitEvents = 260,

    [NativeName("SpvOpGroupAll")]
    GroupAll = 261,

    [NativeName("SpvOpGroupAny")]
    GroupAny = 262,

    [NativeName("SpvOpGroupBroadcast")]
    GroupBroadcast = 263,

    [NativeName("SpvOpGroupIAdd")]
    GroupIAdd = 264,

    [NativeName("SpvOpGroupFAdd")]
    GroupFAdd = 265,

    [NativeName("SpvOpGroupFMin")]
    GroupFMin = 266,

    [NativeName("SpvOpGroupUMin")]
    GroupUMin = 267,

    [NativeName("SpvOpGroupSMin")]
    GroupSMin = 268,

    [NativeName("SpvOpGroupFMax")]
    GroupFMax = 269,

    [NativeName("SpvOpGroupUMax")]
    GroupUMax = 270,

    [NativeName("SpvOpGroupSMax")]
    GroupSMax = 271,

    [NativeName("SpvOpReadPipe")]
    ReadPipe = 274,

    [NativeName("SpvOpWritePipe")]
    WritePipe = 275,

    [NativeName("SpvOpReservedReadPipe")]
    ReservedReadPipe = 276,

    [NativeName("SpvOpReservedWritePipe")]
    ReservedWritePipe = 277,

    [NativeName("SpvOpReserveReadPipePackets")]
    ReserveReadPipePackets = 278,

    [NativeName("SpvOpReserveWritePipePackets")]
    ReserveWritePipePackets = 279,

    [NativeName("SpvOpCommitReadPipe")]
    CommitReadPipe = 280,

    [NativeName("SpvOpCommitWritePipe")]
    CommitWritePipe = 281,

    [NativeName("SpvOpIsValidReserveId")]
    IsValidReserveId = 282,

    [NativeName("SpvOpGetNumPipePackets")]
    GetNumPipePackets = 283,

    [NativeName("SpvOpGetMaxPipePackets")]
    GetMaxPipePackets = 284,

    [NativeName("SpvOpGroupReserveReadPipePackets")]
    GroupReserveReadPipePackets = 285,

    [NativeName("SpvOpGroupReserveWritePipePackets")]
    GroupReserveWritePipePackets = 286,

    [NativeName("SpvOpGroupCommitReadPipe")]
    GroupCommitReadPipe = 287,

    [NativeName("SpvOpGroupCommitWritePipe")]
    GroupCommitWritePipe = 288,

    [NativeName("SpvOpEnqueueMarker")]
    EnqueueMarker = 291,

    [NativeName("SpvOpEnqueueKernel")]
    EnqueueKernel = 292,

    [NativeName("SpvOpGetKernelNDrangeSubGroupCount")]
    GetKernelNDrangeSubGroupCount = 293,

    [NativeName("SpvOpGetKernelNDrangeMaxSubGroupSize")]
    GetKernelNDrangeMaxSubGroupSize = 294,

    [NativeName("SpvOpGetKernelWorkGroupSize")]
    GetKernelWorkGroupSize = 295,

    [NativeName("SpvOpGetKernelPreferredWorkGroupSizeMultiple")]
    GetKernelPreferredWorkGroupSizeMultiple = 296,

    [NativeName("SpvOpRetainEvent")]
    RetainEvent = 297,

    [NativeName("SpvOpReleaseEvent")]
    ReleaseEvent = 298,

    [NativeName("SpvOpCreateUserEvent")]
    CreateUserEvent = 299,

    [NativeName("SpvOpIsValidEvent")]
    IsValidEvent = 300,

    [NativeName("SpvOpSetUserEventStatus")]
    SetUserEventStatus = 301,

    [NativeName("SpvOpCaptureEventProfilingInfo")]
    CaptureEventProfilingInfo = 302,

    [NativeName("SpvOpGetDefaultQueue")]
    GetDefaultQueue = 303,

    [NativeName("SpvOpBuildNDRange")]
    BuildNDRange = 304,

    [NativeName("SpvOpImageSparseSampleImplicitLod")]
    ImageSparseSampleImplicitLod = 305,

    [NativeName("SpvOpImageSparseSampleExplicitLod")]
    ImageSparseSampleExplicitLod = 306,

    [NativeName("SpvOpImageSparseSampleDrefImplicitLod")]
    ImageSparseSampleDrefImplicitLod = 307,

    [NativeName("SpvOpImageSparseSampleDrefExplicitLod")]
    ImageSparseSampleDrefExplicitLod = 308,

    [NativeName("SpvOpImageSparseSampleProjImplicitLod")]
    ImageSparseSampleProjImplicitLod = 309,

    [NativeName("SpvOpImageSparseSampleProjExplicitLod")]
    ImageSparseSampleProjExplicitLod = 310,

    [NativeName("SpvOpImageSparseSampleProjDrefImplicitLod")]
    ImageSparseSampleProjDrefImplicitLod = 311,

    [NativeName("SpvOpImageSparseSampleProjDrefExplicitLod")]
    ImageSparseSampleProjDrefExplicitLod = 312,

    [NativeName("SpvOpImageSparseFetch")]
    ImageSparseFetch = 313,

    [NativeName("SpvOpImageSparseGather")]
    ImageSparseGather = 314,

    [NativeName("SpvOpImageSparseDrefGather")]
    ImageSparseDrefGather = 315,

    [NativeName("SpvOpImageSparseTexelsResident")]
    ImageSparseTexelsResident = 316,

    [NativeName("SpvOpNoLine")]
    NoLine = 317,

    [NativeName("SpvOpAtomicFlagTestAndSet")]
    AtomicFlagTestAndSet = 318,

    [NativeName("SpvOpAtomicFlagClear")]
    AtomicFlagClear = 319,

    [NativeName("SpvOpImageSparseRead")]
    ImageSparseRead = 320,

    [NativeName("SpvOpSizeOf")]
    SizeOf = 321,

    [NativeName("SpvOpTypePipeStorage")]
    TypePipeStorage = 322,

    [NativeName("SpvOpConstantPipeStorage")]
    ConstantPipeStorage = 323,

    [NativeName("SpvOpCreatePipeFromPipeStorage")]
    CreatePipeFromPipeStorage = 324,

    [NativeName("SpvOpGetKernelLocalSizeForSubgroupCount")]
    GetKernelLocalSizeForSubgroupCount = 325,

    [NativeName("SpvOpGetKernelMaxNumSubgroups")]
    GetKernelMaxNumSubgroups = 326,

    [NativeName("SpvOpTypeNamedBarrier")]
    TypeNamedBarrier = 327,

    [NativeName("SpvOpNamedBarrierInitialize")]
    NamedBarrierInitialize = 328,

    [NativeName("SpvOpMemoryNamedBarrier")]
    MemoryNamedBarrier = 329,

    [NativeName("SpvOpModuleProcessed")]
    ModuleProcessed = 330,

    [NativeName("SpvOpExecutionModeId")]
    ExecutionModeId = 331,

    [NativeName("SpvOpDecorateId")]
    DecorateId = 332,

    [NativeName("SpvOpGroupNonUniformElect")]
    GroupNonUniformElect = 333,

    [NativeName("SpvOpGroupNonUniformAll")]
    GroupNonUniformAll = 334,

    [NativeName("SpvOpGroupNonUniformAny")]
    GroupNonUniformAny = 335,

    [NativeName("SpvOpGroupNonUniformAllEqual")]
    GroupNonUniformAllEqual = 336,

    [NativeName("SpvOpGroupNonUniformBroadcast")]
    GroupNonUniformBroadcast = 337,

    [NativeName("SpvOpGroupNonUniformBroadcastFirst")]
    GroupNonUniformBroadcastFirst = 338,

    [NativeName("SpvOpGroupNonUniformBallot")]
    GroupNonUniformBallot = 339,

    [NativeName("SpvOpGroupNonUniformInverseBallot")]
    GroupNonUniformInverseBallot = 340,

    [NativeName("SpvOpGroupNonUniformBallotBitExtract")]
    GroupNonUniformBallotBitExtract = 341,

    [NativeName("SpvOpGroupNonUniformBallotBitCount")]
    GroupNonUniformBallotBitCount = 342,

    [NativeName("SpvOpGroupNonUniformBallotFindLSB")]
    GroupNonUniformBallotFindLsb = 343,

    [NativeName("SpvOpGroupNonUniformBallotFindMSB")]
    GroupNonUniformBallotFindMsb = 344,

    [NativeName("SpvOpGroupNonUniformShuffle")]
    GroupNonUniformShuffle = 345,

    [NativeName("SpvOpGroupNonUniformShuffleXor")]
    GroupNonUniformShuffleXor = 346,

    [NativeName("SpvOpGroupNonUniformShuffleUp")]
    GroupNonUniformShuffleUp = 347,

    [NativeName("SpvOpGroupNonUniformShuffleDown")]
    GroupNonUniformShuffleDown = 348,

    [NativeName("SpvOpGroupNonUniformIAdd")]
    GroupNonUniformIAdd = 349,

    [NativeName("SpvOpGroupNonUniformFAdd")]
    GroupNonUniformFAdd = 350,

    [NativeName("SpvOpGroupNonUniformIMul")]
    GroupNonUniformIMul = 351,

    [NativeName("SpvOpGroupNonUniformFMul")]
    GroupNonUniformFMul = 352,

    [NativeName("SpvOpGroupNonUniformSMin")]
    GroupNonUniformSMin = 353,

    [NativeName("SpvOpGroupNonUniformUMin")]
    GroupNonUniformUMin = 354,

    [NativeName("SpvOpGroupNonUniformFMin")]
    GroupNonUniformFMin = 355,

    [NativeName("SpvOpGroupNonUniformSMax")]
    GroupNonUniformSMax = 356,

    [NativeName("SpvOpGroupNonUniformUMax")]
    GroupNonUniformUMax = 357,

    [NativeName("SpvOpGroupNonUniformFMax")]
    GroupNonUniformFMax = 358,

    [NativeName("SpvOpGroupNonUniformBitwiseAnd")]
    GroupNonUniformBitwiseAnd = 359,

    [NativeName("SpvOpGroupNonUniformBitwiseOr")]
    GroupNonUniformBitwiseOr = 360,

    [NativeName("SpvOpGroupNonUniformBitwiseXor")]
    GroupNonUniformBitwiseXor = 361,

    [NativeName("SpvOpGroupNonUniformLogicalAnd")]
    GroupNonUniformLogicalAnd = 362,

    [NativeName("SpvOpGroupNonUniformLogicalOr")]
    GroupNonUniformLogicalOr = 363,

    [NativeName("SpvOpGroupNonUniformLogicalXor")]
    GroupNonUniformLogicalXor = 364,

    [NativeName("SpvOpGroupNonUniformQuadBroadcast")]
    GroupNonUniformQuadBroadcast = 365,

    [NativeName("SpvOpGroupNonUniformQuadSwap")]
    GroupNonUniformQuadSwap = 366,

    [NativeName("SpvOpCopyLogical")]
    CopyLogical = 400,

    [NativeName("SpvOpPtrEqual")]
    PtrEqual = 401,

    [NativeName("SpvOpPtrNotEqual")]
    PtrNotEqual = 402,

    [NativeName("SpvOpPtrDiff")]
    PtrDiff = 403,

    [NativeName("SpvOpColorAttachmentReadEXT")]
    ColorAttachmentReadEXT = 4160,

    [NativeName("SpvOpDepthAttachmentReadEXT")]
    DepthAttachmentReadEXT = 4161,

    [NativeName("SpvOpStencilAttachmentReadEXT")]
    StencilAttachmentReadEXT = 4162,

    [NativeName("SpvOpTypeTensorARM")]
    TypeTensorARM = 4163,

    [NativeName("SpvOpTensorReadARM")]
    TensorReadARM = 4164,

    [NativeName("SpvOpTensorWriteARM")]
    TensorWriteARM = 4165,

    [NativeName("SpvOpTensorQuerySizeARM")]
    TensorQuerySizeARM = 4166,

    [NativeName("SpvOpGraphConstantARM")]
    GraphConstantARM = 4181,

    [NativeName("SpvOpGraphEntryPointARM")]
    GraphEntryPointARM = 4182,

    [NativeName("SpvOpGraphARM")]
    GraphARM = 4183,

    [NativeName("SpvOpGraphInputARM")]
    GraphInputARM = 4184,

    [NativeName("SpvOpGraphSetOutputARM")]
    GraphSetOutputARM = 4185,

    [NativeName("SpvOpGraphEndARM")]
    GraphEndARM = 4186,

    [NativeName("SpvOpTypeGraphARM")]
    TypeGraphARM = 4190,

    [NativeName("SpvOpBitcastExtractEXT")]
    BitcastExtractEXT = 4195,

    [NativeName("SpvOpTerminateInvocation")]
    TerminateInvocation = 4416,

    [NativeName("SpvOpTypeUntypedPointerKHR")]
    TypeUntypedPointerKHR = 4417,

    [NativeName("SpvOpUntypedVariableKHR")]
    UntypedVariableKHR = 4418,

    [NativeName("SpvOpUntypedAccessChainKHR")]
    UntypedAccessChainKHR = 4419,

    [NativeName("SpvOpUntypedInBoundsAccessChainKHR")]
    UntypedInBoundsAccessChainKHR = 4420,

    [NativeName("SpvOpSubgroupBallotKHR")]
    SubgroupBallotKHR = 4421,

    [NativeName("SpvOpSubgroupFirstInvocationKHR")]
    SubgroupFirstInvocationKHR = 4422,

    [NativeName("SpvOpUntypedPtrAccessChainKHR")]
    UntypedPtrAccessChainKHR = 4423,

    [NativeName("SpvOpUntypedInBoundsPtrAccessChainKHR")]
    UntypedInBoundsPtrAccessChainKHR = 4424,

    [NativeName("SpvOpUntypedArrayLengthKHR")]
    UntypedArrayLengthKHR = 4425,

    [NativeName("SpvOpUntypedPrefetchKHR")]
    UntypedPrefetchKHR = 4426,

    [NativeName("SpvOpFmaKHR")]
    FmaKHR = 4427,

    [NativeName("SpvOpSubgroupAllKHR")]
    SubgroupAllKHR = 4428,

    [NativeName("SpvOpSubgroupAnyKHR")]
    SubgroupAnyKHR = 4429,

    [NativeName("SpvOpSubgroupAllEqualKHR")]
    SubgroupAllEqualKHR = 4430,

    [NativeName("SpvOpGroupNonUniformRotateKHR")]
    GroupNonUniformRotateKHR = 4431,

    [NativeName("SpvOpSubgroupReadInvocationKHR")]
    SubgroupReadInvocationKHR = 4432,

    [NativeName("SpvOpExtInstWithForwardRefsKHR")]
    ExtInstWithForwardRefsKHR = 4433,

    [NativeName("SpvOpUntypedGroupAsyncCopyKHR")]
    UntypedGroupAsyncCopyKHR = 4434,

    [NativeName("SpvOpTraceRayKHR")]
    TraceRayKHR = 4445,

    [NativeName("SpvOpExecuteCallableKHR")]
    ExecuteCallableKHR = 4446,

    [NativeName("SpvOpConvertUToAccelerationStructureKHR")]
    ConvertUToAccelerationStructureKHR = 4447,

    [NativeName("SpvOpIgnoreIntersectionKHR")]
    IgnoreIntersectionKHR = 4448,

    [NativeName("SpvOpTerminateRayKHR")]
    TerminateRayKHR = 4449,

    [NativeName("SpvOpSDot")]
    SDot = 4450,

    [NativeName("SpvOpSDotKHR")]
    SDotKHR = 4450,

    [NativeName("SpvOpUDot")]
    UDot = 4451,

    [NativeName("SpvOpUDotKHR")]
    UDotKHR = 4451,

    [NativeName("SpvOpSUDot")]
    SUDot = 4452,

    [NativeName("SpvOpSUDotKHR")]
    SUDotKHR = 4452,

    [NativeName("SpvOpSDotAccSat")]
    SDotAccSat = 4453,

    [NativeName("SpvOpSDotAccSatKHR")]
    SDotAccSatKHR = 4453,

    [NativeName("SpvOpUDotAccSat")]
    UDotAccSat = 4454,

    [NativeName("SpvOpUDotAccSatKHR")]
    UDotAccSatKHR = 4454,

    [NativeName("SpvOpSUDotAccSat")]
    SUDotAccSat = 4455,

    [NativeName("SpvOpSUDotAccSatKHR")]
    SUDotAccSatKHR = 4455,

    [NativeName("SpvOpTypeCooperativeMatrixKHR")]
    TypeCooperativeMatrixKHR = 4456,

    [NativeName("SpvOpCooperativeMatrixLoadKHR")]
    CooperativeMatrixLoadKHR = 4457,

    [NativeName("SpvOpCooperativeMatrixStoreKHR")]
    CooperativeMatrixStoreKHR = 4458,

    [NativeName("SpvOpCooperativeMatrixMulAddKHR")]
    CooperativeMatrixMulAddKHR = 4459,

    [NativeName("SpvOpCooperativeMatrixLengthKHR")]
    CooperativeMatrixLengthKHR = 4460,

    [NativeName("SpvOpConstantCompositeReplicateEXT")]
    ConstantCompositeReplicateEXT = 4461,

    [NativeName("SpvOpSpecConstantCompositeReplicateEXT")]
    SpecConstantCompositeReplicateEXT = 4462,

    [NativeName("SpvOpCompositeConstructReplicateEXT")]
    CompositeConstructReplicateEXT = 4463,

    [NativeName("SpvOpTypeRayQueryKHR")]
    TypeRayQueryKHR = 4472,

    [NativeName("SpvOpRayQueryInitializeKHR")]
    RayQueryInitializeKHR = 4473,

    [NativeName("SpvOpRayQueryTerminateKHR")]
    RayQueryTerminateKHR = 4474,

    [NativeName("SpvOpRayQueryGenerateIntersectionKHR")]
    RayQueryGenerateIntersectionKHR = 4475,

    [NativeName("SpvOpRayQueryConfirmIntersectionKHR")]
    RayQueryConfirmIntersectionKHR = 4476,

    [NativeName("SpvOpRayQueryProceedKHR")]
    RayQueryProceedKHR = 4477,

    [NativeName("SpvOpRayQueryGetIntersectionTypeKHR")]
    RayQueryGetIntersectionTypeKHR = 4479,

    [NativeName("SpvOpImageSampleWeightedQCOM")]
    ImageSampleWeightedQCOM = 4480,

    [NativeName("SpvOpImageBoxFilterQCOM")]
    ImageBoxFilterQCOM = 4481,

    [NativeName("SpvOpImageBlockMatchSSDQCOM")]
    ImageBlockMatchSsdQCOM = 4482,

    [NativeName("SpvOpImageBlockMatchSADQCOM")]
    ImageBlockMatchSadQCOM = 4483,

    [NativeName("SpvOpBitCastArrayQCOM")]
    BitCastArrayQCOM = 4497,

    [NativeName("SpvOpImageBlockMatchWindowSSDQCOM")]
    ImageBlockMatchWindowSsdQCOM = 4500,

    [NativeName("SpvOpImageBlockMatchWindowSADQCOM")]
    ImageBlockMatchWindowSadQCOM = 4501,

    [NativeName("SpvOpImageBlockMatchGatherSSDQCOM")]
    ImageBlockMatchGatherSsdQCOM = 4502,

    [NativeName("SpvOpImageBlockMatchGatherSADQCOM")]
    ImageBlockMatchGatherSadQCOM = 4503,

    [NativeName("SpvOpBFloat16MulAddQCOM")]
    BFloat16MulAddQCOM = 4505,

    [NativeName("SpvOpCompositeConstructCoopMatQCOM")]
    CompositeConstructCoopMatQCOM = 4540,

    [NativeName("SpvOpCompositeExtractCoopMatQCOM")]
    CompositeExtractCoopMatQCOM = 4541,

    [NativeName("SpvOpExtractSubArrayQCOM")]
    ExtractSubArrayQCOM = 4542,

    [NativeName("SpvOpImageGatherQCOM")]
    ImageGatherQCOM = 4545,

    [NativeName("SpvOpGroupIAddNonUniformAMD")]
    GroupIAddNonUniformAMD = 5000,

    [NativeName("SpvOpGroupFAddNonUniformAMD")]
    GroupFAddNonUniformAMD = 5001,

    [NativeName("SpvOpGroupFMinNonUniformAMD")]
    GroupFMinNonUniformAMD = 5002,

    [NativeName("SpvOpGroupUMinNonUniformAMD")]
    GroupUMinNonUniformAMD = 5003,

    [NativeName("SpvOpGroupSMinNonUniformAMD")]
    GroupSMinNonUniformAMD = 5004,

    [NativeName("SpvOpGroupFMaxNonUniformAMD")]
    GroupFMaxNonUniformAMD = 5005,

    [NativeName("SpvOpGroupUMaxNonUniformAMD")]
    GroupUMaxNonUniformAMD = 5006,

    [NativeName("SpvOpGroupSMaxNonUniformAMD")]
    GroupSMaxNonUniformAMD = 5007,

    [NativeName("SpvOpFragmentMaskFetchAMD")]
    FragmentMaskFetchAMD = 5011,

    [NativeName("SpvOpFragmentFetchAMD")]
    FragmentFetchAMD = 5012,

    [NativeName("SpvOpReadClockKHR")]
    ReadClockKHR = 5056,

    [NativeName("SpvOpAllocateNodePayloadsAMDX")]
    AllocateNodePayloadsAMDX = 5074,

    [NativeName("SpvOpEnqueueNodePayloadsAMDX")]
    EnqueueNodePayloadsAMDX = 5075,

    [NativeName("SpvOpTypeNodePayloadArrayAMDX")]
    TypeNodePayloadArrayAMDX = 5076,

    [NativeName("SpvOpFinishWritingNodePayloadAMDX")]
    FinishWritingNodePayloadAMDX = 5078,

    [NativeName("SpvOpNodePayloadArrayLengthAMDX")]
    NodePayloadArrayLengthAMDX = 5090,

    [NativeName("SpvOpIsNodePayloadValidAMDX")]
    IsNodePayloadValidAMDX = 5101,

    [NativeName("SpvOpConstantStringAMDX")]
    ConstantStringAMDX = 5103,

    [NativeName("SpvOpSpecConstantStringAMDX")]
    SpecConstantStringAMDX = 5104,

    [NativeName("SpvOpGroupNonUniformQuadAllKHR")]
    GroupNonUniformQuadAllKHR = 5110,

    [NativeName("SpvOpGroupNonUniformQuadAnyKHR")]
    GroupNonUniformQuadAnyKHR = 5111,

    [NativeName("SpvOpTypeBufferEXT")]
    TypeBufferEXT = 5115,

    [NativeName("SpvOpBufferPointerEXT")]
    BufferPointerEXT = 5119,

    [NativeName("SpvOpAbortKHR")]
    AbortKHR = 5121,

    [NativeName("SpvOpUntypedImageTexelPointerEXT")]
    UntypedImageTexelPointerEXT = 5126,

    [NativeName("SpvOpMemberDecorateIdEXT")]
    MemberDecorateIdEXT = 5127,

    [NativeName("SpvOpConstantSizeOfEXT")]
    ConstantSizeOfEXT = 5129,

    [NativeName("SpvOpConstantDataKHR")]
    ConstantDataKHR = 5147,

    [NativeName("SpvOpSpecConstantDataKHR")]
    SpecConstantDataKHR = 5148,

    [NativeName("SpvOpPoisonKHR")]
    PoisonKHR = 5158,

    [NativeName("SpvOpFreezeKHR")]
    FreezeKHR = 5159,

    [NativeName("SpvOpGetInstanceCustomIndexAtLevelAMDX")]
    GetInstanceCustomIndexAtLevelAMDX = 5193,

    [NativeName("SpvOpGetInstanceIdAtLevelAMDX")]
    GetInstanceIdAtLevelAMDX = 5194,

    [NativeName("SpvOpGetObjectToWorldAtLevelAMDX")]
    GetObjectToWorldAtLevelAMDX = 5195,

    [NativeName("SpvOpGetWorldToObjectAtLevelAMDX")]
    GetWorldToObjectAtLevelAMDX = 5196,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceLevelAMDX")]
    RayQueryGetIntersectionInstanceLevelAMDX = 5197,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceCustomIndexAtLevelAMDX")]
    RayQueryGetIntersectionInstanceCustomIndexAtLevelAMDX = 5198,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceIdAtLevelAMDX")]
    RayQueryGetIntersectionInstanceIdAtLevelAMDX = 5199,

    [NativeName("SpvOpRayQueryGetIntersectionObjectToWorldAtLevelAMDX")]
    RayQueryGetIntersectionObjectToWorldAtLevelAMDX = 5200,

    [NativeName("SpvOpRayQueryGetIntersectionWorldToObjectAtLevelAMDX")]
    RayQueryGetIntersectionWorldToObjectAtLevelAMDX = 5201,

    [NativeName("SpvOpHitObjectRecordHitMotionNV")]
    HitObjectRecordHitMotionNV = 5249,

    [NativeName("SpvOpHitObjectRecordHitWithIndexMotionNV")]
    HitObjectRecordHitWithIndexMotionNV = 5250,

    [NativeName("SpvOpHitObjectRecordMissMotionNV")]
    HitObjectRecordMissMotionNV = 5251,

    [NativeName("SpvOpHitObjectGetWorldToObjectNV")]
    HitObjectGetWorldToObjectNV = 5252,

    [NativeName("SpvOpHitObjectGetObjectToWorldNV")]
    HitObjectGetObjectToWorldNV = 5253,

    [NativeName("SpvOpHitObjectGetObjectRayDirectionNV")]
    HitObjectGetObjectRayDirectionNV = 5254,

    [NativeName("SpvOpHitObjectGetObjectRayOriginNV")]
    HitObjectGetObjectRayOriginNV = 5255,

    [NativeName("SpvOpHitObjectTraceRayMotionNV")]
    HitObjectTraceRayMotionNV = 5256,

    [NativeName("SpvOpHitObjectGetShaderRecordBufferHandleNV")]
    HitObjectGetShaderRecordBufferHandleNV = 5257,

    [NativeName("SpvOpHitObjectGetShaderBindingTableRecordIndexNV")]
    HitObjectGetShaderBindingTableRecordIndexNV = 5258,

    [NativeName("SpvOpHitObjectRecordEmptyNV")]
    HitObjectRecordEmptyNV = 5259,

    [NativeName("SpvOpHitObjectTraceRayNV")]
    HitObjectTraceRayNV = 5260,

    [NativeName("SpvOpHitObjectRecordHitNV")]
    HitObjectRecordHitNV = 5261,

    [NativeName("SpvOpHitObjectRecordHitWithIndexNV")]
    HitObjectRecordHitWithIndexNV = 5262,

    [NativeName("SpvOpHitObjectRecordMissNV")]
    HitObjectRecordMissNV = 5263,

    [NativeName("SpvOpHitObjectExecuteShaderNV")]
    HitObjectExecuteShaderNV = 5264,

    [NativeName("SpvOpHitObjectGetCurrentTimeNV")]
    HitObjectGetCurrentTimeNV = 5265,

    [NativeName("SpvOpHitObjectGetAttributesNV")]
    HitObjectGetAttributesNV = 5266,

    [NativeName("SpvOpHitObjectGetHitKindNV")]
    HitObjectGetHitKindNV = 5267,

    [NativeName("SpvOpHitObjectGetPrimitiveIndexNV")]
    HitObjectGetPrimitiveIndexNV = 5268,

    [NativeName("SpvOpHitObjectGetGeometryIndexNV")]
    HitObjectGetGeometryIndexNV = 5269,

    [NativeName("SpvOpHitObjectGetInstanceIdNV")]
    HitObjectGetInstanceIdNV = 5270,

    [NativeName("SpvOpHitObjectGetInstanceCustomIndexNV")]
    HitObjectGetInstanceCustomIndexNV = 5271,

    [NativeName("SpvOpHitObjectGetWorldRayDirectionNV")]
    HitObjectGetWorldRayDirectionNV = 5272,

    [NativeName("SpvOpHitObjectGetWorldRayOriginNV")]
    HitObjectGetWorldRayOriginNV = 5273,

    [NativeName("SpvOpHitObjectGetRayTMaxNV")]
    HitObjectGetRayTMaxNV = 5274,

    [NativeName("SpvOpHitObjectGetRayTMinNV")]
    HitObjectGetRayTMinNV = 5275,

    [NativeName("SpvOpHitObjectIsEmptyNV")]
    HitObjectIsEmptyNV = 5276,

    [NativeName("SpvOpHitObjectIsHitNV")]
    HitObjectIsHitNV = 5277,

    [NativeName("SpvOpHitObjectIsMissNV")]
    HitObjectIsMissNV = 5278,

    [NativeName("SpvOpReorderThreadWithHitObjectNV")]
    ReorderThreadWithHitObjectNV = 5279,

    [NativeName("SpvOpReorderThreadWithHintNV")]
    ReorderThreadWithHintNV = 5280,

    [NativeName("SpvOpTypeHitObjectNV")]
    TypeHitObjectNV = 5281,

    [NativeName("SpvOpImageSampleFootprintNV")]
    ImageSampleFootprintNV = 5283,

    [NativeName("SpvOpTypeCooperativeVectorNV")]
    TypeCooperativeVectorNV = 5288,

    [NativeName("SpvOpTypeVectorIdEXT")]
    TypeVectorIdEXT = 5288,

    [NativeName("SpvOpCooperativeVectorMatrixMulNV")]
    CooperativeVectorMatrixMulNV = 5289,

    [NativeName("SpvOpCooperativeVectorOuterProductAccumulateNV")]
    CooperativeVectorOuterProductAccumulateNV = 5290,

    [NativeName("SpvOpCooperativeVectorReduceSumAccumulateNV")]
    CooperativeVectorReduceSumAccumulateNV = 5291,

    [NativeName("SpvOpCooperativeVectorMatrixMulAddNV")]
    CooperativeVectorMatrixMulAddNV = 5292,

    [NativeName("SpvOpCooperativeMatrixConvertNV")]
    CooperativeMatrixConvertNV = 5293,

    [NativeName("SpvOpCooperativeMatrixConvertUseEXT")]
    CooperativeMatrixConvertUseEXT = 5293,

    [NativeName("SpvOpEmitMeshTasksEXT")]
    EmitMeshTasksEXT = 5294,

    [NativeName("SpvOpSetMeshOutputsEXT")]
    SetMeshOutputsEXT = 5295,

    [NativeName("SpvOpGroupNonUniformPartitionEXT")]
    GroupNonUniformPartitionEXT = 5296,

    [NativeName("SpvOpGroupNonUniformPartitionNV")]
    GroupNonUniformPartitionNV = 5296,

    [NativeName("SpvOpWritePackedPrimitiveIndices4x8NV")]
    WritePackedPrimitiveIndices4x8NV = 5299,

    [NativeName("SpvOpFetchMicroTriangleVertexPositionNV")]
    FetchMicroTriangleVertexPositionNV = 5300,

    [NativeName("SpvOpFetchMicroTriangleVertexBarycentricNV")]
    FetchMicroTriangleVertexBarycentricNV = 5301,

    [NativeName("SpvOpCooperativeVectorLoadNV")]
    CooperativeVectorLoadNV = 5302,

    [NativeName("SpvOpCooperativeVectorStoreNV")]
    CooperativeVectorStoreNV = 5303,

    [NativeName("SpvOpHitObjectRecordFromQueryEXT")]
    HitObjectRecordFromQueryEXT = 5304,

    [NativeName("SpvOpHitObjectRecordMissEXT")]
    HitObjectRecordMissEXT = 5305,

    [NativeName("SpvOpHitObjectRecordMissMotionEXT")]
    HitObjectRecordMissMotionEXT = 5306,

    [NativeName("SpvOpHitObjectGetIntersectionTriangleVertexPositionsEXT")]
    HitObjectGetIntersectionTriangleVertexPositionsEXT = 5307,

    [NativeName("SpvOpHitObjectGetRayFlagsEXT")]
    HitObjectGetRayFlagsEXT = 5308,

    [NativeName("SpvOpHitObjectSetShaderBindingTableRecordIndexEXT")]
    HitObjectSetShaderBindingTableRecordIndexEXT = 5309,

    [NativeName("SpvOpHitObjectReorderExecuteShaderEXT")]
    HitObjectReorderExecuteShaderEXT = 5310,

    [NativeName("SpvOpHitObjectTraceReorderExecuteEXT")]
    HitObjectTraceReorderExecuteEXT = 5311,

    [NativeName("SpvOpHitObjectTraceMotionReorderExecuteEXT")]
    HitObjectTraceMotionReorderExecuteEXT = 5312,

    [NativeName("SpvOpTypeHitObjectEXT")]
    TypeHitObjectEXT = 5313,

    [NativeName("SpvOpReorderThreadWithHintEXT")]
    ReorderThreadWithHintEXT = 5314,

    [NativeName("SpvOpReorderThreadWithHitObjectEXT")]
    ReorderThreadWithHitObjectEXT = 5315,

    [NativeName("SpvOpHitObjectTraceRayEXT")]
    HitObjectTraceRayEXT = 5316,

    [NativeName("SpvOpHitObjectTraceRayMotionEXT")]
    HitObjectTraceRayMotionEXT = 5317,

    [NativeName("SpvOpHitObjectRecordEmptyEXT")]
    HitObjectRecordEmptyEXT = 5318,

    [NativeName("SpvOpHitObjectExecuteShaderEXT")]
    HitObjectExecuteShaderEXT = 5319,

    [NativeName("SpvOpHitObjectGetCurrentTimeEXT")]
    HitObjectGetCurrentTimeEXT = 5320,

    [NativeName("SpvOpHitObjectGetAttributesEXT")]
    HitObjectGetAttributesEXT = 5321,

    [NativeName("SpvOpHitObjectGetHitKindEXT")]
    HitObjectGetHitKindEXT = 5322,

    [NativeName("SpvOpHitObjectGetPrimitiveIndexEXT")]
    HitObjectGetPrimitiveIndexEXT = 5323,

    [NativeName("SpvOpHitObjectGetGeometryIndexEXT")]
    HitObjectGetGeometryIndexEXT = 5324,

    [NativeName("SpvOpHitObjectGetInstanceIdEXT")]
    HitObjectGetInstanceIdEXT = 5325,

    [NativeName("SpvOpHitObjectGetInstanceCustomIndexEXT")]
    HitObjectGetInstanceCustomIndexEXT = 5326,

    [NativeName("SpvOpHitObjectGetObjectRayOriginEXT")]
    HitObjectGetObjectRayOriginEXT = 5327,

    [NativeName("SpvOpHitObjectGetObjectRayDirectionEXT")]
    HitObjectGetObjectRayDirectionEXT = 5328,

    [NativeName("SpvOpHitObjectGetWorldRayDirectionEXT")]
    HitObjectGetWorldRayDirectionEXT = 5329,

    [NativeName("SpvOpHitObjectGetWorldRayOriginEXT")]
    HitObjectGetWorldRayOriginEXT = 5330,

    [NativeName("SpvOpHitObjectGetObjectToWorldEXT")]
    HitObjectGetObjectToWorldEXT = 5331,

    [NativeName("SpvOpHitObjectGetWorldToObjectEXT")]
    HitObjectGetWorldToObjectEXT = 5332,

    [NativeName("SpvOpHitObjectGetRayTMaxEXT")]
    HitObjectGetRayTMaxEXT = 5333,

    [NativeName("SpvOpReportIntersectionKHR")]
    ReportIntersectionKHR = 5334,

    [NativeName("SpvOpReportIntersectionNV")]
    ReportIntersectionNV = 5334,

    [NativeName("SpvOpIgnoreIntersectionNV")]
    IgnoreIntersectionNV = 5335,

    [NativeName("SpvOpTerminateRayNV")]
    TerminateRayNV = 5336,

    [NativeName("SpvOpTraceNV")]
    TraceNV = 5337,

    [NativeName("SpvOpTraceMotionNV")]
    TraceMotionNV = 5338,

    [NativeName("SpvOpTraceRayMotionNV")]
    TraceRayMotionNV = 5339,

    [NativeName("SpvOpRayQueryGetIntersectionTriangleVertexPositionsKHR")]
    RayQueryGetIntersectionTriangleVertexPositionsKHR = 5340,

    [NativeName("SpvOpTypeAccelerationStructureKHR")]
    TypeAccelerationStructureKHR = 5341,

    [NativeName("SpvOpTypeAccelerationStructureNV")]
    TypeAccelerationStructureNV = 5341,

    [NativeName("SpvOpExecuteCallableNV")]
    ExecuteCallableNV = 5344,

    [NativeName("SpvOpRayQueryGetClusterIdNV")]
    RayQueryGetClusterIdNV = 5345,

    [NativeName("SpvOpRayQueryGetIntersectionClusterIdNV")]
    RayQueryGetIntersectionClusterIdNV = 5345,

    [NativeName("SpvOpHitObjectGetClusterIdNV")]
    HitObjectGetClusterIdNV = 5346,

    [NativeName("SpvOpHitObjectGetRayTMinEXT")]
    HitObjectGetRayTMinEXT = 5347,

    [NativeName("SpvOpHitObjectGetShaderBindingTableRecordIndexEXT")]
    HitObjectGetShaderBindingTableRecordIndexEXT = 5348,

    [NativeName("SpvOpHitObjectGetShaderRecordBufferHandleEXT")]
    HitObjectGetShaderRecordBufferHandleEXT = 5349,

    [NativeName("SpvOpHitObjectIsEmptyEXT")]
    HitObjectIsEmptyEXT = 5350,

    [NativeName("SpvOpHitObjectIsHitEXT")]
    HitObjectIsHitEXT = 5351,

    [NativeName("SpvOpHitObjectIsMissEXT")]
    HitObjectIsMissEXT = 5352,

    [NativeName("SpvOpTypeCooperativeMatrixNV")]
    TypeCooperativeMatrixNV = 5358,

    [NativeName("SpvOpCooperativeMatrixLoadNV")]
    CooperativeMatrixLoadNV = 5359,

    [NativeName("SpvOpCooperativeMatrixStoreNV")]
    CooperativeMatrixStoreNV = 5360,

    [NativeName("SpvOpCooperativeMatrixMulAddNV")]
    CooperativeMatrixMulAddNV = 5361,

    [NativeName("SpvOpCooperativeMatrixLengthNV")]
    CooperativeMatrixLengthNV = 5362,

    [NativeName("SpvOpCooperativeMatrixGetCoordinateEXT")]
    CooperativeMatrixGetCoordinateEXT = 5363,

    [NativeName("SpvOpBeginInvocationInterlockEXT")]
    BeginInvocationInterlockEXT = 5364,

    [NativeName("SpvOpEndInvocationInterlockEXT")]
    EndInvocationInterlockEXT = 5365,

    [NativeName("SpvOpCooperativeMatrixReduceEXT")]
    CooperativeMatrixReduceEXT = 5366,

    [NativeName("SpvOpCooperativeMatrixReduceNV")]
    CooperativeMatrixReduceNV = 5366,

    [NativeName("SpvOpCooperativeMatrixLoadTensorNV")]
    CooperativeMatrixLoadTensorNV = 5367,

    [NativeName("SpvOpCooperativeMatrixStoreTensorNV")]
    CooperativeMatrixStoreTensorNV = 5368,

    [NativeName("SpvOpCooperativeMatrixPerElementOpEXT")]
    CooperativeMatrixPerElementOpEXT = 5369,

    [NativeName("SpvOpCooperativeMatrixPerElementOpNV")]
    CooperativeMatrixPerElementOpNV = 5369,

    [NativeName("SpvOpTypeTensorLayoutNV")]
    TypeTensorLayoutNV = 5370,

    [NativeName("SpvOpTypeTensorViewNV")]
    TypeTensorViewNV = 5371,

    [NativeName("SpvOpCreateTensorLayoutNV")]
    CreateTensorLayoutNV = 5372,

    [NativeName("SpvOpTensorLayoutSetDimensionNV")]
    TensorLayoutSetDimensionNV = 5373,

    [NativeName("SpvOpTensorLayoutSetStrideNV")]
    TensorLayoutSetStrideNV = 5374,

    [NativeName("SpvOpTensorLayoutSliceNV")]
    TensorLayoutSliceNV = 5375,

    [NativeName("SpvOpTensorLayoutSetClampValueNV")]
    TensorLayoutSetClampValueNV = 5376,

    [NativeName("SpvOpCreateTensorViewNV")]
    CreateTensorViewNV = 5377,

    [NativeName("SpvOpTensorViewSetDimensionNV")]
    TensorViewSetDimensionNV = 5378,

    [NativeName("SpvOpTensorViewSetStrideNV")]
    TensorViewSetStrideNV = 5379,

    [NativeName("SpvOpDemoteToHelperInvocation")]
    DemoteToHelperInvocation = 5380,

    [NativeName("SpvOpDemoteToHelperInvocationEXT")]
    DemoteToHelperInvocationEXT = 5380,

    [NativeName("SpvOpIsHelperInvocationEXT")]
    IsHelperInvocationEXT = 5381,

    [NativeName("SpvOpTensorViewSetClipNV")]
    TensorViewSetClipNV = 5382,

    [NativeName("SpvOpTensorLayoutSetBlockSizeNV")]
    TensorLayoutSetBlockSizeNV = 5384,

    [NativeName("SpvOpCooperativeMatrixTransposeNV")]
    CooperativeMatrixTransposeNV = 5390,

    [NativeName("SpvOpConvertUToImageNV")]
    ConvertUToImageNV = 5391,

    [NativeName("SpvOpConvertUToSamplerNV")]
    ConvertUToSamplerNV = 5392,

    [NativeName("SpvOpConvertImageToUNV")]
    ConvertImageToUNV = 5393,

    [NativeName("SpvOpConvertSamplerToUNV")]
    ConvertSamplerToUNV = 5394,

    [NativeName("SpvOpConvertUToSampledImageNV")]
    ConvertUToSampledImageNV = 5395,

    [NativeName("SpvOpConvertSampledImageToUNV")]
    ConvertSampledImageToUNV = 5396,

    [NativeName("SpvOpSamplerImageAddressingModeNV")]
    SamplerImageAddressingModeNV = 5397,

    [NativeName("SpvOpRawAccessChainNV")]
    RawAccessChainNV = 5398,

    [NativeName("SpvOpRayQueryGetIntersectionSpherePositionNV")]
    RayQueryGetIntersectionSpherePositionNV = 5427,

    [NativeName("SpvOpRayQueryGetIntersectionSphereRadiusNV")]
    RayQueryGetIntersectionSphereRadiusNV = 5428,

    [NativeName("SpvOpRayQueryGetIntersectionLSSPositionsNV")]
    RayQueryGetIntersectionLssPositionsNV = 5429,

    [NativeName("SpvOpRayQueryGetIntersectionLSSRadiiNV")]
    RayQueryGetIntersectionLssRadiiNV = 5430,

    [NativeName("SpvOpRayQueryGetIntersectionLSSHitValueNV")]
    RayQueryGetIntersectionLssHitValueNV = 5431,

    [NativeName("SpvOpHitObjectGetSpherePositionNV")]
    HitObjectGetSpherePositionNV = 5432,

    [NativeName("SpvOpHitObjectGetSphereRadiusNV")]
    HitObjectGetSphereRadiusNV = 5433,

    [NativeName("SpvOpHitObjectGetLSSPositionsNV")]
    HitObjectGetLssPositionsNV = 5434,

    [NativeName("SpvOpHitObjectGetLSSRadiiNV")]
    HitObjectGetLssRadiiNV = 5435,

    [NativeName("SpvOpHitObjectIsSphereHitNV")]
    HitObjectIsSphereHitNV = 5436,

    [NativeName("SpvOpHitObjectIsLSSHitNV")]
    HitObjectIsLssHitNV = 5437,

    [NativeName("SpvOpRayQueryIsSphereHitNV")]
    RayQueryIsSphereHitNV = 5438,

    [NativeName("SpvOpRayQueryIsLSSHitNV")]
    RayQueryIsLssHitNV = 5439,

    [NativeName("SpvOpSubgroupShuffleINTEL")]
    SubgroupShuffleINTEL = 5571,

    [NativeName("SpvOpSubgroupShuffleDownINTEL")]
    SubgroupShuffleDownINTEL = 5572,

    [NativeName("SpvOpSubgroupShuffleUpINTEL")]
    SubgroupShuffleUpINTEL = 5573,

    [NativeName("SpvOpSubgroupShuffleXorINTEL")]
    SubgroupShuffleXorINTEL = 5574,

    [NativeName("SpvOpSubgroupBlockReadINTEL")]
    SubgroupBlockReadINTEL = 5575,

    [NativeName("SpvOpSubgroupBlockWriteINTEL")]
    SubgroupBlockWriteINTEL = 5576,

    [NativeName("SpvOpSubgroupImageBlockReadINTEL")]
    SubgroupImageBlockReadINTEL = 5577,

    [NativeName("SpvOpSubgroupImageBlockWriteINTEL")]
    SubgroupImageBlockWriteINTEL = 5578,

    [NativeName("SpvOpSubgroupImageMediaBlockReadINTEL")]
    SubgroupImageMediaBlockReadINTEL = 5580,

    [NativeName("SpvOpSubgroupImageMediaBlockWriteINTEL")]
    SubgroupImageMediaBlockWriteINTEL = 5581,

    [NativeName("SpvOpUCountLeadingZerosINTEL")]
    UCountLeadingZerosINTEL = 5585,

    [NativeName("SpvOpUCountTrailingZerosINTEL")]
    UCountTrailingZerosINTEL = 5586,

    [NativeName("SpvOpAbsISubINTEL")]
    AbsISubINTEL = 5587,

    [NativeName("SpvOpAbsUSubINTEL")]
    AbsUSubINTEL = 5588,

    [NativeName("SpvOpIAddSatINTEL")]
    IAddSatINTEL = 5589,

    [NativeName("SpvOpUAddSatINTEL")]
    UAddSatINTEL = 5590,

    [NativeName("SpvOpIAverageINTEL")]
    IAverageINTEL = 5591,

    [NativeName("SpvOpUAverageINTEL")]
    UAverageINTEL = 5592,

    [NativeName("SpvOpIAverageRoundedINTEL")]
    IAverageRoundedINTEL = 5593,

    [NativeName("SpvOpUAverageRoundedINTEL")]
    UAverageRoundedINTEL = 5594,

    [NativeName("SpvOpISubSatINTEL")]
    ISubSatINTEL = 5595,

    [NativeName("SpvOpUSubSatINTEL")]
    USubSatINTEL = 5596,

    [NativeName("SpvOpIMul32x16INTEL")]
    IMul32x16INTEL = 5597,

    [NativeName("SpvOpUMul32x16INTEL")]
    UMul32x16INTEL = 5598,

    [NativeName("SpvOpConstantFunctionPointerINTEL")]
    ConstantFunctionPointerINTEL = 5600,

    [NativeName("SpvOpFunctionPointerCallINTEL")]
    FunctionPointerCallINTEL = 5601,

    [NativeName("SpvOpAsmTargetINTEL")]
    AsmTargetINTEL = 5609,

    [NativeName("SpvOpAsmINTEL")]
    AsmINTEL = 5610,

    [NativeName("SpvOpAsmCallINTEL")]
    AsmCallINTEL = 5611,

    [NativeName("SpvOpAtomicFMinEXT")]
    AtomicFMinEXT = 5614,

    [NativeName("SpvOpAtomicFMaxEXT")]
    AtomicFMaxEXT = 5615,

    [NativeName("SpvOpAssumeTrueKHR")]
    AssumeTrueKHR = 5630,

    [NativeName("SpvOpExpectKHR")]
    ExpectKHR = 5631,

    [NativeName("SpvOpDecorateString")]
    DecorateString = 5632,

    [NativeName("SpvOpDecorateStringGOOGLE")]
    DecorateStringGOOGLE = 5632,

    [NativeName("SpvOpMemberDecorateString")]
    MemberDecorateString = 5633,

    [NativeName("SpvOpMemberDecorateStringGOOGLE")]
    MemberDecorateStringGOOGLE = 5633,

    [NativeName("SpvOpVmeImageINTEL")]
    VmeImageINTEL = 5699,

    [NativeName("SpvOpTypeVmeImageINTEL")]
    TypeVmeImageINTEL = 5700,

    [NativeName("SpvOpTypeAvcImePayloadINTEL")]
    TypeAvcImePayloadINTEL = 5701,

    [NativeName("SpvOpTypeAvcRefPayloadINTEL")]
    TypeAvcRefPayloadINTEL = 5702,

    [NativeName("SpvOpTypeAvcSicPayloadINTEL")]
    TypeAvcSicPayloadINTEL = 5703,

    [NativeName("SpvOpTypeAvcMcePayloadINTEL")]
    TypeAvcMcePayloadINTEL = 5704,

    [NativeName("SpvOpTypeAvcMceResultINTEL")]
    TypeAvcMceResultINTEL = 5705,

    [NativeName("SpvOpTypeAvcImeResultINTEL")]
    TypeAvcImeResultINTEL = 5706,

    [NativeName("SpvOpTypeAvcImeResultSingleReferenceStreamoutINTEL")]
    TypeAvcImeResultSingleReferenceStreamoutINTEL = 5707,

    [NativeName("SpvOpTypeAvcImeResultDualReferenceStreamoutINTEL")]
    TypeAvcImeResultDualReferenceStreamoutINTEL = 5708,

    [NativeName("SpvOpTypeAvcImeSingleReferenceStreaminINTEL")]
    TypeAvcImeSingleReferenceStreaminINTEL = 5709,

    [NativeName("SpvOpTypeAvcImeDualReferenceStreaminINTEL")]
    TypeAvcImeDualReferenceStreaminINTEL = 5710,

    [NativeName("SpvOpTypeAvcRefResultINTEL")]
    TypeAvcRefResultINTEL = 5711,

    [NativeName("SpvOpTypeAvcSicResultINTEL")]
    TypeAvcSicResultINTEL = 5712,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultInterBaseMultiReferencePenaltyINTEL")]
    SubgroupAvcMceGetDefaultInterBaseMultiReferencePenaltyINTEL = 5713,

    [NativeName("SpvOpSubgroupAvcMceSetInterBaseMultiReferencePenaltyINTEL")]
    SubgroupAvcMceSetInterBaseMultiReferencePenaltyINTEL = 5714,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultInterShapePenaltyINTEL")]
    SubgroupAvcMceGetDefaultInterShapePenaltyINTEL = 5715,

    [NativeName("SpvOpSubgroupAvcMceSetInterShapePenaltyINTEL")]
    SubgroupAvcMceSetInterShapePenaltyINTEL = 5716,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultInterDirectionPenaltyINTEL")]
    SubgroupAvcMceGetDefaultInterDirectionPenaltyINTEL = 5717,

    [NativeName("SpvOpSubgroupAvcMceSetInterDirectionPenaltyINTEL")]
    SubgroupAvcMceSetInterDirectionPenaltyINTEL = 5718,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultIntraLumaShapePenaltyINTEL")]
    SubgroupAvcMceGetDefaultIntraLumaShapePenaltyINTEL = 5719,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultInterMotionVectorCostTableINTEL")]
    SubgroupAvcMceGetDefaultInterMotionVectorCostTableINTEL = 5720,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultHighPenaltyCostTableINTEL")]
    SubgroupAvcMceGetDefaultHighPenaltyCostTableINTEL = 5721,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultMediumPenaltyCostTableINTEL")]
    SubgroupAvcMceGetDefaultMediumPenaltyCostTableINTEL = 5722,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultLowPenaltyCostTableINTEL")]
    SubgroupAvcMceGetDefaultLowPenaltyCostTableINTEL = 5723,

    [NativeName("SpvOpSubgroupAvcMceSetMotionVectorCostFunctionINTEL")]
    SubgroupAvcMceSetMotionVectorCostFunctionINTEL = 5724,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultIntraLumaModePenaltyINTEL")]
    SubgroupAvcMceGetDefaultIntraLumaModePenaltyINTEL = 5725,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultNonDcLumaIntraPenaltyINTEL")]
    SubgroupAvcMceGetDefaultNonDcLumaIntraPenaltyINTEL = 5726,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultIntraChromaModeBasePenaltyINTEL")]
    SubgroupAvcMceGetDefaultIntraChromaModeBasePenaltyINTEL = 5727,

    [NativeName("SpvOpSubgroupAvcMceSetAcOnlyHaarINTEL")]
    SubgroupAvcMceSetAcOnlyHaarINTEL = 5728,

    [NativeName("SpvOpSubgroupAvcMceSetSourceInterlacedFieldPolarityINTEL")]
    SubgroupAvcMceSetSourceInterlacedFieldPolarityINTEL = 5729,

    [NativeName("SpvOpSubgroupAvcMceSetSingleReferenceInterlacedFieldPolarityINTEL")]
    SubgroupAvcMceSetSingleReferenceInterlacedFieldPolarityINTEL = 5730,

    [NativeName("SpvOpSubgroupAvcMceSetDualReferenceInterlacedFieldPolaritiesINTEL")]
    SubgroupAvcMceSetDualReferenceInterlacedFieldPolaritiesINTEL = 5731,

    [NativeName("SpvOpSubgroupAvcMceConvertToImePayloadINTEL")]
    SubgroupAvcMceConvertToImePayloadINTEL = 5732,

    [NativeName("SpvOpSubgroupAvcMceConvertToImeResultINTEL")]
    SubgroupAvcMceConvertToImeResultINTEL = 5733,

    [NativeName("SpvOpSubgroupAvcMceConvertToRefPayloadINTEL")]
    SubgroupAvcMceConvertToRefPayloadINTEL = 5734,

    [NativeName("SpvOpSubgroupAvcMceConvertToRefResultINTEL")]
    SubgroupAvcMceConvertToRefResultINTEL = 5735,

    [NativeName("SpvOpSubgroupAvcMceConvertToSicPayloadINTEL")]
    SubgroupAvcMceConvertToSicPayloadINTEL = 5736,

    [NativeName("SpvOpSubgroupAvcMceConvertToSicResultINTEL")]
    SubgroupAvcMceConvertToSicResultINTEL = 5737,

    [NativeName("SpvOpSubgroupAvcMceGetMotionVectorsINTEL")]
    SubgroupAvcMceGetMotionVectorsINTEL = 5738,

    [NativeName("SpvOpSubgroupAvcMceGetInterDistortionsINTEL")]
    SubgroupAvcMceGetInterDistortionsINTEL = 5739,

    [NativeName("SpvOpSubgroupAvcMceGetBestInterDistortionsINTEL")]
    SubgroupAvcMceGetBestInterDistortionsINTEL = 5740,

    [NativeName("SpvOpSubgroupAvcMceGetInterMajorShapeINTEL")]
    SubgroupAvcMceGetInterMajorShapeINTEL = 5741,

    [NativeName("SpvOpSubgroupAvcMceGetInterMinorShapeINTEL")]
    SubgroupAvcMceGetInterMinorShapeINTEL = 5742,

    [NativeName("SpvOpSubgroupAvcMceGetInterDirectionsINTEL")]
    SubgroupAvcMceGetInterDirectionsINTEL = 5743,

    [NativeName("SpvOpSubgroupAvcMceGetInterMotionVectorCountINTEL")]
    SubgroupAvcMceGetInterMotionVectorCountINTEL = 5744,

    [NativeName("SpvOpSubgroupAvcMceGetInterReferenceIdsINTEL")]
    SubgroupAvcMceGetInterReferenceIdsINTEL = 5745,

    [NativeName("SpvOpSubgroupAvcMceGetInterReferenceInterlacedFieldPolaritiesINTEL")]
    SubgroupAvcMceGetInterReferenceInterlacedFieldPolaritiesINTEL = 5746,

    [NativeName("SpvOpSubgroupAvcImeInitializeINTEL")]
    SubgroupAvcImeInitializeINTEL = 5747,

    [NativeName("SpvOpSubgroupAvcImeSetSingleReferenceINTEL")]
    SubgroupAvcImeSetSingleReferenceINTEL = 5748,

    [NativeName("SpvOpSubgroupAvcImeSetDualReferenceINTEL")]
    SubgroupAvcImeSetDualReferenceINTEL = 5749,

    [NativeName("SpvOpSubgroupAvcImeRefWindowSizeINTEL")]
    SubgroupAvcImeRefWindowSizeINTEL = 5750,

    [NativeName("SpvOpSubgroupAvcImeAdjustRefOffsetINTEL")]
    SubgroupAvcImeAdjustRefOffsetINTEL = 5751,

    [NativeName("SpvOpSubgroupAvcImeConvertToMcePayloadINTEL")]
    SubgroupAvcImeConvertToMcePayloadINTEL = 5752,

    [NativeName("SpvOpSubgroupAvcImeSetMaxMotionVectorCountINTEL")]
    SubgroupAvcImeSetMaxMotionVectorCountINTEL = 5753,

    [NativeName("SpvOpSubgroupAvcImeSetUnidirectionalMixDisableINTEL")]
    SubgroupAvcImeSetUnidirectionalMixDisableINTEL = 5754,

    [NativeName("SpvOpSubgroupAvcImeSetEarlySearchTerminationThresholdINTEL")]
    SubgroupAvcImeSetEarlySearchTerminationThresholdINTEL = 5755,

    [NativeName("SpvOpSubgroupAvcImeSetWeightedSadINTEL")]
    SubgroupAvcImeSetWeightedSadINTEL = 5756,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithSingleReferenceINTEL")]
    SubgroupAvcImeEvaluateWithSingleReferenceINTEL = 5757,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithDualReferenceINTEL")]
    SubgroupAvcImeEvaluateWithDualReferenceINTEL = 5758,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithSingleReferenceStreaminINTEL")]
    SubgroupAvcImeEvaluateWithSingleReferenceStreaminINTEL = 5759,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithDualReferenceStreaminINTEL")]
    SubgroupAvcImeEvaluateWithDualReferenceStreaminINTEL = 5760,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithSingleReferenceStreamoutINTEL")]
    SubgroupAvcImeEvaluateWithSingleReferenceStreamoutINTEL = 5761,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithDualReferenceStreamoutINTEL")]
    SubgroupAvcImeEvaluateWithDualReferenceStreamoutINTEL = 5762,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithSingleReferenceStreaminoutINTEL")]
    SubgroupAvcImeEvaluateWithSingleReferenceStreaminoutINTEL = 5763,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithDualReferenceStreaminoutINTEL")]
    SubgroupAvcImeEvaluateWithDualReferenceStreaminoutINTEL = 5764,

    [NativeName("SpvOpSubgroupAvcImeConvertToMceResultINTEL")]
    SubgroupAvcImeConvertToMceResultINTEL = 5765,

    [NativeName("SpvOpSubgroupAvcImeGetSingleReferenceStreaminINTEL")]
    SubgroupAvcImeGetSingleReferenceStreaminINTEL = 5766,

    [NativeName("SpvOpSubgroupAvcImeGetDualReferenceStreaminINTEL")]
    SubgroupAvcImeGetDualReferenceStreaminINTEL = 5767,

    [NativeName("SpvOpSubgroupAvcImeStripSingleReferenceStreamoutINTEL")]
    SubgroupAvcImeStripSingleReferenceStreamoutINTEL = 5768,

    [NativeName("SpvOpSubgroupAvcImeStripDualReferenceStreamoutINTEL")]
    SubgroupAvcImeStripDualReferenceStreamoutINTEL = 5769,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutSingleReferenceMajorShapeMotionVectorsINTEL")]
    SubgroupAvcImeGetStreamoutSingleReferenceMajorShapeMotionVectorsINTEL = 5770,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutSingleReferenceMajorShapeDistortionsINTEL")]
    SubgroupAvcImeGetStreamoutSingleReferenceMajorShapeDistortionsINTEL = 5771,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutSingleReferenceMajorShapeReferenceIdsINTEL")]
    SubgroupAvcImeGetStreamoutSingleReferenceMajorShapeReferenceIdsINTEL = 5772,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutDualReferenceMajorShapeMotionVectorsINTEL")]
    SubgroupAvcImeGetStreamoutDualReferenceMajorShapeMotionVectorsINTEL = 5773,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutDualReferenceMajorShapeDistortionsINTEL")]
    SubgroupAvcImeGetStreamoutDualReferenceMajorShapeDistortionsINTEL = 5774,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutDualReferenceMajorShapeReferenceIdsINTEL")]
    SubgroupAvcImeGetStreamoutDualReferenceMajorShapeReferenceIdsINTEL = 5775,

    [NativeName("SpvOpSubgroupAvcImeGetBorderReachedINTEL")]
    SubgroupAvcImeGetBorderReachedINTEL = 5776,

    [NativeName("SpvOpSubgroupAvcImeGetTruncatedSearchIndicationINTEL")]
    SubgroupAvcImeGetTruncatedSearchIndicationINTEL = 5777,

    [NativeName("SpvOpSubgroupAvcImeGetUnidirectionalEarlySearchTerminationINTEL")]
    SubgroupAvcImeGetUnidirectionalEarlySearchTerminationINTEL = 5778,

    [NativeName("SpvOpSubgroupAvcImeGetWeightingPatternMinimumMotionVectorINTEL")]
    SubgroupAvcImeGetWeightingPatternMinimumMotionVectorINTEL = 5779,

    [NativeName("SpvOpSubgroupAvcImeGetWeightingPatternMinimumDistortionINTEL")]
    SubgroupAvcImeGetWeightingPatternMinimumDistortionINTEL = 5780,

    [NativeName("SpvOpSubgroupAvcFmeInitializeINTEL")]
    SubgroupAvcFmeInitializeINTEL = 5781,

    [NativeName("SpvOpSubgroupAvcBmeInitializeINTEL")]
    SubgroupAvcBmeInitializeINTEL = 5782,

    [NativeName("SpvOpSubgroupAvcRefConvertToMcePayloadINTEL")]
    SubgroupAvcRefConvertToMcePayloadINTEL = 5783,

    [NativeName("SpvOpSubgroupAvcRefSetBidirectionalMixDisableINTEL")]
    SubgroupAvcRefSetBidirectionalMixDisableINTEL = 5784,

    [NativeName("SpvOpSubgroupAvcRefSetBilinearFilterEnableINTEL")]
    SubgroupAvcRefSetBilinearFilterEnableINTEL = 5785,

    [NativeName("SpvOpSubgroupAvcRefEvaluateWithSingleReferenceINTEL")]
    SubgroupAvcRefEvaluateWithSingleReferenceINTEL = 5786,

    [NativeName("SpvOpSubgroupAvcRefEvaluateWithDualReferenceINTEL")]
    SubgroupAvcRefEvaluateWithDualReferenceINTEL = 5787,

    [NativeName("SpvOpSubgroupAvcRefEvaluateWithMultiReferenceINTEL")]
    SubgroupAvcRefEvaluateWithMultiReferenceINTEL = 5788,

    [NativeName("SpvOpSubgroupAvcRefEvaluateWithMultiReferenceInterlacedINTEL")]
    SubgroupAvcRefEvaluateWithMultiReferenceInterlacedINTEL = 5789,

    [NativeName("SpvOpSubgroupAvcRefConvertToMceResultINTEL")]
    SubgroupAvcRefConvertToMceResultINTEL = 5790,

    [NativeName("SpvOpSubgroupAvcSicInitializeINTEL")]
    SubgroupAvcSicInitializeINTEL = 5791,

    [NativeName("SpvOpSubgroupAvcSicConfigureSkcINTEL")]
    SubgroupAvcSicConfigureSkcINTEL = 5792,

    [NativeName("SpvOpSubgroupAvcSicConfigureIpeLumaINTEL")]
    SubgroupAvcSicConfigureIpeLumaINTEL = 5793,

    [NativeName("SpvOpSubgroupAvcSicConfigureIpeLumaChromaINTEL")]
    SubgroupAvcSicConfigureIpeLumaChromaINTEL = 5794,

    [NativeName("SpvOpSubgroupAvcSicGetMotionVectorMaskINTEL")]
    SubgroupAvcSicGetMotionVectorINTEL = 5795,

    [NativeName("SpvOpSubgroupAvcSicConvertToMcePayloadINTEL")]
    SubgroupAvcSicConvertToMcePayloadINTEL = 5796,

    [NativeName("SpvOpSubgroupAvcSicSetIntraLumaShapePenaltyINTEL")]
    SubgroupAvcSicSetIntraLumaShapePenaltyINTEL = 5797,

    [NativeName("SpvOpSubgroupAvcSicSetIntraLumaModeCostFunctionINTEL")]
    SubgroupAvcSicSetIntraLumaModeCostFunctionINTEL = 5798,

    [NativeName("SpvOpSubgroupAvcSicSetIntraChromaModeCostFunctionINTEL")]
    SubgroupAvcSicSetIntraChromaModeCostFunctionINTEL = 5799,

    [NativeName("SpvOpSubgroupAvcSicSetBilinearFilterEnableINTEL")]
    SubgroupAvcSicSetBilinearFilterEnableINTEL = 5800,

    [NativeName("SpvOpSubgroupAvcSicSetSkcForwardTransformEnableINTEL")]
    SubgroupAvcSicSetSkcForwardTransformEnableINTEL = 5801,

    [NativeName("SpvOpSubgroupAvcSicSetBlockBasedRawSkipSadINTEL")]
    SubgroupAvcSicSetBlockBasedRawSkipSadINTEL = 5802,

    [NativeName("SpvOpSubgroupAvcSicEvaluateIpeINTEL")]
    SubgroupAvcSicEvaluateIpeINTEL = 5803,

    [NativeName("SpvOpSubgroupAvcSicEvaluateWithSingleReferenceINTEL")]
    SubgroupAvcSicEvaluateWithSingleReferenceINTEL = 5804,

    [NativeName("SpvOpSubgroupAvcSicEvaluateWithDualReferenceINTEL")]
    SubgroupAvcSicEvaluateWithDualReferenceINTEL = 5805,

    [NativeName("SpvOpSubgroupAvcSicEvaluateWithMultiReferenceINTEL")]
    SubgroupAvcSicEvaluateWithMultiReferenceINTEL = 5806,

    [NativeName("SpvOpSubgroupAvcSicEvaluateWithMultiReferenceInterlacedINTEL")]
    SubgroupAvcSicEvaluateWithMultiReferenceInterlacedINTEL = 5807,

    [NativeName("SpvOpSubgroupAvcSicConvertToMceResultINTEL")]
    SubgroupAvcSicConvertToMceResultINTEL = 5808,

    [NativeName("SpvOpSubgroupAvcSicGetIpeLumaShapeINTEL")]
    SubgroupAvcSicGetIpeLumaShapeINTEL = 5809,

    [NativeName("SpvOpSubgroupAvcSicGetBestIpeLumaDistortionINTEL")]
    SubgroupAvcSicGetBestIpeLumaDistortionINTEL = 5810,

    [NativeName("SpvOpSubgroupAvcSicGetBestIpeChromaDistortionINTEL")]
    SubgroupAvcSicGetBestIpeChromaDistortionINTEL = 5811,

    [NativeName("SpvOpSubgroupAvcSicGetPackedIpeLumaModesINTEL")]
    SubgroupAvcSicGetPackedIpeLumaModesINTEL = 5812,

    [NativeName("SpvOpSubgroupAvcSicGetIpeChromaModeINTEL")]
    SubgroupAvcSicGetIpeChromaModeINTEL = 5813,

    [NativeName("SpvOpSubgroupAvcSicGetPackedSkcLumaCountThresholdINTEL")]
    SubgroupAvcSicGetPackedSkcLumaCountThresholdINTEL = 5814,

    [NativeName("SpvOpSubgroupAvcSicGetPackedSkcLumaSumThresholdINTEL")]
    SubgroupAvcSicGetPackedSkcLumaSumThresholdINTEL = 5815,

    [NativeName("SpvOpSubgroupAvcSicGetInterRawSadsINTEL")]
    SubgroupAvcSicGetInterRawSadsINTEL = 5816,

    [NativeName("SpvOpVariableLengthArrayINTEL")]
    VariableLengthArrayINTEL = 5818,

    [NativeName("SpvOpSaveMemoryINTEL")]
    SaveMemoryINTEL = 5819,

    [NativeName("SpvOpRestoreMemoryINTEL")]
    RestoreMemoryINTEL = 5820,

    [NativeName("SpvOpArbitraryFloatSinCosPiALTERA")]
    ArbitraryFloatSinCosPiALTERA = 5840,

    [NativeName("SpvOpArbitraryFloatSinCosPiINTEL")]
    ArbitraryFloatSinCosPiINTEL = 5840,

    [NativeName("SpvOpArbitraryFloatCastALTERA")]
    ArbitraryFloatCastALTERA = 5841,

    [NativeName("SpvOpArbitraryFloatCastINTEL")]
    ArbitraryFloatCastINTEL = 5841,

    [NativeName("SpvOpArbitraryFloatCastFromIntALTERA")]
    ArbitraryFloatCastFromIntALTERA = 5842,

    [NativeName("SpvOpArbitraryFloatCastFromIntINTEL")]
    ArbitraryFloatCastFromIntINTEL = 5842,

    [NativeName("SpvOpArbitraryFloatCastToIntALTERA")]
    ArbitraryFloatCastToIntALTERA = 5843,

    [NativeName("SpvOpArbitraryFloatCastToIntINTEL")]
    ArbitraryFloatCastToIntINTEL = 5843,

    [NativeName("SpvOpArbitraryFloatAddALTERA")]
    ArbitraryFloatAddALTERA = 5846,

    [NativeName("SpvOpArbitraryFloatAddINTEL")]
    ArbitraryFloatAddINTEL = 5846,

    [NativeName("SpvOpArbitraryFloatSubALTERA")]
    ArbitraryFloatSubALTERA = 5847,

    [NativeName("SpvOpArbitraryFloatSubINTEL")]
    ArbitraryFloatSubINTEL = 5847,

    [NativeName("SpvOpArbitraryFloatMulALTERA")]
    ArbitraryFloatMulALTERA = 5848,

    [NativeName("SpvOpArbitraryFloatMulINTEL")]
    ArbitraryFloatMulINTEL = 5848,

    [NativeName("SpvOpArbitraryFloatDivALTERA")]
    ArbitraryFloatDivALTERA = 5849,

    [NativeName("SpvOpArbitraryFloatDivINTEL")]
    ArbitraryFloatDivINTEL = 5849,

    [NativeName("SpvOpArbitraryFloatGTALTERA")]
    ArbitraryFloatGTALTERA = 5850,

    [NativeName("SpvOpArbitraryFloatGTINTEL")]
    ArbitraryFloatGTINTEL = 5850,

    [NativeName("SpvOpArbitraryFloatGEALTERA")]
    ArbitraryFloatGEALTERA = 5851,

    [NativeName("SpvOpArbitraryFloatGEINTEL")]
    ArbitraryFloatGEINTEL = 5851,

    [NativeName("SpvOpArbitraryFloatLTALTERA")]
    ArbitraryFloatLTALTERA = 5852,

    [NativeName("SpvOpArbitraryFloatLTINTEL")]
    ArbitraryFloatLTINTEL = 5852,

    [NativeName("SpvOpArbitraryFloatLEALTERA")]
    ArbitraryFloatLEALTERA = 5853,

    [NativeName("SpvOpArbitraryFloatLEINTEL")]
    ArbitraryFloatLEINTEL = 5853,

    [NativeName("SpvOpArbitraryFloatEQALTERA")]
    ArbitraryFloatEQALTERA = 5854,

    [NativeName("SpvOpArbitraryFloatEQINTEL")]
    ArbitraryFloatEQINTEL = 5854,

    [NativeName("SpvOpArbitraryFloatRecipALTERA")]
    ArbitraryFloatRecipALTERA = 5855,

    [NativeName("SpvOpArbitraryFloatRecipINTEL")]
    ArbitraryFloatRecipINTEL = 5855,

    [NativeName("SpvOpArbitraryFloatRSqrtALTERA")]
    ArbitraryFloatRSqrtALTERA = 5856,

    [NativeName("SpvOpArbitraryFloatRSqrtINTEL")]
    ArbitraryFloatRSqrtINTEL = 5856,

    [NativeName("SpvOpArbitraryFloatCbrtALTERA")]
    ArbitraryFloatCbrtALTERA = 5857,

    [NativeName("SpvOpArbitraryFloatCbrtINTEL")]
    ArbitraryFloatCbrtINTEL = 5857,

    [NativeName("SpvOpArbitraryFloatHypotALTERA")]
    ArbitraryFloatHypotALTERA = 5858,

    [NativeName("SpvOpArbitraryFloatHypotINTEL")]
    ArbitraryFloatHypotINTEL = 5858,

    [NativeName("SpvOpArbitraryFloatSqrtALTERA")]
    ArbitraryFloatSqrtALTERA = 5859,

    [NativeName("SpvOpArbitraryFloatSqrtINTEL")]
    ArbitraryFloatSqrtINTEL = 5859,

    [NativeName("SpvOpArbitraryFloatLogINTEL")]
    ArbitraryFloatLogINTEL = 5860,

    [NativeName("SpvOpArbitraryFloatLog2INTEL")]
    ArbitraryFloatLog2INTEL = 5861,

    [NativeName("SpvOpArbitraryFloatLog10INTEL")]
    ArbitraryFloatLog10INTEL = 5862,

    [NativeName("SpvOpArbitraryFloatLog1pINTEL")]
    ArbitraryFloatLog1PINTEL = 5863,

    [NativeName("SpvOpArbitraryFloatExpINTEL")]
    ArbitraryFloatExpINTEL = 5864,

    [NativeName("SpvOpArbitraryFloatExp2INTEL")]
    ArbitraryFloatExp2INTEL = 5865,

    [NativeName("SpvOpArbitraryFloatExp10INTEL")]
    ArbitraryFloatExp10INTEL = 5866,

    [NativeName("SpvOpArbitraryFloatExpm1INTEL")]
    ArbitraryFloatExpm1INTEL = 5867,

    [NativeName("SpvOpArbitraryFloatSinINTEL")]
    ArbitraryFloatSinINTEL = 5868,

    [NativeName("SpvOpArbitraryFloatCosINTEL")]
    ArbitraryFloatCosINTEL = 5869,

    [NativeName("SpvOpArbitraryFloatSinCosINTEL")]
    ArbitraryFloatSinCosINTEL = 5870,

    [NativeName("SpvOpArbitraryFloatSinPiINTEL")]
    ArbitraryFloatSinPiINTEL = 5871,

    [NativeName("SpvOpArbitraryFloatCosPiINTEL")]
    ArbitraryFloatCosPiINTEL = 5872,

    [NativeName("SpvOpArbitraryFloatASinINTEL")]
    ArbitraryFloatASinINTEL = 5873,

    [NativeName("SpvOpArbitraryFloatASinPiINTEL")]
    ArbitraryFloatASinPiINTEL = 5874,

    [NativeName("SpvOpArbitraryFloatACosINTEL")]
    ArbitraryFloatACosINTEL = 5875,

    [NativeName("SpvOpArbitraryFloatACosPiINTEL")]
    ArbitraryFloatACosPiINTEL = 5876,

    [NativeName("SpvOpArbitraryFloatATanINTEL")]
    ArbitraryFloatATanINTEL = 5877,

    [NativeName("SpvOpArbitraryFloatATanPiINTEL")]
    ArbitraryFloatATanPiINTEL = 5878,

    [NativeName("SpvOpArbitraryFloatATan2INTEL")]
    ArbitraryFloatATan2INTEL = 5879,

    [NativeName("SpvOpArbitraryFloatPowINTEL")]
    ArbitraryFloatPowINTEL = 5880,

    [NativeName("SpvOpArbitraryFloatPowRINTEL")]
    ArbitraryFloatPowRINTEL = 5881,

    [NativeName("SpvOpArbitraryFloatPowNINTEL")]
    ArbitraryFloatPowNINTEL = 5882,

    [NativeName("SpvOpLoopControlINTEL")]
    LoopControlINTEL = 5887,

    [NativeName("SpvOpAliasDomainDeclINTEL")]
    AliasDomainDeclINTEL = 5911,

    [NativeName("SpvOpAliasScopeDeclINTEL")]
    AliasScopeDeclINTEL = 5912,

    [NativeName("SpvOpAliasScopeListDeclINTEL")]
    AliasScopeListDeclINTEL = 5913,

    [NativeName("SpvOpFixedSqrtALTERA")]
    FixedSqrtALTERA = 5923,

    [NativeName("SpvOpFixedSqrtINTEL")]
    FixedSqrtINTEL = 5923,

    [NativeName("SpvOpFixedRecipALTERA")]
    FixedRecipALTERA = 5924,

    [NativeName("SpvOpFixedRecipINTEL")]
    FixedRecipINTEL = 5924,

    [NativeName("SpvOpFixedRsqrtALTERA")]
    FixedRsqrtALTERA = 5925,

    [NativeName("SpvOpFixedRsqrtINTEL")]
    FixedRsqrtINTEL = 5925,

    [NativeName("SpvOpFixedSinALTERA")]
    FixedSinALTERA = 5926,

    [NativeName("SpvOpFixedSinINTEL")]
    FixedSinINTEL = 5926,

    [NativeName("SpvOpFixedCosALTERA")]
    FixedCosALTERA = 5927,

    [NativeName("SpvOpFixedCosINTEL")]
    FixedCosINTEL = 5927,

    [NativeName("SpvOpFixedSinCosALTERA")]
    FixedSinCosALTERA = 5928,

    [NativeName("SpvOpFixedSinCosINTEL")]
    FixedSinCosINTEL = 5928,

    [NativeName("SpvOpFixedSinPiALTERA")]
    FixedSinPiALTERA = 5929,

    [NativeName("SpvOpFixedSinPiINTEL")]
    FixedSinPiINTEL = 5929,

    [NativeName("SpvOpFixedCosPiALTERA")]
    FixedCosPiALTERA = 5930,

    [NativeName("SpvOpFixedCosPiINTEL")]
    FixedCosPiINTEL = 5930,

    [NativeName("SpvOpFixedSinCosPiALTERA")]
    FixedSinCosPiALTERA = 5931,

    [NativeName("SpvOpFixedSinCosPiINTEL")]
    FixedSinCosPiINTEL = 5931,

    [NativeName("SpvOpFixedLogALTERA")]
    FixedLogALTERA = 5932,

    [NativeName("SpvOpFixedLogINTEL")]
    FixedLogINTEL = 5932,

    [NativeName("SpvOpFixedExpALTERA")]
    FixedExpALTERA = 5933,

    [NativeName("SpvOpFixedExpINTEL")]
    FixedExpINTEL = 5933,

    [NativeName("SpvOpPtrCastToCrossWorkgroupALTERA")]
    PtrCastToCrossWorkgroupALTERA = 5934,

    [NativeName("SpvOpPtrCastToCrossWorkgroupINTEL")]
    PtrCastToCrossWorkgroupINTEL = 5934,

    [NativeName("SpvOpCrossWorkgroupCastToPtrALTERA")]
    CrossWorkgroupCastToPtrALTERA = 5938,

    [NativeName("SpvOpCrossWorkgroupCastToPtrINTEL")]
    CrossWorkgroupCastToPtrINTEL = 5938,

    [NativeName("SpvOpReadPipeBlockingALTERA")]
    ReadPipeBlockingALTERA = 5946,

    [NativeName("SpvOpReadPipeBlockingINTEL")]
    ReadPipeBlockingINTEL = 5946,

    [NativeName("SpvOpWritePipeBlockingALTERA")]
    WritePipeBlockingALTERA = 5947,

    [NativeName("SpvOpWritePipeBlockingINTEL")]
    WritePipeBlockingINTEL = 5947,

    [NativeName("SpvOpFPGARegALTERA")]
    FpgaRegALTERA = 5949,

    [NativeName("SpvOpFPGARegINTEL")]
    FpgaRegINTEL = 5949,

    [NativeName("SpvOpRayQueryGetRayTMinKHR")]
    RayQueryGetRayTMinKHR = 6016,

    [NativeName("SpvOpRayQueryGetRayFlagsKHR")]
    RayQueryGetRayFlagsKHR = 6017,

    [NativeName("SpvOpRayQueryGetIntersectionTKHR")]
    RayQueryGetIntersectionTKHR = 6018,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceCustomIndexKHR")]
    RayQueryGetIntersectionInstanceCustomIndexKHR = 6019,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceIdKHR")]
    RayQueryGetIntersectionInstanceIdKHR = 6020,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceShaderBindingTableRecordOffsetKHR")]
    RayQueryGetIntersectionInstanceShaderBindingTableRecordOffsetKHR = 6021,

    [NativeName("SpvOpRayQueryGetIntersectionGeometryIndexKHR")]
    RayQueryGetIntersectionGeometryIndexKHR = 6022,

    [NativeName("SpvOpRayQueryGetIntersectionPrimitiveIndexKHR")]
    RayQueryGetIntersectionPrimitiveIndexKHR = 6023,

    [NativeName("SpvOpRayQueryGetIntersectionBarycentricsKHR")]
    RayQueryGetIntersectionBarycentricsKHR = 6024,

    [NativeName("SpvOpRayQueryGetIntersectionFrontFaceKHR")]
    RayQueryGetIntersectionFrontFaceKHR = 6025,

    [NativeName("SpvOpRayQueryGetIntersectionCandidateAABBOpaqueKHR")]
    RayQueryGetIntersectionCandidateAabbOpaqueKHR = 6026,

    [NativeName("SpvOpRayQueryGetIntersectionObjectRayDirectionKHR")]
    RayQueryGetIntersectionObjectRayDirectionKHR = 6027,

    [NativeName("SpvOpRayQueryGetIntersectionObjectRayOriginKHR")]
    RayQueryGetIntersectionObjectRayOriginKHR = 6028,

    [NativeName("SpvOpRayQueryGetWorldRayDirectionKHR")]
    RayQueryGetWorldRayDirectionKHR = 6029,

    [NativeName("SpvOpRayQueryGetWorldRayOriginKHR")]
    RayQueryGetWorldRayOriginKHR = 6030,

    [NativeName("SpvOpRayQueryGetIntersectionObjectToWorldKHR")]
    RayQueryGetIntersectionObjectToWorldKHR = 6031,

    [NativeName("SpvOpRayQueryGetIntersectionWorldToObjectKHR")]
    RayQueryGetIntersectionWorldToObjectKHR = 6032,

    [NativeName("SpvOpAtomicFAddEXT")]
    AtomicFAddEXT = 6035,

    [NativeName("SpvOpTypeBufferSurfaceINTEL")]
    TypeBufferSurfaceINTEL = 6086,

    [NativeName("SpvOpTypeStructContinuedINTEL")]
    TypeStructContinuedINTEL = 6090,

    [NativeName("SpvOpConstantCompositeContinuedINTEL")]
    ConstantCompositeContinuedINTEL = 6091,

    [NativeName("SpvOpSpecConstantCompositeContinuedINTEL")]
    SpecConstantCompositeContinuedINTEL = 6092,

    [NativeName("SpvOpCompositeConstructContinuedINTEL")]
    CompositeConstructContinuedINTEL = 6096,

    [NativeName("SpvOpConvertFToBF16INTEL")]
    ConvertFToBf16INTEL = 6116,

    [NativeName("SpvOpConvertBF16ToFINTEL")]
    ConvertBf16ToFINTEL = 6117,

    [NativeName("SpvOpControlBarrierArriveEXT")]
    ControlBarrierArriveEXT = 6142,

    [NativeName("SpvOpControlBarrierArriveINTEL")]
    ControlBarrierArriveINTEL = 6142,

    [NativeName("SpvOpControlBarrierWaitEXT")]
    ControlBarrierWaitEXT = 6143,

    [NativeName("SpvOpControlBarrierWaitINTEL")]
    ControlBarrierWaitINTEL = 6143,

    [NativeName("SpvOpArithmeticFenceEXT")]
    ArithmeticFenceEXT = 6145,

    [NativeName("SpvOpTaskSequenceCreateALTERA")]
    TaskSequenceCreateALTERA = 6163,

    [NativeName("SpvOpTaskSequenceCreateINTEL")]
    TaskSequenceCreateINTEL = 6163,

    [NativeName("SpvOpTaskSequenceAsyncALTERA")]
    TaskSequenceAsyncALTERA = 6164,

    [NativeName("SpvOpTaskSequenceAsyncINTEL")]
    TaskSequenceAsyncINTEL = 6164,

    [NativeName("SpvOpTaskSequenceGetALTERA")]
    TaskSequenceGetALTERA = 6165,

    [NativeName("SpvOpTaskSequenceGetINTEL")]
    TaskSequenceGetINTEL = 6165,

    [NativeName("SpvOpTaskSequenceReleaseALTERA")]
    TaskSequenceReleaseALTERA = 6166,

    [NativeName("SpvOpTaskSequenceReleaseINTEL")]
    TaskSequenceReleaseINTEL = 6166,

    [NativeName("SpvOpTypeTaskSequenceALTERA")]
    TypeTaskSequenceALTERA = 6199,

    [NativeName("SpvOpTypeTaskSequenceINTEL")]
    TypeTaskSequenceINTEL = 6199,

    [NativeName("SpvOpSubgroupBitcastShuffleINTEL")]
    SubgroupBitcastShuffleINTEL = 6208,

    [NativeName("SpvOpStochasticRoundFToFINTEL")]
    StochasticRoundFToFINTEL = 6217,

    [NativeName("SpvOpClampStochasticRoundFToSINTEL")]
    ClampStochasticRoundFToSINTEL = 6219,

    [NativeName("SpvOpSubgroupBlockPrefetchINTEL")]
    SubgroupBlockPrefetchINTEL = 6221,

    [NativeName("SpvOpSubgroup2DBlockLoadINTEL")]
    Subgroup2DBlockLoadINTEL = 6231,

    [NativeName("SpvOpSubgroup2DBlockLoadTransformINTEL")]
    Subgroup2DBlockLoadTransformINTEL = 6232,

    [NativeName("SpvOpSubgroup2DBlockLoadTransposeINTEL")]
    Subgroup2DBlockLoadTransposeINTEL = 6233,

    [NativeName("SpvOpSubgroup2DBlockPrefetchINTEL")]
    Subgroup2DBlockPrefetchINTEL = 6234,

    [NativeName("SpvOpSubgroup2DBlockStoreINTEL")]
    Subgroup2DBlockStoreINTEL = 6235,

    [NativeName("SpvOpSubgroupMatrixMultiplyAccumulateINTEL")]
    SubgroupMatrixMultiplyAccumulateINTEL = 6237,

    [NativeName("SpvOpBitwiseFunctionINTEL")]
    BitwiseFunctionINTEL = 6242,

    [NativeName("SpvOpUntypedVariableLengthArrayINTEL")]
    UntypedVariableLengthArrayINTEL = 6244,

    [NativeName("SpvOpConditionalExtensionINTEL")]
    ConditionalExtensionINTEL = 6248,

    [NativeName("SpvOpConditionalEntryPointINTEL")]
    ConditionalEntryPointINTEL = 6249,

    [NativeName("SpvOpConditionalCapabilityINTEL")]
    ConditionalCapabilityINTEL = 6250,

    [NativeName("SpvOpSpecConstantTargetINTEL")]
    SpecConstantTargetINTEL = 6251,

    [NativeName("SpvOpSpecConstantArchitectureINTEL")]
    SpecConstantArchitectureINTEL = 6252,

    [NativeName("SpvOpSpecConstantCapabilitiesINTEL")]
    SpecConstantCapabilitiesINTEL = 6253,

    [NativeName("SpvOpConditionalCopyObjectINTEL")]
    ConditionalCopyObjectINTEL = 6254,

    [NativeName("SpvOpPredicatedLoadINTEL")]
    PredicatedLoadINTEL = 6258,

    [NativeName("SpvOpPredicatedStoreINTEL")]
    PredicatedStoreINTEL = 6259,

    [NativeName("SpvOpPauseINTEL")]
    PauseINTEL = 6267,

    [NativeName("SpvOpGroupIMulKHR")]
    GroupIMulKHR = 6401,

    [NativeName("SpvOpGroupFMulKHR")]
    GroupFMulKHR = 6402,

    [NativeName("SpvOpGroupBitwiseAndKHR")]
    GroupBitwiseAndKHR = 6403,

    [NativeName("SpvOpGroupBitwiseOrKHR")]
    GroupBitwiseOrKHR = 6404,

    [NativeName("SpvOpGroupBitwiseXorKHR")]
    GroupBitwiseXorKHR = 6405,

    [NativeName("SpvOpGroupLogicalAndKHR")]
    GroupLogicalAndKHR = 6406,

    [NativeName("SpvOpGroupLogicalOrKHR")]
    GroupLogicalOrKHR = 6407,

    [NativeName("SpvOpGroupLogicalXorKHR")]
    GroupLogicalXorKHR = 6408,

    [NativeName("SpvOpClampConvertFToSINTEL")]
    ClampConvertFToSINTEL = 6424,

    [NativeName("SpvOpRoundFToTF32INTEL")]
    RoundFToTf32INTEL = 6426,

    [NativeName("SpvOpMaskedGatherINTEL")]
    MaskedGatherINTEL = 6428,

    [NativeName("SpvOpMaskedScatterINTEL")]
    MaskedScatterINTEL = 6429,

    [NativeName("SpvOpConvertHandleToImageINTEL")]
    ConvertHandleToImageINTEL = 6529,

    [NativeName("SpvOpConvertHandleToSamplerINTEL")]
    ConvertHandleToSamplerINTEL = 6530,

    [NativeName("SpvOpConvertHandleToSampledImageINTEL")]
    ConvertHandleToSampledImageINTEL = 6531,

    [NativeName("SpvOpFDot2MixAcc32VALVE")]
    FDot2MixAcc32VALVE = 6916,

    [NativeName("SpvOpFDot2MixAcc16VALVE")]
    FDot2MixAcc16VALVE = 6917,

    [NativeName("SpvOpFDot4MixAcc32VALVE")]
    FDot4MixAcc32VALVE = 6918,
}
