// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Silk.NET.SPIRV.Tools.UnitTests;

/// <summary>Provides validation of the <see cref = "ParsedInstructionT"/> struct.</summary>
public static unsafe partial class spv_parsed_instruction_tTests
{
    /// <summary>Validates that the <see cref = "ParsedInstructionT"/> struct is blittable.</summary>

    [Test]
    public static void IsBlittableTest()
    {
        Assert.That(Marshal.SizeOf<ParsedInstructionT>(), Is.EqualTo(sizeof(ParsedInstructionT)));
    }

    /// <summary>Validates that the <see cref = "ParsedInstructionT"/> struct has the right <see cref = "LayoutKind"/>.</summary>

    [Test]
    public static void IsLayoutSequentialTest()
    {
        Assert.That(typeof(ParsedInstructionT).IsLayoutSequential, Is.True);
    }

    /// <summary>Validates that the <see cref = "ParsedInstructionT"/> struct has the correct size.</summary>

    [Test]
    public static void SizeOfTest()
    {
        if (Environment.Is64BitProcess)
        {
            Assert.That(sizeof(ParsedInstructionT), Is.EqualTo(40));
        }
        else
        {
            Assert.That(sizeof(ParsedInstructionT), Is.EqualTo(28));
        }
    }
}
