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

public unsafe partial class SpvTools : ISpvTools, ISpvTools.Static
{
    public partial class DllImport : ISpvTools.Static
    {
        [NativeName("spvBinaryDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvBinaryDestroy")]
        public static extern void BinaryDestroy(Binary* binary);

        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BinaryDestroy(Ref<Binary> binary)
        {
            fixed (Binary* __dsl_binary = binary)
            {
                BinaryDestroy(__dsl_binary);
            }
        }

        [NativeName("spvBinaryParse")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvBinaryParse")]
        public static extern Result BinaryParse(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result BinaryParse(
            ContextHandle context,
            Ref user_data,
            Ref<uint> words,
            nuint num_words,
            ParsedHeaderFn parse_header,
            ParsedInstructionFn parse_instruction,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (uint* __dsl_words = words)
            fixed (void* __dsl_user_data = user_data)
            {
                return (Result)BinaryParse(
                    context,
                    __dsl_user_data,
                    __dsl_words,
                    num_words,
                    parse_header,
                    parse_instruction,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvBinaryToText")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvBinaryToText")]
        public static extern Result BinaryToText(
            ContextHandle context,
            uint* binary,
            nuint word_count,
            uint options,
            Text** text,
            Diagnostic** diagnostic
        );

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result BinaryToText(
            ContextHandle context,
            Ref<uint> binary,
            nuint word_count,
            uint options,
            Ref2D<Text> text,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (Text** __dsl_text = text)
            fixed (uint* __dsl_binary = binary)
            {
                return (Result)BinaryToText(
                    context,
                    __dsl_binary,
                    word_count,
                    options,
                    __dsl_text,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvContextCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvContextCreate")]
        public static extern ContextHandle ContextCreate(TargetEnv env);

        [NativeName("spvContextDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvContextDestroy")]
        public static extern void ContextDestroy(ContextHandle context);

        [NativeName("spvDiagnosticCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvDiagnosticCreate")]
        public static extern Diagnostic* DiagnosticCreate(Position* position, sbyte* message);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Diagnostic> DiagnosticCreate(Ref<Position> position, Ref<sbyte> message)
        {
            fixed (sbyte* __dsl_message = message)
            fixed (Position* __dsl_position = position)
            {
                return (Diagnostic*)DiagnosticCreate(__dsl_position, __dsl_message);
            }
        }

        [NativeName("spvDiagnosticDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvDiagnosticDestroy")]
        public static extern void DiagnosticDestroy(Diagnostic* diagnostic);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DiagnosticDestroy(Ref<Diagnostic> diagnostic)
        {
            fixed (Diagnostic* __dsl_diagnostic = diagnostic)
            {
                DiagnosticDestroy(__dsl_diagnostic);
            }
        }

        [NativeName("spvDiagnosticPrint")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvDiagnosticPrint")]
        public static extern Result DiagnosticPrint(Diagnostic* diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result DiagnosticPrint(Ref<Diagnostic> diagnostic)
        {
            fixed (Diagnostic* __dsl_diagnostic = diagnostic)
            {
                return (Result)DiagnosticPrint(__dsl_diagnostic);
            }
        }

        [NativeName("spvFuzzerOptionsCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvFuzzerOptionsCreate")]
        public static extern FuzzerOptionsHandle FuzzerOptionsCreate();

        [NativeName("spvFuzzerOptionsDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvFuzzerOptionsDestroy")]
        public static extern void FuzzerOptionsDestroy(FuzzerOptionsHandle options);

        [NativeName("spvFuzzerOptionsEnableAllPasses")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsEnableAllPasses"
        )]
        public static extern void FuzzerOptionsEnableAllPasses(FuzzerOptionsHandle options);

        [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation"
        )]
        public static extern void FuzzerOptionsEnableFuzzerPassValidation(
            FuzzerOptionsHandle options
        );

        [NativeName("spvFuzzerOptionsEnableReplayValidation")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsEnableReplayValidation"
        )]
        public static extern void FuzzerOptionsEnableReplayValidation(FuzzerOptionsHandle options);

        [NativeName("spvFuzzerOptionsSetRandomSeed")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsSetRandomSeed"
        )]
        public static extern void FuzzerOptionsSetRandomSeed(
            FuzzerOptionsHandle options,
            uint seed
        );

        [NativeName("spvFuzzerOptionsSetReplayRange")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsSetReplayRange"
        )]
        public static extern void FuzzerOptionsSetReplayRange(
            FuzzerOptionsHandle options,
            int replay_range
        );

        [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit"
        )]
        public static extern void FuzzerOptionsSetShrinkerStepLimit(
            FuzzerOptionsHandle options,
            uint shrinker_step_limit
        );

        [NativeName("spvOpcodeString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> OpcodeString(uint opcode) => (sbyte*)OpcodeStringRaw(opcode);

        [NativeName("spvOpcodeString")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOpcodeString")]
        public static extern sbyte* OpcodeStringRaw(uint opcode);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        public static MaybeBool<byte> OperandIsConcrete(OperandType type) =>
            (MaybeBool<byte>)(byte)OperandIsConcreteRaw(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        public static MaybeBool<byte> OperandIsConcreteMask(OperandType type) =>
            (MaybeBool<byte>)(byte)OperandIsConcreteMaskRaw(type);

        [NativeName("spvOperandIsConcreteMask")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOperandIsConcreteMask")]
        public static extern byte OperandIsConcreteMaskRaw(OperandType type);

        [NativeName("spvOperandIsConcrete")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOperandIsConcrete")]
        public static extern byte OperandIsConcreteRaw(OperandType type);

        [NativeName("spvOptimizerCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerCreate")]
        public static extern OptimizerHandle OptimizerCreate(TargetEnv env);

        [NativeName("spvOptimizerDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerDestroy")]
        public static extern void OptimizerDestroy(OptimizerHandle optimizer);

        [NativeName("spvOptimizerOptionsCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerOptionsCreate")]
        public static extern OptimizerOptionsHandle OptimizerOptionsCreate();

        [NativeName("spvOptimizerOptionsDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerOptionsDestroy")]
        public static extern void OptimizerOptionsDestroy(OptimizerOptionsHandle options);

        [NativeName("spvOptimizerOptionsSetMaxIdBound")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetMaxIdBound"
        )]
        public static extern void OptimizerOptionsSetMaxIdBound(
            OptimizerOptionsHandle options,
            uint val
        );

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetPreserveBindings"
        )]
        public static extern void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        public static void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => OptimizerOptionsSetPreserveBindings(options, (byte)val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants"
        )]
        public static extern void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        public static void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => OptimizerOptionsSetPreserveSpecConstants(options, (byte)val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetRunValidator"
        )]
        public static extern void OptimizerOptionsSetRunValidator(
            OptimizerOptionsHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        public static void OptimizerOptionsSetRunValidator(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => OptimizerOptionsSetRunValidator(options, (byte)val);

        [NativeName("spvOptimizerOptionsSetValidatorOptions")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetValidatorOptions"
        )]
        public static extern void OptimizerOptionsSetValidatorOptions(
            OptimizerOptionsHandle options,
            ValidatorOptionsHandle val
        );

        [NativeName("spvOptimizerRegisterLegalizationPasses")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterLegalizationPasses"
        )]
        public static extern void OptimizerRegisterLegalizationPasses(OptimizerHandle optimizer);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterPassesFromFlags"
        )]
        public static extern byte OptimizerRegisterPassesFromFlags(
            OptimizerHandle optimizer,
            sbyte** flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassesFromFlags(
            OptimizerHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        )
        {
            fixed (sbyte** __dsl_flags = flags)
            {
                return (MaybeBool<byte>)
                    (byte)OptimizerRegisterPassesFromFlags(optimizer, __dsl_flags, flag_count);
            }
        }

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        public static extern byte OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerHandle optimizer,
            sbyte** flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        )
        {
            fixed (sbyte** __dsl_flags = flags)
            {
                return (MaybeBool<byte>)
                    (byte)OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
                        optimizer,
                        __dsl_flags,
                        flag_count
                    );
            }
        }

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterPassFromFlag"
        )]
        public static extern byte OptimizerRegisterPassFromFlag(
            OptimizerHandle optimizer,
            sbyte* flag
        );

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassFromFlag(
            OptimizerHandle optimizer,
            Ref<sbyte> flag
        )
        {
            fixed (sbyte* __dsl_flag = flag)
            {
                return (MaybeBool<byte>)(byte)OptimizerRegisterPassFromFlag(optimizer, __dsl_flag);
            }
        }

        [NativeName("spvOptimizerRegisterPerformancePasses")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterPerformancePasses"
        )]
        public static extern void OptimizerRegisterPerformancePasses(OptimizerHandle optimizer);

        [NativeName("spvOptimizerRegisterSizePasses")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterSizePasses"
        )]
        public static extern void OptimizerRegisterSizePasses(OptimizerHandle optimizer);

        [NativeName("spvOptimizerRun")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerRun")]
        public static extern Result OptimizerRun(
            OptimizerHandle optimizer,
            uint* binary,
            nuint word_count,
            Binary** optimized_binary,
            OptimizerOptionsHandle options
        );

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result OptimizerRun(
            OptimizerHandle optimizer,
            Ref<uint> binary,
            nuint word_count,
            Ref2D<Binary> optimized_binary,
            OptimizerOptionsHandle options
        )
        {
            fixed (Binary** __dsl_optimized_binary = optimized_binary)
            fixed (uint* __dsl_binary = binary)
            {
                return (Result)OptimizerRun(
                    optimizer,
                    __dsl_binary,
                    word_count,
                    __dsl_optimized_binary,
                    options
                );
            }
        }

        [NativeName("spvOptimizerSetMessageConsumer")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerSetMessageConsumer"
        )]
        public static extern void OptimizerSetMessageConsumer(
            OptimizerHandle optimizer,
            MessageConsumer consumer
        );

        [NativeName("spvParseTargetEnv")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvParseTargetEnv")]
        public static extern byte ParseTargetEnv(sbyte* s, TargetEnv* env);

        [NativeName("spvParseTargetEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> ParseTargetEnv(Ref<sbyte> s, Ref<TargetEnv> env)
        {
            fixed (TargetEnv* __dsl_env = env)
            fixed (sbyte* __dsl_s = s)
            {
                return (MaybeBool<byte>)(byte)ParseTargetEnv(__dsl_s, __dsl_env);
            }
        }

        [NativeName("spvParseVulkanEnv")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvParseVulkanEnv")]
        public static extern byte ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, TargetEnv* env);

        [NativeName("spvParseVulkanEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> ParseVulkanEnv(
            uint vulkan_ver,
            uint spirv_ver,
            Ref<TargetEnv> env
        )
        {
            fixed (TargetEnv* __dsl_env = env)
            {
                return (MaybeBool<byte>)(byte)ParseVulkanEnv(vulkan_ver, spirv_ver, __dsl_env);
            }
        }

        [NativeName("spvReducerOptionsCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvReducerOptionsCreate")]
        public static extern ReducerOptionsHandle ReducerOptionsCreate();

        [NativeName("spvReducerOptionsDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvReducerOptionsDestroy")]
        public static extern void ReducerOptionsDestroy(ReducerOptionsHandle options);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvReducerOptionsSetFailOnValidationError"
        )]
        public static extern void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsHandle options,
            byte fail_on_validation_error
        );

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        public static void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsHandle options,
            MaybeBool<byte> fail_on_validation_error
        ) => ReducerOptionsSetFailOnValidationError(options, (byte)fail_on_validation_error);

        [NativeName("spvReducerOptionsSetStepLimit")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvReducerOptionsSetStepLimit"
        )]
        public static extern void ReducerOptionsSetStepLimit(
            ReducerOptionsHandle options,
            uint step_limit
        );

        [NativeName("spvReducerOptionsSetTargetFunction")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvReducerOptionsSetTargetFunction"
        )]
        public static extern void ReducerOptionsSetTargetFunction(
            ReducerOptionsHandle options,
            uint target_function
        );

        [NativeName("spvSoftwareVersionDetailsString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> SoftwareVersionDetailsString() =>
            (sbyte*)SoftwareVersionDetailsStringRaw();

        [NativeName("spvSoftwareVersionDetailsString")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvSoftwareVersionDetailsString"
        )]
        public static extern sbyte* SoftwareVersionDetailsStringRaw();

        [NativeName("spvSoftwareVersionString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> SoftwareVersionString() => (sbyte*)SoftwareVersionStringRaw();

        [NativeName("spvSoftwareVersionString")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvSoftwareVersionString")]
        public static extern sbyte* SoftwareVersionStringRaw();

        [NativeName("spvTargetEnvDescription")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> TargetEnvDescription(TargetEnv env) =>
            (sbyte*)TargetEnvDescriptionRaw(env);

        [NativeName("spvTargetEnvDescription")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvTargetEnvDescription")]
        public static extern sbyte* TargetEnvDescriptionRaw(TargetEnv env);

        [NativeName("spvTextDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvTextDestroy")]
        public static extern void TextDestroy(Text* text);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TextDestroy(Ref<Text> text)
        {
            fixed (Text* __dsl_text = text)
            {
                TextDestroy(__dsl_text);
            }
        }

        [NativeName("spvTextToBinary")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvTextToBinary")]
        public static extern Result TextToBinary(
            ContextHandle context,
            sbyte* text,
            nuint length,
            Binary** binary,
            Diagnostic** diagnostic
        );

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result TextToBinary(
            ContextHandle context,
            Ref<sbyte> text,
            nuint length,
            Ref2D<Binary> binary,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (Binary** __dsl_binary = binary)
            fixed (sbyte* __dsl_text = text)
            {
                return (Result)TextToBinary(
                    context,
                    __dsl_text,
                    length,
                    __dsl_binary,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvTextToBinaryWithOptions")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvTextToBinaryWithOptions")]
        public static extern Result TextToBinaryWithOptions(
            ContextHandle context,
            sbyte* text,
            nuint length,
            uint options,
            Binary** binary,
            Diagnostic** diagnostic
        );

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result TextToBinaryWithOptions(
            ContextHandle context,
            Ref<sbyte> text,
            nuint length,
            uint options,
            Ref2D<Binary> binary,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (Binary** __dsl_binary = binary)
            fixed (sbyte* __dsl_text = text)
            {
                return (Result)TextToBinaryWithOptions(
                    context,
                    __dsl_text,
                    length,
                    options,
                    __dsl_binary,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvValidate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidate")]
        public static extern Result Validate(
            ContextHandle context,
            ConstBinary* binary,
            Diagnostic** diagnostic
        );

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result Validate(
            ContextHandle context,
            Ref<ConstBinary> binary,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (ConstBinary* __dsl_binary = binary)
            {
                return (Result)Validate(context, __dsl_binary, __dsl_diagnostic);
            }
        }

        [NativeName("spvValidateBinary")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidateBinary")]
        public static extern Result ValidateBinary(
            ContextHandle context,
            uint* words,
            nuint num_words,
            Diagnostic** diagnostic
        );

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ValidateBinary(
            ContextHandle context,
            Ref<uint> words,
            nuint num_words,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (uint* __dsl_words = words)
            {
                return (Result)ValidateBinary(context, __dsl_words, num_words, __dsl_diagnostic);
            }
        }

        [NativeName("spvValidateWithOptions")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidateWithOptions")]
        public static extern Result ValidateWithOptions(
            ContextHandle context,
            ValidatorOptionsHandle options,
            ConstBinary* binary,
            Diagnostic** diagnostic
        );

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ValidateWithOptions(
            ContextHandle context,
            ValidatorOptionsHandle options,
            Ref<ConstBinary> binary,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (ConstBinary* __dsl_binary = binary)
            {
                return (Result)ValidateWithOptions(
                    context,
                    options,
                    __dsl_binary,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvValidatorOptionsCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidatorOptionsCreate")]
        public static extern ValidatorOptionsHandle ValidatorOptionsCreate();

        [NativeName("spvValidatorOptionsDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidatorOptionsDestroy")]
        public static extern void ValidatorOptionsDestroy(ValidatorOptionsHandle options);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId"
        )]
        public static extern void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        public static void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetAllowLocalSizeId(options, (byte)val);

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        public static extern void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        public static void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetAllowOffsetTextureOperand(options, (byte)val);

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        public static extern void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        public static void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetAllowVulkan32BitBitwise(options, (byte)val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization"
        )]
        public static extern void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        public static void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetBeforeHlslLegalization(options, (byte)val);

        [NativeName("spvValidatorOptionsSetBufferDescriptorLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetBufferDescriptorLayout"
        )]
        public static extern void ValidatorOptionsSetBufferDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        );

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetFriendlyNames"
        )]
        public static extern void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        public static void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetFriendlyNames(options, (byte)val);

        [NativeName("spvValidatorOptionsSetImageDescriptorLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetImageDescriptorLayout"
        )]
        public static extern void ValidatorOptionsSetImageDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        );

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout"
        )]
        public static extern void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        public static void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetRelaxBlockLayout(options, (byte)val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer"
        )]
        public static extern void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        public static void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetRelaxLogicalPointer(options, (byte)val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct"
        )]
        public static extern void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        public static void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetRelaxStoreStruct(options, (byte)val);

        [NativeName("spvValidatorOptionsSetSamplerDescriptorLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetSamplerDescriptorLayout"
        )]
        public static extern void ValidatorOptionsSetSamplerDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        );

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetScalarBlockLayout"
        )]
        public static extern void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        public static void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetScalarBlockLayout(options, (byte)val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetSkipBlockLayout"
        )]
        public static extern void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        public static void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetSkipBlockLayout(options, (byte)val);

        [NativeName("spvValidatorOptionsSetTensorDescriptorLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetTensorDescriptorLayout"
        )]
        public static extern void ValidatorOptionsSetTensorDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        );

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        public static extern void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        public static void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetUniformBufferStandardLayout(options, (byte)val);

        [NativeName("spvValidatorOptionsSetUniversalLimit")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetUniversalLimit"
        )]
        public static extern void ValidatorOptionsSetUniversalLimit(
            ValidatorOptionsHandle options,
            ValidatorLimit limit_type,
            uint limit
        );

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        public static extern void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        public static void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetWorkgroupScalarBlockLayout(options, (byte)val);
    }

    public partial class StaticWrapper<T> : ISpvTools
        where T : ISpvTools.Static
    {
        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void BinaryDestroy(Binary* binary) => T.BinaryDestroy(binary);

        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void BinaryDestroy(Ref<Binary> binary) => T.BinaryDestroy(binary);

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result BinaryParse(
            ContextHandle context,
            void* user_data,
            uint* words,
            nuint num_words,
            ParsedHeaderFn parse_header,
            ParsedInstructionFn parse_instruction,
            Diagnostic** diagnostic
        ) =>
            T.BinaryParse(
                context,
                user_data,
                words,
                num_words,
                parse_header,
                parse_instruction,
                diagnostic
            );

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result BinaryParse(
            ContextHandle context,
            Ref user_data,
            Ref<uint> words,
            nuint num_words,
            ParsedHeaderFn parse_header,
            ParsedInstructionFn parse_instruction,
            Ref2D<Diagnostic> diagnostic
        ) =>
            T.BinaryParse(
                context,
                user_data,
                words,
                num_words,
                parse_header,
                parse_instruction,
                diagnostic
            );

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result BinaryToText(
            ContextHandle context,
            uint* binary,
            nuint word_count,
            uint options,
            Text** text,
            Diagnostic** diagnostic
        ) => T.BinaryToText(context, binary, word_count, options, text, diagnostic);

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result BinaryToText(
            ContextHandle context,
            Ref<uint> binary,
            nuint word_count,
            uint options,
            Ref2D<Text> text,
            Ref2D<Diagnostic> diagnostic
        ) => T.BinaryToText(context, binary, word_count, options, text, diagnostic);

        [NativeName("spvContextCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ContextHandle ContextCreate(TargetEnv env) => T.ContextCreate(env);

        [NativeName("spvContextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextDestroy(ContextHandle context) => T.ContextDestroy(context);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Diagnostic* DiagnosticCreate(Position* position, sbyte* message) =>
            T.DiagnosticCreate(position, message);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<Diagnostic> DiagnosticCreate(Ref<Position> position, Ref<sbyte> message) =>
            T.DiagnosticCreate(position, message);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DiagnosticDestroy(Diagnostic* diagnostic) => T.DiagnosticDestroy(diagnostic);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DiagnosticDestroy(Ref<Diagnostic> diagnostic) =>
            T.DiagnosticDestroy(diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result DiagnosticPrint(Diagnostic* diagnostic) => T.DiagnosticPrint(diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result DiagnosticPrint(Ref<Diagnostic> diagnostic) => T.DiagnosticPrint(diagnostic);

        [NativeName("spvFuzzerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public FuzzerOptionsHandle FuzzerOptionsCreate() => T.FuzzerOptionsCreate();

        [NativeName("spvFuzzerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsDestroy(FuzzerOptionsHandle options) =>
            T.FuzzerOptionsDestroy(options);

        [NativeName("spvFuzzerOptionsEnableAllPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsEnableAllPasses(FuzzerOptionsHandle options) =>
            T.FuzzerOptionsEnableAllPasses(options);

        [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsHandle options) =>
            T.FuzzerOptionsEnableFuzzerPassValidation(options);

        [NativeName("spvFuzzerOptionsEnableReplayValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsEnableReplayValidation(FuzzerOptionsHandle options) =>
            T.FuzzerOptionsEnableReplayValidation(options);

        [NativeName("spvFuzzerOptionsSetRandomSeed")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsSetRandomSeed(FuzzerOptionsHandle options, uint seed) =>
            T.FuzzerOptionsSetRandomSeed(options, seed);

        [NativeName("spvFuzzerOptionsSetReplayRange")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsSetReplayRange(FuzzerOptionsHandle options, int replay_range) =>
            T.FuzzerOptionsSetReplayRange(options, replay_range);

        [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsSetShrinkerStepLimit(
            FuzzerOptionsHandle options,
            uint shrinker_step_limit
        ) => T.FuzzerOptionsSetShrinkerStepLimit(options, shrinker_step_limit);

        [NativeName("spvOpcodeString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> OpcodeString(uint opcode) => T.OpcodeString(opcode);

        [NativeName("spvOpcodeString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* OpcodeStringRaw(uint opcode) => T.OpcodeStringRaw(opcode);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> OperandIsConcrete(OperandType type) => T.OperandIsConcrete(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> OperandIsConcreteMask(OperandType type) =>
            T.OperandIsConcreteMask(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte OperandIsConcreteMaskRaw(OperandType type) => T.OperandIsConcreteMaskRaw(type);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte OperandIsConcreteRaw(OperandType type) => T.OperandIsConcreteRaw(type);

        [NativeName("spvOptimizerCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public OptimizerHandle OptimizerCreate(TargetEnv env) => T.OptimizerCreate(env);

        [NativeName("spvOptimizerDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerDestroy(OptimizerHandle optimizer) => T.OptimizerDestroy(optimizer);

        [NativeName("spvOptimizerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public OptimizerOptionsHandle OptimizerOptionsCreate() => T.OptimizerOptionsCreate();

        [NativeName("spvOptimizerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsDestroy(OptimizerOptionsHandle options) =>
            T.OptimizerOptionsDestroy(options);

        [NativeName("spvOptimizerOptionsSetMaxIdBound")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetMaxIdBound(OptimizerOptionsHandle options, uint val) =>
            T.OptimizerOptionsSetMaxIdBound(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetPreserveBindings(OptimizerOptionsHandle options, byte val) =>
            T.OptimizerOptionsSetPreserveBindings(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => T.OptimizerOptionsSetPreserveBindings(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsHandle options,
            byte val
        ) => T.OptimizerOptionsSetPreserveSpecConstants(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => T.OptimizerOptionsSetPreserveSpecConstants(options, val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetRunValidator(OptimizerOptionsHandle options, byte val) =>
            T.OptimizerOptionsSetRunValidator(options, val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetRunValidator(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => T.OptimizerOptionsSetRunValidator(options, val);

        [NativeName("spvOptimizerOptionsSetValidatorOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetValidatorOptions(
            OptimizerOptionsHandle options,
            ValidatorOptionsHandle val
        ) => T.OptimizerOptionsSetValidatorOptions(options, val);

        [NativeName("spvOptimizerRegisterLegalizationPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerRegisterLegalizationPasses(OptimizerHandle optimizer) =>
            T.OptimizerRegisterLegalizationPasses(optimizer);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte OptimizerRegisterPassesFromFlags(
            OptimizerHandle optimizer,
            sbyte** flags,
            nuint flag_count
        ) => T.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> OptimizerRegisterPassesFromFlags(
            OptimizerHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        ) => T.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerHandle optimizer,
            sbyte** flags,
            nuint flag_count
        ) =>
            T.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
                optimizer,
                flags,
                flag_count
            );

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        ) =>
            T.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
                optimizer,
                flags,
                flag_count
            );

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte OptimizerRegisterPassFromFlag(OptimizerHandle optimizer, sbyte* flag) =>
            T.OptimizerRegisterPassFromFlag(optimizer, flag);

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> OptimizerRegisterPassFromFlag(
            OptimizerHandle optimizer,
            Ref<sbyte> flag
        ) => T.OptimizerRegisterPassFromFlag(optimizer, flag);

        [NativeName("spvOptimizerRegisterPerformancePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerRegisterPerformancePasses(OptimizerHandle optimizer) =>
            T.OptimizerRegisterPerformancePasses(optimizer);

        [NativeName("spvOptimizerRegisterSizePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerRegisterSizePasses(OptimizerHandle optimizer) =>
            T.OptimizerRegisterSizePasses(optimizer);

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result OptimizerRun(
            OptimizerHandle optimizer,
            uint* binary,
            nuint word_count,
            Binary** optimized_binary,
            OptimizerOptionsHandle options
        ) => T.OptimizerRun(optimizer, binary, word_count, optimized_binary, options);

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result OptimizerRun(
            OptimizerHandle optimizer,
            Ref<uint> binary,
            nuint word_count,
            Ref2D<Binary> optimized_binary,
            OptimizerOptionsHandle options
        ) => T.OptimizerRun(optimizer, binary, word_count, optimized_binary, options);

        [NativeName("spvOptimizerSetMessageConsumer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerSetMessageConsumer(
            OptimizerHandle optimizer,
            MessageConsumer consumer
        ) => T.OptimizerSetMessageConsumer(optimizer, consumer);

        [NativeName("spvParseTargetEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte ParseTargetEnv(sbyte* s, TargetEnv* env) => T.ParseTargetEnv(s, env);

        [NativeName("spvParseTargetEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> ParseTargetEnv(Ref<sbyte> s, Ref<TargetEnv> env) =>
            T.ParseTargetEnv(s, env);

        [NativeName("spvParseVulkanEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, TargetEnv* env) =>
            T.ParseVulkanEnv(vulkan_ver, spirv_ver, env);

        [NativeName("spvParseVulkanEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> ParseVulkanEnv(
            uint vulkan_ver,
            uint spirv_ver,
            Ref<TargetEnv> env
        ) => T.ParseVulkanEnv(vulkan_ver, spirv_ver, env);

        [NativeName("spvReducerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ReducerOptionsHandle ReducerOptionsCreate() => T.ReducerOptionsCreate();

        [NativeName("spvReducerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsDestroy(ReducerOptionsHandle options) =>
            T.ReducerOptionsDestroy(options);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsHandle options,
            byte fail_on_validation_error
        ) => T.ReducerOptionsSetFailOnValidationError(options, fail_on_validation_error);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsHandle options,
            MaybeBool<byte> fail_on_validation_error
        ) => T.ReducerOptionsSetFailOnValidationError(options, fail_on_validation_error);

        [NativeName("spvReducerOptionsSetStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsSetStepLimit(ReducerOptionsHandle options, uint step_limit) =>
            T.ReducerOptionsSetStepLimit(options, step_limit);

        [NativeName("spvReducerOptionsSetTargetFunction")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsSetTargetFunction(
            ReducerOptionsHandle options,
            uint target_function
        ) => T.ReducerOptionsSetTargetFunction(options, target_function);

        [NativeName("spvSoftwareVersionDetailsString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> SoftwareVersionDetailsString() => T.SoftwareVersionDetailsString();

        [NativeName("spvSoftwareVersionDetailsString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* SoftwareVersionDetailsStringRaw() => T.SoftwareVersionDetailsStringRaw();

        [NativeName("spvSoftwareVersionString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> SoftwareVersionString() => T.SoftwareVersionString();

        [NativeName("spvSoftwareVersionString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* SoftwareVersionStringRaw() => T.SoftwareVersionStringRaw();

        [NativeName("spvTargetEnvDescription")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<sbyte> TargetEnvDescription(TargetEnv env) => T.TargetEnvDescription(env);

        [NativeName("spvTargetEnvDescription")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public sbyte* TargetEnvDescriptionRaw(TargetEnv env) => T.TargetEnvDescriptionRaw(env);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TextDestroy(Text* text) => T.TextDestroy(text);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TextDestroy(Ref<Text> text) => T.TextDestroy(text);

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result TextToBinary(
            ContextHandle context,
            sbyte* text,
            nuint length,
            Binary** binary,
            Diagnostic** diagnostic
        ) => T.TextToBinary(context, text, length, binary, diagnostic);

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result TextToBinary(
            ContextHandle context,
            Ref<sbyte> text,
            nuint length,
            Ref2D<Binary> binary,
            Ref2D<Diagnostic> diagnostic
        ) => T.TextToBinary(context, text, length, binary, diagnostic);

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result TextToBinaryWithOptions(
            ContextHandle context,
            sbyte* text,
            nuint length,
            uint options,
            Binary** binary,
            Diagnostic** diagnostic
        ) => T.TextToBinaryWithOptions(context, text, length, options, binary, diagnostic);

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result TextToBinaryWithOptions(
            ContextHandle context,
            Ref<sbyte> text,
            nuint length,
            uint options,
            Ref2D<Binary> binary,
            Ref2D<Diagnostic> diagnostic
        ) => T.TextToBinaryWithOptions(context, text, length, options, binary, diagnostic);

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result Validate(
            ContextHandle context,
            ConstBinary* binary,
            Diagnostic** diagnostic
        ) => T.Validate(context, binary, diagnostic);

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result Validate(
            ContextHandle context,
            Ref<ConstBinary> binary,
            Ref2D<Diagnostic> diagnostic
        ) => T.Validate(context, binary, diagnostic);

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ValidateBinary(
            ContextHandle context,
            uint* words,
            nuint num_words,
            Diagnostic** diagnostic
        ) => T.ValidateBinary(context, words, num_words, diagnostic);

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ValidateBinary(
            ContextHandle context,
            Ref<uint> words,
            nuint num_words,
            Ref2D<Diagnostic> diagnostic
        ) => T.ValidateBinary(context, words, num_words, diagnostic);

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ValidateWithOptions(
            ContextHandle context,
            ValidatorOptionsHandle options,
            ConstBinary* binary,
            Diagnostic** diagnostic
        ) => T.ValidateWithOptions(context, options, binary, diagnostic);

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Result ValidateWithOptions(
            ContextHandle context,
            ValidatorOptionsHandle options,
            Ref<ConstBinary> binary,
            Ref2D<Diagnostic> diagnostic
        ) => T.ValidateWithOptions(context, options, binary, diagnostic);

        [NativeName("spvValidatorOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ValidatorOptionsHandle ValidatorOptionsCreate() => T.ValidatorOptionsCreate();

        [NativeName("spvValidatorOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsDestroy(ValidatorOptionsHandle options) =>
            T.ValidatorOptionsDestroy(options);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetAllowLocalSizeId(ValidatorOptionsHandle options, byte val) =>
            T.ValidatorOptionsSetAllowLocalSizeId(options, val);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetAllowLocalSizeId(options, val);

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsHandle options,
            byte val
        ) => T.ValidatorOptionsSetAllowOffsetTextureOperand(options, val);

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetAllowOffsetTextureOperand(options, val);

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsHandle options,
            byte val
        ) => T.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsHandle options,
            byte val
        ) => T.ValidatorOptionsSetBeforeHlslLegalization(options, val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetBeforeHlslLegalization(options, val);

        [NativeName("spvValidatorOptionsSetBufferDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBufferDescriptorLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetBufferDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        ) => T.ValidatorOptionsSetBufferDescriptorLayout(options, size, alignment);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetFriendlyNames(ValidatorOptionsHandle options, byte val) =>
            T.ValidatorOptionsSetFriendlyNames(options, val);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetFriendlyNames(options, val);

        [NativeName("spvValidatorOptionsSetImageDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetImageDescriptorLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetImageDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        ) => T.ValidatorOptionsSetImageDescriptorLayout(options, size, alignment);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxBlockLayout(ValidatorOptionsHandle options, byte val) =>
            T.ValidatorOptionsSetRelaxBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetRelaxBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsHandle options,
            byte val
        ) => T.ValidatorOptionsSetRelaxLogicalPointer(options, val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetRelaxLogicalPointer(options, val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxStoreStruct(ValidatorOptionsHandle options, byte val) =>
            T.ValidatorOptionsSetRelaxStoreStruct(options, val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetRelaxStoreStruct(options, val);

        [NativeName("spvValidatorOptionsSetSamplerDescriptorLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetSamplerDescriptorLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetSamplerDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        ) => T.ValidatorOptionsSetSamplerDescriptorLayout(options, size, alignment);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        ) => T.ValidatorOptionsSetScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetSkipBlockLayout(ValidatorOptionsHandle options, byte val) =>
            T.ValidatorOptionsSetSkipBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetSkipBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetTensorDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetTensorDescriptorLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetTensorDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        ) => T.ValidatorOptionsSetTensorDescriptorLayout(options, size, alignment);

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsHandle options,
            byte val
        ) => T.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

        [NativeName("spvValidatorOptionsSetUniversalLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetUniversalLimit(
            ValidatorOptionsHandle options,
            ValidatorLimit limit_type,
            uint limit
        ) => T.ValidatorOptionsSetUniversalLimit(options, limit_type, limit);

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        ) => T.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);
    }

    public partial class ThisThread
    {
        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BinaryDestroy(Binary* binary) => Underlying.Value!.BinaryDestroy(binary);

        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BinaryDestroy(Ref<Binary> binary)
        {
            fixed (Binary* __dsl_binary = binary)
            {
                BinaryDestroy(__dsl_binary);
            }
        }

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result BinaryParse(
            ContextHandle context,
            void* user_data,
            uint* words,
            nuint num_words,
            ParsedHeaderFn parse_header,
            ParsedInstructionFn parse_instruction,
            Diagnostic** diagnostic
        ) =>
            Underlying.Value!.BinaryParse(
                context,
                user_data,
                words,
                num_words,
                parse_header,
                parse_instruction,
                diagnostic
            );

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result BinaryParse(
            ContextHandle context,
            Ref user_data,
            Ref<uint> words,
            nuint num_words,
            ParsedHeaderFn parse_header,
            ParsedInstructionFn parse_instruction,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (uint* __dsl_words = words)
            fixed (void* __dsl_user_data = user_data)
            {
                return (Result)BinaryParse(
                    context,
                    __dsl_user_data,
                    __dsl_words,
                    num_words,
                    parse_header,
                    parse_instruction,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result BinaryToText(
            ContextHandle context,
            uint* binary,
            nuint word_count,
            uint options,
            Text** text,
            Diagnostic** diagnostic
        ) => Underlying.Value!.BinaryToText(context, binary, word_count, options, text, diagnostic);

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result BinaryToText(
            ContextHandle context,
            Ref<uint> binary,
            nuint word_count,
            uint options,
            Ref2D<Text> text,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (Text** __dsl_text = text)
            fixed (uint* __dsl_binary = binary)
            {
                return (Result)BinaryToText(
                    context,
                    __dsl_binary,
                    word_count,
                    options,
                    __dsl_text,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvContextCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ContextHandle ContextCreate(TargetEnv env) =>
            Underlying.Value!.ContextCreate(env);

        [NativeName("spvContextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextDestroy(ContextHandle context) =>
            Underlying.Value!.ContextDestroy(context);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Diagnostic* DiagnosticCreate(Position* position, sbyte* message) =>
            Underlying.Value!.DiagnosticCreate(position, message);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<Diagnostic> DiagnosticCreate(Ref<Position> position, Ref<sbyte> message)
        {
            fixed (sbyte* __dsl_message = message)
            fixed (Position* __dsl_position = position)
            {
                return (Diagnostic*)DiagnosticCreate(__dsl_position, __dsl_message);
            }
        }

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DiagnosticDestroy(Diagnostic* diagnostic) =>
            Underlying.Value!.DiagnosticDestroy(diagnostic);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DiagnosticDestroy(Ref<Diagnostic> diagnostic)
        {
            fixed (Diagnostic* __dsl_diagnostic = diagnostic)
            {
                DiagnosticDestroy(__dsl_diagnostic);
            }
        }

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result DiagnosticPrint(Diagnostic* diagnostic) =>
            Underlying.Value!.DiagnosticPrint(diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result DiagnosticPrint(Ref<Diagnostic> diagnostic)
        {
            fixed (Diagnostic* __dsl_diagnostic = diagnostic)
            {
                return (Result)DiagnosticPrint(__dsl_diagnostic);
            }
        }

        [NativeName("spvFuzzerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static FuzzerOptionsHandle FuzzerOptionsCreate() =>
            Underlying.Value!.FuzzerOptionsCreate();

        [NativeName("spvFuzzerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsDestroy(FuzzerOptionsHandle options) =>
            Underlying.Value!.FuzzerOptionsDestroy(options);

        [NativeName("spvFuzzerOptionsEnableAllPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsEnableAllPasses(FuzzerOptionsHandle options) =>
            Underlying.Value!.FuzzerOptionsEnableAllPasses(options);

        [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsHandle options) =>
            Underlying.Value!.FuzzerOptionsEnableFuzzerPassValidation(options);

        [NativeName("spvFuzzerOptionsEnableReplayValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsEnableReplayValidation(FuzzerOptionsHandle options) =>
            Underlying.Value!.FuzzerOptionsEnableReplayValidation(options);

        [NativeName("spvFuzzerOptionsSetRandomSeed")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsSetRandomSeed(FuzzerOptionsHandle options, uint seed) =>
            Underlying.Value!.FuzzerOptionsSetRandomSeed(options, seed);

        [NativeName("spvFuzzerOptionsSetReplayRange")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsSetReplayRange(
            FuzzerOptionsHandle options,
            int replay_range
        ) => Underlying.Value!.FuzzerOptionsSetReplayRange(options, replay_range);

        [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsSetShrinkerStepLimit(
            FuzzerOptionsHandle options,
            uint shrinker_step_limit
        ) => Underlying.Value!.FuzzerOptionsSetShrinkerStepLimit(options, shrinker_step_limit);

        [NativeName("spvOpcodeString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> OpcodeString(uint opcode) =>
            Underlying.Value!.OpcodeString(opcode);

        [NativeName("spvOpcodeString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* OpcodeStringRaw(uint opcode) =>
            Underlying.Value!.OpcodeStringRaw(opcode);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OperandIsConcrete(OperandType type) =>
            Underlying.Value!.OperandIsConcrete(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OperandIsConcreteMask(OperandType type) =>
            Underlying.Value!.OperandIsConcreteMask(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte OperandIsConcreteMaskRaw(OperandType type) =>
            Underlying.Value!.OperandIsConcreteMaskRaw(type);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte OperandIsConcreteRaw(OperandType type) =>
            Underlying.Value!.OperandIsConcreteRaw(type);

        [NativeName("spvOptimizerCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static OptimizerHandle OptimizerCreate(TargetEnv env) =>
            Underlying.Value!.OptimizerCreate(env);

        [NativeName("spvOptimizerDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerDestroy(OptimizerHandle optimizer) =>
            Underlying.Value!.OptimizerDestroy(optimizer);

        [NativeName("spvOptimizerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static OptimizerOptionsHandle OptimizerOptionsCreate() =>
            Underlying.Value!.OptimizerOptionsCreate();

        [NativeName("spvOptimizerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsDestroy(OptimizerOptionsHandle options) =>
            Underlying.Value!.OptimizerOptionsDestroy(options);

        [NativeName("spvOptimizerOptionsSetMaxIdBound")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetMaxIdBound(
            OptimizerOptionsHandle options,
            uint val
        ) => Underlying.Value!.OptimizerOptionsSetMaxIdBound(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsHandle options,
            byte val
        ) => Underlying.Value!.OptimizerOptionsSetPreserveBindings(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.OptimizerOptionsSetPreserveBindings(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsHandle options,
            byte val
        ) => Underlying.Value!.OptimizerOptionsSetPreserveSpecConstants(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.OptimizerOptionsSetPreserveSpecConstants(options, val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetRunValidator(
            OptimizerOptionsHandle options,
            byte val
        ) => Underlying.Value!.OptimizerOptionsSetRunValidator(options, val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetRunValidator(
            OptimizerOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.OptimizerOptionsSetRunValidator(options, val);

        [NativeName("spvOptimizerOptionsSetValidatorOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetValidatorOptions(
            OptimizerOptionsHandle options,
            ValidatorOptionsHandle val
        ) => Underlying.Value!.OptimizerOptionsSetValidatorOptions(options, val);

        [NativeName("spvOptimizerRegisterLegalizationPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerRegisterLegalizationPasses(OptimizerHandle optimizer) =>
            Underlying.Value!.OptimizerRegisterLegalizationPasses(optimizer);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte OptimizerRegisterPassesFromFlags(
            OptimizerHandle optimizer,
            sbyte** flags,
            nuint flag_count
        ) => Underlying.Value!.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassesFromFlags(
            OptimizerHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        )
        {
            fixed (sbyte** __dsl_flags = flags)
            {
                return (MaybeBool<byte>)
                    (byte)OptimizerRegisterPassesFromFlags(optimizer, __dsl_flags, flag_count);
            }
        }

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerHandle optimizer,
            sbyte** flags,
            nuint flag_count
        ) =>
            Underlying.Value!.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
                optimizer,
                flags,
                flag_count
            );

        [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            OptimizerHandle optimizer,
            Ref2D<sbyte> flags,
            nuint flag_count
        )
        {
            fixed (sbyte** __dsl_flags = flags)
            {
                return (MaybeBool<byte>)
                    (byte)OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
                        optimizer,
                        __dsl_flags,
                        flag_count
                    );
            }
        }

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte OptimizerRegisterPassFromFlag(OptimizerHandle optimizer, sbyte* flag) =>
            Underlying.Value!.OptimizerRegisterPassFromFlag(optimizer, flag);

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassFromFlag(
            OptimizerHandle optimizer,
            Ref<sbyte> flag
        )
        {
            fixed (sbyte* __dsl_flag = flag)
            {
                return (MaybeBool<byte>)(byte)OptimizerRegisterPassFromFlag(optimizer, __dsl_flag);
            }
        }

        [NativeName("spvOptimizerRegisterPerformancePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerRegisterPerformancePasses(OptimizerHandle optimizer) =>
            Underlying.Value!.OptimizerRegisterPerformancePasses(optimizer);

        [NativeName("spvOptimizerRegisterSizePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerRegisterSizePasses(OptimizerHandle optimizer) =>
            Underlying.Value!.OptimizerRegisterSizePasses(optimizer);

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result OptimizerRun(
            OptimizerHandle optimizer,
            uint* binary,
            nuint word_count,
            Binary** optimized_binary,
            OptimizerOptionsHandle options
        ) =>
            Underlying.Value!.OptimizerRun(
                optimizer,
                binary,
                word_count,
                optimized_binary,
                options
            );

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result OptimizerRun(
            OptimizerHandle optimizer,
            Ref<uint> binary,
            nuint word_count,
            Ref2D<Binary> optimized_binary,
            OptimizerOptionsHandle options
        )
        {
            fixed (Binary** __dsl_optimized_binary = optimized_binary)
            fixed (uint* __dsl_binary = binary)
            {
                return (Result)OptimizerRun(
                    optimizer,
                    __dsl_binary,
                    word_count,
                    __dsl_optimized_binary,
                    options
                );
            }
        }

        [NativeName("spvOptimizerSetMessageConsumer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerSetMessageConsumer(
            OptimizerHandle optimizer,
            MessageConsumer consumer
        ) => Underlying.Value!.OptimizerSetMessageConsumer(optimizer, consumer);

        [NativeName("spvParseTargetEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte ParseTargetEnv(sbyte* s, TargetEnv* env) =>
            Underlying.Value!.ParseTargetEnv(s, env);

        [NativeName("spvParseTargetEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> ParseTargetEnv(Ref<sbyte> s, Ref<TargetEnv> env)
        {
            fixed (TargetEnv* __dsl_env = env)
            fixed (sbyte* __dsl_s = s)
            {
                return (MaybeBool<byte>)(byte)ParseTargetEnv(__dsl_s, __dsl_env);
            }
        }

        [NativeName("spvParseVulkanEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, TargetEnv* env) =>
            Underlying.Value!.ParseVulkanEnv(vulkan_ver, spirv_ver, env);

        [NativeName("spvParseVulkanEnv")]
        [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> ParseVulkanEnv(
            uint vulkan_ver,
            uint spirv_ver,
            Ref<TargetEnv> env
        )
        {
            fixed (TargetEnv* __dsl_env = env)
            {
                return (MaybeBool<byte>)(byte)ParseVulkanEnv(vulkan_ver, spirv_ver, __dsl_env);
            }
        }

        [NativeName("spvReducerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ReducerOptionsHandle ReducerOptionsCreate() =>
            Underlying.Value!.ReducerOptionsCreate();

        [NativeName("spvReducerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReducerOptionsDestroy(ReducerOptionsHandle options) =>
            Underlying.Value!.ReducerOptionsDestroy(options);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsHandle options,
            byte fail_on_validation_error
        ) =>
            Underlying.Value!.ReducerOptionsSetFailOnValidationError(
                options,
                fail_on_validation_error
            );

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsHandle options,
            MaybeBool<byte> fail_on_validation_error
        ) =>
            Underlying.Value!.ReducerOptionsSetFailOnValidationError(
                options,
                fail_on_validation_error
            );

        [NativeName("spvReducerOptionsSetStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReducerOptionsSetStepLimit(
            ReducerOptionsHandle options,
            uint step_limit
        ) => Underlying.Value!.ReducerOptionsSetStepLimit(options, step_limit);

        [NativeName("spvReducerOptionsSetTargetFunction")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReducerOptionsSetTargetFunction(
            ReducerOptionsHandle options,
            uint target_function
        ) => Underlying.Value!.ReducerOptionsSetTargetFunction(options, target_function);

        [NativeName("spvSoftwareVersionDetailsString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> SoftwareVersionDetailsString() =>
            Underlying.Value!.SoftwareVersionDetailsString();

        [NativeName("spvSoftwareVersionDetailsString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* SoftwareVersionDetailsStringRaw() =>
            Underlying.Value!.SoftwareVersionDetailsStringRaw();

        [NativeName("spvSoftwareVersionString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> SoftwareVersionString() =>
            Underlying.Value!.SoftwareVersionString();

        [NativeName("spvSoftwareVersionString")]
        [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* SoftwareVersionStringRaw() =>
            Underlying.Value!.SoftwareVersionStringRaw();

        [NativeName("spvTargetEnvDescription")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<sbyte> TargetEnvDescription(TargetEnv env) =>
            Underlying.Value!.TargetEnvDescription(env);

        [NativeName("spvTargetEnvDescription")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static sbyte* TargetEnvDescriptionRaw(TargetEnv env) =>
            Underlying.Value!.TargetEnvDescriptionRaw(env);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TextDestroy(Text* text) => Underlying.Value!.TextDestroy(text);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TextDestroy(Ref<Text> text)
        {
            fixed (Text* __dsl_text = text)
            {
                TextDestroy(__dsl_text);
            }
        }

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result TextToBinary(
            ContextHandle context,
            sbyte* text,
            nuint length,
            Binary** binary,
            Diagnostic** diagnostic
        ) => Underlying.Value!.TextToBinary(context, text, length, binary, diagnostic);

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result TextToBinary(
            ContextHandle context,
            Ref<sbyte> text,
            nuint length,
            Ref2D<Binary> binary,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (Binary** __dsl_binary = binary)
            fixed (sbyte* __dsl_text = text)
            {
                return (Result)TextToBinary(
                    context,
                    __dsl_text,
                    length,
                    __dsl_binary,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result TextToBinaryWithOptions(
            ContextHandle context,
            sbyte* text,
            nuint length,
            uint options,
            Binary** binary,
            Diagnostic** diagnostic
        ) =>
            Underlying.Value!.TextToBinaryWithOptions(
                context,
                text,
                length,
                options,
                binary,
                diagnostic
            );

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result TextToBinaryWithOptions(
            ContextHandle context,
            Ref<sbyte> text,
            nuint length,
            uint options,
            Ref2D<Binary> binary,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (Binary** __dsl_binary = binary)
            fixed (sbyte* __dsl_text = text)
            {
                return (Result)TextToBinaryWithOptions(
                    context,
                    __dsl_text,
                    length,
                    options,
                    __dsl_binary,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result Validate(
            ContextHandle context,
            ConstBinary* binary,
            Diagnostic** diagnostic
        ) => Underlying.Value!.Validate(context, binary, diagnostic);

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result Validate(
            ContextHandle context,
            Ref<ConstBinary> binary,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (ConstBinary* __dsl_binary = binary)
            {
                return (Result)Validate(context, __dsl_binary, __dsl_diagnostic);
            }
        }

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ValidateBinary(
            ContextHandle context,
            uint* words,
            nuint num_words,
            Diagnostic** diagnostic
        ) => Underlying.Value!.ValidateBinary(context, words, num_words, diagnostic);

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ValidateBinary(
            ContextHandle context,
            Ref<uint> words,
            nuint num_words,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (uint* __dsl_words = words)
            {
                return (Result)ValidateBinary(context, __dsl_words, num_words, __dsl_diagnostic);
            }
        }

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ValidateWithOptions(
            ContextHandle context,
            ValidatorOptionsHandle options,
            ConstBinary* binary,
            Diagnostic** diagnostic
        ) => Underlying.Value!.ValidateWithOptions(context, options, binary, diagnostic);

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Result ValidateWithOptions(
            ContextHandle context,
            ValidatorOptionsHandle options,
            Ref<ConstBinary> binary,
            Ref2D<Diagnostic> diagnostic
        )
        {
            fixed (Diagnostic** __dsl_diagnostic = diagnostic)
            fixed (ConstBinary* __dsl_binary = binary)
            {
                return (Result)ValidateWithOptions(
                    context,
                    options,
                    __dsl_binary,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvValidatorOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ValidatorOptionsHandle ValidatorOptionsCreate() =>
            Underlying.Value!.ValidatorOptionsCreate();

        [NativeName("spvValidatorOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsDestroy(ValidatorOptionsHandle options) =>
            Underlying.Value!.ValidatorOptionsDestroy(options);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetAllowLocalSizeId(options, val);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetAllowLocalSizeId(options, val);

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetAllowOffsetTextureOperand(options, val);

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetAllowOffsetTextureOperand(options, val);

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetBeforeHlslLegalization(options, val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetBeforeHlslLegalization(options, val);

        [NativeName("spvValidatorOptionsSetBufferDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBufferDescriptorLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetBufferDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        ) => Underlying.Value!.ValidatorOptionsSetBufferDescriptorLayout(options, size, alignment);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetFriendlyNames(options, val);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetFriendlyNames(options, val);

        [NativeName("spvValidatorOptionsSetImageDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetImageDescriptorLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetImageDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        ) => Underlying.Value!.ValidatorOptionsSetImageDescriptorLayout(options, size, alignment);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxLogicalPointer(options, val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxLogicalPointer(options, val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxStoreStruct(options, val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxStoreStruct(options, val);

        [NativeName("spvValidatorOptionsSetSamplerDescriptorLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetSamplerDescriptorLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetSamplerDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        ) => Underlying.Value!.ValidatorOptionsSetSamplerDescriptorLayout(options, size, alignment);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetSkipBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetSkipBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetTensorDescriptorLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetTensorDescriptorLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetTensorDescriptorLayout(
            ValidatorOptionsHandle options,
            uint size,
            uint alignment
        ) => Underlying.Value!.ValidatorOptionsSetTensorDescriptorLayout(options, size, alignment);

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

        [NativeName("spvValidatorOptionsSetUniversalLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetUniversalLimit(
            ValidatorOptionsHandle options,
            ValidatorLimit limit_type,
            uint limit
        ) => Underlying.Value!.ValidatorOptionsSetUniversalLimit(options, limit_type, limit);

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);
    }

    [NativeName("kDefaultMaxIdBound")]
    public const uint KDefaultMaxIdBound = 0x3FFFFF;

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.BinaryDestroy(Binary* binary) =>
        (
            (delegate* unmanaged<Binary*, void>)(
                _slots[0] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[0] = nativeContext.LoadFunction("spvBinaryDestroy", "spirv-tools")
            )
        )(binary);

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void BinaryDestroy(Binary* binary) => DllImport.BinaryDestroy(binary);

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.BinaryDestroy(Ref<Binary> binary)
    {
        fixed (Binary* __dsl_binary = binary)
        {
            ((ISpvTools)this).BinaryDestroy(__dsl_binary);
        }
    }

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void BinaryDestroy(Ref<Binary> binary) => DllImport.BinaryDestroy(binary);

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.BinaryParse(
        ContextHandle context,
        void* user_data,
        uint* words,
        nuint num_words,
        ParsedHeaderFn parse_header,
        ParsedInstructionFn parse_instruction,
        Diagnostic** diagnostic
    ) =>
        (
            (delegate* unmanaged<
                ContextHandle,
                void*,
                uint*,
                nuint,
                ParsedHeaderFn,
                ParsedInstructionFn,
                Diagnostic**,
                Result>)(
                _slots[1] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[1] = nativeContext.LoadFunction("spvBinaryParse", "spirv-tools")
            )
        )(context, user_data, words, num_words, parse_header, parse_instruction, diagnostic);

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result BinaryParse(
        ContextHandle context,
        void* user_data,
        uint* words,
        nuint num_words,
        ParsedHeaderFn parse_header,
        ParsedInstructionFn parse_instruction,
        Diagnostic** diagnostic
    ) =>
        DllImport.BinaryParse(
            context,
            user_data,
            words,
            num_words,
            parse_header,
            parse_instruction,
            diagnostic
        );

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.BinaryParse(
        ContextHandle context,
        Ref user_data,
        Ref<uint> words,
        nuint num_words,
        ParsedHeaderFn parse_header,
        ParsedInstructionFn parse_instruction,
        Ref2D<Diagnostic> diagnostic
    )
    {
        fixed (Diagnostic** __dsl_diagnostic = diagnostic)
        fixed (uint* __dsl_words = words)
        fixed (void* __dsl_user_data = user_data)
        {
            return (Result)
                ((ISpvTools)this).BinaryParse(
                    context,
                    __dsl_user_data,
                    __dsl_words,
                    num_words,
                    parse_header,
                    parse_instruction,
                    __dsl_diagnostic
                );
        }
    }

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result BinaryParse(
        ContextHandle context,
        Ref user_data,
        Ref<uint> words,
        nuint num_words,
        ParsedHeaderFn parse_header,
        ParsedInstructionFn parse_instruction,
        Ref2D<Diagnostic> diagnostic
    ) =>
        DllImport.BinaryParse(
            context,
            user_data,
            words,
            num_words,
            parse_header,
            parse_instruction,
            diagnostic
        );

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.BinaryToText(
        ContextHandle context,
        uint* binary,
        nuint word_count,
        uint options,
        Text** text,
        Diagnostic** diagnostic
    ) =>
        (
            (delegate* unmanaged<ContextHandle, uint*, nuint, uint, Text**, Diagnostic**, Result>)(
                _slots[2] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[2] = nativeContext.LoadFunction("spvBinaryToText", "spirv-tools")
            )
        )(context, binary, word_count, options, text, diagnostic);

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result BinaryToText(
        ContextHandle context,
        uint* binary,
        nuint word_count,
        uint options,
        Text** text,
        Diagnostic** diagnostic
    ) => DllImport.BinaryToText(context, binary, word_count, options, text, diagnostic);

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.BinaryToText(
        ContextHandle context,
        Ref<uint> binary,
        nuint word_count,
        uint options,
        Ref2D<Text> text,
        Ref2D<Diagnostic> diagnostic
    )
    {
        fixed (Diagnostic** __dsl_diagnostic = diagnostic)
        fixed (Text** __dsl_text = text)
        fixed (uint* __dsl_binary = binary)
        {
            return (Result)
                ((ISpvTools)this).BinaryToText(
                    context,
                    __dsl_binary,
                    word_count,
                    options,
                    __dsl_text,
                    __dsl_diagnostic
                );
        }
    }

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result BinaryToText(
        ContextHandle context,
        Ref<uint> binary,
        nuint word_count,
        uint options,
        Ref2D<Text> text,
        Ref2D<Diagnostic> diagnostic
    ) => DllImport.BinaryToText(context, binary, word_count, options, text, diagnostic);

    [NativeName("spvContextCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ContextHandle ISpvTools.ContextCreate(TargetEnv env) =>
        (
            (delegate* unmanaged<TargetEnv, ContextHandle>)(
                _slots[3] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[3] = nativeContext.LoadFunction("spvContextCreate", "spirv-tools")
            )
        )(env);

    [NativeName("spvContextCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ContextHandle ContextCreate(TargetEnv env) => DllImport.ContextCreate(env);

    [NativeName("spvContextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ContextDestroy(ContextHandle context) =>
        (
            (delegate* unmanaged<ContextHandle, void>)(
                _slots[4] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[4] = nativeContext.LoadFunction("spvContextDestroy", "spirv-tools")
            )
        )(context);

    [NativeName("spvContextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ContextDestroy(ContextHandle context) => DllImport.ContextDestroy(context);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Diagnostic* ISpvTools.DiagnosticCreate(Position* position, sbyte* message) =>
        (
            (delegate* unmanaged<Position*, sbyte*, Diagnostic*>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction("spvDiagnosticCreate", "spirv-tools")
            )
        )(position, message);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Diagnostic* DiagnosticCreate(Position* position, sbyte* message) =>
        DllImport.DiagnosticCreate(position, message);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<Diagnostic> ISpvTools.DiagnosticCreate(Ref<Position> position, Ref<sbyte> message)
    {
        fixed (sbyte* __dsl_message = message)
        fixed (Position* __dsl_position = position)
        {
            return (Diagnostic*)((ISpvTools)this).DiagnosticCreate(__dsl_position, __dsl_message);
        }
    }

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<Diagnostic> DiagnosticCreate(Ref<Position> position, Ref<sbyte> message) =>
        DllImport.DiagnosticCreate(position, message);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.DiagnosticDestroy(Diagnostic* diagnostic) =>
        (
            (delegate* unmanaged<Diagnostic*, void>)(
                _slots[6] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[6] = nativeContext.LoadFunction("spvDiagnosticDestroy", "spirv-tools")
            )
        )(diagnostic);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DiagnosticDestroy(Diagnostic* diagnostic) =>
        DllImport.DiagnosticDestroy(diagnostic);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.DiagnosticDestroy(Ref<Diagnostic> diagnostic)
    {
        fixed (Diagnostic* __dsl_diagnostic = diagnostic)
        {
            ((ISpvTools)this).DiagnosticDestroy(__dsl_diagnostic);
        }
    }

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DiagnosticDestroy(Ref<Diagnostic> diagnostic) =>
        DllImport.DiagnosticDestroy(diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.DiagnosticPrint(Diagnostic* diagnostic) =>
        (
            (delegate* unmanaged<Diagnostic*, Result>)(
                _slots[7] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[7] = nativeContext.LoadFunction("spvDiagnosticPrint", "spirv-tools")
            )
        )(diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result DiagnosticPrint(Diagnostic* diagnostic) =>
        DllImport.DiagnosticPrint(diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.DiagnosticPrint(Ref<Diagnostic> diagnostic)
    {
        fixed (Diagnostic* __dsl_diagnostic = diagnostic)
        {
            return (Result)((ISpvTools)this).DiagnosticPrint(__dsl_diagnostic);
        }
    }

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result DiagnosticPrint(Ref<Diagnostic> diagnostic) =>
        DllImport.DiagnosticPrint(diagnostic);

    [NativeName("spvFuzzerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    FuzzerOptionsHandle ISpvTools.FuzzerOptionsCreate() =>
        (
            (delegate* unmanaged<FuzzerOptionsHandle>)(
                _slots[8] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[8] = nativeContext.LoadFunction(
                        "spvFuzzerOptionsCreate",
                        "spirv-tools"
                    )
            )
        )();

    [NativeName("spvFuzzerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static FuzzerOptionsHandle FuzzerOptionsCreate() => DllImport.FuzzerOptionsCreate();

    [NativeName("spvFuzzerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.FuzzerOptionsDestroy(FuzzerOptionsHandle options) =>
        (
            (delegate* unmanaged<FuzzerOptionsHandle, void>)(
                _slots[9] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[9] = nativeContext.LoadFunction(
                        "spvFuzzerOptionsDestroy",
                        "spirv-tools"
                    )
            )
        )(options);

    [NativeName("spvFuzzerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FuzzerOptionsDestroy(FuzzerOptionsHandle options) =>
        DllImport.FuzzerOptionsDestroy(options);

    [NativeName("spvFuzzerOptionsEnableAllPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.FuzzerOptionsEnableAllPasses(FuzzerOptionsHandle options) =>
        (
            (delegate* unmanaged<FuzzerOptionsHandle, void>)(
                _slots[10] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[10] = nativeContext.LoadFunction(
                        "spvFuzzerOptionsEnableAllPasses",
                        "spirv-tools"
                    )
            )
        )(options);

    [NativeName("spvFuzzerOptionsEnableAllPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FuzzerOptionsEnableAllPasses(FuzzerOptionsHandle options) =>
        DllImport.FuzzerOptionsEnableAllPasses(options);

    [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsHandle options) =>
        (
            (delegate* unmanaged<FuzzerOptionsHandle, void>)(
                _slots[11] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[11] = nativeContext.LoadFunction(
                        "spvFuzzerOptionsEnableFuzzerPassValidation",
                        "spirv-tools"
                    )
            )
        )(options);

    [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsHandle options) =>
        DllImport.FuzzerOptionsEnableFuzzerPassValidation(options);

    [NativeName("spvFuzzerOptionsEnableReplayValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.FuzzerOptionsEnableReplayValidation(FuzzerOptionsHandle options) =>
        (
            (delegate* unmanaged<FuzzerOptionsHandle, void>)(
                _slots[12] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[12] = nativeContext.LoadFunction(
                        "spvFuzzerOptionsEnableReplayValidation",
                        "spirv-tools"
                    )
            )
        )(options);

    [NativeName("spvFuzzerOptionsEnableReplayValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FuzzerOptionsEnableReplayValidation(FuzzerOptionsHandle options) =>
        DllImport.FuzzerOptionsEnableReplayValidation(options);

    [NativeName("spvFuzzerOptionsSetRandomSeed")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.FuzzerOptionsSetRandomSeed(FuzzerOptionsHandle options, uint seed) =>
        (
            (delegate* unmanaged<FuzzerOptionsHandle, uint, void>)(
                _slots[13] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[13] = nativeContext.LoadFunction(
                        "spvFuzzerOptionsSetRandomSeed",
                        "spirv-tools"
                    )
            )
        )(options, seed);

    [NativeName("spvFuzzerOptionsSetRandomSeed")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FuzzerOptionsSetRandomSeed(FuzzerOptionsHandle options, uint seed) =>
        DllImport.FuzzerOptionsSetRandomSeed(options, seed);

    [NativeName("spvFuzzerOptionsSetReplayRange")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.FuzzerOptionsSetReplayRange(FuzzerOptionsHandle options, int replay_range) =>
        (
            (delegate* unmanaged<FuzzerOptionsHandle, int, void>)(
                _slots[14] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[14] = nativeContext.LoadFunction(
                        "spvFuzzerOptionsSetReplayRange",
                        "spirv-tools"
                    )
            )
        )(options, replay_range);

    [NativeName("spvFuzzerOptionsSetReplayRange")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FuzzerOptionsSetReplayRange(FuzzerOptionsHandle options, int replay_range) =>
        DllImport.FuzzerOptionsSetReplayRange(options, replay_range);

    [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.FuzzerOptionsSetShrinkerStepLimit(
        FuzzerOptionsHandle options,
        uint shrinker_step_limit
    ) =>
        (
            (delegate* unmanaged<FuzzerOptionsHandle, uint, void>)(
                _slots[15] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[15] = nativeContext.LoadFunction(
                        "spvFuzzerOptionsSetShrinkerStepLimit",
                        "spirv-tools"
                    )
            )
        )(options, shrinker_step_limit);

    [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FuzzerOptionsSetShrinkerStepLimit(
        FuzzerOptionsHandle options,
        uint shrinker_step_limit
    ) => DllImport.FuzzerOptionsSetShrinkerStepLimit(options, shrinker_step_limit);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvTools.OpcodeString(uint opcode) =>
        (sbyte*)((ISpvTools)this).OpcodeStringRaw(opcode);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> OpcodeString(uint opcode) => DllImport.OpcodeString(opcode);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvTools.OpcodeStringRaw(uint opcode) =>
        (
            (delegate* unmanaged<uint, sbyte*>)(
                _slots[16] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[16] = nativeContext.LoadFunction("spvOpcodeString", "spirv-tools")
            )
        )(opcode);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* OpcodeStringRaw(uint opcode) => DllImport.OpcodeStringRaw(opcode);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ISpvTools.OperandIsConcrete(OperandType type) =>
        (MaybeBool<byte>)(byte)((ISpvTools)this).OperandIsConcreteRaw(type);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> OperandIsConcrete(OperandType type) =>
        DllImport.OperandIsConcrete(type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ISpvTools.OperandIsConcreteMask(OperandType type) =>
        (MaybeBool<byte>)(byte)((ISpvTools)this).OperandIsConcreteMaskRaw(type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> OperandIsConcreteMask(OperandType type) =>
        DllImport.OperandIsConcreteMask(type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvTools.OperandIsConcreteMaskRaw(OperandType type) =>
        (
            (delegate* unmanaged<OperandType, byte>)(
                _slots[18] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[18] = nativeContext.LoadFunction(
                        "spvOperandIsConcreteMask",
                        "spirv-tools"
                    )
            )
        )(type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte OperandIsConcreteMaskRaw(OperandType type) =>
        DllImport.OperandIsConcreteMaskRaw(type);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvTools.OperandIsConcreteRaw(OperandType type) =>
        (
            (delegate* unmanaged<OperandType, byte>)(
                _slots[17] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[17] = nativeContext.LoadFunction("spvOperandIsConcrete", "spirv-tools")
            )
        )(type);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte OperandIsConcreteRaw(OperandType type) =>
        DllImport.OperandIsConcreteRaw(type);

    [NativeName("spvOptimizerCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    OptimizerHandle ISpvTools.OptimizerCreate(TargetEnv env) =>
        (
            (delegate* unmanaged<TargetEnv, OptimizerHandle>)(
                _slots[19] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[19] = nativeContext.LoadFunction("spvOptimizerCreate", "spirv-tools")
            )
        )(env);

    [NativeName("spvOptimizerCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static OptimizerHandle OptimizerCreate(TargetEnv env) => DllImport.OptimizerCreate(env);

    [NativeName("spvOptimizerDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerDestroy(OptimizerHandle optimizer) =>
        (
            (delegate* unmanaged<OptimizerHandle, void>)(
                _slots[20] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[20] = nativeContext.LoadFunction("spvOptimizerDestroy", "spirv-tools")
            )
        )(optimizer);

    [NativeName("spvOptimizerDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerDestroy(OptimizerHandle optimizer) =>
        DllImport.OptimizerDestroy(optimizer);

    [NativeName("spvOptimizerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    OptimizerOptionsHandle ISpvTools.OptimizerOptionsCreate() =>
        (
            (delegate* unmanaged<OptimizerOptionsHandle>)(
                _slots[21] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[21] = nativeContext.LoadFunction(
                        "spvOptimizerOptionsCreate",
                        "spirv-tools"
                    )
            )
        )();

    [NativeName("spvOptimizerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static OptimizerOptionsHandle OptimizerOptionsCreate() =>
        DllImport.OptimizerOptionsCreate();

    [NativeName("spvOptimizerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsDestroy(OptimizerOptionsHandle options) =>
        (
            (delegate* unmanaged<OptimizerOptionsHandle, void>)(
                _slots[22] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[22] = nativeContext.LoadFunction(
                        "spvOptimizerOptionsDestroy",
                        "spirv-tools"
                    )
            )
        )(options);

    [NativeName("spvOptimizerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsDestroy(OptimizerOptionsHandle options) =>
        DllImport.OptimizerOptionsDestroy(options);

    [NativeName("spvOptimizerOptionsSetMaxIdBound")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsSetMaxIdBound(OptimizerOptionsHandle options, uint val) =>
        (
            (delegate* unmanaged<OptimizerOptionsHandle, uint, void>)(
                _slots[23] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[23] = nativeContext.LoadFunction(
                        "spvOptimizerOptionsSetMaxIdBound",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvOptimizerOptionsSetMaxIdBound")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetMaxIdBound(OptimizerOptionsHandle options, uint val) =>
        DllImport.OptimizerOptionsSetMaxIdBound(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsSetPreserveBindings(OptimizerOptionsHandle options, byte val) =>
        (
            (delegate* unmanaged<OptimizerOptionsHandle, byte, void>)(
                _slots[24] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[24] = nativeContext.LoadFunction(
                        "spvOptimizerOptionsSetPreserveBindings",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetPreserveBindings(
        OptimizerOptionsHandle options,
        byte val
    ) => DllImport.OptimizerOptionsSetPreserveBindings(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsSetPreserveBindings(
        OptimizerOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).OptimizerOptionsSetPreserveBindings(options, (byte)val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetPreserveBindings(
        OptimizerOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.OptimizerOptionsSetPreserveBindings(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<OptimizerOptionsHandle, byte, void>)(
                _slots[25] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[25] = nativeContext.LoadFunction(
                        "spvOptimizerOptionsSetPreserveSpecConstants",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsHandle options,
        byte val
    ) => DllImport.OptimizerOptionsSetPreserveSpecConstants(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).OptimizerOptionsSetPreserveSpecConstants(options, (byte)val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.OptimizerOptionsSetPreserveSpecConstants(options, val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsSetRunValidator(OptimizerOptionsHandle options, byte val) =>
        (
            (delegate* unmanaged<OptimizerOptionsHandle, byte, void>)(
                _slots[26] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[26] = nativeContext.LoadFunction(
                        "spvOptimizerOptionsSetRunValidator",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetRunValidator(OptimizerOptionsHandle options, byte val) =>
        DllImport.OptimizerOptionsSetRunValidator(options, val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsSetRunValidator(
        OptimizerOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).OptimizerOptionsSetRunValidator(options, (byte)val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetRunValidator(
        OptimizerOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.OptimizerOptionsSetRunValidator(options, val);

    [NativeName("spvOptimizerOptionsSetValidatorOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerOptionsSetValidatorOptions(
        OptimizerOptionsHandle options,
        ValidatorOptionsHandle val
    ) =>
        (
            (delegate* unmanaged<OptimizerOptionsHandle, ValidatorOptionsHandle, void>)(
                _slots[27] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[27] = nativeContext.LoadFunction(
                        "spvOptimizerOptionsSetValidatorOptions",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvOptimizerOptionsSetValidatorOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetValidatorOptions(
        OptimizerOptionsHandle options,
        ValidatorOptionsHandle val
    ) => DllImport.OptimizerOptionsSetValidatorOptions(options, val);

    [NativeName("spvOptimizerRegisterLegalizationPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerRegisterLegalizationPasses(OptimizerHandle optimizer) =>
        (
            (delegate* unmanaged<OptimizerHandle, void>)(
                _slots[28] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[28] = nativeContext.LoadFunction(
                        "spvOptimizerRegisterLegalizationPasses",
                        "spirv-tools"
                    )
            )
        )(optimizer);

    [NativeName("spvOptimizerRegisterLegalizationPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerRegisterLegalizationPasses(OptimizerHandle optimizer) =>
        DllImport.OptimizerRegisterLegalizationPasses(optimizer);

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvTools.OptimizerRegisterPassesFromFlags(
        OptimizerHandle optimizer,
        sbyte** flags,
        nuint flag_count
    ) =>
        (
            (delegate* unmanaged<OptimizerHandle, sbyte**, nuint, byte>)(
                _slots[29] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[29] = nativeContext.LoadFunction(
                        "spvOptimizerRegisterPassesFromFlags",
                        "spirv-tools"
                    )
            )
        )(optimizer, flags, flag_count);

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte OptimizerRegisterPassesFromFlags(
        OptimizerHandle optimizer,
        sbyte** flags,
        nuint flag_count
    ) => DllImport.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ISpvTools.OptimizerRegisterPassesFromFlags(
        OptimizerHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    )
    {
        fixed (sbyte** __dsl_flags = flags)
        {
            return (MaybeBool<byte>)
                (byte)
                    ((ISpvTools)this).OptimizerRegisterPassesFromFlags(
                        optimizer,
                        __dsl_flags,
                        flag_count
                    );
        }
    }

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> OptimizerRegisterPassesFromFlags(
        OptimizerHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    ) => DllImport.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvTools.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerHandle optimizer,
        sbyte** flags,
        nuint flag_count
    ) =>
        (
            (delegate* unmanaged<OptimizerHandle, sbyte**, nuint, byte>)(
                _slots[30] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[30] = nativeContext.LoadFunction(
                        "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface",
                        "spirv-tools"
                    )
            )
        )(optimizer, flags, flag_count);

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerHandle optimizer,
        sbyte** flags,
        nuint flag_count
    ) =>
        DllImport.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            optimizer,
            flags,
            flag_count
        );

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ISpvTools.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    )
    {
        fixed (sbyte** __dsl_flags = flags)
        {
            return (MaybeBool<byte>)
                (byte)
                    ((ISpvTools)this).OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
                        optimizer,
                        __dsl_flags,
                        flag_count
                    );
        }
    }

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    ) =>
        DllImport.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
            optimizer,
            flags,
            flag_count
        );

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvTools.OptimizerRegisterPassFromFlag(OptimizerHandle optimizer, sbyte* flag) =>
        (
            (delegate* unmanaged<OptimizerHandle, sbyte*, byte>)(
                _slots[31] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[31] = nativeContext.LoadFunction(
                        "spvOptimizerRegisterPassFromFlag",
                        "spirv-tools"
                    )
            )
        )(optimizer, flag);

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte OptimizerRegisterPassFromFlag(OptimizerHandle optimizer, sbyte* flag) =>
        DllImport.OptimizerRegisterPassFromFlag(optimizer, flag);

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ISpvTools.OptimizerRegisterPassFromFlag(
        OptimizerHandle optimizer,
        Ref<sbyte> flag
    )
    {
        fixed (sbyte* __dsl_flag = flag)
        {
            return (MaybeBool<byte>)
                (byte)((ISpvTools)this).OptimizerRegisterPassFromFlag(optimizer, __dsl_flag);
        }
    }

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> OptimizerRegisterPassFromFlag(
        OptimizerHandle optimizer,
        Ref<sbyte> flag
    ) => DllImport.OptimizerRegisterPassFromFlag(optimizer, flag);

    [NativeName("spvOptimizerRegisterPerformancePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerRegisterPerformancePasses(OptimizerHandle optimizer) =>
        (
            (delegate* unmanaged<OptimizerHandle, void>)(
                _slots[32] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[32] = nativeContext.LoadFunction(
                        "spvOptimizerRegisterPerformancePasses",
                        "spirv-tools"
                    )
            )
        )(optimizer);

    [NativeName("spvOptimizerRegisterPerformancePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerRegisterPerformancePasses(OptimizerHandle optimizer) =>
        DllImport.OptimizerRegisterPerformancePasses(optimizer);

    [NativeName("spvOptimizerRegisterSizePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerRegisterSizePasses(OptimizerHandle optimizer) =>
        (
            (delegate* unmanaged<OptimizerHandle, void>)(
                _slots[33] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[33] = nativeContext.LoadFunction(
                        "spvOptimizerRegisterSizePasses",
                        "spirv-tools"
                    )
            )
        )(optimizer);

    [NativeName("spvOptimizerRegisterSizePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerRegisterSizePasses(OptimizerHandle optimizer) =>
        DllImport.OptimizerRegisterSizePasses(optimizer);

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.OptimizerRun(
        OptimizerHandle optimizer,
        uint* binary,
        nuint word_count,
        Binary** optimized_binary,
        OptimizerOptionsHandle options
    ) =>
        (
            (delegate* unmanaged<
                OptimizerHandle,
                uint*,
                nuint,
                Binary**,
                OptimizerOptionsHandle,
                Result>)(
                _slots[34] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[34] = nativeContext.LoadFunction("spvOptimizerRun", "spirv-tools")
            )
        )(optimizer, binary, word_count, optimized_binary, options);

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result OptimizerRun(
        OptimizerHandle optimizer,
        uint* binary,
        nuint word_count,
        Binary** optimized_binary,
        OptimizerOptionsHandle options
    ) => DllImport.OptimizerRun(optimizer, binary, word_count, optimized_binary, options);

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.OptimizerRun(
        OptimizerHandle optimizer,
        Ref<uint> binary,
        nuint word_count,
        Ref2D<Binary> optimized_binary,
        OptimizerOptionsHandle options
    )
    {
        fixed (Binary** __dsl_optimized_binary = optimized_binary)
        fixed (uint* __dsl_binary = binary)
        {
            return (Result)
                ((ISpvTools)this).OptimizerRun(
                    optimizer,
                    __dsl_binary,
                    word_count,
                    __dsl_optimized_binary,
                    options
                );
        }
    }

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result OptimizerRun(
        OptimizerHandle optimizer,
        Ref<uint> binary,
        nuint word_count,
        Ref2D<Binary> optimized_binary,
        OptimizerOptionsHandle options
    ) => DllImport.OptimizerRun(optimizer, binary, word_count, optimized_binary, options);

    [NativeName("spvOptimizerSetMessageConsumer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.OptimizerSetMessageConsumer(
        OptimizerHandle optimizer,
        MessageConsumer consumer
    ) =>
        (
            (delegate* unmanaged<OptimizerHandle, MessageConsumer, void>)(
                _slots[35] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[35] = nativeContext.LoadFunction(
                        "spvOptimizerSetMessageConsumer",
                        "spirv-tools"
                    )
            )
        )(optimizer, consumer);

    [NativeName("spvOptimizerSetMessageConsumer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerSetMessageConsumer(
        OptimizerHandle optimizer,
        MessageConsumer consumer
    ) => DllImport.OptimizerSetMessageConsumer(optimizer, consumer);

    [NativeName("spvParseTargetEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvTools.ParseTargetEnv(sbyte* s, TargetEnv* env) =>
        (
            (delegate* unmanaged<sbyte*, TargetEnv*, byte>)(
                _slots[36] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[36] = nativeContext.LoadFunction("spvParseTargetEnv", "spirv-tools")
            )
        )(s, env);

    [NativeName("spvParseTargetEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte ParseTargetEnv(sbyte* s, TargetEnv* env) => DllImport.ParseTargetEnv(s, env);

    [NativeName("spvParseTargetEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ISpvTools.ParseTargetEnv(Ref<sbyte> s, Ref<TargetEnv> env)
    {
        fixed (TargetEnv* __dsl_env = env)
        fixed (sbyte* __dsl_s = s)
        {
            return (MaybeBool<byte>)(byte)((ISpvTools)this).ParseTargetEnv(__dsl_s, __dsl_env);
        }
    }

    [NativeName("spvParseTargetEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> ParseTargetEnv(Ref<sbyte> s, Ref<TargetEnv> env) =>
        DllImport.ParseTargetEnv(s, env);

    [NativeName("spvParseVulkanEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ISpvTools.ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, TargetEnv* env) =>
        (
            (delegate* unmanaged<uint, uint, TargetEnv*, byte>)(
                _slots[37] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[37] = nativeContext.LoadFunction("spvParseVulkanEnv", "spirv-tools")
            )
        )(vulkan_ver, spirv_ver, env);

    [NativeName("spvParseVulkanEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, TargetEnv* env) =>
        DllImport.ParseVulkanEnv(vulkan_ver, spirv_ver, env);

    [NativeName("spvParseVulkanEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ISpvTools.ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, Ref<TargetEnv> env)
    {
        fixed (TargetEnv* __dsl_env = env)
        {
            return (MaybeBool<byte>)
                (byte)((ISpvTools)this).ParseVulkanEnv(vulkan_ver, spirv_ver, __dsl_env);
        }
    }

    [NativeName("spvParseVulkanEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseVulkanEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> ParseVulkanEnv(
        uint vulkan_ver,
        uint spirv_ver,
        Ref<TargetEnv> env
    ) => DllImport.ParseVulkanEnv(vulkan_ver, spirv_ver, env);

    [NativeName("spvReducerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ReducerOptionsHandle ISpvTools.ReducerOptionsCreate() =>
        (
            (delegate* unmanaged<ReducerOptionsHandle>)(
                _slots[38] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[38] = nativeContext.LoadFunction(
                        "spvReducerOptionsCreate",
                        "spirv-tools"
                    )
            )
        )();

    [NativeName("spvReducerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ReducerOptionsHandle ReducerOptionsCreate() => DllImport.ReducerOptionsCreate();

    [NativeName("spvReducerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ReducerOptionsDestroy(ReducerOptionsHandle options) =>
        (
            (delegate* unmanaged<ReducerOptionsHandle, void>)(
                _slots[39] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[39] = nativeContext.LoadFunction(
                        "spvReducerOptionsDestroy",
                        "spirv-tools"
                    )
            )
        )(options);

    [NativeName("spvReducerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReducerOptionsDestroy(ReducerOptionsHandle options) =>
        DllImport.ReducerOptionsDestroy(options);

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ReducerOptionsSetFailOnValidationError(
        ReducerOptionsHandle options,
        byte fail_on_validation_error
    ) =>
        (
            (delegate* unmanaged<ReducerOptionsHandle, byte, void>)(
                _slots[40] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[40] = nativeContext.LoadFunction(
                        "spvReducerOptionsSetFailOnValidationError",
                        "spirv-tools"
                    )
            )
        )(options, fail_on_validation_error);

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReducerOptionsSetFailOnValidationError(
        ReducerOptionsHandle options,
        byte fail_on_validation_error
    ) => DllImport.ReducerOptionsSetFailOnValidationError(options, fail_on_validation_error);

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ReducerOptionsSetFailOnValidationError(
        ReducerOptionsHandle options,
        MaybeBool<byte> fail_on_validation_error
    ) =>
        ((ISpvTools)this).ReducerOptionsSetFailOnValidationError(
            options,
            (byte)fail_on_validation_error
        );

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReducerOptionsSetFailOnValidationError(
        ReducerOptionsHandle options,
        MaybeBool<byte> fail_on_validation_error
    ) => DllImport.ReducerOptionsSetFailOnValidationError(options, fail_on_validation_error);

    [NativeName("spvReducerOptionsSetStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ReducerOptionsSetStepLimit(ReducerOptionsHandle options, uint step_limit) =>
        (
            (delegate* unmanaged<ReducerOptionsHandle, uint, void>)(
                _slots[41] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[41] = nativeContext.LoadFunction(
                        "spvReducerOptionsSetStepLimit",
                        "spirv-tools"
                    )
            )
        )(options, step_limit);

    [NativeName("spvReducerOptionsSetStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReducerOptionsSetStepLimit(ReducerOptionsHandle options, uint step_limit) =>
        DllImport.ReducerOptionsSetStepLimit(options, step_limit);

    [NativeName("spvReducerOptionsSetTargetFunction")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ReducerOptionsSetTargetFunction(
        ReducerOptionsHandle options,
        uint target_function
    ) =>
        (
            (delegate* unmanaged<ReducerOptionsHandle, uint, void>)(
                _slots[42] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[42] = nativeContext.LoadFunction(
                        "spvReducerOptionsSetTargetFunction",
                        "spirv-tools"
                    )
            )
        )(options, target_function);

    [NativeName("spvReducerOptionsSetTargetFunction")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReducerOptionsSetTargetFunction(
        ReducerOptionsHandle options,
        uint target_function
    ) => DllImport.ReducerOptionsSetTargetFunction(options, target_function);

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvTools.SoftwareVersionDetailsString() =>
        (sbyte*)((ISpvTools)this).SoftwareVersionDetailsStringRaw();

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> SoftwareVersionDetailsString() =>
        DllImport.SoftwareVersionDetailsString();

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvTools.SoftwareVersionDetailsStringRaw() =>
        (
            (delegate* unmanaged<sbyte*>)(
                _slots[43] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[43] = nativeContext.LoadFunction(
                        "spvSoftwareVersionDetailsString",
                        "spirv-tools"
                    )
            )
        )();

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* SoftwareVersionDetailsStringRaw() =>
        DllImport.SoftwareVersionDetailsStringRaw();

    [NativeName("spvSoftwareVersionString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvTools.SoftwareVersionString() =>
        (sbyte*)((ISpvTools)this).SoftwareVersionStringRaw();

    [NativeName("spvSoftwareVersionString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> SoftwareVersionString() => DllImport.SoftwareVersionString();

    [NativeName("spvSoftwareVersionString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvTools.SoftwareVersionStringRaw() =>
        (
            (delegate* unmanaged<sbyte*>)(
                _slots[44] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[44] = nativeContext.LoadFunction(
                        "spvSoftwareVersionString",
                        "spirv-tools"
                    )
            )
        )();

    [NativeName("spvSoftwareVersionString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* SoftwareVersionStringRaw() => DllImport.SoftwareVersionStringRaw();

    [NativeName("spvTargetEnvDescription")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ISpvTools.TargetEnvDescription(TargetEnv env) =>
        (sbyte*)((ISpvTools)this).TargetEnvDescriptionRaw(env);

    [NativeName("spvTargetEnvDescription")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> TargetEnvDescription(TargetEnv env) =>
        DllImport.TargetEnvDescription(env);

    [NativeName("spvTargetEnvDescription")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ISpvTools.TargetEnvDescriptionRaw(TargetEnv env) =>
        (
            (delegate* unmanaged<TargetEnv, sbyte*>)(
                _slots[45] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[45] = nativeContext.LoadFunction(
                        "spvTargetEnvDescription",
                        "spirv-tools"
                    )
            )
        )(env);

    [NativeName("spvTargetEnvDescription")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static sbyte* TargetEnvDescriptionRaw(TargetEnv env) =>
        DllImport.TargetEnvDescriptionRaw(env);

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.TextDestroy(Text* text) =>
        (
            (delegate* unmanaged<Text*, void>)(
                _slots[46] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[46] = nativeContext.LoadFunction("spvTextDestroy", "spirv-tools")
            )
        )(text);

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TextDestroy(Text* text) => DllImport.TextDestroy(text);

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.TextDestroy(Ref<Text> text)
    {
        fixed (Text* __dsl_text = text)
        {
            ((ISpvTools)this).TextDestroy(__dsl_text);
        }
    }

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TextDestroy(Ref<Text> text) => DllImport.TextDestroy(text);

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.TextToBinary(
        ContextHandle context,
        sbyte* text,
        nuint length,
        Binary** binary,
        Diagnostic** diagnostic
    ) =>
        (
            (delegate* unmanaged<ContextHandle, sbyte*, nuint, Binary**, Diagnostic**, Result>)(
                _slots[47] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[47] = nativeContext.LoadFunction("spvTextToBinary", "spirv-tools")
            )
        )(context, text, length, binary, diagnostic);

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result TextToBinary(
        ContextHandle context,
        sbyte* text,
        nuint length,
        Binary** binary,
        Diagnostic** diagnostic
    ) => DllImport.TextToBinary(context, text, length, binary, diagnostic);

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.TextToBinary(
        ContextHandle context,
        Ref<sbyte> text,
        nuint length,
        Ref2D<Binary> binary,
        Ref2D<Diagnostic> diagnostic
    )
    {
        fixed (Diagnostic** __dsl_diagnostic = diagnostic)
        fixed (Binary** __dsl_binary = binary)
        fixed (sbyte* __dsl_text = text)
        {
            return (Result)
                ((ISpvTools)this).TextToBinary(
                    context,
                    __dsl_text,
                    length,
                    __dsl_binary,
                    __dsl_diagnostic
                );
        }
    }

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result TextToBinary(
        ContextHandle context,
        Ref<sbyte> text,
        nuint length,
        Ref2D<Binary> binary,
        Ref2D<Diagnostic> diagnostic
    ) => DllImport.TextToBinary(context, text, length, binary, diagnostic);

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.TextToBinaryWithOptions(
        ContextHandle context,
        sbyte* text,
        nuint length,
        uint options,
        Binary** binary,
        Diagnostic** diagnostic
    ) =>
        (
            (delegate* unmanaged<
                ContextHandle,
                sbyte*,
                nuint,
                uint,
                Binary**,
                Diagnostic**,
                Result>)(
                _slots[48] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[48] = nativeContext.LoadFunction(
                        "spvTextToBinaryWithOptions",
                        "spirv-tools"
                    )
            )
        )(context, text, length, options, binary, diagnostic);

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result TextToBinaryWithOptions(
        ContextHandle context,
        sbyte* text,
        nuint length,
        uint options,
        Binary** binary,
        Diagnostic** diagnostic
    ) => DllImport.TextToBinaryWithOptions(context, text, length, options, binary, diagnostic);

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.TextToBinaryWithOptions(
        ContextHandle context,
        Ref<sbyte> text,
        nuint length,
        uint options,
        Ref2D<Binary> binary,
        Ref2D<Diagnostic> diagnostic
    )
    {
        fixed (Diagnostic** __dsl_diagnostic = diagnostic)
        fixed (Binary** __dsl_binary = binary)
        fixed (sbyte* __dsl_text = text)
        {
            return (Result)
                ((ISpvTools)this).TextToBinaryWithOptions(
                    context,
                    __dsl_text,
                    length,
                    options,
                    __dsl_binary,
                    __dsl_diagnostic
                );
        }
    }

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result TextToBinaryWithOptions(
        ContextHandle context,
        Ref<sbyte> text,
        nuint length,
        uint options,
        Ref2D<Binary> binary,
        Ref2D<Diagnostic> diagnostic
    ) => DllImport.TextToBinaryWithOptions(context, text, length, options, binary, diagnostic);

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.Validate(
        ContextHandle context,
        ConstBinary* binary,
        Diagnostic** diagnostic
    ) =>
        (
            (delegate* unmanaged<ContextHandle, ConstBinary*, Diagnostic**, Result>)(
                _slots[49] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[49] = nativeContext.LoadFunction("spvValidate", "spirv-tools")
            )
        )(context, binary, diagnostic);

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result Validate(
        ContextHandle context,
        ConstBinary* binary,
        Diagnostic** diagnostic
    ) => DllImport.Validate(context, binary, diagnostic);

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.Validate(
        ContextHandle context,
        Ref<ConstBinary> binary,
        Ref2D<Diagnostic> diagnostic
    )
    {
        fixed (Diagnostic** __dsl_diagnostic = diagnostic)
        fixed (ConstBinary* __dsl_binary = binary)
        {
            return (Result)((ISpvTools)this).Validate(context, __dsl_binary, __dsl_diagnostic);
        }
    }

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result Validate(
        ContextHandle context,
        Ref<ConstBinary> binary,
        Ref2D<Diagnostic> diagnostic
    ) => DllImport.Validate(context, binary, diagnostic);

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.ValidateBinary(
        ContextHandle context,
        uint* words,
        nuint num_words,
        Diagnostic** diagnostic
    ) =>
        (
            (delegate* unmanaged<ContextHandle, uint*, nuint, Diagnostic**, Result>)(
                _slots[50] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[50] = nativeContext.LoadFunction("spvValidateBinary", "spirv-tools")
            )
        )(context, words, num_words, diagnostic);

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ValidateBinary(
        ContextHandle context,
        uint* words,
        nuint num_words,
        Diagnostic** diagnostic
    ) => DllImport.ValidateBinary(context, words, num_words, diagnostic);

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.ValidateBinary(
        ContextHandle context,
        Ref<uint> words,
        nuint num_words,
        Ref2D<Diagnostic> diagnostic
    )
    {
        fixed (Diagnostic** __dsl_diagnostic = diagnostic)
        fixed (uint* __dsl_words = words)
        {
            return (Result)
                ((ISpvTools)this).ValidateBinary(context, __dsl_words, num_words, __dsl_diagnostic);
        }
    }

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ValidateBinary(
        ContextHandle context,
        Ref<uint> words,
        nuint num_words,
        Ref2D<Diagnostic> diagnostic
    ) => DllImport.ValidateBinary(context, words, num_words, diagnostic);

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.ValidateWithOptions(
        ContextHandle context,
        ValidatorOptionsHandle options,
        ConstBinary* binary,
        Diagnostic** diagnostic
    ) =>
        (
            (delegate* unmanaged<
                ContextHandle,
                ValidatorOptionsHandle,
                ConstBinary*,
                Diagnostic**,
                Result>)(
                _slots[51] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[51] = nativeContext.LoadFunction(
                        "spvValidateWithOptions",
                        "spirv-tools"
                    )
            )
        )(context, options, binary, diagnostic);

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ValidateWithOptions(
        ContextHandle context,
        ValidatorOptionsHandle options,
        ConstBinary* binary,
        Diagnostic** diagnostic
    ) => DllImport.ValidateWithOptions(context, options, binary, diagnostic);

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Result ISpvTools.ValidateWithOptions(
        ContextHandle context,
        ValidatorOptionsHandle options,
        Ref<ConstBinary> binary,
        Ref2D<Diagnostic> diagnostic
    )
    {
        fixed (Diagnostic** __dsl_diagnostic = diagnostic)
        fixed (ConstBinary* __dsl_binary = binary)
        {
            return (Result)
                ((ISpvTools)this).ValidateWithOptions(
                    context,
                    options,
                    __dsl_binary,
                    __dsl_diagnostic
                );
        }
    }

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Result ValidateWithOptions(
        ContextHandle context,
        ValidatorOptionsHandle options,
        Ref<ConstBinary> binary,
        Ref2D<Diagnostic> diagnostic
    ) => DllImport.ValidateWithOptions(context, options, binary, diagnostic);

    [NativeName("spvValidatorOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ValidatorOptionsHandle ISpvTools.ValidatorOptionsCreate() =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle>)(
                _slots[52] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[52] = nativeContext.LoadFunction(
                        "spvValidatorOptionsCreate",
                        "spirv-tools"
                    )
            )
        )();

    [NativeName("spvValidatorOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ValidatorOptionsHandle ValidatorOptionsCreate() =>
        DllImport.ValidatorOptionsCreate();

    [NativeName("spvValidatorOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsDestroy(ValidatorOptionsHandle options) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, void>)(
                _slots[53] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[53] = nativeContext.LoadFunction(
                        "spvValidatorOptionsDestroy",
                        "spirv-tools"
                    )
            )
        )(options);

    [NativeName("spvValidatorOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsDestroy(ValidatorOptionsHandle options) =>
        DllImport.ValidatorOptionsDestroy(options);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetAllowLocalSizeId(ValidatorOptionsHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[54] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[54] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetAllowLocalSizeId",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowLocalSizeId(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetAllowLocalSizeId(options, val);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetAllowLocalSizeId(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetAllowLocalSizeId(options, (byte)val);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowLocalSizeId(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetAllowLocalSizeId(options, val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[55] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[55] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetAllowOffsetTextureOperand",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetAllowOffsetTextureOperand(options, val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetAllowOffsetTextureOperand(options, (byte)val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetAllowOffsetTextureOperand(options, val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[56] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[56] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetAllowVulkan32BitBitwise",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetAllowVulkan32BitBitwise(options, (byte)val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[57] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[57] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetBeforeHlslLegalization",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetBeforeHlslLegalization(options, val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetBeforeHlslLegalization(options, (byte)val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetBeforeHlslLegalization(options, val);

    [NativeName("spvValidatorOptionsSetBufferDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBufferDescriptorLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetBufferDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, uint, uint, void>)(
                _slots[58] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[58] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetBufferDescriptorLayout",
                        "spirv-tools"
                    )
            )
        )(options, size, alignment);

    [NativeName("spvValidatorOptionsSetBufferDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBufferDescriptorLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetBufferDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    ) => DllImport.ValidatorOptionsSetBufferDescriptorLayout(options, size, alignment);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetFriendlyNames(ValidatorOptionsHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[59] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[59] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetFriendlyNames",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetFriendlyNames(ValidatorOptionsHandle options, byte val) =>
        DllImport.ValidatorOptionsSetFriendlyNames(options, val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetFriendlyNames(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetFriendlyNames(options, (byte)val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetFriendlyNames(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetFriendlyNames(options, val);

    [NativeName("spvValidatorOptionsSetImageDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetImageDescriptorLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetImageDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, uint, uint, void>)(
                _slots[60] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[60] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetImageDescriptorLayout",
                        "spirv-tools"
                    )
            )
        )(options, size, alignment);

    [NativeName("spvValidatorOptionsSetImageDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetImageDescriptorLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetImageDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    ) => DllImport.ValidatorOptionsSetImageDescriptorLayout(options, size, alignment);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetRelaxBlockLayout(ValidatorOptionsHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[61] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[61] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetRelaxBlockLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxBlockLayout(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetRelaxBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetRelaxBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetRelaxBlockLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetRelaxBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[62] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[62] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetRelaxLogicalPointer",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetRelaxLogicalPointer(options, val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetRelaxLogicalPointer(options, (byte)val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetRelaxLogicalPointer(options, val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetRelaxStoreStruct(ValidatorOptionsHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[63] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[63] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetRelaxStoreStruct",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxStoreStruct(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetRelaxStoreStruct(options, val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetRelaxStoreStruct(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetRelaxStoreStruct(options, (byte)val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxStoreStruct(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetRelaxStoreStruct(options, val);

    [NativeName("spvValidatorOptionsSetSamplerDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSamplerDescriptorLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetSamplerDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, uint, uint, void>)(
                _slots[64] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[64] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetSamplerDescriptorLayout",
                        "spirv-tools"
                    )
            )
        )(options, size, alignment);

    [NativeName("spvValidatorOptionsSetSamplerDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSamplerDescriptorLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetSamplerDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    ) => DllImport.ValidatorOptionsSetSamplerDescriptorLayout(options, size, alignment);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetScalarBlockLayout(ValidatorOptionsHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[65] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[65] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetScalarBlockLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetScalarBlockLayout(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetScalarBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetScalarBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetScalarBlockLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetScalarBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetScalarBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetSkipBlockLayout(ValidatorOptionsHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[66] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[66] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetSkipBlockLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetSkipBlockLayout(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetSkipBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetSkipBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetSkipBlockLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetSkipBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetSkipBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetTensorDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetTensorDescriptorLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetTensorDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, uint, uint, void>)(
                _slots[67] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[67] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetTensorDescriptorLayout",
                        "spirv-tools"
                    )
            )
        )(options, size, alignment);

    [NativeName("spvValidatorOptionsSetTensorDescriptorLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetTensorDescriptorLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetTensorDescriptorLayout(
        ValidatorOptionsHandle options,
        uint size,
        uint alignment
    ) => DllImport.ValidatorOptionsSetTensorDescriptorLayout(options, size, alignment);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[68] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[68] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetUniformBufferStandardLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetUniformBufferStandardLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

    [NativeName("spvValidatorOptionsSetUniversalLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetUniversalLimit(
        ValidatorOptionsHandle options,
        ValidatorLimit limit_type,
        uint limit
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, ValidatorLimit, uint, void>)(
                _slots[69] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[69] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetUniversalLimit",
                        "spirv-tools"
                    )
            )
        )(options, limit_type, limit);

    [NativeName("spvValidatorOptionsSetUniversalLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetUniversalLimit(
        ValidatorOptionsHandle options,
        ValidatorLimit limit_type,
        uint limit
    ) => DllImport.ValidatorOptionsSetUniversalLimit(options, limit_type, limit);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsHandle, byte, void>)(
                _slots[70] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[70] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetWorkgroupScalarBlockLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ISpvTools.ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => ((ISpvTools)this).ValidatorOptionsSetWorkgroupScalarBlockLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);
}
