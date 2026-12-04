// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_binary_to_text_options_t")]
[Flags]
public enum BinaryToTextOptionsT : uint
{
    [NativeName("SPV_BINARY_TO_TEXT_OPTION_NONE")]
    None = 0x1,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_PRINT")]
    Print = 0x2,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_COLOR")]
    Color = 0x4,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_INDENT")]
    Indent = 0x8,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_SHOW_BYTE_OFFSET")]
    ShowByteOffset = 0x10,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_NO_HEADER")]
    NoHeader = 0x20,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_FRIENDLY_NAMES")]
    FriendlyNames = 0x40,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_COMMENT")]
    Comment = 0x80,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_NESTED_INDENT")]
    NestedIndent = 0x100,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_REORDER_BLOCKS")]
    ReorderBlocks = 0x200,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_HANDLE_UNKNOWN_OPCODES")]
    HandleUnknownOpcodes = 0x400,
}
