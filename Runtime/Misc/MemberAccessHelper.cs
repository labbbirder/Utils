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
using Unity.Collections.LowLevel.Unsafe;

namespace BBBirder
{
    /// <summary>
    /// Provide better member(instance fields and properties) accesors, which are faster than reflection approach and produce no gc.
    /// <br/>
    /// If expected type is not equivalent to actual type, an efficient conversion will be performed.
    /// </summary>
    public static class MemberAccessHelper
    {
        // TODO: Is Buffer.MemoryCopy performs a word-size step copy in all .Net version?
        const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        const BindingFlags HelperFlags = BindingFlags.Static | BindingFlags.NonPublic;

        static ConcurrentDictionary<(Type, string, Type), Delegate> s_convertGetters = new();
        static ConcurrentDictionary<(Type, string, Type), Delegate> s_convertSetters = new();

        static MethodInfo s_GetPropertyValueWithConvertHelper;
        static Func<object, TExpect> GetPropertyValueWithConvertHelper<TOwner, TActual, TExpect>(PropertyInfo propertyInfo)
        {
            var getter = propertyInfo.GetGetMethod(true).CreateDelegate(typeof(Func<TOwner, TActual>)) as Func<TOwner, TActual>;
            if (typeof(TActual) == typeof(TExpect))
            {
                return owner =>
                {
                    var value = getter((TOwner)owner);
                    return Unsafe.As<TActual, TExpect>(ref value);
                };
            }
            else
            {
                return (owner) =>
                {
                    var value = getter((TOwner)owner);
                    return RuntimeConverter.Convert<TActual, TExpect>(value);
                };
            }
        }

        static MethodInfo s_SetPropertyValueWithConvertHelper;
        static Action<object, TExpect> SetPropertyValueWithConvertHelper<TOwner, TActual, TExpect>(PropertyInfo propertyInfo)
        {
            var setter = propertyInfo.GetSetMethod(true).CreateDelegate(typeof(Action<TOwner, TActual>)) as Action<TOwner, TActual>;
            if (typeof(TActual) == typeof(TExpect))
            {
                return (owner, value) =>
                {
                    setter((TOwner)owner, Unsafe.As<TExpect, TActual>(ref value));
                };
            }
            else
            {
                return (owner, value) =>
                {
                    setter((TOwner)owner, RuntimeConverter.Convert<TExpect, TActual>(value));
                };
            }
        }

        static MethodInfo s_GetFieldValueWithConvertHelper;
        static Func<object, TExpect> GetFieldValueWithConvertHelper<TActual, TExpect>(FieldInfo fieldInfo)
        {
            if (typeof(TActual) == typeof(TExpect))
            {
                return (owner) =>
                {
                    var value = (TActual)fieldInfo.GetValue(owner);
                    return Unsafe.As<TActual, TExpect>(ref value);
                };
            }
            else
            {
                return (owner) =>
                {
                    var value = (TActual)fieldInfo.GetValue(owner);
                    return RuntimeConverter.Convert<TActual, TExpect>(value);
                };
            }
        }

        static MethodInfo s_SetFieldValueWithConvertHelper;
        static Action<object, TExpect> SetFieldValueWithConvertHelper<TActual, TExpect>(FieldInfo fieldInfo)
        {
            if (typeof(TActual) == typeof(TExpect))
            {
                return (owner, value) =>
                {
                    fieldInfo.SetValue(owner, Unsafe.As<TExpect, TActual>(ref value));
                };
            }
            else
            {
                return (owner, value) =>
                {
                    fieldInfo.SetValue(owner, RuntimeConverter.Convert<TExpect, TActual>(value));
                };
            }
        }

