// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Shaderc;

[NativeName("shaderc_uniform_kind")]
public enum UniformKind : uint
{
    [NativeName("shaderc_uniform_kind_image")]
    Image = 0,

    [NativeName("shaderc_uniform_kind_sampler")]
    Sampler = 1,

    [NativeName("shaderc_uniform_kind_texture")]
    Texture = 2,

    [NativeName("shaderc_uniform_kind_buffer")]
    Buffer = 3,

    [NativeName("shaderc_uniform_kind_storage_buffer")]
    StorageBuffer = 4,

    [NativeName("shaderc_uniform_kind_unordered_access_view")]
    UnorderedAccessView = 5,
}
