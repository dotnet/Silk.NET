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
                IdentifyAffixes = (nativeName, affixedName, unaffixedName, attributes, node) =>
                {
                    if (unaffixedName.StartsWith('I'))
                    {
                        attributes = attributes.AddNameAffix(
                            NameAffixType.Suffix,
                            "Interface",
                            "I",
                            true
                        );
                    }

                    return attributes;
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
                IdentifyAffixes = (nativeName, affixedName, unaffixedName, attributes, node) =>
                {
                    if (unaffixedName.EndsWith("_T"))
                    {
                        attributes = attributes.AddNameAffix(
                            NameAffixType.Prefix,
                            "HandleType",
                            "_T",
                            true
                        );
                    }

                    return attributes;
                },
            }
        );

        await extractHandles.ExecuteAsync(context);

        // Device_T should have a HandleType NameAffix added to it
        // Device should be left unchanged
        await TestUtils.VerifyDocumentsAsync(context.SourceProject.Documents);
    }
}
