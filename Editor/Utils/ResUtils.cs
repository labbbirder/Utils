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
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

namespace BBBirder
{
    public static class ResUtils
    {
        public static T Load<T>(string relativePath, [CallerFilePath] string callerPath = null) where T : UnityEngine.Object
        {
            var result = AssetDatabase.LoadAssetAtPath<T>(GetFullPath(relativePath, callerPath));
            if (!result)
            {
                Debug.LogWarning($"Cannot load asset at {relativePath} with type {typeof(T)}");
            }

            return result;
        }

        public static string GetFullPath(string relativePath, [CallerFilePath] string callerPath = null)
        {
            return Path.GetRelativePath(".", Path.Combine(callerPath, "..", relativePath)).Replace("\\", "/");
        }

        static T CloneObjectHelper<T>(T obj)
        {
            return JsonUtility.FromJson<T>(JsonUtility.ToJson(obj));
        }

        static MethodInfo s_miCloneObjectHelper;
        public static object CloneObject(object obj)
        {
            var type = obj.GetType();
            s_miCloneObjectHelper ??= typeof(ResUtils).GetMethod(nameof(CloneObjectHelper), BindingFlags.Static | BindingFlags.NonPublic);
            return s_miCloneObjectHelper.MakeGenericMethod(type).Invoke(null, new[] { obj });
        }
    }
}
