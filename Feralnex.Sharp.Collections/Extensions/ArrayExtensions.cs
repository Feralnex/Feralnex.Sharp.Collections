using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Collections.Extensions
{
    public static class ArrayExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IntPtr[] AsPointers<TType>(this TType[] array) where TType : class
            => Unsafe.As<TType[], IntPtr[]>(ref array);
    }
}
