// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Naming;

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
                                new() { MemberValue = "2147483647", MemberName = "Max" },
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
                    .IdentifyAffixes(
                        new()
                        {
                            IdentifyAffixes = context =>
                            {
                                var name = context.UnaffixedName;

                                var maskOrShiftMatch = SpirvBindings.MaskOrShift().Match(name);
                                if (maskOrShiftMatch.Success)
                                {
                                    name = name[..^maskOrShiftMatch.Groups["Suffix"].Length];
                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        "SpirvMaskOrShift",
                                        maskOrShiftMatch.Groups["Suffix"].Value
                                    );
                                }

                                var vendorSuffixesMatch = SpirvBindings
                                    .VendorSuffixes()
                                    .Match(name);
                                if (
                                    vendorSuffixesMatch.Success
                                    && !SpirvBindings.NotVendorSuffixes().IsMatch(name)
                                )
                                {
                                    name = name[..^vendorSuffixesMatch.Groups["Suffix"].Length];
                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        NameAffixes.KhronosVendor,
                                        vendorSuffixesMatch.Groups["Suffix"].Value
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
                                ["Spirv"] = "Spirv",
                            },
                            Affixes = new()
                            {
                                [NameAffixes.KhronosVendor] = new() { Order = -1 },
                                [NameAffixes.SharedPrefix] = new() { Remove = true },
                                ["SpirvEnumMaskNoneMember"] = new() { Remove = true },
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
