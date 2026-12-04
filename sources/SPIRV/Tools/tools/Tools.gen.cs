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

public unsafe partial class Tools : ITools, ITools.Static
{
    public partial class DllImport : ITools.Static
    {
        [NativeName("spvBinaryDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvBinaryDestroy")]
        public static extern void BinaryDestroy(BinaryT* binary);

        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BinaryDestroy(Ref<BinaryT> binary)
        {
            fixed (BinaryT* __dsl_binary = binary)
            {
                BinaryDestroy(__dsl_binary);
            }
        }

        [NativeName("spvBinaryParse")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvBinaryParse")]
        public static extern ResultT BinaryParse(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT BinaryParse(
            ContextTHandle context,
            Ref user_data,
            Ref<uint> words,
            nuint num_words,
            ParsedHeaderFnT parse_header,
            ParsedInstructionFnT parse_instruction,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (uint* __dsl_words = words)
            fixed (void* __dsl_user_data = user_data)
            {
                return (ResultT)BinaryParse(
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
        public static extern ResultT BinaryToText(
            ContextTHandle context,
            uint* binary,
            nuint word_count,
            uint options,
            TextT** text,
            DiagnosticT** diagnostic
        );

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT BinaryToText(
            ContextTHandle context,
            Ref<uint> binary,
            nuint word_count,
            uint options,
            Ref2D<TextT> text,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (TextT** __dsl_text = text)
            fixed (uint* __dsl_binary = binary)
            {
                return (ResultT)BinaryToText(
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
        public static extern ContextTHandle ContextCreate(TargetEnv env);

        [NativeName("spvContextDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvContextDestroy")]
        public static extern void ContextDestroy(ContextTHandle context);

        [NativeName("spvDiagnosticCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvDiagnosticCreate")]
        public static extern DiagnosticT* DiagnosticCreate(PositionT* position, sbyte* message);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<DiagnosticT> DiagnosticCreate(Ref<PositionT> position, Ref<sbyte> message)
        {
            fixed (sbyte* __dsl_message = message)
            fixed (PositionT* __dsl_position = position)
            {
                return (DiagnosticT*)DiagnosticCreate(__dsl_position, __dsl_message);
            }
        }

        [NativeName("spvDiagnosticDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvDiagnosticDestroy")]
        public static extern void DiagnosticDestroy(DiagnosticT* diagnostic);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DiagnosticDestroy(Ref<DiagnosticT> diagnostic)
        {
            fixed (DiagnosticT* __dsl_diagnostic = diagnostic)
            {
                DiagnosticDestroy(__dsl_diagnostic);
            }
        }

        [NativeName("spvDiagnosticPrint")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvDiagnosticPrint")]
        public static extern ResultT DiagnosticPrint(DiagnosticT* diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT DiagnosticPrint(Ref<DiagnosticT> diagnostic)
        {
            fixed (DiagnosticT* __dsl_diagnostic = diagnostic)
            {
                return (ResultT)DiagnosticPrint(__dsl_diagnostic);
            }
        }

        [NativeName("spvFuzzerOptionsCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvFuzzerOptionsCreate")]
        public static extern FuzzerOptionsTHandle FuzzerOptionsCreate();

        [NativeName("spvFuzzerOptionsDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvFuzzerOptionsDestroy")]
        public static extern void FuzzerOptionsDestroy(FuzzerOptionsTHandle options);

        [NativeName("spvFuzzerOptionsEnableAllPasses")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsEnableAllPasses"
        )]
        public static extern void FuzzerOptionsEnableAllPasses(FuzzerOptionsTHandle options);

        [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation"
        )]
        public static extern void FuzzerOptionsEnableFuzzerPassValidation(
            FuzzerOptionsTHandle options
        );

        [NativeName("spvFuzzerOptionsEnableReplayValidation")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsEnableReplayValidation"
        )]
        public static extern void FuzzerOptionsEnableReplayValidation(FuzzerOptionsTHandle options);

        [NativeName("spvFuzzerOptionsSetRandomSeed")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsSetRandomSeed"
        )]
        public static extern void FuzzerOptionsSetRandomSeed(
            FuzzerOptionsTHandle options,
            uint seed
        );

        [NativeName("spvFuzzerOptionsSetReplayRange")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsSetReplayRange"
        )]
        public static extern void FuzzerOptionsSetReplayRange(
            FuzzerOptionsTHandle options,
            int replay_range
        );

        [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit"
        )]
        public static extern void FuzzerOptionsSetShrinkerStepLimit(
            FuzzerOptionsTHandle options,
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
        public static MaybeBool<byte> OperandIsConcrete(OperandTypeT type) =>
            (MaybeBool<byte>)(byte)OperandIsConcreteRaw(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        public static MaybeBool<byte> OperandIsConcreteMask(OperandTypeT type) =>
            (MaybeBool<byte>)(byte)OperandIsConcreteMaskRaw(type);

        [NativeName("spvOperandIsConcreteMask")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOperandIsConcreteMask")]
        public static extern byte OperandIsConcreteMaskRaw(OperandTypeT type);

        [NativeName("spvOperandIsConcrete")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOperandIsConcrete")]
        public static extern byte OperandIsConcreteRaw(OperandTypeT type);

        [NativeName("spvOptimizerCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerCreate")]
        public static extern OptimizerTHandle OptimizerCreate(TargetEnv env);

        [NativeName("spvOptimizerDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerDestroy")]
        public static extern void OptimizerDestroy(OptimizerTHandle optimizer);

        [NativeName("spvOptimizerOptionsCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerOptionsCreate")]
        public static extern OptimizerOptionsTHandle OptimizerOptionsCreate();

        [NativeName("spvOptimizerOptionsDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerOptionsDestroy")]
        public static extern void OptimizerOptionsDestroy(OptimizerOptionsTHandle options);

        [NativeName("spvOptimizerOptionsSetMaxIdBound")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetMaxIdBound"
        )]
        public static extern void OptimizerOptionsSetMaxIdBound(
            OptimizerOptionsTHandle options,
            uint val
        );

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetPreserveBindings"
        )]
        public static extern void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsTHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        public static void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => OptimizerOptionsSetPreserveBindings(options, (byte)val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants"
        )]
        public static extern void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsTHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        public static void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => OptimizerOptionsSetPreserveSpecConstants(options, (byte)val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetRunValidator"
        )]
        public static extern void OptimizerOptionsSetRunValidator(
            OptimizerOptionsTHandle options,
            byte val
        );

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        public static void OptimizerOptionsSetRunValidator(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => OptimizerOptionsSetRunValidator(options, (byte)val);

        [NativeName("spvOptimizerOptionsSetValidatorOptions")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerOptionsSetValidatorOptions"
        )]
        public static extern void OptimizerOptionsSetValidatorOptions(
            OptimizerOptionsTHandle options,
            ValidatorOptionsTHandle val
        );

        [NativeName("spvOptimizerRegisterLegalizationPasses")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterLegalizationPasses"
        )]
        public static extern void OptimizerRegisterLegalizationPasses(OptimizerTHandle optimizer);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterPassesFromFlags"
        )]
        public static extern byte OptimizerRegisterPassesFromFlags(
            OptimizerTHandle optimizer,
            sbyte** flags,
            nuint flag_count
        );

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassesFromFlags(
            OptimizerTHandle optimizer,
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
            OptimizerTHandle optimizer,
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
            OptimizerTHandle optimizer,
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
            OptimizerTHandle optimizer,
            sbyte* flag
        );

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassFromFlag(
            OptimizerTHandle optimizer,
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
        public static extern void OptimizerRegisterPerformancePasses(OptimizerTHandle optimizer);

        [NativeName("spvOptimizerRegisterSizePasses")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvOptimizerRegisterSizePasses"
        )]
        public static extern void OptimizerRegisterSizePasses(OptimizerTHandle optimizer);

        [NativeName("spvOptimizerRun")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvOptimizerRun")]
        public static extern ResultT OptimizerRun(
            OptimizerTHandle optimizer,
            uint* binary,
            nuint word_count,
            BinaryT** optimized_binary,
            OptimizerOptionsTHandle options
        );

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT OptimizerRun(
            OptimizerTHandle optimizer,
            Ref<uint> binary,
            nuint word_count,
            Ref2D<BinaryT> optimized_binary,
            OptimizerOptionsTHandle options
        )
        {
            fixed (BinaryT** __dsl_optimized_binary = optimized_binary)
            fixed (uint* __dsl_binary = binary)
            {
                return (ResultT)OptimizerRun(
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
            OptimizerTHandle optimizer,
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
        public static extern ReducerOptionsTHandle ReducerOptionsCreate();

        [NativeName("spvReducerOptionsDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvReducerOptionsDestroy")]
        public static extern void ReducerOptionsDestroy(ReducerOptionsTHandle options);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvReducerOptionsSetFailOnValidationError"
        )]
        public static extern void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsTHandle options,
            byte fail_on_validation_error
        );

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        public static void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsTHandle options,
            MaybeBool<byte> fail_on_validation_error
        ) => ReducerOptionsSetFailOnValidationError(options, (byte)fail_on_validation_error);

        [NativeName("spvReducerOptionsSetStepLimit")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvReducerOptionsSetStepLimit"
        )]
        public static extern void ReducerOptionsSetStepLimit(
            ReducerOptionsTHandle options,
            uint step_limit
        );

