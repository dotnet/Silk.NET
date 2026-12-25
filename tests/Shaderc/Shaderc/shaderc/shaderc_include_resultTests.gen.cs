// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Shaderc headers and corresponding dependencies of Shaderc.
// Original source is Copyright (c) 2015-2018 The Shaderc Authors. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.Shaderc.UnitTests;

/// <summary>Provides validation of the <see cref = "IncludeResult"/> struct.</summary>
public static unsafe partial class shaderc_include_resultTests
{
    /// <summary>Validates that the <see cref = "IncludeResult"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<IncludeResult>(), Is.EqualTo(sizeof(IncludeResult)));
    }

    /// <summary>Validates that the <see cref = "IncludeResult"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(IncludeResult).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "IncludeResult"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(IncludeResult), Is.EqualTo(40));
        }
        else
        {
            Assert.That(sizeof(IncludeResult), Is.EqualTo(20));
        }
    }
}
