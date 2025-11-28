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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using static BBBirder.BrowsableWindow;

namespace BBBirder
{
    public static class BrowsableUtils
    {
        public static void SortItemSource(BrowsableList root, Comparison<object> comparison)
        {
            root.Sort(comparison);

            foreach (var ele in root)
            {
                if (ele is BrowsableList lst)
                {
                    SortItemSource(lst, comparison);
                }
            }
        }

        public static void AppendItemSource(BrowsableList root, string folderName, object item)
        {
            if (string.IsNullOrEmpty(folderName))
            {
                root.Add(item);
            }
            else
            {
                var folder = root.Find(e => e is BrowsableList l && l.FolderName == folderName) as BrowsableList;
                if (folder != null)
                {
                    folder.Add(item);
                }
                else
                {
                    var list = new BrowsableList()
                    {
                        FolderName = folderName,
                    };
                    list.Add(item);
                    root.Add(list);
                }
            }
        }

    }
}
