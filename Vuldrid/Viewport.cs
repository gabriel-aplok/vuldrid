namespace Vuldrid
{
    /// <summary>
    /// Describes a 3-dimensional region.
    /// </summary>
    /// <remarks>
    /// Constructs a new Viewport.
    /// </remarks>
    /// <param name="x">The minimum X value.</param>
    /// <param name="y">The minimum Y value.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="minDepth">The minimum depth.</param>
    /// <param name="maxDepth">The maximum depth.</param>
    public struct Viewport(
        float x,
        float y,
        float width,
        float height,
        float minDepth,
        float maxDepth
    ) : IEquatable<Viewport>
    {
        /// <summary>
        /// The minimum X value.
        /// </summary>
        public float X = x;

        /// <summary>
        /// The minimum Y value.
        /// </summary>
        public float Y = y;

        /// <summary>
        /// The width.
        /// </summary>
        public float Width = width;

        /// <summary>
        /// The height.
        /// </summary>
        public float Height = height;

        /// <summary>
        /// The minimum depth.
        /// </summary>
        public float MinDepth = minDepth;

        /// <summary>
        /// The maximum depth.
        /// </summary>
        public float MaxDepth = maxDepth;

        /// <summary>
        /// Element-wise equality.
        /// </summary>
        /// <param name="other">The instance to compare to.</param>
        /// <returns>True if all elements are equal; false otherswise.</returns>
        public readonly bool Equals(Viewport other)
        {
            return X.Equals(other.X)
                && Y.Equals(other.Y)
                && Width.Equals(other.Width)
                && Height.Equals(other.Height)
                && MinDepth.Equals(other.MinDepth)
                && MaxDepth.Equals(other.MaxDepth);
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public override readonly int GetHashCode()
        {
            return HashHelper.Combine(
                X.GetHashCode(),
                Y.GetHashCode(),
                Width.GetHashCode(),
                Height.GetHashCode(),
                MinDepth.GetHashCode(),
                MaxDepth.GetHashCode()
            );
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is Viewport viewport && Equals(viewport);
        }

        public static bool operator ==(Viewport left, Viewport right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Viewport left, Viewport right)
        {
            return !(left == right);
        }
    }
}
