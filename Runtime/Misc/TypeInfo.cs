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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BBBirder
{
    public partial class TypeInfo
    {
        protected const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        static Dictionary<Type, string> s_keywordMap = new()
        {
            { typeof(bool), "bool" },
            { typeof(byte), "byte" },
            { typeof(sbyte), "sbyte" },
            { typeof(char), "char" },
            { typeof(decimal), "decimal" },
            { typeof(double), "double" },
            { typeof(float), "float" },
            { typeof(int), "int" },
            { typeof(uint), "uint" },
            { typeof(long), "long" },
            { typeof(ulong), "ulong" },
            { typeof(object), "object" },
            { typeof(short), "short" },
            { typeof(ushort), "ushort" },
            { typeof(string), "string" },
            { typeof(void), "void" }
        };

        internal static int s_id;
        protected static ConcurrentDictionary<Type, TypeInfo> s_typeInfos = new();
        public static TypeInfo Get<T>() => TypeInfo<T>.Info;
        public static TypeInfo Get(Type type)
        {
            if (!s_typeInfos.ContainsKey(type))
            {
                RuntimeHelpers.RunClassConstructor(typeof(TypeInfo<>).MakeGenericType(type).TypeHandle);
            }

            return s_typeInfos[type];
        }

        public readonly int Id;
        public readonly string shortName;
        public readonly string shortFullName;
        public readonly string shortAQName;
        public readonly bool IsGCFreeType;
        public readonly int Size;
        public readonly int[] referencesMap;

        // type is value type, circular is not possible
        static void CollectOffsets(int bs, Type type, List<int> results)
        {
            foreach (var f in type.GetFields(InstanceFlags))
            {
                if (Get(f.FieldType).IsGCFreeType) continue;

                if (f.FieldType.IsValueType)
                {
                    CollectOffsets(MemberAccessHelper.GetFieldOffet(f), f.FieldType, results);
                }
                else
                {
                    results.Add(MemberAccessHelper.GetFieldOffet(f));
                }
            }
        }

        internal TypeInfo(Type type, int id, bool isGcFreeType, int size)
        {
            this.Id = id;
            this.IsGCFreeType = isGcFreeType;
            this.Size = size;
            if (type.IsValueType && !isGcFreeType)
            {
                using (CollectionPool.Get<List<int>>(out var offsets))
                {
                    CollectOffsets(0, type, offsets);
                    this.referencesMap = offsets.ToArray();
                }
            }

            if (s_keywordMap.TryGetValue(type, out var name))
            {
                this.shortName =
                this.shortFullName =
                this.shortAQName = name;
            }
            else
            {
                this.shortName = type.Name;
                this.shortFullName = type.FullName;
                this.shortAQName = type.Assembly == typeof(void).Assembly
                    ? type.FullName
                    : type.AssemblyQualifiedName;
            }
        }

    }

    public sealed class TypeInfo<T> : TypeInfo
    {
        public static new readonly int Id;
        public static readonly TypeInfo Info;
        unsafe static TypeInfo()
        {
            s_typeInfos[typeof(T)] = Info = new(typeof(T),
                Id = Interlocked.Increment(ref s_id),
                !RuntimeHelpers.IsReferenceOrContainsReferences<T>(),
                Unsafe.SizeOf<T>());
        }

        internal TypeInfo(Type type, int id, bool isGcFreeType, int size) : base(type, id, isGcFreeType, size)
        {
        }
    }
}
