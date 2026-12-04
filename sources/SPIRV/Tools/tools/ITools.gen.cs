// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Tools headers and corresponding dependencies of SPIRV Tools.
// Original source is Copyright (c) 2015-2020 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.SPIRV.Tools;

public unsafe partial interface ITools
{
    public partial interface Static
    {
        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        static abstract void BinaryDestroy(BinaryT* binary);

        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        static abstract void BinaryDestroy(Ref<BinaryT> binary);

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        static abstract ResultT BinaryParse(
            ContextTHandle context,
            void* user_data,
            uint* words,
            nuint num_words,
            ParsedHeaderFnT parse_header,
            ParsedInstructionFnT parse_instruction,
            DiagnosticT** diagnostic
        );

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        static abstract ResultT BinaryParse(
            ContextTHandle context,
            Ref user_data,
            Ref<uint> words,
            nuint num_words,
            ParsedHeaderFnT parse_header,
            ParsedInstructionFnT parse_instruction,
            Ref2D<DiagnosticT> diagnostic
        );

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        static abstract ResultT BinaryToText(
            ContextTHandle context,
            uint* binary,
            nuint word_count,
            uint options,
            TextT** text,
            DiagnosticT** diagnostic
        );

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        static abstract ResultT BinaryToText(
            ContextTHandle context,
            Ref<uint> binary,
            nuint word_count,
            uint options,
            Ref2D<TextT> text,
            Ref2D<DiagnosticT> diagnostic
        );

