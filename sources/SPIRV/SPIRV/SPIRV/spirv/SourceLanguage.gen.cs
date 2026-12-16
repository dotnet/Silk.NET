// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV headers and corresponding dependencies of SPIRV.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV;

[NativeName("SpvSourceLanguage_")]
public enum SourceLanguage
{
    [NativeName("SpvSourceLanguageUnknown")]
    Unknown = 0,

    [NativeName("SpvSourceLanguageESSL")]
    Essl = 1,

    [NativeName("SpvSourceLanguageGLSL")]
    Glsl = 2,

    [NativeName("SpvSourceLanguageOpenCL_C")]
    OpenClC = 3,

    [NativeName("SpvSourceLanguageOpenCL_CPP")]
    OpenCLCpp = 4,

    [NativeName("SpvSourceLanguageHLSL")]
    Hlsl = 5,

    [NativeName("SpvSourceLanguageCPP_for_OpenCL")]
    CppForOpenCL = 6,

    [NativeName("SpvSourceLanguageSYCL")]
    Sycl = 7,

    [NativeName("SpvSourceLanguageHERO_C")]
    HeroC = 8,

    [NativeName("SpvSourceLanguageNZSL")]
    Nzsl = 9,

    [NativeName("SpvSourceLanguageWGSL")]
    Wgsl = 10,

    [NativeName("SpvSourceLanguageSlang")]
    Slang = 11,

    [NativeName("SpvSourceLanguageZig")]
    Zig = 12,

    [NativeName("SpvSourceLanguageRust")]
    Rust = 13,

    [NativeName("SpvSourceLanguagePred")]
    Pred = 14,

    [NativeName("SpvSourceLanguageApilaJai")]
    ApilaJai = 15,
}
