// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Naming;

namespace Silk.NET.SilkTouch.Jobs;

internal static partial class Jobs
{
    public static SilkTouchHost DefineSpirvReflectJob(this SilkTouchHost host) =>
        host.DefineJob(
            "SPIRV-Reflect",
            new()
            {
                Solution = "Silk.NET.slnx",
                SourceProject = "sources/SPIRV/Reflect/Silk.NET.SPIRV.Reflect.csproj",
                // TestProject = "tests/SPIRV/Reflect/Silk.NET.SPIRV.Reflect.UnitTests.csproj", // TODO: Disabled due to issues identified during https://github.com/dotnet/Silk.NET/pull/2654
                DefaultLicenseHeader = "eng/silktouch/spirv-reflect/header.txt",
                DefaultNamespace = "Silk.NET.SPIRV.Reflect",
                DefaultTestNamespace = "Silk.NET.SPIRV.Reflect.UnitTests",
            },
            context =>
                context
                    .WithDefaultFunctionTransformers()
                    .AddIncludes()
                    .ClangScraper(
                        new()
                        {
                            ScrapeIf = static () => OperatingSystem.IsWindows(),

                            ClangSharpResponseFiles =
                            [
                                "eng/silktouch/spirv-reflect/**/generate.rsp",
                            ],
                            InputSourceRoot = "sources/SPIRV/Reflect",
                            InputTestRoot = "tests/SPIRV/Reflect",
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
                    .IdentifySharedPrefixes(new() { GlobalPrefixHints = ["spv", "SpvReflect"] })
                    .IdentifyAffixes(
                        new()
                        {
                            IdentifyAffixes = context =>
                            {
                                var name = context.UnaffixedName;
                                if (name.EndsWith("FlagBits"))
                                {
                                    name = name[.."FlagBits".Length];
                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        "SpirvFlagBits",
                                        "FlagBits"
                                    );

                                    context.AddNameAffix(
                                        NameAffixPosition.Inner,
                                        NameAffixType.Suffix,
                                        "SpirvFlags",
                                        "Flags"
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
                                ["SpvReflectShaderModule"] = "ReflectShaderModule",
                                ["SPV_REFLECT_DECORATION_NOPERSPECTIVE"] = "NoPerspective",
                            },
                            Affixes = new()
                            {
                                [NameAffixes.SharedPrefix] = new() { Remove = true },
                                ["SpirvFlagBits"] = new() { Remove = true },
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
                                ["SpvReflectModuleFlagBits"] = true,
                                ["SpvReflectVariableFlagBits"] = true,
                            },
                        }
                    )
                    .AddVTables()
                    .StripAttributes(
                        new() { Remove = ["NativeTypeName", "NameAffix", "Transformed"] }
                    )
        );
}
