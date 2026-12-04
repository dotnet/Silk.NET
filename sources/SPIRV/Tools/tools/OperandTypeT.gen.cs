// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_operand_type_t")]
public enum OperandTypeT : uint
{
    [NativeName("SPV_OPERAND_TYPE_NONE")]
    OperandTypeNone = 0,

    [NativeName("SPV_OPERAND_TYPE_ID")]
    OperandTypeId = 1,

    [NativeName("SPV_OPERAND_TYPE_TYPE_ID")]
    OperandTypeTypeId = 2,

    [NativeName("SPV_OPERAND_TYPE_RESULT_ID")]
    OperandTypeResultId = 3,

    [NativeName("SPV_OPERAND_TYPE_MEMORY_SEMANTICS_ID")]
    OperandTypeMemorySemanticsId = 4,

    [NativeName("SPV_OPERAND_TYPE_SCOPE_ID")]
    OperandTypeScopeId = 5,

    [NativeName("SPV_OPERAND_TYPE_LITERAL_INTEGER")]
    OperandTypeLiteralInteger = 6,

    [NativeName("SPV_OPERAND_TYPE_EXTENSION_INSTRUCTION_NUMBER")]
    OperandTypeExtensionInstructionNumber = 7,

    [NativeName("SPV_OPERAND_TYPE_SPEC_CONSTANT_OP_NUMBER")]
    OperandTypeSpecConstantOpNumber = 8,

    [NativeName("SPV_OPERAND_TYPE_TYPED_LITERAL_NUMBER")]
    OperandTypeTypedLiteralNumber = 9,

    [NativeName("SPV_OPERAND_TYPE_LITERAL_FLOAT")]
    OperandTypeLiteralFloat = 10,

    [NativeName("SPV_OPERAND_TYPE_LITERAL_STRING")]
    OperandTypeLiteralString = 11,

    [NativeName("SPV_OPERAND_TYPE_SOURCE_LANGUAGE")]
    OperandTypeSourceLanguage = 12,

    [NativeName("SPV_OPERAND_TYPE_EXECUTION_MODEL")]
    OperandTypeExecutionModel = 13,

    [NativeName("SPV_OPERAND_TYPE_ADDRESSING_MODEL")]
    OperandTypeAddressingModel = 14,

    [NativeName("SPV_OPERAND_TYPE_MEMORY_MODEL")]
    OperandTypeMemoryModel = 15,

    [NativeName("SPV_OPERAND_TYPE_EXECUTION_MODE")]
    OperandTypeExecutionMode = 16,

    [NativeName("SPV_OPERAND_TYPE_STORAGE_CLASS")]
    OperandTypeStorageClass = 17,

    [NativeName("SPV_OPERAND_TYPE_DIMENSIONALITY")]
    OperandTypeDimensionality = 18,

    [NativeName("SPV_OPERAND_TYPE_SAMPLER_ADDRESSING_MODE")]
    OperandTypeSamplerAddressingMode = 19,

    [NativeName("SPV_OPERAND_TYPE_SAMPLER_FILTER_MODE")]
    OperandTypeSamplerFilterMode = 20,

    [NativeName("SPV_OPERAND_TYPE_SAMPLER_IMAGE_FORMAT")]
    OperandTypeSamplerImageFormat = 21,

    [NativeName("SPV_OPERAND_TYPE_IMAGE_CHANNEL_ORDER")]
    OperandTypeImageChannelOrder = 22,

    [NativeName("SPV_OPERAND_TYPE_IMAGE_CHANNEL_DATA_TYPE")]
    OperandTypeImageChannelDataType = 23,

    [NativeName("SPV_OPERAND_TYPE_FP_ROUNDING_MODE")]
    OperandTypeFpRoundingMode = 24,

    [NativeName("SPV_OPERAND_TYPE_LINKAGE_TYPE")]
    OperandTypeLinkageType = 25,

    [NativeName("SPV_OPERAND_TYPE_ACCESS_QUALIFIER")]
    OperandTypeAccessQualifier = 26,

    [NativeName("SPV_OPERAND_TYPE_FUNCTION_PARAMETER_ATTRIBUTE")]
    OperandTypeFunctionParameterAttribute = 27,

    [NativeName("SPV_OPERAND_TYPE_DECORATION")]
    OperandTypeDecoration = 28,

    [NativeName("SPV_OPERAND_TYPE_BUILT_IN")]
    OperandTypeBuiltIn = 29,

    [NativeName("SPV_OPERAND_TYPE_GROUP_OPERATION")]
    OperandTypeGroupOperation = 30,

    [NativeName("SPV_OPERAND_TYPE_KERNEL_ENQ_FLAGS")]
    OperandTypeKernelEnqFlags = 31,

    [NativeName("SPV_OPERAND_TYPE_KERNEL_PROFILING_INFO")]
    OperandTypeKernelProfilingInfo = 32,

