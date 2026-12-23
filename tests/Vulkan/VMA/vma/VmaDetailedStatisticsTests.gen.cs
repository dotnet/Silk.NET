// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.Vulkan.VMA.UnitTests;

/// <summary>Provides validation of the <see cref = "DetailedStatistics"/> struct.</summary>
public static unsafe partial class VmaDetailedStatisticsTests
{
    /// <summary>Validates that the <see cref = "DetailedStatistics"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<DetailedStatistics>(), Is.EqualTo(sizeof(DetailedStatistics)));
    }

    /// <summary>Validates that the <see cref = "DetailedStatistics"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(DetailedStatistics).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "DetailedStatistics"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(DetailedStatistics), Is.EqualTo(64));
        }
        else
        {
            Assert.That(sizeof(DetailedStatistics), Is.EqualTo(36));
        }
    }
}
