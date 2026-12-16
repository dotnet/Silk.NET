// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Silk.NET.SilkTouch.Naming;

namespace Silk.NET.SilkTouch.Jobs;

internal static partial class Jobs
{
    public static SilkTouchHost DefineSpirvHeadersJob(this SilkTouchHost host) =>
        host.DefineJob(
            "SPIRV-Headers",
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

                                if (context.Node is EnumMemberDeclarationSyntax)
                                {
                                    var maskNoneMatch = SpirvBindings
                                        .MaskNoneEnumMember()
                                        .Match(name);
                                    if (maskNoneMatch.Success)
                                    {
                                        name = name[..^maskNoneMatch.Groups["Suffix"].Length];
                                        context.AddNameAffix(
                                            NameAffixPosition.Inner,
                                            NameAffixType.Suffix,
                                            SpirvBindings.SpirvMaskNoneEnumMember,
                                            maskNoneMatch.Groups["Suffix"].Value
                                        );

                                        context.AddNameAffix(
                                            NameAffixPosition.Inner,
                                            NameAffixType.Suffix,
                                            SpirvBindings.SpirvNoneEnumMember,
                                            "None"
                                        );
                                    }
                                }

                                SpirvBindings.IdentifyVendorSuffix(context, ref name);

                                if (context.Node is EnumMemberDeclarationSyntax)
                                {
                                    var maskOrShiftMatch = SpirvBindings
                                        .MaskOrShiftEnumMember()
                                        .Match(name);
                                    if (maskOrShiftMatch.Success)
                                    {
                                        name = name[..^maskOrShiftMatch.Groups["Suffix"].Length];
                                        context.AddNameAffix(
                                            NameAffixPosition.Inner,
                                            NameAffixType.Suffix,
                                            SpirvBindings.SpirvMaskOrShiftEnumMember,
                                            maskOrShiftMatch.Groups["Suffix"].Value
                                        );
                                    }
                                }

                                // Sometimes the vendor suffix is after the Mask/Shift
                                // Eg: SpvOpSubgroupAvcSicGetMotionVectorMaskINTEL (rare case)
                                // Eg: SpvCooperativeMatrixOperandsMatrixASignedComponentsKHRMask (usual case)
                                SpirvBindings.IdentifyVendorSuffix(context, ref name);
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
                                [SpirvBindings.SpirvMaskNoneEnumMember] = new() { Remove = true },
                                [SpirvBindings.SpirvMaskOrShiftEnumMember] = new()
                                {
                                    Remove = true,
                                },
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
