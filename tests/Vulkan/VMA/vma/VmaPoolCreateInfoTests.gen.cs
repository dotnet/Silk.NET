// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.Vulkan.VMA.UnitTests;

/// <summary>Provides validation of the <see cref = "PoolCreateInfo"/> struct.</summary>
public static unsafe partial class VmaPoolCreateInfoTests
{
    /// <summary>Validates that the <see cref = "PoolCreateInfo"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<PoolCreateInfo>(), Is.EqualTo(sizeof(PoolCreateInfo)));
    }

    /// <summary>Validates that the <see cref = "PoolCreateInfo"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(PoolCreateInfo).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "PoolCreateInfo"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(PoolCreateInfo), Is.EqualTo(56));
        }
        else
        {
            Assert.That(sizeof(PoolCreateInfo), Is.EqualTo(32));
        }
    }
}
