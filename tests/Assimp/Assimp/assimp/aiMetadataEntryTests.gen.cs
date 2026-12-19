// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Assimp headers and corresponding dependencies of Assimp.
// Original source is Copyright (c) 2006-2026, assimp team. Licensed under the BSD-3-Clause license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.Assimp.UnitTests;

/// <summary>Provides validation of the <see cref = "MetadataEntry"/> struct.</summary>
public static unsafe partial class aiMetadataEntryTests
{
    /// <summary>Validates that the <see cref = "MetadataEntry"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<MetadataEntry>(), Is.EqualTo(sizeof(MetadataEntry)));
    }

    /// <summary>Validates that the <see cref = "MetadataEntry"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(MetadataEntry).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "MetadataEntry"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(MetadataEntry), Is.EqualTo(16));
        }
        else
        {
            Assert.That(sizeof(MetadataEntry), Is.EqualTo(8));
        }
    }
}
