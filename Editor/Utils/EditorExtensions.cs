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

namespace BBBirder
{
    /// <summary>
    /// An easier-to-use representation of Unity's SerializedProperty.
    /// </summary>
    public ref struct PropertyDesc
    {
        internal struct Info
        {
            public readonly bool isElement;
            public readonly string path;
            public readonly object value;
            public readonly FieldInfo fieldInfo;
            public readonly Type type;
            public readonly int index;
            internal Info(bool isElement, string path, object value, Type type, FieldInfo fieldInfo, int index)
            {

                this.isElement = isElement;
                this.path = path;
                this.value = value;
                this.type = type;
                this.fieldInfo = fieldInfo;
                this.index = index;
            }
        }

        private SerializedObject serializedObject;
        private List<Info> infos;
        private int index;

        /// <summary>
        /// Owner of property
        /// </summary>
        /// <value></value>
        public PropertyDesc parent
        {
            get
            {
                var copy = this;
                if (copy.index >= 0)
                {
                    copy.index--;
                }

                return copy;
            }
        }

        /// <summary>
        /// The last property in the query.
        /// </summary>
        /// <value></value>
        public PropertyDesc queryTarget
        {
            get
            {
                var copy = this;
                copy.index = infos.Count - 1;

                return copy;
            }
        }

        /// <summary>
        /// The corresponding Unity's SerializedProperty
        /// </summary>
        public SerializedProperty serializedProperty
        {
            get
            {
                if (serializedObject.GetMemberValue<bool>("isValid"))
                {
                    return serializedObject.FindProperty(path);
                }
                else
                {
                    return null;
                }
            }
        }

        private bool IsValid => infos != null && index >= 0;

        /// <summary>
        /// Whether the property is an element of an array (or list)
        /// </summary>
        public bool isElement => GetInfo().isElement;

        /// <summary>
        /// Unity-style property path
        /// </summary>
        public string path => GetInfo().path;

        /// <summary>
        /// Property value at the time query happens.
        /// </summary>
        public object value => GetInfo().value;

        /// <summary>
        /// The fieldInfo of property, will be null if property is element.
        /// </summary>
        public FieldInfo fieldInfo => GetInfo().fieldInfo;

        /// <summary>
        /// Reflection type of property.
        /// </summary>
        public Type type => GetInfo().type;

        internal PropertyDesc(SerializedObject serializedObject, List<Info> infos)
        {
            this.serializedObject = serializedObject;
            this.infos = infos;
            this.index = infos.Count - 1;
        }

        public void SetValue(object value, bool runtimeConvert = false)
        {
            var p = parent.value;
            if (p is null) throw new("parent value is null");

            if (isElement)
            {
                if (p is Array arr)
                {
                    arr.SetValue(value, index);
                }
                else if (p is IList lst)
                {
                    lst[index] = value;
                }
                else
                {
                    throw new($"unknown array-like type of parent {p.GetType()}");
                }
            }
            else
            {
                if (runtimeConvert)
                {
                    p.SetMemberValue(fieldInfo.Name, value);
                }
                else
                {
                    fieldInfo.SetValue(p, value);
                }
            }
        }

        private Info GetInfo()
        {
            if (!IsValid)
            {
                throw new("invalid PropertyDesc, check null first.");
            }

            return infos[index];
        }

        /// <summary>
        /// Create a new query branch to the relative property path.
        /// </summary>
        /// <param name="relativePropertyPath"></param>
        /// <returns></returns>
        public PropertyDesc Find(string relativePropertyPath)
        {
            var info = GetInfo();
            var infos = EditorExtensions.CreateDescInfoFromPath(info.value, relativePropertyPath);
            var newInfos = new List<Info>();
            newInfos.AddRange(infos.Take(index));
            newInfos.AddRange(infos);
            return new(serializedObject, newInfos);
        }

        public static implicit operator bool(PropertyDesc desc)
        {
            return desc.IsValid;
        }

        public Enumerator GetEnumerator() => new(this);

        public ref struct Enumerator //: IEnumerator<PropertyDesc>
        {
            private PropertyDesc desc;
            private PropertyDesc rawDesc;

            public PropertyDesc Current => desc;

            internal Enumerator(PropertyDesc desc)
            {
                this.rawDesc =
                this.desc = desc;
            }
            public bool MoveNext()
            {
                desc = desc.parent;
                return desc;
            }

            public void Reset()
            {
                desc = rawDesc;
            }

            public void Dispose()
            {
            }
        }
    }

