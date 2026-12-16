// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("Traits")]
public partial struct TypeDescriptionTraits
{
    [NativeName("numeric")]
    public NumericTraits Numeric;

    [NativeName("image")]
    public ImageTraits Image;

    [NativeName("array")]
    public ArrayTraits Array;

    [NativeName("tensor")]
    public TensorTraits Tensor;
}
