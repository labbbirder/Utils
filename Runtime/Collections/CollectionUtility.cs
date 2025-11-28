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
#if DEBUG
#define CHECK_INDEX_IN_RANGE
#endif

using System;
using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Assertions;

namespace BBBirder
{
    public static class CollectionUtility
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe static int CeilExponent(int n)
        {
            float f = n;
            var exp = (int)(*(uint*)&f << 1 >> 24) - 127;
            // var exp = (*(int*)&f << 1 >>> 24) - 127; // C# 11.0
            // BitOperations.RoundUpToPowerOf2(n) // .Net 7+
            if (1 << exp < n) exp++;
            return exp;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LargerSizeInPowOf2(int cnt) => 1 << CeilExponent(cnt);

        [Conditional("CHECK_INDEX_IN_RANGE")]
        public static void AssertIndexInRange(int index, int count)
        {
            if (index < 0 || index >= count)
            {
                throw new IndexOutOfRangeException($"{index} out of range [0,{count})");
            }
        }
    }

}
