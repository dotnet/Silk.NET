// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Mods;
using Silk.NET.SilkTouch.Naming;

namespace Silk.NET.SilkTouch.UnitTests;

public class IdentifyAffixesTests
{
    static IdentifyAffixesTests()
    {
        if (!VerifyDiffPlex.Initialized)
        {
            VerifyDiffPlex.Initialize();
        }
    }

    [Test]
    public async Task IdentifiesAffixes_InterfacePrefix()
    {
        var project = TestUtils
            .CreateTestProject()
            .AddDocument(
                "IDevice.gen.cs",
                """
                public struct IDevice { }
                public struct Device { }
                """
            )
            .Project;

        var context = new DummyModContext() { SourceProject = project };

        var extractHandles = new IdentifyAffixes(
            new IdentifyAffixes.Configuration()
            {
                IdentifyAffixes = context =>
                {
                    var name = context.UnaffixedName;
                    if (name.StartsWith("I"))
                    {
                        name = name["I".Length..];
                        context.AddNameAffix(
                            NameAffixPosition.Inner,
                            NameAffixType.Suffix,
                            "Interface",
                            "I"
                        );
                    }
                },
            }
        );

        await extractHandles.ExecuteAsync(context);

        // IDevice should have an Interface NameAffix added to it
        // Device should be left unchanged
        await TestUtils.VerifyDocumentsAsync(context.SourceProject.Documents);
    }

    [Test]
    public async Task IdentifiesAffixes_HandleType()
    {
        var project = TestUtils
            .CreateTestProject()
            .AddDocument(
                "Device_T.gen.cs",
                """
                public struct Device_T { }
                public struct Device { }
                """
            )
            .Project;

        var context = new DummyModContext() { SourceProject = project };

        var extractHandles = new IdentifyAffixes(
            new IdentifyAffixes.Configuration()
            {
                IdentifyAffixes = context =>
                {
                    var name = context.UnaffixedName;
                    if (name.EndsWith("_T"))
                    {
                        name = name[.."_T".Length];
                        context.AddNameAffix(
                            NameAffixPosition.Inner,
                            NameAffixType.Prefix,
                            "HandleType",
                            "_T"
                        );
                    }
                },
            }
        );

        await extractHandles.ExecuteAsync(context);

        // Device_T should have a HandleType NameAffix added to it
        // Device should be left unchanged
        await TestUtils.VerifyDocumentsAsync(context.SourceProject.Documents);
    }
}
