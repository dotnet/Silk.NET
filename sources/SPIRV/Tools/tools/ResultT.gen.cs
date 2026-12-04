// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_result_t")]
public enum ResultT
{
    [NativeName("SPV_ERROR_FNVAR")]
    ErrorFnvar = -17,

    [NativeName("SPV_ERROR_WRONG_VERSION")]
    ErrorWrongVersion = -16,

    [NativeName("SPV_ERROR_MISSING_EXTENSION")]
    ErrorMissingExtension = -15,

    [NativeName("SPV_ERROR_INVALID_DATA")]
    ErrorInvalidData = -14,

    [NativeName("SPV_ERROR_INVALID_CAPABILITY")]
    ErrorInvalidCapability = -13,

    [NativeName("SPV_ERROR_INVALID_LAYOUT")]
    ErrorInvalidLayout = -12,

    [NativeName("SPV_ERROR_INVALID_CFG")]
    ErrorInvalidCfg = -11,

    [NativeName("SPV_ERROR_INVALID_ID")]
    ErrorInvalidId = -10,

    [NativeName("SPV_ERROR_INVALID_LOOKUP")]
    ErrorInvalidLookup = -9,

    [NativeName("SPV_ERROR_INVALID_DIAGNOSTIC")]
    ErrorInvalidDiagnostic = -8,

    [NativeName("SPV_ERROR_INVALID_VALUE")]
    ErrorInvalidValue = -7,

    [NativeName("SPV_ERROR_INVALID_TABLE")]
    ErrorInvalidTable = -6,

    [NativeName("SPV_ERROR_INVALID_TEXT")]
    ErrorInvalidText = -5,

    [NativeName("SPV_ERROR_INVALID_BINARY")]
    ErrorInvalidBinary = -4,

    [NativeName("SPV_ERROR_INVALID_POINTER")]
    ErrorInvalidPointer = -3,

    [NativeName("SPV_ERROR_OUT_OF_MEMORY")]
    ErrorOutOfMemory = -2,

    [NativeName("SPV_ERROR_INTERNAL")]
    ErrorInternal = -1,

    [NativeName("SPV_SUCCESS")]
    Success = 0,

    [NativeName("SPV_UNSUPPORTED")]
    Unsupported = 1,

    [NativeName("SPV_END_OF_STREAM")]
    EndOfStream = 2,

    [NativeName("SPV_WARNING")]
    Warning = 3,

    [NativeName("SPV_FAILED_MATCH")]
    FailedMatch = 4,

    [NativeName("SPV_REQUESTED_TERMINATION")]
    RequestedTermination = 5,

    [NativeName("SPV_FORCE_32BIT_spv_result_t")]
    Force32BitSpvResultT = 2147483647,
}