        [NativeName("spvContextCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
        static abstract ContextTHandle ContextCreate(TargetEnv env);

        [NativeName("spvContextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
        static abstract void ContextDestroy(ContextTHandle context);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        static abstract DiagnosticT* DiagnosticCreate(PositionT* position, sbyte* message);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        static abstract Ptr<DiagnosticT> DiagnosticCreate(
            Ref<PositionT> position,
            Ref<sbyte> message
        );

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        static abstract void DiagnosticDestroy(DiagnosticT* diagnostic);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        static abstract void DiagnosticDestroy(Ref<DiagnosticT> diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        static abstract ResultT DiagnosticPrint(DiagnosticT* diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        static abstract ResultT DiagnosticPrint(Ref<DiagnosticT> diagnostic);

        [NativeName("spvFuzzerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
        static abstract FuzzerOptionsTHandle FuzzerOptionsCreate();

        [NativeName("spvFuzzerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
        static abstract void FuzzerOptionsDestroy(FuzzerOptionsTHandle options);

        [NativeName("spvFuzzerOptionsEnableAllPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
        static abstract void FuzzerOptionsEnableAllPasses(FuzzerOptionsTHandle options);

        [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
        static abstract void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsTHandle options);

        [NativeName("spvFuzzerOptionsEnableReplayValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
        static abstract void FuzzerOptionsEnableReplayValidation(FuzzerOptionsTHandle options);

        [NativeName("spvFuzzerOptionsSetRandomSeed")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
        static abstract void FuzzerOptionsSetRandomSeed(FuzzerOptionsTHandle options, uint seed);

        [NativeName("spvFuzzerOptionsSetReplayRange")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
        static abstract void FuzzerOptionsSetReplayRange(
            FuzzerOptionsTHandle options,
            int replay_range
        );

        [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
        static abstract void FuzzerOptionsSetShrinkerStepLimit(
            FuzzerOptionsTHandle options,
            uint shrinker_step_limit
        );

        [NativeName("spvOpcodeString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
        static abstract Ptr<sbyte> OpcodeString(uint opcode);

        [NativeName("spvOpcodeString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
        static abstract sbyte* OpcodeStringRaw(uint opcode);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        static abstract MaybeBool<byte> OperandIsConcrete(OperandTypeT type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        static abstract MaybeBool<byte> OperandIsConcreteMask(OperandTypeT type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        static abstract byte OperandIsConcreteMaskRaw(OperandTypeT type);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        static abstract byte OperandIsConcreteRaw(OperandTypeT type);

        [NativeName("spvOptimizerCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
        static abstract OptimizerTHandle OptimizerCreate(TargetEnv env);

        [NativeName("spvOptimizerDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
        static abstract void OptimizerDestroy(OptimizerTHandle optimizer);

        [NativeName("spvOptimizerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
        static abstract OptimizerOptionsTHandle OptimizerOptionsCreate();

        [NativeName("spvOptimizerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
        static abstract void OptimizerOptionsDestroy(OptimizerOptionsTHandle options);

        [NativeName("spvOptimizerOptionsSetMaxIdBound")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
        static abstract void OptimizerOptionsSetMaxIdBound(
            OptimizerOptionsTHandle options,
            uint val
        );

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        static abstract void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsTHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        static abstract void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        static abstract void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsTHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        static abstract void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        static abstract void OptimizerOptionsSetRunValidator(
            OptimizerOptionsTHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        static abstract void OptimizerOptionsSetRunValidator(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvOptimizerOptionsSetValidatorOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
        static abstract void OptimizerOptionsSetValidatorOptions(
            OptimizerOptionsTHandle options,
            ValidatorOptionsTHandle val
        );

        [NativeName("spvOptimizerRegisterLegalizationPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
        static abstract void OptimizerRegisterLegalizationPasses(OptimizerTHandle optimizer);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        static abstract byte OptimizerRegisterPassesFromFlags(
            OptimizerTHandle optimizer,
            sbyte** flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        static abstract MaybeBool<byte> OptimizerRegisterPassesFromFlags(
            OptimizerTHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        static abstract byte OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerTHandle optimizer,
            sbyte** flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        static abstract MaybeBool<byte> OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerTHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        static abstract byte OptimizerRegisterPassFromFlag(OptimizerTHandle optimizer, sbyte* flag);

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        static abstract MaybeBool<byte> OptimizerRegisterPassFromFlag(
            OptimizerTHandle optimizer,
            Ref<sbyte> flag
        );

        [NativeName("spvOptimizerRegisterPerformancePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
        static abstract void OptimizerRegisterPerformancePasses(OptimizerTHandle optimizer);

        [NativeName("spvOptimizerRegisterSizePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
        static abstract void OptimizerRegisterSizePasses(OptimizerTHandle optimizer);

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        static abstract ResultT OptimizerRun(
            OptimizerTHandle optimizer,
            uint* binary,
            nuint word_count,
            BinaryT** optimized_binary,
            OptimizerOptionsTHandle options
        );

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        static abstract ResultT OptimizerRun(
            OptimizerTHandle optimizer,
            Ref<uint> binary,
            nuint word_count,
            Ref2D<BinaryT> optimized_binary,
            OptimizerOptionsTHandle options
        );

        [NativeName("spvOptimizerSetMessageConsumer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
        static abstract void OptimizerSetMessageConsumer(
            OptimizerTHandle optimizer,
            MessageConsumer consumer
        );

        [NativeName("spvParseTargetEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
        static abstract byte ParseTargetEnv(sbyte* s, TargetEnv* env);

        [NativeName("spvParseTargetEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
        static abstract MaybeBool<byte> ParseTargetEnv(Ref<sbyte> s, Ref<TargetEnv> env);

        [NativeName("spvParseVulkanEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
        static abstract byte ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, TargetEnv* env);

        [NativeName("spvParseVulkanEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
        static abstract MaybeBool<byte> ParseVulkanEnv(
            uint vulkan_ver,
            uint spirv_ver,
            Ref<TargetEnv> env
        );

        [NativeName("spvReducerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsCreate")]
        static abstract ReducerOptionsTHandle ReducerOptionsCreate();

        [NativeName("spvReducerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
        static abstract void ReducerOptionsDestroy(ReducerOptionsTHandle options);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        static abstract void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsTHandle options,
            byte fail_on_validation_error
        );

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        static abstract void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsTHandle options,
            MaybeBool<byte> fail_on_validation_error
        );

        [NativeName("spvReducerOptionsSetStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
        static abstract void ReducerOptionsSetStepLimit(
            ReducerOptionsTHandle options,
            uint step_limit
        );

        [NativeName("spvReducerOptionsSetTargetFunction")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
        static abstract void ReducerOptionsSetTargetFunction(
            ReducerOptionsTHandle options,
            uint target_function
        );

        [NativeName("spvSoftwareVersionDetailsString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
        static abstract Ptr<sbyte> SoftwareVersionDetailsString();

        [NativeName("spvSoftwareVersionDetailsString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
        static abstract sbyte* SoftwareVersionDetailsStringRaw();

        [NativeName("spvSoftwareVersionString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
        static abstract Ptr<sbyte> SoftwareVersionString();

        [NativeName("spvSoftwareVersionString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
        static abstract sbyte* SoftwareVersionStringRaw();

        [NativeName("spvTargetEnvDescription")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
        static abstract Ptr<sbyte> TargetEnvDescription(TargetEnv env);

        [NativeName("spvTargetEnvDescription")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
        static abstract sbyte* TargetEnvDescriptionRaw(TargetEnv env);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        static abstract void TextDestroy(TextT* text);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        static abstract void TextDestroy(Ref<TextT> text);

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        static abstract ResultT TextToBinary(
            ContextTHandle context,
            sbyte* text,
            nuint length,
            BinaryT** binary,
            DiagnosticT** diagnostic
        );

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        static abstract ResultT TextToBinary(
            ContextTHandle context,
            Ref<sbyte> text,
            nuint length,
            Ref2D<BinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        );

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        static abstract ResultT TextToBinaryWithOptions(
            ContextTHandle context,
            sbyte* text,
            nuint length,
            uint options,
            BinaryT** binary,
            DiagnosticT** diagnostic
        );

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        static abstract ResultT TextToBinaryWithOptions(
            ContextTHandle context,
            Ref<sbyte> text,
            nuint length,
            uint options,
            Ref2D<BinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        );

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        static abstract ResultT Validate(
            ContextTHandle context,
            ConstBinaryT* binary,
            DiagnosticT** diagnostic
        );

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        static abstract ResultT Validate(
            ContextTHandle context,
            Ref<ConstBinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        );

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        static abstract ResultT ValidateBinary(
            ContextTHandle context,
            uint* words,
            nuint num_words,
            DiagnosticT** diagnostic
        );

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        static abstract ResultT ValidateBinary(
            ContextTHandle context,
            Ref<uint> words,
            nuint num_words,
            Ref2D<DiagnosticT> diagnostic
        );

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        static abstract ResultT ValidateWithOptions(
            ContextTHandle context,
            ValidatorOptionsTHandle options,
            ConstBinaryT* binary,
            DiagnosticT** diagnostic
        );

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        static abstract ResultT ValidateWithOptions(
            ContextTHandle context,
            ValidatorOptionsTHandle options,
            Ref<ConstBinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        );

        [NativeName("spvValidatorOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
        static abstract ValidatorOptionsTHandle ValidatorOptionsCreate();

        [NativeName("spvValidatorOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
        static abstract void ValidatorOptionsDestroy(ValidatorOptionsTHandle options);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        static abstract void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        static abstract void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        static abstract void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        static abstract void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        static abstract void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        static abstract void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        static abstract void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        static abstract void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        static abstract void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        static abstract void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        static abstract void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        static abstract void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        static abstract void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        static abstract void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        static abstract void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        static abstract void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        static abstract void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        static abstract void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        static abstract void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        static abstract void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        static abstract void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        static abstract void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetUniversalLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
        static abstract void ValidatorOptionsSetUniversalLimit(
            ValidatorOptionsTHandle options,
            ValidatorLimit limit_type,
            uint limit
        );

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        static abstract void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        static abstract void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        );
    }

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    void BinaryDestroy(BinaryT* binary);

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    void BinaryDestroy(Ref<BinaryT> binary);

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    ResultT BinaryParse(
        ContextTHandle context,
        void* user_data,
        uint* words,
        nuint num_words,
        ParsedHeaderFnT parse_header,
        ParsedInstructionFnT parse_instruction,
        DiagnosticT** diagnostic
    );

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    ResultT BinaryParse(
        ContextTHandle context,
        Ref user_data,
        Ref<uint> words,
        nuint num_words,
        ParsedHeaderFnT parse_header,
        ParsedInstructionFnT parse_instruction,
        Ref2D<DiagnosticT> diagnostic
    );

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    ResultT BinaryToText(
        ContextTHandle context,
        uint* binary,
        nuint word_count,
        uint options,
        TextT** text,
        DiagnosticT** diagnostic
    );

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    ResultT BinaryToText(
        ContextTHandle context,
        Ref<uint> binary,
        nuint word_count,
        uint options,
        Ref2D<TextT> text,
        Ref2D<DiagnosticT> diagnostic
    );

    [NativeName("spvContextCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
    ContextTHandle ContextCreate(TargetEnv env);

    [NativeName("spvContextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
    void ContextDestroy(ContextTHandle context);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    DiagnosticT* DiagnosticCreate(PositionT* position, sbyte* message);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    Ptr<DiagnosticT> DiagnosticCreate(Ref<PositionT> position, Ref<sbyte> message);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    void DiagnosticDestroy(DiagnosticT* diagnostic);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    void DiagnosticDestroy(Ref<DiagnosticT> diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    ResultT DiagnosticPrint(DiagnosticT* diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    ResultT DiagnosticPrint(Ref<DiagnosticT> diagnostic);

    [NativeName("spvFuzzerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
    FuzzerOptionsTHandle FuzzerOptionsCreate();

    [NativeName("spvFuzzerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
    void FuzzerOptionsDestroy(FuzzerOptionsTHandle options);

    [NativeName("spvFuzzerOptionsEnableAllPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
    void FuzzerOptionsEnableAllPasses(FuzzerOptionsTHandle options);

    [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
    void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsTHandle options);

    [NativeName("spvFuzzerOptionsEnableReplayValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
    void FuzzerOptionsEnableReplayValidation(FuzzerOptionsTHandle options);

    [NativeName("spvFuzzerOptionsSetRandomSeed")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
    void FuzzerOptionsSetRandomSeed(FuzzerOptionsTHandle options, uint seed);

    [NativeName("spvFuzzerOptionsSetReplayRange")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
    void FuzzerOptionsSetReplayRange(FuzzerOptionsTHandle options, int replay_range);

    [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
    void FuzzerOptionsSetShrinkerStepLimit(FuzzerOptionsTHandle options, uint shrinker_step_limit);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    Ptr<sbyte> OpcodeString(uint opcode);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    sbyte* OpcodeStringRaw(uint opcode);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    MaybeBool<byte> OperandIsConcrete(OperandTypeT type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    MaybeBool<byte> OperandIsConcreteMask(OperandTypeT type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    byte OperandIsConcreteMaskRaw(OperandTypeT type);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    byte OperandIsConcreteRaw(OperandTypeT type);

    [NativeName("spvOptimizerCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
    OptimizerTHandle OptimizerCreate(TargetEnv env);

    [NativeName("spvOptimizerDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
    void OptimizerDestroy(OptimizerTHandle optimizer);

    [NativeName("spvOptimizerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
    OptimizerOptionsTHandle OptimizerOptionsCreate();

    [NativeName("spvOptimizerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
    void OptimizerOptionsDestroy(OptimizerOptionsTHandle options);

    [NativeName("spvOptimizerOptionsSetMaxIdBound")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
    void OptimizerOptionsSetMaxIdBound(OptimizerOptionsTHandle options, uint val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    void OptimizerOptionsSetPreserveBindings(OptimizerOptionsTHandle options, byte val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    void OptimizerOptionsSetPreserveBindings(OptimizerOptionsTHandle options, MaybeBool<byte> val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    void OptimizerOptionsSetPreserveSpecConstants(OptimizerOptionsTHandle options, byte val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    void OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsTHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    void OptimizerOptionsSetRunValidator(OptimizerOptionsTHandle options, byte val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    void OptimizerOptionsSetRunValidator(OptimizerOptionsTHandle options, MaybeBool<byte> val);

    [NativeName("spvOptimizerOptionsSetValidatorOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
    void OptimizerOptionsSetValidatorOptions(
        OptimizerOptionsTHandle options,
        ValidatorOptionsTHandle val
    );

    [NativeName("spvOptimizerRegisterLegalizationPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
    void OptimizerRegisterLegalizationPasses(OptimizerTHandle optimizer);

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    byte OptimizerRegisterPassesFromFlags(
        OptimizerTHandle optimizer,
        sbyte** flags,
        nuint flag_count
    );

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    MaybeBool<byte> OptimizerRegisterPassesFromFlags(
        OptimizerTHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    );

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    byte OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerTHandle optimizer,
        sbyte** flags,
        nuint flag_count
    );

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    MaybeBool<byte> OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerTHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    );

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    byte OptimizerRegisterPassFromFlag(OptimizerTHandle optimizer, sbyte* flag);

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    MaybeBool<byte> OptimizerRegisterPassFromFlag(OptimizerTHandle optimizer, Ref<sbyte> flag);

    [NativeName("spvOptimizerRegisterPerformancePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
    void OptimizerRegisterPerformancePasses(OptimizerTHandle optimizer);

    [NativeName("spvOptimizerRegisterSizePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
    void OptimizerRegisterSizePasses(OptimizerTHandle optimizer);

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    ResultT OptimizerRun(
        OptimizerTHandle optimizer,
        uint* binary,
        nuint word_count,
        BinaryT** optimized_binary,
        OptimizerOptionsTHandle options
    );

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    ResultT OptimizerRun(
        OptimizerTHandle optimizer,
        Ref<uint> binary,
        nuint word_count,
        Ref2D<BinaryT> optimized_binary,
        OptimizerOptionsTHandle options
    );

    [NativeName("spvOptimizerSetMessageConsumer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
    void OptimizerSetMessageConsumer(OptimizerTHandle optimizer, MessageConsumer consumer);

    [NativeName("spvParseTargetEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
    byte ParseTargetEnv(sbyte* s, TargetEnv* env);

    [NativeName("spvParseTargetEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
    MaybeBool<byte> ParseTargetEnv(Ref<sbyte> s, Ref<TargetEnv> env);

    [NativeName("spvParseVulkanEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
    byte ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, TargetEnv* env);

    [NativeName("spvParseVulkanEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
    MaybeBool<byte> ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, Ref<TargetEnv> env);

    [NativeName("spvReducerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsCreate")]
    ReducerOptionsTHandle ReducerOptionsCreate();

    [NativeName("spvReducerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
    void ReducerOptionsDestroy(ReducerOptionsTHandle options);

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    void ReducerOptionsSetFailOnValidationError(
        ReducerOptionsTHandle options,
        byte fail_on_validation_error
    );

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    void ReducerOptionsSetFailOnValidationError(
        ReducerOptionsTHandle options,
        MaybeBool<byte> fail_on_validation_error
    );

    [NativeName("spvReducerOptionsSetStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
    void ReducerOptionsSetStepLimit(ReducerOptionsTHandle options, uint step_limit);

    [NativeName("spvReducerOptionsSetTargetFunction")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
    void ReducerOptionsSetTargetFunction(ReducerOptionsTHandle options, uint target_function);

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    Ptr<sbyte> SoftwareVersionDetailsString();

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    sbyte* SoftwareVersionDetailsStringRaw();

    [NativeName("spvSoftwareVersionString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
    Ptr<sbyte> SoftwareVersionString();

    [NativeName("spvSoftwareVersionString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
    sbyte* SoftwareVersionStringRaw();

    [NativeName("spvTargetEnvDescription")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
    Ptr<sbyte> TargetEnvDescription(TargetEnv env);

    [NativeName("spvTargetEnvDescription")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
    sbyte* TargetEnvDescriptionRaw(TargetEnv env);

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    void TextDestroy(TextT* text);

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    void TextDestroy(Ref<TextT> text);

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    ResultT TextToBinary(
        ContextTHandle context,
        sbyte* text,
        nuint length,
        BinaryT** binary,
        DiagnosticT** diagnostic
    );

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    ResultT TextToBinary(
        ContextTHandle context,
        Ref<sbyte> text,
        nuint length,
        Ref2D<BinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    );

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    ResultT TextToBinaryWithOptions(
        ContextTHandle context,
        sbyte* text,
        nuint length,
        uint options,
        BinaryT** binary,
        DiagnosticT** diagnostic
    );

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    ResultT TextToBinaryWithOptions(
        ContextTHandle context,
        Ref<sbyte> text,
        nuint length,
        uint options,
        Ref2D<BinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    );

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    ResultT Validate(ContextTHandle context, ConstBinaryT* binary, DiagnosticT** diagnostic);

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    ResultT Validate(
        ContextTHandle context,
        Ref<ConstBinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    );

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    ResultT ValidateBinary(
        ContextTHandle context,
        uint* words,
        nuint num_words,
        DiagnosticT** diagnostic
    );

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    ResultT ValidateBinary(
        ContextTHandle context,
        Ref<uint> words,
        nuint num_words,
        Ref2D<DiagnosticT> diagnostic
    );

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    ResultT ValidateWithOptions(
        ContextTHandle context,
        ValidatorOptionsTHandle options,
        ConstBinaryT* binary,
        DiagnosticT** diagnostic
    );

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    ResultT ValidateWithOptions(
        ContextTHandle context,
        ValidatorOptionsTHandle options,
        Ref<ConstBinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    );

    [NativeName("spvValidatorOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
    ValidatorOptionsTHandle ValidatorOptionsCreate();

    [NativeName("spvValidatorOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
    void ValidatorOptionsDestroy(ValidatorOptionsTHandle options);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    void ValidatorOptionsSetAllowLocalSizeId(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    void ValidatorOptionsSetAllowLocalSizeId(ValidatorOptionsTHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    void ValidatorOptionsSetAllowOffsetTextureOperand(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    void ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    void ValidatorOptionsSetAllowVulkan32BitBitwise(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    void ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    void ValidatorOptionsSetBeforeHlslLegalization(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    void ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    void ValidatorOptionsSetFriendlyNames(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    void ValidatorOptionsSetFriendlyNames(ValidatorOptionsTHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    void ValidatorOptionsSetRelaxBlockLayout(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    void ValidatorOptionsSetRelaxBlockLayout(ValidatorOptionsTHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    void ValidatorOptionsSetRelaxLogicalPointer(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    void ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    void ValidatorOptionsSetRelaxStoreStruct(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    void ValidatorOptionsSetRelaxStoreStruct(ValidatorOptionsTHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    void ValidatorOptionsSetScalarBlockLayout(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    void ValidatorOptionsSetScalarBlockLayout(ValidatorOptionsTHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    void ValidatorOptionsSetSkipBlockLayout(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    void ValidatorOptionsSetSkipBlockLayout(ValidatorOptionsTHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    void ValidatorOptionsSetUniformBufferStandardLayout(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    void ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetUniversalLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
    void ValidatorOptionsSetUniversalLimit(
        ValidatorOptionsTHandle options,
        ValidatorLimit limit_type,
        uint limit
    );

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    void ValidatorOptionsSetWorkgroupScalarBlockLayout(ValidatorOptionsTHandle options, byte val);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    void ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    );
}
