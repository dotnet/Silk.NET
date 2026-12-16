// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_operand_type_t")]
public enum OperandType
{
    [NativeName("SPV_OPERAND_TYPE_NONE")]
    None = 0,

    [NativeName("SPV_OPERAND_TYPE_ID")]
    Id = 1,

    [NativeName("SPV_OPERAND_TYPE_TYPE_ID")]
    TypeId = 2,

    [NativeName("SPV_OPERAND_TYPE_RESULT_ID")]
    ResultId = 3,

    [NativeName("SPV_OPERAND_TYPE_MEMORY_SEMANTICS_ID")]
    MemorySemanticsId = 4,

    [NativeName("SPV_OPERAND_TYPE_SCOPE_ID")]
    ScopeId = 5,

    [NativeName("SPV_OPERAND_TYPE_LITERAL_INTEGER")]
    LiteralInteger = 6,

    [NativeName("SPV_OPERAND_TYPE_EXTENSION_INSTRUCTION_NUMBER")]
    ExtensionInstructionNumber = 7,

    [NativeName("SPV_OPERAND_TYPE_SPEC_CONSTANT_OP_NUMBER")]
    SpecConstantOpNumber = 8,

    [NativeName("SPV_OPERAND_TYPE_TYPED_LITERAL_NUMBER")]
    TypedLiteralNumber = 9,

    [NativeName("SPV_OPERAND_TYPE_LITERAL_FLOAT")]
    LiteralFloat = 10,

    [NativeName("SPV_OPERAND_TYPE_LITERAL_STRING")]
    LiteralString = 11,

    [NativeName("SPV_OPERAND_TYPE_SOURCE_LANGUAGE")]
    SourceLanguage = 12,

    [NativeName("SPV_OPERAND_TYPE_EXECUTION_MODEL")]
    ExecutionModel = 13,

    [NativeName("SPV_OPERAND_TYPE_ADDRESSING_MODEL")]
    AddressingModel = 14,

    [NativeName("SPV_OPERAND_TYPE_MEMORY_MODEL")]
    MemoryModel = 15,

    [NativeName("SPV_OPERAND_TYPE_EXECUTION_MODE")]
    ExecutionMode = 16,

    [NativeName("SPV_OPERAND_TYPE_STORAGE_CLASS")]
    StorageClass = 17,

    [NativeName("SPV_OPERAND_TYPE_DIMENSIONALITY")]
    Dimensionality = 18,

    [NativeName("SPV_OPERAND_TYPE_SAMPLER_ADDRESSING_MODE")]
    SamplerAddressingMode = 19,

    [NativeName("SPV_OPERAND_TYPE_SAMPLER_FILTER_MODE")]
    SamplerFilterMode = 20,

    [NativeName("SPV_OPERAND_TYPE_SAMPLER_IMAGE_FORMAT")]
    SamplerImageFormat = 21,

    [NativeName("SPV_OPERAND_TYPE_IMAGE_CHANNEL_ORDER")]
    ImageChannelOrder = 22,

    [NativeName("SPV_OPERAND_TYPE_IMAGE_CHANNEL_DATA_TYPE")]
    ImageChannelDataType = 23,

    [NativeName("SPV_OPERAND_TYPE_FP_ROUNDING_MODE")]
    FpRoundingMode = 24,

    [NativeName("SPV_OPERAND_TYPE_LINKAGE_TYPE")]
    LinkageType = 25,

    [NativeName("SPV_OPERAND_TYPE_ACCESS_QUALIFIER")]
    AccessQualifier = 26,

    [NativeName("SPV_OPERAND_TYPE_FUNCTION_PARAMETER_ATTRIBUTE")]
    FunctionParameterAttribute = 27,

    [NativeName("SPV_OPERAND_TYPE_DECORATION")]
    Decoration = 28,

    [NativeName("SPV_OPERAND_TYPE_BUILT_IN")]
    BuiltIn = 29,

    [NativeName("SPV_OPERAND_TYPE_GROUP_OPERATION")]
    GroupOperation = 30,

    [NativeName("SPV_OPERAND_TYPE_KERNEL_ENQ_FLAGS")]
    KernelEnqFlags = 31,

