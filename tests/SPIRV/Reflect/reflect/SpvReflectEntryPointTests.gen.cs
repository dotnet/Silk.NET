// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "ReflectEntryPoint"/> struct.</summary>
public static unsafe partial class SpvReflectEntryPointTests
{
    /// <summary>Validates that the <see cref = "ReflectEntryPoint"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<ReflectEntryPoint>(), Is.EqualTo(sizeof(ReflectEntryPoint)));
    }

    /// <summary>Validates that the <see cref = "ReflectEntryPoint"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(ReflectEntryPoint).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "ReflectEntryPoint"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(ReflectEntryPoint), Is.EqualTo(152));
        }
        else
        {
            Assert.That(sizeof(ReflectEntryPoint), Is.EqualTo(92));
        }
    }
}
