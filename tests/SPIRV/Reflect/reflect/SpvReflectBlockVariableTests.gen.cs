// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "BlockVariable"/> struct.</summary>
public static unsafe partial class SpvReflectBlockVariableTests
{
    /// <summary>Validates that the <see cref = "BlockVariable"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<BlockVariable>(), Is.EqualTo(sizeof(BlockVariable)));
    }

    /// <summary>Validates that the <see cref = "BlockVariable"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(BlockVariable).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "BlockVariable"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(BlockVariable), Is.EqualTo(360));
        }
        else
        {
            Assert.That(sizeof(BlockVariable), Is.EqualTo(336));
        }
    }
}
