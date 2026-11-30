// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.Assimp.UnitTests;

/// <summary>Provides validation of the <see cref = "Color3D"/> struct.</summary>
public static unsafe partial class aiColor3DTests
{
    /// <summary>Validates that the <see cref = "Color3D"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<Color3D>(), Is.EqualTo(sizeof(Color3D)));
    }

    /// <summary>Validates that the <see cref = "Color3D"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(Color3D).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "Color3D"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        Assert.That(sizeof(Color3D), Is.EqualTo(12));
    }
}
