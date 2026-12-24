// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_include_resolve_fn")]
public unsafe delegate IncludeResult* IncludeResolveFnDelegate(
    void* arg0,
    sbyte* arg1,
    int arg2,
    sbyte* arg3,
    nuint arg4
);
