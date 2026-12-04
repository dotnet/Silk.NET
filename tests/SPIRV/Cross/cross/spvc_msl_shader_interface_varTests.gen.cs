// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Cross headers and corresponding dependencies of SPIRV Cross.
// Original source is Copyright (c) 2016-2021 The Khronos Group, Inc. Licensed under the Apache-2.0 license.
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Cross.UnitTests;

/// <summary>Provides validation of the <see cref = "MslShaderInterfaceVar"/> struct.</summary>
public static unsafe partial class spvc_msl_shader_interface_varTests
{
    /// <summary>Validates that the <see cref = "MslShaderInterfaceVar"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(
            Marshal.SizeOf<MslShaderInterfaceVar>(),
            Is.EqualTo(sizeof(MslShaderInterfaceVar))
        );
    }

    /// <summary>Validates that the <see cref = "MslShaderInterfaceVar"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(MslShaderInterfaceVar).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "MslShaderInterfaceVar"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        Assert.That(sizeof(MslShaderInterfaceVar), Is.EqualTo(16));
    }
}