    [NativeName("SPV_OPERAND_TYPE_CAPABILITY")]
    OperandTypeCapability = 33,

    [NativeName("SPV_OPERAND_TYPE_FPENCODING")]
    OperandTypeFpencoding = 34,

    [NativeName("SPV_OPERAND_TYPE_IMAGE")]
    OperandTypeImage = 35,

    [NativeName("SPV_OPERAND_TYPE_FP_FAST_MATH_MODE")]
    OperandTypeFpFastMathMode = 36,

    [NativeName("SPV_OPERAND_TYPE_SELECTION_CONTROL")]
    OperandTypeSelectionControl = 37,

    [NativeName("SPV_OPERAND_TYPE_LOOP_CONTROL")]
    OperandTypeLoopControl = 38,

    [NativeName("SPV_OPERAND_TYPE_FUNCTION_CONTROL")]
    OperandTypeFunctionControl = 39,

    [NativeName("SPV_OPERAND_TYPE_MEMORY_ACCESS")]
    OperandTypeMemoryAccess = 40,

    [NativeName("SPV_OPERAND_TYPE_FRAGMENT_SHADING_RATE")]
    OperandTypeFragmentShadingRate = 41,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_ID")]
    OperandTypeOptionalId = 42,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_IMAGE")]
    OperandTypeOptionalImage = 43,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_MEMORY_ACCESS")]
    OperandTypeOptionalMemoryAccess = 44,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_LITERAL_INTEGER")]
    OperandTypeOptionalLiteralInteger = 45,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_LITERAL_NUMBER")]
    OperandTypeOptionalLiteralNumber = 46,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_TYPED_LITERAL_INTEGER")]
    OperandTypeOptionalTypedLiteralInteger = 47,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_LITERAL_STRING")]
    OperandTypeOptionalLiteralString = 48,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_ACCESS_QUALIFIER")]
    OperandTypeOptionalAccessQualifier = 49,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_CIV")]
    OperandTypeOptionalCiv = 50,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_FPENCODING")]
    OperandTypeOptionalFpencoding = 51,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_ID")]
    OperandTypeVariableId = 52,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_LITERAL_INTEGER")]
    OperandTypeVariableLiteralInteger = 53,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_LITERAL_INTEGER_ID")]
    OperandTypeVariableLiteralIntegerId = 54,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_ID_LITERAL_INTEGER")]
    OperandTypeVariableIdLiteralInteger = 55,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_INFO_FLAGS")]
    OperandTypeDebugInfoFlags = 56,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_BASE_TYPE_ATTRIBUTE_ENCODING")]
    OperandTypeDebugBaseTypeAttributeEncoding = 57,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_COMPOSITE_TYPE")]
    OperandTypeDebugCompositeType = 58,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_TYPE_QUALIFIER")]
    OperandTypeDebugTypeQualifier = 59,

    [NativeName("SPV_OPERAND_TYPE_DEBUG_OPERATION")]
    OperandTypeDebugOperation = 60,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_INFO_FLAGS")]
    OperandTypeCldebug100DebugInfoFlags = 61,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_BASE_TYPE_ATTRIBUTE_ENCODING")]
    OperandTypeCldebug100DebugBaseTypeAttributeEncoding = 62,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_COMPOSITE_TYPE")]
    OperandTypeCldebug100DebugCompositeType = 63,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_TYPE_QUALIFIER")]
    OperandTypeCldebug100DebugTypeQualifier = 64,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_OPERATION")]
    OperandTypeCldebug100DebugOperation = 65,

    [NativeName("SPV_OPERAND_TYPE_CLDEBUG100_DEBUG_IMPORTED_ENTITY")]
    OperandTypeCldebug100DebugImportedEntity = 66,

    [NativeName("SPV_OPERAND_TYPE_FPDENORM_MODE")]
    OperandTypeFpdenormMode = 67,

    [NativeName("SPV_OPERAND_TYPE_FPOPERATION_MODE")]
    OperandTypeFpoperationMode = 68,

    [NativeName("SPV_OPERAND_TYPE_QUANTIZATION_MODES")]
    OperandTypeQuantizationModes = 69,

    [NativeName("SPV_OPERAND_TYPE_OVERFLOW_MODES")]
    OperandTypeOverflowModes = 70,

    [NativeName("SPV_OPERAND_TYPE_RAY_FLAGS")]
    OperandTypeRayFlags = 71,

    [NativeName("SPV_OPERAND_TYPE_RAY_QUERY_INTERSECTION")]
    OperandTypeRayQueryIntersection = 72,

    [NativeName("SPV_OPERAND_TYPE_RAY_QUERY_COMMITTED_INTERSECTION_TYPE")]
    OperandTypeRayQueryCommittedIntersectionType = 73,

    [NativeName("SPV_OPERAND_TYPE_RAY_QUERY_CANDIDATE_INTERSECTION_TYPE")]
    OperandTypeRayQueryCandidateIntersectionType = 74,

