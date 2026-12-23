// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.SilkTouch.Jobs;

internal static partial class Jobs
{
    public static SilkTouchHost DefineVMAJob(this SilkTouchHost host) =>
        host.DefineJob(
            "VMA",
            new()
            {
                Solution = "Silk.NET.slnx",
                SourceProject = "sources/Vulkan/VMA/Silk.NET.Vulkan.VMA.csproj",
                TestProject = "tests/Vulkan/VMA/Silk.NET.Vulkan.VMA.UnitTests.csproj",
                DefaultLicenseHeader = "eng/silktouch/vma/header.txt",
                DefaultNamespace = "Silk.NET.Vulkan.VMA",
                DefaultTestNamespace = "Silk.NET.Vulkan.VMA.UnitTests",
            },
            context =>
                context
                    .WithDefaultFunctionTransformers()
                    .AddIncludes()
                    .ClangScraper(
                        new()
                        {
                            // TODO
                            // ScrapeIf = static () => OperatingSystem.IsWindows(),

                            ClangSharpResponseFiles = ["eng/silktouch/vma/**/generate.rsp"],
                            InputSourceRoot = "sources/Vulkan/VMA",
                            InputTestRoot = "tests/Vulkan/VMA",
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
                    .IdentifySharedPrefixes(new() { GlobalPrefixHints = ["vma"] })
                    .PrettifyNames(
                        new()
                        {
                            NameOverrides = new() { ["VmaBudget.budget"] = "Value" },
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
