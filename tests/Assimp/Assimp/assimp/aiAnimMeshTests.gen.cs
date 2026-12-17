// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.Assimp.UnitTests;

/// <summary>Provides validation of the <see cref = "AnimMesh"/> struct.</summary>
public static unsafe partial class aiAnimMeshTests
{
    /// <summary>Validates that the <see cref = "AnimMesh"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<AnimMesh>(), Is.EqualTo(sizeof(AnimMesh)));
    }

    /// <summary>Validates that the <see cref = "AnimMesh"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(AnimMesh).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "AnimMesh"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(AnimMesh), Is.EqualTo(1200));
        }
        else
        {
            Assert.That(sizeof(AnimMesh), Is.EqualTo(1116));
        }
    }
}
