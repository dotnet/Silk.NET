// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Tools.UnitTests;

/// <summary>Provides validation of the <see cref = "ParsedOperandT"/> struct.</summary>
public static unsafe partial class spv_parsed_operand_tTests
{
    /// <summary>Validates that the <see cref = "ParsedOperandT"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<ParsedOperandT>(), Is.EqualTo(sizeof(ParsedOperandT)));
    }

    /// <summary>Validates that the <see cref = "ParsedOperandT"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(ParsedOperandT).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "ParsedOperandT"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        Assert.That(sizeof(ParsedOperandT), Is.EqualTo(20));
    }
}
