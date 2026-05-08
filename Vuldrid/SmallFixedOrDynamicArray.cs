using System.Buffers;
using System.Runtime.CompilerServices;

namespace Vuldrid
{
    internal unsafe struct SmallFixedOrDynamicArray : IDisposable
    {
        private const int MaxFixedValues = 5;

        public readonly uint Count;
        private fixed uint FixedData[MaxFixedValues];
        public readonly uint[]? Data;

        public uint Get(uint i)
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            return Count > MaxFixedValues ? Data[i] : FixedData[i];
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }

        public SmallFixedOrDynamicArray(uint count, ref uint data)
        {
            if (count > MaxFixedValues)
            {
                Data = ArrayPool<uint>.Shared.Rent((int)count);
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    FixedData[i] = Unsafe.Add(ref data, i);
                }

                Data = null;
            }

            Count = count;
        }

        public readonly void Dispose()
        {
            if (Data != null)
            {
                ArrayPool<uint>.Shared.Return(Data);
            }
        }
    }
}
