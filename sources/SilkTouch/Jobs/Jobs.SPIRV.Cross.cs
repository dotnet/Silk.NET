// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Mods;
using static Silk.NET.SilkTouch.SilkConstants;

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
                                new TransformEnums.EnumMemberFilterConfiguration()
                                {
                                    MemberValue = "2147483647",
                                    MemberName = "Max",
                                },
                                new TransformEnums.EnumMemberFilterConfiguration()
                                {
                                    MemberValue = "2147483647",
                                    MemberName = "MAX",
                                },
                            ],
                        }
                    )
                    .IdentifySharedPrefixes(new() { GlobalPrefixHints = ["spv", "spvc"] })
                    .PrettifyNames(
                        new()
                        {
                            Affixes = new()
                            {
                                [NameAffixes.SharedPrefix] = new() { Remove = true },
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
