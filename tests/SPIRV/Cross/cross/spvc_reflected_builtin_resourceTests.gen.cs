// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Cross.UnitTests;

/// <summary>Provides validation of the <see cref = "CReflectedBuiltinResource"/> struct.</summary>
public static unsafe partial class spvc_reflected_builtin_resourceTests
{
    /// <summary>Validates that the <see cref = "CReflectedBuiltinResource"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(
            Marshal.SizeOf<CReflectedBuiltinResource>(),
            Is.EqualTo(sizeof(CReflectedBuiltinResource))
        );
    }

    /// <summary>Validates that the <see cref = "CReflectedBuiltinResource"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(CReflectedBuiltinResource).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "CReflectedBuiltinResource"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(CReflectedBuiltinResource), Is.EqualTo(32));
        }
        else
        {
            Assert.That(sizeof(CReflectedBuiltinResource), Is.EqualTo(24));
        }
    }
}
