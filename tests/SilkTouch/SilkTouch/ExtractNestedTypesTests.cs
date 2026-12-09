// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Silk.NET.SilkTouch.Mods;

namespace Silk.NET.SilkTouch.UnitTests;

public class ExtractNestedTypesTests
{
    static ExtractNestedTypesTests()
    {
        if (!VerifyDiffPlex.Initialized)
        {
            VerifyDiffPlex.Initialize();
        }
    }

    [Test]
    public async Task SuccessfullyExtractsNestedInlineArray()
    {
        var inputDocName = "VkPerformanceCounterDescriptionARM.gen.cs";
        var project = TestUtils
            .CreateTestProject()
            .AddDocument(
                inputDocName,
                """
                namespace Silk.NET.Vulkan;

                public struct VkPerformanceCounterDescriptionARM
                {
                    [NativeTypeName("char[256]")]
                    public _name_e__FixedBuffer name;

                    [InlineArray(256)]
                    public struct _name_e__FixedBuffer
                    {
                        public sbyte e0;
                    }
                }
                """,
                // ExtractNestedTyping requires the file path to be set and that the document is under a subfolder
                filePath: $"Vulkan/{inputDocName}"
            )
            .Project;

        var context = new DummyModContext() { SourceProject = project };
        var documentFactories = new DummyDocumentFactories();

        var extractNestedTyping = new ExtractNestedTypes(documentFactories);

        await extractNestedTyping.ExecuteAsync(context);

        // The nested struct should be extracted and named as VkPerformanceCounterDescriptionARM_name
        await TestUtils.VerifyDocumentsAsync(context.SourceProject.Documents);
    }

    [Test]
    public async Task SuccessfullyExtractsNestedStruct()
    {
        var inputDocName = "Outer.gen.cs";
        var project = TestUtils
            .CreateTestProject()
            .AddDocument(
                inputDocName,
                """
                namespace Silk.NET.Vulkan;

                public struct Outer
                {
                    public Nested Nested;

                    public struct Nested { }
                }
                """,
                // ExtractNestedTyping requires the file path to be set and that the document is under a subfolder
                filePath: $"Outer/{inputDocName}"
            )
            .Project;

        var context = new DummyModContext() { SourceProject = project };
        var documentFactories = new DummyDocumentFactories();

        var extractNestedTyping = new ExtractNestedTypes(documentFactories);

        await extractNestedTyping.ExecuteAsync(context);

        // The nested struct should be extracted and named as Outer_Nested
        await TestUtils.VerifyDocumentsAsync(context.SourceProject.Documents);
    }

    [Test]
    public async Task SuccessfullyExtractsNestedClass()
    {
        var inputDocName = "Outer.gen.cs";
        var project = TestUtils
            .CreateTestProject()
            .AddDocument(
                inputDocName,
                """
                namespace Silk.NET.Vulkan;

                public struct Outer
                {
                    public Nested Nested;

                    public class Nested { }
                }
                """,
                // ExtractNestedTyping requires the file path to be set and that the document is under a subfolder
                filePath: $"Outer/{inputDocName}"
            )
            .Project;

        var context = new DummyModContext() { SourceProject = project };
        var documentFactories = new DummyDocumentFactories();

        var extractNestedTyping = new ExtractNestedTypes(documentFactories);

        await extractNestedTyping.ExecuteAsync(context);

        // The nested class should be extracted and named as Outer_Nested
        await TestUtils.VerifyDocumentsAsync(context.SourceProject.Documents);
    }
}
