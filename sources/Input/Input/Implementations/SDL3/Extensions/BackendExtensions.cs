// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;
using System.Text;

namespace Silk.NET.Input.SDL3.Extensions;

internal static unsafe class BackendExtensions
{
    /// <summary>
    /// The highest bit of a device <see cref="IInputDevice.Id"/>, reserved as the marker for fallback ids
    /// </summary>
    private static readonly nint _markerBit = (nint)1 << ((sizeof(nint) * 8) - 1);

    extension(SdlInputBackend backend)
    {
        public static nint FallbackUniqueId<T>(ulong backendDeviceId, nint uniqueId)
            where T : SdlDevice, ISdlDevice<T>
        {
            InputLog.Warn(
                $"Failed to create a deterministically unique identifier for device {backendDeviceId} ({typeof(T).Name})."
            );
            unchecked
            {
                // constants from wyhash's _wyp[0..2]
                // The Unlicense, public domain, https://github.com/wangyi-fudan/wyhash
                var seed =
                    ((ulong)uniqueId * 0x2D358DCCAA6C78A5UL)
                    ^ (backendDeviceId * 0x8BB84B93962EACC9UL)
                    ^ (T.FallbackIdSalt * 0x4B33A62ED433D4A3UL);

                // David Stafford's "Mix13" (2011), "Better Bit Mixing - Improving on MurmurHash3's 64-bit Finalizer"
                // http://zimbry.blogspot.com/2011/09/better-bit-mixing-improving-on.html
                seed ^= seed >> 30;
                seed *= 0xBF58476D1CE4E5B9UL;
                seed ^= seed >> 27;
                seed *= 0x94D049BB133111EBUL;
                seed ^= seed >> 31;

                return (nint)(seed & ~(ulong)_markerBit) | _markerBit;
            }
        }

        /// <summary>
        /// Mixes the bytes of the device name at <paramref name="nameStrPtr"/> into a unique id, leaving <see cref="BackendExtensions._markerBit"/> clear
        /// </summary>
        /// <param name="nameStrPtr">Pointer to the device name</param>
        /// <param name="uniqueId">The ID we're constructing, in progress</param>
        /// <returns>True if the resulting ID is unique</returns>
        public bool TryCreateUniqueId(Ptr<sbyte> nameStrPtr, ref nint uniqueId)
        {
            if (nameStrPtr.Native == null)
            {
                return false;
            }

            var name = nameStrPtr.ReadToString();
            var bytes = Encoding.Default.GetBytes(name);
            return backend.TryCreateUniqueId(bytes, ref uniqueId);
        }

        /// <summary>
        /// Mixes the bytes of <paramref name="value"/> into a unique id, leaving <see cref="BackendExtensions._markerBit"/> clear
        /// </summary>
        /// <param name="value">The unmanaged value containing device identity information</param>
        /// <param name="uniqueId">The ID we're constructing, in progress</param>
        /// <returns>True if the resulting ID is unique</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryCreateUniqueId<T>(T value, ref nint uniqueId)
            where T : unmanaged =>
            backend.TryCreateUniqueId(new ReadOnlySpan<byte>(&value, sizeof(T)), ref uniqueId);

        /// <summary>
        /// Mixes the bytes of a candidate identity into a unique id, leaving <see cref="BackendExtensions._markerBit"/> clear
        /// </summary>
        /// <param name="bytes">Bytes containing device identity information</param>
        /// <param name="uniqueId">The ID we're constructing, in progress</param>
        /// <returns>True if the resulting ID is unique</returns>
        public bool TryCreateUniqueId(ReadOnlySpan<byte> bytes, ref nint uniqueId)
        {
            uniqueId = ModifyId(uniqueId, bytes);
            return !backend.ContainsDevice(uniqueId);

            static nint ModifyId(nint original, ReadOnlySpan<byte> withBytes)
            {
                if (sizeof(nint) == 4)
                {
                    var hash = new HashCode();
                    foreach (var b in withBytes)
                    {
                        hash.Add(b);
                    }

                    var hashCode = hash.ToHashCode();
                    return (original ^ *(nint*)(&hashCode)) & ~_markerBit;
                }

                var hash64Bytes = (byte*)&original;

                for (int i = 0; i < withBytes.Length; ++i)
                {
                    hash64Bytes[i % 8] ^= withBytes[i];
                }

                return *(nint*)hash64Bytes & ~_markerBit;
            }
        }
    }
}
