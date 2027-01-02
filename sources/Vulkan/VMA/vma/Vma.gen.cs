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

public unsafe partial class Vma : IVma, IVma.Static
{
    public partial class DllImport : IVma.Static
    {
        [NativeName("vmaAllocateDedicatedMemory")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaAllocateDedicatedMemory")]
        public static extern Silk.NET.Vulkan.Result AllocateDedicatedMemory(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            void* pMemoryAllocateNext,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateDedicatedMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateDedicatedMemory(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            fixed (
                Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements =
                    pVkMemoryRequirements
            )
            {
                return (Silk.NET.Vulkan.Result)AllocateDedicatedMemory(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaAllocateMemory")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaAllocateMemory")]
        public static extern Silk.NET.Vulkan.Result AllocateMemory(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemory(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            fixed (
                Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements =
                    pVkMemoryRequirements
            )
            {
                return (Silk.NET.Vulkan.Result)AllocateMemory(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaAllocateMemoryForBuffer")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaAllocateMemoryForBuffer")]
        public static extern Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)AllocateMemoryForBuffer(
                    allocator,
                    buffer,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaAllocateMemoryForImage")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaAllocateMemoryForImage")]
        public static extern Silk.NET.Vulkan.Result AllocateMemoryForImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryForImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)AllocateMemoryForImage(
                    allocator,
                    image,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaAllocateMemoryPages")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaAllocateMemoryPages")]
        public static extern Silk.NET.Vulkan.Result AllocateMemoryPages(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            nuint allocationCount,
            AllocationHandle* pAllocations,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryPages(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            nuint allocationCount,
            Ref<AllocationHandle> pAllocations,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocations = pAllocations)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            fixed (
                Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements =
                    pVkMemoryRequirements
            )
            {
                return (Silk.NET.Vulkan.Result)AllocateMemoryPages(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    allocationCount,
                    __dsl_pAllocations,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaBeginDefragmentation")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaBeginDefragmentation")]
        public static extern Silk.NET.Vulkan.Result BeginDefragmentation(
            AllocatorHandle allocator,
            DefragmentationInfo* pInfo,
            DefragmentationContextHandle* pContext
        );

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BeginDefragmentation(
            AllocatorHandle allocator,
            Ref<DefragmentationInfo> pInfo,
            Ref<DefragmentationContextHandle> pContext
        )
        {
            fixed (DefragmentationContextHandle* __dsl_pContext = pContext)
            fixed (DefragmentationInfo* __dsl_pInfo = pInfo)
            {
                return (Silk.NET.Vulkan.Result)BeginDefragmentation(
                    allocator,
                    __dsl_pInfo,
                    __dsl_pContext
                );
            }
        }

        [NativeName("vmaBeginDefragmentationPass")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaBeginDefragmentationPass")]
        public static extern Silk.NET.Vulkan.Result BeginDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        );

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BeginDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        )
        {
            fixed (DefragmentationPassMoveInfo* __dsl_pPassInfo = pPassInfo)
            {
                return (Silk.NET.Vulkan.Result)BeginDefragmentationPass(
                    allocator,
                    context,
                    __dsl_pPassInfo
                );
            }
        }

        [NativeName("vmaBindBufferMemory")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaBindBufferMemory")]
        public static extern Silk.NET.Vulkan.Result BindBufferMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.BufferHandle buffer
        );

        [NativeName("vmaBindBufferMemory2")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaBindBufferMemory2")]
        public static extern Silk.NET.Vulkan.Result BindBufferMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferHandle buffer,
            void* pNext
        );

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BindBufferMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferHandle buffer,
            Ref pNext
        )
        {
            fixed (void* __dsl_pNext = pNext)
            {
                return (Silk.NET.Vulkan.Result)BindBufferMemory2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    buffer,
                    __dsl_pNext
                );
            }
        }

        [NativeName("vmaBindImageMemory")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaBindImageMemory")]
        public static extern Silk.NET.Vulkan.Result BindImageMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.ImageHandle image
        );

