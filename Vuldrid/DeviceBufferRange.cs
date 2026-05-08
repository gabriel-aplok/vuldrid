namespace Vuldrid
{
    /// <summary>
    /// A <see cref="IBindableResource"/> that represents a section of a <see cref="DeviceBuffer"/>. This can be used in place of
    /// a <see cref="DeviceBuffer"/> when creating a <see cref="ResourceSet"/> to make only a subset of the Buffer available to
    /// shaders.
    /// </summary>
    /// <remarks>
    /// Constructs a new <see cref="DeviceBufferRange"/>.
    /// </remarks>
    /// <param name="buffer">The underlying <see cref="DeviceBuffer"/> that this range will refer to.</param>
    /// <param name="offset">The offset, in bytes, from the beginning of the buffer that this range will start at.</param>
    /// <param name="sizeInBytes">The total number of bytes that this range will encompass.</param>
    public struct DeviceBufferRange(DeviceBuffer buffer, uint offset, uint sizeInBytes)
        : IBindableResource,
            IEquatable<DeviceBufferRange>
    {
        /// <summary>
        /// The underlying <see cref="DeviceBuffer"/> that this range refers to.
        /// </summary>
        public DeviceBuffer Buffer = buffer;

        /// <summary>
        /// The offset, in bytes, from the beginning of the buffer that this range starts at.
        /// </summary>
        public uint Offset = offset;

        /// <summary>
        /// The total number of bytes that this range encompasses.
        /// </summary>
        public uint SizeInBytes = sizeInBytes;

        /// <summary>
        /// Element-wise equality.
        /// </summary>
        /// <param name="other">The instance to compare to.</param>
        /// <returns>True if all elements are equal; false otherswise.</returns>
        public readonly bool Equals(DeviceBufferRange other)
        {
            return Buffer == other.Buffer
                && Offset.Equals(other.Offset)
                && SizeInBytes.Equals(other.SizeInBytes);
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public override readonly int GetHashCode()
        {
            int bufferHash = Buffer?.GetHashCode() ?? 0;
            return HashHelper.Combine(bufferHash, Offset.GetHashCode(), SizeInBytes.GetHashCode());
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is DeviceBufferRange range && Equals(range);
        }

        public static bool operator ==(DeviceBufferRange left, DeviceBufferRange right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(DeviceBufferRange left, DeviceBufferRange right)
        {
            return !(left == right);
        }
    }
}
