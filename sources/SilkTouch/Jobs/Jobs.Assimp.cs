// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using static Silk.NET.SilkTouch.SilkConstants;

namespace Silk.NET.SilkTouch.Jobs;

internal static partial class Jobs
{
    public static SilkTouchHost DefineAssimpJob(this SilkTouchHost host) =>
        host.DefineJob(
            "Assimp",
            new()
            {
                Solution = "Silk.NET.slnx",
                SourceProject = "sources/Assimp/Assimp/Silk.NET.Assimp.csproj",
                TestProject = "tests/Assimp/Assimp/Silk.NET.Assimp.UnitTests.csproj",
                DefaultLicenseHeader = "eng/silktouch/sdl/header.txt",
                DefaultNamespace = "Silk.NET.Assimp",
                DefaultTestNamespace = "Silk.NET.Assimp.UnitTests",
            },
            context =>
                context
                    .WithDefaultFunctionTransformers()
                    .AddIncludes()
                    .ClangScraper(
                        new()
                        {
                            ScrapeIf = static () => OperatingSystem.IsWindows(),

                            ClangSharpResponseFiles = ["eng/silktouch/sdl/**/generate.rsp"],
                            InputSourceRoot = "sources/Assimp",
                            InputTestRoot = "tests/Assimp",
                        }
                    )
                    .MarkNativeNames()
                    .ExtractHandles()
                    .ExtractNestedTypes()
                    .ExtractEnumConstants()
                    .ExtractFunctionPointers()
                    .TransformHandles(new() { UseDsl = true })
                    .TransformFunctions()
                    .TransformProperties(new() { BoolTypes = new() { ["Assimp_bool"] = null } })
                    .IdentifySharedPrefixes(new() { GlobalPrefixHints = ["Assimp"] })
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
                        }
                    )
                    .AddVTables()
                    .StripAttributes(
                        new() { Remove = ["NativeTypeName", "NameAffix", "Transformed"] }
                    )
        );
}
