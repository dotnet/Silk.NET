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

public unsafe partial interface ISpvTools
{
    public partial interface Static
    {
        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        static abstract void BinaryDestroy(Binary* binary);

        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        static abstract void BinaryDestroy(Ref<Binary> binary);

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        static abstract Result BinaryParse(
            ContextHandle context,
            void* user_data,
            uint* words,
            nuint num_words,
            ParsedHeaderFn parse_header,
            ParsedInstructionFn parse_instruction,
            Diagnostic** diagnostic
        );

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        static abstract Result BinaryParse(
            ContextHandle context,
            Ref user_data,
            Ref<uint> words,
            nuint num_words,
            ParsedHeaderFn parse_header,
            ParsedInstructionFn parse_instruction,
            Ref2D<Diagnostic> diagnostic
        );

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        static abstract Result BinaryToText(
            ContextHandle context,
            uint* binary,
            nuint word_count,
            uint options,
            Text** text,
            Diagnostic** diagnostic
        );

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        static abstract Result BinaryToText(
            ContextHandle context,
            Ref<uint> binary,
            nuint word_count,
            uint options,
            Ref2D<Text> text,
            Ref2D<Diagnostic> diagnostic
        );

        [NativeName("spvContextCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
        static abstract ContextHandle ContextCreate(TargetEnv env);

        [NativeName("spvContextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
        static abstract void ContextDestroy(ContextHandle context);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        static abstract Diagnostic* DiagnosticCreate(Position* position, sbyte* message);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        static abstract Ptr<Diagnostic> DiagnosticCreate(
            Ref<Position> position,
            Ref<sbyte> message
        );

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        static abstract void DiagnosticDestroy(Diagnostic* diagnostic);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        static abstract void DiagnosticDestroy(Ref<Diagnostic> diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        static abstract Result DiagnosticPrint(Diagnostic* diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        static abstract Result DiagnosticPrint(Ref<Diagnostic> diagnostic);

        [NativeName("spvFuzzerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
        static abstract FuzzerOptionsHandle FuzzerOptionsCreate();

        [NativeName("spvFuzzerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
        static abstract void FuzzerOptionsDestroy(FuzzerOptionsHandle options);

        [NativeName("spvFuzzerOptionsEnableAllPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
        static abstract void FuzzerOptionsEnableAllPasses(FuzzerOptionsHandle options);

        [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
        static abstract void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsHandle options);

        [NativeName("spvFuzzerOptionsEnableReplayValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
        static abstract void FuzzerOptionsEnableReplayValidation(FuzzerOptionsHandle options);

        [NativeName("spvFuzzerOptionsSetRandomSeed")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
        static abstract void FuzzerOptionsSetRandomSeed(FuzzerOptionsHandle options, uint seed);

        [NativeName("spvFuzzerOptionsSetReplayRange")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
        static abstract void FuzzerOptionsSetReplayRange(
            FuzzerOptionsHandle options,
            int replay_range
        );

        [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
        static abstract void FuzzerOptionsSetShrinkerStepLimit(
            FuzzerOptionsHandle options,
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
        static abstract MaybeBool<byte> OperandIsConcrete(OperandType type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        static abstract MaybeBool<byte> OperandIsConcreteMask(OperandType type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        static abstract byte OperandIsConcreteMaskRaw(OperandType type);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        static abstract byte OperandIsConcreteRaw(OperandType type);

        [NativeName("spvOptimizerCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
        static abstract OptimizerHandle OptimizerCreate(TargetEnv env);

        [NativeName("spvOptimizerDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
        static abstract void OptimizerDestroy(OptimizerHandle optimizer);

        [NativeName("spvOptimizerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
        static abstract OptimizerOptionsHandle OptimizerOptionsCreate();

        [NativeName("spvOptimizerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
        static abstract void OptimizerOptionsDestroy(OptimizerOptionsHandle options);

        [NativeName("spvOptimizerOptionsSetMaxIdBound")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
        static abstract void OptimizerOptionsSetMaxIdBound(
            OptimizerOptionsHandle options,
            uint val
        );

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        static abstract void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        static abstract void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        static abstract void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        static abstract void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        static abstract void OptimizerOptionsSetRunValidator(
            OptimizerOptionsHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        static abstract void OptimizerOptionsSetRunValidator(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvOptimizerOptionsSetValidatorOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
        static abstract void OptimizerOptionsSetValidatorOptions(
            OptimizerOptionsHandle options,
            ValidatorOptionsHandle val
        );

        [NativeName("spvOptimizerRegisterLegalizationPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
        static abstract void OptimizerRegisterLegalizationPasses(OptimizerHandle optimizer);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        static abstract byte OptimizerRegisterPassesFromFlags(
            OptimizerHandle optimizer,
            sbyte** flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        static abstract MaybeBool<byte> OptimizerRegisterPassesFromFlags(
            OptimizerHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        static abstract byte OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerHandle optimizer,
            sbyte** flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        static abstract MaybeBool<byte> OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        static abstract byte OptimizerRegisterPassFromFlag(OptimizerHandle optimizer, sbyte* flag);

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        static abstract MaybeBool<byte> OptimizerRegisterPassFromFlag(
            OptimizerHandle optimizer,
            Ref<sbyte> flag
        );

        [NativeName("spvOptimizerRegisterPerformancePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
        static abstract void OptimizerRegisterPerformancePasses(OptimizerHandle optimizer);

        [NativeName("spvOptimizerRegisterSizePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
        static abstract void OptimizerRegisterSizePasses(OptimizerHandle optimizer);

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        static abstract Result OptimizerRun(
            OptimizerHandle optimizer,
            uint* binary,
            nuint word_count,
            Binary** optimized_binary,
            OptimizerOptionsHandle options
        );

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        static abstract Result OptimizerRun(
            OptimizerHandle optimizer,
            Ref<uint> binary,
            nuint word_count,
            Ref2D<Binary> optimized_binary,
            OptimizerOptionsHandle options
        );

        [NativeName("spvOptimizerSetMessageConsumer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
        static abstract void OptimizerSetMessageConsumer(
            OptimizerHandle optimizer,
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
        static abstract ReducerOptionsHandle ReducerOptionsCreate();

        [NativeName("spvReducerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
        static abstract void ReducerOptionsDestroy(ReducerOptionsHandle options);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        static abstract void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsHandle options,
            byte fail_on_validation_error
        );

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        static abstract void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsHandle options,
            MaybeBool<byte> fail_on_validation_error
        );

        [NativeName("spvReducerOptionsSetStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
        static abstract void ReducerOptionsSetStepLimit(
            ReducerOptionsHandle options,
            uint step_limit
        );

        [NativeName("spvReducerOptionsSetTargetFunction")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
        static abstract void ReducerOptionsSetTargetFunction(
            ReducerOptionsHandle options,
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
        static abstract void TextDestroy(Text* text);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        static abstract void TextDestroy(Ref<Text> text);

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        static abstract Result TextToBinary(
            ContextHandle context,
            sbyte* text,
            nuint length,
            Binary** binary,
            Diagnostic** diagnostic
        );

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        static abstract Result TextToBinary(
            ContextHandle context,
            Ref<sbyte> text,
            nuint length,
            Ref2D<Binary> binary,
            Ref2D<Diagnostic> diagnostic
        );

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        static abstract Result TextToBinaryWithOptions(
            ContextHandle context,
            sbyte* text,
            nuint length,
            uint options,
            Binary** binary,
            Diagnostic** diagnostic
        );

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        static abstract Result TextToBinaryWithOptions(
            ContextHandle context,
            Ref<sbyte> text,
            nuint length,
            uint options,
            Ref2D<Binary> binary,
            Ref2D<Diagnostic> diagnostic
        );

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        static abstract Result Validate(
            ContextHandle context,
            ConstBinary* binary,
            Diagnostic** diagnostic
        );

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        static abstract Result Validate(
            ContextHandle context,
            Ref<ConstBinary> binary,
            Ref2D<Diagnostic> diagnostic
        );

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        static abstract Result ValidateBinary(
            ContextHandle context,
            uint* words,
            nuint num_words,
            Diagnostic** diagnostic
        );

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        static abstract Result ValidateBinary(
            ContextHandle context,
            Ref<uint> words,
            nuint num_words,
            Ref2D<Diagnostic> diagnostic
        );

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        static abstract Result ValidateWithOptions(
            ContextHandle context,
            ValidatorOptionsHandle options,
            ConstBinary* binary,
            Diagnostic** diagnostic
        );

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        static abstract Result ValidateWithOptions(
            ContextHandle context,
            ValidatorOptionsHandle options,
            Ref<ConstBinary> binary,
            Ref2D<Diagnostic> diagnostic
        );

        [NativeName("spvValidatorOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
        static abstract ValidatorOptionsHandle ValidatorOptionsCreate();

        [NativeName("spvValidatorOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
        static abstract void ValidatorOptionsDestroy(ValidatorOptionsHandle options);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        static abstract void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        static abstract void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        static abstract void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        static abstract void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        static abstract void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        static abstract void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        static abstract void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        static abstract void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetBufferDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBufferDescriptorLayout")]
        static abstract void ValidatorOptionsSetBufferDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        );

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        static abstract void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        static abstract void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetImageDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetImageDescriptorLayout")]
        static abstract void ValidatorOptionsSetImageDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        );

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        static abstract void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        static abstract void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        static abstract void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        static abstract void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        static abstract void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        static abstract void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetSamplerDescriptorLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetSamplerDescriptorLayout"
        )]
        static abstract void ValidatorOptionsSetSamplerDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        );

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        static abstract void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        static abstract void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        static abstract void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        static abstract void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetTensorDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetTensorDescriptorLayout")]
        static abstract void ValidatorOptionsSetTensorDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        );

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        static abstract void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        static abstract void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );

        [NativeName("spvValidatorOptionsSetUniversalLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
        static abstract void ValidatorOptionsSetUniversalLimit(
            ValidatorOptionsHandle options,
            ValidatorLimit limit_type,
            uint limit
        );

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        static abstract void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        static abstract void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        );
    }

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    void BinaryDestroy(Binary* binary);

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    void BinaryDestroy(Ref<Binary> binary);

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    Result BinaryParse(
        ContextHandle context,
        void* user_data,
        uint* words,
        nuint num_words,
        ParsedHeaderFn parse_header,
        ParsedInstructionFn parse_instruction,
        Diagnostic** diagnostic
    );

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    Result BinaryParse(
        ContextHandle context,
        Ref user_data,
        Ref<uint> words,
        nuint num_words,
        ParsedHeaderFn parse_header,
        ParsedInstructionFn parse_instruction,
        Ref2D<Diagnostic> diagnostic
    );

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    Result BinaryToText(
        ContextHandle context,
        uint* binary,
        nuint word_count,
        uint options,
        Text** text,
        Diagnostic** diagnostic
    );

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    Result BinaryToText(
        ContextHandle context,
        Ref<uint> binary,
        nuint word_count,
        uint options,
        Ref2D<Text> text,
        Ref2D<Diagnostic> diagnostic
    );

    [NativeName("spvContextCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
    ContextHandle ContextCreate(TargetEnv env);

    [NativeName("spvContextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
    void ContextDestroy(ContextHandle context);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    Diagnostic* DiagnosticCreate(Position* position, sbyte* message);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    Ptr<Diagnostic> DiagnosticCreate(Ref<Position> position, Ref<sbyte> message);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    void DiagnosticDestroy(Diagnostic* diagnostic);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    void DiagnosticDestroy(Ref<Diagnostic> diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    Result DiagnosticPrint(Diagnostic* diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    Result DiagnosticPrint(Ref<Diagnostic> diagnostic);

    [NativeName("spvFuzzerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
    FuzzerOptionsHandle FuzzerOptionsCreate();

    [NativeName("spvFuzzerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
    void FuzzerOptionsDestroy(FuzzerOptionsHandle options);

    [NativeName("spvFuzzerOptionsEnableAllPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
    void FuzzerOptionsEnableAllPasses(FuzzerOptionsHandle options);

    [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
    void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsHandle options);

    [NativeName("spvFuzzerOptionsEnableReplayValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
    void FuzzerOptionsEnableReplayValidation(FuzzerOptionsHandle options);

    [NativeName("spvFuzzerOptionsSetRandomSeed")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
    void FuzzerOptionsSetRandomSeed(FuzzerOptionsHandle options, uint seed);

    [NativeName("spvFuzzerOptionsSetReplayRange")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
    void FuzzerOptionsSetReplayRange(FuzzerOptionsHandle options, int replay_range);

    [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
    void FuzzerOptionsSetShrinkerStepLimit(FuzzerOptionsHandle options, uint shrinker_step_limit);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    Ptr<sbyte> OpcodeString(uint opcode);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    sbyte* OpcodeStringRaw(uint opcode);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    MaybeBool<byte> OperandIsConcrete(OperandType type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    MaybeBool<byte> OperandIsConcreteMask(OperandType type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    byte OperandIsConcreteMaskRaw(OperandType type);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    byte OperandIsConcreteRaw(OperandType type);

    [NativeName("spvOptimizerCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
    OptimizerHandle OptimizerCreate(TargetEnv env);

    [NativeName("spvOptimizerDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
    void OptimizerDestroy(OptimizerHandle optimizer);

    [NativeName("spvOptimizerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
    OptimizerOptionsHandle OptimizerOptionsCreate();

    [NativeName("spvOptimizerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
    void OptimizerOptionsDestroy(OptimizerOptionsHandle options);

    [NativeName("spvOptimizerOptionsSetMaxIdBound")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
    void OptimizerOptionsSetMaxIdBound(OptimizerOptionsHandle options, uint val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    void OptimizerOptionsSetPreserveBindings(OptimizerOptionsHandle options, byte val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    void OptimizerOptionsSetPreserveBindings(OptimizerOptionsHandle options, MaybeBool<byte> val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    void OptimizerOptionsSetPreserveSpecConstants(OptimizerOptionsHandle options, byte val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    void OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    void OptimizerOptionsSetRunValidator(OptimizerOptionsHandle options, byte val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    void OptimizerOptionsSetRunValidator(OptimizerOptionsHandle options, MaybeBool<byte> val);

    [NativeName("spvOptimizerOptionsSetValidatorOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
    void OptimizerOptionsSetValidatorOptions(
        OptimizerOptionsHandle options,
        ValidatorOptionsHandle val
    );

    [NativeName("spvOptimizerRegisterLegalizationPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
    void OptimizerRegisterLegalizationPasses(OptimizerHandle optimizer);

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    byte OptimizerRegisterPassesFromFlags(
        OptimizerHandle optimizer,
        sbyte** flags,
        nuint flag_count
    );

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    MaybeBool<byte> OptimizerRegisterPassesFromFlags(
        OptimizerHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    );

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    byte OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerHandle optimizer,
        sbyte** flags,
        nuint flag_count
    );

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    MaybeBool<byte> OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    );

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    byte OptimizerRegisterPassFromFlag(OptimizerHandle optimizer, sbyte* flag);

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    MaybeBool<byte> OptimizerRegisterPassFromFlag(OptimizerHandle optimizer, Ref<sbyte> flag);

    [NativeName("spvOptimizerRegisterPerformancePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
    void OptimizerRegisterPerformancePasses(OptimizerHandle optimizer);

    [NativeName("spvOptimizerRegisterSizePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
    void OptimizerRegisterSizePasses(OptimizerHandle optimizer);

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    Result OptimizerRun(
        OptimizerHandle optimizer,
        uint* binary,
        nuint word_count,
        Binary** optimized_binary,
        OptimizerOptionsHandle options
    );

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    Result OptimizerRun(
        OptimizerHandle optimizer,
        Ref<uint> binary,
        nuint word_count,
        Ref2D<Binary> optimized_binary,
        OptimizerOptionsHandle options
    );

    [NativeName("spvOptimizerSetMessageConsumer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
    void OptimizerSetMessageConsumer(OptimizerHandle optimizer, MessageConsumer consumer);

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
    ReducerOptionsHandle ReducerOptionsCreate();

    [NativeName("spvReducerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
    void ReducerOptionsDestroy(ReducerOptionsHandle options);

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    void ReducerOptionsSetFailOnValidationError(
        ReducerOptionsHandle options,
        byte fail_on_validation_error
    );

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    void ReducerOptionsSetFailOnValidationError(
        ReducerOptionsHandle options,
        MaybeBool<byte> fail_on_validation_error
    );

    [NativeName("spvReducerOptionsSetStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
    void ReducerOptionsSetStepLimit(ReducerOptionsHandle options, uint step_limit);

    [NativeName("spvReducerOptionsSetTargetFunction")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
    void ReducerOptionsSetTargetFunction(ReducerOptionsHandle options, uint target_function);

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
    void TextDestroy(Text* text);

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    void TextDestroy(Ref<Text> text);

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    Result TextToBinary(
        ContextHandle context,
        sbyte* text,
        nuint length,
        Binary** binary,
        Diagnostic** diagnostic
    );

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    Result TextToBinary(
        ContextHandle context,
        Ref<sbyte> text,
        nuint length,
        Ref2D<Binary> binary,
        Ref2D<Diagnostic> diagnostic
    );

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    Result TextToBinaryWithOptions(
        ContextHandle context,
        sbyte* text,
        nuint length,
        uint options,
        Binary** binary,
        Diagnostic** diagnostic
    );

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    Result TextToBinaryWithOptions(
        ContextHandle context,
        Ref<sbyte> text,
        nuint length,
        uint options,
        Ref2D<Binary> binary,
        Ref2D<Diagnostic> diagnostic
    );

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    Result Validate(ContextHandle context, ConstBinary* binary, Diagnostic** diagnostic);

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    Result Validate(ContextHandle context, Ref<ConstBinary> binary, Ref2D<Diagnostic> diagnostic);

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    Result ValidateBinary(
        ContextHandle context,
        uint* words,
        nuint num_words,
        Diagnostic** diagnostic
    );

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    Result ValidateBinary(
        ContextHandle context,
        Ref<uint> words,
        nuint num_words,
        Ref2D<Diagnostic> diagnostic
    );

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    Result ValidateWithOptions(
        ContextHandle context,
        ValidatorOptionsHandle options,
        ConstBinary* binary,
        Diagnostic** diagnostic
    );

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    Result ValidateWithOptions(
        ContextHandle context,
        ValidatorOptionsHandle options,
        Ref<ConstBinary> binary,
        Ref2D<Diagnostic> diagnostic
    );

    [NativeName("spvValidatorOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
    ValidatorOptionsHandle ValidatorOptionsCreate();

    [NativeName("spvValidatorOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
    void ValidatorOptionsDestroy(ValidatorOptionsHandle options);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    void ValidatorOptionsSetAllowLocalSizeId(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    void ValidatorOptionsSetAllowLocalSizeId(ValidatorOptionsHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    void ValidatorOptionsSetAllowOffsetTextureOperand(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    void ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    void ValidatorOptionsSetAllowVulkan32BitBitwise(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    void ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    void ValidatorOptionsSetBeforeHlslLegalization(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    void ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetBufferDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBufferDescriptorLayout")]
    void ValidatorOptionsSetBufferDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    );

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    void ValidatorOptionsSetFriendlyNames(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    void ValidatorOptionsSetFriendlyNames(ValidatorOptionsHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetImageDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetImageDescriptorLayout")]
    void ValidatorOptionsSetImageDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    );

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    void ValidatorOptionsSetRelaxBlockLayout(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    void ValidatorOptionsSetRelaxBlockLayout(ValidatorOptionsHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    void ValidatorOptionsSetRelaxLogicalPointer(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    void ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    void ValidatorOptionsSetRelaxStoreStruct(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    void ValidatorOptionsSetRelaxStoreStruct(ValidatorOptionsHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetSamplerDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSamplerDescriptorLayout")]
    void ValidatorOptionsSetSamplerDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    );

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    void ValidatorOptionsSetScalarBlockLayout(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    void ValidatorOptionsSetScalarBlockLayout(ValidatorOptionsHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    void ValidatorOptionsSetSkipBlockLayout(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    void ValidatorOptionsSetSkipBlockLayout(ValidatorOptionsHandle options, MaybeBool<byte> val);

    [NativeName("spvValidatorOptionsSetTensorDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetTensorDescriptorLayout")]
    void ValidatorOptionsSetTensorDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    );

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    void ValidatorOptionsSetUniformBufferStandardLayout(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    void ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    );

    [NativeName("spvValidatorOptionsSetUniversalLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
    void ValidatorOptionsSetUniversalLimit(
        ValidatorOptionsHandle options,
        ValidatorLimit limit_type,
        uint limit
    );

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    void ValidatorOptionsSetWorkgroupScalarBlockLayout(ValidatorOptionsHandle options, byte val);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    void ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    );
}