    public static class EditorExtensions
    {
        public static bool IsValid(this SerializedObject serializedObject)
        {
            if (serializedObject is null) return false;

            return serializedObject.GetMemberValue<IntPtr>("m_NativeObjectPtr") != IntPtr.Zero
                && serializedObject.GetMemberValue<bool>("isValid");
        }

        public static bool IsValid(this SerializedProperty serializedProperty)
        {
            var so = serializedProperty?.serializedObject;
            if (so is null) return false;

            if (!so.IsValid()) return false;

            return so.targetObject && serializedProperty.GetMemberValue<bool>("isValid");
        }

        public static SerializedProperty GetParent(this SerializedProperty prop)
        {
            if (prop.propertyPath.EndsWith("]"))
            {
                var i = prop.propertyPath.LastIndexOf(".Array.data[");
                return prop.serializedObject.FindProperty(prop.propertyPath[..i]);
            }
            else
            {
                var i = prop.propertyPath.LastIndexOf(".");
                if (i == -1)
                {
                    return null;
                }
                else
                {
                    return prop.serializedObject.FindProperty(prop.propertyPath[..i]);
                }
            }
        }

        internal static List<PropertyDesc.Info> CreateDescInfoFromPath(object obj, string relativePropertyPath)
        {
            var infos = new List<PropertyDesc.Info>();
            var subpathes = relativePropertyPath.Replace(".Array.data[", ".#").Replace("]", "").Split('.');

            var path = "";
            infos.Add(new(false, path, obj, obj?.GetType(), null, 0));

            foreach (var subpath in subpathes)
            {
                if (subpath.StartsWith("#"))
                {
                    var index = int.Parse(subpath[1..]);
                    obj = ResolveSubpath(obj, index, out var propType);
                    path += $".Array.data[{index}]";
                    infos.Add(new(true, path, obj, propType, null, index));
                }
                else
                {
                    obj = ResolveSubpath(obj, subpath, out var fieldInfo);
                    if (!string.IsNullOrEmpty(path)) path += ".";
                    path += subpath;
                    infos.Add(new(false, path, obj, fieldInfo.FieldType, fieldInfo, 0));
                }
            }


            return infos;
        }


        /// <inheritdoc cref="PropertyDesc"/>
        public static PropertyDesc GetPropertyDesc(this SerializedProperty prop)
        {
            if (prop == null) return default;
            if (prop.GetMemberValue<bool>("isValid") == false) return default;

            var serializedObject = prop.serializedObject;
            var obj = serializedObject.targetObject;
            var infos = CreateDescInfoFromPath(obj, prop.propertyPath);

            return new(serializedObject, infos);
        }

        private static object ResolveSubpath(object source, string name, out FieldInfo fieldInfo)
        {
            if (source == null)
            {
                fieldInfo = null;
                return null;
            }

            var type = source.GetType();

            while (type != null)
            {
                var f = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                if (f != null)
                {
                    fieldInfo = f;
                    return f.GetValue(source);
                }

                type = type.BaseType;
            }

            fieldInfo = null;
            return null;
        }

        private static object ResolveSubpath(object arrayLike, int index, out Type propertyType)
        {
            if (arrayLike == null)
            {
                propertyType = null;
                return null;
            }

            var type = arrayLike.GetType();

            if (arrayLike is Array array)
            {
                propertyType = type.GetElementType();
                return array.GetValue(index);
            }

            if (arrayLike is IList list)
            {
                propertyType = null;
                if (type.IsGenericType)
                {
                    propertyType = type.GetGenericArguments()[0];
                }
                else
                {
                    propertyType = null;
                }

                if (0 <= index && index < list.Count)
                {
                    return list[index];
                }
                else
                {
                    return default;
                }
            }

            propertyType = null;
            return null;
        }

    }
}
