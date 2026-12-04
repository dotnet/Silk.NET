// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_parsed_instruction_t")]
public unsafe partial struct ParsedInstructionT
{
    [NativeName("words")]
    public uint* Words;

    [NativeName("num_words")]
    public ushort NumWords;

    [NativeName("opcode")]
    public ushort Opcode;

    [NativeName("ext_inst_type")]
    public ExtInstTypeT ExtInstType;

    [NativeName("type_id")]
    public uint TypeId;

    [NativeName("result_id")]
    public uint ResultId;

    [NativeName("operands")]
    public ParsedOperandT* Operands;

    [NativeName("num_operands")]
    public ushort NumOperands;
}
