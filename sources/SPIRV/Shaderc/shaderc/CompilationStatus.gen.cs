// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_compilation_status")]
public enum CompilationStatus : uint
{
    [NativeName("shaderc_compilation_status_success")]
    Success = 0,

    [NativeName("shaderc_compilation_status_invalid_stage")]
    InvalidStage = 1,

    [NativeName("shaderc_compilation_status_compilation_error")]
    CompilationError = 2,

    [NativeName("shaderc_compilation_status_internal_error")]
    InternalError = 3,

    [NativeName("shaderc_compilation_status_null_result_object")]
    NullResultObject = 4,

    [NativeName("shaderc_compilation_status_invalid_assembly")]
    InvalidAssembly = 5,

    [NativeName("shaderc_compilation_status_validation_error")]
    ValidationError = 6,

    [NativeName("shaderc_compilation_status_transformation_error")]
    TransformationError = 7,

    [NativeName("shaderc_compilation_status_configuration_error")]
    ConfigurationError = 8,
}
