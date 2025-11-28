/*****************************************************************************

MIT License

Copyright (c) 2025 bbbirder(labbbirder)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

*****************************************************************************/
using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BBBirder
{
    public static class ArrayPoolExtensions
    {
        public static ArrayPoolScope<T> RentInScope<T>(this ArrayPool<T> pool, int expectedSize, out T[] array)
        {
            array = pool.Rent(expectedSize);
            return new(pool, array);
        }

        /// <summary>
        /// Ensure the array is large enough to hold the <paramref name="size"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="pool"></param>
        /// <param name="size"></param>
        /// <param name="array"></param>
        public static void EnsureArraySize<T>(this ArrayPool<T> pool, ref T[] array, int size)
        {
            if (array is null)
            {
                array = pool.Rent(size);
            }
            else if (array.Length < size)
            {
                pool.Return(array, RuntimeHelpers.IsReferenceOrContainsReferences<T>());
                array = pool.Rent(size);
            }
            else
            {
                return;
            }
        }

        public struct ArrayPoolScope<T> : IDisposable
        {
            private ArrayPool<T> arrayPool;
            private T[] array;

            public ArrayPoolScope(ArrayPool<T> pool, T[] array)
            {
                this.arrayPool = pool;
                this.array = array;
            }

            public void Dispose()
            {
                if (array != null)
                {
                    arrayPool.Return(array);
                }
            }
        }
    }
}
