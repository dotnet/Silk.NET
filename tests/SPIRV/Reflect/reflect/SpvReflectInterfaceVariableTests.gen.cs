// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Reflect.UnitTests;

/// <summary>Provides validation of the <see cref = "ReflectInterfaceVariable"/> struct.</summary>
public static unsafe partial class SpvReflectInterfaceVariableTests
{
    /// <summary>Validates that the <see cref = "ReflectInterfaceVariable"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(
            Marshal.SizeOf<ReflectInterfaceVariable>(),
            Is.EqualTo(sizeof(ReflectInterfaceVariable))
        );
    }

    /// <summary>Validates that the <see cref = "ReflectInterfaceVariable"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(ReflectInterfaceVariable).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "ReflectInterfaceVariable"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(ReflectInterfaceVariable), Is.EqualTo(376));
        }
        else
        {
            Assert.That(sizeof(ReflectInterfaceVariable), Is.EqualTo(340));
        }
    }
}
