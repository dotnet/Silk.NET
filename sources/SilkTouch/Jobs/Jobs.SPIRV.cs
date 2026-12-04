// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Mods;
using static Silk.NET.SilkTouch.SilkConstants;

namespace Silk.NET.SilkTouch.Jobs;

internal static partial class Jobs
{
    public static SilkTouchHost DefineSpirvJob(this SilkTouchHost host) =>
        host.DefineJob(
            "SPIRV",
            new()
            {
                Solution = "Silk.NET.slnx",
                SourceProject = "sources/SPIRV/SPIRV/Silk.NET.SPIRV.csproj",
                TestProject = "tests/SPIRV/SPIRV/Silk.NET.SPIRV.UnitTests.csproj",
                DefaultLicenseHeader = "eng/silktouch/spirv/header.txt",
                DefaultNamespace = "Silk.NET.SPIRV",
                DefaultTestNamespace = "Silk.NET.SPIRV.UnitTests",
            },
            context =>
                context
                    .WithDefaultFunctionTransformers()
                    .AddIncludes()
                    .ClangScraper(
                        new()
                        {
                            ScrapeIf = static () => OperatingSystem.IsWindows(),

                            ClangSharpResponseFiles = ["eng/silktouch/spirv/**/generate.rsp"],
                            InputSourceRoot = "sources/SPIRV",
                            InputTestRoot = "tests/SPIRV",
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
                            ],
                        }
                    )
                    .IdentifySharedPrefixes(
                        new()
                        {
                            GlobalPrefixHints = ["spv"],
                            PrefixOverrides = new Dictionary<string, string>()
                            {
                                [""] = "Spv",
                                ["SpvPackedVectorFormat_"] = "SpvPackedVectorFormatPackedVector",
                            },
                        }
                    )
                    .PrettifyNames(
                        new()
                        {
                            NameOverrides = new Dictionary<string, string>()
                            {
                                ["Spirv"] = "Spirv",
                            },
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
                            FlagsOverrides = new Dictionary<string, bool>()
                            {
                                ["SpvKernelEnqueueFlags_"] = true,
                            },
                        }
                    )
                    .AddVTables()
                    .StripAttributes(
                        new() { Remove = ["NativeTypeName", "NameAffix", "Transformed"] }
                    )
        );
}
