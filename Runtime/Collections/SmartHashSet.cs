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
using System.Collections;
using System.Collections.Generic;

namespace BBBirder
{
    /// <summary>
    /// A hybrid collection that automatically switches from a List to a HashSet as it grows.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SmartHashSet<T> : ICollection<T>
    {
        const int HASH_THRESHOLD = 12;
        private ICollection<T> inner;
        public int Count => inner.Count;

        public bool IsReadOnly => false;

        public SmartHashSet() : this(0) { }

        public SmartHashSet(int capacity)
        {
            if (capacity >= HASH_THRESHOLD)
            {
                inner = CollectionPool.Get<HashSet<T>>();
            }
            else
            {
                inner = CollectionPool.Get<SimpleList<T>>();
            }
        }

        public bool TryPeek(out T item)
        {
            if (inner.Count == 0)
            {
                item = default;
                return false;
            }

            if (inner is SimpleList<T> list)
            {
                item = list[0];
            }
            else
            {
                item = default;
                foreach (var e in inner)
                {
                    item = e;
                    break;
                }
            }

            return true;
        }

        public bool Add(T item)
        {
            if (inner is SimpleList<T> list)
            {
                if (!list.Contains(item))
                {
                    if (list.Count + 1 >= HASH_THRESHOLD)
                    {
                        Advance();
                        inner.Add(item);
                    }
                    else
                    {
                        list.Add(item);
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return (inner as HashSet<T>).Add(item);
            }
        }

        void ICollection<T>.Add(T item)
        {
            Add(item);
        }

        private void Advance()
        {
            var hash = CollectionPool.Get<HashSet<T>>();
            var list = (SimpleList<T>)inner;
            foreach (var item in list)
            {
                hash.Add(item);
            }

            CollectionPool.Release(list);
            inner = hash;
        }

        public void Clear()
        {
            inner.Clear();
        }

        public bool Contains(T item)
        {
            return inner.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            inner.CopyTo(array, arrayIndex);
        }

        // TODO: custom struct Enumerator
        public IEnumerator<T> GetEnumerator()
        {
            return inner.GetEnumerator();
        }

        public bool Remove(T item)
        {
            return inner.Remove(item);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
