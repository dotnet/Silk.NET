// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the SPIRV Reflect headers and corresponding dependencies of SPIRV Reflect.
// Original source is Copyright (c) 2014-2024 The Khronos Group Inc. Licensed under the Apache-2.0 license.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.SPIRV.Reflect;

public unsafe partial interface IReflect
{
    public partial interface Static
    {
        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        static abstract sbyte* BlockVariableTypeName(BlockVariable* p_var);

        [NativeName("spvReflectBlockVariableTypeName")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
        static abstract Ptr<sbyte> BlockVariableTypeName(Ref<BlockVariable> p_var);

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        static abstract Result ChangeDescriptorBindingNumber(
            ShaderModule* p_module,
            DescriptorBinding* p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumber")]
        [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
        static abstract Result ChangeDescriptorBindingNumber(
            Ref<ShaderModule> p_module,
            Ref<DescriptorBinding> p_descriptor_binding,
            uint new_binding_number,
            uint optional_new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        static abstract Result ChangeDescriptorBindingNumbers(
            ShaderModule* p_module,
            DescriptorBinding* p_binding,
            uint new_binding_number,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorBindingNumbers")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
        static abstract Result ChangeDescriptorBindingNumbers(
            Ref<ShaderModule> p_module,
            Ref<DescriptorBinding> p_binding,
            uint new_binding_number,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        static abstract Result ChangeDescriptorSetNumber(
            ShaderModule* p_module,
            DescriptorSet* p_set,
            uint new_set_number
        );

        [NativeName("spvReflectChangeDescriptorSetNumber")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
        static abstract Result ChangeDescriptorSetNumber(
            Ref<ShaderModule> p_module,
            Ref<DescriptorSet> p_set,
            uint new_set_number
        );

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        static abstract Result ChangeInputVariableLocation(
            ShaderModule* p_module,
            InterfaceVariable* p_input_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeInputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
        static abstract Result ChangeInputVariableLocation(
            Ref<ShaderModule> p_module,
            Ref<InterfaceVariable> p_input_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        static abstract Result ChangeOutputVariableLocation(
            ShaderModule* p_module,
            InterfaceVariable* p_output_variable,
            uint new_location
        );

        [NativeName("spvReflectChangeOutputVariableLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
        static abstract Result ChangeOutputVariableLocation(
            Ref<ShaderModule> p_module,
            Ref<InterfaceVariable> p_output_variable,
            uint new_location
        );

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        static abstract Result CreateShaderModule(nuint size, void* p_code, ShaderModule* p_module);

        [NativeName("spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
        static abstract Result CreateShaderModule(
            nuint size,
            Ref p_code,
            Ref<ShaderModule> p_module
        );

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        static abstract Result CreateShaderModule2(
            uint flags,
            nuint size,
            void* p_code,
            ShaderModule* p_module
        );

        [NativeName("spvReflectCreateShaderModule2")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
        static abstract Result CreateShaderModule2(
            uint flags,
            nuint size,
            Ref p_code,
            Ref<ShaderModule> p_module
        );

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        static abstract void DestroyShaderModule(ShaderModule* p_module);

        [NativeName("spvReflectDestroyShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
        static abstract void DestroyShaderModule(Ref<ShaderModule> p_module);

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        static abstract Result EnumerateDescriptorBindings(
            ShaderModule* p_module,
            uint* p_count,
            DescriptorBinding** pp_bindings
        );

        [NativeName("spvReflectEnumerateDescriptorBindings")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
        static abstract Result EnumerateDescriptorBindings(
            Ref<ShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<DescriptorBinding> pp_bindings
        );

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        static abstract Result EnumerateDescriptorSets(
            ShaderModule* p_module,
            uint* p_count,
            DescriptorSet** pp_sets
        );

        [NativeName("spvReflectEnumerateDescriptorSets")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
        static abstract Result EnumerateDescriptorSets(
            Ref<ShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<DescriptorSet> pp_sets
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        static abstract Result EnumerateEntryPointDescriptorBindings(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            DescriptorBinding** pp_bindings
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
        )]
        static abstract Result EnumerateEntryPointDescriptorBindings(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<DescriptorBinding> pp_bindings
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        static abstract Result EnumerateEntryPointDescriptorSets(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            DescriptorSet** pp_sets
        );

        [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets"
        )]
        static abstract Result EnumerateEntryPointDescriptorSets(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<DescriptorSet> pp_sets
        );

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        static abstract Result EnumerateEntryPointInputVariables(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointInputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInputVariables"
        )]
        static abstract Result EnumerateEntryPointInputVariables(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        static abstract Result EnumerateEntryPointInterfaceVariables(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
        )]
        static abstract Result EnumerateEntryPointInterfaceVariables(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        static abstract Result EnumerateEntryPointOutputVariables(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointOutputVariables"
        )]
        static abstract Result EnumerateEntryPointOutputVariables(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        static abstract Result EnumerateEntryPointPushConstantBlocks(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint* p_count,
            BlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
        )]
        static abstract Result EnumerateEntryPointPushConstantBlocks(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        );

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        static abstract Result EnumerateInputVariables(
            ShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateInputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
        static abstract Result EnumerateInputVariables(
            Ref<ShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        static abstract Result EnumerateInterfaceVariables(
            ShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateInterfaceVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
        static abstract Result EnumerateInterfaceVariables(
            Ref<ShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        static abstract Result EnumerateOutputVariables(
            ShaderModule* p_module,
            uint* p_count,
            InterfaceVariable** pp_variables
        );

        [NativeName("spvReflectEnumerateOutputVariables")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
        static abstract Result EnumerateOutputVariables(
            Ref<ShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<InterfaceVariable> pp_variables
        );

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        static abstract Result EnumeratePushConstantBlocks(
            ShaderModule* p_module,
            uint* p_count,
            BlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
        static abstract Result EnumeratePushConstantBlocks(
            Ref<ShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        static abstract Result EnumeratePushConstants(
            ShaderModule* p_module,
            uint* p_count,
            BlockVariable** pp_blocks
        );

        [NativeName("spvReflectEnumeratePushConstants")]
        [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
        static abstract Result EnumeratePushConstants(
            Ref<ShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<BlockVariable> pp_blocks
        );

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        static abstract Result EnumerateSpecializationConstants(
            ShaderModule* p_module,
            uint* p_count,
            SpecializationConstant** pp_constants
        );

        [NativeName("spvReflectEnumerateSpecializationConstants")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
        static abstract Result EnumerateSpecializationConstants(
            Ref<ShaderModule> p_module,
            Ref<uint> p_count,
            Ref2D<SpecializationConstant> pp_constants
        );

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        static abstract uint* GetCode(ShaderModule* p_module);

        [NativeName("spvReflectGetCode")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
        static abstract Ptr<uint> GetCode(Ref<ShaderModule> p_module);

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        static abstract uint GetCodeSize(ShaderModule* p_module);

        [NativeName("spvReflectGetCodeSize")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
        static abstract uint GetCodeSize(Ref<ShaderModule> p_module);

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        static abstract DescriptorBinding* GetDescriptorBinding(
            ShaderModule* p_module,
            uint binding_number,
            uint set_number,
            Result* p_result
        );

        [NativeName("spvReflectGetDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
        static abstract Ptr<DescriptorBinding> GetDescriptorBinding(
            Ref<ShaderModule> p_module,
            uint binding_number,
            uint set_number,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        static abstract DescriptorSet* GetDescriptorSet(
            ShaderModule* p_module,
            uint set_number,
            Result* p_result
        );

        [NativeName("spvReflectGetDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
        static abstract Ptr<DescriptorSet> GetDescriptorSet(
            Ref<ShaderModule> p_module,
            uint set_number,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        static abstract EntryPoint* GetEntryPoint(ShaderModule* p_module, sbyte* entry_point);

        [NativeName("spvReflectGetEntryPoint")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
        static abstract Ptr<EntryPoint> GetEntryPoint(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point
        );

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        static abstract DescriptorBinding* GetEntryPointDescriptorBinding(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint binding_number,
            uint set_number,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorBinding")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
        static abstract Ptr<DescriptorBinding> GetEntryPointDescriptorBinding(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint binding_number,
            uint set_number,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        static abstract DescriptorSet* GetEntryPointDescriptorSet(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint set_number,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointDescriptorSet")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
        static abstract Ptr<DescriptorSet> GetEntryPointDescriptorSet(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint set_number,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        static abstract InterfaceVariable* GetEntryPointInputVariableByLocation(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableByLocation"
        )]
        static abstract Ptr<InterfaceVariable> GetEntryPointInputVariableByLocation(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        static abstract InterfaceVariable* GetEntryPointInputVariableBySemantic(
            ShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic"
        )]
        static abstract Ptr<InterfaceVariable> GetEntryPointInputVariableBySemantic(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        static abstract InterfaceVariable* GetEntryPointOutputVariableByLocation(
            ShaderModule* p_module,
            sbyte* entry_point,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
        )]
        static abstract Ptr<InterfaceVariable> GetEntryPointOutputVariableByLocation(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            uint location,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        static abstract InterfaceVariable* GetEntryPointOutputVariableBySemantic(
            ShaderModule* p_module,
            sbyte* entry_point,
            sbyte* semantic,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
        [NativeFunction(
            "spirv-reflect",
            EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
        )]
        static abstract Ptr<InterfaceVariable> GetEntryPointOutputVariableBySemantic(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        static abstract BlockVariable* GetEntryPointPushConstantBlock(
            ShaderModule* p_module,
            sbyte* entry_point,
            Result* p_result
        );

        [NativeName("spvReflectGetEntryPointPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
        static abstract Ptr<BlockVariable> GetEntryPointPushConstantBlock(
            Ref<ShaderModule> p_module,
            Ref<sbyte> entry_point,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        static abstract InterfaceVariable* GetInputVariable(
            ShaderModule* p_module,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetInputVariable")]
        [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
        static abstract Ptr<InterfaceVariable> GetInputVariable(
            Ref<ShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        static abstract InterfaceVariable* GetInputVariableByLocation(
            ShaderModule* p_module,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetInputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
        static abstract Ptr<InterfaceVariable> GetInputVariableByLocation(
            Ref<ShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        static abstract InterfaceVariable* GetInputVariableBySemantic(
            ShaderModule* p_module,
            sbyte* semantic,
            Result* p_result
        );

        [NativeName("spvReflectGetInputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
        static abstract Ptr<InterfaceVariable> GetInputVariableBySemantic(
            Ref<ShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        static abstract InterfaceVariable* GetOutputVariable(
            ShaderModule* p_module,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetOutputVariable")]
        [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
        static abstract Ptr<InterfaceVariable> GetOutputVariable(
            Ref<ShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        static abstract InterfaceVariable* GetOutputVariableByLocation(
            ShaderModule* p_module,
            uint location,
            Result* p_result
        );

        [NativeName("spvReflectGetOutputVariableByLocation")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
        static abstract Ptr<InterfaceVariable> GetOutputVariableByLocation(
            Ref<ShaderModule> p_module,
            uint location,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        static abstract InterfaceVariable* GetOutputVariableBySemantic(
            ShaderModule* p_module,
            sbyte* semantic,
            Result* p_result
        );

        [NativeName("spvReflectGetOutputVariableBySemantic")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
        static abstract Ptr<InterfaceVariable> GetOutputVariableBySemantic(
            Ref<ShaderModule> p_module,
            Ref<sbyte> semantic,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        static abstract BlockVariable* GetPushConstant(
            ShaderModule* p_module,
            uint index,
            Result* p_result
        );

        [NativeName("spvReflectGetPushConstant")]
        [Obsolete("renamed to spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
        static abstract Ptr<BlockVariable> GetPushConstant(
            Ref<ShaderModule> p_module,
            uint index,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        static abstract BlockVariable* GetPushConstantBlock(
            ShaderModule* p_module,
            uint index,
            Result* p_result
        );

        [NativeName("spvReflectGetPushConstantBlock")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
        static abstract Ptr<BlockVariable> GetPushConstantBlock(
            Ref<ShaderModule> p_module,
            uint index,
            Ref<Result> p_result
        );

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        static abstract Result GetShaderModule(nuint size, void* p_code, ShaderModule* p_module);

        [NativeName("spvReflectGetShaderModule")]
        [Obsolete("renamed to spvReflectCreateShaderModule")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
        static abstract Result GetShaderModule(nuint size, Ref p_code, Ref<ShaderModule> p_module);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        static abstract Ptr<sbyte> SourceLanguage(SpvSourceLanguage_ source_lang);

        [NativeName("spvReflectSourceLanguage")]
        [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
        static abstract sbyte* SourceLanguageRaw(SpvSourceLanguage_ source_lang);
    }

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    sbyte* BlockVariableTypeName(BlockVariable* p_var);

    [NativeName("spvReflectBlockVariableTypeName")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectBlockVariableTypeName")]
    Ptr<sbyte> BlockVariableTypeName(Ref<BlockVariable> p_var);

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    Result ChangeDescriptorBindingNumber(
        ShaderModule* p_module,
        DescriptorBinding* p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    );

    [NativeName("spvReflectChangeDescriptorBindingNumber")]
    [Obsolete("Renamed to spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumber")]
    Result ChangeDescriptorBindingNumber(
        Ref<ShaderModule> p_module,
        Ref<DescriptorBinding> p_descriptor_binding,
        uint new_binding_number,
        uint optional_new_set_number
    );

    [NativeName("spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
    Result ChangeDescriptorBindingNumbers(
        ShaderModule* p_module,
        DescriptorBinding* p_binding,
        uint new_binding_number,
        uint new_set_number
    );

    [NativeName("spvReflectChangeDescriptorBindingNumbers")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorBindingNumbers")]
    Result ChangeDescriptorBindingNumbers(
        Ref<ShaderModule> p_module,
        Ref<DescriptorBinding> p_binding,
        uint new_binding_number,
        uint new_set_number
    );

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    Result ChangeDescriptorSetNumber(
        ShaderModule* p_module,
        DescriptorSet* p_set,
        uint new_set_number
    );

    [NativeName("spvReflectChangeDescriptorSetNumber")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeDescriptorSetNumber")]
    Result ChangeDescriptorSetNumber(
        Ref<ShaderModule> p_module,
        Ref<DescriptorSet> p_set,
        uint new_set_number
    );

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    Result ChangeInputVariableLocation(
        ShaderModule* p_module,
        InterfaceVariable* p_input_variable,
        uint new_location
    );

    [NativeName("spvReflectChangeInputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeInputVariableLocation")]
    Result ChangeInputVariableLocation(
        Ref<ShaderModule> p_module,
        Ref<InterfaceVariable> p_input_variable,
        uint new_location
    );

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    Result ChangeOutputVariableLocation(
        ShaderModule* p_module,
        InterfaceVariable* p_output_variable,
        uint new_location
    );

    [NativeName("spvReflectChangeOutputVariableLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectChangeOutputVariableLocation")]
    Result ChangeOutputVariableLocation(
        Ref<ShaderModule> p_module,
        Ref<InterfaceVariable> p_output_variable,
        uint new_location
    );

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    Result CreateShaderModule(nuint size, void* p_code, ShaderModule* p_module);

    [NativeName("spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule")]
    Result CreateShaderModule(nuint size, Ref p_code, Ref<ShaderModule> p_module);

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    Result CreateShaderModule2(uint flags, nuint size, void* p_code, ShaderModule* p_module);

    [NativeName("spvReflectCreateShaderModule2")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectCreateShaderModule2")]
    Result CreateShaderModule2(uint flags, nuint size, Ref p_code, Ref<ShaderModule> p_module);

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    void DestroyShaderModule(ShaderModule* p_module);

    [NativeName("spvReflectDestroyShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectDestroyShaderModule")]
    void DestroyShaderModule(Ref<ShaderModule> p_module);

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    Result EnumerateDescriptorBindings(
        ShaderModule* p_module,
        uint* p_count,
        DescriptorBinding** pp_bindings
    );

    [NativeName("spvReflectEnumerateDescriptorBindings")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorBindings")]
    Result EnumerateDescriptorBindings(
        Ref<ShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<DescriptorBinding> pp_bindings
    );

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    Result EnumerateDescriptorSets(ShaderModule* p_module, uint* p_count, DescriptorSet** pp_sets);

    [NativeName("spvReflectEnumerateDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateDescriptorSets")]
    Result EnumerateDescriptorSets(
        Ref<ShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<DescriptorSet> pp_sets
    );

    [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
    )]
    Result EnumerateEntryPointDescriptorBindings(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        DescriptorBinding** pp_bindings
    );

    [NativeName("spvReflectEnumerateEntryPointDescriptorBindings")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointDescriptorBindings"
    )]
    Result EnumerateEntryPointDescriptorBindings(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<DescriptorBinding> pp_bindings
    );

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    Result EnumerateEntryPointDescriptorSets(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        DescriptorSet** pp_sets
    );

    [NativeName("spvReflectEnumerateEntryPointDescriptorSets")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointDescriptorSets")]
    Result EnumerateEntryPointDescriptorSets(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<DescriptorSet> pp_sets
    );

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    Result EnumerateEntryPointInputVariables(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointInputVariables")]
    Result EnumerateEntryPointInputVariables(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
    )]
    Result EnumerateEntryPointInterfaceVariables(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointInterfaceVariables")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointInterfaceVariables"
    )]
    Result EnumerateEntryPointInterfaceVariables(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    Result EnumerateEntryPointOutputVariables(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        InterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateEntryPointOutputVariables")]
    Result EnumerateEntryPointOutputVariables(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    Result EnumerateEntryPointPushConstantBlocks(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint* p_count,
        BlockVariable** pp_blocks
    );

    [NativeName("spvReflectEnumerateEntryPointPushConstantBlocks")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectEnumerateEntryPointPushConstantBlocks"
    )]
    Result EnumerateEntryPointPushConstantBlocks(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    );

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    Result EnumerateInputVariables(
        ShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateInputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInputVariables")]
    Result EnumerateInputVariables(
        Ref<ShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    Result EnumerateInterfaceVariables(
        ShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateInterfaceVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateInterfaceVariables")]
    Result EnumerateInterfaceVariables(
        Ref<ShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    Result EnumerateOutputVariables(
        ShaderModule* p_module,
        uint* p_count,
        InterfaceVariable** pp_variables
    );

    [NativeName("spvReflectEnumerateOutputVariables")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateOutputVariables")]
    Result EnumerateOutputVariables(
        Ref<ShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<InterfaceVariable> pp_variables
    );

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    Result EnumeratePushConstantBlocks(
        ShaderModule* p_module,
        uint* p_count,
        BlockVariable** pp_blocks
    );

    [NativeName("spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstantBlocks")]
    Result EnumeratePushConstantBlocks(
        Ref<ShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    );

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    Result EnumeratePushConstants(ShaderModule* p_module, uint* p_count, BlockVariable** pp_blocks);

    [NativeName("spvReflectEnumeratePushConstants")]
    [Obsolete("renamed to spvReflectEnumeratePushConstantBlocks")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumeratePushConstants")]
    Result EnumeratePushConstants(
        Ref<ShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<BlockVariable> pp_blocks
    );

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    Result EnumerateSpecializationConstants(
        ShaderModule* p_module,
        uint* p_count,
        SpecializationConstant** pp_constants
    );

    [NativeName("spvReflectEnumerateSpecializationConstants")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectEnumerateSpecializationConstants")]
    Result EnumerateSpecializationConstants(
        Ref<ShaderModule> p_module,
        Ref<uint> p_count,
        Ref2D<SpecializationConstant> pp_constants
    );

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    uint* GetCode(ShaderModule* p_module);

    [NativeName("spvReflectGetCode")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCode")]
    Ptr<uint> GetCode(Ref<ShaderModule> p_module);

    [NativeName("spvReflectGetCodeSize")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
    uint GetCodeSize(ShaderModule* p_module);

    [NativeName("spvReflectGetCodeSize")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetCodeSize")]
    uint GetCodeSize(Ref<ShaderModule> p_module);

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    DescriptorBinding* GetDescriptorBinding(
        ShaderModule* p_module,
        uint binding_number,
        uint set_number,
        Result* p_result
    );

    [NativeName("spvReflectGetDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorBinding")]
    Ptr<DescriptorBinding> GetDescriptorBinding(
        Ref<ShaderModule> p_module,
        uint binding_number,
        uint set_number,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    DescriptorSet* GetDescriptorSet(ShaderModule* p_module, uint set_number, Result* p_result);

    [NativeName("spvReflectGetDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetDescriptorSet")]
    Ptr<DescriptorSet> GetDescriptorSet(
        Ref<ShaderModule> p_module,
        uint set_number,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    EntryPoint* GetEntryPoint(ShaderModule* p_module, sbyte* entry_point);

    [NativeName("spvReflectGetEntryPoint")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPoint")]
    Ptr<EntryPoint> GetEntryPoint(Ref<ShaderModule> p_module, Ref<sbyte> entry_point);

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    DescriptorBinding* GetEntryPointDescriptorBinding(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint binding_number,
        uint set_number,
        Result* p_result
    );

    [NativeName("spvReflectGetEntryPointDescriptorBinding")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorBinding")]
    Ptr<DescriptorBinding> GetEntryPointDescriptorBinding(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint binding_number,
        uint set_number,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    DescriptorSet* GetEntryPointDescriptorSet(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint set_number,
        Result* p_result
    );

    [NativeName("spvReflectGetEntryPointDescriptorSet")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointDescriptorSet")]
    Ptr<DescriptorSet> GetEntryPointDescriptorSet(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint set_number,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    InterfaceVariable* GetEntryPointInputVariableByLocation(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        Result* p_result
    );

    [NativeName("spvReflectGetEntryPointInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableByLocation")]
    Ptr<InterfaceVariable> GetEntryPointInputVariableByLocation(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    InterfaceVariable* GetEntryPointInputVariableBySemantic(
        ShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        Result* p_result
    );

    [NativeName("spvReflectGetEntryPointInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointInputVariableBySemantic")]
    Ptr<InterfaceVariable> GetEntryPointInputVariableBySemantic(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    InterfaceVariable* GetEntryPointOutputVariableByLocation(
        ShaderModule* p_module,
        sbyte* entry_point,
        uint location,
        Result* p_result
    );

    [NativeName("spvReflectGetEntryPointOutputVariableByLocation")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableByLocation"
    )]
    Ptr<InterfaceVariable> GetEntryPointOutputVariableByLocation(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        uint location,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    InterfaceVariable* GetEntryPointOutputVariableBySemantic(
        ShaderModule* p_module,
        sbyte* entry_point,
        sbyte* semantic,
        Result* p_result
    );

    [NativeName("spvReflectGetEntryPointOutputVariableBySemantic")]
    [NativeFunction(
        "spirv-reflect",
        EntryPoint = "spvReflectGetEntryPointOutputVariableBySemantic"
    )]
    Ptr<InterfaceVariable> GetEntryPointOutputVariableBySemantic(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    BlockVariable* GetEntryPointPushConstantBlock(
        ShaderModule* p_module,
        sbyte* entry_point,
        Result* p_result
    );

    [NativeName("spvReflectGetEntryPointPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetEntryPointPushConstantBlock")]
    Ptr<BlockVariable> GetEntryPointPushConstantBlock(
        Ref<ShaderModule> p_module,
        Ref<sbyte> entry_point,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    InterfaceVariable* GetInputVariable(ShaderModule* p_module, uint location, Result* p_result);

    [NativeName("spvReflectGetInputVariable")]
    [Obsolete("renamed to spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariable")]
    Ptr<InterfaceVariable> GetInputVariable(
        Ref<ShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    InterfaceVariable* GetInputVariableByLocation(
        ShaderModule* p_module,
        uint location,
        Result* p_result
    );

    [NativeName("spvReflectGetInputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableByLocation")]
    Ptr<InterfaceVariable> GetInputVariableByLocation(
        Ref<ShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    InterfaceVariable* GetInputVariableBySemantic(
        ShaderModule* p_module,
        sbyte* semantic,
        Result* p_result
    );

    [NativeName("spvReflectGetInputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetInputVariableBySemantic")]
    Ptr<InterfaceVariable> GetInputVariableBySemantic(
        Ref<ShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    InterfaceVariable* GetOutputVariable(ShaderModule* p_module, uint location, Result* p_result);

    [NativeName("spvReflectGetOutputVariable")]
    [Obsolete("renamed to spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariable")]
    Ptr<InterfaceVariable> GetOutputVariable(
        Ref<ShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    InterfaceVariable* GetOutputVariableByLocation(
        ShaderModule* p_module,
        uint location,
        Result* p_result
    );

    [NativeName("spvReflectGetOutputVariableByLocation")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableByLocation")]
    Ptr<InterfaceVariable> GetOutputVariableByLocation(
        Ref<ShaderModule> p_module,
        uint location,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    InterfaceVariable* GetOutputVariableBySemantic(
        ShaderModule* p_module,
        sbyte* semantic,
        Result* p_result
    );

    [NativeName("spvReflectGetOutputVariableBySemantic")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetOutputVariableBySemantic")]
    Ptr<InterfaceVariable> GetOutputVariableBySemantic(
        Ref<ShaderModule> p_module,
        Ref<sbyte> semantic,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    BlockVariable* GetPushConstant(ShaderModule* p_module, uint index, Result* p_result);

    [NativeName("spvReflectGetPushConstant")]
    [Obsolete("renamed to spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstant")]
    Ptr<BlockVariable> GetPushConstant(
        Ref<ShaderModule> p_module,
        uint index,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    BlockVariable* GetPushConstantBlock(ShaderModule* p_module, uint index, Result* p_result);

    [NativeName("spvReflectGetPushConstantBlock")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetPushConstantBlock")]
    Ptr<BlockVariable> GetPushConstantBlock(
        Ref<ShaderModule> p_module,
        uint index,
        Ref<Result> p_result
    );

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    Result GetShaderModule(nuint size, void* p_code, ShaderModule* p_module);

    [NativeName("spvReflectGetShaderModule")]
    [Obsolete("renamed to spvReflectCreateShaderModule")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectGetShaderModule")]
    Result GetShaderModule(nuint size, Ref p_code, Ref<ShaderModule> p_module);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    Ptr<sbyte> SourceLanguage(SpvSourceLanguage_ source_lang);

    [NativeName("spvReflectSourceLanguage")]
    [NativeFunction("spirv-reflect", EntryPoint = "spvReflectSourceLanguage")]
    sbyte* SourceLanguageRaw(SpvSourceLanguage_ source_lang);
}
