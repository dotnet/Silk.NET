// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiFace")]
public unsafe partial struct Face
{
    [NativeName("mNumIndices")]
    public uint MNumIndices;

    [NativeName("mIndices")]
    public uint* MIndices;

    public Face()
    {
        MNumIndices = 0;
        MIndices = null;
    }

    public Face(Face* o)
    {
        MNumIndices = 0;
        MIndices = null;
        *this.OpAssign(o);
    }

    [NativeName("Dispose")]
    public void Dispose()
    {
        cxx_delete(MIndices);
    }

    [NativeName("op_Assign")]
    public Face* OpAssign(Face* o)
    {
        if (o == this)
        {
            return (Face*)Unsafe.AsPointer(ref this);
        }
        cxx_delete(MIndices);
        MNumIndices = o->MNumIndices;
        if ((MNumIndices) != 0)
        {
            MIndices = cxx_new<uint>(sizeof(uint));
            NativeMemory.Copy(o->MIndices, MIndices, MNumIndices * (uint)(sizeof(uint)));
        }
        else
        {
            MIndices = null;
        }
        return (Face*)Unsafe.AsPointer(ref this);
    }

    [NativeName("Equals")]
    public readonly bool Equals(Face* o)
    {
        if (MIndices == o->MIndices)
        {
            return true;
        }
        if (null != MIndices && MNumIndices != o->MNumIndices)
        {
            return false;
        }
        if (null == MIndices)
        {
            return false;
        }
        for (uint i = 0; i < this.MNumIndices; ++i)
        {
            if (MIndices[i] != o->MIndices[i])
            {
                return false;
            }
        }
        return true;
    }

    [NativeName("NotEquals")]
    public readonly bool NotEquals(Face* o)
    {
        return !(*this.Equals(o));
    }
}
