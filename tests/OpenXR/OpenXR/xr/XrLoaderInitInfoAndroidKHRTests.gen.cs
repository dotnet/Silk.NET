// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.OpenXR.UnitTests;

/// <summary>Provides validation of the <see cref = "LoaderInitInfoAndroidKHR"/> struct.</summary>
public static unsafe partial class XrLoaderInitInfoAndroidKHRTests
{
    /// <summary>Validates that the <see cref = "LoaderInitInfoAndroidKHR"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(
            Marshal.SizeOf<LoaderInitInfoAndroidKHR>(),
            Is.EqualTo(sizeof(LoaderInitInfoAndroidKHR))
        );
    }

    /// <summary>Validates that the <see cref = "LoaderInitInfoAndroidKHR"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(LoaderInitInfoAndroidKHR).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "LoaderInitInfoAndroidKHR"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(LoaderInitInfoAndroidKHR), Is.EqualTo(32));
        }
        else
        {
            Assert.That(sizeof(LoaderInitInfoAndroidKHR), Is.EqualTo(16));
        }
    }
}
