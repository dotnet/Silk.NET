// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Naming;

namespace Silk.NET.SilkTouch.Jobs;

internal static partial class Jobs
{
    public static SilkTouchHost DefineSpirvToolsJob(this SilkTouchHost host) =>
        host.DefineJob(
            "SPIRV-Tools",
            new()
            {
                Solution = "Silk.NET.slnx",
                SourceProject = "sources/SPIRV/Tools/Silk.NET.SPIRV.Tools.csproj",
                TestProject = "tests/SPIRV/Tools/Silk.NET.SPIRV.Tools.UnitTests.csproj",
                DefaultLicenseHeader = "eng/silktouch/spirv-tools/header.txt",
                DefaultNamespace = "Silk.NET.SPIRV.Tools",
                DefaultTestNamespace = "Silk.NET.SPIRV.Tools.UnitTests",
            },
            context =>
                context
                    .WithDefaultFunctionTransformers()
                    .AddIncludes()
                    .ClangScraper(
                        new()
                        {
                            ScrapeIf = static () => OperatingSystem.IsWindows(),

                            ClangSharpResponseFiles = ["eng/silktouch/spirv-tools/**/generate.rsp"],
                            InputSourceRoot = "sources/SPIRV/Tools",
                            InputTestRoot = "tests/SPIRV/Tools",
                        }
                    )
                    .MarkNativeNames()
                    .ExtractHandles()
                    .ExtractNestedTypes()
                    .ExtractEnumConstants()
                    .ExtractFunctionPointers()
                    .TransformHandles(new() { UseDsl = true })
                    .TransformFunctions()
                    .TransformProperties()
                    .TransformEnums(
                        new()
                        {
                            RemoveMembers =
                            [
                                new() { MemberValue = "2147483647", MemberName = "Max" },
                                new() { MemberValue = "2147483647", MemberName = "FORCE_32BIT" },
                            ],
                        }
                    )
                    .IdentifyAffixes(
                        new()
                        {
                            IdentifyAffixes = (
                                nativeName,
                                affixedName,
                                unaffixedName,
                                attributes,
                                node
                            ) =>
                            {
                                if (unaffixedName.EndsWith("_t"))
                                {
                                    attributes = attributes.AddNameAffix(
                                        NameAffixType.Suffix,
                                        "TypeSuffix",
                                        "_t",
                                        true
                                    );
                                }

                                return attributes;
                            },
                        }
                    )
                    .IdentifySharedPrefixes(new() { GlobalPrefixHints = ["spv"] })
                    .PrettifyNames(
                        new()
                        {
                            Affixes = new()
                            {
                                [NameAffixes.SharedPrefix] = new() { Remove = true },
                                ["TypeSuffix"] = new() { Remove = true },
                            },
                        }
                    )
                    .TransformEnums(
                        new()
                        {
                            AddNoneMemberToFlags = true,
                            RewriteMemberValues = true,
                            SortMembers = true,
                            IdentifyFlags = true,
                        }
                    )
                    .AddVTables()
                    .StripAttributes(
                        new() { Remove = ["NativeTypeName", "NameAffix", "Transformed"] }
                    )
        );
}
