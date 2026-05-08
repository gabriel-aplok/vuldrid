namespace Vuldrid.Vk
{
    // Fixed-size "array" types, useful for constructing inputs
    // to some Vulkan functions without allocating and pinning a real array.

    internal struct FixedArray2<T>(T first, T second)
        where T : struct
    {
        public T First = first;
        public T Second = second;

        public static uint Count => 2;
    }

    internal struct FixedArray3<T>(T first, T second, T third)
        where T : struct
    {
        public T First = first;
        public T Second = second;
        public T Third = third;

        public static uint Count => 3;
    }

    internal struct FixedArray4<T>(T first, T second, T third, T fourth)
        where T : struct
    {
        public T First = first;
        public T Second = second;
        public T Third = third;
        public T Fourth = fourth;

        public static uint Count => 4;
    }

    internal struct FixedArray5<T>(T first, T second, T third, T fourth, T fifth)
        where T : struct
    {
        public T First = first;
        public T Second = second;
        public T Third = third;
        public T Fourth = fourth;
        public T Fifth = fifth;

        public static uint Count => 5;
    }

    internal struct FixedArray6<T>(T first, T second, T third, T fourth, T fifth, T sixth)
        where T : struct
    {
        public T First = first;
        public T Second = second;
        public T Third = third;
        public T Fourth = fourth;
        public T Fifth = fifth;
        public T Sixth = sixth;

        public static uint Count => 6;
    }
}
