// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Tools;

[NativeName("spv_message_level_t")]
public enum MessageLevelT : uint
{
    [NativeName("SPV_MSG_FATAL")]
    Fatal = 0,

    [NativeName("SPV_MSG_INTERNAL_ERROR")]
    InternalError = 1,

    [NativeName("SPV_MSG_ERROR")]
    Error = 2,

    [NativeName("SPV_MSG_WARNING")]
    Warning = 3,

    [NativeName("SPV_MSG_INFO")]
    Info = 4,

    [NativeName("SPV_MSG_DEBUG")]
    Debug = 5,
}
