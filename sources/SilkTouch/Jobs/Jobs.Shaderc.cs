// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Silk.NET.SilkTouch.Jobs;

internal static partial class Jobs
{
    public static SilkTouchHost DefineShadercJob(this SilkTouchHost host) =>
        host.DefineJob(
            "Shaderc",
            new()
            {
                Solution = "Silk.NET.slnx",
                SourceProject = "sources/Shaderc/Shaderc/Silk.NET.Shaderc.csproj",
                TestProject = "tests/Shaderc/Shaderc/Silk.NET.Shaderc.UnitTests.csproj",
                DefaultLicenseHeader = "eng/silktouch/shaderc/header.txt",
                DefaultNamespace = "Silk.NET.Shaderc",
                DefaultTestNamespace = "Silk.NET.Shaderc.UnitTests",
            },
            context =>
                context
                    .WithDefaultFunctionTransformers()
                    .AddIncludes()
                    .ClangScraper(
                        new()
                        {
                            ScrapeIf = static () => OperatingSystem.IsWindows(),

                            ClangSharpResponseFiles = ["eng/silktouch/shaderc/**/generate.rsp"],
                            InputSourceRoot = "sources/Shaderc/Shaderc",
                            InputTestRoot = "tests/Shaderc/Shaderc",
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
                    .IdentifyAffixes(
                        new()
                        {
                            IdentifyAffixes = context =>
                            {
                                var name = context.UnaffixedName;
                                KhronosBindings.IdentifyVendorSuffix(context, ref name);
                            },
                        }
                    )
                    .IdentifySharedPrefixes(new() { GlobalPrefixHints = ["shaderc_"] })
                    .PrettifyNames(
                        new()
                        {
                            Affixes = new()
                            {
                                [NameAffixes.SharedPrefix] = new() { Remove = true },
                                [NameAffixes.KhronosVendor] = new() { Capitalize = true },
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
