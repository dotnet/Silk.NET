// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Naming;

namespace Silk.NET.SilkTouch.Jobs;

internal static partial class Jobs
{
    public static SilkTouchHost DefineSpirvCrossJob(this SilkTouchHost host) =>
        host.DefineJob(
            "SPIRV-Cross",
            new()
            {
                Solution = "Silk.NET.slnx",
                SourceProject = "sources/SPIRV/Cross/Silk.NET.SPIRV.Cross.csproj",
                TestProject = "tests/SPIRV/Cross/Silk.NET.SPIRV.Cross.UnitTests.csproj",
                DefaultLicenseHeader = "eng/silktouch/spirv-cross/header.txt",
                DefaultNamespace = "Silk.NET.SPIRV.Cross",
                DefaultTestNamespace = "Silk.NET.SPIRV.Cross.UnitTests",
            },
            context =>
                context
                    .WithDefaultFunctionTransformers()
                    .AddIncludes()
                    .ClangScraper(
                        new()
                        {
                            ScrapeIf = static () => OperatingSystem.IsWindows(),

                            ClangSharpResponseFiles = ["eng/silktouch/spirv-cross/**/generate.rsp"],
                            InputSourceRoot = "sources/SPIRV/Cross",
                            InputTestRoot = "tests/SPIRV/Cross",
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
                                new() { MemberValue = "2147483647", MemberName = "MAX" },
                            ],
                        }
                    )
                    .IdentifySharedPrefixes(new() { GlobalPrefixHints = ["spv", "spvc"] })
                    .IdentifyAffixes(
                        new()
                        {
                            IdentifyAffixes = context =>
                            {
                                var name = context.UnaffixedName;
                                if (name.EndsWith("_s"))
                                {
                                    name = name[.."_s".Length];
                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        SpirvBindings.SpirvStructSuffix,
                                        "_s"
                                    );
                                }

                                if (name.EndsWith("flag_bits"))
                                {
                                    name = name[.."flag_bits".Length];
                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        SpirvBindings.SpirvFlagBits,
                                        "flag_bits"
                                    );

                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        SpirvBindings.SpirvFlags,
                                        "Flags"
                                    );
                                }
                            },
                        }
                    )
                    .PrettifyNames(
                        new()
                        {
                            NameOverrides = new Dictionary<string, string>()
                            {
                                ["SpvCross"] = "SpvCross",
                            },
                            Affixes = new()
                            {
                                [NameAffixes.SharedPrefix] = new() { Remove = true },
                                [SpirvBindings.SpirvStructSuffix] = new() { Remove = true },
                                [SpirvBindings.SpirvFlagBits] = new() { Remove = true },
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
