// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Cross.UnitTests;

/// <summary>Provides validation of the <see cref = "CMslSamplerYcbcrConversion"/> struct.</summary>
public static unsafe partial class spvc_msl_sampler_ycbcr_conversionTests
{
    /// <summary>Validates that the <see cref = "CMslSamplerYcbcrConversion"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(
            Marshal.SizeOf<CMslSamplerYcbcrConversion>(),
            Is.EqualTo(sizeof(CMslSamplerYcbcrConversion))
        );
    }

    /// <summary>Validates that the <see cref = "CMslSamplerYcbcrConversion"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(CMslSamplerYcbcrConversion).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "CMslSamplerYcbcrConversion"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        Assert.That(sizeof(CMslSamplerYcbcrConversion), Is.EqualTo(48));
    }
}
