namespace Vuldrid
{
    /// <summary>
    /// Describes the layout of <see cref="IBindableResource"/> objects for a <see cref="Pipeline"/>.
    /// </summary>
    /// <remarks>
    /// Constructs a new ResourceLayoutDescription.
    /// </remarks>
    /// <param name="elements">An array of <see cref="ResourceLayoutElementDescription"/> objects, describing the properties
    /// of each resource element in the <see cref="ResourceLayout"/>.</param>
    public struct ResourceLayoutDescription(params ResourceLayoutElementDescription[] elements)
        : IEquatable<ResourceLayoutDescription>
    {
        /// <summary>
        /// An array of <see cref="ResourceLayoutElementDescription"/> objects, describing the properties of each resource
        /// element in the <see cref="ResourceLayout"/>.
        /// </summary>
        public ResourceLayoutElementDescription[] Elements = elements;

        /// <summary>
        /// Element-wise equality.
        /// </summary>
        /// <param name="other">The instance to compare to.</param>
        /// <returns>True if all array elements are equal; false otherswise.</returns>
        public readonly bool Equals(ResourceLayoutDescription other)
        {
            return Util.ArrayEqualsEquatable(Elements, other.Elements);
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public override readonly int GetHashCode()
        {
            return HashHelper.Array(Elements);
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is ResourceLayoutDescription description && Equals(description);
        }

        public static bool operator ==(
            ResourceLayoutDescription left,
            ResourceLayoutDescription right
        )
        {
            return left.Equals(right);
        }

        public static bool operator !=(
            ResourceLayoutDescription left,
            ResourceLayoutDescription right
        )
        {
            return !(left == right);
        }
    }
}