        static MethodInfo s_GetGCFreeFieldValueWithConvertHelper;
        static unsafe Func<object, TExpect> GetGCFreeFieldValueWithConvertHelper<TActual, TExpect>(FieldInfo fieldInfo, TypeInfo actualInfo) where TActual : unmanaged
        {
            var offset = GetFieldOffet(fieldInfo);
            if (typeof(TActual) == typeof(TExpect))
            {
                return (owner) =>
                {
                    var ptrObj = (byte*)UnsafeUtility.PinGCObjectAndGetAddress(owner, out var gcHandle);
                    // TActual result = default; // stored in thread stack (already fixed)
                    // Buffer.MemoryCopy(ptrObj + offset, &result, actualInfo.Size, actualInfo.Size);
                    try
                    {
                        TActual result = Unsafe.AsRef<TActual>(ptrObj + offset);
                        GC.KeepAlive(owner);
                        return Unsafe.As<TActual, TExpect>(ref result);
                    }
                    finally
                    {
                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                };
            }
            else
            {
                return (owner) =>
                {
                    var ptrObj = (byte*)UnsafeUtility.PinGCObjectAndGetAddress(owner, out var gcHandle);
                    // TActual result = default; // stored in thread stack (already fixed)
                    // Buffer.MemoryCopy(ptrObj + offset, &result, actualInfo.Size, actualInfo.Size);
                    try
                    {
                        TActual result = Unsafe.AsRef<TActual>(ptrObj + offset);

                        GC.KeepAlive(owner);
                        return RuntimeConverter.Convert<TActual, TExpect>(result);
                    }
                    finally
                    {
                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                };
            }
        }

        static MethodInfo s_SetGCFreeFieldValueWithConvertHelper;
        static unsafe Action<object, TExpect> SetGCFreeFieldValueWithConvertHelper<TActual, TExpect>(FieldInfo fieldInfo, TypeInfo actualInfo) where TActual : unmanaged
        {
            var offset = GetFieldOffet(fieldInfo);
            if (typeof(TActual) == typeof(TExpect))
            {
                return (owner, value) =>
                {
                    var ptrObj = (byte*)UnsafeUtility.PinGCObjectAndGetAddress(owner, out var gcHandle);
                    try
                    {
                        var ptrValue = Unsafe.AsPointer(ref value); // stored in thread stack (already fixed)
                        Buffer.MemoryCopy(ptrValue, ptrObj + offset, actualInfo.Size, actualInfo.Size);

                        GC.KeepAlive(owner);
                    }
                    finally
                    {
                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                };
            }
            else
            {
                return (owner, value) =>
                {
                    var ptrObj = (byte*)UnsafeUtility.PinGCObjectAndGetAddress(owner, out var gcHandle);
                    try
                    {
                        var result = RuntimeConverter.Convert<TExpect, TActual>(value); // stored in thread stack (already fixed)
                        Buffer.MemoryCopy(&result, ptrObj + offset, actualInfo.Size, actualInfo.Size);

                        GC.KeepAlive(owner);
                    }
                    finally
                    {
                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                };
            }
        }

        static MethodInfo s_GetGCStructFieldValueWithConvertHelper;
        static unsafe Func<object, TExpect> GetGCStructFieldValueWithConvertHelper<TOwner, TActual, TExpect>(FieldInfo fieldInfo, TypeInfo actualInfo) where TActual : struct
        {
            var offset = GetFieldOffet(fieldInfo);
            var subHandles = new ulong[actualInfo.referencesMap.Length];
            if (typeof(TActual) == typeof(TExpect))
            {
                return (owner) =>
                {
                    // owner should not be marked as garbage by gc, so it is safe to deal with tri-color.
                    var ptrObj = (byte*)UnsafeUtility.PinGCObjectAndGetAddress(owner, out var gcHandle);
                    for (int i = 0; i < actualInfo.referencesMap.Length; i++)
                    {
                        var subOffset = actualInfo.referencesMap[i];
                        var subobj = Unsafe.AsRef<object>(ptrObj + offset + subOffset);
                        if (subobj is null)
                        {
                            subHandles[i] = 0;
                        }
                        else
                        {
                            UnsafeUtility.PinGCObjectAndGetAddress(subobj, out var subGCHandle);
                            subHandles[i] = subGCHandle;
                        }
                    }

                    try
                    {
                        TActual result = Unsafe.AsRef<TActual>(ptrObj + offset);
                        GC.KeepAlive(owner);
                        return Unsafe.As<TActual, TExpect>(ref result);
                    }
                    finally
                    {
                        for (int i = 0; i < subHandles.Length; i++)
                        {
                            ref var subHandle = ref subHandles[i];
                            if (subHandle != 0)
                            {
                                UnsafeUtility.ReleaseGCObject(subHandle);
                                subHandle = 0;
                            }
                        }

                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                };
            }
            else
            {
                return (owner) =>
                {
                    var ptrObj = (byte*)UnsafeUtility.PinGCObjectAndGetAddress(owner, out var gcHandle);
                    for (int i = 0; i < actualInfo.referencesMap.Length; i++)
                    {
                        var subOffset = actualInfo.referencesMap[i];
                        var subobj = Unsafe.AsRef<object>(ptrObj + offset + subOffset);
                        if (subobj is null)
                        {
                            subHandles[i] = 0;
                        }
                        else
                        {
                            UnsafeUtility.PinGCObjectAndGetAddress(subobj, out var subGCHandle);
                            subHandles[i] = subGCHandle;
                        }
                    }

                    try
                    {
                        TActual result = Unsafe.AsRef<TActual>(ptrObj + offset);

                        GC.KeepAlive(owner);
                        return RuntimeConverter.Convert<TActual, TExpect>(result);
                    }
                    finally
                    {
                        for (int i = 0; i < subHandles.Length; i++)
                        {
                            ref var subHandle = ref subHandles[i];
                            if (subHandle != 0)
                            {
                                UnsafeUtility.ReleaseGCObject(subHandle);
                                subHandle = 0;
                            }
                        }

                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                };
            }
        }

        static MethodInfo s_SetGCStructFieldValueWithConvertHelper;
        static unsafe Action<object, TExpect> SetGCStructFieldValueWithConvertHelper<TOwner, TActual, TExpect>(FieldInfo fieldInfo, TypeInfo actualInfo) where TActual : struct
        {
            var offset = GetFieldOffet(fieldInfo);
            var subHandles = new ulong[actualInfo.referencesMap.Length];

            if (typeof(TActual) == typeof(TExpect))
            {
                return (owner, value) =>
                {
                    var ptrObj = (byte*)UnsafeUtility.PinGCObjectAndGetAddress(owner, out var gcHandle);
                    var ptrValue = (byte*)Unsafe.AsPointer(ref value); // stored in thread stack (already fixed)

                    for (int i = 0; i < actualInfo.referencesMap.Length; i++)
                    {
                        var subOffset = actualInfo.referencesMap[i];
                        var subobj = Unsafe.AsRef<object>(ptrValue + subOffset);
                        if (subobj is null)
                        {
                            subHandles[i] = 0;
                        }
                        else
                        {
                            UnsafeUtility.PinGCObjectAndGetAddress(subobj, out var subGCHandle);
                            subHandles[i] = subGCHandle;
                        }
                    }

                    try
                    {
                        Buffer.MemoryCopy(ptrValue, ptrObj + offset, actualInfo.Size, actualInfo.Size);
                        GC.KeepAlive(owner);
                    }
                    finally
                    {
                        for (int i = 0; i < subHandles.Length; i++)
                        {
                            ref var subHandle = ref subHandles[i];
                            if (subHandle != 0)
                            {
                                UnsafeUtility.ReleaseGCObject(subHandle);
                                subHandle = 0;
                            }
                        }

                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                };
            }
            else
            {
                return (owner, value) =>
                {
                    var ptrObj = (byte*)UnsafeUtility.PinGCObjectAndGetAddress(owner, out var gcHandle);
                    try
                    {
                        var result = RuntimeConverter.Convert<TExpect, TActual>(value);
                        var ptrValue = (byte*)Unsafe.AsPointer(ref value); // stored in thread stack (already fixed)

                        for (int i = 0; i < actualInfo.referencesMap.Length; i++)
                        {
                            var subOffset = actualInfo.referencesMap[i];
                            var subobj = Unsafe.AsRef<object>(ptrValue + subOffset);
                            if (subobj is null)
                            {
                                subHandles[i] = 0;
                            }
                            else
                            {
                                UnsafeUtility.PinGCObjectAndGetAddress(subobj, out var subGCHandle);
                                subHandles[i] = subGCHandle;
                            }
                        }

                        try
                        {
                            Buffer.MemoryCopy(ptrValue, ptrObj + offset, actualInfo.Size, actualInfo.Size);
                            GC.KeepAlive(owner);
                        }
                        finally
                        {
                            for (int i = 0; i < subHandles.Length; i++)
                            {
                                ref var subHandle = ref subHandles[i];
                                if (subHandle != 0)
                                {
                                    UnsafeUtility.ReleaseGCObject(subHandle);
                                    subHandle = 0;
                                }
                            }
                        }
                    }
                    finally
                    {
                        UnsafeUtility.ReleaseGCObject(gcHandle);
                    }
                };
            }
        }

        internal static unsafe int GetFieldOffet(FieldInfo fieldInfo)
        {
            return UnsafeUtility.GetFieldOffset(fieldInfo);
            /*
            Unity has exposed this helper method from mono runtime.

            NOTE: Mono runtime has a different object memory layout from the one in dotnet. If we
            are attempting to scan memory to locate field, we can still ignore a word size(nint) of bytes
            when it is a reference type, and no offset when it is a value type.

            # What can we do without this exposed method?

            If we are in JIT execution environment, we can create dynamic method, otherwise, in AOT
            for i.e., IL2CPP, we should try to expose inner method from clr by a cpp file.
            */
        }

        static Func<object, TExpect> CreateFieldGetter<TExpect>(FieldInfo fieldInfo)
        {
            var memberType = fieldInfo.FieldType;
            var info = TypeInfo.Get(memberType);
            if (info.IsGCFreeType)
            {
                s_GetGCFreeFieldValueWithConvertHelper ??= typeof(MemberAccessHelper)
                    .GetMethod(nameof(GetGCFreeFieldValueWithConvertHelper), HelperFlags);
                return s_GetGCFreeFieldValueWithConvertHelper
                    .MakeGenericMethod(memberType, typeof(TExpect))
                    .Invoke(null, new object[] { fieldInfo, info }) as Func<object, TExpect>;
            }
            else if (memberType.IsValueType)
            {
                s_GetGCStructFieldValueWithConvertHelper ??= typeof(MemberAccessHelper)
                    .GetMethod(nameof(GetGCStructFieldValueWithConvertHelper), HelperFlags);

                return s_GetGCStructFieldValueWithConvertHelper
                    .MakeGenericMethod(fieldInfo.DeclaringType, memberType, typeof(TExpect))
                    .Invoke(null, new object[] { fieldInfo, info }) as Func<object, TExpect>;
            }
            else // IsReferenceType
            {
                s_GetFieldValueWithConvertHelper ??= typeof(MemberAccessHelper)
                    .GetMethod(nameof(GetFieldValueWithConvertHelper), HelperFlags);

                return s_GetFieldValueWithConvertHelper
                    .MakeGenericMethod(memberType, typeof(TExpect))
                    .Invoke(null, new object[] { fieldInfo }) as Func<object, TExpect>;
            }
        }

        static Action<object, TExpect> CreateFieldSetter<TExpect>(FieldInfo fieldInfo)
        {
            var memberType = fieldInfo.FieldType;
            var info = TypeInfo.Get(memberType);
            if (info.IsGCFreeType)
            {
                s_SetGCFreeFieldValueWithConvertHelper ??= typeof(MemberAccessHelper)
                    .GetMethod(nameof(SetGCFreeFieldValueWithConvertHelper), HelperFlags);
                return s_SetGCFreeFieldValueWithConvertHelper
                    .MakeGenericMethod(memberType, typeof(TExpect))
                    .Invoke(null, new object[] { fieldInfo, info }) as Action<object, TExpect>;
            }
            else if (memberType.IsValueType)
            {
                s_SetGCStructFieldValueWithConvertHelper ??= typeof(MemberAccessHelper)
                    .GetMethod(nameof(SetGCStructFieldValueWithConvertHelper), HelperFlags);

                return s_SetGCStructFieldValueWithConvertHelper
                    .MakeGenericMethod(fieldInfo.DeclaringType, memberType, typeof(TExpect))
                    .Invoke(null, new object[] { fieldInfo, info }) as Action<object, TExpect>;
            }
            else // IsReferenceType
            {
                s_SetFieldValueWithConvertHelper ??= typeof(MemberAccessHelper)
                    .GetMethod(nameof(SetFieldValueWithConvertHelper), HelperFlags);

                return s_SetFieldValueWithConvertHelper
                    .MakeGenericMethod(memberType, typeof(TExpect))
                    .Invoke(null, new object[] { fieldInfo }) as Action<object, TExpect>;
            }
        }

        static Func<object, TExpect> CreatePropertyGetter<TExpect>(PropertyInfo propertyInfo)
        {
            var memberType = propertyInfo.PropertyType;
            var info = TypeInfo.Get(memberType);
            s_GetPropertyValueWithConvertHelper ??= typeof(MemberAccessHelper)
                .GetMethod(nameof(GetPropertyValueWithConvertHelper), HelperFlags);
            return s_GetPropertyValueWithConvertHelper
                .MakeGenericMethod(propertyInfo.DeclaringType, memberType, typeof(TExpect))
                .Invoke(null, new object[] { propertyInfo }) as Func<object, TExpect>;
        }

        static Action<object, TExpect> CreatePropertySetter<TExpect>(PropertyInfo propertyInfo)
        {
            var memberType = propertyInfo.PropertyType;
            var info = TypeInfo.Get(memberType);
            s_SetPropertyValueWithConvertHelper ??= typeof(MemberAccessHelper)
                .GetMethod(nameof(SetPropertyValueWithConvertHelper), HelperFlags);
            return s_SetPropertyValueWithConvertHelper
                .MakeGenericMethod(propertyInfo.DeclaringType, memberType, typeof(TExpect))
                .Invoke(null, new object[] { propertyInfo }) as Action<object, TExpect>;
        }

        static MemberInfo GetMemberByProperOrder(Type type, string memberName)
        {
            const BindingFlags PublicInstances = InstanceFlags ^ BindingFlags.NonPublic;
            const BindingFlags PrivateInstances = InstanceFlags ^ BindingFlags.Public;

            for (var baseType = type; baseType != null; baseType = baseType.BaseType)
            {
                if (baseType.GetField(memberName, PublicInstances) is { } field)
                {
                    return field;
                }
                else if (baseType.GetProperty(memberName, PublicInstances) is { } property)
                {
                    return property;
                }
            }

            for (var baseType = type; baseType != null; baseType = baseType.BaseType)
            {
                if (baseType.GetField(memberName, PrivateInstances) is { } field)
                {
                    return field;
                }
                else if (baseType.GetProperty(memberName, PrivateInstances) is { } property)
                {
                    return property;
                }
            }

            return null;
        }

        ///<inheritdoc cref="MemberAccessHelper"/>
        public static Func<object, TExpect> GetMemberGetter<TExpect>(this Type type, string memberName)
        {
            var key = (type, memberName, typeof(TExpect));
            if (!s_convertGetters.TryGetValue(key, out var getter))
            {
                s_convertGetters[key] = getter = GetMemberByProperOrder(type, memberName) switch
                {
                    FieldInfo fieldInfo => CreateFieldGetter<TExpect>(fieldInfo),
                    PropertyInfo propertyInfo => CreatePropertyGetter<TExpect>(propertyInfo),
                    _ => null
                };
            }

            return getter as Func<object, TExpect>;
        }

        ///<inheritdoc cref="MemberAccessHelper"/>
        public static Action<object, TExpect> GetMemberSetter<TExpect>(this Type type, string memberName)
        {
            var key = (type, memberName, typeof(TExpect));
            if (!s_convertSetters.TryGetValue(key, out var setter))
            {
                setter = null;

                s_convertSetters[key] = setter = GetMemberByProperOrder(type, memberName) switch
                {
                    FieldInfo fieldInfo => CreateFieldSetter<TExpect>(fieldInfo),
                    PropertyInfo propertyInfo => CreatePropertySetter<TExpect>(propertyInfo),
                    _ => null
                };
            }

            return setter as Action<object, TExpect>;
        }

        ///<inheritdoc cref="MemberAccessHelper"/>
        public static TExpect GetMemberValue<TExpect>(this object obj, string memberName, TExpect defaultValue = default)
        {
            if (obj is null)
            {
                throw new ArgumentNullException("obj");
            }

            var getter = GetMemberGetter<TExpect>(obj.GetType(), memberName);
            if (getter == null)
            {
                return defaultValue;
            }
            else
            {
                return getter.Invoke(obj);
            }
        }

        ///<inheritdoc cref="MemberAccessHelper"/>
        public static object GetMemberValue(this object obj, string memberName, object defaultValue = default)
        {
            return GetMemberValue<object>(obj, memberName, defaultValue);
        }

        ///<inheritdoc cref="MemberAccessHelper"/>
        public static void SetMemberValue<TExpect>(this object obj, string memberName, TExpect value)
        {
            if (obj is null)
            {
                throw new ArgumentNullException("obj");
            }

            var setter = GetMemberSetter<TExpect>(obj.GetType(), memberName);
            if (setter == null)
            {
                throw new InvalidOperationException($"No member named {memberName} in object of type {obj.GetType()}");
            }
            else
            {
                setter.Invoke(obj, value);
            }
        }

        ///<inheritdoc cref="MemberAccessHelper"/>
        public static bool TrySetMemberValue<TExpect>(this object obj, string memberName, TExpect value)
        {
            if (obj is null)
            {
                throw new ArgumentNullException("obj");
            }

            var setter = GetMemberSetter<TExpect>(obj.GetType(), memberName);
            if (setter == null)
            {
                return false;
            }
            else
            {
                setter.Invoke(obj, value);
                return true;
            }
        }
    }
}
