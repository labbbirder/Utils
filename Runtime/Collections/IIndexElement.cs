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

using System.Diagnostics;

namespace BBBirder
{
    public interface IIndexElement
    {
        int Index { get; set; }
        object Collection { get; set; }
    }

    public static class IIndexElementExtensions
    {
        [Conditional("DEBUG")]
        public static void SetCollection(this IIndexElement element, object collection)
        {
            if (collection is null)
            {
                element.Collection = collection;
                return;
            }

            if (element.Collection is null)
            {
                element.Collection = collection;
                return;
            }

            if (!ReferenceEquals(element.Collection, collection))
            {
                throw new("IIndexElement already belongs to another collection");
            }
        }
    }
}
