// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectResult")]
public enum ReflectResult : uint
{
    [NativeName("SPV_REFLECT_RESULT_SUCCESS")]
    Success = 0,

    [NativeName("SPV_REFLECT_RESULT_NOT_READY")]
    NotReady = 1,

    [NativeName("SPV_REFLECT_RESULT_ERROR_PARSE_FAILED")]
    ErrorParseFailed = 2,

    [NativeName("SPV_REFLECT_RESULT_ERROR_ALLOC_FAILED")]
    ErrorAllocFailed = 3,

    [NativeName("SPV_REFLECT_RESULT_ERROR_RANGE_EXCEEDED")]
    ErrorRangeExceeded = 4,

    [NativeName("SPV_REFLECT_RESULT_ERROR_NULL_POINTER")]
    ErrorNullPointer = 5,

    [NativeName("SPV_REFLECT_RESULT_ERROR_INTERNAL_ERROR")]
    ErrorInternalError = 6,

    [NativeName("SPV_REFLECT_RESULT_ERROR_COUNT_MISMATCH")]
    ErrorCountMismatch = 7,

    [NativeName("SPV_REFLECT_RESULT_ERROR_ELEMENT_NOT_FOUND")]
    ErrorElementNotFound = 8,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_INVALID_CODE_SIZE")]
    ErrorSpirvInvalidCodeSize = 9,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_INVALID_MAGIC_NUMBER")]
    ErrorSpirvInvalidMagicNumber = 10,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_UNEXPECTED_EOF")]
    ErrorSpirvUnexpectedEof = 11,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_INVALID_ID_REFERENCE")]
    ErrorSpirvInvalidIdReference = 12,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_SET_NUMBER_OVERFLOW")]
    ErrorSpirvSetNumberOverflow = 13,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_INVALID_STORAGE_CLASS")]
    ErrorSpirvInvalidStorageClass = 14,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_RECURSION")]
    ErrorSpirvRecursion = 15,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_INVALID_INSTRUCTION")]
    ErrorSpirvInvalidInstruction = 16,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_UNEXPECTED_BLOCK_DATA")]
    ErrorSpirvUnexpectedBlockData = 17,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_INVALID_BLOCK_MEMBER_REFERENCE")]
    ErrorSpirvInvalidBlockMemberReference = 18,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_INVALID_ENTRY_POINT")]
    ErrorSpirvInvalidEntryPoint = 19,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_INVALID_EXECUTION_MODE")]
    ErrorSpirvInvalidExecutionMode = 20,

    [NativeName("SPV_REFLECT_RESULT_ERROR_SPIRV_MAX_RECURSIVE_EXCEEDED")]
    ErrorSpirvMaxRecursiveExceeded = 21,
}
