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
        static abstract VkResult AllocateDedicatedMemory(
            AllocatorTHandle allocator,
            VkMemoryRequirementsHandle pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            void* pMemoryAllocateNext,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateDedicatedMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
        static abstract VkResult AllocateDedicatedMemory(
            AllocatorTHandle allocator,
            VkMemoryRequirementsHandle pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        static abstract VkResult AllocateMemory(
            AllocatorTHandle allocator,
            VkMemoryRequirementsHandle pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        static abstract VkResult AllocateMemory(
            AllocatorTHandle allocator,
            VkMemoryRequirementsHandle pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        static abstract VkResult AllocateMemoryForBuffer(
            AllocatorTHandle allocator,
            VkBufferTHandle buffer,
            AllocationCreateInfo* pCreateInfo,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        static abstract VkResult AllocateMemoryForBuffer(
            AllocatorTHandle allocator,
            VkBufferTHandle buffer,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        static abstract VkResult AllocateMemoryForImage(
            AllocatorTHandle allocator,
            VkImageTHandle image,
            AllocationCreateInfo* pCreateInfo,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        static abstract VkResult AllocateMemoryForImage(
            AllocatorTHandle allocator,
            VkImageTHandle image,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        static abstract VkResult AllocateMemoryPages(
            AllocatorTHandle allocator,
            VkMemoryRequirementsHandle pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            nuint allocationCount,
            AllocationTHandle* pAllocations,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        static abstract VkResult AllocateMemoryPages(
            AllocatorTHandle allocator,
            VkMemoryRequirementsHandle pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            nuint allocationCount,
            Ref<AllocationTHandle> pAllocations,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        static abstract VkResult BeginDefragmentation(
            AllocatorTHandle allocator,
            DefragmentationInfo* pInfo,
            DefragmentationContextTHandle* pContext
        );

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        static abstract VkResult BeginDefragmentation(
            AllocatorTHandle allocator,
            Ref<DefragmentationInfo> pInfo,
            Ref<DefragmentationContextTHandle> pContext
        );

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        static abstract VkResult BeginDefragmentationPass(
            AllocatorTHandle allocator,
            DefragmentationContextTHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        );

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        static abstract VkResult BeginDefragmentationPass(
            AllocatorTHandle allocator,
            DefragmentationContextTHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        );

        [NativeName("vmaBindBufferMemory")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory")]
        static abstract VkResult BindBufferMemory(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            VkBufferTHandle buffer
        );

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        static abstract VkResult BindBufferMemory2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong allocationLocalOffset,
            VkBufferTHandle buffer,
            void* pNext
        );

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        static abstract VkResult BindBufferMemory2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong allocationLocalOffset,
            VkBufferTHandle buffer,
            Ref pNext
        );

        [NativeName("vmaBindImageMemory")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory")]
        static abstract VkResult BindImageMemory(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            VkImageTHandle image
        );

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        static abstract VkResult BindImageMemory2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong allocationLocalOffset,
            VkImageTHandle image,
            void* pNext
        );

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        static abstract VkResult BindImageMemory2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong allocationLocalOffset,
            VkImageTHandle image,
            Ref pNext
        );

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        static abstract void BuildStatsString(
            AllocatorTHandle allocator,
            sbyte** ppStatsString,
            uint detailedMap
        );

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        static abstract void BuildStatsString(
            AllocatorTHandle allocator,
            Ref2D<sbyte> ppStatsString,
            uint detailedMap
        );

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        static abstract void BuildVirtualBlockStatsString(
            VirtualBlockTHandle virtualBlock,
            sbyte** ppStatsString,
            uint detailedMap
        );

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        static abstract void BuildVirtualBlockStatsString(
            VirtualBlockTHandle virtualBlock,
            Ref2D<sbyte> ppStatsString,
            uint detailedMap
        );

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        static abstract void CalculatePoolStatistics(
            AllocatorTHandle allocator,
            PoolTHandle pool,
            DetailedStatistics* pPoolStats
        );

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        static abstract void CalculatePoolStatistics(
            AllocatorTHandle allocator,
            PoolTHandle pool,
            Ref<DetailedStatistics> pPoolStats
        );

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        static abstract void CalculateStatistics(
            AllocatorTHandle allocator,
            TotalStatistics* pStats
        );

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        static abstract void CalculateStatistics(
            AllocatorTHandle allocator,
            Ref<TotalStatistics> pStats
        );

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        static abstract void CalculateVirtualBlockStatistics(
            VirtualBlockTHandle virtualBlock,
            DetailedStatistics* pStats
        );

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        static abstract void CalculateVirtualBlockStatistics(
            VirtualBlockTHandle virtualBlock,
            Ref<DetailedStatistics> pStats
        );

        [NativeName("vmaCheckCorruption")]
        [NativeFunction("vma", EntryPoint = "vmaCheckCorruption")]
        static abstract VkResult CheckCorruption(AllocatorTHandle allocator, uint memoryTypeBits);

        [NativeName("vmaCheckPoolCorruption")]
        [NativeFunction("vma", EntryPoint = "vmaCheckPoolCorruption")]
        static abstract VkResult CheckPoolCorruption(AllocatorTHandle allocator, PoolTHandle pool);

        [NativeName("vmaClearVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaClearVirtualBlock")]
        static abstract void ClearVirtualBlock(VirtualBlockTHandle virtualBlock);

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        static abstract VkResult CopyAllocationToMemory(
            AllocatorTHandle allocator,
            AllocationTHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            void* pDstHostPointer,
            ulong size
        );

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        static abstract VkResult CopyAllocationToMemory(
            AllocatorTHandle allocator,
            AllocationTHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            Ref pDstHostPointer,
            ulong size
        );

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        static abstract VkResult CopyMemoryToAllocation(
            AllocatorTHandle allocator,
            void* pSrcHostPointer,
            AllocationTHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        );

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        static abstract VkResult CopyMemoryToAllocation(
            AllocatorTHandle allocator,
            Ref pSrcHostPointer,
            AllocationTHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        );

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        static abstract VkResult CreateAliasingBuffer(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            VkBufferTHandle* pBuffer
        );

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        static abstract VkResult CreateAliasingBuffer(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            Ref<VkBufferTHandle> pBuffer
        );

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        static abstract VkResult CreateAliasingBuffer2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong allocationLocalOffset,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            VkBufferTHandle* pBuffer
        );

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        static abstract VkResult CreateAliasingBuffer2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong allocationLocalOffset,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            Ref<VkBufferTHandle> pBuffer
        );

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        static abstract VkResult CreateAliasingImage(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            VkImageCreateInfoHandle pImageCreateInfo,
            VkImageTHandle* pImage
        );

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        static abstract VkResult CreateAliasingImage(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            VkImageCreateInfoHandle pImageCreateInfo,
            Ref<VkImageTHandle> pImage
        );

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        static abstract VkResult CreateAliasingImage2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong allocationLocalOffset,
            VkImageCreateInfoHandle pImageCreateInfo,
            VkImageTHandle* pImage
        );

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        static abstract VkResult CreateAliasingImage2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong allocationLocalOffset,
            VkImageCreateInfoHandle pImageCreateInfo,
            Ref<VkImageTHandle> pImage
        );

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        static abstract VkResult CreateAllocator(
            AllocatorCreateInfo* pCreateInfo,
            AllocatorTHandle* pAllocator
        );

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        static abstract VkResult CreateAllocator(
            Ref<AllocatorCreateInfo> pCreateInfo,
            Ref<AllocatorTHandle> pAllocator
        );

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        static abstract VkResult CreateBuffer(
            AllocatorTHandle allocator,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            VkBufferTHandle* pBuffer,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        static abstract VkResult CreateBuffer(
            AllocatorTHandle allocator,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<VkBufferTHandle> pBuffer,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreateBufferWithAlignment")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
        static abstract VkResult CreateBufferWithAlignment(
            AllocatorTHandle allocator,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            ulong minAlignment,
            VkBufferTHandle* pBuffer,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateBufferWithAlignment")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
        static abstract VkResult CreateBufferWithAlignment(
            AllocatorTHandle allocator,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            ulong minAlignment,
            Ref<VkBufferTHandle> pBuffer,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreateDedicatedBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
        static abstract VkResult CreateDedicatedBuffer(
            AllocatorTHandle allocator,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            void* pMemoryAllocateNext,
            VkBufferTHandle* pBuffer,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateDedicatedBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
        static abstract VkResult CreateDedicatedBuffer(
            AllocatorTHandle allocator,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<VkBufferTHandle> pBuffer,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreateDedicatedImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
        static abstract VkResult CreateDedicatedImage(
            AllocatorTHandle allocator,
            VkImageCreateInfoHandle pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            void* pMemoryAllocateNext,
            VkImageTHandle* pImage,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateDedicatedImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
        static abstract VkResult CreateDedicatedImage(
            AllocatorTHandle allocator,
            VkImageCreateInfoHandle pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<VkImageTHandle> pImage,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        static abstract VkResult CreateImage(
            AllocatorTHandle allocator,
            VkImageCreateInfoHandle pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            VkImageTHandle* pImage,
            AllocationTHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        static abstract VkResult CreateImage(
            AllocatorTHandle allocator,
            VkImageCreateInfoHandle pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<VkImageTHandle> pImage,
            Ref<AllocationTHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        static abstract VkResult CreatePool(
            AllocatorTHandle allocator,
            PoolCreateInfo* pCreateInfo,
            PoolTHandle* pPool
        );

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        static abstract VkResult CreatePool(
            AllocatorTHandle allocator,
            Ref<PoolCreateInfo> pCreateInfo,
            Ref<PoolTHandle> pPool
        );

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        static abstract VkResult CreateVirtualBlock(
            VirtualBlockCreateInfo* pCreateInfo,
            VirtualBlockTHandle* pVirtualBlock
        );

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        static abstract VkResult CreateVirtualBlock(
            Ref<VirtualBlockCreateInfo> pCreateInfo,
            Ref<VirtualBlockTHandle> pVirtualBlock
        );

        [NativeName("vmaDestroyAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyAllocator")]
        static abstract void DestroyAllocator(AllocatorTHandle allocator);

        [NativeName("vmaDestroyBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyBuffer")]
        static abstract void DestroyBuffer(
            AllocatorTHandle allocator,
            VkBufferTHandle buffer,
            AllocationTHandle allocation
        );

        [NativeName("vmaDestroyImage")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyImage")]
        static abstract void DestroyImage(
            AllocatorTHandle allocator,
            VkImageTHandle image,
            AllocationTHandle allocation
        );

        [NativeName("vmaDestroyPool")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyPool")]
        static abstract void DestroyPool(AllocatorTHandle allocator, PoolTHandle pool);

        [NativeName("vmaDestroyVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyVirtualBlock")]
        static abstract void DestroyVirtualBlock(VirtualBlockTHandle virtualBlock);

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        static abstract void EndDefragmentation(
            AllocatorTHandle allocator,
            DefragmentationContextTHandle context,
            DefragmentationStats* pStats
        );

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        static abstract void EndDefragmentation(
            AllocatorTHandle allocator,
            DefragmentationContextTHandle context,
            Ref<DefragmentationStats> pStats
        );

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        static abstract VkResult EndDefragmentationPass(
            AllocatorTHandle allocator,
            DefragmentationContextTHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        );

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        static abstract VkResult EndDefragmentationPass(
            AllocatorTHandle allocator,
            DefragmentationContextTHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        );

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        static abstract VkResult FindMemoryTypeIndex(
            AllocatorTHandle allocator,
            uint memoryTypeBits,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        static abstract VkResult FindMemoryTypeIndex(
            AllocatorTHandle allocator,
            uint memoryTypeBits,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        static abstract VkResult FindMemoryTypeIndexForBufferInfo(
            AllocatorTHandle allocator,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        static abstract VkResult FindMemoryTypeIndexForBufferInfo(
            AllocatorTHandle allocator,
            VkBufferCreateInfoHandle pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        static abstract VkResult FindMemoryTypeIndexForImageInfo(
            AllocatorTHandle allocator,
            VkImageCreateInfoHandle pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        static abstract VkResult FindMemoryTypeIndexForImageInfo(
            AllocatorTHandle allocator,
            VkImageCreateInfoHandle pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        );

        [NativeName("vmaFlushAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocation")]
        static abstract VkResult FlushAllocation(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong offset,
            ulong size
        );

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        static abstract VkResult FlushAllocations(
            AllocatorTHandle allocator,
            uint allocationCount,
            AllocationTHandle* allocations,
            ulong* offsets,
            ulong* sizes
        );

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        static abstract VkResult FlushAllocations(
            AllocatorTHandle allocator,
            uint allocationCount,
            Ref<AllocationTHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        );

        [NativeName("vmaFreeMemory")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemory")]
        static abstract void FreeMemory(AllocatorTHandle allocator, AllocationTHandle allocation);

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        static abstract void FreeMemoryPages(
            AllocatorTHandle allocator,
            nuint allocationCount,
            AllocationTHandle* pAllocations
        );

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        static abstract void FreeMemoryPages(
            AllocatorTHandle allocator,
            nuint allocationCount,
            Ref<AllocationTHandle> pAllocations
        );

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        static abstract void FreeStatsString(AllocatorTHandle allocator, sbyte* pStatsString);

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        static abstract void FreeStatsString(AllocatorTHandle allocator, Ref<sbyte> pStatsString);

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        static abstract void FreeVirtualBlockStatsString(
            VirtualBlockTHandle virtualBlock,
            sbyte* pStatsString
        );

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        static abstract void FreeVirtualBlockStatsString(
            VirtualBlockTHandle virtualBlock,
            Ref<sbyte> pStatsString
        );

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        static abstract void GetAllocationInfo(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        static abstract void GetAllocationInfo(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            Ref<AllocationInfo> pAllocationInfo
        );

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        static abstract void GetAllocationInfo2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            AllocationInfo2* pAllocationInfo
        );

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        static abstract void GetAllocationInfo2(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            Ref<AllocationInfo2> pAllocationInfo
        );

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        static abstract void GetAllocationMemoryProperties(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            uint* pFlags
        );

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        static abstract void GetAllocationMemoryProperties(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            Ref<uint> pFlags
        );

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        static abstract void GetAllocatorInfo(
            AllocatorTHandle allocator,
            AllocatorInfo* pAllocatorInfo
        );

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        static abstract void GetAllocatorInfo(
            AllocatorTHandle allocator,
            Ref<AllocatorInfo> pAllocatorInfo
        );

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        static abstract void GetHeapBudgets(AllocatorTHandle allocator, Budget* pBudgets);

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        static abstract void GetHeapBudgets(AllocatorTHandle allocator, Ref<Budget> pBudgets);

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        static abstract void GetMemoryProperties(
            AllocatorTHandle allocator,
            VkPhysicalDeviceMemoryPropertiesHandle* ppPhysicalDeviceMemoryProperties
        );

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        static abstract void GetMemoryProperties(
            AllocatorTHandle allocator,
            Ref<VkPhysicalDeviceMemoryPropertiesHandle> ppPhysicalDeviceMemoryProperties
        );

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        static abstract void GetMemoryTypeProperties(
            AllocatorTHandle allocator,
            uint memoryTypeIndex,
            uint* pFlags
        );

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        static abstract void GetMemoryTypeProperties(
            AllocatorTHandle allocator,
            uint memoryTypeIndex,
            Ref<uint> pFlags
        );

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        static abstract void GetPhysicalDeviceProperties(
            AllocatorTHandle allocator,
            VkPhysicalDevicePropertiesHandle* ppPhysicalDeviceProperties
        );

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        static abstract void GetPhysicalDeviceProperties(
            AllocatorTHandle allocator,
            Ref<VkPhysicalDevicePropertiesHandle> ppPhysicalDeviceProperties
        );

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        static abstract void GetPoolName(
            AllocatorTHandle allocator,
            PoolTHandle pool,
            sbyte** ppName
        );

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        static abstract void GetPoolName(
            AllocatorTHandle allocator,
            PoolTHandle pool,
            Ref2D<sbyte> ppName
        );

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        static abstract void GetPoolStatistics(
            AllocatorTHandle allocator,
            PoolTHandle pool,
            Statistics* pPoolStats
        );

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        static abstract void GetPoolStatistics(
            AllocatorTHandle allocator,
            PoolTHandle pool,
            Ref<Statistics> pPoolStats
        );

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        static abstract void GetVirtualAllocationInfo(
            VirtualBlockTHandle virtualBlock,
            VirtualAllocationTHandle allocation,
            VirtualAllocationInfo* pVirtualAllocInfo
        );

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        static abstract void GetVirtualAllocationInfo(
            VirtualBlockTHandle virtualBlock,
            VirtualAllocationTHandle allocation,
            Ref<VirtualAllocationInfo> pVirtualAllocInfo
        );

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        static abstract void GetVirtualBlockStatistics(
            VirtualBlockTHandle virtualBlock,
            Statistics* pStats
        );

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        static abstract void GetVirtualBlockStatistics(
            VirtualBlockTHandle virtualBlock,
            Ref<Statistics> pStats
        );

        [NativeName("vmaInvalidateAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocation")]
        static abstract VkResult InvalidateAllocation(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            ulong offset,
            ulong size
        );

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        static abstract VkResult InvalidateAllocations(
            AllocatorTHandle allocator,
            uint allocationCount,
            AllocationTHandle* allocations,
            ulong* offsets,
            ulong* sizes
        );

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        static abstract VkResult InvalidateAllocations(
            AllocatorTHandle allocator,
            uint allocationCount,
            Ref<AllocationTHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        );

        [NativeName("vmaIsVirtualBlockEmpty")]
        [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
        static abstract uint IsVirtualBlockEmpty(VirtualBlockTHandle virtualBlock);

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        static abstract VkResult MapMemory(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            void** ppData
        );

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        static abstract VkResult MapMemory(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            Ref2D ppData
        );

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        static abstract void SetAllocationName(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            sbyte* pName
        );

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        static abstract void SetAllocationName(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            Ref<sbyte> pName
        );

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        static abstract void SetAllocationUserData(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            void* pUserData
        );

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        static abstract void SetAllocationUserData(
            AllocatorTHandle allocator,
            AllocationTHandle allocation,
            Ref pUserData
        );

        [NativeName("vmaSetCurrentFrameIndex")]
        [NativeFunction("vma", EntryPoint = "vmaSetCurrentFrameIndex")]
        static abstract void SetCurrentFrameIndex(AllocatorTHandle allocator, uint frameIndex);

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        static abstract void SetPoolName(
            AllocatorTHandle allocator,
            PoolTHandle pool,
            sbyte* pName
        );

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        static abstract void SetPoolName(
            AllocatorTHandle allocator,
            PoolTHandle pool,
            Ref<sbyte> pName
        );

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        static abstract void SetVirtualAllocationUserData(
            VirtualBlockTHandle virtualBlock,
            VirtualAllocationTHandle allocation,
            void* pUserData
        );

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        static abstract void SetVirtualAllocationUserData(
            VirtualBlockTHandle virtualBlock,
            VirtualAllocationTHandle allocation,
            Ref pUserData
        );

        [NativeName("vmaUnmapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaUnmapMemory")]
        static abstract void UnmapMemory(AllocatorTHandle allocator, AllocationTHandle allocation);

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        static abstract VkResult VirtualAllocate(
            VirtualBlockTHandle virtualBlock,
            VirtualAllocationCreateInfo* pCreateInfo,
            VirtualAllocationTHandle* pAllocation,
            ulong* pOffset
        );

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        static abstract VkResult VirtualAllocate(
            VirtualBlockTHandle virtualBlock,
            Ref<VirtualAllocationCreateInfo> pCreateInfo,
            Ref<VirtualAllocationTHandle> pAllocation,
            Ref<ulong> pOffset
        );

        [NativeName("vmaVirtualFree")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualFree")]
        static abstract void VirtualFree(
            VirtualBlockTHandle virtualBlock,
            VirtualAllocationTHandle allocation
        );
    }

    [NativeName("vmaAllocateDedicatedMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
    VkResult AllocateDedicatedMemory(
        AllocatorTHandle allocator,
        VkMemoryRequirementsHandle pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        void* pMemoryAllocateNext,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateDedicatedMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
    VkResult AllocateDedicatedMemory(
        AllocatorTHandle allocator,
        VkMemoryRequirementsHandle pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaAllocateMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
    VkResult AllocateMemory(
        AllocatorTHandle allocator,
        VkMemoryRequirementsHandle pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
    VkResult AllocateMemory(
        AllocatorTHandle allocator,
        VkMemoryRequirementsHandle pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryForBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
    VkResult AllocateMemoryForBuffer(
        AllocatorTHandle allocator,
        VkBufferTHandle buffer,
        AllocationCreateInfo* pCreateInfo,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryForBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
    VkResult AllocateMemoryForBuffer(
        AllocatorTHandle allocator,
        VkBufferTHandle buffer,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryForImage")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
    VkResult AllocateMemoryForImage(
        AllocatorTHandle allocator,
        VkImageTHandle image,
        AllocationCreateInfo* pCreateInfo,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryForImage")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
    VkResult AllocateMemoryForImage(
        AllocatorTHandle allocator,
        VkImageTHandle image,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
    VkResult AllocateMemoryPages(
        AllocatorTHandle allocator,
        VkMemoryRequirementsHandle pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        nuint allocationCount,
        AllocationTHandle* pAllocations,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaAllocateMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
    VkResult AllocateMemoryPages(
        AllocatorTHandle allocator,
        VkMemoryRequirementsHandle pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        nuint allocationCount,
        Ref<AllocationTHandle> pAllocations,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaBeginDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
    VkResult BeginDefragmentation(
        AllocatorTHandle allocator,
        DefragmentationInfo* pInfo,
        DefragmentationContextTHandle* pContext
    );

    [NativeName("vmaBeginDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
    VkResult BeginDefragmentation(
        AllocatorTHandle allocator,
        Ref<DefragmentationInfo> pInfo,
        Ref<DefragmentationContextTHandle> pContext
    );

    [NativeName("vmaBeginDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
    VkResult BeginDefragmentationPass(
        AllocatorTHandle allocator,
        DefragmentationContextTHandle context,
        DefragmentationPassMoveInfo* pPassInfo
    );

    [NativeName("vmaBeginDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
    VkResult BeginDefragmentationPass(
        AllocatorTHandle allocator,
        DefragmentationContextTHandle context,
        Ref<DefragmentationPassMoveInfo> pPassInfo
    );

    [NativeName("vmaBindBufferMemory")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory")]
    VkResult BindBufferMemory(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        VkBufferTHandle buffer
    );

    [NativeName("vmaBindBufferMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
    VkResult BindBufferMemory2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong allocationLocalOffset,
        VkBufferTHandle buffer,
        void* pNext
    );

    [NativeName("vmaBindBufferMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
    VkResult BindBufferMemory2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong allocationLocalOffset,
        VkBufferTHandle buffer,
        Ref pNext
    );

    [NativeName("vmaBindImageMemory")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory")]
    VkResult BindImageMemory(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        VkImageTHandle image
    );

    [NativeName("vmaBindImageMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
    VkResult BindImageMemory2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong allocationLocalOffset,
        VkImageTHandle image,
        void* pNext
    );

    [NativeName("vmaBindImageMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
    VkResult BindImageMemory2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong allocationLocalOffset,
        VkImageTHandle image,
        Ref pNext
    );

    [NativeName("vmaBuildStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
    void BuildStatsString(AllocatorTHandle allocator, sbyte** ppStatsString, uint detailedMap);

    [NativeName("vmaBuildStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
    void BuildStatsString(AllocatorTHandle allocator, Ref2D<sbyte> ppStatsString, uint detailedMap);

    [NativeName("vmaBuildVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
    void BuildVirtualBlockStatsString(
        VirtualBlockTHandle virtualBlock,
        sbyte** ppStatsString,
        uint detailedMap
    );

    [NativeName("vmaBuildVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
    void BuildVirtualBlockStatsString(
        VirtualBlockTHandle virtualBlock,
        Ref2D<sbyte> ppStatsString,
        uint detailedMap
    );

    [NativeName("vmaCalculatePoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
    void CalculatePoolStatistics(
        AllocatorTHandle allocator,
        PoolTHandle pool,
        DetailedStatistics* pPoolStats
    );

    [NativeName("vmaCalculatePoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
    void CalculatePoolStatistics(
        AllocatorTHandle allocator,
        PoolTHandle pool,
        Ref<DetailedStatistics> pPoolStats
    );

    [NativeName("vmaCalculateStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
    void CalculateStatistics(AllocatorTHandle allocator, TotalStatistics* pStats);

    [NativeName("vmaCalculateStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
    void CalculateStatistics(AllocatorTHandle allocator, Ref<TotalStatistics> pStats);

    [NativeName("vmaCalculateVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
    void CalculateVirtualBlockStatistics(
        VirtualBlockTHandle virtualBlock,
        DetailedStatistics* pStats
    );

    [NativeName("vmaCalculateVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
    void CalculateVirtualBlockStatistics(
        VirtualBlockTHandle virtualBlock,
        Ref<DetailedStatistics> pStats
    );

    [NativeName("vmaCheckCorruption")]
    [NativeFunction("vma", EntryPoint = "vmaCheckCorruption")]
    VkResult CheckCorruption(AllocatorTHandle allocator, uint memoryTypeBits);

    [NativeName("vmaCheckPoolCorruption")]
    [NativeFunction("vma", EntryPoint = "vmaCheckPoolCorruption")]
    VkResult CheckPoolCorruption(AllocatorTHandle allocator, PoolTHandle pool);

    [NativeName("vmaClearVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaClearVirtualBlock")]
    void ClearVirtualBlock(VirtualBlockTHandle virtualBlock);

    [NativeName("vmaCopyAllocationToMemory")]
    [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
    VkResult CopyAllocationToMemory(
        AllocatorTHandle allocator,
        AllocationTHandle srcAllocation,
        ulong srcAllocationLocalOffset,
        void* pDstHostPointer,
        ulong size
    );

    [NativeName("vmaCopyAllocationToMemory")]
    [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
    VkResult CopyAllocationToMemory(
        AllocatorTHandle allocator,
        AllocationTHandle srcAllocation,
        ulong srcAllocationLocalOffset,
        Ref pDstHostPointer,
        ulong size
    );

    [NativeName("vmaCopyMemoryToAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
    VkResult CopyMemoryToAllocation(
        AllocatorTHandle allocator,
        void* pSrcHostPointer,
        AllocationTHandle dstAllocation,
        ulong dstAllocationLocalOffset,
        ulong size
    );

    [NativeName("vmaCopyMemoryToAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
    VkResult CopyMemoryToAllocation(
        AllocatorTHandle allocator,
        Ref pSrcHostPointer,
        AllocationTHandle dstAllocation,
        ulong dstAllocationLocalOffset,
        ulong size
    );

    [NativeName("vmaCreateAliasingBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
    VkResult CreateAliasingBuffer(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        VkBufferTHandle* pBuffer
    );

    [NativeName("vmaCreateAliasingBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
    VkResult CreateAliasingBuffer(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        Ref<VkBufferTHandle> pBuffer
    );

    [NativeName("vmaCreateAliasingBuffer2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
    VkResult CreateAliasingBuffer2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong allocationLocalOffset,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        VkBufferTHandle* pBuffer
    );

    [NativeName("vmaCreateAliasingBuffer2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
    VkResult CreateAliasingBuffer2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong allocationLocalOffset,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        Ref<VkBufferTHandle> pBuffer
    );

    [NativeName("vmaCreateAliasingImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
    VkResult CreateAliasingImage(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        VkImageCreateInfoHandle pImageCreateInfo,
        VkImageTHandle* pImage
    );

    [NativeName("vmaCreateAliasingImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
    VkResult CreateAliasingImage(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        VkImageCreateInfoHandle pImageCreateInfo,
        Ref<VkImageTHandle> pImage
    );

    [NativeName("vmaCreateAliasingImage2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
    VkResult CreateAliasingImage2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong allocationLocalOffset,
        VkImageCreateInfoHandle pImageCreateInfo,
        VkImageTHandle* pImage
    );

    [NativeName("vmaCreateAliasingImage2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
    VkResult CreateAliasingImage2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong allocationLocalOffset,
        VkImageCreateInfoHandle pImageCreateInfo,
        Ref<VkImageTHandle> pImage
    );

    [NativeName("vmaCreateAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
    VkResult CreateAllocator(AllocatorCreateInfo* pCreateInfo, AllocatorTHandle* pAllocator);

    [NativeName("vmaCreateAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
    VkResult CreateAllocator(
        Ref<AllocatorCreateInfo> pCreateInfo,
        Ref<AllocatorTHandle> pAllocator
    );

    [NativeName("vmaCreateBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
    VkResult CreateBuffer(
        AllocatorTHandle allocator,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        VkBufferTHandle* pBuffer,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
    VkResult CreateBuffer(
        AllocatorTHandle allocator,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<VkBufferTHandle> pBuffer,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreateBufferWithAlignment")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
    VkResult CreateBufferWithAlignment(
        AllocatorTHandle allocator,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        ulong minAlignment,
        VkBufferTHandle* pBuffer,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateBufferWithAlignment")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
    VkResult CreateBufferWithAlignment(
        AllocatorTHandle allocator,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        ulong minAlignment,
        Ref<VkBufferTHandle> pBuffer,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreateDedicatedBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
    VkResult CreateDedicatedBuffer(
        AllocatorTHandle allocator,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        void* pMemoryAllocateNext,
        VkBufferTHandle* pBuffer,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateDedicatedBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
    VkResult CreateDedicatedBuffer(
        AllocatorTHandle allocator,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<VkBufferTHandle> pBuffer,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreateDedicatedImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
    VkResult CreateDedicatedImage(
        AllocatorTHandle allocator,
        VkImageCreateInfoHandle pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        void* pMemoryAllocateNext,
        VkImageTHandle* pImage,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateDedicatedImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
    VkResult CreateDedicatedImage(
        AllocatorTHandle allocator,
        VkImageCreateInfoHandle pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<VkImageTHandle> pImage,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreateImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
    VkResult CreateImage(
        AllocatorTHandle allocator,
        VkImageCreateInfoHandle pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        VkImageTHandle* pImage,
        AllocationTHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaCreateImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
    VkResult CreateImage(
        AllocatorTHandle allocator,
        VkImageCreateInfoHandle pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<VkImageTHandle> pImage,
        Ref<AllocationTHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaCreatePool")]
    [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
    VkResult CreatePool(
        AllocatorTHandle allocator,
        PoolCreateInfo* pCreateInfo,
        PoolTHandle* pPool
    );

    [NativeName("vmaCreatePool")]
    [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
    VkResult CreatePool(
        AllocatorTHandle allocator,
        Ref<PoolCreateInfo> pCreateInfo,
        Ref<PoolTHandle> pPool
    );

    [NativeName("vmaCreateVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
    VkResult CreateVirtualBlock(
        VirtualBlockCreateInfo* pCreateInfo,
        VirtualBlockTHandle* pVirtualBlock
    );

    [NativeName("vmaCreateVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
    VkResult CreateVirtualBlock(
        Ref<VirtualBlockCreateInfo> pCreateInfo,
        Ref<VirtualBlockTHandle> pVirtualBlock
    );

    [NativeName("vmaDestroyAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyAllocator")]
    void DestroyAllocator(AllocatorTHandle allocator);

    [NativeName("vmaDestroyBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyBuffer")]
    void DestroyBuffer(
        AllocatorTHandle allocator,
        VkBufferTHandle buffer,
        AllocationTHandle allocation
    );

    [NativeName("vmaDestroyImage")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyImage")]
    void DestroyImage(
        AllocatorTHandle allocator,
        VkImageTHandle image,
        AllocationTHandle allocation
    );

    [NativeName("vmaDestroyPool")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyPool")]
    void DestroyPool(AllocatorTHandle allocator, PoolTHandle pool);

    [NativeName("vmaDestroyVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyVirtualBlock")]
    void DestroyVirtualBlock(VirtualBlockTHandle virtualBlock);

    [NativeName("vmaEndDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
    void EndDefragmentation(
        AllocatorTHandle allocator,
        DefragmentationContextTHandle context,
        DefragmentationStats* pStats
    );

    [NativeName("vmaEndDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
    void EndDefragmentation(
        AllocatorTHandle allocator,
        DefragmentationContextTHandle context,
        Ref<DefragmentationStats> pStats
    );

    [NativeName("vmaEndDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
    VkResult EndDefragmentationPass(
        AllocatorTHandle allocator,
        DefragmentationContextTHandle context,
        DefragmentationPassMoveInfo* pPassInfo
    );

    [NativeName("vmaEndDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
    VkResult EndDefragmentationPass(
        AllocatorTHandle allocator,
        DefragmentationContextTHandle context,
        Ref<DefragmentationPassMoveInfo> pPassInfo
    );

    [NativeName("vmaFindMemoryTypeIndex")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
    VkResult FindMemoryTypeIndex(
        AllocatorTHandle allocator,
        uint memoryTypeBits,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndex")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
    VkResult FindMemoryTypeIndex(
        AllocatorTHandle allocator,
        uint memoryTypeBits,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
    VkResult FindMemoryTypeIndexForBufferInfo(
        AllocatorTHandle allocator,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
    VkResult FindMemoryTypeIndexForBufferInfo(
        AllocatorTHandle allocator,
        VkBufferCreateInfoHandle pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
    VkResult FindMemoryTypeIndexForImageInfo(
        AllocatorTHandle allocator,
        VkImageCreateInfoHandle pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    );

    [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
    VkResult FindMemoryTypeIndexForImageInfo(
        AllocatorTHandle allocator,
        VkImageCreateInfoHandle pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    );

    [NativeName("vmaFlushAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocation")]
    VkResult FlushAllocation(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong offset,
        ulong size
    );

    [NativeName("vmaFlushAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
    VkResult FlushAllocations(
        AllocatorTHandle allocator,
        uint allocationCount,
        AllocationTHandle* allocations,
        ulong* offsets,
        ulong* sizes
    );

    [NativeName("vmaFlushAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
    VkResult FlushAllocations(
        AllocatorTHandle allocator,
        uint allocationCount,
        Ref<AllocationTHandle> allocations,
        Ref<ulong> offsets,
        Ref<ulong> sizes
    );

    [NativeName("vmaFreeMemory")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemory")]
    void FreeMemory(AllocatorTHandle allocator, AllocationTHandle allocation);

    [NativeName("vmaFreeMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
    void FreeMemoryPages(
        AllocatorTHandle allocator,
        nuint allocationCount,
        AllocationTHandle* pAllocations
    );

    [NativeName("vmaFreeMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
    void FreeMemoryPages(
        AllocatorTHandle allocator,
        nuint allocationCount,
        Ref<AllocationTHandle> pAllocations
    );

    [NativeName("vmaFreeStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
    void FreeStatsString(AllocatorTHandle allocator, sbyte* pStatsString);

    [NativeName("vmaFreeStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
    void FreeStatsString(AllocatorTHandle allocator, Ref<sbyte> pStatsString);

    [NativeName("vmaFreeVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
    void FreeVirtualBlockStatsString(VirtualBlockTHandle virtualBlock, sbyte* pStatsString);

    [NativeName("vmaFreeVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
    void FreeVirtualBlockStatsString(VirtualBlockTHandle virtualBlock, Ref<sbyte> pStatsString);

    [NativeName("vmaGetAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
    void GetAllocationInfo(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        AllocationInfo* pAllocationInfo
    );

    [NativeName("vmaGetAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
    void GetAllocationInfo(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        Ref<AllocationInfo> pAllocationInfo
    );

    [NativeName("vmaGetAllocationInfo2")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
    void GetAllocationInfo2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        AllocationInfo2* pAllocationInfo
    );

    [NativeName("vmaGetAllocationInfo2")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
    void GetAllocationInfo2(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        Ref<AllocationInfo2> pAllocationInfo
    );

    [NativeName("vmaGetAllocationMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
    void GetAllocationMemoryProperties(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        uint* pFlags
    );

    [NativeName("vmaGetAllocationMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
    void GetAllocationMemoryProperties(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        Ref<uint> pFlags
    );

    [NativeName("vmaGetAllocatorInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
    void GetAllocatorInfo(AllocatorTHandle allocator, AllocatorInfo* pAllocatorInfo);

    [NativeName("vmaGetAllocatorInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
    void GetAllocatorInfo(AllocatorTHandle allocator, Ref<AllocatorInfo> pAllocatorInfo);

    [NativeName("vmaGetHeapBudgets")]
    [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
    void GetHeapBudgets(AllocatorTHandle allocator, Budget* pBudgets);

    [NativeName("vmaGetHeapBudgets")]
    [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
    void GetHeapBudgets(AllocatorTHandle allocator, Ref<Budget> pBudgets);

    [NativeName("vmaGetMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
    void GetMemoryProperties(
        AllocatorTHandle allocator,
        VkPhysicalDeviceMemoryPropertiesHandle* ppPhysicalDeviceMemoryProperties
    );

    [NativeName("vmaGetMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
    void GetMemoryProperties(
        AllocatorTHandle allocator,
        Ref<VkPhysicalDeviceMemoryPropertiesHandle> ppPhysicalDeviceMemoryProperties
    );

    [NativeName("vmaGetMemoryTypeProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
    void GetMemoryTypeProperties(AllocatorTHandle allocator, uint memoryTypeIndex, uint* pFlags);

    [NativeName("vmaGetMemoryTypeProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
    void GetMemoryTypeProperties(
        AllocatorTHandle allocator,
        uint memoryTypeIndex,
        Ref<uint> pFlags
    );

    [NativeName("vmaGetPhysicalDeviceProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
    void GetPhysicalDeviceProperties(
        AllocatorTHandle allocator,
        VkPhysicalDevicePropertiesHandle* ppPhysicalDeviceProperties
    );

    [NativeName("vmaGetPhysicalDeviceProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
    void GetPhysicalDeviceProperties(
        AllocatorTHandle allocator,
        Ref<VkPhysicalDevicePropertiesHandle> ppPhysicalDeviceProperties
    );

    [NativeName("vmaGetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
    void GetPoolName(AllocatorTHandle allocator, PoolTHandle pool, sbyte** ppName);

    [NativeName("vmaGetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
    void GetPoolName(AllocatorTHandle allocator, PoolTHandle pool, Ref2D<sbyte> ppName);

    [NativeName("vmaGetPoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
    void GetPoolStatistics(AllocatorTHandle allocator, PoolTHandle pool, Statistics* pPoolStats);

    [NativeName("vmaGetPoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
    void GetPoolStatistics(
        AllocatorTHandle allocator,
        PoolTHandle pool,
        Ref<Statistics> pPoolStats
    );

    [NativeName("vmaGetVirtualAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
    void GetVirtualAllocationInfo(
        VirtualBlockTHandle virtualBlock,
        VirtualAllocationTHandle allocation,
        VirtualAllocationInfo* pVirtualAllocInfo
    );

    [NativeName("vmaGetVirtualAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
    void GetVirtualAllocationInfo(
        VirtualBlockTHandle virtualBlock,
        VirtualAllocationTHandle allocation,
        Ref<VirtualAllocationInfo> pVirtualAllocInfo
    );

    [NativeName("vmaGetVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
    void GetVirtualBlockStatistics(VirtualBlockTHandle virtualBlock, Statistics* pStats);

    [NativeName("vmaGetVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
    void GetVirtualBlockStatistics(VirtualBlockTHandle virtualBlock, Ref<Statistics> pStats);

    [NativeName("vmaInvalidateAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocation")]
    VkResult InvalidateAllocation(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        ulong offset,
        ulong size
    );

    [NativeName("vmaInvalidateAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
    VkResult InvalidateAllocations(
        AllocatorTHandle allocator,
        uint allocationCount,
        AllocationTHandle* allocations,
        ulong* offsets,
        ulong* sizes
    );

    [NativeName("vmaInvalidateAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
    VkResult InvalidateAllocations(
        AllocatorTHandle allocator,
        uint allocationCount,
        Ref<AllocationTHandle> allocations,
        Ref<ulong> offsets,
        Ref<ulong> sizes
    );

    [NativeName("vmaIsVirtualBlockEmpty")]
    [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
    uint IsVirtualBlockEmpty(VirtualBlockTHandle virtualBlock);

    [NativeName("vmaMapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
    VkResult MapMemory(AllocatorTHandle allocator, AllocationTHandle allocation, void** ppData);

    [NativeName("vmaMapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
    VkResult MapMemory(AllocatorTHandle allocator, AllocationTHandle allocation, Ref2D ppData);

    [NativeName("vmaSetAllocationName")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
    void SetAllocationName(AllocatorTHandle allocator, AllocationTHandle allocation, sbyte* pName);

    [NativeName("vmaSetAllocationName")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
    void SetAllocationName(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        Ref<sbyte> pName
    );

    [NativeName("vmaSetAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
    void SetAllocationUserData(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        void* pUserData
    );

    [NativeName("vmaSetAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
    void SetAllocationUserData(
        AllocatorTHandle allocator,
        AllocationTHandle allocation,
        Ref pUserData
    );

    [NativeName("vmaSetCurrentFrameIndex")]
    [NativeFunction("vma", EntryPoint = "vmaSetCurrentFrameIndex")]
    void SetCurrentFrameIndex(AllocatorTHandle allocator, uint frameIndex);

    [NativeName("vmaSetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
    void SetPoolName(AllocatorTHandle allocator, PoolTHandle pool, sbyte* pName);

    [NativeName("vmaSetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
    void SetPoolName(AllocatorTHandle allocator, PoolTHandle pool, Ref<sbyte> pName);

    [NativeName("vmaSetVirtualAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
    void SetVirtualAllocationUserData(
        VirtualBlockTHandle virtualBlock,
        VirtualAllocationTHandle allocation,
        void* pUserData
    );

    [NativeName("vmaSetVirtualAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
    void SetVirtualAllocationUserData(
        VirtualBlockTHandle virtualBlock,
        VirtualAllocationTHandle allocation,
        Ref pUserData
    );

    [NativeName("vmaUnmapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaUnmapMemory")]
    void UnmapMemory(AllocatorTHandle allocator, AllocationTHandle allocation);

    [NativeName("vmaVirtualAllocate")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
    VkResult VirtualAllocate(
        VirtualBlockTHandle virtualBlock,
        VirtualAllocationCreateInfo* pCreateInfo,
        VirtualAllocationTHandle* pAllocation,
        ulong* pOffset
    );

    [NativeName("vmaVirtualAllocate")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
    VkResult VirtualAllocate(
        VirtualBlockTHandle virtualBlock,
        Ref<VirtualAllocationCreateInfo> pCreateInfo,
        Ref<VirtualAllocationTHandle> pAllocation,
        Ref<ulong> pOffset
    );

    [NativeName("vmaVirtualFree")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualFree")]
    void VirtualFree(VirtualBlockTHandle virtualBlock, VirtualAllocationTHandle allocation);
}
