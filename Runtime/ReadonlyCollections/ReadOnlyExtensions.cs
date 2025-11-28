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
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BBBirder
{
    public static class ReadOnlyExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlyList<T> ToReadOnly<T>(this List<T> values)
        {
            return new ReadOnlyList<T>(values);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlyHashSet<T> ToReadOnly<T>(this HashSet<T> values)
        {
            return new ReadOnlyHashSet<T>(values);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlyQueue<T> ToReadOnly<T>(this Queue<T> values)
        {
            return new ReadOnlyQueue<T>(values);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySimpleList<T> ToReadOnly<T>(this SimpleList<T> values)
        {
            return new ReadOnlySimpleList<T>(values);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlyActiveList<T> ToReadOnly<T>(this ActiveList<T> values) where T : IIndexElement
        {
            return new ReadOnlyActiveList<T>(values);
        }
    }
}
