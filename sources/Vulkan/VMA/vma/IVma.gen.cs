// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from the Vulkan Memory Allocator headers and corresponding dependencies of Vulkan Memory Allocator.
// Original source is Copyright (c) 2017-2026 Advanced Micro Devices, Inc. Licensed under the MIT license.
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.Core.Loader;

namespace Silk.NET.Vulkan.VMA;

public unsafe partial interface IVma
{
    public partial interface Static
    {
        [NativeName("vmaAllocateDedicatedMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
        static abstract Silk.NET.Vulkan.Result AllocateDedicatedMemory(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            void* pMemoryAllocateNext,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateDedicatedMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
        static abstract Silk.NET.Vulkan.Result AllocateDedicatedMemory(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        static abstract Silk.NET.Vulkan.Result AllocateMemory(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        static abstract Silk.NET.Vulkan.Result AllocateMemory(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        static abstract Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        static abstract Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        static abstract Silk.NET.Vulkan.Result AllocateMemoryForImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        static abstract Silk.NET.Vulkan.Result AllocateMemoryForImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        static abstract Silk.NET.Vulkan.Result AllocateMemoryPages(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            nuint allocationCount,
            AllocationHandle* pAllocations,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        static abstract Silk.NET.Vulkan.Result AllocateMemoryPages(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            nuint allocationCount,
            Ref<AllocationHandle> pAllocations,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        static abstract Silk.NET.Vulkan.Result BeginDefragmentation(
            AllocatorHandle allocator,
            DefragmentationInfo* pInfo,
            DefragmentationContextHandle* pContext
        );

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        static abstract Silk.NET.Vulkan.Result BeginDefragmentation(
            AllocatorHandle allocator,
            Ref<DefragmentationInfo> pInfo,
            Ref<DefragmentationContextHandle> pContext
        );

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        static abstract Silk.NET.Vulkan.Result BeginDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        );

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        static abstract Silk.NET.Vulkan.Result BeginDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        );

        [NativeName("vmaBindBufferMemory")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory")]
        static abstract Silk.NET.Vulkan.Result BindBufferMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.BufferHandle buffer
        );

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        static abstract Silk.NET.Vulkan.Result BindBufferMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferHandle buffer,
            void* pNext
        );

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        static abstract Silk.NET.Vulkan.Result BindBufferMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferHandle buffer,
            Ref pNext
        );

        [NativeName("vmaBindImageMemory")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory")]
        static abstract Silk.NET.Vulkan.Result BindImageMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.ImageHandle image
        );

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        static abstract Silk.NET.Vulkan.Result BindImageMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageHandle image,
            void* pNext
        );

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        static abstract Silk.NET.Vulkan.Result BindImageMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageHandle image,
            Ref pNext
        );

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        static abstract void BuildStatsString(
            AllocatorHandle allocator,
            sbyte** ppStatsString,
            uint detailedMap
        );

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        static abstract void BuildStatsString(
            AllocatorHandle allocator,
            Ref2D<sbyte> ppStatsString,
            MaybeBool<uint> detailedMap
        );

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        static abstract void BuildVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            sbyte** ppStatsString,
            uint detailedMap
        );

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        static abstract void BuildVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            Ref2D<sbyte> ppStatsString,
            MaybeBool<uint> detailedMap
        );

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        static abstract void CalculatePoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            DetailedStatistics* pPoolStats
        );

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        static abstract void CalculatePoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<DetailedStatistics> pPoolStats
        );

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        static abstract void CalculateStatistics(
            AllocatorHandle allocator,
            TotalStatistics* pStats
        );

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        static abstract void CalculateStatistics(
            AllocatorHandle allocator,
            Ref<TotalStatistics> pStats
        );

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        static abstract void CalculateVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            DetailedStatistics* pStats
        );

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        static abstract void CalculateVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Ref<DetailedStatistics> pStats
        );

        [NativeName("vmaCheckCorruption")]
        [NativeFunction("vma", EntryPoint = "vmaCheckCorruption")]
        static abstract Silk.NET.Vulkan.Result CheckCorruption(
            AllocatorHandle allocator,
            uint memoryTypeBits
        );

        [NativeName("vmaCheckPoolCorruption")]
        [NativeFunction("vma", EntryPoint = "vmaCheckPoolCorruption")]
        static abstract Silk.NET.Vulkan.Result CheckPoolCorruption(
            AllocatorHandle allocator,
            PoolHandle pool
        );

        [NativeName("vmaClearVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaClearVirtualBlock")]
        static abstract void ClearVirtualBlock(VirtualBlockHandle virtualBlock);

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        static abstract Silk.NET.Vulkan.Result CopyAllocationToMemory(
            AllocatorHandle allocator,
            AllocationHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            void* pDstHostPointer,
            ulong size
        );

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        static abstract Silk.NET.Vulkan.Result CopyAllocationToMemory(
            AllocatorHandle allocator,
            AllocationHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            Ref pDstHostPointer,
            ulong size
        );

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        static abstract Silk.NET.Vulkan.Result CopyMemoryToAllocation(
            AllocatorHandle allocator,
            void* pSrcHostPointer,
            AllocationHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        );

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        static abstract Silk.NET.Vulkan.Result CopyMemoryToAllocation(
            AllocatorHandle allocator,
            Ref pSrcHostPointer,
            AllocationHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        );

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        static abstract Silk.NET.Vulkan.Result CreateAliasingBuffer(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer
        );

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        static abstract Silk.NET.Vulkan.Result CreateAliasingBuffer(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
        );

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        static abstract Silk.NET.Vulkan.Result CreateAliasingBuffer2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer
        );

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        static abstract Silk.NET.Vulkan.Result CreateAliasingBuffer2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
        );

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        static abstract Silk.NET.Vulkan.Result CreateAliasingImage(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage
        );

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        static abstract Silk.NET.Vulkan.Result CreateAliasingImage(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage
        );

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        static abstract Silk.NET.Vulkan.Result CreateAliasingImage2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage
        );

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        static abstract Silk.NET.Vulkan.Result CreateAliasingImage2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage
        );

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        static abstract Silk.NET.Vulkan.Result CreateAllocator(
            AllocatorCreateInfo* pCreateInfo,
            AllocatorHandle* pAllocator
        );

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        static abstract Silk.NET.Vulkan.Result CreateAllocator(
            Ref<AllocatorCreateInfo> pCreateInfo,
            Ref<AllocatorHandle> pAllocator
        );

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        static abstract Silk.NET.Vulkan.Result CreateBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        static abstract Silk.NET.Vulkan.Result CreateBuffer(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreateBufferWithAlignment")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
        static abstract Silk.NET.Vulkan.Result CreateBufferWithAlignment(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            ulong minAlignment,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateBufferWithAlignment")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
        static abstract Silk.NET.Vulkan.Result CreateBufferWithAlignment(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            ulong minAlignment,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreateDedicatedBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
        static abstract Silk.NET.Vulkan.Result CreateDedicatedBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            void* pMemoryAllocateNext,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateDedicatedBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
        static abstract Silk.NET.Vulkan.Result CreateDedicatedBuffer(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreateDedicatedImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
        static abstract Silk.NET.Vulkan.Result CreateDedicatedImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            void* pMemoryAllocateNext,
            Silk.NET.Vulkan.ImageHandle* pImage,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateDedicatedImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
        static abstract Silk.NET.Vulkan.Result CreateDedicatedImage(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        static abstract Silk.NET.Vulkan.Result CreateImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        static abstract Silk.NET.Vulkan.Result CreateImage(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        static abstract Silk.NET.Vulkan.Result CreatePool(
            AllocatorHandle allocator,
            PoolCreateInfo* pCreateInfo,
            PoolHandle* pPool
        );

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        static abstract Silk.NET.Vulkan.Result CreatePool(
            AllocatorHandle allocator,
            Ref<PoolCreateInfo> pCreateInfo,
            Ref<PoolHandle> pPool
        );

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        static abstract Silk.NET.Vulkan.Result CreateVirtualBlock(
            VirtualBlockCreateInfo* pCreateInfo,
            VirtualBlockHandle* pVirtualBlock
        );

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        static abstract Silk.NET.Vulkan.Result CreateVirtualBlock(
            Ref<VirtualBlockCreateInfo> pCreateInfo,
            Ref<VirtualBlockHandle> pVirtualBlock
        );

        [NativeName("vmaDestroyAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyAllocator")]
        static abstract void DestroyAllocator(AllocatorHandle allocator);

        [NativeName("vmaDestroyBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyBuffer")]
        static abstract void DestroyBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            AllocationHandle allocation
        );

        [NativeName("vmaDestroyImage")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyImage")]
        static abstract void DestroyImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            AllocationHandle allocation
        );

        [NativeName("vmaDestroyPool")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyPool")]
        static abstract void DestroyPool(AllocatorHandle allocator, PoolHandle pool);

        [NativeName("vmaDestroyVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyVirtualBlock")]
        static abstract void DestroyVirtualBlock(VirtualBlockHandle virtualBlock);

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        static abstract void EndDefragmentation(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationStats* pStats
        );

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        static abstract void EndDefragmentation(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationStats> pStats
        );

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        static abstract Silk.NET.Vulkan.Result EndDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        );

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        static abstract Silk.NET.Vulkan.Result EndDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        );

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        static abstract Silk.NET.Vulkan.Result FindMemoryTypeIndex(
            AllocatorHandle allocator,
            uint memoryTypeBits,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        static abstract Silk.NET.Vulkan.Result FindMemoryTypeIndex(
            AllocatorHandle allocator,
            uint memoryTypeBits,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        static abstract Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        static abstract Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        static abstract Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        static abstract Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        );

        [NativeName("vmaFlushAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocation")]
        static abstract Silk.NET.Vulkan.Result FlushAllocation(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong offset,
            ulong size
        );

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        static abstract Silk.NET.Vulkan.Result FlushAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            AllocationHandle* allocations,
            ulong* offsets,
            ulong* sizes
        );

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        static abstract Silk.NET.Vulkan.Result FlushAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            Ref<AllocationHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        );

        [NativeName("vmaFreeMemory")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemory")]
        static abstract void FreeMemory(AllocatorHandle allocator, AllocationHandle allocation);

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        static abstract void FreeMemoryPages(
            AllocatorHandle allocator,
            nuint allocationCount,
            AllocationHandle* pAllocations
        );

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        static abstract void FreeMemoryPages(
            AllocatorHandle allocator,
            nuint allocationCount,
            Ref<AllocationHandle> pAllocations
        );

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        static abstract void FreeStatsString(AllocatorHandle allocator, sbyte* pStatsString);

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        static abstract void FreeStatsString(AllocatorHandle allocator, Ref<sbyte> pStatsString);

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        static abstract void FreeVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            sbyte* pStatsString
        );

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        static abstract void FreeVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            Ref<sbyte> pStatsString
        );

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        static abstract void GetAllocationInfo(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        static abstract void GetAllocationInfo(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        static abstract void GetAllocationInfo2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            AllocationInfo2* pAllocationInfo
        );

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        static abstract void GetAllocationInfo2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<AllocationInfo2> pAllocationInfo
        );

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        static abstract void GetAllocationMemoryProperties(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
        );

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        static abstract void GetAllocationMemoryProperties(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
        );

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        static abstract void GetAllocatorInfo(
            AllocatorHandle allocator,
            AllocatorInfo* pAllocatorInfo
        );

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        static abstract void GetAllocatorInfo(
            AllocatorHandle allocator,
            Ref<AllocatorInfo> pAllocatorInfo
        );

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        static abstract void GetHeapBudgets(AllocatorHandle allocator, Budget* pBudgets);

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        static abstract void GetHeapBudgets(AllocatorHandle allocator, Ref<Budget> pBudgets);

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        static abstract void GetMemoryProperties(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** ppPhysicalDeviceMemoryProperties
        );

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        static abstract void GetMemoryProperties(
            AllocatorHandle allocator,
            Ref2D<Silk.NET.Vulkan.PhysicalDeviceMemoryProperties> ppPhysicalDeviceMemoryProperties
        );

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        static abstract void GetMemoryTypeProperties(
            AllocatorHandle allocator,
            uint memoryTypeIndex,
            Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
        );

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        static abstract void GetMemoryTypeProperties(
            AllocatorHandle allocator,
            uint memoryTypeIndex,
            Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
        );

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        static abstract void GetPhysicalDeviceProperties(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.PhysicalDeviceProperties** ppPhysicalDeviceProperties
        );

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        static abstract void GetPhysicalDeviceProperties(
            AllocatorHandle allocator,
            Ref2D<Silk.NET.Vulkan.PhysicalDeviceProperties> ppPhysicalDeviceProperties
        );

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        static abstract void GetPoolName(
            AllocatorHandle allocator,
            PoolHandle pool,
            sbyte** ppName
        );

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        static abstract void GetPoolName(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref2D<sbyte> ppName
        );

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        static abstract void GetPoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Statistics* pPoolStats
        );

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        static abstract void GetPoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<Statistics> pPoolStats
        );

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        static abstract void GetVirtualAllocationInfo(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            VirtualAllocationInfo* pVirtualAllocInfo
        );

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        static abstract void GetVirtualAllocationInfo(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            Ref<VirtualAllocationInfo> pVirtualAllocInfo
        );

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        static abstract void GetVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Statistics* pStats
        );

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        static abstract void GetVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Ref<Statistics> pStats
        );

        [NativeName("vmaInvalidateAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocation")]
        static abstract Silk.NET.Vulkan.Result InvalidateAllocation(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong offset,
            ulong size
        );

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        static abstract Silk.NET.Vulkan.Result InvalidateAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            AllocationHandle* allocations,
            ulong* offsets,
            ulong* sizes
        );

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        static abstract Silk.NET.Vulkan.Result InvalidateAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            Ref<AllocationHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        );

        [NativeName("vmaIsVirtualBlockEmpty")]
        [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
        static abstract MaybeBool<uint> IsVirtualBlockEmpty(VirtualBlockHandle virtualBlock);

        [NativeName("vmaIsVirtualBlockEmpty")]
        [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
        static abstract uint IsVirtualBlockEmptyRaw(VirtualBlockHandle virtualBlock);

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        static abstract Silk.NET.Vulkan.Result MapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            void** ppData
        );

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        static abstract Silk.NET.Vulkan.Result MapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref2D ppData
        );

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        static abstract void SetAllocationName(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            sbyte* pName
        );

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        static abstract void SetAllocationName(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<sbyte> pName
        );

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        static abstract void SetAllocationUserData(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            void* pUserData
        );

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        static abstract void SetAllocationUserData(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref pUserData
        );

        [NativeName("vmaSetCurrentFrameIndex")]
        [NativeFunction("vma", EntryPoint = "vmaSetCurrentFrameIndex")]
        static abstract void SetCurrentFrameIndex(AllocatorHandle allocator, uint frameIndex);

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        static abstract void SetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte* pName);

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        static abstract void SetPoolName(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<sbyte> pName
        );

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        static abstract void SetVirtualAllocationUserData(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            void* pUserData
        );

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        static abstract void SetVirtualAllocationUserData(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            Ref pUserData
        );

        [NativeName("vmaUnmapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaUnmapMemory")]
        static abstract void UnmapMemory(AllocatorHandle allocator, AllocationHandle allocation);

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        static abstract Silk.NET.Vulkan.Result VirtualAllocate(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationCreateInfo* pCreateInfo,
            VirtualAllocationHandle* pAllocation,
            ulong* pOffset
        );

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        static abstract Silk.NET.Vulkan.Result VirtualAllocate(
            VirtualBlockHandle virtualBlock,
            Ref<VirtualAllocationCreateInfo> pCreateInfo,
            Ref<VirtualAllocationHandle> pAllocation,
            Ref<ulong> pOffset
        );

        [NativeName("vmaVirtualFree")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualFree")]
        static abstract void VirtualFree(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation
        );
    }

    [NativeName("vmaAllocateDedicatedMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
    Silk.NET.Vulkan.Result AllocateDedicatedMemory(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        void* pMemoryAllocateNext,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateDedicatedMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
    Silk.NET.Vulkan.Result AllocateDedicatedMemory(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaAllocateMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
    Silk.NET.Vulkan.Result AllocateMemory(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
    Silk.NET.Vulkan.Result AllocateMemory(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryForBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
    Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryForBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
    Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryForImage")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
    Silk.NET.Vulkan.Result AllocateMemoryForImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryForImage")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
    Silk.NET.Vulkan.Result AllocateMemoryForImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
    Silk.NET.Vulkan.Result AllocateMemoryPages(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        nuint allocationCount,
        AllocationHandle* pAllocations,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
    Silk.NET.Vulkan.Result AllocateMemoryPages(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        nuint allocationCount,
        Ref<AllocationHandle> pAllocations,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaBeginDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
    Silk.NET.Vulkan.Result BeginDefragmentation(
        AllocatorHandle allocator,
        DefragmentationInfo* pInfo,
        DefragmentationContextHandle* pContext
    );

    [NativeName("vmaBeginDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
    Silk.NET.Vulkan.Result BeginDefragmentation(
        AllocatorHandle allocator,
        Ref<DefragmentationInfo> pInfo,
        Ref<DefragmentationContextHandle> pContext
    );

    [NativeName("vmaBeginDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
    Silk.NET.Vulkan.Result BeginDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationPassMoveInfo* pPassInfo
    );

    [NativeName("vmaBeginDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
    Silk.NET.Vulkan.Result BeginDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationPassMoveInfo> pPassInfo
    );

    [NativeName("vmaBindBufferMemory")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory")]
    Silk.NET.Vulkan.Result BindBufferMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.BufferHandle buffer
    );

    [NativeName("vmaBindBufferMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
    Silk.NET.Vulkan.Result BindBufferMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferHandle buffer,
        void* pNext
    );

    [NativeName("vmaBindBufferMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
    Silk.NET.Vulkan.Result BindBufferMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferHandle buffer,
        Ref pNext
    );

    [NativeName("vmaBindImageMemory")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory")]
    Silk.NET.Vulkan.Result BindImageMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.ImageHandle image
    );

    [NativeName("vmaBindImageMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
    Silk.NET.Vulkan.Result BindImageMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageHandle image,
        void* pNext
    );

    [NativeName("vmaBindImageMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
    Silk.NET.Vulkan.Result BindImageMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageHandle image,
        Ref pNext
    );

    [NativeName("vmaBuildStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
    void BuildStatsString(AllocatorHandle allocator, sbyte** ppStatsString, uint detailedMap);

    [NativeName("vmaBuildStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
    void BuildStatsString(
        AllocatorHandle allocator,
        Ref2D<sbyte> ppStatsString,
        MaybeBool<uint> detailedMap
    );

    [NativeName("vmaBuildVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
    void BuildVirtualBlockStatsString(
        VirtualBlockHandle virtualBlock,
        sbyte** ppStatsString,
        uint detailedMap
    );

    [NativeName("vmaBuildVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
    void BuildVirtualBlockStatsString(
        VirtualBlockHandle virtualBlock,
        Ref2D<sbyte> ppStatsString,
        MaybeBool<uint> detailedMap
    );

    [NativeName("vmaCalculatePoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
    void CalculatePoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        DetailedStatistics* pPoolStats
    );

    [NativeName("vmaCalculatePoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
    void CalculatePoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        Ref<DetailedStatistics> pPoolStats
    );

    [NativeName("vmaCalculateStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
    void CalculateStatistics(AllocatorHandle allocator, TotalStatistics* pStats);

    [NativeName("vmaCalculateStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
    void CalculateStatistics(AllocatorHandle allocator, Ref<TotalStatistics> pStats);

    [NativeName("vmaCalculateVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
    void CalculateVirtualBlockStatistics(
        VirtualBlockHandle virtualBlock,
        DetailedStatistics* pStats
    );

    [NativeName("vmaCalculateVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
    void CalculateVirtualBlockStatistics(
        VirtualBlockHandle virtualBlock,
        Ref<DetailedStatistics> pStats
    );

    [NativeName("vmaCheckCorruption")]
    [NativeFunction("vma", EntryPoint = "vmaCheckCorruption")]
    Silk.NET.Vulkan.Result CheckCorruption(AllocatorHandle allocator, uint memoryTypeBits);

    [NativeName("vmaCheckPoolCorruption")]
    [NativeFunction("vma", EntryPoint = "vmaCheckPoolCorruption")]
    Silk.NET.Vulkan.Result CheckPoolCorruption(AllocatorHandle allocator, PoolHandle pool);

    [NativeName("vmaClearVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaClearVirtualBlock")]
    void ClearVirtualBlock(VirtualBlockHandle virtualBlock);

    [NativeName("vmaCopyAllocationToMemory")]
    [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
    Silk.NET.Vulkan.Result CopyAllocationToMemory(
        AllocatorHandle allocator,
        AllocationHandle srcAllocation,
        ulong srcAllocationLocalOffset,
        void* pDstHostPointer,
        ulong size
    );

    [NativeName("vmaCopyAllocationToMemory")]
    [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
    Silk.NET.Vulkan.Result CopyAllocationToMemory(
        AllocatorHandle allocator,
        AllocationHandle srcAllocation,
        ulong srcAllocationLocalOffset,
        Ref pDstHostPointer,
        ulong size
    );

    [NativeName("vmaCopyMemoryToAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
    Silk.NET.Vulkan.Result CopyMemoryToAllocation(
        AllocatorHandle allocator,
        void* pSrcHostPointer,
        AllocationHandle dstAllocation,
        ulong dstAllocationLocalOffset,
        ulong size
    );

    [NativeName("vmaCopyMemoryToAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
    Silk.NET.Vulkan.Result CopyMemoryToAllocation(
        AllocatorHandle allocator,
        Ref pSrcHostPointer,
        AllocationHandle dstAllocation,
        ulong dstAllocationLocalOffset,
        ulong size
    );

    [NativeName("vmaCreateAliasingBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
    Silk.NET.Vulkan.Result CreateAliasingBuffer(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer
    );

    [NativeName("vmaCreateAliasingBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
    Silk.NET.Vulkan.Result CreateAliasingBuffer(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
    );

    [NativeName("vmaCreateAliasingBuffer2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
    Silk.NET.Vulkan.Result CreateAliasingBuffer2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer
    );

    [NativeName("vmaCreateAliasingBuffer2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
    Silk.NET.Vulkan.Result CreateAliasingBuffer2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
    );

    [NativeName("vmaCreateAliasingImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
    Silk.NET.Vulkan.Result CreateAliasingImage(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage
    );

    [NativeName("vmaCreateAliasingImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
    Silk.NET.Vulkan.Result CreateAliasingImage(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage
    );

    [NativeName("vmaCreateAliasingImage2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
    Silk.NET.Vulkan.Result CreateAliasingImage2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage
    );

    [NativeName("vmaCreateAliasingImage2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
    Silk.NET.Vulkan.Result CreateAliasingImage2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage
    );

    [NativeName("vmaCreateAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
    Silk.NET.Vulkan.Result CreateAllocator(
        AllocatorCreateInfo* pCreateInfo,
        AllocatorHandle* pAllocator
    );

    [NativeName("vmaCreateAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
    Silk.NET.Vulkan.Result CreateAllocator(
        Ref<AllocatorCreateInfo> pCreateInfo,
        Ref<AllocatorHandle> pAllocator
    );

    [NativeName("vmaCreateBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
    Silk.NET.Vulkan.Result CreateBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
    Silk.NET.Vulkan.Result CreateBuffer(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreateBufferWithAlignment")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
    Silk.NET.Vulkan.Result CreateBufferWithAlignment(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        ulong minAlignment,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateBufferWithAlignment")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
    Silk.NET.Vulkan.Result CreateBufferWithAlignment(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        ulong minAlignment,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreateDedicatedBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
    Silk.NET.Vulkan.Result CreateDedicatedBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        void* pMemoryAllocateNext,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateDedicatedBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
    Silk.NET.Vulkan.Result CreateDedicatedBuffer(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreateDedicatedImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
    Silk.NET.Vulkan.Result CreateDedicatedImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        void* pMemoryAllocateNext,
        Silk.NET.Vulkan.ImageHandle* pImage,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateDedicatedImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
    Silk.NET.Vulkan.Result CreateDedicatedImage(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreateImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
    Silk.NET.Vulkan.Result CreateImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
    Silk.NET.Vulkan.Result CreateImage(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreatePool")]
    [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
    Silk.NET.Vulkan.Result CreatePool(
        AllocatorHandle allocator,
        PoolCreateInfo* pCreateInfo,
        PoolHandle* pPool
    );

    [NativeName("vmaCreatePool")]
    [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
    Silk.NET.Vulkan.Result CreatePool(
        AllocatorHandle allocator,
        Ref<PoolCreateInfo> pCreateInfo,
        Ref<PoolHandle> pPool
    );

    [NativeName("vmaCreateVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
    Silk.NET.Vulkan.Result CreateVirtualBlock(
        VirtualBlockCreateInfo* pCreateInfo,
        VirtualBlockHandle* pVirtualBlock
    );

    [NativeName("vmaCreateVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
    Silk.NET.Vulkan.Result CreateVirtualBlock(
        Ref<VirtualBlockCreateInfo> pCreateInfo,
        Ref<VirtualBlockHandle> pVirtualBlock
    );

    [NativeName("vmaDestroyAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyAllocator")]
    void DestroyAllocator(AllocatorHandle allocator);

    [NativeName("vmaDestroyBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyBuffer")]
    void DestroyBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        AllocationHandle allocation
    );

    [NativeName("vmaDestroyImage")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyImage")]
    void DestroyImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        AllocationHandle allocation
    );

    [NativeName("vmaDestroyPool")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyPool")]
    void DestroyPool(AllocatorHandle allocator, PoolHandle pool);

    [NativeName("vmaDestroyVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyVirtualBlock")]
    void DestroyVirtualBlock(VirtualBlockHandle virtualBlock);

    [NativeName("vmaEndDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
    void EndDefragmentation(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationStats* pStats
    );

    [NativeName("vmaEndDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
    void EndDefragmentation(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationStats> pStats
    );

    [NativeName("vmaEndDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
    Silk.NET.Vulkan.Result EndDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationPassMoveInfo* pPassInfo
    );

    [NativeName("vmaEndDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
    Silk.NET.Vulkan.Result EndDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationPassMoveInfo> pPassInfo
    );

    [NativeName("vmaFindMemoryTypeIndex")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
    Silk.NET.Vulkan.Result FindMemoryTypeIndex(
        AllocatorHandle allocator,
        uint memoryTypeBits,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndex")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
    Silk.NET.Vulkan.Result FindMemoryTypeIndex(
        AllocatorHandle allocator,
        uint memoryTypeBits,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
    Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
    Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
    Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
    Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    );

    [NativeName("vmaFlushAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocation")]
    Silk.NET.Vulkan.Result FlushAllocation(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong offset,
        ulong size
    );

    [NativeName("vmaFlushAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
    Silk.NET.Vulkan.Result FlushAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        AllocationHandle* allocations,
        ulong* offsets,
        ulong* sizes
    );

    [NativeName("vmaFlushAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
    Silk.NET.Vulkan.Result FlushAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        Ref<AllocationHandle> allocations,
        Ref<ulong> offsets,
        Ref<ulong> sizes
    );

    [NativeName("vmaFreeMemory")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemory")]
    void FreeMemory(AllocatorHandle allocator, AllocationHandle allocation);

    [NativeName("vmaFreeMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
    void FreeMemoryPages(
        AllocatorHandle allocator,
        nuint allocationCount,
        AllocationHandle* pAllocations
    );

    [NativeName("vmaFreeMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
    void FreeMemoryPages(
        AllocatorHandle allocator,
        nuint allocationCount,
        Ref<AllocationHandle> pAllocations
    );

    [NativeName("vmaFreeStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
    void FreeStatsString(AllocatorHandle allocator, sbyte* pStatsString);

    [NativeName("vmaFreeStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
    void FreeStatsString(AllocatorHandle allocator, Ref<sbyte> pStatsString);

    [NativeName("vmaFreeVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
    void FreeVirtualBlockStatsString(VirtualBlockHandle virtualBlock, sbyte* pStatsString);

    [NativeName("vmaFreeVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
    void FreeVirtualBlockStatsString(VirtualBlockHandle virtualBlock, Ref<sbyte> pStatsString);

    [NativeName("vmaGetAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
    void GetAllocationInfo(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaGetAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
    void GetAllocationInfo(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaGetAllocationInfo2")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
    void GetAllocationInfo2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        AllocationInfo2* pAllocationInfo
    );

    [NativeName("vmaGetAllocationInfo2")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
    void GetAllocationInfo2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<AllocationInfo2> pAllocationInfo
    );

    [NativeName("vmaGetAllocationMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
    void GetAllocationMemoryProperties(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
    );

    [NativeName("vmaGetAllocationMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
    void GetAllocationMemoryProperties(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
    );

    [NativeName("vmaGetAllocatorInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
    void GetAllocatorInfo(AllocatorHandle allocator, AllocatorInfo* pAllocatorInfo);

    [NativeName("vmaGetAllocatorInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
    void GetAllocatorInfo(AllocatorHandle allocator, Ref<AllocatorInfo> pAllocatorInfo);

    [NativeName("vmaGetHeapBudgets")]
    [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
    void GetHeapBudgets(AllocatorHandle allocator, Budget* pBudgets);

    [NativeName("vmaGetHeapBudgets")]
    [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
    void GetHeapBudgets(AllocatorHandle allocator, Ref<Budget> pBudgets);

    [NativeName("vmaGetMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
    void GetMemoryProperties(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** ppPhysicalDeviceMemoryProperties
    );

    [NativeName("vmaGetMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
    void GetMemoryProperties(
        AllocatorHandle allocator,
        Ref2D<Silk.NET.Vulkan.PhysicalDeviceMemoryProperties> ppPhysicalDeviceMemoryProperties
    );

    [NativeName("vmaGetMemoryTypeProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
    void GetMemoryTypeProperties(
        AllocatorHandle allocator,
        uint memoryTypeIndex,
        Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
    );

    [NativeName("vmaGetMemoryTypeProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
    void GetMemoryTypeProperties(
        AllocatorHandle allocator,
        uint memoryTypeIndex,
        Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
    );

    [NativeName("vmaGetPhysicalDeviceProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
    void GetPhysicalDeviceProperties(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.PhysicalDeviceProperties** ppPhysicalDeviceProperties
    );

    [NativeName("vmaGetPhysicalDeviceProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
    void GetPhysicalDeviceProperties(
        AllocatorHandle allocator,
        Ref2D<Silk.NET.Vulkan.PhysicalDeviceProperties> ppPhysicalDeviceProperties
    );

    [NativeName("vmaGetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
    void GetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte** ppName);

    [NativeName("vmaGetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
    void GetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref2D<sbyte> ppName);

    [NativeName("vmaGetPoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
    void GetPoolStatistics(AllocatorHandle allocator, PoolHandle pool, Statistics* pPoolStats);

    [NativeName("vmaGetPoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
    void GetPoolStatistics(AllocatorHandle allocator, PoolHandle pool, Ref<Statistics> pPoolStats);

    [NativeName("vmaGetVirtualAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
    void GetVirtualAllocationInfo(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        VirtualAllocationInfo* pVirtualAllocInfo
    );

    [NativeName("vmaGetVirtualAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
    void GetVirtualAllocationInfo(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        Ref<VirtualAllocationInfo> pVirtualAllocInfo
    );

    [NativeName("vmaGetVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
    void GetVirtualBlockStatistics(VirtualBlockHandle virtualBlock, Statistics* pStats);

    [NativeName("vmaGetVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
    void GetVirtualBlockStatistics(VirtualBlockHandle virtualBlock, Ref<Statistics> pStats);

    [NativeName("vmaInvalidateAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocation")]
    Silk.NET.Vulkan.Result InvalidateAllocation(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong offset,
        ulong size
    );

    [NativeName("vmaInvalidateAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
    Silk.NET.Vulkan.Result InvalidateAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        AllocationHandle* allocations,
        ulong* offsets,
        ulong* sizes
    );

    [NativeName("vmaInvalidateAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
    Silk.NET.Vulkan.Result InvalidateAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        Ref<AllocationHandle> allocations,
        Ref<ulong> offsets,
        Ref<ulong> sizes
    );

    [NativeName("vmaIsVirtualBlockEmpty")]
    [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
    MaybeBool<uint> IsVirtualBlockEmpty(VirtualBlockHandle virtualBlock);

    [NativeName("vmaIsVirtualBlockEmpty")]
    [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
    uint IsVirtualBlockEmptyRaw(VirtualBlockHandle virtualBlock);

    [NativeName("vmaMapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
    Silk.NET.Vulkan.Result MapMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        void** ppData
    );

    [NativeName("vmaMapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
    Silk.NET.Vulkan.Result MapMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref2D ppData
    );

    [NativeName("vmaSetAllocationName")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
    void SetAllocationName(AllocatorHandle allocator, AllocationHandle allocation, sbyte* pName);

    [NativeName("vmaSetAllocationName")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
    void SetAllocationName(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<sbyte> pName
    );

    [NativeName("vmaSetAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
    void SetAllocationUserData(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        void* pUserData
    );

    [NativeName("vmaSetAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
    void SetAllocationUserData(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref pUserData
    );

    [NativeName("vmaSetCurrentFrameIndex")]
    [NativeFunction("vma", EntryPoint = "vmaSetCurrentFrameIndex")]
    void SetCurrentFrameIndex(AllocatorHandle allocator, uint frameIndex);

    [NativeName("vmaSetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
    void SetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte* pName);

    [NativeName("vmaSetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
    void SetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref<sbyte> pName);

    [NativeName("vmaSetVirtualAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
    void SetVirtualAllocationUserData(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        void* pUserData
    );

    [NativeName("vmaSetVirtualAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
    void SetVirtualAllocationUserData(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        Ref pUserData
    );

    [NativeName("vmaUnmapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaUnmapMemory")]
    void UnmapMemory(AllocatorHandle allocator, AllocationHandle allocation);

    [NativeName("vmaVirtualAllocate")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
    Silk.NET.Vulkan.Result VirtualAllocate(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationCreateInfo* pCreateInfo,
        VirtualAllocationHandle* pAllocation,
        ulong* pOffset
    );

    [NativeName("vmaVirtualAllocate")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
    Silk.NET.Vulkan.Result VirtualAllocate(
        VirtualBlockHandle virtualBlock,
        Ref<VirtualAllocationCreateInfo> pCreateInfo,
        Ref<VirtualAllocationHandle> pAllocation,
        Ref<ulong> pOffset
    );

    [NativeName("vmaVirtualFree")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualFree")]
    void VirtualFree(VirtualBlockHandle virtualBlock, VirtualAllocationHandle allocation);
}
