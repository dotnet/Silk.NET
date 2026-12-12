// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Tools.UnitTests;

/// <summary>Provides validation of the <see cref = "ConstBinary"/> struct.</summary>
public static unsafe partial class spv_const_binary_tTests
{
    /// <summary>Validates that the <see cref = "ConstBinary"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<ConstBinary>(), Is.EqualTo(sizeof(ConstBinary)));
    }

    /// <summary>Validates that the <see cref = "ConstBinary"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(ConstBinary).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "ConstBinary"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(ConstBinary), Is.EqualTo(16));
        }
        else
        {
            Assert.That(sizeof(ConstBinary), Is.EqualTo(8));
        }
    }
}
