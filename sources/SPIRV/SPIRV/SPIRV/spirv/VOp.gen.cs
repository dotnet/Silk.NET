// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvOp_")]
public enum VOp : uint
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
    ColorAttachmentReadExt = 4160,

    [NativeName("SpvOpDepthAttachmentReadEXT")]
    DepthAttachmentReadExt = 4161,

    [NativeName("SpvOpStencilAttachmentReadEXT")]
    StencilAttachmentReadExt = 4162,

    [NativeName("SpvOpTypeTensorARM")]
    TypeTensorArm = 4163,

    [NativeName("SpvOpTensorReadARM")]
    TensorReadArm = 4164,

    [NativeName("SpvOpTensorWriteARM")]
    TensorWriteArm = 4165,

    [NativeName("SpvOpTensorQuerySizeARM")]
    TensorQuerySizeArm = 4166,

    [NativeName("SpvOpGraphConstantARM")]
    GraphConstantArm = 4181,

    [NativeName("SpvOpGraphEntryPointARM")]
    GraphEntryPointArm = 4182,

    [NativeName("SpvOpGraphARM")]
    GraphArm = 4183,

    [NativeName("SpvOpGraphInputARM")]
    GraphInputArm = 4184,

    [NativeName("SpvOpGraphSetOutputARM")]
    GraphSetOutputArm = 4185,

    [NativeName("SpvOpGraphEndARM")]
    GraphEndArm = 4186,

    [NativeName("SpvOpTypeGraphARM")]
    TypeGraphArm = 4190,

    [NativeName("SpvOpTerminateInvocation")]
    TerminateInvocation = 4416,

    [NativeName("SpvOpTypeUntypedPointerKHR")]
    TypeUntypedPointerKhr = 4417,

    [NativeName("SpvOpUntypedVariableKHR")]
    UntypedVariableKhr = 4418,

    [NativeName("SpvOpUntypedAccessChainKHR")]
    UntypedAccessChainKhr = 4419,

    [NativeName("SpvOpUntypedInBoundsAccessChainKHR")]
    UntypedInBoundsAccessChainKhr = 4420,

    [NativeName("SpvOpSubgroupBallotKHR")]
    SubgroupBallotKhr = 4421,

    [NativeName("SpvOpSubgroupFirstInvocationKHR")]
    SubgroupFirstInvocationKhr = 4422,

    [NativeName("SpvOpUntypedPtrAccessChainKHR")]
    UntypedPtrAccessChainKhr = 4423,

    [NativeName("SpvOpUntypedInBoundsPtrAccessChainKHR")]
    UntypedInBoundsPtrAccessChainKhr = 4424,

    [NativeName("SpvOpUntypedArrayLengthKHR")]
    UntypedArrayLengthKhr = 4425,

    [NativeName("SpvOpUntypedPrefetchKHR")]
    UntypedPrefetchKhr = 4426,

    [NativeName("SpvOpFmaKHR")]
    FmaKhr = 4427,

    [NativeName("SpvOpSubgroupAllKHR")]
    SubgroupAllKhr = 4428,

    [NativeName("SpvOpSubgroupAnyKHR")]
    SubgroupAnyKhr = 4429,

    [NativeName("SpvOpSubgroupAllEqualKHR")]
    SubgroupAllEqualKhr = 4430,

    [NativeName("SpvOpGroupNonUniformRotateKHR")]
    GroupNonUniformRotateKhr = 4431,

    [NativeName("SpvOpSubgroupReadInvocationKHR")]
    SubgroupReadInvocationKhr = 4432,

    [NativeName("SpvOpExtInstWithForwardRefsKHR")]
    ExtInstWithForwardRefsKhr = 4433,

    [NativeName("SpvOpUntypedGroupAsyncCopyKHR")]
    UntypedGroupAsyncCopyKhr = 4434,

    [NativeName("SpvOpTraceRayKHR")]
    TraceRayKhr = 4445,

    [NativeName("SpvOpExecuteCallableKHR")]
    ExecuteCallableKhr = 4446,

    [NativeName("SpvOpConvertUToAccelerationStructureKHR")]
    ConvertUToAccelerationStructureKhr = 4447,

    [NativeName("SpvOpIgnoreIntersectionKHR")]
    IgnoreIntersectionKhr = 4448,

    [NativeName("SpvOpTerminateRayKHR")]
    TerminateRayKhr = 4449,

    [NativeName("SpvOpSDot")]
    SDot = 4450,

    [NativeName("SpvOpSDotKHR")]
    SDotKhr = 4450,

    [NativeName("SpvOpUDot")]
    UDot = 4451,

    [NativeName("SpvOpUDotKHR")]
    UDotKhr = 4451,

    [NativeName("SpvOpSUDot")]
    SUDot = 4452,

    [NativeName("SpvOpSUDotKHR")]
    SUDotKhr = 4452,

    [NativeName("SpvOpSDotAccSat")]
    SDotAccSat = 4453,

    [NativeName("SpvOpSDotAccSatKHR")]
    SDotAccSatKhr = 4453,

    [NativeName("SpvOpUDotAccSat")]
    UDotAccSat = 4454,

    [NativeName("SpvOpUDotAccSatKHR")]
    UDotAccSatKhr = 4454,

    [NativeName("SpvOpSUDotAccSat")]
    SUDotAccSat = 4455,

    [NativeName("SpvOpSUDotAccSatKHR")]
    SUDotAccSatKhr = 4455,

    [NativeName("SpvOpTypeCooperativeMatrixKHR")]
    TypeCooperativeMatrixKhr = 4456,

    [NativeName("SpvOpCooperativeMatrixLoadKHR")]
    CooperativeMatrixLoadKhr = 4457,

    [NativeName("SpvOpCooperativeMatrixStoreKHR")]
    CooperativeMatrixStoreKhr = 4458,

    [NativeName("SpvOpCooperativeMatrixMulAddKHR")]
    CooperativeMatrixMulAddKhr = 4459,

    [NativeName("SpvOpCooperativeMatrixLengthKHR")]
    CooperativeMatrixLengthKhr = 4460,

    [NativeName("SpvOpConstantCompositeReplicateEXT")]
    ConstantCompositeReplicateExt = 4461,

    [NativeName("SpvOpSpecConstantCompositeReplicateEXT")]
    SpecConstantCompositeReplicateExt = 4462,

    [NativeName("SpvOpCompositeConstructReplicateEXT")]
    CompositeConstructReplicateExt = 4463,

    [NativeName("SpvOpTypeRayQueryKHR")]
    TypeRayQueryKhr = 4472,

    [NativeName("SpvOpRayQueryInitializeKHR")]
    RayQueryInitializeKhr = 4473,

    [NativeName("SpvOpRayQueryTerminateKHR")]
    RayQueryTerminateKhr = 4474,

    [NativeName("SpvOpRayQueryGenerateIntersectionKHR")]
    RayQueryGenerateIntersectionKhr = 4475,

    [NativeName("SpvOpRayQueryConfirmIntersectionKHR")]
    RayQueryConfirmIntersectionKhr = 4476,

    [NativeName("SpvOpRayQueryProceedKHR")]
    RayQueryProceedKhr = 4477,

    [NativeName("SpvOpRayQueryGetIntersectionTypeKHR")]
    RayQueryGetIntersectionTypeKhr = 4479,

    [NativeName("SpvOpImageSampleWeightedQCOM")]
    ImageSampleWeightedQcom = 4480,

    [NativeName("SpvOpImageBoxFilterQCOM")]
    ImageBoxFilterQcom = 4481,

    [NativeName("SpvOpImageBlockMatchSSDQCOM")]
    ImageBlockMatchSsdqcom = 4482,

    [NativeName("SpvOpImageBlockMatchSADQCOM")]
    ImageBlockMatchSadqcom = 4483,

    [NativeName("SpvOpBitCastArrayQCOM")]
    BitCastArrayQcom = 4497,

    [NativeName("SpvOpImageBlockMatchWindowSSDQCOM")]
    ImageBlockMatchWindowSsdqcom = 4500,

    [NativeName("SpvOpImageBlockMatchWindowSADQCOM")]
    ImageBlockMatchWindowSadqcom = 4501,

    [NativeName("SpvOpImageBlockMatchGatherSSDQCOM")]
    ImageBlockMatchGatherSsdqcom = 4502,

    [NativeName("SpvOpImageBlockMatchGatherSADQCOM")]
    ImageBlockMatchGatherSadqcom = 4503,

    [NativeName("SpvOpCompositeConstructCoopMatQCOM")]
    CompositeConstructCoopMatQcom = 4540,

    [NativeName("SpvOpCompositeExtractCoopMatQCOM")]
    CompositeExtractCoopMatQcom = 4541,

    [NativeName("SpvOpExtractSubArrayQCOM")]
    ExtractSubArrayQcom = 4542,

    [NativeName("SpvOpGroupIAddNonUniformAMD")]
    GroupIAddNonUniformAmd = 5000,

    [NativeName("SpvOpGroupFAddNonUniformAMD")]
    GroupFAddNonUniformAmd = 5001,

    [NativeName("SpvOpGroupFMinNonUniformAMD")]
    GroupFMinNonUniformAmd = 5002,

    [NativeName("SpvOpGroupUMinNonUniformAMD")]
    GroupUMinNonUniformAmd = 5003,

    [NativeName("SpvOpGroupSMinNonUniformAMD")]
    GroupSMinNonUniformAmd = 5004,

    [NativeName("SpvOpGroupFMaxNonUniformAMD")]
    GroupFMaxNonUniformAmd = 5005,

    [NativeName("SpvOpGroupUMaxNonUniformAMD")]
    GroupUMaxNonUniformAmd = 5006,

    [NativeName("SpvOpGroupSMaxNonUniformAMD")]
    GroupSMaxNonUniformAmd = 5007,

    [NativeName("SpvOpFragmentMaskFetchAMD")]
    FragmentMaskFetchAmd = 5011,

    [NativeName("SpvOpFragmentFetchAMD")]
    FragmentFetchAmd = 5012,

    [NativeName("SpvOpReadClockKHR")]
    ReadClockKhr = 5056,

    [NativeName("SpvOpAllocateNodePayloadsAMDX")]
    AllocateNodePayloadsAmdx = 5074,

    [NativeName("SpvOpEnqueueNodePayloadsAMDX")]
    EnqueueNodePayloadsAmdx = 5075,

    [NativeName("SpvOpTypeNodePayloadArrayAMDX")]
    TypeNodePayloadArrayAmdx = 5076,

    [NativeName("SpvOpFinishWritingNodePayloadAMDX")]
    FinishWritingNodePayloadAmdx = 5078,

    [NativeName("SpvOpNodePayloadArrayLengthAMDX")]
    NodePayloadArrayLengthAmdx = 5090,

    [NativeName("SpvOpIsNodePayloadValidAMDX")]
    IsNodePayloadValidAmdx = 5101,

    [NativeName("SpvOpConstantStringAMDX")]
    ConstantStringAmdx = 5103,

    [NativeName("SpvOpSpecConstantStringAMDX")]
    SpecConstantStringAmdx = 5104,

    [NativeName("SpvOpGroupNonUniformQuadAllKHR")]
    GroupNonUniformQuadAllKhr = 5110,

    [NativeName("SpvOpGroupNonUniformQuadAnyKHR")]
    GroupNonUniformQuadAnyKhr = 5111,

    [NativeName("SpvOpTypeBufferEXT")]
    TypeBufferExt = 5115,

    [NativeName("SpvOpBufferPointerEXT")]
    BufferPointerExt = 5119,

    [NativeName("SpvOpAbortKHR")]
    AbortKhr = 5121,

    [NativeName("SpvOpUntypedImageTexelPointerEXT")]
    UntypedImageTexelPointerExt = 5126,

    [NativeName("SpvOpMemberDecorateIdEXT")]
    MemberDecorateIdExt = 5127,

    [NativeName("SpvOpConstantSizeOfEXT")]
    ConstantSizeOfExt = 5129,

    [NativeName("SpvOpConstantDataKHR")]
    ConstantDataKhr = 5147,

    [NativeName("SpvOpSpecConstantDataKHR")]
    SpecConstantDataKhr = 5148,

    [NativeName("SpvOpPoisonKHR")]
    PoisonKhr = 5158,

    [NativeName("SpvOpFreezeKHR")]
    FreezeKhr = 5159,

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
    TypeVectorIdExt = 5288,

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

    [NativeName("SpvOpEmitMeshTasksEXT")]
    EmitMeshTasksExt = 5294,

    [NativeName("SpvOpSetMeshOutputsEXT")]
    SetMeshOutputsExt = 5295,

    [NativeName("SpvOpGroupNonUniformPartitionEXT")]
    GroupNonUniformPartitionExt = 5296,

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
    HitObjectRecordFromQueryExt = 5304,

    [NativeName("SpvOpHitObjectRecordMissEXT")]
    HitObjectRecordMissExt = 5305,

    [NativeName("SpvOpHitObjectRecordMissMotionEXT")]
    HitObjectRecordMissMotionExt = 5306,

    [NativeName("SpvOpHitObjectGetIntersectionTriangleVertexPositionsEXT")]
    HitObjectGetIntersectionTriangleVertexPositionsExt = 5307,

    [NativeName("SpvOpHitObjectGetRayFlagsEXT")]
    HitObjectGetRayFlagsExt = 5308,

    [NativeName("SpvOpHitObjectSetShaderBindingTableRecordIndexEXT")]
    HitObjectSetShaderBindingTableRecordIndexExt = 5309,

    [NativeName("SpvOpHitObjectReorderExecuteShaderEXT")]
    HitObjectReorderExecuteShaderExt = 5310,

    [NativeName("SpvOpHitObjectTraceReorderExecuteEXT")]
    HitObjectTraceReorderExecuteExt = 5311,

    [NativeName("SpvOpHitObjectTraceMotionReorderExecuteEXT")]
    HitObjectTraceMotionReorderExecuteExt = 5312,

    [NativeName("SpvOpTypeHitObjectEXT")]
    TypeHitObjectExt = 5313,

    [NativeName("SpvOpReorderThreadWithHintEXT")]
    ReorderThreadWithHintExt = 5314,

    [NativeName("SpvOpReorderThreadWithHitObjectEXT")]
    ReorderThreadWithHitObjectExt = 5315,

    [NativeName("SpvOpHitObjectTraceRayEXT")]
    HitObjectTraceRayExt = 5316,

    [NativeName("SpvOpHitObjectTraceRayMotionEXT")]
    HitObjectTraceRayMotionExt = 5317,

    [NativeName("SpvOpHitObjectRecordEmptyEXT")]
    HitObjectRecordEmptyExt = 5318,

    [NativeName("SpvOpHitObjectExecuteShaderEXT")]
    HitObjectExecuteShaderExt = 5319,

    [NativeName("SpvOpHitObjectGetCurrentTimeEXT")]
    HitObjectGetCurrentTimeExt = 5320,

    [NativeName("SpvOpHitObjectGetAttributesEXT")]
    HitObjectGetAttributesExt = 5321,

    [NativeName("SpvOpHitObjectGetHitKindEXT")]
    HitObjectGetHitKindExt = 5322,

    [NativeName("SpvOpHitObjectGetPrimitiveIndexEXT")]
    HitObjectGetPrimitiveIndexExt = 5323,

    [NativeName("SpvOpHitObjectGetGeometryIndexEXT")]
    HitObjectGetGeometryIndexExt = 5324,

    [NativeName("SpvOpHitObjectGetInstanceIdEXT")]
    HitObjectGetInstanceIdExt = 5325,

    [NativeName("SpvOpHitObjectGetInstanceCustomIndexEXT")]
    HitObjectGetInstanceCustomIndexExt = 5326,

    [NativeName("SpvOpHitObjectGetObjectRayOriginEXT")]
    HitObjectGetObjectRayOriginExt = 5327,

    [NativeName("SpvOpHitObjectGetObjectRayDirectionEXT")]
    HitObjectGetObjectRayDirectionExt = 5328,

    [NativeName("SpvOpHitObjectGetWorldRayDirectionEXT")]
    HitObjectGetWorldRayDirectionExt = 5329,

    [NativeName("SpvOpHitObjectGetWorldRayOriginEXT")]
    HitObjectGetWorldRayOriginExt = 5330,

    [NativeName("SpvOpHitObjectGetObjectToWorldEXT")]
    HitObjectGetObjectToWorldExt = 5331,

    [NativeName("SpvOpHitObjectGetWorldToObjectEXT")]
    HitObjectGetWorldToObjectExt = 5332,

    [NativeName("SpvOpHitObjectGetRayTMaxEXT")]
    HitObjectGetRayTMaxExt = 5333,

    [NativeName("SpvOpReportIntersectionKHR")]
    ReportIntersectionKhr = 5334,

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
    RayQueryGetIntersectionTriangleVertexPositionsKhr = 5340,

    [NativeName("SpvOpTypeAccelerationStructureKHR")]
    TypeAccelerationStructureKhr = 5341,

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
    HitObjectGetRayTMinExt = 5347,

    [NativeName("SpvOpHitObjectGetShaderBindingTableRecordIndexEXT")]
    HitObjectGetShaderBindingTableRecordIndexExt = 5348,

    [NativeName("SpvOpHitObjectGetShaderRecordBufferHandleEXT")]
    HitObjectGetShaderRecordBufferHandleExt = 5349,

    [NativeName("SpvOpHitObjectIsEmptyEXT")]
    HitObjectIsEmptyExt = 5350,

    [NativeName("SpvOpHitObjectIsHitEXT")]
    HitObjectIsHitExt = 5351,

    [NativeName("SpvOpHitObjectIsMissEXT")]
    HitObjectIsMissExt = 5352,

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

    [NativeName("SpvOpBeginInvocationInterlockEXT")]
    BeginInvocationInterlockExt = 5364,

    [NativeName("SpvOpEndInvocationInterlockEXT")]
    EndInvocationInterlockExt = 5365,

    [NativeName("SpvOpCooperativeMatrixReduceNV")]
    CooperativeMatrixReduceNV = 5366,

    [NativeName("SpvOpCooperativeMatrixLoadTensorNV")]
    CooperativeMatrixLoadTensorNV = 5367,

    [NativeName("SpvOpCooperativeMatrixStoreTensorNV")]
    CooperativeMatrixStoreTensorNV = 5368,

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
    DemoteToHelperInvocationExt = 5380,

    [NativeName("SpvOpIsHelperInvocationEXT")]
    IsHelperInvocationExt = 5381,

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
    ConvertImageToUnv = 5393,

    [NativeName("SpvOpConvertSamplerToUNV")]
    ConvertSamplerToUnv = 5394,

    [NativeName("SpvOpConvertUToSampledImageNV")]
    ConvertUToSampledImageNV = 5395,

    [NativeName("SpvOpConvertSampledImageToUNV")]
    ConvertSampledImageToUnv = 5396,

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
    SubgroupShuffleIntel = 5571,

    [NativeName("SpvOpSubgroupShuffleDownINTEL")]
    SubgroupShuffleDownIntel = 5572,

    [NativeName("SpvOpSubgroupShuffleUpINTEL")]
    SubgroupShuffleUpIntel = 5573,

    [NativeName("SpvOpSubgroupShuffleXorINTEL")]
    SubgroupShuffleXorIntel = 5574,

    [NativeName("SpvOpSubgroupBlockReadINTEL")]
    SubgroupBlockReadIntel = 5575,

    [NativeName("SpvOpSubgroupBlockWriteINTEL")]
    SubgroupBlockWriteIntel = 5576,

    [NativeName("SpvOpSubgroupImageBlockReadINTEL")]
    SubgroupImageBlockReadIntel = 5577,

    [NativeName("SpvOpSubgroupImageBlockWriteINTEL")]
    SubgroupImageBlockWriteIntel = 5578,

    [NativeName("SpvOpSubgroupImageMediaBlockReadINTEL")]
    SubgroupImageMediaBlockReadIntel = 5580,

    [NativeName("SpvOpSubgroupImageMediaBlockWriteINTEL")]
    SubgroupImageMediaBlockWriteIntel = 5581,

    [NativeName("SpvOpUCountLeadingZerosINTEL")]
    UCountLeadingZerosIntel = 5585,

    [NativeName("SpvOpUCountTrailingZerosINTEL")]
    UCountTrailingZerosIntel = 5586,

    [NativeName("SpvOpAbsISubINTEL")]
    AbsISubIntel = 5587,

    [NativeName("SpvOpAbsUSubINTEL")]
    AbsUSubIntel = 5588,

    [NativeName("SpvOpIAddSatINTEL")]
    IAddSatIntel = 5589,

    [NativeName("SpvOpUAddSatINTEL")]
    UAddSatIntel = 5590,

    [NativeName("SpvOpIAverageINTEL")]
    IAverageIntel = 5591,

    [NativeName("SpvOpUAverageINTEL")]
    UAverageIntel = 5592,

    [NativeName("SpvOpIAverageRoundedINTEL")]
    IAverageRoundedIntel = 5593,

    [NativeName("SpvOpUAverageRoundedINTEL")]
    UAverageRoundedIntel = 5594,

    [NativeName("SpvOpISubSatINTEL")]
    ISubSatIntel = 5595,

    [NativeName("SpvOpUSubSatINTEL")]
    USubSatIntel = 5596,

    [NativeName("SpvOpIMul32x16INTEL")]
    IMul32x16Intel = 5597,

    [NativeName("SpvOpUMul32x16INTEL")]
    UMul32x16Intel = 5598,

    [NativeName("SpvOpConstantFunctionPointerINTEL")]
    ConstantFunctionPointerIntel = 5600,

    [NativeName("SpvOpFunctionPointerCallINTEL")]
    FunctionPointerCallIntel = 5601,

    [NativeName("SpvOpAsmTargetINTEL")]
    AsmTargetIntel = 5609,

    [NativeName("SpvOpAsmINTEL")]
    AsmIntel = 5610,

    [NativeName("SpvOpAsmCallINTEL")]
    AsmCallIntel = 5611,

    [NativeName("SpvOpAtomicFMinEXT")]
    AtomicFMinExt = 5614,

    [NativeName("SpvOpAtomicFMaxEXT")]
    AtomicFMaxExt = 5615,

    [NativeName("SpvOpAssumeTrueKHR")]
    AssumeTrueKhr = 5630,

    [NativeName("SpvOpExpectKHR")]
    ExpectKhr = 5631,

    [NativeName("SpvOpDecorateString")]
    DecorateString = 5632,

    [NativeName("SpvOpDecorateStringGOOGLE")]
    DecorateStringGoogle = 5632,

    [NativeName("SpvOpMemberDecorateString")]
    MemberDecorateString = 5633,

    [NativeName("SpvOpMemberDecorateStringGOOGLE")]
    MemberDecorateStringGoogle = 5633,

    [NativeName("SpvOpVmeImageINTEL")]
    VmeImageIntel = 5699,

    [NativeName("SpvOpTypeVmeImageINTEL")]
    TypeVmeImageIntel = 5700,

    [NativeName("SpvOpTypeAvcImePayloadINTEL")]
    TypeAvcImePayloadIntel = 5701,

    [NativeName("SpvOpTypeAvcRefPayloadINTEL")]
    TypeAvcRefPayloadIntel = 5702,

    [NativeName("SpvOpTypeAvcSicPayloadINTEL")]
    TypeAvcSicPayloadIntel = 5703,

    [NativeName("SpvOpTypeAvcMcePayloadINTEL")]
    TypeAvcMcePayloadIntel = 5704,

    [NativeName("SpvOpTypeAvcMceResultINTEL")]
    TypeAvcMceResultIntel = 5705,

    [NativeName("SpvOpTypeAvcImeResultINTEL")]
    TypeAvcImeResultIntel = 5706,

    [NativeName("SpvOpTypeAvcImeResultSingleReferenceStreamoutINTEL")]
    TypeAvcImeResultSingleReferenceStreamoutIntel = 5707,

    [NativeName("SpvOpTypeAvcImeResultDualReferenceStreamoutINTEL")]
    TypeAvcImeResultDualReferenceStreamoutIntel = 5708,

    [NativeName("SpvOpTypeAvcImeSingleReferenceStreaminINTEL")]
    TypeAvcImeSingleReferenceStreaminIntel = 5709,

    [NativeName("SpvOpTypeAvcImeDualReferenceStreaminINTEL")]
    TypeAvcImeDualReferenceStreaminIntel = 5710,

    [NativeName("SpvOpTypeAvcRefResultINTEL")]
    TypeAvcRefResultIntel = 5711,

    [NativeName("SpvOpTypeAvcSicResultINTEL")]
    TypeAvcSicResultIntel = 5712,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultInterBaseMultiReferencePenaltyINTEL")]
    SubgroupAvcMceGetDefaultInterBaseMultiReferencePenaltyIntel = 5713,

    [NativeName("SpvOpSubgroupAvcMceSetInterBaseMultiReferencePenaltyINTEL")]
    SubgroupAvcMceSetInterBaseMultiReferencePenaltyIntel = 5714,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultInterShapePenaltyINTEL")]
    SubgroupAvcMceGetDefaultInterShapePenaltyIntel = 5715,

    [NativeName("SpvOpSubgroupAvcMceSetInterShapePenaltyINTEL")]
    SubgroupAvcMceSetInterShapePenaltyIntel = 5716,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultInterDirectionPenaltyINTEL")]
    SubgroupAvcMceGetDefaultInterDirectionPenaltyIntel = 5717,

    [NativeName("SpvOpSubgroupAvcMceSetInterDirectionPenaltyINTEL")]
    SubgroupAvcMceSetInterDirectionPenaltyIntel = 5718,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultIntraLumaShapePenaltyINTEL")]
    SubgroupAvcMceGetDefaultIntraLumaShapePenaltyIntel = 5719,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultInterMotionVectorCostTableINTEL")]
    SubgroupAvcMceGetDefaultInterMotionVectorCostTableIntel = 5720,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultHighPenaltyCostTableINTEL")]
    SubgroupAvcMceGetDefaultHighPenaltyCostTableIntel = 5721,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultMediumPenaltyCostTableINTEL")]
    SubgroupAvcMceGetDefaultMediumPenaltyCostTableIntel = 5722,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultLowPenaltyCostTableINTEL")]
    SubgroupAvcMceGetDefaultLowPenaltyCostTableIntel = 5723,

    [NativeName("SpvOpSubgroupAvcMceSetMotionVectorCostFunctionINTEL")]
    SubgroupAvcMceSetMotionVectorCostFunctionIntel = 5724,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultIntraLumaModePenaltyINTEL")]
    SubgroupAvcMceGetDefaultIntraLumaModePenaltyIntel = 5725,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultNonDcLumaIntraPenaltyINTEL")]
    SubgroupAvcMceGetDefaultNonDcLumaIntraPenaltyIntel = 5726,

    [NativeName("SpvOpSubgroupAvcMceGetDefaultIntraChromaModeBasePenaltyINTEL")]
    SubgroupAvcMceGetDefaultIntraChromaModeBasePenaltyIntel = 5727,

    [NativeName("SpvOpSubgroupAvcMceSetAcOnlyHaarINTEL")]
    SubgroupAvcMceSetAcOnlyHaarIntel = 5728,

    [NativeName("SpvOpSubgroupAvcMceSetSourceInterlacedFieldPolarityINTEL")]
    SubgroupAvcMceSetSourceInterlacedFieldPolarityIntel = 5729,

    [NativeName("SpvOpSubgroupAvcMceSetSingleReferenceInterlacedFieldPolarityINTEL")]
    SubgroupAvcMceSetSingleReferenceInterlacedFieldPolarityIntel = 5730,

    [NativeName("SpvOpSubgroupAvcMceSetDualReferenceInterlacedFieldPolaritiesINTEL")]
    SubgroupAvcMceSetDualReferenceInterlacedFieldPolaritiesIntel = 5731,

    [NativeName("SpvOpSubgroupAvcMceConvertToImePayloadINTEL")]
    SubgroupAvcMceConvertToImePayloadIntel = 5732,

    [NativeName("SpvOpSubgroupAvcMceConvertToImeResultINTEL")]
    SubgroupAvcMceConvertToImeResultIntel = 5733,

    [NativeName("SpvOpSubgroupAvcMceConvertToRefPayloadINTEL")]
    SubgroupAvcMceConvertToRefPayloadIntel = 5734,

    [NativeName("SpvOpSubgroupAvcMceConvertToRefResultINTEL")]
    SubgroupAvcMceConvertToRefResultIntel = 5735,

    [NativeName("SpvOpSubgroupAvcMceConvertToSicPayloadINTEL")]
    SubgroupAvcMceConvertToSicPayloadIntel = 5736,

    [NativeName("SpvOpSubgroupAvcMceConvertToSicResultINTEL")]
    SubgroupAvcMceConvertToSicResultIntel = 5737,

    [NativeName("SpvOpSubgroupAvcMceGetMotionVectorsINTEL")]
    SubgroupAvcMceGetMotionVectorsIntel = 5738,

    [NativeName("SpvOpSubgroupAvcMceGetInterDistortionsINTEL")]
    SubgroupAvcMceGetInterDistortionsIntel = 5739,

    [NativeName("SpvOpSubgroupAvcMceGetBestInterDistortionsINTEL")]
    SubgroupAvcMceGetBestInterDistortionsIntel = 5740,

    [NativeName("SpvOpSubgroupAvcMceGetInterMajorShapeINTEL")]
    SubgroupAvcMceGetInterMajorShapeIntel = 5741,

    [NativeName("SpvOpSubgroupAvcMceGetInterMinorShapeINTEL")]
    SubgroupAvcMceGetInterMinorShapeIntel = 5742,

    [NativeName("SpvOpSubgroupAvcMceGetInterDirectionsINTEL")]
    SubgroupAvcMceGetInterDirectionsIntel = 5743,

    [NativeName("SpvOpSubgroupAvcMceGetInterMotionVectorCountINTEL")]
    SubgroupAvcMceGetInterMotionVectorCountIntel = 5744,

    [NativeName("SpvOpSubgroupAvcMceGetInterReferenceIdsINTEL")]
    SubgroupAvcMceGetInterReferenceIdsIntel = 5745,

    [NativeName("SpvOpSubgroupAvcMceGetInterReferenceInterlacedFieldPolaritiesINTEL")]
    SubgroupAvcMceGetInterReferenceInterlacedFieldPolaritiesIntel = 5746,

    [NativeName("SpvOpSubgroupAvcImeInitializeINTEL")]
    SubgroupAvcImeInitializeIntel = 5747,

    [NativeName("SpvOpSubgroupAvcImeSetSingleReferenceINTEL")]
    SubgroupAvcImeSetSingleReferenceIntel = 5748,

    [NativeName("SpvOpSubgroupAvcImeSetDualReferenceINTEL")]
    SubgroupAvcImeSetDualReferenceIntel = 5749,

    [NativeName("SpvOpSubgroupAvcImeRefWindowSizeINTEL")]
    SubgroupAvcImeRefWindowSizeIntel = 5750,

    [NativeName("SpvOpSubgroupAvcImeAdjustRefOffsetINTEL")]
    SubgroupAvcImeAdjustRefOffsetIntel = 5751,

    [NativeName("SpvOpSubgroupAvcImeConvertToMcePayloadINTEL")]
    SubgroupAvcImeConvertToMcePayloadIntel = 5752,

    [NativeName("SpvOpSubgroupAvcImeSetMaxMotionVectorCountINTEL")]
    SubgroupAvcImeSetMaxMotionVectorCountIntel = 5753,

    [NativeName("SpvOpSubgroupAvcImeSetUnidirectionalMixDisableINTEL")]
    SubgroupAvcImeSetUnidirectionalMixDisableIntel = 5754,

    [NativeName("SpvOpSubgroupAvcImeSetEarlySearchTerminationThresholdINTEL")]
    SubgroupAvcImeSetEarlySearchTerminationThresholdIntel = 5755,

    [NativeName("SpvOpSubgroupAvcImeSetWeightedSadINTEL")]
    SubgroupAvcImeSetWeightedSadIntel = 5756,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithSingleReferenceINTEL")]
    SubgroupAvcImeEvaluateWithSingleReferenceIntel = 5757,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithDualReferenceINTEL")]
    SubgroupAvcImeEvaluateWithDualReferenceIntel = 5758,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithSingleReferenceStreaminINTEL")]
    SubgroupAvcImeEvaluateWithSingleReferenceStreaminIntel = 5759,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithDualReferenceStreaminINTEL")]
    SubgroupAvcImeEvaluateWithDualReferenceStreaminIntel = 5760,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithSingleReferenceStreamoutINTEL")]
    SubgroupAvcImeEvaluateWithSingleReferenceStreamoutIntel = 5761,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithDualReferenceStreamoutINTEL")]
    SubgroupAvcImeEvaluateWithDualReferenceStreamoutIntel = 5762,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithSingleReferenceStreaminoutINTEL")]
    SubgroupAvcImeEvaluateWithSingleReferenceStreaminoutIntel = 5763,

    [NativeName("SpvOpSubgroupAvcImeEvaluateWithDualReferenceStreaminoutINTEL")]
    SubgroupAvcImeEvaluateWithDualReferenceStreaminoutIntel = 5764,

    [NativeName("SpvOpSubgroupAvcImeConvertToMceResultINTEL")]
    SubgroupAvcImeConvertToMceResultIntel = 5765,

    [NativeName("SpvOpSubgroupAvcImeGetSingleReferenceStreaminINTEL")]
    SubgroupAvcImeGetSingleReferenceStreaminIntel = 5766,

    [NativeName("SpvOpSubgroupAvcImeGetDualReferenceStreaminINTEL")]
    SubgroupAvcImeGetDualReferenceStreaminIntel = 5767,

    [NativeName("SpvOpSubgroupAvcImeStripSingleReferenceStreamoutINTEL")]
    SubgroupAvcImeStripSingleReferenceStreamoutIntel = 5768,

    [NativeName("SpvOpSubgroupAvcImeStripDualReferenceStreamoutINTEL")]
    SubgroupAvcImeStripDualReferenceStreamoutIntel = 5769,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutSingleReferenceMajorShapeMotionVectorsINTEL")]
    SubgroupAvcImeGetStreamoutSingleReferenceMajorShapeMotionVectorsIntel = 5770,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutSingleReferenceMajorShapeDistortionsINTEL")]
    SubgroupAvcImeGetStreamoutSingleReferenceMajorShapeDistortionsIntel = 5771,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutSingleReferenceMajorShapeReferenceIdsINTEL")]
    SubgroupAvcImeGetStreamoutSingleReferenceMajorShapeReferenceIdsIntel = 5772,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutDualReferenceMajorShapeMotionVectorsINTEL")]
    SubgroupAvcImeGetStreamoutDualReferenceMajorShapeMotionVectorsIntel = 5773,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutDualReferenceMajorShapeDistortionsINTEL")]
    SubgroupAvcImeGetStreamoutDualReferenceMajorShapeDistortionsIntel = 5774,

    [NativeName("SpvOpSubgroupAvcImeGetStreamoutDualReferenceMajorShapeReferenceIdsINTEL")]
    SubgroupAvcImeGetStreamoutDualReferenceMajorShapeReferenceIdsIntel = 5775,

    [NativeName("SpvOpSubgroupAvcImeGetBorderReachedINTEL")]
    SubgroupAvcImeGetBorderReachedIntel = 5776,

    [NativeName("SpvOpSubgroupAvcImeGetTruncatedSearchIndicationINTEL")]
    SubgroupAvcImeGetTruncatedSearchIndicationIntel = 5777,

    [NativeName("SpvOpSubgroupAvcImeGetUnidirectionalEarlySearchTerminationINTEL")]
    SubgroupAvcImeGetUnidirectionalEarlySearchTerminationIntel = 5778,

    [NativeName("SpvOpSubgroupAvcImeGetWeightingPatternMinimumMotionVectorINTEL")]
    SubgroupAvcImeGetWeightingPatternMinimumMotionVectorIntel = 5779,

    [NativeName("SpvOpSubgroupAvcImeGetWeightingPatternMinimumDistortionINTEL")]
    SubgroupAvcImeGetWeightingPatternMinimumDistortionIntel = 5780,

    [NativeName("SpvOpSubgroupAvcFmeInitializeINTEL")]
    SubgroupAvcFmeInitializeIntel = 5781,

    [NativeName("SpvOpSubgroupAvcBmeInitializeINTEL")]
    SubgroupAvcBmeInitializeIntel = 5782,

    [NativeName("SpvOpSubgroupAvcRefConvertToMcePayloadINTEL")]
    SubgroupAvcRefConvertToMcePayloadIntel = 5783,

    [NativeName("SpvOpSubgroupAvcRefSetBidirectionalMixDisableINTEL")]
    SubgroupAvcRefSetBidirectionalMixDisableIntel = 5784,

    [NativeName("SpvOpSubgroupAvcRefSetBilinearFilterEnableINTEL")]
    SubgroupAvcRefSetBilinearFilterEnableIntel = 5785,

    [NativeName("SpvOpSubgroupAvcRefEvaluateWithSingleReferenceINTEL")]
    SubgroupAvcRefEvaluateWithSingleReferenceIntel = 5786,

    [NativeName("SpvOpSubgroupAvcRefEvaluateWithDualReferenceINTEL")]
    SubgroupAvcRefEvaluateWithDualReferenceIntel = 5787,

    [NativeName("SpvOpSubgroupAvcRefEvaluateWithMultiReferenceINTEL")]
    SubgroupAvcRefEvaluateWithMultiReferenceIntel = 5788,

    [NativeName("SpvOpSubgroupAvcRefEvaluateWithMultiReferenceInterlacedINTEL")]
    SubgroupAvcRefEvaluateWithMultiReferenceInterlacedIntel = 5789,

    [NativeName("SpvOpSubgroupAvcRefConvertToMceResultINTEL")]
    SubgroupAvcRefConvertToMceResultIntel = 5790,

    [NativeName("SpvOpSubgroupAvcSicInitializeINTEL")]
    SubgroupAvcSicInitializeIntel = 5791,

    [NativeName("SpvOpSubgroupAvcSicConfigureSkcINTEL")]
    SubgroupAvcSicConfigureSkcIntel = 5792,

    [NativeName("SpvOpSubgroupAvcSicConfigureIpeLumaINTEL")]
    SubgroupAvcSicConfigureIpeLumaIntel = 5793,

    [NativeName("SpvOpSubgroupAvcSicConfigureIpeLumaChromaINTEL")]
    SubgroupAvcSicConfigureIpeLumaChromaIntel = 5794,

    [NativeName("SpvOpSubgroupAvcSicGetMotionVectorMaskINTEL")]
    SubgroupAvcSicGetMotionVectorMaskIntel = 5795,

    [NativeName("SpvOpSubgroupAvcSicConvertToMcePayloadINTEL")]
    SubgroupAvcSicConvertToMcePayloadIntel = 5796,

    [NativeName("SpvOpSubgroupAvcSicSetIntraLumaShapePenaltyINTEL")]
    SubgroupAvcSicSetIntraLumaShapePenaltyIntel = 5797,

    [NativeName("SpvOpSubgroupAvcSicSetIntraLumaModeCostFunctionINTEL")]
    SubgroupAvcSicSetIntraLumaModeCostFunctionIntel = 5798,

    [NativeName("SpvOpSubgroupAvcSicSetIntraChromaModeCostFunctionINTEL")]
    SubgroupAvcSicSetIntraChromaModeCostFunctionIntel = 5799,

    [NativeName("SpvOpSubgroupAvcSicSetBilinearFilterEnableINTEL")]
    SubgroupAvcSicSetBilinearFilterEnableIntel = 5800,

    [NativeName("SpvOpSubgroupAvcSicSetSkcForwardTransformEnableINTEL")]
    SubgroupAvcSicSetSkcForwardTransformEnableIntel = 5801,

    [NativeName("SpvOpSubgroupAvcSicSetBlockBasedRawSkipSadINTEL")]
    SubgroupAvcSicSetBlockBasedRawSkipSadIntel = 5802,

    [NativeName("SpvOpSubgroupAvcSicEvaluateIpeINTEL")]
    SubgroupAvcSicEvaluateIpeIntel = 5803,

    [NativeName("SpvOpSubgroupAvcSicEvaluateWithSingleReferenceINTEL")]
    SubgroupAvcSicEvaluateWithSingleReferenceIntel = 5804,

    [NativeName("SpvOpSubgroupAvcSicEvaluateWithDualReferenceINTEL")]
    SubgroupAvcSicEvaluateWithDualReferenceIntel = 5805,

    [NativeName("SpvOpSubgroupAvcSicEvaluateWithMultiReferenceINTEL")]
    SubgroupAvcSicEvaluateWithMultiReferenceIntel = 5806,

    [NativeName("SpvOpSubgroupAvcSicEvaluateWithMultiReferenceInterlacedINTEL")]
    SubgroupAvcSicEvaluateWithMultiReferenceInterlacedIntel = 5807,

    [NativeName("SpvOpSubgroupAvcSicConvertToMceResultINTEL")]
    SubgroupAvcSicConvertToMceResultIntel = 5808,

    [NativeName("SpvOpSubgroupAvcSicGetIpeLumaShapeINTEL")]
    SubgroupAvcSicGetIpeLumaShapeIntel = 5809,

    [NativeName("SpvOpSubgroupAvcSicGetBestIpeLumaDistortionINTEL")]
    SubgroupAvcSicGetBestIpeLumaDistortionIntel = 5810,

    [NativeName("SpvOpSubgroupAvcSicGetBestIpeChromaDistortionINTEL")]
    SubgroupAvcSicGetBestIpeChromaDistortionIntel = 5811,

    [NativeName("SpvOpSubgroupAvcSicGetPackedIpeLumaModesINTEL")]
    SubgroupAvcSicGetPackedIpeLumaModesIntel = 5812,

    [NativeName("SpvOpSubgroupAvcSicGetIpeChromaModeINTEL")]
    SubgroupAvcSicGetIpeChromaModeIntel = 5813,

    [NativeName("SpvOpSubgroupAvcSicGetPackedSkcLumaCountThresholdINTEL")]
    SubgroupAvcSicGetPackedSkcLumaCountThresholdIntel = 5814,

    [NativeName("SpvOpSubgroupAvcSicGetPackedSkcLumaSumThresholdINTEL")]
    SubgroupAvcSicGetPackedSkcLumaSumThresholdIntel = 5815,

    [NativeName("SpvOpSubgroupAvcSicGetInterRawSadsINTEL")]
    SubgroupAvcSicGetInterRawSadsIntel = 5816,

    [NativeName("SpvOpVariableLengthArrayINTEL")]
    VariableLengthArrayIntel = 5818,

    [NativeName("SpvOpSaveMemoryINTEL")]
    SaveMemoryIntel = 5819,

    [NativeName("SpvOpRestoreMemoryINTEL")]
    RestoreMemoryIntel = 5820,

    [NativeName("SpvOpArbitraryFloatSinCosPiALTERA")]
    ArbitraryFloatSinCosPiAltera = 5840,

    [NativeName("SpvOpArbitraryFloatSinCosPiINTEL")]
    ArbitraryFloatSinCosPiIntel = 5840,

    [NativeName("SpvOpArbitraryFloatCastALTERA")]
    ArbitraryFloatCastAltera = 5841,

    [NativeName("SpvOpArbitraryFloatCastINTEL")]
    ArbitraryFloatCastIntel = 5841,

    [NativeName("SpvOpArbitraryFloatCastFromIntALTERA")]
    ArbitraryFloatCastFromIntAltera = 5842,

    [NativeName("SpvOpArbitraryFloatCastFromIntINTEL")]
    ArbitraryFloatCastFromIntIntel = 5842,

    [NativeName("SpvOpArbitraryFloatCastToIntALTERA")]
    ArbitraryFloatCastToIntAltera = 5843,

    [NativeName("SpvOpArbitraryFloatCastToIntINTEL")]
    ArbitraryFloatCastToIntIntel = 5843,

    [NativeName("SpvOpArbitraryFloatAddALTERA")]
    ArbitraryFloatAddAltera = 5846,

    [NativeName("SpvOpArbitraryFloatAddINTEL")]
    ArbitraryFloatAddIntel = 5846,

    [NativeName("SpvOpArbitraryFloatSubALTERA")]
    ArbitraryFloatSubAltera = 5847,

    [NativeName("SpvOpArbitraryFloatSubINTEL")]
    ArbitraryFloatSubIntel = 5847,

    [NativeName("SpvOpArbitraryFloatMulALTERA")]
    ArbitraryFloatMulAltera = 5848,

    [NativeName("SpvOpArbitraryFloatMulINTEL")]
    ArbitraryFloatMulIntel = 5848,

    [NativeName("SpvOpArbitraryFloatDivALTERA")]
    ArbitraryFloatDivAltera = 5849,

    [NativeName("SpvOpArbitraryFloatDivINTEL")]
    ArbitraryFloatDivIntel = 5849,

    [NativeName("SpvOpArbitraryFloatGTALTERA")]
    ArbitraryFloatGtaltera = 5850,

    [NativeName("SpvOpArbitraryFloatGTINTEL")]
    ArbitraryFloatGtintel = 5850,

    [NativeName("SpvOpArbitraryFloatGEALTERA")]
    ArbitraryFloatGealtera = 5851,

    [NativeName("SpvOpArbitraryFloatGEINTEL")]
    ArbitraryFloatGeintel = 5851,

    [NativeName("SpvOpArbitraryFloatLTALTERA")]
    ArbitraryFloatLtaltera = 5852,

    [NativeName("SpvOpArbitraryFloatLTINTEL")]
    ArbitraryFloatLtintel = 5852,

    [NativeName("SpvOpArbitraryFloatLEALTERA")]
    ArbitraryFloatLealtera = 5853,

    [NativeName("SpvOpArbitraryFloatLEINTEL")]
    ArbitraryFloatLeintel = 5853,

    [NativeName("SpvOpArbitraryFloatEQALTERA")]
    ArbitraryFloatEqaltera = 5854,

    [NativeName("SpvOpArbitraryFloatEQINTEL")]
    ArbitraryFloatEqintel = 5854,

    [NativeName("SpvOpArbitraryFloatRecipALTERA")]
    ArbitraryFloatRecipAltera = 5855,

    [NativeName("SpvOpArbitraryFloatRecipINTEL")]
    ArbitraryFloatRecipIntel = 5855,

    [NativeName("SpvOpArbitraryFloatRSqrtALTERA")]
    ArbitraryFloatRSqrtAltera = 5856,

    [NativeName("SpvOpArbitraryFloatRSqrtINTEL")]
    ArbitraryFloatRSqrtIntel = 5856,

    [NativeName("SpvOpArbitraryFloatCbrtALTERA")]
    ArbitraryFloatCbrtAltera = 5857,

    [NativeName("SpvOpArbitraryFloatCbrtINTEL")]
    ArbitraryFloatCbrtIntel = 5857,

    [NativeName("SpvOpArbitraryFloatHypotALTERA")]
    ArbitraryFloatHypotAltera = 5858,

    [NativeName("SpvOpArbitraryFloatHypotINTEL")]
    ArbitraryFloatHypotIntel = 5858,

    [NativeName("SpvOpArbitraryFloatSqrtALTERA")]
    ArbitraryFloatSqrtAltera = 5859,

    [NativeName("SpvOpArbitraryFloatSqrtINTEL")]
    ArbitraryFloatSqrtIntel = 5859,

    [NativeName("SpvOpArbitraryFloatLogINTEL")]
    ArbitraryFloatLogIntel = 5860,

    [NativeName("SpvOpArbitraryFloatLog2INTEL")]
    ArbitraryFloatLog2Intel = 5861,

    [NativeName("SpvOpArbitraryFloatLog10INTEL")]
    ArbitraryFloatLog10Intel = 5862,

    [NativeName("SpvOpArbitraryFloatLog1pINTEL")]
    ArbitraryFloatLog1PIntel = 5863,

    [NativeName("SpvOpArbitraryFloatExpINTEL")]
    ArbitraryFloatExpIntel = 5864,

    [NativeName("SpvOpArbitraryFloatExp2INTEL")]
    ArbitraryFloatExp2Intel = 5865,

    [NativeName("SpvOpArbitraryFloatExp10INTEL")]
    ArbitraryFloatExp10Intel = 5866,

    [NativeName("SpvOpArbitraryFloatExpm1INTEL")]
    ArbitraryFloatExpm1Intel = 5867,

    [NativeName("SpvOpArbitraryFloatSinINTEL")]
    ArbitraryFloatSinIntel = 5868,

    [NativeName("SpvOpArbitraryFloatCosINTEL")]
    ArbitraryFloatCosIntel = 5869,

    [NativeName("SpvOpArbitraryFloatSinCosINTEL")]
    ArbitraryFloatSinCosIntel = 5870,

    [NativeName("SpvOpArbitraryFloatSinPiINTEL")]
    ArbitraryFloatSinPiIntel = 5871,

    [NativeName("SpvOpArbitraryFloatCosPiINTEL")]
    ArbitraryFloatCosPiIntel = 5872,

    [NativeName("SpvOpArbitraryFloatASinINTEL")]
    ArbitraryFloatASinIntel = 5873,

    [NativeName("SpvOpArbitraryFloatASinPiINTEL")]
    ArbitraryFloatASinPiIntel = 5874,

    [NativeName("SpvOpArbitraryFloatACosINTEL")]
    ArbitraryFloatACosIntel = 5875,

    [NativeName("SpvOpArbitraryFloatACosPiINTEL")]
    ArbitraryFloatACosPiIntel = 5876,

    [NativeName("SpvOpArbitraryFloatATanINTEL")]
    ArbitraryFloatATanIntel = 5877,

    [NativeName("SpvOpArbitraryFloatATanPiINTEL")]
    ArbitraryFloatATanPiIntel = 5878,

    [NativeName("SpvOpArbitraryFloatATan2INTEL")]
    ArbitraryFloatATan2Intel = 5879,

    [NativeName("SpvOpArbitraryFloatPowINTEL")]
    ArbitraryFloatPowIntel = 5880,

    [NativeName("SpvOpArbitraryFloatPowRINTEL")]
    ArbitraryFloatPowRintel = 5881,

    [NativeName("SpvOpArbitraryFloatPowNINTEL")]
    ArbitraryFloatPowNintel = 5882,

    [NativeName("SpvOpLoopControlINTEL")]
    LoopControlIntel = 5887,

    [NativeName("SpvOpAliasDomainDeclINTEL")]
    AliasDomainDeclIntel = 5911,

    [NativeName("SpvOpAliasScopeDeclINTEL")]
    AliasScopeDeclIntel = 5912,

    [NativeName("SpvOpAliasScopeListDeclINTEL")]
    AliasScopeListDeclIntel = 5913,

    [NativeName("SpvOpFixedSqrtALTERA")]
    FixedSqrtAltera = 5923,

    [NativeName("SpvOpFixedSqrtINTEL")]
    FixedSqrtIntel = 5923,

    [NativeName("SpvOpFixedRecipALTERA")]
    FixedRecipAltera = 5924,

    [NativeName("SpvOpFixedRecipINTEL")]
    FixedRecipIntel = 5924,

    [NativeName("SpvOpFixedRsqrtALTERA")]
    FixedRsqrtAltera = 5925,

    [NativeName("SpvOpFixedRsqrtINTEL")]
    FixedRsqrtIntel = 5925,

    [NativeName("SpvOpFixedSinALTERA")]
    FixedSinAltera = 5926,

    [NativeName("SpvOpFixedSinINTEL")]
    FixedSinIntel = 5926,

    [NativeName("SpvOpFixedCosALTERA")]
    FixedCosAltera = 5927,

    [NativeName("SpvOpFixedCosINTEL")]
    FixedCosIntel = 5927,

    [NativeName("SpvOpFixedSinCosALTERA")]
    FixedSinCosAltera = 5928,

    [NativeName("SpvOpFixedSinCosINTEL")]
    FixedSinCosIntel = 5928,

    [NativeName("SpvOpFixedSinPiALTERA")]
    FixedSinPiAltera = 5929,

    [NativeName("SpvOpFixedSinPiINTEL")]
    FixedSinPiIntel = 5929,

    [NativeName("SpvOpFixedCosPiALTERA")]
    FixedCosPiAltera = 5930,

    [NativeName("SpvOpFixedCosPiINTEL")]
    FixedCosPiIntel = 5930,

    [NativeName("SpvOpFixedSinCosPiALTERA")]
    FixedSinCosPiAltera = 5931,

    [NativeName("SpvOpFixedSinCosPiINTEL")]
    FixedSinCosPiIntel = 5931,

    [NativeName("SpvOpFixedLogALTERA")]
    FixedLogAltera = 5932,

    [NativeName("SpvOpFixedLogINTEL")]
    FixedLogIntel = 5932,

    [NativeName("SpvOpFixedExpALTERA")]
    FixedExpAltera = 5933,

    [NativeName("SpvOpFixedExpINTEL")]
    FixedExpIntel = 5933,

    [NativeName("SpvOpPtrCastToCrossWorkgroupALTERA")]
    PtrCastToCrossWorkgroupAltera = 5934,

    [NativeName("SpvOpPtrCastToCrossWorkgroupINTEL")]
    PtrCastToCrossWorkgroupIntel = 5934,

    [NativeName("SpvOpCrossWorkgroupCastToPtrALTERA")]
    CrossWorkgroupCastToPtrAltera = 5938,

    [NativeName("SpvOpCrossWorkgroupCastToPtrINTEL")]
    CrossWorkgroupCastToPtrIntel = 5938,

    [NativeName("SpvOpReadPipeBlockingALTERA")]
    ReadPipeBlockingAltera = 5946,

    [NativeName("SpvOpReadPipeBlockingINTEL")]
    ReadPipeBlockingIntel = 5946,

    [NativeName("SpvOpWritePipeBlockingALTERA")]
    WritePipeBlockingAltera = 5947,

    [NativeName("SpvOpWritePipeBlockingINTEL")]
    WritePipeBlockingIntel = 5947,

    [NativeName("SpvOpFPGARegALTERA")]
    FpgaRegAltera = 5949,

    [NativeName("SpvOpFPGARegINTEL")]
    FpgaRegIntel = 5949,

    [NativeName("SpvOpRayQueryGetRayTMinKHR")]
    RayQueryGetRayTMinKhr = 6016,

    [NativeName("SpvOpRayQueryGetRayFlagsKHR")]
    RayQueryGetRayFlagsKhr = 6017,

    [NativeName("SpvOpRayQueryGetIntersectionTKHR")]
    RayQueryGetIntersectionTkhr = 6018,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceCustomIndexKHR")]
    RayQueryGetIntersectionInstanceCustomIndexKhr = 6019,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceIdKHR")]
    RayQueryGetIntersectionInstanceIdKhr = 6020,

    [NativeName("SpvOpRayQueryGetIntersectionInstanceShaderBindingTableRecordOffsetKHR")]
    RayQueryGetIntersectionInstanceShaderBindingTableRecordOffsetKhr = 6021,

    [NativeName("SpvOpRayQueryGetIntersectionGeometryIndexKHR")]
    RayQueryGetIntersectionGeometryIndexKhr = 6022,

    [NativeName("SpvOpRayQueryGetIntersectionPrimitiveIndexKHR")]
    RayQueryGetIntersectionPrimitiveIndexKhr = 6023,

    [NativeName("SpvOpRayQueryGetIntersectionBarycentricsKHR")]
    RayQueryGetIntersectionBarycentricsKhr = 6024,

    [NativeName("SpvOpRayQueryGetIntersectionFrontFaceKHR")]
    RayQueryGetIntersectionFrontFaceKhr = 6025,

    [NativeName("SpvOpRayQueryGetIntersectionCandidateAABBOpaqueKHR")]
    RayQueryGetIntersectionCandidateAabbOpaqueKhr = 6026,

    [NativeName("SpvOpRayQueryGetIntersectionObjectRayDirectionKHR")]
    RayQueryGetIntersectionObjectRayDirectionKhr = 6027,

    [NativeName("SpvOpRayQueryGetIntersectionObjectRayOriginKHR")]
    RayQueryGetIntersectionObjectRayOriginKhr = 6028,

    [NativeName("SpvOpRayQueryGetWorldRayDirectionKHR")]
    RayQueryGetWorldRayDirectionKhr = 6029,

    [NativeName("SpvOpRayQueryGetWorldRayOriginKHR")]
    RayQueryGetWorldRayOriginKhr = 6030,

    [NativeName("SpvOpRayQueryGetIntersectionObjectToWorldKHR")]
    RayQueryGetIntersectionObjectToWorldKhr = 6031,

    [NativeName("SpvOpRayQueryGetIntersectionWorldToObjectKHR")]
    RayQueryGetIntersectionWorldToObjectKhr = 6032,

    [NativeName("SpvOpAtomicFAddEXT")]
    AtomicFAddExt = 6035,

    [NativeName("SpvOpTypeBufferSurfaceINTEL")]
    TypeBufferSurfaceIntel = 6086,

    [NativeName("SpvOpTypeStructContinuedINTEL")]
    TypeStructContinuedIntel = 6090,

    [NativeName("SpvOpConstantCompositeContinuedINTEL")]
    ConstantCompositeContinuedIntel = 6091,

    [NativeName("SpvOpSpecConstantCompositeContinuedINTEL")]
    SpecConstantCompositeContinuedIntel = 6092,

    [NativeName("SpvOpCompositeConstructContinuedINTEL")]
    CompositeConstructContinuedIntel = 6096,

    [NativeName("SpvOpConvertFToBF16INTEL")]
    ConvertFToBf16Intel = 6116,

    [NativeName("SpvOpConvertBF16ToFINTEL")]
    ConvertBf16ToFintel = 6117,

    [NativeName("SpvOpControlBarrierArriveINTEL")]
    ControlBarrierArriveIntel = 6142,

    [NativeName("SpvOpControlBarrierWaitINTEL")]
    ControlBarrierWaitIntel = 6143,

    [NativeName("SpvOpArithmeticFenceEXT")]
    ArithmeticFenceExt = 6145,

    [NativeName("SpvOpTaskSequenceCreateALTERA")]
    TaskSequenceCreateAltera = 6163,

    [NativeName("SpvOpTaskSequenceCreateINTEL")]
    TaskSequenceCreateIntel = 6163,

    [NativeName("SpvOpTaskSequenceAsyncALTERA")]
    TaskSequenceAsyncAltera = 6164,

    [NativeName("SpvOpTaskSequenceAsyncINTEL")]
    TaskSequenceAsyncIntel = 6164,

    [NativeName("SpvOpTaskSequenceGetALTERA")]
    TaskSequenceGetAltera = 6165,

    [NativeName("SpvOpTaskSequenceGetINTEL")]
    TaskSequenceGetIntel = 6165,

    [NativeName("SpvOpTaskSequenceReleaseALTERA")]
    TaskSequenceReleaseAltera = 6166,

    [NativeName("SpvOpTaskSequenceReleaseINTEL")]
    TaskSequenceReleaseIntel = 6166,

    [NativeName("SpvOpTypeTaskSequenceALTERA")]
    TypeTaskSequenceAltera = 6199,

    [NativeName("SpvOpTypeTaskSequenceINTEL")]
    TypeTaskSequenceIntel = 6199,

    [NativeName("SpvOpSubgroupBlockPrefetchINTEL")]
    SubgroupBlockPrefetchIntel = 6221,

    [NativeName("SpvOpSubgroup2DBlockLoadINTEL")]
    Subgroup2DBlockLoadIntel = 6231,

    [NativeName("SpvOpSubgroup2DBlockLoadTransformINTEL")]
    Subgroup2DBlockLoadTransformIntel = 6232,

    [NativeName("SpvOpSubgroup2DBlockLoadTransposeINTEL")]
    Subgroup2DBlockLoadTransposeIntel = 6233,

    [NativeName("SpvOpSubgroup2DBlockPrefetchINTEL")]
    Subgroup2DBlockPrefetchIntel = 6234,

    [NativeName("SpvOpSubgroup2DBlockStoreINTEL")]
    Subgroup2DBlockStoreIntel = 6235,

    [NativeName("SpvOpSubgroupMatrixMultiplyAccumulateINTEL")]
    SubgroupMatrixMultiplyAccumulateIntel = 6237,

    [NativeName("SpvOpBitwiseFunctionINTEL")]
    BitwiseFunctionIntel = 6242,

    [NativeName("SpvOpUntypedVariableLengthArrayINTEL")]
    UntypedVariableLengthArrayIntel = 6244,

    [NativeName("SpvOpConditionalExtensionINTEL")]
    ConditionalExtensionIntel = 6248,

    [NativeName("SpvOpConditionalEntryPointINTEL")]
    ConditionalEntryPointIntel = 6249,

    [NativeName("SpvOpConditionalCapabilityINTEL")]
    ConditionalCapabilityIntel = 6250,

    [NativeName("SpvOpSpecConstantTargetINTEL")]
    SpecConstantTargetIntel = 6251,

    [NativeName("SpvOpSpecConstantArchitectureINTEL")]
    SpecConstantArchitectureIntel = 6252,

    [NativeName("SpvOpSpecConstantCapabilitiesINTEL")]
    SpecConstantCapabilitiesIntel = 6253,

    [NativeName("SpvOpConditionalCopyObjectINTEL")]
    ConditionalCopyObjectIntel = 6254,

    [NativeName("SpvOpGroupIMulKHR")]
    GroupIMulKhr = 6401,

    [NativeName("SpvOpGroupFMulKHR")]
    GroupFMulKhr = 6402,

    [NativeName("SpvOpGroupBitwiseAndKHR")]
    GroupBitwiseAndKhr = 6403,

    [NativeName("SpvOpGroupBitwiseOrKHR")]
    GroupBitwiseOrKhr = 6404,

    [NativeName("SpvOpGroupBitwiseXorKHR")]
    GroupBitwiseXorKhr = 6405,

    [NativeName("SpvOpGroupLogicalAndKHR")]
    GroupLogicalAndKhr = 6406,

    [NativeName("SpvOpGroupLogicalOrKHR")]
    GroupLogicalOrKhr = 6407,

    [NativeName("SpvOpGroupLogicalXorKHR")]
    GroupLogicalXorKhr = 6408,

    [NativeName("SpvOpRoundFToTF32INTEL")]
    RoundFToTf32Intel = 6426,

    [NativeName("SpvOpMaskedGatherINTEL")]
    MaskedGatherIntel = 6428,

    [NativeName("SpvOpMaskedScatterINTEL")]
    MaskedScatterIntel = 6429,

    [NativeName("SpvOpConvertHandleToImageINTEL")]
    ConvertHandleToImageIntel = 6529,

    [NativeName("SpvOpConvertHandleToSamplerINTEL")]
    ConvertHandleToSamplerIntel = 6530,

    [NativeName("SpvOpConvertHandleToSampledImageINTEL")]
    ConvertHandleToSampledImageIntel = 6531,

    [NativeName("SpvOpFDot2MixAcc32VALVE")]
    FDot2MixAcc32Valve = 6916,

    [NativeName("SpvOpFDot2MixAcc16VALVE")]
    FDot2MixAcc16Valve = 6917,

    [NativeName("SpvOpFDot4MixAcc32VALVE")]
    FDot4MixAcc32Valve = 6918,

    [NativeName("SpvOpMax")]
    Max = 2147483647,
}
