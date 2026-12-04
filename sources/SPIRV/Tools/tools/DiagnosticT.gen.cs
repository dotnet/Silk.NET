// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_diagnostic_t")]
public unsafe partial struct DiagnosticT
{
    [NativeName("position")]
    public PositionT Position;

    [NativeName("error")]
    public sbyte* Error;

    [NativeName("isTextSource")]
    public MaybeBool<byte> IsTextSource;
}
