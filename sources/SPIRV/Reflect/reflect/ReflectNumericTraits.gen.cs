// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.SPIRV.Reflect;

[NativeName("SpvReflectNumericTraits")]
public partial struct ReflectNumericTraits
{
    [NativeName("scalar")]
    public Scalar Scalar;

    [NativeName("vector")]
    public Vector Vector;

    [NativeName("matrix")]
    public Matrix Matrix;

    [NativeName("Scalar")]
    public partial struct Scalar
    {
        [NativeName("width")]
        public uint Width;

        [NativeName("signedness")]
        public uint Signedness;
    }

    [NativeName("Vector")]
    public partial struct Vector
    {
        [NativeName("component_count")]
        public uint ComponentCount;
    }

    [NativeName("Matrix")]
    public partial struct Matrix
    {
        [NativeName("column_count")]
        public uint ColumnCount;

        [NativeName("row_count")]
        public uint RowCount;

        [NativeName("stride")]
        public uint Stride;
    }
}
