// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiExportDataBlob")]
public unsafe partial struct ExportDataBlob
{
    [NativeName("size")]
    public nuint Size;

    [NativeName("data")]
    public void* Data;

    [NativeName("name")]
    public String Name;

    [NativeName("next")]
    public ExportDataBlob* Next;

    public ExportDataBlob()
    {
        Size = 0;
        Data = Next = null;
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(unchecked((byte*)(Data)));
        cxx_delete(Next);
    }
}