        [NativeName("spvReducerOptionsSetTargetFunction")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvReducerOptionsSetTargetFunction"
        )]
        public static extern void ReducerOptionsSetTargetFunction(
            ReducerOptionsTHandle options,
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
        public static extern void TextDestroy(TextT* text);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TextDestroy(Ref<TextT> text)
        {
            fixed (TextT* __dsl_text = text)
            {
                TextDestroy(__dsl_text);
            }
        }

        [NativeName("spvTextToBinary")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvTextToBinary")]
        public static extern ResultT TextToBinary(
            ContextTHandle context,
            sbyte* text,
            nuint length,
            BinaryT** binary,
            DiagnosticT** diagnostic
        );

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT TextToBinary(
            ContextTHandle context,
            Ref<sbyte> text,
            nuint length,
            Ref2D<BinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (BinaryT** __dsl_binary = binary)
            fixed (sbyte* __dsl_text = text)
            {
                return (ResultT)TextToBinary(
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
        public static extern ResultT TextToBinaryWithOptions(
            ContextTHandle context,
            sbyte* text,
            nuint length,
            uint options,
            BinaryT** binary,
            DiagnosticT** diagnostic
        );

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT TextToBinaryWithOptions(
            ContextTHandle context,
            Ref<sbyte> text,
            nuint length,
            uint options,
            Ref2D<BinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (BinaryT** __dsl_binary = binary)
            fixed (sbyte* __dsl_text = text)
            {
                return (ResultT)TextToBinaryWithOptions(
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
        public static extern ResultT Validate(
            ContextTHandle context,
            ConstBinaryT* binary,
            DiagnosticT** diagnostic
        );

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT Validate(
            ContextTHandle context,
            Ref<ConstBinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (ConstBinaryT* __dsl_binary = binary)
            {
                return (ResultT)Validate(context, __dsl_binary, __dsl_diagnostic);
            }
        }

        [NativeName("spvValidateBinary")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidateBinary")]
        public static extern ResultT ValidateBinary(
            ContextTHandle context,
            uint* words,
            nuint num_words,
            DiagnosticT** diagnostic
        );

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT ValidateBinary(
            ContextTHandle context,
            Ref<uint> words,
            nuint num_words,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (uint* __dsl_words = words)
            {
                return (ResultT)ValidateBinary(context, __dsl_words, num_words, __dsl_diagnostic);
            }
        }

        [NativeName("spvValidateWithOptions")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidateWithOptions")]
        public static extern ResultT ValidateWithOptions(
            ContextTHandle context,
            ValidatorOptionsTHandle options,
            ConstBinaryT* binary,
            DiagnosticT** diagnostic
        );

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT ValidateWithOptions(
            ContextTHandle context,
            ValidatorOptionsTHandle options,
            Ref<ConstBinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (ConstBinaryT* __dsl_binary = binary)
            {
                return (ResultT)ValidateWithOptions(
                    context,
                    options,
                    __dsl_binary,
                    __dsl_diagnostic
                );
            }
        }

        [NativeName("spvValidatorOptionsCreate")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidatorOptionsCreate")]
        public static extern ValidatorOptionsTHandle ValidatorOptionsCreate();

        [NativeName("spvValidatorOptionsDestroy")]
        [DllImport("spirv-tools", ExactSpelling = true, EntryPoint = "spvValidatorOptionsDestroy")]
        public static extern void ValidatorOptionsDestroy(ValidatorOptionsTHandle options);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId"
        )]
        public static extern void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        public static void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetAllowLocalSizeId(options, (byte)val);

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        public static extern void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand"
        )]
        public static void ValidatorOptionsSetAllowOffsetTextureOperand(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetAllowOffsetTextureOperand(options, (byte)val);

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        public static extern void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise"
        )]
        public static void ValidatorOptionsSetAllowVulkan32BitBitwise(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetAllowVulkan32BitBitwise(options, (byte)val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization"
        )]
        public static extern void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        public static void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetBeforeHlslLegalization(options, (byte)val);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetFriendlyNames"
        )]
        public static extern void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        public static void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetFriendlyNames(options, (byte)val);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout"
        )]
        public static extern void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        public static void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetRelaxBlockLayout(options, (byte)val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer"
        )]
        public static extern void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        public static void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetRelaxLogicalPointer(options, (byte)val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct"
        )]
        public static extern void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        public static void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetRelaxStoreStruct(options, (byte)val);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetScalarBlockLayout"
        )]
        public static extern void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        public static void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetScalarBlockLayout(options, (byte)val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetSkipBlockLayout"
        )]
        public static extern void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        public static void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetSkipBlockLayout(options, (byte)val);

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        public static extern void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        public static void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetUniformBufferStandardLayout(options, (byte)val);

        [NativeName("spvValidatorOptionsSetUniversalLimit")]
        [DllImport(
            "spirv-tools",
            ExactSpelling = true,
            EntryPoint = "spvValidatorOptionsSetUniversalLimit"
        )]
        public static extern void ValidatorOptionsSetUniversalLimit(
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
            byte val
        );

        [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout"
        )]
        public static void ValidatorOptionsSetWorkgroupScalarBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => ValidatorOptionsSetWorkgroupScalarBlockLayout(options, (byte)val);
    }

    public partial class StaticWrapper<T> : ITools
        where T : ITools.Static
    {
        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void BinaryDestroy(BinaryT* binary) => T.BinaryDestroy(binary);

        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void BinaryDestroy(Ref<BinaryT> binary) => T.BinaryDestroy(binary);

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT BinaryParse(
            ContextTHandle context,
            void* user_data,
            uint* words,
            nuint num_words,
            ParsedHeaderFnT parse_header,
            ParsedInstructionFnT parse_instruction,
            DiagnosticT** diagnostic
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
        public ResultT BinaryParse(
            ContextTHandle context,
            Ref user_data,
            Ref<uint> words,
            nuint num_words,
            ParsedHeaderFnT parse_header,
            ParsedInstructionFnT parse_instruction,
            Ref2D<DiagnosticT> diagnostic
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
        public ResultT BinaryToText(
            ContextTHandle context,
            uint* binary,
            nuint word_count,
            uint options,
            TextT** text,
            DiagnosticT** diagnostic
        ) => T.BinaryToText(context, binary, word_count, options, text, diagnostic);

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT BinaryToText(
            ContextTHandle context,
            Ref<uint> binary,
            nuint word_count,
            uint options,
            Ref2D<TextT> text,
            Ref2D<DiagnosticT> diagnostic
        ) => T.BinaryToText(context, binary, word_count, options, text, diagnostic);

        [NativeName("spvContextCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ContextTHandle ContextCreate(TargetEnv env) => T.ContextCreate(env);

        [NativeName("spvContextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ContextDestroy(ContextTHandle context) => T.ContextDestroy(context);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public DiagnosticT* DiagnosticCreate(PositionT* position, sbyte* message) =>
            T.DiagnosticCreate(position, message);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Ptr<DiagnosticT> DiagnosticCreate(Ref<PositionT> position, Ref<sbyte> message) =>
            T.DiagnosticCreate(position, message);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DiagnosticDestroy(DiagnosticT* diagnostic) => T.DiagnosticDestroy(diagnostic);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DiagnosticDestroy(Ref<DiagnosticT> diagnostic) =>
            T.DiagnosticDestroy(diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT DiagnosticPrint(DiagnosticT* diagnostic) => T.DiagnosticPrint(diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT DiagnosticPrint(Ref<DiagnosticT> diagnostic) =>
            T.DiagnosticPrint(diagnostic);

        [NativeName("spvFuzzerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public FuzzerOptionsTHandle FuzzerOptionsCreate() => T.FuzzerOptionsCreate();

        [NativeName("spvFuzzerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsDestroy(FuzzerOptionsTHandle options) =>
            T.FuzzerOptionsDestroy(options);

        [NativeName("spvFuzzerOptionsEnableAllPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsEnableAllPasses(FuzzerOptionsTHandle options) =>
            T.FuzzerOptionsEnableAllPasses(options);

        [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsTHandle options) =>
            T.FuzzerOptionsEnableFuzzerPassValidation(options);

        [NativeName("spvFuzzerOptionsEnableReplayValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsEnableReplayValidation(FuzzerOptionsTHandle options) =>
            T.FuzzerOptionsEnableReplayValidation(options);

        [NativeName("spvFuzzerOptionsSetRandomSeed")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsSetRandomSeed(FuzzerOptionsTHandle options, uint seed) =>
            T.FuzzerOptionsSetRandomSeed(options, seed);

        [NativeName("spvFuzzerOptionsSetReplayRange")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsSetReplayRange(FuzzerOptionsTHandle options, int replay_range) =>
            T.FuzzerOptionsSetReplayRange(options, replay_range);

        [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FuzzerOptionsSetShrinkerStepLimit(
            FuzzerOptionsTHandle options,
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
        public MaybeBool<byte> OperandIsConcrete(OperandTypeT type) => T.OperandIsConcrete(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> OperandIsConcreteMask(OperandTypeT type) =>
            T.OperandIsConcreteMask(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte OperandIsConcreteMaskRaw(OperandTypeT type) => T.OperandIsConcreteMaskRaw(type);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte OperandIsConcreteRaw(OperandTypeT type) => T.OperandIsConcreteRaw(type);

        [NativeName("spvOptimizerCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public OptimizerTHandle OptimizerCreate(TargetEnv env) => T.OptimizerCreate(env);

        [NativeName("spvOptimizerDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerDestroy(OptimizerTHandle optimizer) => T.OptimizerDestroy(optimizer);

        [NativeName("spvOptimizerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public OptimizerOptionsTHandle OptimizerOptionsCreate() => T.OptimizerOptionsCreate();

        [NativeName("spvOptimizerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsDestroy(OptimizerOptionsTHandle options) =>
            T.OptimizerOptionsDestroy(options);

        [NativeName("spvOptimizerOptionsSetMaxIdBound")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetMaxIdBound(OptimizerOptionsTHandle options, uint val) =>
            T.OptimizerOptionsSetMaxIdBound(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsTHandle options,
            byte val
        ) => T.OptimizerOptionsSetPreserveBindings(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.OptimizerOptionsSetPreserveBindings(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsTHandle options,
            byte val
        ) => T.OptimizerOptionsSetPreserveSpecConstants(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.OptimizerOptionsSetPreserveSpecConstants(options, val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetRunValidator(OptimizerOptionsTHandle options, byte val) =>
            T.OptimizerOptionsSetRunValidator(options, val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetRunValidator(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.OptimizerOptionsSetRunValidator(options, val);

        [NativeName("spvOptimizerOptionsSetValidatorOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerOptionsSetValidatorOptions(
            OptimizerOptionsTHandle options,
            ValidatorOptionsTHandle val
        ) => T.OptimizerOptionsSetValidatorOptions(options, val);

        [NativeName("spvOptimizerRegisterLegalizationPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerRegisterLegalizationPasses(OptimizerTHandle optimizer) =>
            T.OptimizerRegisterLegalizationPasses(optimizer);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public byte OptimizerRegisterPassesFromFlags(
            OptimizerTHandle optimizer,
            sbyte** flags,
            nuint flag_count
        ) => T.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> OptimizerRegisterPassesFromFlags(
            OptimizerTHandle optimizer,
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
            OptimizerTHandle optimizer,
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
            OptimizerTHandle optimizer,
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
        public byte OptimizerRegisterPassFromFlag(OptimizerTHandle optimizer, sbyte* flag) =>
            T.OptimizerRegisterPassFromFlag(optimizer, flag);

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<byte> OptimizerRegisterPassFromFlag(
            OptimizerTHandle optimizer,
            Ref<sbyte> flag
        ) => T.OptimizerRegisterPassFromFlag(optimizer, flag);

        [NativeName("spvOptimizerRegisterPerformancePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerRegisterPerformancePasses(OptimizerTHandle optimizer) =>
            T.OptimizerRegisterPerformancePasses(optimizer);

        [NativeName("spvOptimizerRegisterSizePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerRegisterSizePasses(OptimizerTHandle optimizer) =>
            T.OptimizerRegisterSizePasses(optimizer);

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT OptimizerRun(
            OptimizerTHandle optimizer,
            uint* binary,
            nuint word_count,
            BinaryT** optimized_binary,
            OptimizerOptionsTHandle options
        ) => T.OptimizerRun(optimizer, binary, word_count, optimized_binary, options);

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT OptimizerRun(
            OptimizerTHandle optimizer,
            Ref<uint> binary,
            nuint word_count,
            Ref2D<BinaryT> optimized_binary,
            OptimizerOptionsTHandle options
        ) => T.OptimizerRun(optimizer, binary, word_count, optimized_binary, options);

        [NativeName("spvOptimizerSetMessageConsumer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void OptimizerSetMessageConsumer(
            OptimizerTHandle optimizer,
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
        public ReducerOptionsTHandle ReducerOptionsCreate() => T.ReducerOptionsCreate();

        [NativeName("spvReducerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsDestroy(ReducerOptionsTHandle options) =>
            T.ReducerOptionsDestroy(options);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsTHandle options,
            byte fail_on_validation_error
        ) => T.ReducerOptionsSetFailOnValidationError(options, fail_on_validation_error);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsTHandle options,
            MaybeBool<byte> fail_on_validation_error
        ) => T.ReducerOptionsSetFailOnValidationError(options, fail_on_validation_error);

        [NativeName("spvReducerOptionsSetStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsSetStepLimit(ReducerOptionsTHandle options, uint step_limit) =>
            T.ReducerOptionsSetStepLimit(options, step_limit);

        [NativeName("spvReducerOptionsSetTargetFunction")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ReducerOptionsSetTargetFunction(
            ReducerOptionsTHandle options,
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
        public void TextDestroy(TextT* text) => T.TextDestroy(text);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void TextDestroy(Ref<TextT> text) => T.TextDestroy(text);

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT TextToBinary(
            ContextTHandle context,
            sbyte* text,
            nuint length,
            BinaryT** binary,
            DiagnosticT** diagnostic
        ) => T.TextToBinary(context, text, length, binary, diagnostic);

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT TextToBinary(
            ContextTHandle context,
            Ref<sbyte> text,
            nuint length,
            Ref2D<BinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        ) => T.TextToBinary(context, text, length, binary, diagnostic);

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT TextToBinaryWithOptions(
            ContextTHandle context,
            sbyte* text,
            nuint length,
            uint options,
            BinaryT** binary,
            DiagnosticT** diagnostic
        ) => T.TextToBinaryWithOptions(context, text, length, options, binary, diagnostic);

        [NativeName("spvTextToBinaryWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT TextToBinaryWithOptions(
            ContextTHandle context,
            Ref<sbyte> text,
            nuint length,
            uint options,
            Ref2D<BinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        ) => T.TextToBinaryWithOptions(context, text, length, options, binary, diagnostic);

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT Validate(
            ContextTHandle context,
            ConstBinaryT* binary,
            DiagnosticT** diagnostic
        ) => T.Validate(context, binary, diagnostic);

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT Validate(
            ContextTHandle context,
            Ref<ConstBinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        ) => T.Validate(context, binary, diagnostic);

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT ValidateBinary(
            ContextTHandle context,
            uint* words,
            nuint num_words,
            DiagnosticT** diagnostic
        ) => T.ValidateBinary(context, words, num_words, diagnostic);

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT ValidateBinary(
            ContextTHandle context,
            Ref<uint> words,
            nuint num_words,
            Ref2D<DiagnosticT> diagnostic
        ) => T.ValidateBinary(context, words, num_words, diagnostic);

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT ValidateWithOptions(
            ContextTHandle context,
            ValidatorOptionsTHandle options,
            ConstBinaryT* binary,
            DiagnosticT** diagnostic
        ) => T.ValidateWithOptions(context, options, binary, diagnostic);

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ResultT ValidateWithOptions(
            ContextTHandle context,
            ValidatorOptionsTHandle options,
            Ref<ConstBinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        ) => T.ValidateWithOptions(context, options, binary, diagnostic);

        [NativeName("spvValidatorOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public ValidatorOptionsTHandle ValidatorOptionsCreate() => T.ValidatorOptionsCreate();

        [NativeName("spvValidatorOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsDestroy(ValidatorOptionsTHandle options) =>
            T.ValidatorOptionsDestroy(options);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsTHandle options,
            byte val
        ) => T.ValidatorOptionsSetAllowLocalSizeId(options, val);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsTHandle options,
            byte val
        ) => T.ValidatorOptionsSetBeforeHlslLegalization(options, val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetBeforeHlslLegalization(options, val);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetFriendlyNames(ValidatorOptionsTHandle options, byte val) =>
            T.ValidatorOptionsSetFriendlyNames(options, val);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetFriendlyNames(options, val);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        ) => T.ValidatorOptionsSetRelaxBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetRelaxBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsTHandle options,
            byte val
        ) => T.ValidatorOptionsSetRelaxLogicalPointer(options, val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetRelaxLogicalPointer(options, val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsTHandle options,
            byte val
        ) => T.ValidatorOptionsSetRelaxStoreStruct(options, val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetRelaxStoreStruct(options, val);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        ) => T.ValidatorOptionsSetScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetSkipBlockLayout(ValidatorOptionsTHandle options, byte val) =>
            T.ValidatorOptionsSetSkipBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetSkipBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => T.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

        [NativeName("spvValidatorOptionsSetUniversalLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ValidatorOptionsSetUniversalLimit(
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
        public static void BinaryDestroy(BinaryT* binary) =>
            Underlying.Value!.BinaryDestroy(binary);

        [NativeName("spvBinaryDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BinaryDestroy(Ref<BinaryT> binary)
        {
            fixed (BinaryT* __dsl_binary = binary)
            {
                BinaryDestroy(__dsl_binary);
            }
        }

        [NativeName("spvBinaryParse")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT BinaryParse(
            ContextTHandle context,
            void* user_data,
            uint* words,
            nuint num_words,
            ParsedHeaderFnT parse_header,
            ParsedInstructionFnT parse_instruction,
            DiagnosticT** diagnostic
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
        public static ResultT BinaryParse(
            ContextTHandle context,
            Ref user_data,
            Ref<uint> words,
            nuint num_words,
            ParsedHeaderFnT parse_header,
            ParsedInstructionFnT parse_instruction,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (uint* __dsl_words = words)
            fixed (void* __dsl_user_data = user_data)
            {
                return (ResultT)BinaryParse(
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
        public static ResultT BinaryToText(
            ContextTHandle context,
            uint* binary,
            nuint word_count,
            uint options,
            TextT** text,
            DiagnosticT** diagnostic
        ) => Underlying.Value!.BinaryToText(context, binary, word_count, options, text, diagnostic);

        [NativeName("spvBinaryToText")]
        [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT BinaryToText(
            ContextTHandle context,
            Ref<uint> binary,
            nuint word_count,
            uint options,
            Ref2D<TextT> text,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (TextT** __dsl_text = text)
            fixed (uint* __dsl_binary = binary)
            {
                return (ResultT)BinaryToText(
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
        public static ContextTHandle ContextCreate(TargetEnv env) =>
            Underlying.Value!.ContextCreate(env);

        [NativeName("spvContextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ContextDestroy(ContextTHandle context) =>
            Underlying.Value!.ContextDestroy(context);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static DiagnosticT* DiagnosticCreate(PositionT* position, sbyte* message) =>
            Underlying.Value!.DiagnosticCreate(position, message);

        [NativeName("spvDiagnosticCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Ptr<DiagnosticT> DiagnosticCreate(Ref<PositionT> position, Ref<sbyte> message)
        {
            fixed (sbyte* __dsl_message = message)
            fixed (PositionT* __dsl_position = position)
            {
                return (DiagnosticT*)DiagnosticCreate(__dsl_position, __dsl_message);
            }
        }

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DiagnosticDestroy(DiagnosticT* diagnostic) =>
            Underlying.Value!.DiagnosticDestroy(diagnostic);

        [NativeName("spvDiagnosticDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DiagnosticDestroy(Ref<DiagnosticT> diagnostic)
        {
            fixed (DiagnosticT* __dsl_diagnostic = diagnostic)
            {
                DiagnosticDestroy(__dsl_diagnostic);
            }
        }

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT DiagnosticPrint(DiagnosticT* diagnostic) =>
            Underlying.Value!.DiagnosticPrint(diagnostic);

        [NativeName("spvDiagnosticPrint")]
        [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT DiagnosticPrint(Ref<DiagnosticT> diagnostic)
        {
            fixed (DiagnosticT* __dsl_diagnostic = diagnostic)
            {
                return (ResultT)DiagnosticPrint(__dsl_diagnostic);
            }
        }

        [NativeName("spvFuzzerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static FuzzerOptionsTHandle FuzzerOptionsCreate() =>
            Underlying.Value!.FuzzerOptionsCreate();

        [NativeName("spvFuzzerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsDestroy(FuzzerOptionsTHandle options) =>
            Underlying.Value!.FuzzerOptionsDestroy(options);

        [NativeName("spvFuzzerOptionsEnableAllPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsEnableAllPasses(FuzzerOptionsTHandle options) =>
            Underlying.Value!.FuzzerOptionsEnableAllPasses(options);

        [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsTHandle options) =>
            Underlying.Value!.FuzzerOptionsEnableFuzzerPassValidation(options);

        [NativeName("spvFuzzerOptionsEnableReplayValidation")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsEnableReplayValidation(FuzzerOptionsTHandle options) =>
            Underlying.Value!.FuzzerOptionsEnableReplayValidation(options);

        [NativeName("spvFuzzerOptionsSetRandomSeed")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsSetRandomSeed(FuzzerOptionsTHandle options, uint seed) =>
            Underlying.Value!.FuzzerOptionsSetRandomSeed(options, seed);

        [NativeName("spvFuzzerOptionsSetReplayRange")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsSetReplayRange(
            FuzzerOptionsTHandle options,
            int replay_range
        ) => Underlying.Value!.FuzzerOptionsSetReplayRange(options, replay_range);

        [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FuzzerOptionsSetShrinkerStepLimit(
            FuzzerOptionsTHandle options,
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
        public static MaybeBool<byte> OperandIsConcrete(OperandTypeT type) =>
            Underlying.Value!.OperandIsConcrete(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OperandIsConcreteMask(OperandTypeT type) =>
            Underlying.Value!.OperandIsConcreteMask(type);

        [NativeName("spvOperandIsConcreteMask")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte OperandIsConcreteMaskRaw(OperandTypeT type) =>
            Underlying.Value!.OperandIsConcreteMaskRaw(type);

        [NativeName("spvOperandIsConcrete")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte OperandIsConcreteRaw(OperandTypeT type) =>
            Underlying.Value!.OperandIsConcreteRaw(type);

        [NativeName("spvOptimizerCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static OptimizerTHandle OptimizerCreate(TargetEnv env) =>
            Underlying.Value!.OptimizerCreate(env);

        [NativeName("spvOptimizerDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerDestroy(OptimizerTHandle optimizer) =>
            Underlying.Value!.OptimizerDestroy(optimizer);

        [NativeName("spvOptimizerOptionsCreate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static OptimizerOptionsTHandle OptimizerOptionsCreate() =>
            Underlying.Value!.OptimizerOptionsCreate();

        [NativeName("spvOptimizerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsDestroy(OptimizerOptionsTHandle options) =>
            Underlying.Value!.OptimizerOptionsDestroy(options);

        [NativeName("spvOptimizerOptionsSetMaxIdBound")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetMaxIdBound(
            OptimizerOptionsTHandle options,
            uint val
        ) => Underlying.Value!.OptimizerOptionsSetMaxIdBound(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsTHandle options,
            byte val
        ) => Underlying.Value!.OptimizerOptionsSetPreserveBindings(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveBindings")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetPreserveBindings(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.OptimizerOptionsSetPreserveBindings(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsTHandle options,
            byte val
        ) => Underlying.Value!.OptimizerOptionsSetPreserveSpecConstants(options, val);

        [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetPreserveSpecConstants(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.OptimizerOptionsSetPreserveSpecConstants(options, val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetRunValidator(
            OptimizerOptionsTHandle options,
            byte val
        ) => Underlying.Value!.OptimizerOptionsSetRunValidator(options, val);

        [NativeName("spvOptimizerOptionsSetRunValidator")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetRunValidator(
            OptimizerOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.OptimizerOptionsSetRunValidator(options, val);

        [NativeName("spvOptimizerOptionsSetValidatorOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerOptionsSetValidatorOptions(
            OptimizerOptionsTHandle options,
            ValidatorOptionsTHandle val
        ) => Underlying.Value!.OptimizerOptionsSetValidatorOptions(options, val);

        [NativeName("spvOptimizerRegisterLegalizationPasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerRegisterLegalizationPasses(OptimizerTHandle optimizer) =>
            Underlying.Value!.OptimizerRegisterLegalizationPasses(optimizer);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static byte OptimizerRegisterPassesFromFlags(
            OptimizerTHandle optimizer,
            sbyte** flags,
            nuint flag_count
        ) => Underlying.Value!.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

        [NativeName("spvOptimizerRegisterPassesFromFlags")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassesFromFlags(
            OptimizerTHandle optimizer,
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
            OptimizerTHandle optimizer,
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
            OptimizerTHandle optimizer,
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
        public static byte OptimizerRegisterPassFromFlag(OptimizerTHandle optimizer, sbyte* flag) =>
            Underlying.Value!.OptimizerRegisterPassFromFlag(optimizer, flag);

        [NativeName("spvOptimizerRegisterPassFromFlag")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<byte> OptimizerRegisterPassFromFlag(
            OptimizerTHandle optimizer,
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
        public static void OptimizerRegisterPerformancePasses(OptimizerTHandle optimizer) =>
            Underlying.Value!.OptimizerRegisterPerformancePasses(optimizer);

        [NativeName("spvOptimizerRegisterSizePasses")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void OptimizerRegisterSizePasses(OptimizerTHandle optimizer) =>
            Underlying.Value!.OptimizerRegisterSizePasses(optimizer);

        [NativeName("spvOptimizerRun")]
        [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT OptimizerRun(
            OptimizerTHandle optimizer,
            uint* binary,
            nuint word_count,
            BinaryT** optimized_binary,
            OptimizerOptionsTHandle options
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
        public static ResultT OptimizerRun(
            OptimizerTHandle optimizer,
            Ref<uint> binary,
            nuint word_count,
            Ref2D<BinaryT> optimized_binary,
            OptimizerOptionsTHandle options
        )
        {
            fixed (BinaryT** __dsl_optimized_binary = optimized_binary)
            fixed (uint* __dsl_binary = binary)
            {
                return (ResultT)OptimizerRun(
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
            OptimizerTHandle optimizer,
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
        public static ReducerOptionsTHandle ReducerOptionsCreate() =>
            Underlying.Value!.ReducerOptionsCreate();

        [NativeName("spvReducerOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReducerOptionsDestroy(ReducerOptionsTHandle options) =>
            Underlying.Value!.ReducerOptionsDestroy(options);

        [NativeName("spvReducerOptionsSetFailOnValidationError")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReducerOptionsSetFailOnValidationError(
            ReducerOptionsTHandle options,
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
            ReducerOptionsTHandle options,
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
            ReducerOptionsTHandle options,
            uint step_limit
        ) => Underlying.Value!.ReducerOptionsSetStepLimit(options, step_limit);

        [NativeName("spvReducerOptionsSetTargetFunction")]
        [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ReducerOptionsSetTargetFunction(
            ReducerOptionsTHandle options,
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
        public static void TextDestroy(TextT* text) => Underlying.Value!.TextDestroy(text);

        [NativeName("spvTextDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void TextDestroy(Ref<TextT> text)
        {
            fixed (TextT* __dsl_text = text)
            {
                TextDestroy(__dsl_text);
            }
        }

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT TextToBinary(
            ContextTHandle context,
            sbyte* text,
            nuint length,
            BinaryT** binary,
            DiagnosticT** diagnostic
        ) => Underlying.Value!.TextToBinary(context, text, length, binary, diagnostic);

        [NativeName("spvTextToBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT TextToBinary(
            ContextTHandle context,
            Ref<sbyte> text,
            nuint length,
            Ref2D<BinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (BinaryT** __dsl_binary = binary)
            fixed (sbyte* __dsl_text = text)
            {
                return (ResultT)TextToBinary(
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
        public static ResultT TextToBinaryWithOptions(
            ContextTHandle context,
            sbyte* text,
            nuint length,
            uint options,
            BinaryT** binary,
            DiagnosticT** diagnostic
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
        public static ResultT TextToBinaryWithOptions(
            ContextTHandle context,
            Ref<sbyte> text,
            nuint length,
            uint options,
            Ref2D<BinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (BinaryT** __dsl_binary = binary)
            fixed (sbyte* __dsl_text = text)
            {
                return (ResultT)TextToBinaryWithOptions(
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
        public static ResultT Validate(
            ContextTHandle context,
            ConstBinaryT* binary,
            DiagnosticT** diagnostic
        ) => Underlying.Value!.Validate(context, binary, diagnostic);

        [NativeName("spvValidate")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT Validate(
            ContextTHandle context,
            Ref<ConstBinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (ConstBinaryT* __dsl_binary = binary)
            {
                return (ResultT)Validate(context, __dsl_binary, __dsl_diagnostic);
            }
        }

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT ValidateBinary(
            ContextTHandle context,
            uint* words,
            nuint num_words,
            DiagnosticT** diagnostic
        ) => Underlying.Value!.ValidateBinary(context, words, num_words, diagnostic);

        [NativeName("spvValidateBinary")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT ValidateBinary(
            ContextTHandle context,
            Ref<uint> words,
            nuint num_words,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (uint* __dsl_words = words)
            {
                return (ResultT)ValidateBinary(context, __dsl_words, num_words, __dsl_diagnostic);
            }
        }

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT ValidateWithOptions(
            ContextTHandle context,
            ValidatorOptionsTHandle options,
            ConstBinaryT* binary,
            DiagnosticT** diagnostic
        ) => Underlying.Value!.ValidateWithOptions(context, options, binary, diagnostic);

        [NativeName("spvValidateWithOptions")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static ResultT ValidateWithOptions(
            ContextTHandle context,
            ValidatorOptionsTHandle options,
            Ref<ConstBinaryT> binary,
            Ref2D<DiagnosticT> diagnostic
        )
        {
            fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
            fixed (ConstBinaryT* __dsl_binary = binary)
            {
                return (ResultT)ValidateWithOptions(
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
        public static ValidatorOptionsTHandle ValidatorOptionsCreate() =>
            Underlying.Value!.ValidatorOptionsCreate();

        [NativeName("spvValidatorOptionsDestroy")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsDestroy(ValidatorOptionsTHandle options) =>
            Underlying.Value!.ValidatorOptionsDestroy(options);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsTHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetAllowLocalSizeId(options, val);

        [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetAllowLocalSizeId(
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsTHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetBeforeHlslLegalization(options, val);

        [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetBeforeHlslLegalization(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetBeforeHlslLegalization(options, val);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsTHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetFriendlyNames(options, val);

        [NativeName("spvValidatorOptionsSetFriendlyNames")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetFriendlyNames(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetFriendlyNames(options, val);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsTHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxLogicalPointer(options, val);

        [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxLogicalPointer(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxLogicalPointer(options, val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsTHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxStoreStruct(options, val);

        [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetRelaxStoreStruct(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetRelaxStoreStruct(options, val);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetScalarBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetScalarBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsTHandle options,
            byte val
        ) => Underlying.Value!.ValidatorOptionsSetSkipBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetSkipBlockLayout(
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetSkipBlockLayout(options, val);

        [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
        [NativeFunction(
            "spirv-tools",
            EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
        )]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetUniformBufferStandardLayout(
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

        [NativeName("spvValidatorOptionsSetUniversalLimit")]
        [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ValidatorOptionsSetUniversalLimit(
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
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
            ValidatorOptionsTHandle options,
            MaybeBool<byte> val
        ) => Underlying.Value!.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);
    }

    [NativeName("kDefaultMaxIdBound")]
    public const uint KDefaultMaxIdBound = 0x3FFFFF;

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.BinaryDestroy(BinaryT* binary) =>
        (
            (delegate* unmanaged<BinaryT*, void>)(
                _slots[0] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[0] = nativeContext.LoadFunction("spvBinaryDestroy", "spirv-tools")
            )
        )(binary);

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void BinaryDestroy(BinaryT* binary) => DllImport.BinaryDestroy(binary);

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.BinaryDestroy(Ref<BinaryT> binary)
    {
        fixed (BinaryT* __dsl_binary = binary)
        {
            ((ITools)this).BinaryDestroy(__dsl_binary);
        }
    }

    [NativeName("spvBinaryDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void BinaryDestroy(Ref<BinaryT> binary) => DllImport.BinaryDestroy(binary);

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.BinaryParse(
        ContextTHandle context,
        void* user_data,
        uint* words,
        nuint num_words,
        ParsedHeaderFnT parse_header,
        ParsedInstructionFnT parse_instruction,
        DiagnosticT** diagnostic
    ) =>
        (
            (delegate* unmanaged<
                ContextTHandle,
                void*,
                uint*,
                nuint,
                ParsedHeaderFnT,
                ParsedInstructionFnT,
                DiagnosticT**,
                ResultT>)(
                _slots[1] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[1] = nativeContext.LoadFunction("spvBinaryParse", "spirv-tools")
            )
        )(context, user_data, words, num_words, parse_header, parse_instruction, diagnostic);

    [NativeName("spvBinaryParse")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryParse")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT BinaryParse(
        ContextTHandle context,
        void* user_data,
        uint* words,
        nuint num_words,
        ParsedHeaderFnT parse_header,
        ParsedInstructionFnT parse_instruction,
        DiagnosticT** diagnostic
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
    ResultT ITools.BinaryParse(
        ContextTHandle context,
        Ref user_data,
        Ref<uint> words,
        nuint num_words,
        ParsedHeaderFnT parse_header,
        ParsedInstructionFnT parse_instruction,
        Ref2D<DiagnosticT> diagnostic
    )
    {
        fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
        fixed (uint* __dsl_words = words)
        fixed (void* __dsl_user_data = user_data)
        {
            return (ResultT)
                ((ITools)this).BinaryParse(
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
    public static ResultT BinaryParse(
        ContextTHandle context,
        Ref user_data,
        Ref<uint> words,
        nuint num_words,
        ParsedHeaderFnT parse_header,
        ParsedInstructionFnT parse_instruction,
        Ref2D<DiagnosticT> diagnostic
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
    ResultT ITools.BinaryToText(
        ContextTHandle context,
        uint* binary,
        nuint word_count,
        uint options,
        TextT** text,
        DiagnosticT** diagnostic
    ) =>
        (
            (delegate* unmanaged<
                ContextTHandle,
                uint*,
                nuint,
                uint,
                TextT**,
                DiagnosticT**,
                ResultT>)(
                _slots[2] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[2] = nativeContext.LoadFunction("spvBinaryToText", "spirv-tools")
            )
        )(context, binary, word_count, options, text, diagnostic);

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT BinaryToText(
        ContextTHandle context,
        uint* binary,
        nuint word_count,
        uint options,
        TextT** text,
        DiagnosticT** diagnostic
    ) => DllImport.BinaryToText(context, binary, word_count, options, text, diagnostic);

    [NativeName("spvBinaryToText")]
    [NativeFunction("spirv-tools", EntryPoint = "spvBinaryToText")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.BinaryToText(
        ContextTHandle context,
        Ref<uint> binary,
        nuint word_count,
        uint options,
        Ref2D<TextT> text,
        Ref2D<DiagnosticT> diagnostic
    )
    {
        fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
        fixed (TextT** __dsl_text = text)
        fixed (uint* __dsl_binary = binary)
        {
            return (ResultT)
                ((ITools)this).BinaryToText(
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
    public static ResultT BinaryToText(
        ContextTHandle context,
        Ref<uint> binary,
        nuint word_count,
        uint options,
        Ref2D<TextT> text,
        Ref2D<DiagnosticT> diagnostic
    ) => DllImport.BinaryToText(context, binary, word_count, options, text, diagnostic);

    [NativeName("spvContextCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ContextTHandle ITools.ContextCreate(TargetEnv env) =>
        (
            (delegate* unmanaged<TargetEnv, ContextTHandle>)(
                _slots[3] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[3] = nativeContext.LoadFunction("spvContextCreate", "spirv-tools")
            )
        )(env);

    [NativeName("spvContextCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ContextTHandle ContextCreate(TargetEnv env) => DllImport.ContextCreate(env);

    [NativeName("spvContextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ContextDestroy(ContextTHandle context) =>
        (
            (delegate* unmanaged<ContextTHandle, void>)(
                _slots[4] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[4] = nativeContext.LoadFunction("spvContextDestroy", "spirv-tools")
            )
        )(context);

    [NativeName("spvContextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvContextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ContextDestroy(ContextTHandle context) => DllImport.ContextDestroy(context);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    DiagnosticT* ITools.DiagnosticCreate(PositionT* position, sbyte* message) =>
        (
            (delegate* unmanaged<PositionT*, sbyte*, DiagnosticT*>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction("spvDiagnosticCreate", "spirv-tools")
            )
        )(position, message);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static DiagnosticT* DiagnosticCreate(PositionT* position, sbyte* message) =>
        DllImport.DiagnosticCreate(position, message);

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<DiagnosticT> ITools.DiagnosticCreate(Ref<PositionT> position, Ref<sbyte> message)
    {
        fixed (sbyte* __dsl_message = message)
        fixed (PositionT* __dsl_position = position)
        {
            return (DiagnosticT*)((ITools)this).DiagnosticCreate(__dsl_position, __dsl_message);
        }
    }

    [NativeName("spvDiagnosticCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<DiagnosticT> DiagnosticCreate(Ref<PositionT> position, Ref<sbyte> message) =>
        DllImport.DiagnosticCreate(position, message);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.DiagnosticDestroy(DiagnosticT* diagnostic) =>
        (
            (delegate* unmanaged<DiagnosticT*, void>)(
                _slots[6] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[6] = nativeContext.LoadFunction("spvDiagnosticDestroy", "spirv-tools")
            )
        )(diagnostic);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DiagnosticDestroy(DiagnosticT* diagnostic) =>
        DllImport.DiagnosticDestroy(diagnostic);

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.DiagnosticDestroy(Ref<DiagnosticT> diagnostic)
    {
        fixed (DiagnosticT* __dsl_diagnostic = diagnostic)
        {
            ((ITools)this).DiagnosticDestroy(__dsl_diagnostic);
        }
    }

    [NativeName("spvDiagnosticDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DiagnosticDestroy(Ref<DiagnosticT> diagnostic) =>
        DllImport.DiagnosticDestroy(diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.DiagnosticPrint(DiagnosticT* diagnostic) =>
        (
            (delegate* unmanaged<DiagnosticT*, ResultT>)(
                _slots[7] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[7] = nativeContext.LoadFunction("spvDiagnosticPrint", "spirv-tools")
            )
        )(diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT DiagnosticPrint(DiagnosticT* diagnostic) =>
        DllImport.DiagnosticPrint(diagnostic);

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.DiagnosticPrint(Ref<DiagnosticT> diagnostic)
    {
        fixed (DiagnosticT* __dsl_diagnostic = diagnostic)
        {
            return (ResultT)((ITools)this).DiagnosticPrint(__dsl_diagnostic);
        }
    }

    [NativeName("spvDiagnosticPrint")]
    [NativeFunction("spirv-tools", EntryPoint = "spvDiagnosticPrint")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT DiagnosticPrint(Ref<DiagnosticT> diagnostic) =>
        DllImport.DiagnosticPrint(diagnostic);

    [NativeName("spvFuzzerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    FuzzerOptionsTHandle ITools.FuzzerOptionsCreate() =>
        (
            (delegate* unmanaged<FuzzerOptionsTHandle>)(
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
    public static FuzzerOptionsTHandle FuzzerOptionsCreate() => DllImport.FuzzerOptionsCreate();

    [NativeName("spvFuzzerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.FuzzerOptionsDestroy(FuzzerOptionsTHandle options) =>
        (
            (delegate* unmanaged<FuzzerOptionsTHandle, void>)(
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
    public static void FuzzerOptionsDestroy(FuzzerOptionsTHandle options) =>
        DllImport.FuzzerOptionsDestroy(options);

    [NativeName("spvFuzzerOptionsEnableAllPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableAllPasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.FuzzerOptionsEnableAllPasses(FuzzerOptionsTHandle options) =>
        (
            (delegate* unmanaged<FuzzerOptionsTHandle, void>)(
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
    public static void FuzzerOptionsEnableAllPasses(FuzzerOptionsTHandle options) =>
        DllImport.FuzzerOptionsEnableAllPasses(options);

    [NativeName("spvFuzzerOptionsEnableFuzzerPassValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableFuzzerPassValidation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsTHandle options) =>
        (
            (delegate* unmanaged<FuzzerOptionsTHandle, void>)(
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
    public static void FuzzerOptionsEnableFuzzerPassValidation(FuzzerOptionsTHandle options) =>
        DllImport.FuzzerOptionsEnableFuzzerPassValidation(options);

    [NativeName("spvFuzzerOptionsEnableReplayValidation")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsEnableReplayValidation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.FuzzerOptionsEnableReplayValidation(FuzzerOptionsTHandle options) =>
        (
            (delegate* unmanaged<FuzzerOptionsTHandle, void>)(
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
    public static void FuzzerOptionsEnableReplayValidation(FuzzerOptionsTHandle options) =>
        DllImport.FuzzerOptionsEnableReplayValidation(options);

    [NativeName("spvFuzzerOptionsSetRandomSeed")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetRandomSeed")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.FuzzerOptionsSetRandomSeed(FuzzerOptionsTHandle options, uint seed) =>
        (
            (delegate* unmanaged<FuzzerOptionsTHandle, uint, void>)(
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
    public static void FuzzerOptionsSetRandomSeed(FuzzerOptionsTHandle options, uint seed) =>
        DllImport.FuzzerOptionsSetRandomSeed(options, seed);

    [NativeName("spvFuzzerOptionsSetReplayRange")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetReplayRange")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.FuzzerOptionsSetReplayRange(FuzzerOptionsTHandle options, int replay_range) =>
        (
            (delegate* unmanaged<FuzzerOptionsTHandle, int, void>)(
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
    public static void FuzzerOptionsSetReplayRange(
        FuzzerOptionsTHandle options,
        int replay_range
    ) => DllImport.FuzzerOptionsSetReplayRange(options, replay_range);

    [NativeName("spvFuzzerOptionsSetShrinkerStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvFuzzerOptionsSetShrinkerStepLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.FuzzerOptionsSetShrinkerStepLimit(
        FuzzerOptionsTHandle options,
        uint shrinker_step_limit
    ) =>
        (
            (delegate* unmanaged<FuzzerOptionsTHandle, uint, void>)(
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
        FuzzerOptionsTHandle options,
        uint shrinker_step_limit
    ) => DllImport.FuzzerOptionsSetShrinkerStepLimit(options, shrinker_step_limit);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ITools.OpcodeString(uint opcode) => (sbyte*)((ITools)this).OpcodeStringRaw(opcode);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> OpcodeString(uint opcode) => DllImport.OpcodeString(opcode);

    [NativeName("spvOpcodeString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOpcodeString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ITools.OpcodeStringRaw(uint opcode) =>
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
    MaybeBool<byte> ITools.OperandIsConcrete(OperandTypeT type) =>
        (MaybeBool<byte>)(byte)((ITools)this).OperandIsConcreteRaw(type);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> OperandIsConcrete(OperandTypeT type) =>
        DllImport.OperandIsConcrete(type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ITools.OperandIsConcreteMask(OperandTypeT type) =>
        (MaybeBool<byte>)(byte)((ITools)this).OperandIsConcreteMaskRaw(type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> OperandIsConcreteMask(OperandTypeT type) =>
        DllImport.OperandIsConcreteMask(type);

    [NativeName("spvOperandIsConcreteMask")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcreteMask")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ITools.OperandIsConcreteMaskRaw(OperandTypeT type) =>
        (
            (delegate* unmanaged<OperandTypeT, byte>)(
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
    public static byte OperandIsConcreteMaskRaw(OperandTypeT type) =>
        DllImport.OperandIsConcreteMaskRaw(type);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ITools.OperandIsConcreteRaw(OperandTypeT type) =>
        (
            (delegate* unmanaged<OperandTypeT, byte>)(
                _slots[17] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[17] = nativeContext.LoadFunction("spvOperandIsConcrete", "spirv-tools")
            )
        )(type);

    [NativeName("spvOperandIsConcrete")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOperandIsConcrete")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static byte OperandIsConcreteRaw(OperandTypeT type) =>
        DllImport.OperandIsConcreteRaw(type);

    [NativeName("spvOptimizerCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    OptimizerTHandle ITools.OptimizerCreate(TargetEnv env) =>
        (
            (delegate* unmanaged<TargetEnv, OptimizerTHandle>)(
                _slots[19] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[19] = nativeContext.LoadFunction("spvOptimizerCreate", "spirv-tools")
            )
        )(env);

    [NativeName("spvOptimizerCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static OptimizerTHandle OptimizerCreate(TargetEnv env) => DllImport.OptimizerCreate(env);

    [NativeName("spvOptimizerDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerDestroy(OptimizerTHandle optimizer) =>
        (
            (delegate* unmanaged<OptimizerTHandle, void>)(
                _slots[20] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[20] = nativeContext.LoadFunction("spvOptimizerDestroy", "spirv-tools")
            )
        )(optimizer);

    [NativeName("spvOptimizerDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerDestroy(OptimizerTHandle optimizer) =>
        DllImport.OptimizerDestroy(optimizer);

    [NativeName("spvOptimizerOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    OptimizerOptionsTHandle ITools.OptimizerOptionsCreate() =>
        (
            (delegate* unmanaged<OptimizerOptionsTHandle>)(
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
    public static OptimizerOptionsTHandle OptimizerOptionsCreate() =>
        DllImport.OptimizerOptionsCreate();

    [NativeName("spvOptimizerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsDestroy(OptimizerOptionsTHandle options) =>
        (
            (delegate* unmanaged<OptimizerOptionsTHandle, void>)(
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
    public static void OptimizerOptionsDestroy(OptimizerOptionsTHandle options) =>
        DllImport.OptimizerOptionsDestroy(options);

    [NativeName("spvOptimizerOptionsSetMaxIdBound")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetMaxIdBound")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsSetMaxIdBound(OptimizerOptionsTHandle options, uint val) =>
        (
            (delegate* unmanaged<OptimizerOptionsTHandle, uint, void>)(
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
    public static void OptimizerOptionsSetMaxIdBound(OptimizerOptionsTHandle options, uint val) =>
        DllImport.OptimizerOptionsSetMaxIdBound(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsSetPreserveBindings(OptimizerOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<OptimizerOptionsTHandle, byte, void>)(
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
        OptimizerOptionsTHandle options,
        byte val
    ) => DllImport.OptimizerOptionsSetPreserveBindings(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsSetPreserveBindings(
        OptimizerOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).OptimizerOptionsSetPreserveBindings(options, (byte)val);

    [NativeName("spvOptimizerOptionsSetPreserveBindings")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveBindings")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetPreserveBindings(
        OptimizerOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.OptimizerOptionsSetPreserveBindings(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsTHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<OptimizerOptionsTHandle, byte, void>)(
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
        OptimizerOptionsTHandle options,
        byte val
    ) => DllImport.OptimizerOptionsSetPreserveSpecConstants(options, val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).OptimizerOptionsSetPreserveSpecConstants(options, (byte)val);

    [NativeName("spvOptimizerOptionsSetPreserveSpecConstants")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetPreserveSpecConstants")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetPreserveSpecConstants(
        OptimizerOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.OptimizerOptionsSetPreserveSpecConstants(options, val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsSetRunValidator(OptimizerOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<OptimizerOptionsTHandle, byte, void>)(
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
    public static void OptimizerOptionsSetRunValidator(OptimizerOptionsTHandle options, byte val) =>
        DllImport.OptimizerOptionsSetRunValidator(options, val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsSetRunValidator(
        OptimizerOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).OptimizerOptionsSetRunValidator(options, (byte)val);

    [NativeName("spvOptimizerOptionsSetRunValidator")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetRunValidator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void OptimizerOptionsSetRunValidator(
        OptimizerOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.OptimizerOptionsSetRunValidator(options, val);

    [NativeName("spvOptimizerOptionsSetValidatorOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerOptionsSetValidatorOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerOptionsSetValidatorOptions(
        OptimizerOptionsTHandle options,
        ValidatorOptionsTHandle val
    ) =>
        (
            (delegate* unmanaged<OptimizerOptionsTHandle, ValidatorOptionsTHandle, void>)(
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
        OptimizerOptionsTHandle options,
        ValidatorOptionsTHandle val
    ) => DllImport.OptimizerOptionsSetValidatorOptions(options, val);

    [NativeName("spvOptimizerRegisterLegalizationPasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterLegalizationPasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerRegisterLegalizationPasses(OptimizerTHandle optimizer) =>
        (
            (delegate* unmanaged<OptimizerTHandle, void>)(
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
    public static void OptimizerRegisterLegalizationPasses(OptimizerTHandle optimizer) =>
        DllImport.OptimizerRegisterLegalizationPasses(optimizer);

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ITools.OptimizerRegisterPassesFromFlags(
        OptimizerTHandle optimizer,
        sbyte** flags,
        nuint flag_count
    ) =>
        (
            (delegate* unmanaged<OptimizerTHandle, sbyte**, nuint, byte>)(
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
        OptimizerTHandle optimizer,
        sbyte** flags,
        nuint flag_count
    ) => DllImport.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

    [NativeName("spvOptimizerRegisterPassesFromFlags")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassesFromFlags")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ITools.OptimizerRegisterPassesFromFlags(
        OptimizerTHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    )
    {
        fixed (sbyte** __dsl_flags = flags)
        {
            return (MaybeBool<byte>)
                (byte)
                    ((ITools)this).OptimizerRegisterPassesFromFlags(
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
        OptimizerTHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    ) => DllImport.OptimizerRegisterPassesFromFlags(optimizer, flags, flag_count);

    [NativeName("spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvOptimizerRegisterPassesFromFlagsWhilePreservingTheInterface"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ITools.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerTHandle optimizer,
        sbyte** flags,
        nuint flag_count
    ) =>
        (
            (delegate* unmanaged<OptimizerTHandle, sbyte**, nuint, byte>)(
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
        OptimizerTHandle optimizer,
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
    MaybeBool<byte> ITools.OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
        OptimizerTHandle optimizer,
        Ref2D<sbyte> flags,
        nuint flag_count
    )
    {
        fixed (sbyte** __dsl_flags = flags)
        {
            return (MaybeBool<byte>)
                (byte)
                    ((ITools)this).OptimizerRegisterPassesFromFlagsWhilePreservingTheInterface(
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
        OptimizerTHandle optimizer,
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
    byte ITools.OptimizerRegisterPassFromFlag(OptimizerTHandle optimizer, sbyte* flag) =>
        (
            (delegate* unmanaged<OptimizerTHandle, sbyte*, byte>)(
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
    public static byte OptimizerRegisterPassFromFlag(OptimizerTHandle optimizer, sbyte* flag) =>
        DllImport.OptimizerRegisterPassFromFlag(optimizer, flag);

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<byte> ITools.OptimizerRegisterPassFromFlag(
        OptimizerTHandle optimizer,
        Ref<sbyte> flag
    )
    {
        fixed (sbyte* __dsl_flag = flag)
        {
            return (MaybeBool<byte>)
                (byte)((ITools)this).OptimizerRegisterPassFromFlag(optimizer, __dsl_flag);
        }
    }

    [NativeName("spvOptimizerRegisterPassFromFlag")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPassFromFlag")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<byte> OptimizerRegisterPassFromFlag(
        OptimizerTHandle optimizer,
        Ref<sbyte> flag
    ) => DllImport.OptimizerRegisterPassFromFlag(optimizer, flag);

    [NativeName("spvOptimizerRegisterPerformancePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterPerformancePasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerRegisterPerformancePasses(OptimizerTHandle optimizer) =>
        (
            (delegate* unmanaged<OptimizerTHandle, void>)(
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
    public static void OptimizerRegisterPerformancePasses(OptimizerTHandle optimizer) =>
        DllImport.OptimizerRegisterPerformancePasses(optimizer);

    [NativeName("spvOptimizerRegisterSizePasses")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRegisterSizePasses")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerRegisterSizePasses(OptimizerTHandle optimizer) =>
        (
            (delegate* unmanaged<OptimizerTHandle, void>)(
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
    public static void OptimizerRegisterSizePasses(OptimizerTHandle optimizer) =>
        DllImport.OptimizerRegisterSizePasses(optimizer);

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.OptimizerRun(
        OptimizerTHandle optimizer,
        uint* binary,
        nuint word_count,
        BinaryT** optimized_binary,
        OptimizerOptionsTHandle options
    ) =>
        (
            (delegate* unmanaged<
                OptimizerTHandle,
                uint*,
                nuint,
                BinaryT**,
                OptimizerOptionsTHandle,
                ResultT>)(
                _slots[34] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[34] = nativeContext.LoadFunction("spvOptimizerRun", "spirv-tools")
            )
        )(optimizer, binary, word_count, optimized_binary, options);

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT OptimizerRun(
        OptimizerTHandle optimizer,
        uint* binary,
        nuint word_count,
        BinaryT** optimized_binary,
        OptimizerOptionsTHandle options
    ) => DllImport.OptimizerRun(optimizer, binary, word_count, optimized_binary, options);

    [NativeName("spvOptimizerRun")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerRun")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.OptimizerRun(
        OptimizerTHandle optimizer,
        Ref<uint> binary,
        nuint word_count,
        Ref2D<BinaryT> optimized_binary,
        OptimizerOptionsTHandle options
    )
    {
        fixed (BinaryT** __dsl_optimized_binary = optimized_binary)
        fixed (uint* __dsl_binary = binary)
        {
            return (ResultT)
                ((ITools)this).OptimizerRun(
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
    public static ResultT OptimizerRun(
        OptimizerTHandle optimizer,
        Ref<uint> binary,
        nuint word_count,
        Ref2D<BinaryT> optimized_binary,
        OptimizerOptionsTHandle options
    ) => DllImport.OptimizerRun(optimizer, binary, word_count, optimized_binary, options);

    [NativeName("spvOptimizerSetMessageConsumer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvOptimizerSetMessageConsumer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.OptimizerSetMessageConsumer(OptimizerTHandle optimizer, MessageConsumer consumer) =>
        (
            (delegate* unmanaged<OptimizerTHandle, MessageConsumer, void>)(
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
        OptimizerTHandle optimizer,
        MessageConsumer consumer
    ) => DllImport.OptimizerSetMessageConsumer(optimizer, consumer);

    [NativeName("spvParseTargetEnv")]
    [NativeFunction("spirv-tools", EntryPoint = "spvParseTargetEnv")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    byte ITools.ParseTargetEnv(sbyte* s, TargetEnv* env) =>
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
    MaybeBool<byte> ITools.ParseTargetEnv(Ref<sbyte> s, Ref<TargetEnv> env)
    {
        fixed (TargetEnv* __dsl_env = env)
        fixed (sbyte* __dsl_s = s)
        {
            return (MaybeBool<byte>)(byte)((ITools)this).ParseTargetEnv(__dsl_s, __dsl_env);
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
    byte ITools.ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, TargetEnv* env) =>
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
    MaybeBool<byte> ITools.ParseVulkanEnv(uint vulkan_ver, uint spirv_ver, Ref<TargetEnv> env)
    {
        fixed (TargetEnv* __dsl_env = env)
        {
            return (MaybeBool<byte>)
                (byte)((ITools)this).ParseVulkanEnv(vulkan_ver, spirv_ver, __dsl_env);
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
    ReducerOptionsTHandle ITools.ReducerOptionsCreate() =>
        (
            (delegate* unmanaged<ReducerOptionsTHandle>)(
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
    public static ReducerOptionsTHandle ReducerOptionsCreate() => DllImport.ReducerOptionsCreate();

    [NativeName("spvReducerOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ReducerOptionsDestroy(ReducerOptionsTHandle options) =>
        (
            (delegate* unmanaged<ReducerOptionsTHandle, void>)(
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
    public static void ReducerOptionsDestroy(ReducerOptionsTHandle options) =>
        DllImport.ReducerOptionsDestroy(options);

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ReducerOptionsSetFailOnValidationError(
        ReducerOptionsTHandle options,
        byte fail_on_validation_error
    ) =>
        (
            (delegate* unmanaged<ReducerOptionsTHandle, byte, void>)(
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
        ReducerOptionsTHandle options,
        byte fail_on_validation_error
    ) => DllImport.ReducerOptionsSetFailOnValidationError(options, fail_on_validation_error);

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ReducerOptionsSetFailOnValidationError(
        ReducerOptionsTHandle options,
        MaybeBool<byte> fail_on_validation_error
    ) =>
        ((ITools)this).ReducerOptionsSetFailOnValidationError(
            options,
            (byte)fail_on_validation_error
        );

    [NativeName("spvReducerOptionsSetFailOnValidationError")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetFailOnValidationError")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ReducerOptionsSetFailOnValidationError(
        ReducerOptionsTHandle options,
        MaybeBool<byte> fail_on_validation_error
    ) => DllImport.ReducerOptionsSetFailOnValidationError(options, fail_on_validation_error);

    [NativeName("spvReducerOptionsSetStepLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetStepLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ReducerOptionsSetStepLimit(ReducerOptionsTHandle options, uint step_limit) =>
        (
            (delegate* unmanaged<ReducerOptionsTHandle, uint, void>)(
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
    public static void ReducerOptionsSetStepLimit(ReducerOptionsTHandle options, uint step_limit) =>
        DllImport.ReducerOptionsSetStepLimit(options, step_limit);

    [NativeName("spvReducerOptionsSetTargetFunction")]
    [NativeFunction("spirv-tools", EntryPoint = "spvReducerOptionsSetTargetFunction")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ReducerOptionsSetTargetFunction(
        ReducerOptionsTHandle options,
        uint target_function
    ) =>
        (
            (delegate* unmanaged<ReducerOptionsTHandle, uint, void>)(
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
        ReducerOptionsTHandle options,
        uint target_function
    ) => DllImport.ReducerOptionsSetTargetFunction(options, target_function);

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Ptr<sbyte> ITools.SoftwareVersionDetailsString() =>
        (sbyte*)((ITools)this).SoftwareVersionDetailsStringRaw();

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> SoftwareVersionDetailsString() =>
        DllImport.SoftwareVersionDetailsString();

    [NativeName("spvSoftwareVersionDetailsString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionDetailsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ITools.SoftwareVersionDetailsStringRaw() =>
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
    Ptr<sbyte> ITools.SoftwareVersionString() => (sbyte*)((ITools)this).SoftwareVersionStringRaw();

    [NativeName("spvSoftwareVersionString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> SoftwareVersionString() => DllImport.SoftwareVersionString();

    [NativeName("spvSoftwareVersionString")]
    [NativeFunction("spirv-tools", EntryPoint = "spvSoftwareVersionString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ITools.SoftwareVersionStringRaw() =>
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
    Ptr<sbyte> ITools.TargetEnvDescription(TargetEnv env) =>
        (sbyte*)((ITools)this).TargetEnvDescriptionRaw(env);

    [NativeName("spvTargetEnvDescription")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Ptr<sbyte> TargetEnvDescription(TargetEnv env) =>
        DllImport.TargetEnvDescription(env);

    [NativeName("spvTargetEnvDescription")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTargetEnvDescription")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    sbyte* ITools.TargetEnvDescriptionRaw(TargetEnv env) =>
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
    void ITools.TextDestroy(TextT* text) =>
        (
            (delegate* unmanaged<TextT*, void>)(
                _slots[46] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[46] = nativeContext.LoadFunction("spvTextDestroy", "spirv-tools")
            )
        )(text);

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TextDestroy(TextT* text) => DllImport.TextDestroy(text);

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.TextDestroy(Ref<TextT> text)
    {
        fixed (TextT* __dsl_text = text)
        {
            ((ITools)this).TextDestroy(__dsl_text);
        }
    }

    [NativeName("spvTextDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void TextDestroy(Ref<TextT> text) => DllImport.TextDestroy(text);

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.TextToBinary(
        ContextTHandle context,
        sbyte* text,
        nuint length,
        BinaryT** binary,
        DiagnosticT** diagnostic
    ) =>
        (
            (delegate* unmanaged<ContextTHandle, sbyte*, nuint, BinaryT**, DiagnosticT**, ResultT>)(
                _slots[47] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[47] = nativeContext.LoadFunction("spvTextToBinary", "spirv-tools")
            )
        )(context, text, length, binary, diagnostic);

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT TextToBinary(
        ContextTHandle context,
        sbyte* text,
        nuint length,
        BinaryT** binary,
        DiagnosticT** diagnostic
    ) => DllImport.TextToBinary(context, text, length, binary, diagnostic);

    [NativeName("spvTextToBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.TextToBinary(
        ContextTHandle context,
        Ref<sbyte> text,
        nuint length,
        Ref2D<BinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    )
    {
        fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
        fixed (BinaryT** __dsl_binary = binary)
        fixed (sbyte* __dsl_text = text)
        {
            return (ResultT)
                ((ITools)this).TextToBinary(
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
    public static ResultT TextToBinary(
        ContextTHandle context,
        Ref<sbyte> text,
        nuint length,
        Ref2D<BinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    ) => DllImport.TextToBinary(context, text, length, binary, diagnostic);

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.TextToBinaryWithOptions(
        ContextTHandle context,
        sbyte* text,
        nuint length,
        uint options,
        BinaryT** binary,
        DiagnosticT** diagnostic
    ) =>
        (
            (delegate* unmanaged<
                ContextTHandle,
                sbyte*,
                nuint,
                uint,
                BinaryT**,
                DiagnosticT**,
                ResultT>)(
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
    public static ResultT TextToBinaryWithOptions(
        ContextTHandle context,
        sbyte* text,
        nuint length,
        uint options,
        BinaryT** binary,
        DiagnosticT** diagnostic
    ) => DllImport.TextToBinaryWithOptions(context, text, length, options, binary, diagnostic);

    [NativeName("spvTextToBinaryWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvTextToBinaryWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.TextToBinaryWithOptions(
        ContextTHandle context,
        Ref<sbyte> text,
        nuint length,
        uint options,
        Ref2D<BinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    )
    {
        fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
        fixed (BinaryT** __dsl_binary = binary)
        fixed (sbyte* __dsl_text = text)
        {
            return (ResultT)
                ((ITools)this).TextToBinaryWithOptions(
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
    public static ResultT TextToBinaryWithOptions(
        ContextTHandle context,
        Ref<sbyte> text,
        nuint length,
        uint options,
        Ref2D<BinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    ) => DllImport.TextToBinaryWithOptions(context, text, length, options, binary, diagnostic);

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.Validate(
        ContextTHandle context,
        ConstBinaryT* binary,
        DiagnosticT** diagnostic
    ) =>
        (
            (delegate* unmanaged<ContextTHandle, ConstBinaryT*, DiagnosticT**, ResultT>)(
                _slots[49] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[49] = nativeContext.LoadFunction("spvValidate", "spirv-tools")
            )
        )(context, binary, diagnostic);

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT Validate(
        ContextTHandle context,
        ConstBinaryT* binary,
        DiagnosticT** diagnostic
    ) => DllImport.Validate(context, binary, diagnostic);

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.Validate(
        ContextTHandle context,
        Ref<ConstBinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    )
    {
        fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
        fixed (ConstBinaryT* __dsl_binary = binary)
        {
            return (ResultT)((ITools)this).Validate(context, __dsl_binary, __dsl_diagnostic);
        }
    }

    [NativeName("spvValidate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT Validate(
        ContextTHandle context,
        Ref<ConstBinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    ) => DllImport.Validate(context, binary, diagnostic);

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.ValidateBinary(
        ContextTHandle context,
        uint* words,
        nuint num_words,
        DiagnosticT** diagnostic
    ) =>
        (
            (delegate* unmanaged<ContextTHandle, uint*, nuint, DiagnosticT**, ResultT>)(
                _slots[50] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[50] = nativeContext.LoadFunction("spvValidateBinary", "spirv-tools")
            )
        )(context, words, num_words, diagnostic);

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT ValidateBinary(
        ContextTHandle context,
        uint* words,
        nuint num_words,
        DiagnosticT** diagnostic
    ) => DllImport.ValidateBinary(context, words, num_words, diagnostic);

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.ValidateBinary(
        ContextTHandle context,
        Ref<uint> words,
        nuint num_words,
        Ref2D<DiagnosticT> diagnostic
    )
    {
        fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
        fixed (uint* __dsl_words = words)
        {
            return (ResultT)
                ((ITools)this).ValidateBinary(context, __dsl_words, num_words, __dsl_diagnostic);
        }
    }

    [NativeName("spvValidateBinary")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateBinary")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static ResultT ValidateBinary(
        ContextTHandle context,
        Ref<uint> words,
        nuint num_words,
        Ref2D<DiagnosticT> diagnostic
    ) => DllImport.ValidateBinary(context, words, num_words, diagnostic);

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.ValidateWithOptions(
        ContextTHandle context,
        ValidatorOptionsTHandle options,
        ConstBinaryT* binary,
        DiagnosticT** diagnostic
    ) =>
        (
            (delegate* unmanaged<
                ContextTHandle,
                ValidatorOptionsTHandle,
                ConstBinaryT*,
                DiagnosticT**,
                ResultT>)(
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
    public static ResultT ValidateWithOptions(
        ContextTHandle context,
        ValidatorOptionsTHandle options,
        ConstBinaryT* binary,
        DiagnosticT** diagnostic
    ) => DllImport.ValidateWithOptions(context, options, binary, diagnostic);

    [NativeName("spvValidateWithOptions")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidateWithOptions")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ResultT ITools.ValidateWithOptions(
        ContextTHandle context,
        ValidatorOptionsTHandle options,
        Ref<ConstBinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    )
    {
        fixed (DiagnosticT** __dsl_diagnostic = diagnostic)
        fixed (ConstBinaryT* __dsl_binary = binary)
        {
            return (ResultT)
                ((ITools)this).ValidateWithOptions(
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
    public static ResultT ValidateWithOptions(
        ContextTHandle context,
        ValidatorOptionsTHandle options,
        Ref<ConstBinaryT> binary,
        Ref2D<DiagnosticT> diagnostic
    ) => DllImport.ValidateWithOptions(context, options, binary, diagnostic);

    [NativeName("spvValidatorOptionsCreate")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsCreate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    ValidatorOptionsTHandle ITools.ValidatorOptionsCreate() =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle>)(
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
    public static ValidatorOptionsTHandle ValidatorOptionsCreate() =>
        DllImport.ValidatorOptionsCreate();

    [NativeName("spvValidatorOptionsDestroy")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsDestroy")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsDestroy(ValidatorOptionsTHandle options) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, void>)(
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
    public static void ValidatorOptionsDestroy(ValidatorOptionsTHandle options) =>
        DllImport.ValidatorOptionsDestroy(options);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetAllowLocalSizeId(ValidatorOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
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
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetAllowLocalSizeId(options, val);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetAllowLocalSizeId(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetAllowLocalSizeId(options, (byte)val);

    [NativeName("spvValidatorOptionsSetAllowLocalSizeId")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowLocalSizeId")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowLocalSizeId(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetAllowLocalSizeId(options, val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsTHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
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
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetAllowOffsetTextureOperand(options, val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetAllowOffsetTextureOperand(options, (byte)val);

    [NativeName("spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowOffsetTextureOperand")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowOffsetTextureOperand(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetAllowOffsetTextureOperand(options, val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsTHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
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
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetAllowVulkan32BitBitwise(options, (byte)val);

    [NativeName("spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetAllowVulkan32BitBitwise")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetAllowVulkan32BitBitwise(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetAllowVulkan32BitBitwise(options, val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsTHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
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
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetBeforeHlslLegalization(options, val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetBeforeHlslLegalization(options, (byte)val);

    [NativeName("spvValidatorOptionsSetBeforeHlslLegalization")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetBeforeHlslLegalization")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetBeforeHlslLegalization(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetBeforeHlslLegalization(options, val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetFriendlyNames(ValidatorOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
                _slots[58] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[58] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetFriendlyNames",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetFriendlyNames(
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetFriendlyNames(options, val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetFriendlyNames(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetFriendlyNames(options, (byte)val);

    [NativeName("spvValidatorOptionsSetFriendlyNames")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetFriendlyNames")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetFriendlyNames(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetFriendlyNames(options, val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetRelaxBlockLayout(ValidatorOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
                _slots[59] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[59] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetRelaxBlockLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxBlockLayout(
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetRelaxBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetRelaxBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetRelaxBlockLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetRelaxBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetRelaxBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetRelaxLogicalPointer(ValidatorOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
                _slots[60] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[60] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetRelaxLogicalPointer",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetRelaxLogicalPointer(options, val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetRelaxLogicalPointer(options, (byte)val);

    [NativeName("spvValidatorOptionsSetRelaxLogicalPointer")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxLogicalPointer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxLogicalPointer(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetRelaxLogicalPointer(options, val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetRelaxStoreStruct(ValidatorOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
                _slots[61] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[61] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetRelaxStoreStruct",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxStoreStruct(
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetRelaxStoreStruct(options, val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetRelaxStoreStruct(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetRelaxStoreStruct(options, (byte)val);

    [NativeName("spvValidatorOptionsSetRelaxStoreStruct")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetRelaxStoreStruct")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetRelaxStoreStruct(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetRelaxStoreStruct(options, val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetScalarBlockLayout(ValidatorOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
                _slots[62] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[62] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetScalarBlockLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetScalarBlockLayout(
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetScalarBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetScalarBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetScalarBlockLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetScalarBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetScalarBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetSkipBlockLayout(ValidatorOptionsTHandle options, byte val) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
                _slots[63] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[63] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetSkipBlockLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetSkipBlockLayout(
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetSkipBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetSkipBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetSkipBlockLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetSkipBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetSkipBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetSkipBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetSkipBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsTHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
                _slots[64] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[64] = nativeContext.LoadFunction(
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
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetUniformBufferStandardLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetUniformBufferStandardLayout")]
    [NativeFunction(
        "spirv-tools",
        EntryPoint = "spvValidatorOptionsSetUniformBufferStandardLayout"
    )]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetUniformBufferStandardLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetUniformBufferStandardLayout(options, val);

    [NativeName("spvValidatorOptionsSetUniversalLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetUniversalLimit(
        ValidatorOptionsTHandle options,
        ValidatorLimit limit_type,
        uint limit
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, ValidatorLimit, uint, void>)(
                _slots[65] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[65] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetUniversalLimit",
                        "spirv-tools"
                    )
            )
        )(options, limit_type, limit);

    [NativeName("spvValidatorOptionsSetUniversalLimit")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetUniversalLimit")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetUniversalLimit(
        ValidatorOptionsTHandle options,
        ValidatorLimit limit_type,
        uint limit
    ) => DllImport.ValidatorOptionsSetUniversalLimit(options, limit_type, limit);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsTHandle options,
        byte val
    ) =>
        (
            (delegate* unmanaged<ValidatorOptionsTHandle, byte, void>)(
                _slots[66] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[66] = nativeContext.LoadFunction(
                        "spvValidatorOptionsSetWorkgroupScalarBlockLayout",
                        "spirv-tools"
                    )
            )
        )(options, val);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsTHandle options,
        byte val
    ) => DllImport.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void ITools.ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => ((ITools)this).ValidatorOptionsSetWorkgroupScalarBlockLayout(options, (byte)val);

    [NativeName("spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [NativeFunction("spirv-tools", EntryPoint = "spvValidatorOptionsSetWorkgroupScalarBlockLayout")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ValidatorOptionsSetWorkgroupScalarBlockLayout(
        ValidatorOptionsTHandle options,
        MaybeBool<byte> val
    ) => DllImport.ValidatorOptionsSetWorkgroupScalarBlockLayout(options, val);
}