        [NativeName("vmaBindImageMemory2")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaBindImageMemory2")]
        public static extern Silk.NET.Vulkan.Result BindImageMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageHandle image,
            void* pNext
        );

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BindImageMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageHandle image,
            Ref pNext
        )
        {
            fixed (void* __dsl_pNext = pNext)
            {
                return (Silk.NET.Vulkan.Result)BindImageMemory2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    image,
                    __dsl_pNext
                );
            }
        }

        [NativeName("vmaBuildStatsString")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaBuildStatsString")]
        public static extern void BuildStatsString(
            AllocatorHandle allocator,
            sbyte** ppStatsString,
            uint detailedMap
        );

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BuildStatsString(
            AllocatorHandle allocator,
            Ref2D<sbyte> ppStatsString,
            MaybeBool<uint> detailedMap
        )
        {
            fixed (sbyte** __dsl_ppStatsString = ppStatsString)
            {
                BuildStatsString(allocator, __dsl_ppStatsString, (uint)detailedMap);
            }
        }

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaBuildVirtualBlockStatsString")]
        public static extern void BuildVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            sbyte** ppStatsString,
            uint detailedMap
        );

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BuildVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            Ref2D<sbyte> ppStatsString,
            MaybeBool<uint> detailedMap
        )
        {
            fixed (sbyte** __dsl_ppStatsString = ppStatsString)
            {
                BuildVirtualBlockStatsString(virtualBlock, __dsl_ppStatsString, (uint)detailedMap);
            }
        }

        [NativeName("vmaCalculatePoolStatistics")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCalculatePoolStatistics")]
        public static extern void CalculatePoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            DetailedStatistics* pPoolStats
        );

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculatePoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<DetailedStatistics> pPoolStats
        )
        {
            fixed (DetailedStatistics* __dsl_pPoolStats = pPoolStats)
            {
                CalculatePoolStatistics(allocator, pool, __dsl_pPoolStats);
            }
        }

        [NativeName("vmaCalculateStatistics")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCalculateStatistics")]
        public static extern void CalculateStatistics(
            AllocatorHandle allocator,
            TotalStatistics* pStats
        );

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculateStatistics(
            AllocatorHandle allocator,
            Ref<TotalStatistics> pStats
        )
        {
            fixed (TotalStatistics* __dsl_pStats = pStats)
            {
                CalculateStatistics(allocator, __dsl_pStats);
            }
        }

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        public static extern void CalculateVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            DetailedStatistics* pStats
        );

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculateVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Ref<DetailedStatistics> pStats
        )
        {
            fixed (DetailedStatistics* __dsl_pStats = pStats)
            {
                CalculateVirtualBlockStatistics(virtualBlock, __dsl_pStats);
            }
        }

        [NativeName("vmaCheckCorruption")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCheckCorruption")]
        public static extern Silk.NET.Vulkan.Result CheckCorruption(
            AllocatorHandle allocator,
            uint memoryTypeBits
        );

        [NativeName("vmaCheckPoolCorruption")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCheckPoolCorruption")]
        public static extern Silk.NET.Vulkan.Result CheckPoolCorruption(
            AllocatorHandle allocator,
            PoolHandle pool
        );

        [NativeName("vmaClearVirtualBlock")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaClearVirtualBlock")]
        public static extern void ClearVirtualBlock(VirtualBlockHandle virtualBlock);

        [NativeName("vmaCopyAllocationToMemory")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCopyAllocationToMemory")]
        public static extern Silk.NET.Vulkan.Result CopyAllocationToMemory(
            AllocatorHandle allocator,
            AllocationHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            void* pDstHostPointer,
            ulong size
        );

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CopyAllocationToMemory(
            AllocatorHandle allocator,
            AllocationHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            Ref pDstHostPointer,
            ulong size
        )
        {
            fixed (void* __dsl_pDstHostPointer = pDstHostPointer)
            {
                return (Silk.NET.Vulkan.Result)CopyAllocationToMemory(
                    allocator,
                    srcAllocation,
                    srcAllocationLocalOffset,
                    __dsl_pDstHostPointer,
                    size
                );
            }
        }

        [NativeName("vmaCopyMemoryToAllocation")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCopyMemoryToAllocation")]
        public static extern Silk.NET.Vulkan.Result CopyMemoryToAllocation(
            AllocatorHandle allocator,
            void* pSrcHostPointer,
            AllocationHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        );

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CopyMemoryToAllocation(
            AllocatorHandle allocator,
            Ref pSrcHostPointer,
            AllocationHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        )
        {
            fixed (void* __dsl_pSrcHostPointer = pSrcHostPointer)
            {
                return (Silk.NET.Vulkan.Result)CopyMemoryToAllocation(
                    allocator,
                    __dsl_pSrcHostPointer,
                    dstAllocation,
                    dstAllocationLocalOffset,
                    size
                );
            }
        }

        [NativeName("vmaCreateAliasingBuffer")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateAliasingBuffer")]
        public static extern Silk.NET.Vulkan.Result CreateAliasingBuffer(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer
        );

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingBuffer(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
        )
        {
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAliasingBuffer(
                    allocator,
                    allocation,
                    __dsl_pBufferCreateInfo,
                    __dsl_pBuffer
                );
            }
        }

        [NativeName("vmaCreateAliasingBuffer2")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateAliasingBuffer2")]
        public static extern Silk.NET.Vulkan.Result CreateAliasingBuffer2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer
        );

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingBuffer2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
        )
        {
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAliasingBuffer2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    __dsl_pBufferCreateInfo,
                    __dsl_pBuffer
                );
            }
        }

        [NativeName("vmaCreateAliasingImage")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateAliasingImage")]
        public static extern Silk.NET.Vulkan.Result CreateAliasingImage(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage
        );

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingImage(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage
        )
        {
            fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAliasingImage(
                    allocator,
                    allocation,
                    __dsl_pImageCreateInfo,
                    __dsl_pImage
                );
            }
        }

        [NativeName("vmaCreateAliasingImage2")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateAliasingImage2")]
        public static extern Silk.NET.Vulkan.Result CreateAliasingImage2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage
        );

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingImage2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage
        )
        {
            fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAliasingImage2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    __dsl_pImageCreateInfo,
                    __dsl_pImage
                );
            }
        }

        [NativeName("vmaCreateAllocator")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateAllocator")]
        public static extern Silk.NET.Vulkan.Result CreateAllocator(
            AllocatorCreateInfo* pCreateInfo,
            AllocatorHandle* pAllocator
        );

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAllocator(
            Ref<AllocatorCreateInfo> pCreateInfo,
            Ref<AllocatorHandle> pAllocator
        )
        {
            fixed (AllocatorHandle* __dsl_pAllocator = pAllocator)
            fixed (AllocatorCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAllocator(__dsl_pCreateInfo, __dsl_pAllocator);
            }
        }

        [NativeName("vmaCreateBuffer")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateBuffer")]
        public static extern Silk.NET.Vulkan.Result CreateBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateBuffer(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateBuffer(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreateBufferWithAlignment")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateBufferWithAlignment")]
        public static extern Silk.NET.Vulkan.Result CreateBufferWithAlignment(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateBufferWithAlignment(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            ulong minAlignment,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateBufferWithAlignment(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    minAlignment,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreateDedicatedBuffer")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateDedicatedBuffer")]
        public static extern Silk.NET.Vulkan.Result CreateDedicatedBuffer(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateDedicatedBuffer(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateDedicatedBuffer(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreateDedicatedImage")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateDedicatedImage")]
        public static extern Silk.NET.Vulkan.Result CreateDedicatedImage(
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
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateDedicatedImage(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
            fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateDedicatedImage(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pImage,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreateImage")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateImage")]
        public static extern Silk.NET.Vulkan.Result CreateImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateImage(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateImage(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pImage,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreatePool")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreatePool")]
        public static extern Silk.NET.Vulkan.Result CreatePool(
            AllocatorHandle allocator,
            PoolCreateInfo* pCreateInfo,
            PoolHandle* pPool
        );

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreatePool(
            AllocatorHandle allocator,
            Ref<PoolCreateInfo> pCreateInfo,
            Ref<PoolHandle> pPool
        )
        {
            fixed (PoolHandle* __dsl_pPool = pPool)
            fixed (PoolCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreatePool(
                    allocator,
                    __dsl_pCreateInfo,
                    __dsl_pPool
                );
            }
        }

        [NativeName("vmaCreateVirtualBlock")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaCreateVirtualBlock")]
        public static extern Silk.NET.Vulkan.Result CreateVirtualBlock(
            VirtualBlockCreateInfo* pCreateInfo,
            VirtualBlockHandle* pVirtualBlock
        );

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateVirtualBlock(
            Ref<VirtualBlockCreateInfo> pCreateInfo,
            Ref<VirtualBlockHandle> pVirtualBlock
        )
        {
            fixed (VirtualBlockHandle* __dsl_pVirtualBlock = pVirtualBlock)
            fixed (VirtualBlockCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateVirtualBlock(
                    __dsl_pCreateInfo,
                    __dsl_pVirtualBlock
                );
            }
        }

        [NativeName("vmaDestroyAllocator")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaDestroyAllocator")]
        public static extern void DestroyAllocator(AllocatorHandle allocator);

        [NativeName("vmaDestroyBuffer")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaDestroyBuffer")]
        public static extern void DestroyBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            AllocationHandle allocation
        );

        [NativeName("vmaDestroyImage")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaDestroyImage")]
        public static extern void DestroyImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            AllocationHandle allocation
        );

        [NativeName("vmaDestroyPool")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaDestroyPool")]
        public static extern void DestroyPool(AllocatorHandle allocator, PoolHandle pool);

        [NativeName("vmaDestroyVirtualBlock")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaDestroyVirtualBlock")]
        public static extern void DestroyVirtualBlock(VirtualBlockHandle virtualBlock);

        [NativeName("vmaEndDefragmentation")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaEndDefragmentation")]
        public static extern void EndDefragmentation(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationStats* pStats
        );

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void EndDefragmentation(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationStats> pStats
        )
        {
            fixed (DefragmentationStats* __dsl_pStats = pStats)
            {
                EndDefragmentation(allocator, context, __dsl_pStats);
            }
        }

        [NativeName("vmaEndDefragmentationPass")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaEndDefragmentationPass")]
        public static extern Silk.NET.Vulkan.Result EndDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        );

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result EndDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        )
        {
            fixed (DefragmentationPassMoveInfo* __dsl_pPassInfo = pPassInfo)
            {
                return (Silk.NET.Vulkan.Result)EndDefragmentationPass(
                    allocator,
                    context,
                    __dsl_pPassInfo
                );
            }
        }

        [NativeName("vmaFindMemoryTypeIndex")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFindMemoryTypeIndex")]
        public static extern Silk.NET.Vulkan.Result FindMemoryTypeIndex(
            AllocatorHandle allocator,
            uint memoryTypeBits,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndex(
            AllocatorHandle allocator,
            uint memoryTypeBits,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        )
        {
            fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)FindMemoryTypeIndex(
                    allocator,
                    memoryTypeBits,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
            }
        }

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        public static extern Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        )
        {
            fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)FindMemoryTypeIndexForBufferInfo(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
            }
        }

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        public static extern Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        );

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        )
        {
            fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)FindMemoryTypeIndexForImageInfo(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
            }
        }

        [NativeName("vmaFlushAllocation")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFlushAllocation")]
        public static extern Silk.NET.Vulkan.Result FlushAllocation(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong offset,
            ulong size
        );

        [NativeName("vmaFlushAllocations")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFlushAllocations")]
        public static extern Silk.NET.Vulkan.Result FlushAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            AllocationHandle* allocations,
            ulong* offsets,
            ulong* sizes
        );

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FlushAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            Ref<AllocationHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        )
        {
            fixed (ulong* __dsl_sizes = sizes)
            fixed (ulong* __dsl_offsets = offsets)
            fixed (AllocationHandle* __dsl_allocations = allocations)
            {
                return (Silk.NET.Vulkan.Result)FlushAllocations(
                    allocator,
                    allocationCount,
                    __dsl_allocations,
                    __dsl_offsets,
                    __dsl_sizes
                );
            }
        }

        [NativeName("vmaFreeMemory")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFreeMemory")]
        public static extern void FreeMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation
        );

        [NativeName("vmaFreeMemoryPages")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFreeMemoryPages")]
        public static extern void FreeMemoryPages(
            AllocatorHandle allocator,
            nuint allocationCount,
            AllocationHandle* pAllocations
        );

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeMemoryPages(
            AllocatorHandle allocator,
            nuint allocationCount,
            Ref<AllocationHandle> pAllocations
        )
        {
            fixed (AllocationHandle* __dsl_pAllocations = pAllocations)
            {
                FreeMemoryPages(allocator, allocationCount, __dsl_pAllocations);
            }
        }

        [NativeName("vmaFreeStatsString")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFreeStatsString")]
        public static extern void FreeStatsString(AllocatorHandle allocator, sbyte* pStatsString);

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeStatsString(AllocatorHandle allocator, Ref<sbyte> pStatsString)
        {
            fixed (sbyte* __dsl_pStatsString = pStatsString)
            {
                FreeStatsString(allocator, __dsl_pStatsString);
            }
        }

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaFreeVirtualBlockStatsString")]
        public static extern void FreeVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            sbyte* pStatsString
        );

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            Ref<sbyte> pStatsString
        )
        {
            fixed (sbyte* __dsl_pStatsString = pStatsString)
            {
                FreeVirtualBlockStatsString(virtualBlock, __dsl_pStatsString);
            }
        }

        [NativeName("vmaGetAllocationInfo")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetAllocationInfo")]
        public static extern void GetAllocationInfo(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            AllocationInfo* pAllocationInfo
        );

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationInfo(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            {
                GetAllocationInfo(allocator, allocation, __dsl_pAllocationInfo);
            }
        }

        [NativeName("vmaGetAllocationInfo2")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetAllocationInfo2")]
        public static extern void GetAllocationInfo2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            AllocationInfo2* pAllocationInfo
        );

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationInfo2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<AllocationInfo2> pAllocationInfo
        )
        {
            fixed (AllocationInfo2* __dsl_pAllocationInfo = pAllocationInfo)
            {
                GetAllocationInfo2(allocator, allocation, __dsl_pAllocationInfo);
            }
        }

        [NativeName("vmaGetAllocationMemoryProperties")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetAllocationMemoryProperties")]
        public static extern void GetAllocationMemoryProperties(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
        );

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationMemoryProperties(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
        )
        {
            fixed (Silk.NET.Vulkan.MemoryPropertyFlags* __dsl_pFlags = pFlags)
            {
                GetAllocationMemoryProperties(allocator, allocation, __dsl_pFlags);
            }
        }

        [NativeName("vmaGetAllocatorInfo")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetAllocatorInfo")]
        public static extern void GetAllocatorInfo(
            AllocatorHandle allocator,
            AllocatorInfo* pAllocatorInfo
        );

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocatorInfo(
            AllocatorHandle allocator,
            Ref<AllocatorInfo> pAllocatorInfo
        )
        {
            fixed (AllocatorInfo* __dsl_pAllocatorInfo = pAllocatorInfo)
            {
                GetAllocatorInfo(allocator, __dsl_pAllocatorInfo);
            }
        }

        [NativeName("vmaGetHeapBudgets")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetHeapBudgets")]
        public static extern void GetHeapBudgets(AllocatorHandle allocator, Budget* pBudgets);

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetHeapBudgets(AllocatorHandle allocator, Ref<Budget> pBudgets)
        {
            fixed (Budget* __dsl_pBudgets = pBudgets)
            {
                GetHeapBudgets(allocator, __dsl_pBudgets);
            }
        }

        [NativeName("vmaGetMemoryProperties")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetMemoryProperties")]
        public static extern void GetMemoryProperties(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** ppPhysicalDeviceMemoryProperties
        );

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryProperties(
            AllocatorHandle allocator,
            Ref2D<Silk.NET.Vulkan.PhysicalDeviceMemoryProperties> ppPhysicalDeviceMemoryProperties
        )
        {
            fixed (
                Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** __dsl_ppPhysicalDeviceMemoryProperties =
                    ppPhysicalDeviceMemoryProperties
            )
            {
                GetMemoryProperties(allocator, __dsl_ppPhysicalDeviceMemoryProperties);
            }
        }

        [NativeName("vmaGetMemoryTypeProperties")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetMemoryTypeProperties")]
        public static extern void GetMemoryTypeProperties(
            AllocatorHandle allocator,
            uint memoryTypeIndex,
            Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
        );

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryTypeProperties(
            AllocatorHandle allocator,
            uint memoryTypeIndex,
            Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
        )
        {
            fixed (Silk.NET.Vulkan.MemoryPropertyFlags* __dsl_pFlags = pFlags)
            {
                GetMemoryTypeProperties(allocator, memoryTypeIndex, __dsl_pFlags);
            }
        }

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetPhysicalDeviceProperties")]
        public static extern void GetPhysicalDeviceProperties(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.PhysicalDeviceProperties** ppPhysicalDeviceProperties
        );

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPhysicalDeviceProperties(
            AllocatorHandle allocator,
            Ref2D<Silk.NET.Vulkan.PhysicalDeviceProperties> ppPhysicalDeviceProperties
        )
        {
            fixed (
                Silk.NET.Vulkan.PhysicalDeviceProperties** __dsl_ppPhysicalDeviceProperties =
                    ppPhysicalDeviceProperties
            )
            {
                GetPhysicalDeviceProperties(allocator, __dsl_ppPhysicalDeviceProperties);
            }
        }

        [NativeName("vmaGetPoolName")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetPoolName")]
        public static extern void GetPoolName(
            AllocatorHandle allocator,
            PoolHandle pool,
            sbyte** ppName
        );

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPoolName(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref2D<sbyte> ppName
        )
        {
            fixed (sbyte** __dsl_ppName = ppName)
            {
                GetPoolName(allocator, pool, __dsl_ppName);
            }
        }

        [NativeName("vmaGetPoolStatistics")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetPoolStatistics")]
        public static extern void GetPoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Statistics* pPoolStats
        );

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<Statistics> pPoolStats
        )
        {
            fixed (Statistics* __dsl_pPoolStats = pPoolStats)
            {
                GetPoolStatistics(allocator, pool, __dsl_pPoolStats);
            }
        }

        [NativeName("vmaGetVirtualAllocationInfo")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetVirtualAllocationInfo")]
        public static extern void GetVirtualAllocationInfo(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            VirtualAllocationInfo* pVirtualAllocInfo
        );

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVirtualAllocationInfo(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            Ref<VirtualAllocationInfo> pVirtualAllocInfo
        )
        {
            fixed (VirtualAllocationInfo* __dsl_pVirtualAllocInfo = pVirtualAllocInfo)
            {
                GetVirtualAllocationInfo(virtualBlock, allocation, __dsl_pVirtualAllocInfo);
            }
        }

        [NativeName("vmaGetVirtualBlockStatistics")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaGetVirtualBlockStatistics")]
        public static extern void GetVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Statistics* pStats
        );

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Ref<Statistics> pStats
        )
        {
            fixed (Statistics* __dsl_pStats = pStats)
            {
                GetVirtualBlockStatistics(virtualBlock, __dsl_pStats);
            }
        }

        [NativeName("vmaInvalidateAllocation")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaInvalidateAllocation")]
        public static extern Silk.NET.Vulkan.Result InvalidateAllocation(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong offset,
            ulong size
        );

        [NativeName("vmaInvalidateAllocations")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaInvalidateAllocations")]
        public static extern Silk.NET.Vulkan.Result InvalidateAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            AllocationHandle* allocations,
            ulong* offsets,
            ulong* sizes
        );

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result InvalidateAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            Ref<AllocationHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        )
        {
            fixed (ulong* __dsl_sizes = sizes)
            fixed (ulong* __dsl_offsets = offsets)
            fixed (AllocationHandle* __dsl_allocations = allocations)
            {
                return (Silk.NET.Vulkan.Result)InvalidateAllocations(
                    allocator,
                    allocationCount,
                    __dsl_allocations,
                    __dsl_offsets,
                    __dsl_sizes
                );
            }
        }

        [NativeName("vmaIsVirtualBlockEmpty")]
        [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
        public static MaybeBool<uint> IsVirtualBlockEmpty(VirtualBlockHandle virtualBlock) =>
            (MaybeBool<uint>)(uint)IsVirtualBlockEmptyRaw(virtualBlock);

        [NativeName("vmaIsVirtualBlockEmpty")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaIsVirtualBlockEmpty")]
        public static extern uint IsVirtualBlockEmptyRaw(VirtualBlockHandle virtualBlock);

        [NativeName("vmaMapMemory")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaMapMemory")]
        public static extern Silk.NET.Vulkan.Result MapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            void** ppData
        );

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result MapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref2D ppData
        )
        {
            fixed (void** __dsl_ppData = ppData)
            {
                return (Silk.NET.Vulkan.Result)MapMemory(allocator, allocation, __dsl_ppData);
            }
        }

        [NativeName("vmaSetAllocationName")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaSetAllocationName")]
        public static extern void SetAllocationName(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            sbyte* pName
        );

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetAllocationName(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<sbyte> pName
        )
        {
            fixed (sbyte* __dsl_pName = pName)
            {
                SetAllocationName(allocator, allocation, __dsl_pName);
            }
        }

        [NativeName("vmaSetAllocationUserData")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaSetAllocationUserData")]
        public static extern void SetAllocationUserData(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            void* pUserData
        );

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetAllocationUserData(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref pUserData
        )
        {
            fixed (void* __dsl_pUserData = pUserData)
            {
                SetAllocationUserData(allocator, allocation, __dsl_pUserData);
            }
        }

        [NativeName("vmaSetCurrentFrameIndex")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaSetCurrentFrameIndex")]
        public static extern void SetCurrentFrameIndex(AllocatorHandle allocator, uint frameIndex);

        [NativeName("vmaSetPoolName")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaSetPoolName")]
        public static extern void SetPoolName(
            AllocatorHandle allocator,
            PoolHandle pool,
            sbyte* pName
        );

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref<sbyte> pName)
        {
            fixed (sbyte* __dsl_pName = pName)
            {
                SetPoolName(allocator, pool, __dsl_pName);
            }
        }

        [NativeName("vmaSetVirtualAllocationUserData")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaSetVirtualAllocationUserData")]
        public static extern void SetVirtualAllocationUserData(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            void* pUserData
        );

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetVirtualAllocationUserData(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            Ref pUserData
        )
        {
            fixed (void* __dsl_pUserData = pUserData)
            {
                SetVirtualAllocationUserData(virtualBlock, allocation, __dsl_pUserData);
            }
        }

        [NativeName("vmaUnmapMemory")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaUnmapMemory")]
        public static extern void UnmapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation
        );

        [NativeName("vmaVirtualAllocate")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaVirtualAllocate")]
        public static extern Silk.NET.Vulkan.Result VirtualAllocate(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationCreateInfo* pCreateInfo,
            VirtualAllocationHandle* pAllocation,
            ulong* pOffset
        );

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result VirtualAllocate(
            VirtualBlockHandle virtualBlock,
            Ref<VirtualAllocationCreateInfo> pCreateInfo,
            Ref<VirtualAllocationHandle> pAllocation,
            Ref<ulong> pOffset
        )
        {
            fixed (ulong* __dsl_pOffset = pOffset)
            fixed (VirtualAllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (VirtualAllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)VirtualAllocate(
                    virtualBlock,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pOffset
                );
            }
        }

        [NativeName("vmaVirtualFree")]
        [DllImport("vma", ExactSpelling = true, EntryPoint = "vmaVirtualFree")]
        public static extern void VirtualFree(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation
        );
    }

    public partial class StaticWrapper<T> : IVma
        where T : IVma.Static
    {
        [NativeName("vmaAllocateDedicatedMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateDedicatedMemory(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            void* pMemoryAllocateNext,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            T.AllocateDedicatedMemory(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                pMemoryAllocateNext,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaAllocateDedicatedMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateDedicatedMemory(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.AllocateDedicatedMemory(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                pMemoryAllocateNext,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateMemory(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            T.AllocateMemory(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateMemory(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.AllocateMemory(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            T.AllocateMemoryForBuffer(allocator, buffer, pCreateInfo, pAllocation, pAllocationInfo);

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.AllocateMemoryForBuffer(allocator, buffer, pCreateInfo, pAllocation, pAllocationInfo);

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateMemoryForImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) => T.AllocateMemoryForImage(allocator, image, pCreateInfo, pAllocation, pAllocationInfo);

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateMemoryForImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) => T.AllocateMemoryForImage(allocator, image, pCreateInfo, pAllocation, pAllocationInfo);

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateMemoryPages(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            nuint allocationCount,
            AllocationHandle* pAllocations,
            AllocationInfo* pAllocationInfo
        ) =>
            T.AllocateMemoryPages(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                allocationCount,
                pAllocations,
                pAllocationInfo
            );

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result AllocateMemoryPages(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            nuint allocationCount,
            Ref<AllocationHandle> pAllocations,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.AllocateMemoryPages(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                allocationCount,
                pAllocations,
                pAllocationInfo
            );

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BeginDefragmentation(
            AllocatorHandle allocator,
            DefragmentationInfo* pInfo,
            DefragmentationContextHandle* pContext
        ) => T.BeginDefragmentation(allocator, pInfo, pContext);

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BeginDefragmentation(
            AllocatorHandle allocator,
            Ref<DefragmentationInfo> pInfo,
            Ref<DefragmentationContextHandle> pContext
        ) => T.BeginDefragmentation(allocator, pInfo, pContext);

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BeginDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        ) => T.BeginDefragmentationPass(allocator, context, pPassInfo);

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BeginDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        ) => T.BeginDefragmentationPass(allocator, context, pPassInfo);

        [NativeName("vmaBindBufferMemory")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BindBufferMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.BufferHandle buffer
        ) => T.BindBufferMemory(allocator, allocation, buffer);

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BindBufferMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferHandle buffer,
            void* pNext
        ) => T.BindBufferMemory2(allocator, allocation, allocationLocalOffset, buffer, pNext);

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BindBufferMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferHandle buffer,
            Ref pNext
        ) => T.BindBufferMemory2(allocator, allocation, allocationLocalOffset, buffer, pNext);

        [NativeName("vmaBindImageMemory")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BindImageMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.ImageHandle image
        ) => T.BindImageMemory(allocator, allocation, image);

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BindImageMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageHandle image,
            void* pNext
        ) => T.BindImageMemory2(allocator, allocation, allocationLocalOffset, image, pNext);

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result BindImageMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageHandle image,
            Ref pNext
        ) => T.BindImageMemory2(allocator, allocation, allocationLocalOffset, image, pNext);

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void BuildStatsString(
            AllocatorHandle allocator,
            sbyte** ppStatsString,
            uint detailedMap
        ) => T.BuildStatsString(allocator, ppStatsString, detailedMap);

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void BuildStatsString(
            AllocatorHandle allocator,
            Ref2D<sbyte> ppStatsString,
            MaybeBool<uint> detailedMap
        ) => T.BuildStatsString(allocator, ppStatsString, detailedMap);

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void BuildVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            sbyte** ppStatsString,
            uint detailedMap
        ) => T.BuildVirtualBlockStatsString(virtualBlock, ppStatsString, detailedMap);

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void BuildVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            Ref2D<sbyte> ppStatsString,
            MaybeBool<uint> detailedMap
        ) => T.BuildVirtualBlockStatsString(virtualBlock, ppStatsString, detailedMap);

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CalculatePoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            DetailedStatistics* pPoolStats
        ) => T.CalculatePoolStatistics(allocator, pool, pPoolStats);

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CalculatePoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<DetailedStatistics> pPoolStats
        ) => T.CalculatePoolStatistics(allocator, pool, pPoolStats);

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CalculateStatistics(AllocatorHandle allocator, TotalStatistics* pStats) =>
            T.CalculateStatistics(allocator, pStats);

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CalculateStatistics(AllocatorHandle allocator, Ref<TotalStatistics> pStats) =>
            T.CalculateStatistics(allocator, pStats);

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CalculateVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            DetailedStatistics* pStats
        ) => T.CalculateVirtualBlockStatistics(virtualBlock, pStats);

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void CalculateVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Ref<DetailedStatistics> pStats
        ) => T.CalculateVirtualBlockStatistics(virtualBlock, pStats);

        [NativeName("vmaCheckCorruption")]
        [NativeFunction("vma", EntryPoint = "vmaCheckCorruption")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CheckCorruption(
            AllocatorHandle allocator,
            uint memoryTypeBits
        ) => T.CheckCorruption(allocator, memoryTypeBits);

        [NativeName("vmaCheckPoolCorruption")]
        [NativeFunction("vma", EntryPoint = "vmaCheckPoolCorruption")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CheckPoolCorruption(
            AllocatorHandle allocator,
            PoolHandle pool
        ) => T.CheckPoolCorruption(allocator, pool);

        [NativeName("vmaClearVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaClearVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void ClearVirtualBlock(VirtualBlockHandle virtualBlock) =>
            T.ClearVirtualBlock(virtualBlock);

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CopyAllocationToMemory(
            AllocatorHandle allocator,
            AllocationHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            void* pDstHostPointer,
            ulong size
        ) =>
            T.CopyAllocationToMemory(
                allocator,
                srcAllocation,
                srcAllocationLocalOffset,
                pDstHostPointer,
                size
            );

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CopyAllocationToMemory(
            AllocatorHandle allocator,
            AllocationHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            Ref pDstHostPointer,
            ulong size
        ) =>
            T.CopyAllocationToMemory(
                allocator,
                srcAllocation,
                srcAllocationLocalOffset,
                pDstHostPointer,
                size
            );

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CopyMemoryToAllocation(
            AllocatorHandle allocator,
            void* pSrcHostPointer,
            AllocationHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        ) =>
            T.CopyMemoryToAllocation(
                allocator,
                pSrcHostPointer,
                dstAllocation,
                dstAllocationLocalOffset,
                size
            );

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CopyMemoryToAllocation(
            AllocatorHandle allocator,
            Ref pSrcHostPointer,
            AllocationHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        ) =>
            T.CopyMemoryToAllocation(
                allocator,
                pSrcHostPointer,
                dstAllocation,
                dstAllocationLocalOffset,
                size
            );

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAliasingBuffer(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer
        ) => T.CreateAliasingBuffer(allocator, allocation, pBufferCreateInfo, pBuffer);

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAliasingBuffer(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
        ) => T.CreateAliasingBuffer(allocator, allocation, pBufferCreateInfo, pBuffer);

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAliasingBuffer2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer
        ) =>
            T.CreateAliasingBuffer2(
                allocator,
                allocation,
                allocationLocalOffset,
                pBufferCreateInfo,
                pBuffer
            );

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAliasingBuffer2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
        ) =>
            T.CreateAliasingBuffer2(
                allocator,
                allocation,
                allocationLocalOffset,
                pBufferCreateInfo,
                pBuffer
            );

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAliasingImage(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage
        ) => T.CreateAliasingImage(allocator, allocation, pImageCreateInfo, pImage);

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAliasingImage(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage
        ) => T.CreateAliasingImage(allocator, allocation, pImageCreateInfo, pImage);

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAliasingImage2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage
        ) =>
            T.CreateAliasingImage2(
                allocator,
                allocation,
                allocationLocalOffset,
                pImageCreateInfo,
                pImage
            );

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAliasingImage2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage
        ) =>
            T.CreateAliasingImage2(
                allocator,
                allocation,
                allocationLocalOffset,
                pImageCreateInfo,
                pImage
            );

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAllocator(
            AllocatorCreateInfo* pCreateInfo,
            AllocatorHandle* pAllocator
        ) => T.CreateAllocator(pCreateInfo, pAllocator);

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateAllocator(
            Ref<AllocatorCreateInfo> pCreateInfo,
            Ref<AllocatorHandle> pAllocator
        ) => T.CreateAllocator(pCreateInfo, pAllocator);

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            T.CreateBuffer(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateBuffer(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.CreateBuffer(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateBufferWithAlignment")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateBufferWithAlignment(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            ulong minAlignment,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            T.CreateBufferWithAlignment(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                minAlignment,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateBufferWithAlignment")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateBufferWithAlignment(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            ulong minAlignment,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.CreateBufferWithAlignment(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                minAlignment,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateDedicatedBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateDedicatedBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            void* pMemoryAllocateNext,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            T.CreateDedicatedBuffer(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pMemoryAllocateNext,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateDedicatedBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateDedicatedBuffer(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.CreateDedicatedBuffer(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pMemoryAllocateNext,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateDedicatedImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateDedicatedImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            void* pMemoryAllocateNext,
            Silk.NET.Vulkan.ImageHandle* pImage,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            T.CreateDedicatedImage(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pMemoryAllocateNext,
                pImage,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateDedicatedImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateDedicatedImage(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.CreateDedicatedImage(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pMemoryAllocateNext,
                pImage,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            T.CreateImage(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pImage,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateImage(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        ) =>
            T.CreateImage(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pImage,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreatePool(
            AllocatorHandle allocator,
            PoolCreateInfo* pCreateInfo,
            PoolHandle* pPool
        ) => T.CreatePool(allocator, pCreateInfo, pPool);

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreatePool(
            AllocatorHandle allocator,
            Ref<PoolCreateInfo> pCreateInfo,
            Ref<PoolHandle> pPool
        ) => T.CreatePool(allocator, pCreateInfo, pPool);

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateVirtualBlock(
            VirtualBlockCreateInfo* pCreateInfo,
            VirtualBlockHandle* pVirtualBlock
        ) => T.CreateVirtualBlock(pCreateInfo, pVirtualBlock);

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result CreateVirtualBlock(
            Ref<VirtualBlockCreateInfo> pCreateInfo,
            Ref<VirtualBlockHandle> pVirtualBlock
        ) => T.CreateVirtualBlock(pCreateInfo, pVirtualBlock);

        [NativeName("vmaDestroyAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyAllocator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DestroyAllocator(AllocatorHandle allocator) => T.DestroyAllocator(allocator);

        [NativeName("vmaDestroyBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DestroyBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            AllocationHandle allocation
        ) => T.DestroyBuffer(allocator, buffer, allocation);

        [NativeName("vmaDestroyImage")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DestroyImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            AllocationHandle allocation
        ) => T.DestroyImage(allocator, image, allocation);

        [NativeName("vmaDestroyPool")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyPool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DestroyPool(AllocatorHandle allocator, PoolHandle pool) =>
            T.DestroyPool(allocator, pool);

        [NativeName("vmaDestroyVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void DestroyVirtualBlock(VirtualBlockHandle virtualBlock) =>
            T.DestroyVirtualBlock(virtualBlock);

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void EndDefragmentation(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationStats* pStats
        ) => T.EndDefragmentation(allocator, context, pStats);

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void EndDefragmentation(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationStats> pStats
        ) => T.EndDefragmentation(allocator, context, pStats);

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result EndDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        ) => T.EndDefragmentationPass(allocator, context, pPassInfo);

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result EndDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        ) => T.EndDefragmentationPass(allocator, context, pPassInfo);

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FindMemoryTypeIndex(
            AllocatorHandle allocator,
            uint memoryTypeBits,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        ) =>
            T.FindMemoryTypeIndex(
                allocator,
                memoryTypeBits,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FindMemoryTypeIndex(
            AllocatorHandle allocator,
            uint memoryTypeBits,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        ) =>
            T.FindMemoryTypeIndex(
                allocator,
                memoryTypeBits,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        ) =>
            T.FindMemoryTypeIndexForBufferInfo(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        ) =>
            T.FindMemoryTypeIndexForBufferInfo(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        ) =>
            T.FindMemoryTypeIndexForImageInfo(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        ) =>
            T.FindMemoryTypeIndexForImageInfo(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFlushAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FlushAllocation(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong offset,
            ulong size
        ) => T.FlushAllocation(allocator, allocation, offset, size);

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FlushAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            AllocationHandle* allocations,
            ulong* offsets,
            ulong* sizes
        ) => T.FlushAllocations(allocator, allocationCount, allocations, offsets, sizes);

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result FlushAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            Ref<AllocationHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        ) => T.FlushAllocations(allocator, allocationCount, allocations, offsets, sizes);

        [NativeName("vmaFreeMemory")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeMemory(AllocatorHandle allocator, AllocationHandle allocation) =>
            T.FreeMemory(allocator, allocation);

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeMemoryPages(
            AllocatorHandle allocator,
            nuint allocationCount,
            AllocationHandle* pAllocations
        ) => T.FreeMemoryPages(allocator, allocationCount, pAllocations);

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeMemoryPages(
            AllocatorHandle allocator,
            nuint allocationCount,
            Ref<AllocationHandle> pAllocations
        ) => T.FreeMemoryPages(allocator, allocationCount, pAllocations);

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeStatsString(AllocatorHandle allocator, sbyte* pStatsString) =>
            T.FreeStatsString(allocator, pStatsString);

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeStatsString(AllocatorHandle allocator, Ref<sbyte> pStatsString) =>
            T.FreeStatsString(allocator, pStatsString);

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            sbyte* pStatsString
        ) => T.FreeVirtualBlockStatsString(virtualBlock, pStatsString);

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void FreeVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            Ref<sbyte> pStatsString
        ) => T.FreeVirtualBlockStatsString(virtualBlock, pStatsString);

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetAllocationInfo(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            AllocationInfo* pAllocationInfo
        ) => T.GetAllocationInfo(allocator, allocation, pAllocationInfo);

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetAllocationInfo(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<AllocationInfo> pAllocationInfo
        ) => T.GetAllocationInfo(allocator, allocation, pAllocationInfo);

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetAllocationInfo2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            AllocationInfo2* pAllocationInfo
        ) => T.GetAllocationInfo2(allocator, allocation, pAllocationInfo);

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetAllocationInfo2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<AllocationInfo2> pAllocationInfo
        ) => T.GetAllocationInfo2(allocator, allocation, pAllocationInfo);

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetAllocationMemoryProperties(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
        ) => T.GetAllocationMemoryProperties(allocator, allocation, pFlags);

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetAllocationMemoryProperties(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
        ) => T.GetAllocationMemoryProperties(allocator, allocation, pFlags);

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetAllocatorInfo(AllocatorHandle allocator, AllocatorInfo* pAllocatorInfo) =>
            T.GetAllocatorInfo(allocator, pAllocatorInfo);

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetAllocatorInfo(
            AllocatorHandle allocator,
            Ref<AllocatorInfo> pAllocatorInfo
        ) => T.GetAllocatorInfo(allocator, pAllocatorInfo);

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetHeapBudgets(AllocatorHandle allocator, Budget* pBudgets) =>
            T.GetHeapBudgets(allocator, pBudgets);

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetHeapBudgets(AllocatorHandle allocator, Ref<Budget> pBudgets) =>
            T.GetHeapBudgets(allocator, pBudgets);

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetMemoryProperties(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** ppPhysicalDeviceMemoryProperties
        ) => T.GetMemoryProperties(allocator, ppPhysicalDeviceMemoryProperties);

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetMemoryProperties(
            AllocatorHandle allocator,
            Ref2D<Silk.NET.Vulkan.PhysicalDeviceMemoryProperties> ppPhysicalDeviceMemoryProperties
        ) => T.GetMemoryProperties(allocator, ppPhysicalDeviceMemoryProperties);

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetMemoryTypeProperties(
            AllocatorHandle allocator,
            uint memoryTypeIndex,
            Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
        ) => T.GetMemoryTypeProperties(allocator, memoryTypeIndex, pFlags);

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetMemoryTypeProperties(
            AllocatorHandle allocator,
            uint memoryTypeIndex,
            Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
        ) => T.GetMemoryTypeProperties(allocator, memoryTypeIndex, pFlags);

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetPhysicalDeviceProperties(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.PhysicalDeviceProperties** ppPhysicalDeviceProperties
        ) => T.GetPhysicalDeviceProperties(allocator, ppPhysicalDeviceProperties);

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetPhysicalDeviceProperties(
            AllocatorHandle allocator,
            Ref2D<Silk.NET.Vulkan.PhysicalDeviceProperties> ppPhysicalDeviceProperties
        ) => T.GetPhysicalDeviceProperties(allocator, ppPhysicalDeviceProperties);

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte** ppName) =>
            T.GetPoolName(allocator, pool, ppName);

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref2D<sbyte> ppName) =>
            T.GetPoolName(allocator, pool, ppName);

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetPoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Statistics* pPoolStats
        ) => T.GetPoolStatistics(allocator, pool, pPoolStats);

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetPoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<Statistics> pPoolStats
        ) => T.GetPoolStatistics(allocator, pool, pPoolStats);

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetVirtualAllocationInfo(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            VirtualAllocationInfo* pVirtualAllocInfo
        ) => T.GetVirtualAllocationInfo(virtualBlock, allocation, pVirtualAllocInfo);

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetVirtualAllocationInfo(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            Ref<VirtualAllocationInfo> pVirtualAllocInfo
        ) => T.GetVirtualAllocationInfo(virtualBlock, allocation, pVirtualAllocInfo);

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Statistics* pStats
        ) => T.GetVirtualBlockStatistics(virtualBlock, pStats);

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void GetVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Ref<Statistics> pStats
        ) => T.GetVirtualBlockStatistics(virtualBlock, pStats);

        [NativeName("vmaInvalidateAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result InvalidateAllocation(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong offset,
            ulong size
        ) => T.InvalidateAllocation(allocator, allocation, offset, size);

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result InvalidateAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            AllocationHandle* allocations,
            ulong* offsets,
            ulong* sizes
        ) => T.InvalidateAllocations(allocator, allocationCount, allocations, offsets, sizes);

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result InvalidateAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            Ref<AllocationHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        ) => T.InvalidateAllocations(allocator, allocationCount, allocations, offsets, sizes);

        [NativeName("vmaIsVirtualBlockEmpty")]
        [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public MaybeBool<uint> IsVirtualBlockEmpty(VirtualBlockHandle virtualBlock) =>
            T.IsVirtualBlockEmpty(virtualBlock);

        [NativeName("vmaIsVirtualBlockEmpty")]
        [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public uint IsVirtualBlockEmptyRaw(VirtualBlockHandle virtualBlock) =>
            T.IsVirtualBlockEmptyRaw(virtualBlock);

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result MapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            void** ppData
        ) => T.MapMemory(allocator, allocation, ppData);

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result MapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref2D ppData
        ) => T.MapMemory(allocator, allocation, ppData);

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetAllocationName(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            sbyte* pName
        ) => T.SetAllocationName(allocator, allocation, pName);

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetAllocationName(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<sbyte> pName
        ) => T.SetAllocationName(allocator, allocation, pName);

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetAllocationUserData(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            void* pUserData
        ) => T.SetAllocationUserData(allocator, allocation, pUserData);

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetAllocationUserData(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref pUserData
        ) => T.SetAllocationUserData(allocator, allocation, pUserData);

        [NativeName("vmaSetCurrentFrameIndex")]
        [NativeFunction("vma", EntryPoint = "vmaSetCurrentFrameIndex")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetCurrentFrameIndex(AllocatorHandle allocator, uint frameIndex) =>
            T.SetCurrentFrameIndex(allocator, frameIndex);

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte* pName) =>
            T.SetPoolName(allocator, pool, pName);

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref<sbyte> pName) =>
            T.SetPoolName(allocator, pool, pName);

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetVirtualAllocationUserData(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            void* pUserData
        ) => T.SetVirtualAllocationUserData(virtualBlock, allocation, pUserData);

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void SetVirtualAllocationUserData(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            Ref pUserData
        ) => T.SetVirtualAllocationUserData(virtualBlock, allocation, pUserData);

        [NativeName("vmaUnmapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaUnmapMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void UnmapMemory(AllocatorHandle allocator, AllocationHandle allocation) =>
            T.UnmapMemory(allocator, allocation);

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result VirtualAllocate(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationCreateInfo* pCreateInfo,
            VirtualAllocationHandle* pAllocation,
            ulong* pOffset
        ) => T.VirtualAllocate(virtualBlock, pCreateInfo, pAllocation, pOffset);

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public Silk.NET.Vulkan.Result VirtualAllocate(
            VirtualBlockHandle virtualBlock,
            Ref<VirtualAllocationCreateInfo> pCreateInfo,
            Ref<VirtualAllocationHandle> pAllocation,
            Ref<ulong> pOffset
        ) => T.VirtualAllocate(virtualBlock, pCreateInfo, pAllocation, pOffset);

        [NativeName("vmaVirtualFree")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualFree")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public void VirtualFree(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation
        ) => T.VirtualFree(virtualBlock, allocation);
    }

    public partial class ThisThread
    {
        [NativeName("vmaAllocateDedicatedMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateDedicatedMemory(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            void* pMemoryAllocateNext,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.AllocateDedicatedMemory(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                pMemoryAllocateNext,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaAllocateDedicatedMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateDedicatedMemory(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            fixed (
                Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements =
                    pVkMemoryRequirements
            )
            {
                return (Silk.NET.Vulkan.Result)AllocateDedicatedMemory(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemory(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.AllocateMemory(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaAllocateMemory")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemory(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            fixed (
                Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements =
                    pVkMemoryRequirements
            )
            {
                return (Silk.NET.Vulkan.Result)AllocateMemory(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.AllocateMemoryForBuffer(
                allocator,
                buffer,
                pCreateInfo,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaAllocateMemoryForBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)AllocateMemoryForBuffer(
                    allocator,
                    buffer,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryForImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            AllocationCreateInfo* pCreateInfo,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.AllocateMemoryForImage(
                allocator,
                image,
                pCreateInfo,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaAllocateMemoryForImage")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryForImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            Ref<AllocationCreateInfo> pCreateInfo,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)AllocateMemoryForImage(
                    allocator,
                    image,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryPages(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
            AllocationCreateInfo* pCreateInfo,
            nuint allocationCount,
            AllocationHandle* pAllocations,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.AllocateMemoryPages(
                allocator,
                pVkMemoryRequirements,
                pCreateInfo,
                allocationCount,
                pAllocations,
                pAllocationInfo
            );

        [NativeName("vmaAllocateMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result AllocateMemoryPages(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
            Ref<AllocationCreateInfo> pCreateInfo,
            nuint allocationCount,
            Ref<AllocationHandle> pAllocations,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocations = pAllocations)
            fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            fixed (
                Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements =
                    pVkMemoryRequirements
            )
            {
                return (Silk.NET.Vulkan.Result)AllocateMemoryPages(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    allocationCount,
                    __dsl_pAllocations,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BeginDefragmentation(
            AllocatorHandle allocator,
            DefragmentationInfo* pInfo,
            DefragmentationContextHandle* pContext
        ) => Underlying.Value!.BeginDefragmentation(allocator, pInfo, pContext);

        [NativeName("vmaBeginDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BeginDefragmentation(
            AllocatorHandle allocator,
            Ref<DefragmentationInfo> pInfo,
            Ref<DefragmentationContextHandle> pContext
        )
        {
            fixed (DefragmentationContextHandle* __dsl_pContext = pContext)
            fixed (DefragmentationInfo* __dsl_pInfo = pInfo)
            {
                return (Silk.NET.Vulkan.Result)BeginDefragmentation(
                    allocator,
                    __dsl_pInfo,
                    __dsl_pContext
                );
            }
        }

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BeginDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        ) => Underlying.Value!.BeginDefragmentationPass(allocator, context, pPassInfo);

        [NativeName("vmaBeginDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BeginDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        )
        {
            fixed (DefragmentationPassMoveInfo* __dsl_pPassInfo = pPassInfo)
            {
                return (Silk.NET.Vulkan.Result)BeginDefragmentationPass(
                    allocator,
                    context,
                    __dsl_pPassInfo
                );
            }
        }

        [NativeName("vmaBindBufferMemory")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BindBufferMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.BufferHandle buffer
        ) => Underlying.Value!.BindBufferMemory(allocator, allocation, buffer);

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BindBufferMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferHandle buffer,
            void* pNext
        ) =>
            Underlying.Value!.BindBufferMemory2(
                allocator,
                allocation,
                allocationLocalOffset,
                buffer,
                pNext
            );

        [NativeName("vmaBindBufferMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BindBufferMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferHandle buffer,
            Ref pNext
        )
        {
            fixed (void* __dsl_pNext = pNext)
            {
                return (Silk.NET.Vulkan.Result)BindBufferMemory2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    buffer,
                    __dsl_pNext
                );
            }
        }

        [NativeName("vmaBindImageMemory")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BindImageMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.ImageHandle image
        ) => Underlying.Value!.BindImageMemory(allocator, allocation, image);

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BindImageMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageHandle image,
            void* pNext
        ) =>
            Underlying.Value!.BindImageMemory2(
                allocator,
                allocation,
                allocationLocalOffset,
                image,
                pNext
            );

        [NativeName("vmaBindImageMemory2")]
        [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result BindImageMemory2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageHandle image,
            Ref pNext
        )
        {
            fixed (void* __dsl_pNext = pNext)
            {
                return (Silk.NET.Vulkan.Result)BindImageMemory2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    image,
                    __dsl_pNext
                );
            }
        }

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BuildStatsString(
            AllocatorHandle allocator,
            sbyte** ppStatsString,
            uint detailedMap
        ) => Underlying.Value!.BuildStatsString(allocator, ppStatsString, detailedMap);

        [NativeName("vmaBuildStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BuildStatsString(
            AllocatorHandle allocator,
            Ref2D<sbyte> ppStatsString,
            MaybeBool<uint> detailedMap
        )
        {
            fixed (sbyte** __dsl_ppStatsString = ppStatsString)
            {
                BuildStatsString(allocator, __dsl_ppStatsString, (uint)detailedMap);
            }
        }

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BuildVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            sbyte** ppStatsString,
            uint detailedMap
        ) =>
            Underlying.Value!.BuildVirtualBlockStatsString(
                virtualBlock,
                ppStatsString,
                detailedMap
            );

        [NativeName("vmaBuildVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void BuildVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            Ref2D<sbyte> ppStatsString,
            MaybeBool<uint> detailedMap
        )
        {
            fixed (sbyte** __dsl_ppStatsString = ppStatsString)
            {
                BuildVirtualBlockStatsString(virtualBlock, __dsl_ppStatsString, (uint)detailedMap);
            }
        }

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculatePoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            DetailedStatistics* pPoolStats
        ) => Underlying.Value!.CalculatePoolStatistics(allocator, pool, pPoolStats);

        [NativeName("vmaCalculatePoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculatePoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<DetailedStatistics> pPoolStats
        )
        {
            fixed (DetailedStatistics* __dsl_pPoolStats = pPoolStats)
            {
                CalculatePoolStatistics(allocator, pool, __dsl_pPoolStats);
            }
        }

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculateStatistics(
            AllocatorHandle allocator,
            TotalStatistics* pStats
        ) => Underlying.Value!.CalculateStatistics(allocator, pStats);

        [NativeName("vmaCalculateStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculateStatistics(
            AllocatorHandle allocator,
            Ref<TotalStatistics> pStats
        )
        {
            fixed (TotalStatistics* __dsl_pStats = pStats)
            {
                CalculateStatistics(allocator, __dsl_pStats);
            }
        }

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculateVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            DetailedStatistics* pStats
        ) => Underlying.Value!.CalculateVirtualBlockStatistics(virtualBlock, pStats);

        [NativeName("vmaCalculateVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void CalculateVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Ref<DetailedStatistics> pStats
        )
        {
            fixed (DetailedStatistics* __dsl_pStats = pStats)
            {
                CalculateVirtualBlockStatistics(virtualBlock, __dsl_pStats);
            }
        }

        [NativeName("vmaCheckCorruption")]
        [NativeFunction("vma", EntryPoint = "vmaCheckCorruption")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CheckCorruption(
            AllocatorHandle allocator,
            uint memoryTypeBits
        ) => Underlying.Value!.CheckCorruption(allocator, memoryTypeBits);

        [NativeName("vmaCheckPoolCorruption")]
        [NativeFunction("vma", EntryPoint = "vmaCheckPoolCorruption")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CheckPoolCorruption(
            AllocatorHandle allocator,
            PoolHandle pool
        ) => Underlying.Value!.CheckPoolCorruption(allocator, pool);

        [NativeName("vmaClearVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaClearVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void ClearVirtualBlock(VirtualBlockHandle virtualBlock) =>
            Underlying.Value!.ClearVirtualBlock(virtualBlock);

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CopyAllocationToMemory(
            AllocatorHandle allocator,
            AllocationHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            void* pDstHostPointer,
            ulong size
        ) =>
            Underlying.Value!.CopyAllocationToMemory(
                allocator,
                srcAllocation,
                srcAllocationLocalOffset,
                pDstHostPointer,
                size
            );

        [NativeName("vmaCopyAllocationToMemory")]
        [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CopyAllocationToMemory(
            AllocatorHandle allocator,
            AllocationHandle srcAllocation,
            ulong srcAllocationLocalOffset,
            Ref pDstHostPointer,
            ulong size
        )
        {
            fixed (void* __dsl_pDstHostPointer = pDstHostPointer)
            {
                return (Silk.NET.Vulkan.Result)CopyAllocationToMemory(
                    allocator,
                    srcAllocation,
                    srcAllocationLocalOffset,
                    __dsl_pDstHostPointer,
                    size
                );
            }
        }

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CopyMemoryToAllocation(
            AllocatorHandle allocator,
            void* pSrcHostPointer,
            AllocationHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        ) =>
            Underlying.Value!.CopyMemoryToAllocation(
                allocator,
                pSrcHostPointer,
                dstAllocation,
                dstAllocationLocalOffset,
                size
            );

        [NativeName("vmaCopyMemoryToAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CopyMemoryToAllocation(
            AllocatorHandle allocator,
            Ref pSrcHostPointer,
            AllocationHandle dstAllocation,
            ulong dstAllocationLocalOffset,
            ulong size
        )
        {
            fixed (void* __dsl_pSrcHostPointer = pSrcHostPointer)
            {
                return (Silk.NET.Vulkan.Result)CopyMemoryToAllocation(
                    allocator,
                    __dsl_pSrcHostPointer,
                    dstAllocation,
                    dstAllocationLocalOffset,
                    size
                );
            }
        }

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingBuffer(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer
        ) =>
            Underlying.Value!.CreateAliasingBuffer(
                allocator,
                allocation,
                pBufferCreateInfo,
                pBuffer
            );

        [NativeName("vmaCreateAliasingBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingBuffer(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
        )
        {
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAliasingBuffer(
                    allocator,
                    allocation,
                    __dsl_pBufferCreateInfo,
                    __dsl_pBuffer
                );
            }
        }

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingBuffer2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer
        ) =>
            Underlying.Value!.CreateAliasingBuffer2(
                allocator,
                allocation,
                allocationLocalOffset,
                pBufferCreateInfo,
                pBuffer
            );

        [NativeName("vmaCreateAliasingBuffer2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingBuffer2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
        )
        {
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAliasingBuffer2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    __dsl_pBufferCreateInfo,
                    __dsl_pBuffer
                );
            }
        }

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingImage(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage
        ) => Underlying.Value!.CreateAliasingImage(allocator, allocation, pImageCreateInfo, pImage);

        [NativeName("vmaCreateAliasingImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingImage(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage
        )
        {
            fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAliasingImage(
                    allocator,
                    allocation,
                    __dsl_pImageCreateInfo,
                    __dsl_pImage
                );
            }
        }

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingImage2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage
        ) =>
            Underlying.Value!.CreateAliasingImage2(
                allocator,
                allocation,
                allocationLocalOffset,
                pImageCreateInfo,
                pImage
            );

        [NativeName("vmaCreateAliasingImage2")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAliasingImage2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong allocationLocalOffset,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage
        )
        {
            fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAliasingImage2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    __dsl_pImageCreateInfo,
                    __dsl_pImage
                );
            }
        }

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAllocator(
            AllocatorCreateInfo* pCreateInfo,
            AllocatorHandle* pAllocator
        ) => Underlying.Value!.CreateAllocator(pCreateInfo, pAllocator);

        [NativeName("vmaCreateAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateAllocator(
            Ref<AllocatorCreateInfo> pCreateInfo,
            Ref<AllocatorHandle> pAllocator
        )
        {
            fixed (AllocatorHandle* __dsl_pAllocator = pAllocator)
            fixed (AllocatorCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateAllocator(__dsl_pCreateInfo, __dsl_pAllocator);
            }
        }

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.CreateBuffer(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateBuffer(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateBuffer(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreateBufferWithAlignment")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateBufferWithAlignment(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            ulong minAlignment,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.CreateBufferWithAlignment(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                minAlignment,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateBufferWithAlignment")]
        [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateBufferWithAlignment(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            ulong minAlignment,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateBufferWithAlignment(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    minAlignment,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreateDedicatedBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateDedicatedBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            void* pMemoryAllocateNext,
            Silk.NET.Vulkan.BufferHandle* pBuffer,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.CreateDedicatedBuffer(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pMemoryAllocateNext,
                pBuffer,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateDedicatedBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateDedicatedBuffer(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
            fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateDedicatedBuffer(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreateDedicatedImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateDedicatedImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            void* pMemoryAllocateNext,
            Silk.NET.Vulkan.ImageHandle* pImage,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.CreateDedicatedImage(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pMemoryAllocateNext,
                pImage,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateDedicatedImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateDedicatedImage(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref pMemoryAllocateNext,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
            fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateDedicatedImage(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pImage,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            Silk.NET.Vulkan.ImageHandle* pImage,
            AllocationHandle* pAllocation,
            AllocationInfo* pAllocationInfo
        ) =>
            Underlying.Value!.CreateImage(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pImage,
                pAllocation,
                pAllocationInfo
            );

        [NativeName("vmaCreateImage")]
        [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateImage(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<Silk.NET.Vulkan.ImageHandle> pImage,
            Ref<AllocationHandle> pAllocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateImage(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pImage,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
            }
        }

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreatePool(
            AllocatorHandle allocator,
            PoolCreateInfo* pCreateInfo,
            PoolHandle* pPool
        ) => Underlying.Value!.CreatePool(allocator, pCreateInfo, pPool);

        [NativeName("vmaCreatePool")]
        [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreatePool(
            AllocatorHandle allocator,
            Ref<PoolCreateInfo> pCreateInfo,
            Ref<PoolHandle> pPool
        )
        {
            fixed (PoolHandle* __dsl_pPool = pPool)
            fixed (PoolCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreatePool(
                    allocator,
                    __dsl_pCreateInfo,
                    __dsl_pPool
                );
            }
        }

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateVirtualBlock(
            VirtualBlockCreateInfo* pCreateInfo,
            VirtualBlockHandle* pVirtualBlock
        ) => Underlying.Value!.CreateVirtualBlock(pCreateInfo, pVirtualBlock);

        [NativeName("vmaCreateVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result CreateVirtualBlock(
            Ref<VirtualBlockCreateInfo> pCreateInfo,
            Ref<VirtualBlockHandle> pVirtualBlock
        )
        {
            fixed (VirtualBlockHandle* __dsl_pVirtualBlock = pVirtualBlock)
            fixed (VirtualBlockCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)CreateVirtualBlock(
                    __dsl_pCreateInfo,
                    __dsl_pVirtualBlock
                );
            }
        }

        [NativeName("vmaDestroyAllocator")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyAllocator")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DestroyAllocator(AllocatorHandle allocator) =>
            Underlying.Value!.DestroyAllocator(allocator);

        [NativeName("vmaDestroyBuffer")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyBuffer")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DestroyBuffer(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferHandle buffer,
            AllocationHandle allocation
        ) => Underlying.Value!.DestroyBuffer(allocator, buffer, allocation);

        [NativeName("vmaDestroyImage")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyImage")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DestroyImage(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageHandle image,
            AllocationHandle allocation
        ) => Underlying.Value!.DestroyImage(allocator, image, allocation);

        [NativeName("vmaDestroyPool")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyPool")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DestroyPool(AllocatorHandle allocator, PoolHandle pool) =>
            Underlying.Value!.DestroyPool(allocator, pool);

        [NativeName("vmaDestroyVirtualBlock")]
        [NativeFunction("vma", EntryPoint = "vmaDestroyVirtualBlock")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void DestroyVirtualBlock(VirtualBlockHandle virtualBlock) =>
            Underlying.Value!.DestroyVirtualBlock(virtualBlock);

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void EndDefragmentation(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationStats* pStats
        ) => Underlying.Value!.EndDefragmentation(allocator, context, pStats);

        [NativeName("vmaEndDefragmentation")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void EndDefragmentation(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationStats> pStats
        )
        {
            fixed (DefragmentationStats* __dsl_pStats = pStats)
            {
                EndDefragmentation(allocator, context, __dsl_pStats);
            }
        }

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result EndDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            DefragmentationPassMoveInfo* pPassInfo
        ) => Underlying.Value!.EndDefragmentationPass(allocator, context, pPassInfo);

        [NativeName("vmaEndDefragmentationPass")]
        [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result EndDefragmentationPass(
            AllocatorHandle allocator,
            DefragmentationContextHandle context,
            Ref<DefragmentationPassMoveInfo> pPassInfo
        )
        {
            fixed (DefragmentationPassMoveInfo* __dsl_pPassInfo = pPassInfo)
            {
                return (Silk.NET.Vulkan.Result)EndDefragmentationPass(
                    allocator,
                    context,
                    __dsl_pPassInfo
                );
            }
        }

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndex(
            AllocatorHandle allocator,
            uint memoryTypeBits,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        ) =>
            Underlying.Value!.FindMemoryTypeIndex(
                allocator,
                memoryTypeBits,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFindMemoryTypeIndex")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndex(
            AllocatorHandle allocator,
            uint memoryTypeBits,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        )
        {
            fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)FindMemoryTypeIndex(
                    allocator,
                    memoryTypeBits,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
            }
        }

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        ) =>
            Underlying.Value!.FindMemoryTypeIndexForBufferInfo(
                allocator,
                pBufferCreateInfo,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        )
        {
            fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)FindMemoryTypeIndexForBufferInfo(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
            }
        }

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
            AllocationCreateInfo* pAllocationCreateInfo,
            uint* pMemoryTypeIndex
        ) =>
            Underlying.Value!.FindMemoryTypeIndexForImageInfo(
                allocator,
                pImageCreateInfo,
                pAllocationCreateInfo,
                pMemoryTypeIndex
            );

        [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
        [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
            AllocatorHandle allocator,
            Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
            Ref<AllocationCreateInfo> pAllocationCreateInfo,
            Ref<uint> pMemoryTypeIndex
        )
        {
            fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
            fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
            fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)FindMemoryTypeIndexForImageInfo(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
            }
        }

        [NativeName("vmaFlushAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FlushAllocation(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong offset,
            ulong size
        ) => Underlying.Value!.FlushAllocation(allocator, allocation, offset, size);

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FlushAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            AllocationHandle* allocations,
            ulong* offsets,
            ulong* sizes
        ) =>
            Underlying.Value!.FlushAllocations(
                allocator,
                allocationCount,
                allocations,
                offsets,
                sizes
            );

        [NativeName("vmaFlushAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result FlushAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            Ref<AllocationHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        )
        {
            fixed (ulong* __dsl_sizes = sizes)
            fixed (ulong* __dsl_offsets = offsets)
            fixed (AllocationHandle* __dsl_allocations = allocations)
            {
                return (Silk.NET.Vulkan.Result)FlushAllocations(
                    allocator,
                    allocationCount,
                    __dsl_allocations,
                    __dsl_offsets,
                    __dsl_sizes
                );
            }
        }

        [NativeName("vmaFreeMemory")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeMemory(AllocatorHandle allocator, AllocationHandle allocation) =>
            Underlying.Value!.FreeMemory(allocator, allocation);

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeMemoryPages(
            AllocatorHandle allocator,
            nuint allocationCount,
            AllocationHandle* pAllocations
        ) => Underlying.Value!.FreeMemoryPages(allocator, allocationCount, pAllocations);

        [NativeName("vmaFreeMemoryPages")]
        [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeMemoryPages(
            AllocatorHandle allocator,
            nuint allocationCount,
            Ref<AllocationHandle> pAllocations
        )
        {
            fixed (AllocationHandle* __dsl_pAllocations = pAllocations)
            {
                FreeMemoryPages(allocator, allocationCount, __dsl_pAllocations);
            }
        }

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeStatsString(AllocatorHandle allocator, sbyte* pStatsString) =>
            Underlying.Value!.FreeStatsString(allocator, pStatsString);

        [NativeName("vmaFreeStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeStatsString(AllocatorHandle allocator, Ref<sbyte> pStatsString)
        {
            fixed (sbyte* __dsl_pStatsString = pStatsString)
            {
                FreeStatsString(allocator, __dsl_pStatsString);
            }
        }

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            sbyte* pStatsString
        ) => Underlying.Value!.FreeVirtualBlockStatsString(virtualBlock, pStatsString);

        [NativeName("vmaFreeVirtualBlockStatsString")]
        [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void FreeVirtualBlockStatsString(
            VirtualBlockHandle virtualBlock,
            Ref<sbyte> pStatsString
        )
        {
            fixed (sbyte* __dsl_pStatsString = pStatsString)
            {
                FreeVirtualBlockStatsString(virtualBlock, __dsl_pStatsString);
            }
        }

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationInfo(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            AllocationInfo* pAllocationInfo
        ) => Underlying.Value!.GetAllocationInfo(allocator, allocation, pAllocationInfo);

        [NativeName("vmaGetAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationInfo(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<AllocationInfo> pAllocationInfo
        )
        {
            fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
            {
                GetAllocationInfo(allocator, allocation, __dsl_pAllocationInfo);
            }
        }

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationInfo2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            AllocationInfo2* pAllocationInfo
        ) => Underlying.Value!.GetAllocationInfo2(allocator, allocation, pAllocationInfo);

        [NativeName("vmaGetAllocationInfo2")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationInfo2(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<AllocationInfo2> pAllocationInfo
        )
        {
            fixed (AllocationInfo2* __dsl_pAllocationInfo = pAllocationInfo)
            {
                GetAllocationInfo2(allocator, allocation, __dsl_pAllocationInfo);
            }
        }

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationMemoryProperties(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
        ) => Underlying.Value!.GetAllocationMemoryProperties(allocator, allocation, pFlags);

        [NativeName("vmaGetAllocationMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocationMemoryProperties(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
        )
        {
            fixed (Silk.NET.Vulkan.MemoryPropertyFlags* __dsl_pFlags = pFlags)
            {
                GetAllocationMemoryProperties(allocator, allocation, __dsl_pFlags);
            }
        }

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocatorInfo(
            AllocatorHandle allocator,
            AllocatorInfo* pAllocatorInfo
        ) => Underlying.Value!.GetAllocatorInfo(allocator, pAllocatorInfo);

        [NativeName("vmaGetAllocatorInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetAllocatorInfo(
            AllocatorHandle allocator,
            Ref<AllocatorInfo> pAllocatorInfo
        )
        {
            fixed (AllocatorInfo* __dsl_pAllocatorInfo = pAllocatorInfo)
            {
                GetAllocatorInfo(allocator, __dsl_pAllocatorInfo);
            }
        }

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetHeapBudgets(AllocatorHandle allocator, Budget* pBudgets) =>
            Underlying.Value!.GetHeapBudgets(allocator, pBudgets);

        [NativeName("vmaGetHeapBudgets")]
        [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetHeapBudgets(AllocatorHandle allocator, Ref<Budget> pBudgets)
        {
            fixed (Budget* __dsl_pBudgets = pBudgets)
            {
                GetHeapBudgets(allocator, __dsl_pBudgets);
            }
        }

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryProperties(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** ppPhysicalDeviceMemoryProperties
        ) => Underlying.Value!.GetMemoryProperties(allocator, ppPhysicalDeviceMemoryProperties);

        [NativeName("vmaGetMemoryProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryProperties(
            AllocatorHandle allocator,
            Ref2D<Silk.NET.Vulkan.PhysicalDeviceMemoryProperties> ppPhysicalDeviceMemoryProperties
        )
        {
            fixed (
                Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** __dsl_ppPhysicalDeviceMemoryProperties =
                    ppPhysicalDeviceMemoryProperties
            )
            {
                GetMemoryProperties(allocator, __dsl_ppPhysicalDeviceMemoryProperties);
            }
        }

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryTypeProperties(
            AllocatorHandle allocator,
            uint memoryTypeIndex,
            Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
        ) => Underlying.Value!.GetMemoryTypeProperties(allocator, memoryTypeIndex, pFlags);

        [NativeName("vmaGetMemoryTypeProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetMemoryTypeProperties(
            AllocatorHandle allocator,
            uint memoryTypeIndex,
            Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
        )
        {
            fixed (Silk.NET.Vulkan.MemoryPropertyFlags* __dsl_pFlags = pFlags)
            {
                GetMemoryTypeProperties(allocator, memoryTypeIndex, __dsl_pFlags);
            }
        }

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPhysicalDeviceProperties(
            AllocatorHandle allocator,
            Silk.NET.Vulkan.PhysicalDeviceProperties** ppPhysicalDeviceProperties
        ) => Underlying.Value!.GetPhysicalDeviceProperties(allocator, ppPhysicalDeviceProperties);

        [NativeName("vmaGetPhysicalDeviceProperties")]
        [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPhysicalDeviceProperties(
            AllocatorHandle allocator,
            Ref2D<Silk.NET.Vulkan.PhysicalDeviceProperties> ppPhysicalDeviceProperties
        )
        {
            fixed (
                Silk.NET.Vulkan.PhysicalDeviceProperties** __dsl_ppPhysicalDeviceProperties =
                    ppPhysicalDeviceProperties
            )
            {
                GetPhysicalDeviceProperties(allocator, __dsl_ppPhysicalDeviceProperties);
            }
        }

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPoolName(
            AllocatorHandle allocator,
            PoolHandle pool,
            sbyte** ppName
        ) => Underlying.Value!.GetPoolName(allocator, pool, ppName);

        [NativeName("vmaGetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPoolName(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref2D<sbyte> ppName
        )
        {
            fixed (sbyte** __dsl_ppName = ppName)
            {
                GetPoolName(allocator, pool, __dsl_ppName);
            }
        }

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Statistics* pPoolStats
        ) => Underlying.Value!.GetPoolStatistics(allocator, pool, pPoolStats);

        [NativeName("vmaGetPoolStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetPoolStatistics(
            AllocatorHandle allocator,
            PoolHandle pool,
            Ref<Statistics> pPoolStats
        )
        {
            fixed (Statistics* __dsl_pPoolStats = pPoolStats)
            {
                GetPoolStatistics(allocator, pool, __dsl_pPoolStats);
            }
        }

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVirtualAllocationInfo(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            VirtualAllocationInfo* pVirtualAllocInfo
        ) =>
            Underlying.Value!.GetVirtualAllocationInfo(virtualBlock, allocation, pVirtualAllocInfo);

        [NativeName("vmaGetVirtualAllocationInfo")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVirtualAllocationInfo(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            Ref<VirtualAllocationInfo> pVirtualAllocInfo
        )
        {
            fixed (VirtualAllocationInfo* __dsl_pVirtualAllocInfo = pVirtualAllocInfo)
            {
                GetVirtualAllocationInfo(virtualBlock, allocation, __dsl_pVirtualAllocInfo);
            }
        }

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Statistics* pStats
        ) => Underlying.Value!.GetVirtualBlockStatistics(virtualBlock, pStats);

        [NativeName("vmaGetVirtualBlockStatistics")]
        [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void GetVirtualBlockStatistics(
            VirtualBlockHandle virtualBlock,
            Ref<Statistics> pStats
        )
        {
            fixed (Statistics* __dsl_pStats = pStats)
            {
                GetVirtualBlockStatistics(virtualBlock, __dsl_pStats);
            }
        }

        [NativeName("vmaInvalidateAllocation")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocation")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result InvalidateAllocation(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            ulong offset,
            ulong size
        ) => Underlying.Value!.InvalidateAllocation(allocator, allocation, offset, size);

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result InvalidateAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            AllocationHandle* allocations,
            ulong* offsets,
            ulong* sizes
        ) =>
            Underlying.Value!.InvalidateAllocations(
                allocator,
                allocationCount,
                allocations,
                offsets,
                sizes
            );

        [NativeName("vmaInvalidateAllocations")]
        [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result InvalidateAllocations(
            AllocatorHandle allocator,
            uint allocationCount,
            Ref<AllocationHandle> allocations,
            Ref<ulong> offsets,
            Ref<ulong> sizes
        )
        {
            fixed (ulong* __dsl_sizes = sizes)
            fixed (ulong* __dsl_offsets = offsets)
            fixed (AllocationHandle* __dsl_allocations = allocations)
            {
                return (Silk.NET.Vulkan.Result)InvalidateAllocations(
                    allocator,
                    allocationCount,
                    __dsl_allocations,
                    __dsl_offsets,
                    __dsl_sizes
                );
            }
        }

        [NativeName("vmaIsVirtualBlockEmpty")]
        [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static MaybeBool<uint> IsVirtualBlockEmpty(VirtualBlockHandle virtualBlock) =>
            Underlying.Value!.IsVirtualBlockEmpty(virtualBlock);

        [NativeName("vmaIsVirtualBlockEmpty")]
        [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static uint IsVirtualBlockEmptyRaw(VirtualBlockHandle virtualBlock) =>
            Underlying.Value!.IsVirtualBlockEmptyRaw(virtualBlock);

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result MapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            void** ppData
        ) => Underlying.Value!.MapMemory(allocator, allocation, ppData);

        [NativeName("vmaMapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result MapMemory(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref2D ppData
        )
        {
            fixed (void** __dsl_ppData = ppData)
            {
                return (Silk.NET.Vulkan.Result)MapMemory(allocator, allocation, __dsl_ppData);
            }
        }

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetAllocationName(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            sbyte* pName
        ) => Underlying.Value!.SetAllocationName(allocator, allocation, pName);

        [NativeName("vmaSetAllocationName")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetAllocationName(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref<sbyte> pName
        )
        {
            fixed (sbyte* __dsl_pName = pName)
            {
                SetAllocationName(allocator, allocation, __dsl_pName);
            }
        }

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetAllocationUserData(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            void* pUserData
        ) => Underlying.Value!.SetAllocationUserData(allocator, allocation, pUserData);

        [NativeName("vmaSetAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetAllocationUserData(
            AllocatorHandle allocator,
            AllocationHandle allocation,
            Ref pUserData
        )
        {
            fixed (void* __dsl_pUserData = pUserData)
            {
                SetAllocationUserData(allocator, allocation, __dsl_pUserData);
            }
        }

        [NativeName("vmaSetCurrentFrameIndex")]
        [NativeFunction("vma", EntryPoint = "vmaSetCurrentFrameIndex")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetCurrentFrameIndex(AllocatorHandle allocator, uint frameIndex) =>
            Underlying.Value!.SetCurrentFrameIndex(allocator, frameIndex);

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte* pName) =>
            Underlying.Value!.SetPoolName(allocator, pool, pName);

        [NativeName("vmaSetPoolName")]
        [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref<sbyte> pName)
        {
            fixed (sbyte* __dsl_pName = pName)
            {
                SetPoolName(allocator, pool, __dsl_pName);
            }
        }

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetVirtualAllocationUserData(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            void* pUserData
        ) => Underlying.Value!.SetVirtualAllocationUserData(virtualBlock, allocation, pUserData);

        [NativeName("vmaSetVirtualAllocationUserData")]
        [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void SetVirtualAllocationUserData(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation,
            Ref pUserData
        )
        {
            fixed (void* __dsl_pUserData = pUserData)
            {
                SetVirtualAllocationUserData(virtualBlock, allocation, __dsl_pUserData);
            }
        }

        [NativeName("vmaUnmapMemory")]
        [NativeFunction("vma", EntryPoint = "vmaUnmapMemory")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void UnmapMemory(AllocatorHandle allocator, AllocationHandle allocation) =>
            Underlying.Value!.UnmapMemory(allocator, allocation);

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result VirtualAllocate(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationCreateInfo* pCreateInfo,
            VirtualAllocationHandle* pAllocation,
            ulong* pOffset
        ) => Underlying.Value!.VirtualAllocate(virtualBlock, pCreateInfo, pAllocation, pOffset);

        [NativeName("vmaVirtualAllocate")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static Silk.NET.Vulkan.Result VirtualAllocate(
            VirtualBlockHandle virtualBlock,
            Ref<VirtualAllocationCreateInfo> pCreateInfo,
            Ref<VirtualAllocationHandle> pAllocation,
            Ref<ulong> pOffset
        )
        {
            fixed (ulong* __dsl_pOffset = pOffset)
            fixed (VirtualAllocationHandle* __dsl_pAllocation = pAllocation)
            fixed (VirtualAllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
            {
                return (Silk.NET.Vulkan.Result)VirtualAllocate(
                    virtualBlock,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pOffset
                );
            }
        }

        [NativeName("vmaVirtualFree")]
        [NativeFunction("vma", EntryPoint = "vmaVirtualFree")]
        [MethodImpl(
            MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization
        )]
        public static void VirtualFree(
            VirtualBlockHandle virtualBlock,
            VirtualAllocationHandle allocation
        ) => Underlying.Value!.VirtualFree(virtualBlock, allocation);
    }

    [NativeName("VMA_VERSION")]
    public const uint Version = (((((uint)(3)) << 22) | (((uint)(5)) << 12) | ((uint)(0))));

    [NativeName("VMA_VULKAN_VERSION")]
    public const int VulkanVersion = 1004000;

    [NativeName("VMA_DEDICATED_ALLOCATION")]
    public const int DedicatedAllocation = 1;

    [NativeName("VMA_BIND_MEMORY2")]
    public const int BindMemory2 = 1;

    [NativeName("VMA_GET_PHYSICAL_DEVICE_PROPERTIES2")]
    public const int GetPhysicalDeviceProperties2 = 1;

    [NativeName("VMA_MEMORY_BUDGET")]
    public const int MemoryBudget = 1;

    [NativeName("VMA_BUFFER_DEVICE_ADDRESS")]
    public const int BufferDeviceAddress = 1;

    [NativeName("VMA_MEMORY_PRIORITY")]
    public const int MemoryPriority = 1;

    [NativeName("VMA_KHR_MAINTENANCE4")]
    public const int KhrMaintenance4 = 1;

    [NativeName("VMA_KHR_MAINTENANCE5")]
    public const int KhrMaintenance5 = 1;

    [NativeName("VMA_KHR_EXTENDED_FLAGS")]
    public const int KhrExtendedFlags = 1;

    [NativeName("VMA_EXTERNAL_MEMORY")]
    public const int ExternalMemory = 1;

    [NativeName("VMA_EXTERNAL_MEMORY_WIN32")]
    public const int ExternalMemoryWin32 = 0;

    [NativeName("VMA_STATS_STRING_ENABLED")]
    public const int StatsStringEnabled = 1;

    [NativeName("vmaAllocateDedicatedMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateDedicatedMemory(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        void* pMemoryAllocateNext,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.MemoryRequirements*,
                AllocationCreateInfo*,
                void*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[0] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[0] = nativeContext.LoadFunction("vmaAllocateDedicatedMemory", "vma")
            )
        )(
            allocator,
            pVkMemoryRequirements,
            pCreateInfo,
            pMemoryAllocateNext,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateDedicatedMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateDedicatedMemory(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        void* pMemoryAllocateNext,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.AllocateDedicatedMemory(
            allocator,
            pVkMemoryRequirements,
            pCreateInfo,
            pMemoryAllocateNext,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateDedicatedMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateDedicatedMemory(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
        fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        fixed (
            Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements = pVkMemoryRequirements
        )
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).AllocateDedicatedMemory(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaAllocateDedicatedMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateDedicatedMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateDedicatedMemory(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.AllocateDedicatedMemory(
            allocator,
            pVkMemoryRequirements,
            pCreateInfo,
            pMemoryAllocateNext,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateMemory(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.MemoryRequirements*,
                AllocationCreateInfo*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[1] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[1] = nativeContext.LoadFunction("vmaAllocateMemory", "vma")
            )
        )(allocator, pVkMemoryRequirements, pCreateInfo, pAllocation, pAllocationInfo);

    [NativeName("vmaAllocateMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateMemory(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.AllocateMemory(
            allocator,
            pVkMemoryRequirements,
            pCreateInfo,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateMemory(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        fixed (
            Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements = pVkMemoryRequirements
        )
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).AllocateMemory(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaAllocateMemory")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateMemory(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.AllocateMemory(
            allocator,
            pVkMemoryRequirements,
            pCreateInfo,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemoryForBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateMemoryForBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.BufferHandle,
                AllocationCreateInfo*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[2] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[2] = nativeContext.LoadFunction("vmaAllocateMemoryForBuffer", "vma")
            )
        )(allocator, buffer, pCreateInfo, pAllocation, pAllocationInfo);

    [NativeName("vmaAllocateMemoryForBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.AllocateMemoryForBuffer(
            allocator,
            buffer,
            pCreateInfo,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemoryForBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateMemoryForBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).AllocateMemoryForBuffer(
                    allocator,
                    buffer,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaAllocateMemoryForBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateMemoryForBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.AllocateMemoryForBuffer(
            allocator,
            buffer,
            pCreateInfo,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemoryForImage")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateMemoryForImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.ImageHandle,
                AllocationCreateInfo*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[3] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[3] = nativeContext.LoadFunction("vmaAllocateMemoryForImage", "vma")
            )
        )(allocator, image, pCreateInfo, pAllocation, pAllocationInfo);

    [NativeName("vmaAllocateMemoryForImage")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateMemoryForImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        AllocationCreateInfo* pCreateInfo,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.AllocateMemoryForImage(
            allocator,
            image,
            pCreateInfo,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemoryForImage")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateMemoryForImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).AllocateMemoryForImage(
                    allocator,
                    image,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaAllocateMemoryForImage")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryForImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateMemoryForImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        Ref<AllocationCreateInfo> pCreateInfo,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.AllocateMemoryForImage(
            allocator,
            image,
            pCreateInfo,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateMemoryPages(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        nuint allocationCount,
        AllocationHandle* pAllocations,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.MemoryRequirements*,
                AllocationCreateInfo*,
                nuint,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[4] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[4] = nativeContext.LoadFunction("vmaAllocateMemoryPages", "vma")
            )
        )(
            allocator,
            pVkMemoryRequirements,
            pCreateInfo,
            allocationCount,
            pAllocations,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateMemoryPages(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.MemoryRequirements* pVkMemoryRequirements,
        AllocationCreateInfo* pCreateInfo,
        nuint allocationCount,
        AllocationHandle* pAllocations,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.AllocateMemoryPages(
            allocator,
            pVkMemoryRequirements,
            pCreateInfo,
            allocationCount,
            pAllocations,
            pAllocationInfo
        );

    [NativeName("vmaAllocateMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.AllocateMemoryPages(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        nuint allocationCount,
        Ref<AllocationHandle> pAllocations,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocations = pAllocations)
        fixed (AllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        fixed (
            Silk.NET.Vulkan.MemoryRequirements* __dsl_pVkMemoryRequirements = pVkMemoryRequirements
        )
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).AllocateMemoryPages(
                    allocator,
                    __dsl_pVkMemoryRequirements,
                    __dsl_pCreateInfo,
                    allocationCount,
                    __dsl_pAllocations,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaAllocateMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaAllocateMemoryPages")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result AllocateMemoryPages(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.MemoryRequirements> pVkMemoryRequirements,
        Ref<AllocationCreateInfo> pCreateInfo,
        nuint allocationCount,
        Ref<AllocationHandle> pAllocations,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.AllocateMemoryPages(
            allocator,
            pVkMemoryRequirements,
            pCreateInfo,
            allocationCount,
            pAllocations,
            pAllocationInfo
        );

    [NativeName("vmaBeginDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BeginDefragmentation(
        AllocatorHandle allocator,
        DefragmentationInfo* pInfo,
        DefragmentationContextHandle* pContext
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                DefragmentationInfo*,
                DefragmentationContextHandle*,
                Silk.NET.Vulkan.Result>)(
                _slots[5] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[5] = nativeContext.LoadFunction("vmaBeginDefragmentation", "vma")
            )
        )(allocator, pInfo, pContext);

    [NativeName("vmaBeginDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BeginDefragmentation(
        AllocatorHandle allocator,
        DefragmentationInfo* pInfo,
        DefragmentationContextHandle* pContext
    ) => DllImport.BeginDefragmentation(allocator, pInfo, pContext);

    [NativeName("vmaBeginDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BeginDefragmentation(
        AllocatorHandle allocator,
        Ref<DefragmentationInfo> pInfo,
        Ref<DefragmentationContextHandle> pContext
    )
    {
        fixed (DefragmentationContextHandle* __dsl_pContext = pContext)
        fixed (DefragmentationInfo* __dsl_pInfo = pInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).BeginDefragmentation(allocator, __dsl_pInfo, __dsl_pContext);
        }
    }

    [NativeName("vmaBeginDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BeginDefragmentation(
        AllocatorHandle allocator,
        Ref<DefragmentationInfo> pInfo,
        Ref<DefragmentationContextHandle> pContext
    ) => DllImport.BeginDefragmentation(allocator, pInfo, pContext);

    [NativeName("vmaBeginDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BeginDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationPassMoveInfo* pPassInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                DefragmentationContextHandle,
                DefragmentationPassMoveInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[6] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[6] = nativeContext.LoadFunction("vmaBeginDefragmentationPass", "vma")
            )
        )(allocator, context, pPassInfo);

    [NativeName("vmaBeginDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BeginDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationPassMoveInfo* pPassInfo
    ) => DllImport.BeginDefragmentationPass(allocator, context, pPassInfo);

    [NativeName("vmaBeginDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BeginDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationPassMoveInfo> pPassInfo
    )
    {
        fixed (DefragmentationPassMoveInfo* __dsl_pPassInfo = pPassInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).BeginDefragmentationPass(allocator, context, __dsl_pPassInfo);
        }
    }

    [NativeName("vmaBeginDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaBeginDefragmentationPass")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BeginDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationPassMoveInfo> pPassInfo
    ) => DllImport.BeginDefragmentationPass(allocator, context, pPassInfo);

    [NativeName("vmaBindBufferMemory")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BindBufferMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.BufferHandle buffer
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                Silk.NET.Vulkan.BufferHandle,
                Silk.NET.Vulkan.Result>)(
                _slots[7] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[7] = nativeContext.LoadFunction("vmaBindBufferMemory", "vma")
            )
        )(allocator, allocation, buffer);

    [NativeName("vmaBindBufferMemory")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BindBufferMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.BufferHandle buffer
    ) => DllImport.BindBufferMemory(allocator, allocation, buffer);

    [NativeName("vmaBindBufferMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BindBufferMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferHandle buffer,
        void* pNext
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                ulong,
                Silk.NET.Vulkan.BufferHandle,
                void*,
                Silk.NET.Vulkan.Result>)(
                _slots[8] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[8] = nativeContext.LoadFunction("vmaBindBufferMemory2", "vma")
            )
        )(allocator, allocation, allocationLocalOffset, buffer, pNext);

    [NativeName("vmaBindBufferMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BindBufferMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferHandle buffer,
        void* pNext
    ) => DllImport.BindBufferMemory2(allocator, allocation, allocationLocalOffset, buffer, pNext);

    [NativeName("vmaBindBufferMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BindBufferMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferHandle buffer,
        Ref pNext
    )
    {
        fixed (void* __dsl_pNext = pNext)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).BindBufferMemory2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    buffer,
                    __dsl_pNext
                );
        }
    }

    [NativeName("vmaBindBufferMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindBufferMemory2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BindBufferMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferHandle buffer,
        Ref pNext
    ) => DllImport.BindBufferMemory2(allocator, allocation, allocationLocalOffset, buffer, pNext);

    [NativeName("vmaBindImageMemory")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BindImageMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.ImageHandle image
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                Silk.NET.Vulkan.ImageHandle,
                Silk.NET.Vulkan.Result>)(
                _slots[9] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[9] = nativeContext.LoadFunction("vmaBindImageMemory", "vma")
            )
        )(allocator, allocation, image);

    [NativeName("vmaBindImageMemory")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BindImageMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.ImageHandle image
    ) => DllImport.BindImageMemory(allocator, allocation, image);

    [NativeName("vmaBindImageMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BindImageMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageHandle image,
        void* pNext
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                ulong,
                Silk.NET.Vulkan.ImageHandle,
                void*,
                Silk.NET.Vulkan.Result>)(
                _slots[10] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[10] = nativeContext.LoadFunction("vmaBindImageMemory2", "vma")
            )
        )(allocator, allocation, allocationLocalOffset, image, pNext);

    [NativeName("vmaBindImageMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BindImageMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageHandle image,
        void* pNext
    ) => DllImport.BindImageMemory2(allocator, allocation, allocationLocalOffset, image, pNext);

    [NativeName("vmaBindImageMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.BindImageMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageHandle image,
        Ref pNext
    )
    {
        fixed (void* __dsl_pNext = pNext)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).BindImageMemory2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    image,
                    __dsl_pNext
                );
        }
    }

    [NativeName("vmaBindImageMemory2")]
    [NativeFunction("vma", EntryPoint = "vmaBindImageMemory2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result BindImageMemory2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageHandle image,
        Ref pNext
    ) => DllImport.BindImageMemory2(allocator, allocation, allocationLocalOffset, image, pNext);

    [NativeName("vmaBuildStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.BuildStatsString(
        AllocatorHandle allocator,
        sbyte** ppStatsString,
        uint detailedMap
    ) =>
        (
            (delegate* unmanaged<AllocatorHandle, sbyte**, uint, void>)(
                _slots[11] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[11] = nativeContext.LoadFunction("vmaBuildStatsString", "vma")
            )
        )(allocator, ppStatsString, detailedMap);

    [NativeName("vmaBuildStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void BuildStatsString(
        AllocatorHandle allocator,
        sbyte** ppStatsString,
        uint detailedMap
    ) => DllImport.BuildStatsString(allocator, ppStatsString, detailedMap);

    [NativeName("vmaBuildStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.BuildStatsString(
        AllocatorHandle allocator,
        Ref2D<sbyte> ppStatsString,
        MaybeBool<uint> detailedMap
    )
    {
        fixed (sbyte** __dsl_ppStatsString = ppStatsString)
        {
            ((IVma)this).BuildStatsString(allocator, __dsl_ppStatsString, (uint)detailedMap);
        }
    }

    [NativeName("vmaBuildStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void BuildStatsString(
        AllocatorHandle allocator,
        Ref2D<sbyte> ppStatsString,
        MaybeBool<uint> detailedMap
    ) => DllImport.BuildStatsString(allocator, ppStatsString, detailedMap);

    [NativeName("vmaBuildVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.BuildVirtualBlockStatsString(
        VirtualBlockHandle virtualBlock,
        sbyte** ppStatsString,
        uint detailedMap
    ) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, sbyte**, uint, void>)(
                _slots[12] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[12] = nativeContext.LoadFunction(
                        "vmaBuildVirtualBlockStatsString",
                        "vma"
                    )
            )
        )(virtualBlock, ppStatsString, detailedMap);

    [NativeName("vmaBuildVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void BuildVirtualBlockStatsString(
        VirtualBlockHandle virtualBlock,
        sbyte** ppStatsString,
        uint detailedMap
    ) => DllImport.BuildVirtualBlockStatsString(virtualBlock, ppStatsString, detailedMap);

    [NativeName("vmaBuildVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.BuildVirtualBlockStatsString(
        VirtualBlockHandle virtualBlock,
        Ref2D<sbyte> ppStatsString,
        MaybeBool<uint> detailedMap
    )
    {
        fixed (sbyte** __dsl_ppStatsString = ppStatsString)
        {
            ((IVma)this).BuildVirtualBlockStatsString(
                virtualBlock,
                __dsl_ppStatsString,
                (uint)detailedMap
            );
        }
    }

    [NativeName("vmaBuildVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaBuildVirtualBlockStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void BuildVirtualBlockStatsString(
        VirtualBlockHandle virtualBlock,
        Ref2D<sbyte> ppStatsString,
        MaybeBool<uint> detailedMap
    ) => DllImport.BuildVirtualBlockStatsString(virtualBlock, ppStatsString, detailedMap);

    [NativeName("vmaCalculatePoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.CalculatePoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        DetailedStatistics* pPoolStats
    ) =>
        (
            (delegate* unmanaged<AllocatorHandle, PoolHandle, DetailedStatistics*, void>)(
                _slots[13] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[13] = nativeContext.LoadFunction("vmaCalculatePoolStatistics", "vma")
            )
        )(allocator, pool, pPoolStats);

    [NativeName("vmaCalculatePoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CalculatePoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        DetailedStatistics* pPoolStats
    ) => DllImport.CalculatePoolStatistics(allocator, pool, pPoolStats);

    [NativeName("vmaCalculatePoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.CalculatePoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        Ref<DetailedStatistics> pPoolStats
    )
    {
        fixed (DetailedStatistics* __dsl_pPoolStats = pPoolStats)
        {
            ((IVma)this).CalculatePoolStatistics(allocator, pool, __dsl_pPoolStats);
        }
    }

    [NativeName("vmaCalculatePoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculatePoolStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CalculatePoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        Ref<DetailedStatistics> pPoolStats
    ) => DllImport.CalculatePoolStatistics(allocator, pool, pPoolStats);

    [NativeName("vmaCalculateStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.CalculateStatistics(AllocatorHandle allocator, TotalStatistics* pStats) =>
        (
            (delegate* unmanaged<AllocatorHandle, TotalStatistics*, void>)(
                _slots[14] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[14] = nativeContext.LoadFunction("vmaCalculateStatistics", "vma")
            )
        )(allocator, pStats);

    [NativeName("vmaCalculateStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CalculateStatistics(AllocatorHandle allocator, TotalStatistics* pStats) =>
        DllImport.CalculateStatistics(allocator, pStats);

    [NativeName("vmaCalculateStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.CalculateStatistics(AllocatorHandle allocator, Ref<TotalStatistics> pStats)
    {
        fixed (TotalStatistics* __dsl_pStats = pStats)
        {
            ((IVma)this).CalculateStatistics(allocator, __dsl_pStats);
        }
    }

    [NativeName("vmaCalculateStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CalculateStatistics(
        AllocatorHandle allocator,
        Ref<TotalStatistics> pStats
    ) => DllImport.CalculateStatistics(allocator, pStats);

    [NativeName("vmaCalculateVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.CalculateVirtualBlockStatistics(
        VirtualBlockHandle virtualBlock,
        DetailedStatistics* pStats
    ) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, DetailedStatistics*, void>)(
                _slots[15] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[15] = nativeContext.LoadFunction(
                        "vmaCalculateVirtualBlockStatistics",
                        "vma"
                    )
            )
        )(virtualBlock, pStats);

    [NativeName("vmaCalculateVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CalculateVirtualBlockStatistics(
        VirtualBlockHandle virtualBlock,
        DetailedStatistics* pStats
    ) => DllImport.CalculateVirtualBlockStatistics(virtualBlock, pStats);

    [NativeName("vmaCalculateVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.CalculateVirtualBlockStatistics(
        VirtualBlockHandle virtualBlock,
        Ref<DetailedStatistics> pStats
    )
    {
        fixed (DetailedStatistics* __dsl_pStats = pStats)
        {
            ((IVma)this).CalculateVirtualBlockStatistics(virtualBlock, __dsl_pStats);
        }
    }

    [NativeName("vmaCalculateVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaCalculateVirtualBlockStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void CalculateVirtualBlockStatistics(
        VirtualBlockHandle virtualBlock,
        Ref<DetailedStatistics> pStats
    ) => DllImport.CalculateVirtualBlockStatistics(virtualBlock, pStats);

    [NativeName("vmaCheckCorruption")]
    [NativeFunction("vma", EntryPoint = "vmaCheckCorruption")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CheckCorruption(AllocatorHandle allocator, uint memoryTypeBits) =>
        (
            (delegate* unmanaged<AllocatorHandle, uint, Silk.NET.Vulkan.Result>)(
                _slots[16] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[16] = nativeContext.LoadFunction("vmaCheckCorruption", "vma")
            )
        )(allocator, memoryTypeBits);

    [NativeName("vmaCheckCorruption")]
    [NativeFunction("vma", EntryPoint = "vmaCheckCorruption")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CheckCorruption(
        AllocatorHandle allocator,
        uint memoryTypeBits
    ) => DllImport.CheckCorruption(allocator, memoryTypeBits);

    [NativeName("vmaCheckPoolCorruption")]
    [NativeFunction("vma", EntryPoint = "vmaCheckPoolCorruption")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CheckPoolCorruption(AllocatorHandle allocator, PoolHandle pool) =>
        (
            (delegate* unmanaged<AllocatorHandle, PoolHandle, Silk.NET.Vulkan.Result>)(
                _slots[17] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[17] = nativeContext.LoadFunction("vmaCheckPoolCorruption", "vma")
            )
        )(allocator, pool);

    [NativeName("vmaCheckPoolCorruption")]
    [NativeFunction("vma", EntryPoint = "vmaCheckPoolCorruption")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CheckPoolCorruption(
        AllocatorHandle allocator,
        PoolHandle pool
    ) => DllImport.CheckPoolCorruption(allocator, pool);

    [NativeName("vmaClearVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaClearVirtualBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.ClearVirtualBlock(VirtualBlockHandle virtualBlock) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, void>)(
                _slots[18] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[18] = nativeContext.LoadFunction("vmaClearVirtualBlock", "vma")
            )
        )(virtualBlock);

    [NativeName("vmaClearVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaClearVirtualBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void ClearVirtualBlock(VirtualBlockHandle virtualBlock) =>
        DllImport.ClearVirtualBlock(virtualBlock);

    [NativeName("vmaCopyAllocationToMemory")]
    [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CopyAllocationToMemory(
        AllocatorHandle allocator,
        AllocationHandle srcAllocation,
        ulong srcAllocationLocalOffset,
        void* pDstHostPointer,
        ulong size
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                ulong,
                void*,
                ulong,
                Silk.NET.Vulkan.Result>)(
                _slots[19] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[19] = nativeContext.LoadFunction("vmaCopyAllocationToMemory", "vma")
            )
        )(allocator, srcAllocation, srcAllocationLocalOffset, pDstHostPointer, size);

    [NativeName("vmaCopyAllocationToMemory")]
    [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CopyAllocationToMemory(
        AllocatorHandle allocator,
        AllocationHandle srcAllocation,
        ulong srcAllocationLocalOffset,
        void* pDstHostPointer,
        ulong size
    ) =>
        DllImport.CopyAllocationToMemory(
            allocator,
            srcAllocation,
            srcAllocationLocalOffset,
            pDstHostPointer,
            size
        );

    [NativeName("vmaCopyAllocationToMemory")]
    [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CopyAllocationToMemory(
        AllocatorHandle allocator,
        AllocationHandle srcAllocation,
        ulong srcAllocationLocalOffset,
        Ref pDstHostPointer,
        ulong size
    )
    {
        fixed (void* __dsl_pDstHostPointer = pDstHostPointer)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CopyAllocationToMemory(
                    allocator,
                    srcAllocation,
                    srcAllocationLocalOffset,
                    __dsl_pDstHostPointer,
                    size
                );
        }
    }

    [NativeName("vmaCopyAllocationToMemory")]
    [NativeFunction("vma", EntryPoint = "vmaCopyAllocationToMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CopyAllocationToMemory(
        AllocatorHandle allocator,
        AllocationHandle srcAllocation,
        ulong srcAllocationLocalOffset,
        Ref pDstHostPointer,
        ulong size
    ) =>
        DllImport.CopyAllocationToMemory(
            allocator,
            srcAllocation,
            srcAllocationLocalOffset,
            pDstHostPointer,
            size
        );

    [NativeName("vmaCopyMemoryToAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CopyMemoryToAllocation(
        AllocatorHandle allocator,
        void* pSrcHostPointer,
        AllocationHandle dstAllocation,
        ulong dstAllocationLocalOffset,
        ulong size
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                void*,
                AllocationHandle,
                ulong,
                ulong,
                Silk.NET.Vulkan.Result>)(
                _slots[20] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[20] = nativeContext.LoadFunction("vmaCopyMemoryToAllocation", "vma")
            )
        )(allocator, pSrcHostPointer, dstAllocation, dstAllocationLocalOffset, size);

    [NativeName("vmaCopyMemoryToAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CopyMemoryToAllocation(
        AllocatorHandle allocator,
        void* pSrcHostPointer,
        AllocationHandle dstAllocation,
        ulong dstAllocationLocalOffset,
        ulong size
    ) =>
        DllImport.CopyMemoryToAllocation(
            allocator,
            pSrcHostPointer,
            dstAllocation,
            dstAllocationLocalOffset,
            size
        );

    [NativeName("vmaCopyMemoryToAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CopyMemoryToAllocation(
        AllocatorHandle allocator,
        Ref pSrcHostPointer,
        AllocationHandle dstAllocation,
        ulong dstAllocationLocalOffset,
        ulong size
    )
    {
        fixed (void* __dsl_pSrcHostPointer = pSrcHostPointer)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CopyMemoryToAllocation(
                    allocator,
                    __dsl_pSrcHostPointer,
                    dstAllocation,
                    dstAllocationLocalOffset,
                    size
                );
        }
    }

    [NativeName("vmaCopyMemoryToAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaCopyMemoryToAllocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CopyMemoryToAllocation(
        AllocatorHandle allocator,
        Ref pSrcHostPointer,
        AllocationHandle dstAllocation,
        ulong dstAllocationLocalOffset,
        ulong size
    ) =>
        DllImport.CopyMemoryToAllocation(
            allocator,
            pSrcHostPointer,
            dstAllocation,
            dstAllocationLocalOffset,
            size
        );

    [NativeName("vmaCreateAliasingBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAliasingBuffer(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                Silk.NET.Vulkan.BufferCreateInfo*,
                Silk.NET.Vulkan.BufferHandle*,
                Silk.NET.Vulkan.Result>)(
                _slots[21] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[21] = nativeContext.LoadFunction("vmaCreateAliasingBuffer", "vma")
            )
        )(allocator, allocation, pBufferCreateInfo, pBuffer);

    [NativeName("vmaCreateAliasingBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAliasingBuffer(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer
    ) => DllImport.CreateAliasingBuffer(allocator, allocation, pBufferCreateInfo, pBuffer);

    [NativeName("vmaCreateAliasingBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAliasingBuffer(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
    )
    {
        fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
        fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateAliasingBuffer(
                    allocator,
                    allocation,
                    __dsl_pBufferCreateInfo,
                    __dsl_pBuffer
                );
        }
    }

    [NativeName("vmaCreateAliasingBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAliasingBuffer(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
    ) => DllImport.CreateAliasingBuffer(allocator, allocation, pBufferCreateInfo, pBuffer);

    [NativeName("vmaCreateAliasingBuffer2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAliasingBuffer2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                ulong,
                Silk.NET.Vulkan.BufferCreateInfo*,
                Silk.NET.Vulkan.BufferHandle*,
                Silk.NET.Vulkan.Result>)(
                _slots[22] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[22] = nativeContext.LoadFunction("vmaCreateAliasingBuffer2", "vma")
            )
        )(allocator, allocation, allocationLocalOffset, pBufferCreateInfo, pBuffer);

    [NativeName("vmaCreateAliasingBuffer2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAliasingBuffer2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer
    ) =>
        DllImport.CreateAliasingBuffer2(
            allocator,
            allocation,
            allocationLocalOffset,
            pBufferCreateInfo,
            pBuffer
        );

    [NativeName("vmaCreateAliasingBuffer2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAliasingBuffer2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
    )
    {
        fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
        fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateAliasingBuffer2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    __dsl_pBufferCreateInfo,
                    __dsl_pBuffer
                );
        }
    }

    [NativeName("vmaCreateAliasingBuffer2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingBuffer2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAliasingBuffer2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer
    ) =>
        DllImport.CreateAliasingBuffer2(
            allocator,
            allocation,
            allocationLocalOffset,
            pBufferCreateInfo,
            pBuffer
        );

    [NativeName("vmaCreateAliasingImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAliasingImage(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                Silk.NET.Vulkan.ImageCreateInfo*,
                Silk.NET.Vulkan.ImageHandle*,
                Silk.NET.Vulkan.Result>)(
                _slots[23] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[23] = nativeContext.LoadFunction("vmaCreateAliasingImage", "vma")
            )
        )(allocator, allocation, pImageCreateInfo, pImage);

    [NativeName("vmaCreateAliasingImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAliasingImage(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage
    ) => DllImport.CreateAliasingImage(allocator, allocation, pImageCreateInfo, pImage);

    [NativeName("vmaCreateAliasingImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAliasingImage(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage
    )
    {
        fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
        fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateAliasingImage(
                    allocator,
                    allocation,
                    __dsl_pImageCreateInfo,
                    __dsl_pImage
                );
        }
    }

    [NativeName("vmaCreateAliasingImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAliasingImage(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage
    ) => DllImport.CreateAliasingImage(allocator, allocation, pImageCreateInfo, pImage);

    [NativeName("vmaCreateAliasingImage2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAliasingImage2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                ulong,
                Silk.NET.Vulkan.ImageCreateInfo*,
                Silk.NET.Vulkan.ImageHandle*,
                Silk.NET.Vulkan.Result>)(
                _slots[24] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[24] = nativeContext.LoadFunction("vmaCreateAliasingImage2", "vma")
            )
        )(allocator, allocation, allocationLocalOffset, pImageCreateInfo, pImage);

    [NativeName("vmaCreateAliasingImage2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAliasingImage2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage
    ) =>
        DllImport.CreateAliasingImage2(
            allocator,
            allocation,
            allocationLocalOffset,
            pImageCreateInfo,
            pImage
        );

    [NativeName("vmaCreateAliasingImage2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAliasingImage2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage
    )
    {
        fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
        fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateAliasingImage2(
                    allocator,
                    allocation,
                    allocationLocalOffset,
                    __dsl_pImageCreateInfo,
                    __dsl_pImage
                );
        }
    }

    [NativeName("vmaCreateAliasingImage2")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAliasingImage2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAliasingImage2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong allocationLocalOffset,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage
    ) =>
        DllImport.CreateAliasingImage2(
            allocator,
            allocation,
            allocationLocalOffset,
            pImageCreateInfo,
            pImage
        );

    [NativeName("vmaCreateAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAllocator(
        AllocatorCreateInfo* pCreateInfo,
        AllocatorHandle* pAllocator
    ) =>
        (
            (delegate* unmanaged<AllocatorCreateInfo*, AllocatorHandle*, Silk.NET.Vulkan.Result>)(
                _slots[25] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[25] = nativeContext.LoadFunction("vmaCreateAllocator", "vma")
            )
        )(pCreateInfo, pAllocator);

    [NativeName("vmaCreateAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAllocator(
        AllocatorCreateInfo* pCreateInfo,
        AllocatorHandle* pAllocator
    ) => DllImport.CreateAllocator(pCreateInfo, pAllocator);

    [NativeName("vmaCreateAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateAllocator(
        Ref<AllocatorCreateInfo> pCreateInfo,
        Ref<AllocatorHandle> pAllocator
    )
    {
        fixed (AllocatorHandle* __dsl_pAllocator = pAllocator)
        fixed (AllocatorCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateAllocator(__dsl_pCreateInfo, __dsl_pAllocator);
        }
    }

    [NativeName("vmaCreateAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaCreateAllocator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateAllocator(
        Ref<AllocatorCreateInfo> pCreateInfo,
        Ref<AllocatorHandle> pAllocator
    ) => DllImport.CreateAllocator(pCreateInfo, pAllocator);

    [NativeName("vmaCreateBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.BufferCreateInfo*,
                AllocationCreateInfo*,
                Silk.NET.Vulkan.BufferHandle*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[26] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[26] = nativeContext.LoadFunction("vmaCreateBuffer", "vma")
            )
        )(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.CreateBuffer(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateBuffer(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
        fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
        fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateBuffer(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaCreateBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateBuffer(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.CreateBuffer(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateBufferWithAlignment")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateBufferWithAlignment(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        ulong minAlignment,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.BufferCreateInfo*,
                AllocationCreateInfo*,
                ulong,
                Silk.NET.Vulkan.BufferHandle*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[27] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[27] = nativeContext.LoadFunction("vmaCreateBufferWithAlignment", "vma")
            )
        )(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            minAlignment,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateBufferWithAlignment")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateBufferWithAlignment(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        ulong minAlignment,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.CreateBufferWithAlignment(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            minAlignment,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateBufferWithAlignment")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateBufferWithAlignment(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        ulong minAlignment,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
        fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
        fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateBufferWithAlignment(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    minAlignment,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaCreateBufferWithAlignment")]
    [NativeFunction("vma", EntryPoint = "vmaCreateBufferWithAlignment")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateBufferWithAlignment(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        ulong minAlignment,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.CreateBufferWithAlignment(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            minAlignment,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateDedicatedBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateDedicatedBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        void* pMemoryAllocateNext,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.BufferCreateInfo*,
                AllocationCreateInfo*,
                void*,
                Silk.NET.Vulkan.BufferHandle*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[28] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[28] = nativeContext.LoadFunction("vmaCreateDedicatedBuffer", "vma")
            )
        )(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            pMemoryAllocateNext,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateDedicatedBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateDedicatedBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        void* pMemoryAllocateNext,
        Silk.NET.Vulkan.BufferHandle* pBuffer,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.CreateDedicatedBuffer(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            pMemoryAllocateNext,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateDedicatedBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateDedicatedBuffer(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (Silk.NET.Vulkan.BufferHandle* __dsl_pBuffer = pBuffer)
        fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
        fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
        fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateDedicatedBuffer(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pBuffer,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaCreateDedicatedBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateDedicatedBuffer(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<Silk.NET.Vulkan.BufferHandle> pBuffer,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.CreateDedicatedBuffer(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            pMemoryAllocateNext,
            pBuffer,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateDedicatedImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateDedicatedImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        void* pMemoryAllocateNext,
        Silk.NET.Vulkan.ImageHandle* pImage,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.ImageCreateInfo*,
                AllocationCreateInfo*,
                void*,
                Silk.NET.Vulkan.ImageHandle*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[29] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[29] = nativeContext.LoadFunction("vmaCreateDedicatedImage", "vma")
            )
        )(
            allocator,
            pImageCreateInfo,
            pAllocationCreateInfo,
            pMemoryAllocateNext,
            pImage,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateDedicatedImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateDedicatedImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        void* pMemoryAllocateNext,
        Silk.NET.Vulkan.ImageHandle* pImage,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.CreateDedicatedImage(
            allocator,
            pImageCreateInfo,
            pAllocationCreateInfo,
            pMemoryAllocateNext,
            pImage,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateDedicatedImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateDedicatedImage(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
        fixed (void* __dsl_pMemoryAllocateNext = pMemoryAllocateNext)
        fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
        fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateDedicatedImage(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryAllocateNext,
                    __dsl_pImage,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaCreateDedicatedImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateDedicatedImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateDedicatedImage(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref pMemoryAllocateNext,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.CreateDedicatedImage(
            allocator,
            pImageCreateInfo,
            pAllocationCreateInfo,
            pMemoryAllocateNext,
            pImage,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.ImageCreateInfo*,
                AllocationCreateInfo*,
                Silk.NET.Vulkan.ImageHandle*,
                AllocationHandle*,
                AllocationInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[30] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[30] = nativeContext.LoadFunction("vmaCreateImage", "vma")
            )
        )(allocator, pImageCreateInfo, pAllocationCreateInfo, pImage, pAllocation, pAllocationInfo);

    [NativeName("vmaCreateImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        Silk.NET.Vulkan.ImageHandle* pImage,
        AllocationHandle* pAllocation,
        AllocationInfo* pAllocationInfo
    ) =>
        DllImport.CreateImage(
            allocator,
            pImageCreateInfo,
            pAllocationCreateInfo,
            pImage,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreateImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateImage(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        fixed (AllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (Silk.NET.Vulkan.ImageHandle* __dsl_pImage = pImage)
        fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
        fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateImage(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pImage,
                    __dsl_pAllocation,
                    __dsl_pAllocationInfo
                );
        }
    }

    [NativeName("vmaCreateImage")]
    [NativeFunction("vma", EntryPoint = "vmaCreateImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateImage(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<Silk.NET.Vulkan.ImageHandle> pImage,
        Ref<AllocationHandle> pAllocation,
        Ref<AllocationInfo> pAllocationInfo
    ) =>
        DllImport.CreateImage(
            allocator,
            pImageCreateInfo,
            pAllocationCreateInfo,
            pImage,
            pAllocation,
            pAllocationInfo
        );

    [NativeName("vmaCreatePool")]
    [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreatePool(
        AllocatorHandle allocator,
        PoolCreateInfo* pCreateInfo,
        PoolHandle* pPool
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                PoolCreateInfo*,
                PoolHandle*,
                Silk.NET.Vulkan.Result>)(
                _slots[31] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[31] = nativeContext.LoadFunction("vmaCreatePool", "vma")
            )
        )(allocator, pCreateInfo, pPool);

    [NativeName("vmaCreatePool")]
    [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreatePool(
        AllocatorHandle allocator,
        PoolCreateInfo* pCreateInfo,
        PoolHandle* pPool
    ) => DllImport.CreatePool(allocator, pCreateInfo, pPool);

    [NativeName("vmaCreatePool")]
    [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreatePool(
        AllocatorHandle allocator,
        Ref<PoolCreateInfo> pCreateInfo,
        Ref<PoolHandle> pPool
    )
    {
        fixed (PoolHandle* __dsl_pPool = pPool)
        fixed (PoolCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreatePool(allocator, __dsl_pCreateInfo, __dsl_pPool);
        }
    }

    [NativeName("vmaCreatePool")]
    [NativeFunction("vma", EntryPoint = "vmaCreatePool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreatePool(
        AllocatorHandle allocator,
        Ref<PoolCreateInfo> pCreateInfo,
        Ref<PoolHandle> pPool
    ) => DllImport.CreatePool(allocator, pCreateInfo, pPool);

    [NativeName("vmaCreateVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateVirtualBlock(
        VirtualBlockCreateInfo* pCreateInfo,
        VirtualBlockHandle* pVirtualBlock
    ) =>
        (
            (delegate* unmanaged<
                VirtualBlockCreateInfo*,
                VirtualBlockHandle*,
                Silk.NET.Vulkan.Result>)(
                _slots[32] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[32] = nativeContext.LoadFunction("vmaCreateVirtualBlock", "vma")
            )
        )(pCreateInfo, pVirtualBlock);

    [NativeName("vmaCreateVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateVirtualBlock(
        VirtualBlockCreateInfo* pCreateInfo,
        VirtualBlockHandle* pVirtualBlock
    ) => DllImport.CreateVirtualBlock(pCreateInfo, pVirtualBlock);

    [NativeName("vmaCreateVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.CreateVirtualBlock(
        Ref<VirtualBlockCreateInfo> pCreateInfo,
        Ref<VirtualBlockHandle> pVirtualBlock
    )
    {
        fixed (VirtualBlockHandle* __dsl_pVirtualBlock = pVirtualBlock)
        fixed (VirtualBlockCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).CreateVirtualBlock(__dsl_pCreateInfo, __dsl_pVirtualBlock);
        }
    }

    [NativeName("vmaCreateVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaCreateVirtualBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result CreateVirtualBlock(
        Ref<VirtualBlockCreateInfo> pCreateInfo,
        Ref<VirtualBlockHandle> pVirtualBlock
    ) => DllImport.CreateVirtualBlock(pCreateInfo, pVirtualBlock);

    [NativeName("vmaDestroyAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyAllocator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.DestroyAllocator(AllocatorHandle allocator) =>
        (
            (delegate* unmanaged<AllocatorHandle, void>)(
                _slots[33] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[33] = nativeContext.LoadFunction("vmaDestroyAllocator", "vma")
            )
        )(allocator);

    [NativeName("vmaDestroyAllocator")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyAllocator")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DestroyAllocator(AllocatorHandle allocator) =>
        DllImport.DestroyAllocator(allocator);

    [NativeName("vmaDestroyBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.DestroyBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        AllocationHandle allocation
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.BufferHandle,
                AllocationHandle,
                void>)(
                _slots[34] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[34] = nativeContext.LoadFunction("vmaDestroyBuffer", "vma")
            )
        )(allocator, buffer, allocation);

    [NativeName("vmaDestroyBuffer")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyBuffer")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DestroyBuffer(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferHandle buffer,
        AllocationHandle allocation
    ) => DllImport.DestroyBuffer(allocator, buffer, allocation);

    [NativeName("vmaDestroyImage")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.DestroyImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        AllocationHandle allocation
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.ImageHandle,
                AllocationHandle,
                void>)(
                _slots[35] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[35] = nativeContext.LoadFunction("vmaDestroyImage", "vma")
            )
        )(allocator, image, allocation);

    [NativeName("vmaDestroyImage")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyImage")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DestroyImage(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageHandle image,
        AllocationHandle allocation
    ) => DllImport.DestroyImage(allocator, image, allocation);

    [NativeName("vmaDestroyPool")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyPool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.DestroyPool(AllocatorHandle allocator, PoolHandle pool) =>
        (
            (delegate* unmanaged<AllocatorHandle, PoolHandle, void>)(
                _slots[36] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[36] = nativeContext.LoadFunction("vmaDestroyPool", "vma")
            )
        )(allocator, pool);

    [NativeName("vmaDestroyPool")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyPool")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DestroyPool(AllocatorHandle allocator, PoolHandle pool) =>
        DllImport.DestroyPool(allocator, pool);

    [NativeName("vmaDestroyVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyVirtualBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.DestroyVirtualBlock(VirtualBlockHandle virtualBlock) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, void>)(
                _slots[37] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[37] = nativeContext.LoadFunction("vmaDestroyVirtualBlock", "vma")
            )
        )(virtualBlock);

    [NativeName("vmaDestroyVirtualBlock")]
    [NativeFunction("vma", EntryPoint = "vmaDestroyVirtualBlock")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void DestroyVirtualBlock(VirtualBlockHandle virtualBlock) =>
        DllImport.DestroyVirtualBlock(virtualBlock);

    [NativeName("vmaEndDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.EndDefragmentation(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationStats* pStats
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                DefragmentationContextHandle,
                DefragmentationStats*,
                void>)(
                _slots[38] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[38] = nativeContext.LoadFunction("vmaEndDefragmentation", "vma")
            )
        )(allocator, context, pStats);

    [NativeName("vmaEndDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void EndDefragmentation(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationStats* pStats
    ) => DllImport.EndDefragmentation(allocator, context, pStats);

    [NativeName("vmaEndDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.EndDefragmentation(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationStats> pStats
    )
    {
        fixed (DefragmentationStats* __dsl_pStats = pStats)
        {
            ((IVma)this).EndDefragmentation(allocator, context, __dsl_pStats);
        }
    }

    [NativeName("vmaEndDefragmentation")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void EndDefragmentation(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationStats> pStats
    ) => DllImport.EndDefragmentation(allocator, context, pStats);

    [NativeName("vmaEndDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.EndDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationPassMoveInfo* pPassInfo
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                DefragmentationContextHandle,
                DefragmentationPassMoveInfo*,
                Silk.NET.Vulkan.Result>)(
                _slots[39] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[39] = nativeContext.LoadFunction("vmaEndDefragmentationPass", "vma")
            )
        )(allocator, context, pPassInfo);

    [NativeName("vmaEndDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result EndDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        DefragmentationPassMoveInfo* pPassInfo
    ) => DllImport.EndDefragmentationPass(allocator, context, pPassInfo);

    [NativeName("vmaEndDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.EndDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationPassMoveInfo> pPassInfo
    )
    {
        fixed (DefragmentationPassMoveInfo* __dsl_pPassInfo = pPassInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).EndDefragmentationPass(allocator, context, __dsl_pPassInfo);
        }
    }

    [NativeName("vmaEndDefragmentationPass")]
    [NativeFunction("vma", EntryPoint = "vmaEndDefragmentationPass")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result EndDefragmentationPass(
        AllocatorHandle allocator,
        DefragmentationContextHandle context,
        Ref<DefragmentationPassMoveInfo> pPassInfo
    ) => DllImport.EndDefragmentationPass(allocator, context, pPassInfo);

    [NativeName("vmaFindMemoryTypeIndex")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FindMemoryTypeIndex(
        AllocatorHandle allocator,
        uint memoryTypeBits,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                uint,
                AllocationCreateInfo*,
                uint*,
                Silk.NET.Vulkan.Result>)(
                _slots[40] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[40] = nativeContext.LoadFunction("vmaFindMemoryTypeIndex", "vma")
            )
        )(allocator, memoryTypeBits, pAllocationCreateInfo, pMemoryTypeIndex);

    [NativeName("vmaFindMemoryTypeIndex")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FindMemoryTypeIndex(
        AllocatorHandle allocator,
        uint memoryTypeBits,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    ) =>
        DllImport.FindMemoryTypeIndex(
            allocator,
            memoryTypeBits,
            pAllocationCreateInfo,
            pMemoryTypeIndex
        );

    [NativeName("vmaFindMemoryTypeIndex")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FindMemoryTypeIndex(
        AllocatorHandle allocator,
        uint memoryTypeBits,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    )
    {
        fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
        fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).FindMemoryTypeIndex(
                    allocator,
                    memoryTypeBits,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
        }
    }

    [NativeName("vmaFindMemoryTypeIndex")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndex")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FindMemoryTypeIndex(
        AllocatorHandle allocator,
        uint memoryTypeBits,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    ) =>
        DllImport.FindMemoryTypeIndex(
            allocator,
            memoryTypeBits,
            pAllocationCreateInfo,
            pMemoryTypeIndex
        );

    [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FindMemoryTypeIndexForBufferInfo(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.BufferCreateInfo*,
                AllocationCreateInfo*,
                uint*,
                Silk.NET.Vulkan.Result>)(
                _slots[41] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[41] = nativeContext.LoadFunction(
                        "vmaFindMemoryTypeIndexForBufferInfo",
                        "vma"
                    )
            )
        )(allocator, pBufferCreateInfo, pAllocationCreateInfo, pMemoryTypeIndex);

    [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.BufferCreateInfo* pBufferCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    ) =>
        DllImport.FindMemoryTypeIndexForBufferInfo(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            pMemoryTypeIndex
        );

    [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FindMemoryTypeIndexForBufferInfo(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    )
    {
        fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
        fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
        fixed (Silk.NET.Vulkan.BufferCreateInfo* __dsl_pBufferCreateInfo = pBufferCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).FindMemoryTypeIndexForBufferInfo(
                    allocator,
                    __dsl_pBufferCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
        }
    }

    [NativeName("vmaFindMemoryTypeIndexForBufferInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForBufferInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForBufferInfo(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.BufferCreateInfo> pBufferCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    ) =>
        DllImport.FindMemoryTypeIndexForBufferInfo(
            allocator,
            pBufferCreateInfo,
            pAllocationCreateInfo,
            pMemoryTypeIndex
        );

    [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FindMemoryTypeIndexForImageInfo(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.ImageCreateInfo*,
                AllocationCreateInfo*,
                uint*,
                Silk.NET.Vulkan.Result>)(
                _slots[42] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[42] = nativeContext.LoadFunction(
                        "vmaFindMemoryTypeIndexForImageInfo",
                        "vma"
                    )
            )
        )(allocator, pImageCreateInfo, pAllocationCreateInfo, pMemoryTypeIndex);

    [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.ImageCreateInfo* pImageCreateInfo,
        AllocationCreateInfo* pAllocationCreateInfo,
        uint* pMemoryTypeIndex
    ) =>
        DllImport.FindMemoryTypeIndexForImageInfo(
            allocator,
            pImageCreateInfo,
            pAllocationCreateInfo,
            pMemoryTypeIndex
        );

    [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FindMemoryTypeIndexForImageInfo(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    )
    {
        fixed (uint* __dsl_pMemoryTypeIndex = pMemoryTypeIndex)
        fixed (AllocationCreateInfo* __dsl_pAllocationCreateInfo = pAllocationCreateInfo)
        fixed (Silk.NET.Vulkan.ImageCreateInfo* __dsl_pImageCreateInfo = pImageCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).FindMemoryTypeIndexForImageInfo(
                    allocator,
                    __dsl_pImageCreateInfo,
                    __dsl_pAllocationCreateInfo,
                    __dsl_pMemoryTypeIndex
                );
        }
    }

    [NativeName("vmaFindMemoryTypeIndexForImageInfo")]
    [NativeFunction("vma", EntryPoint = "vmaFindMemoryTypeIndexForImageInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FindMemoryTypeIndexForImageInfo(
        AllocatorHandle allocator,
        Ref<Silk.NET.Vulkan.ImageCreateInfo> pImageCreateInfo,
        Ref<AllocationCreateInfo> pAllocationCreateInfo,
        Ref<uint> pMemoryTypeIndex
    ) =>
        DllImport.FindMemoryTypeIndexForImageInfo(
            allocator,
            pImageCreateInfo,
            pAllocationCreateInfo,
            pMemoryTypeIndex
        );

    [NativeName("vmaFlushAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FlushAllocation(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong offset,
        ulong size
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                ulong,
                ulong,
                Silk.NET.Vulkan.Result>)(
                _slots[43] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[43] = nativeContext.LoadFunction("vmaFlushAllocation", "vma")
            )
        )(allocator, allocation, offset, size);

    [NativeName("vmaFlushAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FlushAllocation(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong offset,
        ulong size
    ) => DllImport.FlushAllocation(allocator, allocation, offset, size);

    [NativeName("vmaFlushAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FlushAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        AllocationHandle* allocations,
        ulong* offsets,
        ulong* sizes
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                uint,
                AllocationHandle*,
                ulong*,
                ulong*,
                Silk.NET.Vulkan.Result>)(
                _slots[44] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[44] = nativeContext.LoadFunction("vmaFlushAllocations", "vma")
            )
        )(allocator, allocationCount, allocations, offsets, sizes);

    [NativeName("vmaFlushAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FlushAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        AllocationHandle* allocations,
        ulong* offsets,
        ulong* sizes
    ) => DllImport.FlushAllocations(allocator, allocationCount, allocations, offsets, sizes);

    [NativeName("vmaFlushAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.FlushAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        Ref<AllocationHandle> allocations,
        Ref<ulong> offsets,
        Ref<ulong> sizes
    )
    {
        fixed (ulong* __dsl_sizes = sizes)
        fixed (ulong* __dsl_offsets = offsets)
        fixed (AllocationHandle* __dsl_allocations = allocations)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).FlushAllocations(
                    allocator,
                    allocationCount,
                    __dsl_allocations,
                    __dsl_offsets,
                    __dsl_sizes
                );
        }
    }

    [NativeName("vmaFlushAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaFlushAllocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result FlushAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        Ref<AllocationHandle> allocations,
        Ref<ulong> offsets,
        Ref<ulong> sizes
    ) => DllImport.FlushAllocations(allocator, allocationCount, allocations, offsets, sizes);

    [NativeName("vmaFreeMemory")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.FreeMemory(AllocatorHandle allocator, AllocationHandle allocation) =>
        (
            (delegate* unmanaged<AllocatorHandle, AllocationHandle, void>)(
                _slots[45] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[45] = nativeContext.LoadFunction("vmaFreeMemory", "vma")
            )
        )(allocator, allocation);

    [NativeName("vmaFreeMemory")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeMemory(AllocatorHandle allocator, AllocationHandle allocation) =>
        DllImport.FreeMemory(allocator, allocation);

    [NativeName("vmaFreeMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.FreeMemoryPages(
        AllocatorHandle allocator,
        nuint allocationCount,
        AllocationHandle* pAllocations
    ) =>
        (
            (delegate* unmanaged<AllocatorHandle, nuint, AllocationHandle*, void>)(
                _slots[46] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[46] = nativeContext.LoadFunction("vmaFreeMemoryPages", "vma")
            )
        )(allocator, allocationCount, pAllocations);

    [NativeName("vmaFreeMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeMemoryPages(
        AllocatorHandle allocator,
        nuint allocationCount,
        AllocationHandle* pAllocations
    ) => DllImport.FreeMemoryPages(allocator, allocationCount, pAllocations);

    [NativeName("vmaFreeMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.FreeMemoryPages(
        AllocatorHandle allocator,
        nuint allocationCount,
        Ref<AllocationHandle> pAllocations
    )
    {
        fixed (AllocationHandle* __dsl_pAllocations = pAllocations)
        {
            ((IVma)this).FreeMemoryPages(allocator, allocationCount, __dsl_pAllocations);
        }
    }

    [NativeName("vmaFreeMemoryPages")]
    [NativeFunction("vma", EntryPoint = "vmaFreeMemoryPages")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeMemoryPages(
        AllocatorHandle allocator,
        nuint allocationCount,
        Ref<AllocationHandle> pAllocations
    ) => DllImport.FreeMemoryPages(allocator, allocationCount, pAllocations);

    [NativeName("vmaFreeStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.FreeStatsString(AllocatorHandle allocator, sbyte* pStatsString) =>
        (
            (delegate* unmanaged<AllocatorHandle, sbyte*, void>)(
                _slots[47] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[47] = nativeContext.LoadFunction("vmaFreeStatsString", "vma")
            )
        )(allocator, pStatsString);

    [NativeName("vmaFreeStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeStatsString(AllocatorHandle allocator, sbyte* pStatsString) =>
        DllImport.FreeStatsString(allocator, pStatsString);

    [NativeName("vmaFreeStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.FreeStatsString(AllocatorHandle allocator, Ref<sbyte> pStatsString)
    {
        fixed (sbyte* __dsl_pStatsString = pStatsString)
        {
            ((IVma)this).FreeStatsString(allocator, __dsl_pStatsString);
        }
    }

    [NativeName("vmaFreeStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeStatsString(AllocatorHandle allocator, Ref<sbyte> pStatsString) =>
        DllImport.FreeStatsString(allocator, pStatsString);

    [NativeName("vmaFreeVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.FreeVirtualBlockStatsString(VirtualBlockHandle virtualBlock, sbyte* pStatsString) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, sbyte*, void>)(
                _slots[48] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[48] = nativeContext.LoadFunction(
                        "vmaFreeVirtualBlockStatsString",
                        "vma"
                    )
            )
        )(virtualBlock, pStatsString);

    [NativeName("vmaFreeVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeVirtualBlockStatsString(
        VirtualBlockHandle virtualBlock,
        sbyte* pStatsString
    ) => DllImport.FreeVirtualBlockStatsString(virtualBlock, pStatsString);

    [NativeName("vmaFreeVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.FreeVirtualBlockStatsString(VirtualBlockHandle virtualBlock, Ref<sbyte> pStatsString)
    {
        fixed (sbyte* __dsl_pStatsString = pStatsString)
        {
            ((IVma)this).FreeVirtualBlockStatsString(virtualBlock, __dsl_pStatsString);
        }
    }

    [NativeName("vmaFreeVirtualBlockStatsString")]
    [NativeFunction("vma", EntryPoint = "vmaFreeVirtualBlockStatsString")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void FreeVirtualBlockStatsString(
        VirtualBlockHandle virtualBlock,
        Ref<sbyte> pStatsString
    ) => DllImport.FreeVirtualBlockStatsString(virtualBlock, pStatsString);

    [NativeName("vmaGetAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetAllocationInfo(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        AllocationInfo* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<AllocatorHandle, AllocationHandle, AllocationInfo*, void>)(
                _slots[49] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[49] = nativeContext.LoadFunction("vmaGetAllocationInfo", "vma")
            )
        )(allocator, allocation, pAllocationInfo);

    [NativeName("vmaGetAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetAllocationInfo(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        AllocationInfo* pAllocationInfo
    ) => DllImport.GetAllocationInfo(allocator, allocation, pAllocationInfo);

    [NativeName("vmaGetAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetAllocationInfo(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<AllocationInfo> pAllocationInfo
    )
    {
        fixed (AllocationInfo* __dsl_pAllocationInfo = pAllocationInfo)
        {
            ((IVma)this).GetAllocationInfo(allocator, allocation, __dsl_pAllocationInfo);
        }
    }

    [NativeName("vmaGetAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetAllocationInfo(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<AllocationInfo> pAllocationInfo
    ) => DllImport.GetAllocationInfo(allocator, allocation, pAllocationInfo);

    [NativeName("vmaGetAllocationInfo2")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetAllocationInfo2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        AllocationInfo2* pAllocationInfo
    ) =>
        (
            (delegate* unmanaged<AllocatorHandle, AllocationHandle, AllocationInfo2*, void>)(
                _slots[50] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[50] = nativeContext.LoadFunction("vmaGetAllocationInfo2", "vma")
            )
        )(allocator, allocation, pAllocationInfo);

    [NativeName("vmaGetAllocationInfo2")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetAllocationInfo2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        AllocationInfo2* pAllocationInfo
    ) => DllImport.GetAllocationInfo2(allocator, allocation, pAllocationInfo);

    [NativeName("vmaGetAllocationInfo2")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetAllocationInfo2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<AllocationInfo2> pAllocationInfo
    )
    {
        fixed (AllocationInfo2* __dsl_pAllocationInfo = pAllocationInfo)
        {
            ((IVma)this).GetAllocationInfo2(allocator, allocation, __dsl_pAllocationInfo);
        }
    }

    [NativeName("vmaGetAllocationInfo2")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationInfo2")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetAllocationInfo2(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<AllocationInfo2> pAllocationInfo
    ) => DllImport.GetAllocationInfo2(allocator, allocation, pAllocationInfo);

    [NativeName("vmaGetAllocationMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetAllocationMemoryProperties(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                Silk.NET.Vulkan.MemoryPropertyFlags*,
                void>)(
                _slots[51] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[51] = nativeContext.LoadFunction(
                        "vmaGetAllocationMemoryProperties",
                        "vma"
                    )
            )
        )(allocator, allocation, pFlags);

    [NativeName("vmaGetAllocationMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetAllocationMemoryProperties(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
    ) => DllImport.GetAllocationMemoryProperties(allocator, allocation, pFlags);

    [NativeName("vmaGetAllocationMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetAllocationMemoryProperties(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
    )
    {
        fixed (Silk.NET.Vulkan.MemoryPropertyFlags* __dsl_pFlags = pFlags)
        {
            ((IVma)this).GetAllocationMemoryProperties(allocator, allocation, __dsl_pFlags);
        }
    }

    [NativeName("vmaGetAllocationMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocationMemoryProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetAllocationMemoryProperties(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
    ) => DllImport.GetAllocationMemoryProperties(allocator, allocation, pFlags);

    [NativeName("vmaGetAllocatorInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetAllocatorInfo(AllocatorHandle allocator, AllocatorInfo* pAllocatorInfo) =>
        (
            (delegate* unmanaged<AllocatorHandle, AllocatorInfo*, void>)(
                _slots[52] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[52] = nativeContext.LoadFunction("vmaGetAllocatorInfo", "vma")
            )
        )(allocator, pAllocatorInfo);

    [NativeName("vmaGetAllocatorInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetAllocatorInfo(AllocatorHandle allocator, AllocatorInfo* pAllocatorInfo) =>
        DllImport.GetAllocatorInfo(allocator, pAllocatorInfo);

    [NativeName("vmaGetAllocatorInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetAllocatorInfo(AllocatorHandle allocator, Ref<AllocatorInfo> pAllocatorInfo)
    {
        fixed (AllocatorInfo* __dsl_pAllocatorInfo = pAllocatorInfo)
        {
            ((IVma)this).GetAllocatorInfo(allocator, __dsl_pAllocatorInfo);
        }
    }

    [NativeName("vmaGetAllocatorInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetAllocatorInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetAllocatorInfo(
        AllocatorHandle allocator,
        Ref<AllocatorInfo> pAllocatorInfo
    ) => DllImport.GetAllocatorInfo(allocator, pAllocatorInfo);

    [NativeName("vmaGetHeapBudgets")]
    [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetHeapBudgets(AllocatorHandle allocator, Budget* pBudgets) =>
        (
            (delegate* unmanaged<AllocatorHandle, Budget*, void>)(
                _slots[53] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[53] = nativeContext.LoadFunction("vmaGetHeapBudgets", "vma")
            )
        )(allocator, pBudgets);

    [NativeName("vmaGetHeapBudgets")]
    [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetHeapBudgets(AllocatorHandle allocator, Budget* pBudgets) =>
        DllImport.GetHeapBudgets(allocator, pBudgets);

    [NativeName("vmaGetHeapBudgets")]
    [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetHeapBudgets(AllocatorHandle allocator, Ref<Budget> pBudgets)
    {
        fixed (Budget* __dsl_pBudgets = pBudgets)
        {
            ((IVma)this).GetHeapBudgets(allocator, __dsl_pBudgets);
        }
    }

    [NativeName("vmaGetHeapBudgets")]
    [NativeFunction("vma", EntryPoint = "vmaGetHeapBudgets")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetHeapBudgets(AllocatorHandle allocator, Ref<Budget> pBudgets) =>
        DllImport.GetHeapBudgets(allocator, pBudgets);

    [NativeName("vmaGetMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetMemoryProperties(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** ppPhysicalDeviceMemoryProperties
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.PhysicalDeviceMemoryProperties**,
                void>)(
                _slots[54] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[54] = nativeContext.LoadFunction("vmaGetMemoryProperties", "vma")
            )
        )(allocator, ppPhysicalDeviceMemoryProperties);

    [NativeName("vmaGetMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetMemoryProperties(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** ppPhysicalDeviceMemoryProperties
    ) => DllImport.GetMemoryProperties(allocator, ppPhysicalDeviceMemoryProperties);

    [NativeName("vmaGetMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetMemoryProperties(
        AllocatorHandle allocator,
        Ref2D<Silk.NET.Vulkan.PhysicalDeviceMemoryProperties> ppPhysicalDeviceMemoryProperties
    )
    {
        fixed (
            Silk.NET.Vulkan.PhysicalDeviceMemoryProperties** __dsl_ppPhysicalDeviceMemoryProperties =
                ppPhysicalDeviceMemoryProperties
        )
        {
            ((IVma)this).GetMemoryProperties(allocator, __dsl_ppPhysicalDeviceMemoryProperties);
        }
    }

    [NativeName("vmaGetMemoryProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetMemoryProperties(
        AllocatorHandle allocator,
        Ref2D<Silk.NET.Vulkan.PhysicalDeviceMemoryProperties> ppPhysicalDeviceMemoryProperties
    ) => DllImport.GetMemoryProperties(allocator, ppPhysicalDeviceMemoryProperties);

    [NativeName("vmaGetMemoryTypeProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetMemoryTypeProperties(
        AllocatorHandle allocator,
        uint memoryTypeIndex,
        Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                uint,
                Silk.NET.Vulkan.MemoryPropertyFlags*,
                void>)(
                _slots[55] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[55] = nativeContext.LoadFunction("vmaGetMemoryTypeProperties", "vma")
            )
        )(allocator, memoryTypeIndex, pFlags);

    [NativeName("vmaGetMemoryTypeProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetMemoryTypeProperties(
        AllocatorHandle allocator,
        uint memoryTypeIndex,
        Silk.NET.Vulkan.MemoryPropertyFlags* pFlags
    ) => DllImport.GetMemoryTypeProperties(allocator, memoryTypeIndex, pFlags);

    [NativeName("vmaGetMemoryTypeProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetMemoryTypeProperties(
        AllocatorHandle allocator,
        uint memoryTypeIndex,
        Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
    )
    {
        fixed (Silk.NET.Vulkan.MemoryPropertyFlags* __dsl_pFlags = pFlags)
        {
            ((IVma)this).GetMemoryTypeProperties(allocator, memoryTypeIndex, __dsl_pFlags);
        }
    }

    [NativeName("vmaGetMemoryTypeProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetMemoryTypeProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetMemoryTypeProperties(
        AllocatorHandle allocator,
        uint memoryTypeIndex,
        Ref<Silk.NET.Vulkan.MemoryPropertyFlags> pFlags
    ) => DllImport.GetMemoryTypeProperties(allocator, memoryTypeIndex, pFlags);

    [NativeName("vmaGetPhysicalDeviceProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetPhysicalDeviceProperties(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.PhysicalDeviceProperties** ppPhysicalDeviceProperties
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                Silk.NET.Vulkan.PhysicalDeviceProperties**,
                void>)(
                _slots[56] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[56] = nativeContext.LoadFunction(
                        "vmaGetPhysicalDeviceProperties",
                        "vma"
                    )
            )
        )(allocator, ppPhysicalDeviceProperties);

    [NativeName("vmaGetPhysicalDeviceProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetPhysicalDeviceProperties(
        AllocatorHandle allocator,
        Silk.NET.Vulkan.PhysicalDeviceProperties** ppPhysicalDeviceProperties
    ) => DllImport.GetPhysicalDeviceProperties(allocator, ppPhysicalDeviceProperties);

    [NativeName("vmaGetPhysicalDeviceProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetPhysicalDeviceProperties(
        AllocatorHandle allocator,
        Ref2D<Silk.NET.Vulkan.PhysicalDeviceProperties> ppPhysicalDeviceProperties
    )
    {
        fixed (
            Silk.NET.Vulkan.PhysicalDeviceProperties** __dsl_ppPhysicalDeviceProperties =
                ppPhysicalDeviceProperties
        )
        {
            ((IVma)this).GetPhysicalDeviceProperties(allocator, __dsl_ppPhysicalDeviceProperties);
        }
    }

    [NativeName("vmaGetPhysicalDeviceProperties")]
    [NativeFunction("vma", EntryPoint = "vmaGetPhysicalDeviceProperties")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetPhysicalDeviceProperties(
        AllocatorHandle allocator,
        Ref2D<Silk.NET.Vulkan.PhysicalDeviceProperties> ppPhysicalDeviceProperties
    ) => DllImport.GetPhysicalDeviceProperties(allocator, ppPhysicalDeviceProperties);

    [NativeName("vmaGetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte** ppName) =>
        (
            (delegate* unmanaged<AllocatorHandle, PoolHandle, sbyte**, void>)(
                _slots[57] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[57] = nativeContext.LoadFunction("vmaGetPoolName", "vma")
            )
        )(allocator, pool, ppName);

    [NativeName("vmaGetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte** ppName) =>
        DllImport.GetPoolName(allocator, pool, ppName);

    [NativeName("vmaGetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref2D<sbyte> ppName)
    {
        fixed (sbyte** __dsl_ppName = ppName)
        {
            ((IVma)this).GetPoolName(allocator, pool, __dsl_ppName);
        }
    }

    [NativeName("vmaGetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetPoolName(
        AllocatorHandle allocator,
        PoolHandle pool,
        Ref2D<sbyte> ppName
    ) => DllImport.GetPoolName(allocator, pool, ppName);

    [NativeName("vmaGetPoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetPoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        Statistics* pPoolStats
    ) =>
        (
            (delegate* unmanaged<AllocatorHandle, PoolHandle, Statistics*, void>)(
                _slots[58] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[58] = nativeContext.LoadFunction("vmaGetPoolStatistics", "vma")
            )
        )(allocator, pool, pPoolStats);

    [NativeName("vmaGetPoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetPoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        Statistics* pPoolStats
    ) => DllImport.GetPoolStatistics(allocator, pool, pPoolStats);

    [NativeName("vmaGetPoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetPoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        Ref<Statistics> pPoolStats
    )
    {
        fixed (Statistics* __dsl_pPoolStats = pPoolStats)
        {
            ((IVma)this).GetPoolStatistics(allocator, pool, __dsl_pPoolStats);
        }
    }

    [NativeName("vmaGetPoolStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetPoolStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetPoolStatistics(
        AllocatorHandle allocator,
        PoolHandle pool,
        Ref<Statistics> pPoolStats
    ) => DllImport.GetPoolStatistics(allocator, pool, pPoolStats);

    [NativeName("vmaGetVirtualAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetVirtualAllocationInfo(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        VirtualAllocationInfo* pVirtualAllocInfo
    ) =>
        (
            (delegate* unmanaged<
                VirtualBlockHandle,
                VirtualAllocationHandle,
                VirtualAllocationInfo*,
                void>)(
                _slots[59] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[59] = nativeContext.LoadFunction("vmaGetVirtualAllocationInfo", "vma")
            )
        )(virtualBlock, allocation, pVirtualAllocInfo);

    [NativeName("vmaGetVirtualAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetVirtualAllocationInfo(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        VirtualAllocationInfo* pVirtualAllocInfo
    ) => DllImport.GetVirtualAllocationInfo(virtualBlock, allocation, pVirtualAllocInfo);

    [NativeName("vmaGetVirtualAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetVirtualAllocationInfo(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        Ref<VirtualAllocationInfo> pVirtualAllocInfo
    )
    {
        fixed (VirtualAllocationInfo* __dsl_pVirtualAllocInfo = pVirtualAllocInfo)
        {
            ((IVma)this).GetVirtualAllocationInfo(
                virtualBlock,
                allocation,
                __dsl_pVirtualAllocInfo
            );
        }
    }

    [NativeName("vmaGetVirtualAllocationInfo")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualAllocationInfo")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetVirtualAllocationInfo(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        Ref<VirtualAllocationInfo> pVirtualAllocInfo
    ) => DllImport.GetVirtualAllocationInfo(virtualBlock, allocation, pVirtualAllocInfo);

    [NativeName("vmaGetVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetVirtualBlockStatistics(VirtualBlockHandle virtualBlock, Statistics* pStats) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, Statistics*, void>)(
                _slots[60] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[60] = nativeContext.LoadFunction("vmaGetVirtualBlockStatistics", "vma")
            )
        )(virtualBlock, pStats);

    [NativeName("vmaGetVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetVirtualBlockStatistics(
        VirtualBlockHandle virtualBlock,
        Statistics* pStats
    ) => DllImport.GetVirtualBlockStatistics(virtualBlock, pStats);

    [NativeName("vmaGetVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.GetVirtualBlockStatistics(VirtualBlockHandle virtualBlock, Ref<Statistics> pStats)
    {
        fixed (Statistics* __dsl_pStats = pStats)
        {
            ((IVma)this).GetVirtualBlockStatistics(virtualBlock, __dsl_pStats);
        }
    }

    [NativeName("vmaGetVirtualBlockStatistics")]
    [NativeFunction("vma", EntryPoint = "vmaGetVirtualBlockStatistics")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void GetVirtualBlockStatistics(
        VirtualBlockHandle virtualBlock,
        Ref<Statistics> pStats
    ) => DllImport.GetVirtualBlockStatistics(virtualBlock, pStats);

    [NativeName("vmaInvalidateAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.InvalidateAllocation(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong offset,
        ulong size
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                ulong,
                ulong,
                Silk.NET.Vulkan.Result>)(
                _slots[61] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[61] = nativeContext.LoadFunction("vmaInvalidateAllocation", "vma")
            )
        )(allocator, allocation, offset, size);

    [NativeName("vmaInvalidateAllocation")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocation")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result InvalidateAllocation(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        ulong offset,
        ulong size
    ) => DllImport.InvalidateAllocation(allocator, allocation, offset, size);

    [NativeName("vmaInvalidateAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.InvalidateAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        AllocationHandle* allocations,
        ulong* offsets,
        ulong* sizes
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                uint,
                AllocationHandle*,
                ulong*,
                ulong*,
                Silk.NET.Vulkan.Result>)(
                _slots[62] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[62] = nativeContext.LoadFunction("vmaInvalidateAllocations", "vma")
            )
        )(allocator, allocationCount, allocations, offsets, sizes);

    [NativeName("vmaInvalidateAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result InvalidateAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        AllocationHandle* allocations,
        ulong* offsets,
        ulong* sizes
    ) => DllImport.InvalidateAllocations(allocator, allocationCount, allocations, offsets, sizes);

    [NativeName("vmaInvalidateAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.InvalidateAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        Ref<AllocationHandle> allocations,
        Ref<ulong> offsets,
        Ref<ulong> sizes
    )
    {
        fixed (ulong* __dsl_sizes = sizes)
        fixed (ulong* __dsl_offsets = offsets)
        fixed (AllocationHandle* __dsl_allocations = allocations)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).InvalidateAllocations(
                    allocator,
                    allocationCount,
                    __dsl_allocations,
                    __dsl_offsets,
                    __dsl_sizes
                );
        }
    }

    [NativeName("vmaInvalidateAllocations")]
    [NativeFunction("vma", EntryPoint = "vmaInvalidateAllocations")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result InvalidateAllocations(
        AllocatorHandle allocator,
        uint allocationCount,
        Ref<AllocationHandle> allocations,
        Ref<ulong> offsets,
        Ref<ulong> sizes
    ) => DllImport.InvalidateAllocations(allocator, allocationCount, allocations, offsets, sizes);

    [NativeName("vmaIsVirtualBlockEmpty")]
    [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    MaybeBool<uint> IVma.IsVirtualBlockEmpty(VirtualBlockHandle virtualBlock) =>
        (MaybeBool<uint>)(uint)((IVma)this).IsVirtualBlockEmptyRaw(virtualBlock);

    [NativeName("vmaIsVirtualBlockEmpty")]
    [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static MaybeBool<uint> IsVirtualBlockEmpty(VirtualBlockHandle virtualBlock) =>
        DllImport.IsVirtualBlockEmpty(virtualBlock);

    [NativeName("vmaIsVirtualBlockEmpty")]
    [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    uint IVma.IsVirtualBlockEmptyRaw(VirtualBlockHandle virtualBlock) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, uint>)(
                _slots[63] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[63] = nativeContext.LoadFunction("vmaIsVirtualBlockEmpty", "vma")
            )
        )(virtualBlock);

    [NativeName("vmaIsVirtualBlockEmpty")]
    [NativeFunction("vma", EntryPoint = "vmaIsVirtualBlockEmpty")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static uint IsVirtualBlockEmptyRaw(VirtualBlockHandle virtualBlock) =>
        DllImport.IsVirtualBlockEmptyRaw(virtualBlock);

    [NativeName("vmaMapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.MapMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        void** ppData
    ) =>
        (
            (delegate* unmanaged<
                AllocatorHandle,
                AllocationHandle,
                void**,
                Silk.NET.Vulkan.Result>)(
                _slots[64] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[64] = nativeContext.LoadFunction("vmaMapMemory", "vma")
            )
        )(allocator, allocation, ppData);

    [NativeName("vmaMapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result MapMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        void** ppData
    ) => DllImport.MapMemory(allocator, allocation, ppData);

    [NativeName("vmaMapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.MapMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref2D ppData
    )
    {
        fixed (void** __dsl_ppData = ppData)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).MapMemory(allocator, allocation, __dsl_ppData);
        }
    }

    [NativeName("vmaMapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaMapMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result MapMemory(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref2D ppData
    ) => DllImport.MapMemory(allocator, allocation, ppData);

    [NativeName("vmaSetAllocationName")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetAllocationName(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        sbyte* pName
    ) =>
        (
            (delegate* unmanaged<AllocatorHandle, AllocationHandle, sbyte*, void>)(
                _slots[65] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[65] = nativeContext.LoadFunction("vmaSetAllocationName", "vma")
            )
        )(allocator, allocation, pName);

    [NativeName("vmaSetAllocationName")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetAllocationName(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        sbyte* pName
    ) => DllImport.SetAllocationName(allocator, allocation, pName);

    [NativeName("vmaSetAllocationName")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetAllocationName(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<sbyte> pName
    )
    {
        fixed (sbyte* __dsl_pName = pName)
        {
            ((IVma)this).SetAllocationName(allocator, allocation, __dsl_pName);
        }
    }

    [NativeName("vmaSetAllocationName")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetAllocationName(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref<sbyte> pName
    ) => DllImport.SetAllocationName(allocator, allocation, pName);

    [NativeName("vmaSetAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetAllocationUserData(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        void* pUserData
    ) =>
        (
            (delegate* unmanaged<AllocatorHandle, AllocationHandle, void*, void>)(
                _slots[66] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[66] = nativeContext.LoadFunction("vmaSetAllocationUserData", "vma")
            )
        )(allocator, allocation, pUserData);

    [NativeName("vmaSetAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetAllocationUserData(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        void* pUserData
    ) => DllImport.SetAllocationUserData(allocator, allocation, pUserData);

    [NativeName("vmaSetAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetAllocationUserData(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref pUserData
    )
    {
        fixed (void* __dsl_pUserData = pUserData)
        {
            ((IVma)this).SetAllocationUserData(allocator, allocation, __dsl_pUserData);
        }
    }

    [NativeName("vmaSetAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetAllocationUserData")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetAllocationUserData(
        AllocatorHandle allocator,
        AllocationHandle allocation,
        Ref pUserData
    ) => DllImport.SetAllocationUserData(allocator, allocation, pUserData);

    [NativeName("vmaSetCurrentFrameIndex")]
    [NativeFunction("vma", EntryPoint = "vmaSetCurrentFrameIndex")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetCurrentFrameIndex(AllocatorHandle allocator, uint frameIndex) =>
        (
            (delegate* unmanaged<AllocatorHandle, uint, void>)(
                _slots[67] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[67] = nativeContext.LoadFunction("vmaSetCurrentFrameIndex", "vma")
            )
        )(allocator, frameIndex);

    [NativeName("vmaSetCurrentFrameIndex")]
    [NativeFunction("vma", EntryPoint = "vmaSetCurrentFrameIndex")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetCurrentFrameIndex(AllocatorHandle allocator, uint frameIndex) =>
        DllImport.SetCurrentFrameIndex(allocator, frameIndex);

    [NativeName("vmaSetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte* pName) =>
        (
            (delegate* unmanaged<AllocatorHandle, PoolHandle, sbyte*, void>)(
                _slots[68] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[68] = nativeContext.LoadFunction("vmaSetPoolName", "vma")
            )
        )(allocator, pool, pName);

    [NativeName("vmaSetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetPoolName(AllocatorHandle allocator, PoolHandle pool, sbyte* pName) =>
        DllImport.SetPoolName(allocator, pool, pName);

    [NativeName("vmaSetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref<sbyte> pName)
    {
        fixed (sbyte* __dsl_pName = pName)
        {
            ((IVma)this).SetPoolName(allocator, pool, __dsl_pName);
        }
    }

    [NativeName("vmaSetPoolName")]
    [NativeFunction("vma", EntryPoint = "vmaSetPoolName")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetPoolName(AllocatorHandle allocator, PoolHandle pool, Ref<sbyte> pName) =>
        DllImport.SetPoolName(allocator, pool, pName);

    [NativeName("vmaSetVirtualAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetVirtualAllocationUserData(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        void* pUserData
    ) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, VirtualAllocationHandle, void*, void>)(
                _slots[69] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[69] = nativeContext.LoadFunction(
                        "vmaSetVirtualAllocationUserData",
                        "vma"
                    )
            )
        )(virtualBlock, allocation, pUserData);

    [NativeName("vmaSetVirtualAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetVirtualAllocationUserData(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        void* pUserData
    ) => DllImport.SetVirtualAllocationUserData(virtualBlock, allocation, pUserData);

    [NativeName("vmaSetVirtualAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.SetVirtualAllocationUserData(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        Ref pUserData
    )
    {
        fixed (void* __dsl_pUserData = pUserData)
        {
            ((IVma)this).SetVirtualAllocationUserData(virtualBlock, allocation, __dsl_pUserData);
        }
    }

    [NativeName("vmaSetVirtualAllocationUserData")]
    [NativeFunction("vma", EntryPoint = "vmaSetVirtualAllocationUserData")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void SetVirtualAllocationUserData(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation,
        Ref pUserData
    ) => DllImport.SetVirtualAllocationUserData(virtualBlock, allocation, pUserData);

    [NativeName("vmaUnmapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaUnmapMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.UnmapMemory(AllocatorHandle allocator, AllocationHandle allocation) =>
        (
            (delegate* unmanaged<AllocatorHandle, AllocationHandle, void>)(
                _slots[70] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[70] = nativeContext.LoadFunction("vmaUnmapMemory", "vma")
            )
        )(allocator, allocation);

    [NativeName("vmaUnmapMemory")]
    [NativeFunction("vma", EntryPoint = "vmaUnmapMemory")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void UnmapMemory(AllocatorHandle allocator, AllocationHandle allocation) =>
        DllImport.UnmapMemory(allocator, allocation);

    [NativeName("vmaVirtualAllocate")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.VirtualAllocate(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationCreateInfo* pCreateInfo,
        VirtualAllocationHandle* pAllocation,
        ulong* pOffset
    ) =>
        (
            (delegate* unmanaged<
                VirtualBlockHandle,
                VirtualAllocationCreateInfo*,
                VirtualAllocationHandle*,
                ulong*,
                Silk.NET.Vulkan.Result>)(
                _slots[71] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[71] = nativeContext.LoadFunction("vmaVirtualAllocate", "vma")
            )
        )(virtualBlock, pCreateInfo, pAllocation, pOffset);

    [NativeName("vmaVirtualAllocate")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result VirtualAllocate(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationCreateInfo* pCreateInfo,
        VirtualAllocationHandle* pAllocation,
        ulong* pOffset
    ) => DllImport.VirtualAllocate(virtualBlock, pCreateInfo, pAllocation, pOffset);

    [NativeName("vmaVirtualAllocate")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    Silk.NET.Vulkan.Result IVma.VirtualAllocate(
        VirtualBlockHandle virtualBlock,
        Ref<VirtualAllocationCreateInfo> pCreateInfo,
        Ref<VirtualAllocationHandle> pAllocation,
        Ref<ulong> pOffset
    )
    {
        fixed (ulong* __dsl_pOffset = pOffset)
        fixed (VirtualAllocationHandle* __dsl_pAllocation = pAllocation)
        fixed (VirtualAllocationCreateInfo* __dsl_pCreateInfo = pCreateInfo)
        {
            return (Silk.NET.Vulkan.Result)
                ((IVma)this).VirtualAllocate(
                    virtualBlock,
                    __dsl_pCreateInfo,
                    __dsl_pAllocation,
                    __dsl_pOffset
                );
        }
    }

    [NativeName("vmaVirtualAllocate")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualAllocate")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static Silk.NET.Vulkan.Result VirtualAllocate(
        VirtualBlockHandle virtualBlock,
        Ref<VirtualAllocationCreateInfo> pCreateInfo,
        Ref<VirtualAllocationHandle> pAllocation,
        Ref<ulong> pOffset
    ) => DllImport.VirtualAllocate(virtualBlock, pCreateInfo, pAllocation, pOffset);

    [NativeName("vmaVirtualFree")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualFree")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    void IVma.VirtualFree(VirtualBlockHandle virtualBlock, VirtualAllocationHandle allocation) =>
        (
            (delegate* unmanaged<VirtualBlockHandle, VirtualAllocationHandle, void>)(
                _slots[72] is not null and var loadedFnPtr
                    ? loadedFnPtr
                    : _slots[72] = nativeContext.LoadFunction("vmaVirtualFree", "vma")
            )
        )(virtualBlock, allocation);

    [NativeName("vmaVirtualFree")]
    [NativeFunction("vma", EntryPoint = "vmaVirtualFree")]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static void VirtualFree(
        VirtualBlockHandle virtualBlock,
        VirtualAllocationHandle allocation
    ) => DllImport.VirtualFree(virtualBlock, allocation);
}
