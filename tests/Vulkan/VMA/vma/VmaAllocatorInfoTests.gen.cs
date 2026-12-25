// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.Vulkan.VMA.UnitTests;

/// <summary>Provides validation of the <see cref = "AllocatorInfo"/> struct.</summary>
public static unsafe partial class VmaAllocatorInfoTests
{
    /// <summary>Validates that the <see cref = "AllocatorInfo"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<AllocatorInfo>(), Is.EqualTo(sizeof(AllocatorInfo)));
    }

    /// <summary>Validates that the <see cref = "AllocatorInfo"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(AllocatorInfo).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "AllocatorInfo"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(AllocatorInfo), Is.EqualTo(24));
        }
        else
        {
            Assert.That(sizeof(AllocatorInfo), Is.EqualTo(12));
        }
    }
}