    [NativeName("SPV_OPERAND_TYPE_PACKED_VECTOR_FORMAT")]
    OperandTypePackedVectorFormat = 75,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_PACKED_VECTOR_FORMAT")]
    OperandTypeOptionalPackedVectorFormat = 76,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_MATRIX_OPERANDS")]
    OperandTypeCooperativeMatrixOperands = 77,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_COOPERATIVE_MATRIX_OPERANDS")]
    OperandTypeOptionalCooperativeMatrixOperands = 78,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_MATRIX_LAYOUT")]
    OperandTypeCooperativeMatrixLayout = 79,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_MATRIX_USE")]
    OperandTypeCooperativeMatrixUse = 80,

    [NativeName("SPV_OPERAND_TYPE_INITIALIZATION_MODE_QUALIFIER")]
    OperandTypeInitializationModeQualifier = 81,

    [NativeName("SPV_OPERAND_TYPE_HOST_ACCESS_QUALIFIER")]
    OperandTypeHostAccessQualifier = 82,

    [NativeName("SPV_OPERAND_TYPE_LOAD_CACHE_CONTROL")]
    OperandTypeLoadCacheControl = 83,

    [NativeName("SPV_OPERAND_TYPE_STORE_CACHE_CONTROL")]
    OperandTypeStoreCacheControl = 84,

    [NativeName("SPV_OPERAND_TYPE_NAMED_MAXIMUM_NUMBER_OF_REGISTERS")]
    OperandTypeNamedMaximumNumberOfRegisters = 85,

    [NativeName("SPV_OPERAND_TYPE_RAW_ACCESS_CHAIN_OPERANDS")]
    OperandTypeRawAccessChainOperands = 86,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_RAW_ACCESS_CHAIN_OPERANDS")]
    OperandTypeOptionalRawAccessChainOperands = 87,

    [NativeName("SPV_OPERAND_TYPE_TENSOR_CLAMP_MODE")]
    OperandTypeTensorClampMode = 88,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_MATRIX_REDUCE")]
    OperandTypeCooperativeMatrixReduce = 89,

    [NativeName("SPV_OPERAND_TYPE_TENSOR_ADDRESSING_OPERANDS")]
    OperandTypeTensorAddressingOperands = 90,

    [NativeName("SPV_OPERAND_TYPE_MATRIX_MULTIPLY_ACCUMULATE_OPERANDS")]
    OperandTypeMatrixMultiplyAccumulateOperands = 91,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_MATRIX_MULTIPLY_ACCUMULATE_OPERANDS")]
    OperandTypeOptionalMatrixMultiplyAccumulateOperands = 92,

    [NativeName("SPV_OPERAND_TYPE_COOPERATIVE_VECTOR_MATRIX_LAYOUT")]
    OperandTypeCooperativeVectorMatrixLayout = 93,

    [NativeName("SPV_OPERAND_TYPE_COMPONENT_TYPE")]
    OperandTypeComponentType = 94,

    [NativeName("SPV_OPERAND_TYPE_KERNEL_PROPERTY_FLAGS")]
    OperandTypeKernelPropertyFlags = 95,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_BUILD_IDENTIFIER_FLAGS")]
    OperandTypeShdebug100BuildIdentifierFlags = 96,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_BASE_TYPE_ATTRIBUTE_ENCODING")]
    OperandTypeShdebug100DebugBaseTypeAttributeEncoding = 97,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_COMPOSITE_TYPE")]
    OperandTypeShdebug100DebugCompositeType = 98,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_IMPORTED_ENTITY")]
    OperandTypeShdebug100DebugImportedEntity = 99,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_INFO_FLAGS")]
    OperandTypeShdebug100DebugInfoFlags = 100,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_OPERATION")]
    OperandTypeShdebug100DebugOperation = 101,

    [NativeName("SPV_OPERAND_TYPE_SHDEBUG100_DEBUG_TYPE_QUALIFIER")]
    OperandTypeShdebug100DebugTypeQualifier = 102,

    [NativeName("SPV_OPERAND_TYPE_TENSOR_OPERANDS")]
    OperandTypeTensorOperands = 103,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_TENSOR_OPERANDS")]
    OperandTypeOptionalTensorOperands = 104,

    [NativeName("SPV_OPERAND_TYPE_OPTIONAL_CAPABILITY")]
    OperandTypeOptionalCapability = 105,

    [NativeName("SPV_OPERAND_TYPE_VARIABLE_CAPABILITY")]
    OperandTypeVariableCapability = 106,

    [NativeName("SPV_OPERAND_TYPE_NUM_OPERAND_TYPES")]
    OperandTypeNumOperandTypes = 107,

    [NativeName("SPV_FORCE_32BIT_spv_operand_type_t")]
    Force32BitSpvOperandTypeT = 2147483647,
}