    [NativeName("SPV_OPERAND_TYPE_KERNEL_PROFILING_INFO")]
    KernelProfilingInfo = 32,

    [NativeName("SPV_OPERAND_TYPE_CAPABILITY")]
    Capability = 33,

    [NativeName("SPV_OPERAND_TYPE_FPENCODING")]
    Fpencoding = 34,

    [NativeName("SPV_OPERAND_TYPE_IMAGE")]
    Image = 35,

    [NativeName("SPV_OPERAND_TYPE_FP_FAST_MATH_MODE")]
    FpFastMathMode = 36,

    [NativeName("SPV_OPERAND_TYPE_SELECTION_CONTROL")]
    SelectionControl = 37,

    [NativeName("SPV_OPERAND_TYPE_LOOP_CONTROL")]
    LoopControl = 38,

    [NativeName("SPV_OPERAND_TYPE_FUNCTION_CONTROL")]
    FunctionControl = 39,

    [NativeName("SPV_OPERAND_TYPE_MEMORY_ACCESS")]
    MemoryAccess = 40,

    [NativeName("SPV_OPERAND_TYPE_FRAGMENT_SHADING_RATE")]
    FragmentShadingRate = 41,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_ID")]
    OptionalId = 42,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_IMAGE")]
    OptionalImage = 43,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_MEMORY_ACCESS")]
    OptionalMemoryAccess = 44,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_LITERAL_INTEGER")]
    OptionalLiteralInteger = 45,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_LITERAL_NUMBER")]
    OptionalLiteralNumber = 46,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_TYPED_LITERAL_INTEGER")]
    OptionalTypedLiteralInteger = 47,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_LITERAL_STRING")]
    OptionalLiteralString = 48,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_ACCESS_QUALIFIER")]
    OptionalAccessQualifier = 49,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_CIV")]
    OptionalCiv = 50,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_FPENCODING")]
    OptionalFpencoding = 51,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_ID")]
    VariableId = 52,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_LITERAL_INTEGER")]
    VariableLiteralInteger = 53,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_LITERAL_INTEGER_ID")]
    VariableLiteralIntegerId = 54,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_ID_LITERAL_INTEGER")]
    VariableIdLiteralInteger = 55,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_INFO_FLAGS")]
    DebugInfoFlags = 56,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_BASE_TYPE_ATTRIBUTE_ENCODING")]
    DebugBaseTypeAttributeEncoding = 57,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_COMPOSITE_TYPE")]
    DebugCompositeType = 58,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_TYPE_QUALIFIER")]
    DebugTypeQualifier = 59,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_OPERATION")]
    DebugOperation = 60,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_INFO_FLAGS")]
    Cldebug100DebugInfoFlags = 61,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_BASE_TYPE_ATTRIBUTE_ENCODING")]
    Cldebug100DebugBaseTypeAttributeEncoding = 62,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_COMPOSITE_TYPE")]
    Cldebug100DebugCompositeType = 63,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_TYPE_QUALIFIER")]
    Cldebug100DebugTypeQualifier = 64,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_OPERATION")]
    Cldebug100DebugOperation = 65,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_IMPORTED_ENTITY")]
    Cldebug100DebugImportedEntity = 66,

    [NativeName("SPV_OPERAND_TYPE_FPDENORM_MODE")]
    FpdenormMode = 67,

    [NativeName("SPV_OPERAND_TYPE_FPOPERATION_MODE")]
    FpoperationMode = 68,

    [NativeName("SPV_OPERAND_TYPE_QUANTIZATION_MODES")]
    QuantizationModes = 69,

    [NativeName("SPV_OPERAND_TYPE_OVERFLOW_MODES")]
    OverflowModes = 70,

    [NativeName("SPV_OPERAND_TYPE_RAY_FLAGS")]
    RayFlags = 71,

    [NativeName("SPV_OPERAND_TYPE_RAY_QUERY_INTERSECTION")]
    RayQueryIntersection = 72,

    [NativeName("SPV_OPERAND_TYPE_RAY_QUERY_COMMITTED_INTERSECTION_TYPE")]
    RayQueryCommittedIntersectionType = 73,

