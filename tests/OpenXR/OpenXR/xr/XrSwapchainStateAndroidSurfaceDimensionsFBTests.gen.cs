// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the OpenXR headers and corresponding dependencies.
// Original source is Copyright 2017-2026 The Khronos Group Inc. Licensed under the MIT license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.OpenXR.UnitTests;

/// <summary>Provides validation of the <see cref = "SwapchainStateAndroidSurfaceDimensionsFB"/> struct.</summary>
public static unsafe partial class XrSwapchainStateAndroidSurfaceDimensionsFBTests
{
    /// <summary>Validates that the <see cref = "SwapchainStateAndroidSurfaceDimensionsFB"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(
            Marshal.SizeOf<SwapchainStateAndroidSurfaceDimensionsFB>(),
            Is.EqualTo(sizeof(SwapchainStateAndroidSurfaceDimensionsFB))
        );
    }

    /// <summary>Validates that the <see cref = "SwapchainStateAndroidSurfaceDimensionsFB"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(SwapchainStateAndroidSurfaceDimensionsFB).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "SwapchainStateAndroidSurfaceDimensionsFB"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(SwapchainStateAndroidSurfaceDimensionsFB), Is.EqualTo(24));
        }
        else
        {
            Assert.That(sizeof(SwapchainStateAndroidSurfaceDimensionsFB), Is.EqualTo(16));
        }
    }
}
