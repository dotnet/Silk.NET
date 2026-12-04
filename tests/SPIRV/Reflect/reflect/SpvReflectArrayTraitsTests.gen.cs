// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "ArrayTraits"/> struct.</summary>
public static unsafe partial class SpvReflectArrayTraitsTests
{
    /// <summary>Validates that the <see cref = "ArrayTraits"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<ArrayTraits>(), Is.EqualTo(sizeof(ArrayTraits)));
    }

    /// <summary>Validates that the <see cref = "ArrayTraits"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(ArrayTraits).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "ArrayTraits"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        Assert.That(sizeof(ArrayTraits), Is.EqualTo(264));
    }
}
