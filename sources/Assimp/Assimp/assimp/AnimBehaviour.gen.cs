// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Silk.NET.Assimp;

[NativeName("aiAnimBehaviour")]
public enum AnimBehaviour : uint
{
    [NativeName("aiAnimBehaviour_DEFAULT")]
    Default = 0,

    [NativeName("aiAnimBehaviour_CONSTANT")]
    Constant = 1,

    [NativeName("aiAnimBehaviour_LINEAR")]
    Linear = 2,

    [NativeName("aiAnimBehaviour_REPEAT")]
    Repeat = 3,

    [NativeName("_aiAnimBehaviour_Force32Bit")]
    NimBehaviourForce32Bit = 2147483647,
}
