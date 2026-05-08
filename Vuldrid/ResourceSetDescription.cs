namespace Vuldrid
{
    /// <summary>
    /// Describes a <see cref="ResourceSet"/>, for creation using a <see cref="ResourceFactory"/>.
    /// </summary>
    /// <remarks>
    /// Constructs a new ResourceSetDescription.
    /// </remarks>
    /// <param name="layout">The <see cref="ResourceLayout"/> describing the number and kind of resources used.</param>
    /// <param name="boundResources">An array of <see cref="IBindableResource"/> objects.
    /// The number and type of resources must match those specified in the <see cref="ResourceLayout"/>.</param>
    public struct ResourceSetDescription(
        ResourceLayout layout,
        params IBindableResource[] boundResources
    ) : IEquatable<ResourceSetDescription>
    {
        /// <summary>
        /// The <see cref="ResourceLayout"/> describing the number and kind of resources used.
        /// </summary>
        public ResourceLayout Layout = layout;

        /// <summary>
        /// An array of <see cref="IBindableResource"/> objects.
        /// The number and type of resources must match those specified in the <see cref="ResourceLayout"/>.
        /// </summary>
        public IBindableResource[] BoundResources = boundResources;

        /// <summary>
        /// Element-wise equality.
        /// </summary>
        /// <param name="other">The instance to compare to.</param>
        /// <returns>True if all elements and all array elements are equal; false otherswise.</returns>
        public readonly bool Equals(ResourceSetDescription other)
        {
            return Layout.Equals(other.Layout)
                && Util.ArrayEquals(BoundResources, other.BoundResources);
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public override readonly int GetHashCode()
        {
            return HashHelper.Combine(Layout.GetHashCode(), HashHelper.Array(BoundResources));
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is ResourceSetDescription description && Equals(description);
        }

        public static bool operator ==(ResourceSetDescription left, ResourceSetDescription right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ResourceSetDescription left, ResourceSetDescription right)
        {
            return !(left == right);
        }
    }
}
