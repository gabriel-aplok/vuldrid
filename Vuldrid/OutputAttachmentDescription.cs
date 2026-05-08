namespace Vuldrid
{
    /// <summary>
    /// Describes an individual output attachment and its format.
    /// </summary>
    /// <remarks>
    /// Constructs a new <see cref="OutputAttachmentDescription"/>.
    /// </remarks>
    /// <param name="format">THe format of the <see cref="Texture"/> attachment.</param>
    public struct OutputAttachmentDescription(PixelFormat format)
        : IEquatable<OutputAttachmentDescription>
    {
        /// <summary>
        /// The format of the <see cref="Texture"/> attachment.
        /// </summary>
        public PixelFormat Format = format;

        /// <summary>
        /// Element-wise equality.
        /// </summary>
        /// <param name="other">The instance to compare to.</param>
        /// <returns>True if all elements are equal; false otherswise.</returns>
        public readonly bool Equals(OutputAttachmentDescription other)
        {
            return Format == other.Format;
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public override readonly int GetHashCode()
        {
            return (int)Format;
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is OutputAttachmentDescription description && Equals(description);
        }

        public static bool operator ==(
            OutputAttachmentDescription left,
            OutputAttachmentDescription right
        )
        {
            return left.Equals(right);
        }

        public static bool operator !=(
            OutputAttachmentDescription left,
            OutputAttachmentDescription right
        )
        {
            return !(left == right);
        }
    }
}
