// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Naming;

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
                    .WithDefaultFunctionTransformers(
                        new() { BoolTypes = new() { ["VkBool32"] = null } }
                    )
                    .AddIncludes()
                    .ClangScraper(
                        new()
                        {
                            ScrapeIf = static () => OperatingSystem.IsWindows(),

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
                    .TransformProperties(new() { BoolTypes = new() { ["VkBool32"] = null } })
                    .IdentifySharedPrefixes(new() { GlobalPrefixHints = ["vma"] })
                    .IdentifyAffixes(
                        new()
                        {
                            IdentifyAffixes = context =>
                            {
                                var name = context.UnaffixedName;
                                if (
                                    context.AffixedName.Contains("VmaVulkanFunctions")
                                    && name.StartsWith("_vk")
                                )
                                {
                                    name = name["_vk".Length..];
                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Prefix,
                                        "VmaVulkanFunctionsExtraPrefix",
                                        "_vk"
                                    );
                                }

                                if (name.EndsWith("_T"))
                                {
                                    name = name[.."_T".Length];
                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        KhronosBindings.KhronosTypeSuffix,
                                        "_T"
                                    );
                                }

                                if (name.EndsWith("FlagBits"))
                                {
                                    name = name[.."FlagBits".Length];
                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        KhronosBindings.KhronosFlagBits,
                                        "FlagBits"
                                    );

                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        KhronosBindings.KhronosFlags,
                                        "Flags"
                                    );
                                }

                                KhronosBindings.IdentifyVendorSuffix(context, ref name);
                            },
                        }
                    )
                    .PrettifyNames(
                        new()
                        {
                            NameOverrides = new() { ["VmaBudget.budget"] = "Value" },
                            Affixes = new()
                            {
                                [NameAffixes.SharedPrefix] = new() { Remove = true },
                                [KhronosBindings.KhronosTypeSuffix] = new() { Remove = true },
                                [KhronosBindings.KhronosFlagBits] = new() { Remove = true },
                                ["VmaVulkanFunctionsExtraPrefix"] = new() { Remove = true },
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

                            RemoveMembers =
                            [
                                new() { MemberName = "MaxEnum", MemberValue = "0x7FFFFFFF" },
                            ],
                        }
                    )
                    .AddVTables()
                    .StripAttributes(
                        new() { Remove = ["NativeTypeName", "NameAffix", "Transformed"] }
                    )
        );
}
