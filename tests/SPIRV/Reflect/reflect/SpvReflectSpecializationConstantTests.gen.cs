// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "SpecializationConstant"/> struct.</summary>
public static unsafe partial class SpvReflectSpecializationConstantTests
{
    /// <summary>Validates that the <see cref = "SpecializationConstant"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(
            Marshal.SizeOf<SpecializationConstant>(),
            Is.EqualTo(sizeof(SpecializationConstant))
        );
    }

    /// <summary>Validates that the <see cref = "SpecializationConstant"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(SpecializationConstant).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "SpecializationConstant"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(SpecializationConstant), Is.EqualTo(40));
        }
        else
        {
            Assert.That(sizeof(SpecializationConstant), Is.EqualTo(24));
        }
    }
}
