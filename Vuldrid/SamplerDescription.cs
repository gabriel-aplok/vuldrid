namespace Vuldrid
{
    /// <summary>
    /// Describes a <see cref="Sampler"/>, for creation using a <see cref="ResourceFactory"/>.
    /// </summary>
    /// <remarks>
    /// Constructs a new SamplerDescription.
    /// </remarks>
    /// <param name="addressModeU">The <see cref="SamplerAddressMode"/> mode to use for the U (or R) coordinate.</param>
    /// <param name="addressModeV">The <see cref="SamplerAddressMode"/> mode to use for the V (or S) coordinate.</param>
    /// <param name="addressModeW">The <see cref="SamplerAddressMode"/> mode to use for the W (or T) coordinate.</param>
    /// <param name="filter">The filter used when sampling.</param>
    /// <param name="comparisonKind">An optional value controlling the kind of comparison to use when sampling. If null,
    /// comparison sampling is not used.</param>
    /// <param name="maximumAnisotropy">The maximum anisotropy of the filter, when <see cref="SamplerFilter.Anisotropic"/> is
    /// used, or otherwise ignored.</param>
    /// <param name="minimumLod">The minimum level of detail.</param>
    /// <param name="maximumLod">The maximum level of detail.</param>
    /// <param name="lodBias">The level of detail bias.</param>
    /// <param name="borderColor">The constant color that is sampled when <see cref="SamplerAddressMode.Border"/> is used, or
    /// otherwise ignored.</param>
    public struct SamplerDescription(
        SamplerAddressMode addressModeU,
        SamplerAddressMode addressModeV,
        SamplerAddressMode addressModeW,
        SamplerFilter filter,
        ComparisonKind? comparisonKind,
        uint maximumAnisotropy,
        uint minimumLod,
        uint maximumLod,
        int lodBias,
        SamplerBorderColor borderColor
    ) : IEquatable<SamplerDescription>
    {
        /// <summary>
        /// The <see cref="SamplerAddressMode"/> mode to use for the U (or S) coordinate.
        /// </summary>
        public SamplerAddressMode AddressModeU = addressModeU;

        /// <summary>
        /// The <see cref="SamplerAddressMode"/> mode to use for the V (or T) coordinate.
        /// </summary>
        public SamplerAddressMode AddressModeV = addressModeV;

        /// <summary>
        /// The <see cref="SamplerAddressMode"/> mode to use for the W (or R) coordinate.
        /// </summary>
        public SamplerAddressMode AddressModeW = addressModeW;

        /// <summary>
        /// The filter used when sampling.
        /// </summary>
        public SamplerFilter Filter = filter;

        /// <summary>
        /// An optional value controlling the kind of comparison to use when sampling. If null, comparison sampling is not used.
        /// </summary>
        public ComparisonKind? ComparisonKind = comparisonKind;

        /// <summary>
        /// The maximum anisotropy of the filter, when <see cref="SamplerFilter.Anisotropic"/> is used, or otherwise ignored.
        /// </summary>
        public uint MaximumAnisotropy = maximumAnisotropy;

        /// <summary>
        /// The minimum level of detail.
        /// </summary>
        public uint MinimumLod = minimumLod;

        /// <summary>
        /// The maximum level of detail.
        /// </summary>
        public uint MaximumLod = maximumLod;

        /// <summary>
        /// The level of detail bias.
        /// </summary>
        public int LodBias = lodBias;

        /// <summary>
        /// The constant color that is sampled when <see cref="SamplerAddressMode.Border"/> is used, or otherwise ignored.
        /// </summary>
        public SamplerBorderColor BorderColor = borderColor;

        /// <summary>
        /// Describes a common point-filter sampler, with wrapping address mode.
        /// Settings:
        ///     AddressModeU = SamplerAddressMode.Wrap
        ///     AddressModeV = SamplerAddressMode.Wrap
        ///     AddressModeW = SamplerAddressMode.Wrap
        ///     Filter = SamplerFilter.MinPoint_MagPoint_MipPoint
        ///     LodBias = 0
        ///     MinimumLod = 0
        ///     MaximumLod = uint.MaxValue
        ///     MaximumAnisotropy = 0
        /// </summary>
        public static readonly SamplerDescription Point = new()
        {
            AddressModeU = SamplerAddressMode.Wrap,
            AddressModeV = SamplerAddressMode.Wrap,
            AddressModeW = SamplerAddressMode.Wrap,
            Filter = SamplerFilter.MinPoint_MagPoint_MipPoint,
            LodBias = 0,
            MinimumLod = 0,
            MaximumLod = uint.MaxValue,
            MaximumAnisotropy = 0,
        };

        /// <summary>
        /// Describes a common linear-filter sampler, with wrapping address mode.
        /// Settings:
        ///     AddressModeU = SamplerAddressMode.Wrap
        ///     AddressModeV = SamplerAddressMode.Wrap
        ///     AddressModeW = SamplerAddressMode.Wrap
        ///     Filter = SamplerFilter.MinLinear_MagLinear_MipLinear
        ///     LodBias = 0
        ///     MinimumLod = 0
        ///     MaximumLod = uint.MaxValue
        ///     MaximumAnisotropy = 0
        /// </summary>
        public static readonly SamplerDescription Linear = new()
        {
            AddressModeU = SamplerAddressMode.Wrap,
            AddressModeV = SamplerAddressMode.Wrap,
            AddressModeW = SamplerAddressMode.Wrap,
            Filter = SamplerFilter.MinLinear_MagLinear_MipLinear,
            LodBias = 0,
            MinimumLod = 0,
            MaximumLod = uint.MaxValue,
            MaximumAnisotropy = 0,
        };

        /// <summary>
        /// Describes a common 4x-anisotropic-filter sampler, with wrapping address mode.
        /// Settings:
        ///     AddressModeU = SamplerAddressMode.Wrap
        ///     AddressModeV = SamplerAddressMode.Wrap
        ///     AddressModeW = SamplerAddressMode.Wrap
        ///     Filter = SamplerFilter.Anisotropic
        ///     LodBias = 0
        ///     MinimumLod = 0
        ///     MaximumLod = uint.MaxValue
        ///     MaximumAnisotropy = 4
        /// </summary>
        public static readonly SamplerDescription Aniso4x = new()
        {
            AddressModeU = SamplerAddressMode.Wrap,
            AddressModeV = SamplerAddressMode.Wrap,
            AddressModeW = SamplerAddressMode.Wrap,
            Filter = SamplerFilter.Anisotropic,
            LodBias = 0,
            MinimumLod = 0,
            MaximumLod = uint.MaxValue,
            MaximumAnisotropy = 4,
        };

        /// <summary>
        /// Element-wise equality.
        /// </summary>
        /// <param name="other">The instance to compare to.</param>
        /// <returns>True if all elements are equal; false otherswise.</returns>
        public readonly bool Equals(SamplerDescription other)
        {
            return AddressModeU == other.AddressModeU
                && AddressModeV == other.AddressModeV
                && AddressModeW == other.AddressModeW
                && Filter == other.Filter
                && ComparisonKind.GetValueOrDefault() == other.ComparisonKind.GetValueOrDefault()
                && MaximumAnisotropy == other.MaximumAnisotropy
                && MinimumLod == other.MinimumLod
                && MaximumLod == other.MaximumLod
                && LodBias == other.LodBias
                && BorderColor == other.BorderColor;
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public override int GetHashCode()
        {
            return HashHelper.Combine(
                (int)AddressModeU,
                (int)AddressModeV,
                (int)AddressModeW,
                (int)Filter,
                ComparisonKind.GetHashCode(),
                MaximumAnisotropy.GetHashCode(),
                MinimumLod.GetHashCode(),
                MaximumLod.GetHashCode(),
                LodBias.GetHashCode(),
                (int)BorderColor
            );
        }

        public override readonly bool Equals(object? obj)
        {
            return obj is SamplerDescription description && Equals(description);
        }

        public static bool operator ==(SamplerDescription left, SamplerDescription right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(SamplerDescription left, SamplerDescription right)
        {
            return !(left == right);
        }
    }
}
