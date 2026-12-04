// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_parsed_operand_t")]
public partial struct ParsedOperandT
{
    [NativeName("offset")]
    public ushort Offset;

    [NativeName("num_words")]
    public ushort NumWords;

    [NativeName("type")]
    public OperandTypeT Type;

    [NativeName("number_kind")]
    public NumberKindT NumberKind;

    [NativeName("number_bit_width")]
    public uint NumberBitWidth;

    [NativeName("fp_encoding")]
    public FpEncodingT FpEncoding;
}