    [NativeName("SPV_OPERAND_TYPE_RAY_QUERY_CANDIDATE_INTERSECTION_TYPE")]
    RayQueryCandidateIntersectionType = 74,

    [NativeName("SPV_OPERAND_TYPE_PACKED_VECTOR_FORMAT")]
    PackedVectorFormat = 75,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_PACKED_VECTOR_FORMAT")]
    OptionalPackedVectorFormat = 76,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_MATRIX_OPERANDS")]
    CooperativeMatrixOperands = 77,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_COOPERATIVE_MATRIX_OPERANDS")]
    OptionalCooperativeMatrixOperands = 78,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_MATRIX_LAYOUT")]
    CooperativeMatrixLayout = 79,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_MATRIX_USE")]
    CooperativeMatrixUse = 80,

    [NativeName("SPV_OPERAND_TYPE_INITIALIZATION_MODE_QUALIFIER")]
    InitializationModeQualifier = 81,

    [NativeName("SPV_OPERAND_TYPE_HOST_ACCESS_QUALIFIER")]
    HostAccessQualifier = 82,

    [NativeName("SPV_OPERAND_TYPE_LOAD_CACHE_CONTROL")]
    LoadCacheControl = 83,

    [NativeName("SPV_OPERAND_TYPE_STORE_CACHE_CONTROL")]
    StoreCacheControl = 84,

    [NativeName("SPV_OPERAND_TYPE_NAMED_MAXIMUM_NUMBER_OF_REGISTERS")]
    NamedMaximumNumberOfRegisters = 85,

    [NativeName("SPV_OPERAND_TYPE_RAW_ACCESS_CHAIN_OPERANDS")]
    RawAccessChainOperands = 86,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_RAW_ACCESS_CHAIN_OPERANDS")]
    OptionalRawAccessChainOperands = 87,

    [NativeName("SPV_OPERAND_TYPE_TENSOR_CLAMP_MODE")]
    TensorClampMode = 88,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_MATRIX_REDUCE")]
    CooperativeMatrixReduce = 89,

    [NativeName("SPV_OPERAND_TYPE_TENSOR_ADDRESSING_OPERANDS")]
    TensorAddressingOperands = 90,

    [NativeName("SPV_OPERAND_TYPE_MATRIX_MULTIPLY_ACCUMULATE_OPERANDS")]
    MatrixMultiplyAccumulateOperands = 91,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_MATRIX_MULTIPLY_ACCUMULATE_OPERANDS")]
    OptionalMatrixMultiplyAccumulateOperands = 92,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_VECTOR_MATRIX_LAYOUT")]
    CooperativeVectorMatrixLayout = 93,

    [NativeName("SPV_OPERAND_TYPE_COMPONENT_TYPE")]
    ComponentType = 94,

    [NativeName("SPV_OPERAND_TYPE_KERNEL_PROPERTY_FLAGS")]
    KernelPropertyFlags = 95,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_BUILD_IDENTIFIER_FLAGS")]
    Shdebug100BuildIdentifierFlags = 96,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_BASE_TYPE_ATTRIBUTE_ENCODING")]
    Shdebug100DebugBaseTypeAttributeEncoding = 97,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_COMPOSITE_TYPE")]
    Shdebug100DebugCompositeType = 98,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_IMPORTED_ENTITY")]
    Shdebug100DebugImportedEntity = 99,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_INFO_FLAGS")]
    Shdebug100DebugInfoFlags = 100,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_OPERATION")]
    Shdebug100DebugOperation = 101,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_TYPE_QUALIFIER")]
    Shdebug100DebugTypeQualifier = 102,

    [NativeName("SPV_OPERAND_TYPE_TENSOR_OPERANDS")]
    TensorOperands = 103,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_TENSOR_OPERANDS")]
    OptionalTensorOperands = 104,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_CAPABILITY")]
    OptionalCapability = 105,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_CAPABILITY")]
    VariableCapability = 106,

    [NativeName("SPV_OPERAND_TYPE_GATHER_MODES")]
    GatherModes = 107,

    [NativeName("SPV_OPERAND_TYPE_NUM_OPERAND_TYPES")]
    NumOperandTypes = 108,
}
