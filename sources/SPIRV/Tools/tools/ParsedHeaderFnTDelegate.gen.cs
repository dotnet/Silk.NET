// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_parsed_header_fn_t")]
public unsafe delegate ResultT ParsedHeaderFnTDelegate(
    void* arg0,
    EndiannessT arg1,
    uint arg2,
    uint arg3,
    uint arg4,
    uint arg5,
    uint arg6
);
