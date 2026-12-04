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
    None = 0x0,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_NONE")]
    BinaryToTextOptionNone = 0x1,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_PRINT")]
    BinaryToTextOptionPrint = 0x2,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_COLOR")]
    BinaryToTextOptionColor = 0x4,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_INDENT")]
    BinaryToTextOptionIndent = 0x8,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_SHOW_BYTE_OFFSET")]
    BinaryToTextOptionShowByteOffset = 0x10,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_NO_HEADER")]
    BinaryToTextOptionNoHeader = 0x20,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_FRIENDLY_NAMES")]
    BinaryToTextOptionFriendlyNames = 0x40,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_COMMENT")]
    BinaryToTextOptionComment = 0x80,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_NESTED_INDENT")]
    BinaryToTextOptionNestedIndent = 0x100,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_REORDER_BLOCKS")]
    BinaryToTextOptionReorderBlocks = 0x200,

    [NativeName("SPV_BINARY_TO_TEXT_OPTION_HANDLE_UNKNOWN_OPCODES")]
    BinaryToTextOptionHandleUnknownOpcodes = 0x400,

    [NativeName("SPV_FORCE_32BIT_spv_binary_to_text_options_t")]
    Force32BitSpvBinaryToTextOptionsT = 0x7FFFFFFF,
}
