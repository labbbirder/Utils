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
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BBBirder
{
    /// <summary>
    /// Helper to convert type at runtime
    /// </summary>
    public static class RuntimeConverter
    {
        private delegate bool ObjectCaster_1<TTo>(object source, out TTo target);
        private delegate bool ObjectCaster_0(object source, Type targetType, out object target);

        const BindingFlags HelperFlags = BindingFlags.Static | BindingFlags.NonPublic;

        private static MethodInfo s_miCastHelper_1;
        private static MethodInfo s_miCastHelper_0;
        private static MethodInfo s_miCreateConversion;

        private static Dictionary<ulong, int> s_conversionPriorities = new();
        private static Dictionary<ulong, Delegate> s_conversions = new();

        // generic instance methods of TryCastImpl<,>
        private static readonly Dictionary<ulong, Delegate> finalCasters_1 = new();
        private static readonly Dictionary<ulong, ObjectCaster_0> finalCasters_0 = new();

        private static readonly HashSet<ulong> disallowedCasters = new();

        static RuntimeConverter()
        {
            s_miCastHelper_0 = typeof(RuntimeConverter).GetMethod(nameof(ConvertHelper_0), HelperFlags);
            s_miCastHelper_1 = typeof(RuntimeConverter).GetMethod(nameof(ConvertHelper_1), HelperFlags);
            s_miCreateConversion = typeof(RuntimeConverter).GetMethod(nameof(CreateConversion), HelperFlags);

            RegisterConversion<char, bool>((v) => v != 0);
            RegisterConversion<char, byte>((v) => (byte)v);
            RegisterConversion<char, sbyte>((v) => (sbyte)v);
            RegisterConversion<char, short>((v) => (short)v);
            RegisterConversion<char, ushort>((v) => (ushort)v);
            RegisterConversion<char, int>((v) => (int)v);
            RegisterConversion<char, uint>((v) => (uint)v);
            RegisterConversion<char, long>((v) => (long)v);
            RegisterConversion<char, ulong>((v) => (ulong)v);
            RegisterConversion<char, decimal>((v) => (decimal)v);

            RegisterConversion<byte, bool>((v) => v != 0);
            RegisterConversion<byte, char>((v) => (char)v);
            RegisterConversion<byte, sbyte>((v) => (sbyte)v);
            RegisterConversion<byte, short>((v) => (short)v);
            RegisterConversion<byte, ushort>((v) => (ushort)v);
            RegisterConversion<byte, int>((v) => (int)v);
            RegisterConversion<byte, uint>((v) => (uint)v);
            RegisterConversion<byte, long>((v) => (long)v);
            RegisterConversion<byte, ulong>((v) => (ulong)v);
            RegisterConversion<byte, double>((v) => (double)v);
            RegisterConversion<byte, float>((v) => (float)v);
            RegisterConversion<byte, decimal>((v) => (decimal)v);

            RegisterConversion<sbyte, bool>((v) => v != 0);
            RegisterConversion<sbyte, char>((v) => (char)v);
            RegisterConversion<sbyte, byte>((v) => (byte)v);
            RegisterConversion<sbyte, short>((v) => (short)v);
            RegisterConversion<sbyte, ushort>((v) => (ushort)v);
            RegisterConversion<sbyte, int>((v) => (int)v);
            RegisterConversion<sbyte, uint>((v) => (uint)v);
            RegisterConversion<sbyte, long>((v) => (long)v);
            RegisterConversion<sbyte, ulong>((v) => (ulong)v);
            RegisterConversion<sbyte, double>((v) => (double)v);
            RegisterConversion<sbyte, float>((v) => (float)v);
            RegisterConversion<sbyte, decimal>((v) => (decimal)v);

            RegisterConversion<short, bool>((v) => v != 0);
            RegisterConversion<short, char>((v) => (char)v);
            RegisterConversion<short, byte>((v) => (byte)v);
            RegisterConversion<short, sbyte>((v) => (sbyte)v);
            RegisterConversion<short, ushort>((v) => (ushort)v);
            RegisterConversion<short, int>((v) => (int)v);
            RegisterConversion<short, uint>((v) => (uint)v);
            RegisterConversion<short, long>((v) => (long)v);
            RegisterConversion<short, ulong>((v) => (ulong)v);
            RegisterConversion<short, double>((v) => (double)v);
            RegisterConversion<short, float>((v) => (float)v);
            RegisterConversion<short, decimal>((v) => (decimal)v);

            RegisterConversion<ushort, bool>((v) => v != 0);
            RegisterConversion<ushort, char>((v) => (char)v);
            RegisterConversion<ushort, byte>((v) => (byte)v);
            RegisterConversion<ushort, sbyte>((v) => (sbyte)v);
            RegisterConversion<ushort, short>((v) => (short)v);
            RegisterConversion<ushort, int>((v) => (int)v);
            RegisterConversion<ushort, uint>((v) => (uint)v);
            RegisterConversion<ushort, long>((v) => (long)v);
            RegisterConversion<ushort, ulong>((v) => (ulong)v);
            RegisterConversion<ushort, double>((v) => (double)v);
            RegisterConversion<ushort, float>((v) => (float)v);
            RegisterConversion<ushort, decimal>((v) => (decimal)v);

            RegisterConversion<int, bool>((v) => v != 0);
            RegisterConversion<int, char>((v) => (char)v);
            RegisterConversion<int, byte>((v) => (byte)v);
            RegisterConversion<int, sbyte>((v) => (sbyte)v);
            RegisterConversion<int, short>((v) => (short)v);
            RegisterConversion<int, ushort>((v) => (ushort)v);
            RegisterConversion<int, uint>((v) => (uint)v);
            RegisterConversion<int, long>((v) => (long)v);
            RegisterConversion<int, ulong>((v) => (ulong)v);
            RegisterConversion<int, double>((v) => (double)v);
            RegisterConversion<int, float>((v) => (float)v);
            RegisterConversion<int, decimal>((v) => (decimal)v);

            RegisterConversion<uint, bool>((v) => v != 0);
            RegisterConversion<uint, char>((v) => (char)v);
            RegisterConversion<uint, byte>((v) => (byte)v);
            RegisterConversion<uint, sbyte>((v) => (sbyte)v);
            RegisterConversion<uint, short>((v) => (short)v);
            RegisterConversion<uint, ushort>((v) => (ushort)v);
            RegisterConversion<uint, int>((v) => (int)v);
            RegisterConversion<uint, long>((v) => (long)v);
            RegisterConversion<uint, ulong>((v) => (ulong)v);
            RegisterConversion<uint, double>((v) => (double)v);
            RegisterConversion<uint, float>((v) => (float)v);
            RegisterConversion<uint, decimal>((v) => (decimal)v);

            RegisterConversion<long, bool>((v) => v != 0);
            RegisterConversion<long, char>((v) => (char)v);
            RegisterConversion<long, byte>((v) => (byte)v);
            RegisterConversion<long, sbyte>((v) => (sbyte)v);
            RegisterConversion<long, short>((v) => (short)v);
            RegisterConversion<long, ushort>((v) => (ushort)v);
            RegisterConversion<long, int>((v) => (int)v);
            RegisterConversion<long, uint>((v) => (uint)v);
            RegisterConversion<long, ulong>((v) => (ulong)v);
            RegisterConversion<long, double>((v) => (double)v);
            RegisterConversion<long, float>((v) => (float)v);
            RegisterConversion<long, decimal>((v) => (decimal)v);

            RegisterConversion<ulong, bool>((v) => v != 0);
            RegisterConversion<ulong, char>((v) => (char)v);
            RegisterConversion<ulong, byte>((v) => (byte)v);
            RegisterConversion<ulong, sbyte>((v) => (sbyte)v);
            RegisterConversion<ulong, short>((v) => (short)v);
            RegisterConversion<ulong, ushort>((v) => (ushort)v);
            RegisterConversion<ulong, int>((v) => (int)v);
            RegisterConversion<ulong, uint>((v) => (uint)v);
            RegisterConversion<ulong, long>((v) => (long)v);
            RegisterConversion<ulong, double>((v) => (double)v);
            RegisterConversion<ulong, float>((v) => (float)v);
            RegisterConversion<ulong, decimal>((v) => (decimal)v);

            RegisterConversion<float, bool>((v) => v != 0);
            RegisterConversion<float, char>((v) => (char)v);
            RegisterConversion<float, byte>((v) => (byte)v);
            RegisterConversion<float, sbyte>((v) => (sbyte)v);
            RegisterConversion<float, short>((v) => (short)v);
            RegisterConversion<float, ushort>((v) => (ushort)v);
            RegisterConversion<float, int>((v) => (int)v);
            RegisterConversion<float, uint>((v) => (uint)v);
            RegisterConversion<float, long>((v) => (long)v);
            RegisterConversion<float, ulong>((v) => (ulong)v);
            RegisterConversion<float, double>((v) => (double)v);
            RegisterConversion<float, decimal>((v) => (decimal)v);

            RegisterConversion<double, bool>((v) => v != 0);
            RegisterConversion<double, char>((v) => (char)v);
            RegisterConversion<double, byte>((v) => (byte)v);
            RegisterConversion<double, sbyte>((v) => (sbyte)v);
            RegisterConversion<double, short>((v) => (short)v);
            RegisterConversion<double, ushort>((v) => (ushort)v);
            RegisterConversion<double, int>((v) => (int)v);
            RegisterConversion<double, uint>((v) => (uint)v);
            RegisterConversion<double, long>((v) => (long)v);
            RegisterConversion<double, ulong>((v) => (ulong)v);
            RegisterConversion<double, float>((v) => (float)v);
            RegisterConversion<double, decimal>((v) => (decimal)v);

            RegisterConversion<decimal, bool>((v) => v != 0);
            RegisterConversion<decimal, char>((v) => (char)v);
            RegisterConversion<decimal, byte>((v) => (byte)v);
            RegisterConversion<decimal, sbyte>((v) => (sbyte)v);
            RegisterConversion<decimal, short>((v) => (short)v);
            RegisterConversion<decimal, ushort>((v) => (ushort)v);
            RegisterConversion<decimal, int>((v) => (int)v);
            RegisterConversion<decimal, uint>((v) => (uint)v);
            RegisterConversion<decimal, long>((v) => (long)v);
            RegisterConversion<decimal, ulong>((v) => (ulong)v);
            RegisterConversion<decimal, float>((v) => (float)v);
            RegisterConversion<decimal, double>((v) => (double)v);

            RegisterConversion<string, bool>((v) => !string.IsNullOrEmpty(v));
            RegisterConversion<string, byte>(byte.Parse);
            RegisterConversion<string, sbyte>(sbyte.Parse);
            RegisterConversion<string, short>(short.Parse);
            RegisterConversion<string, ushort>(ushort.Parse);
            RegisterConversion<string, int>(int.Parse);
            RegisterConversion<string, uint>(uint.Parse);
            RegisterConversion<string, long>(long.Parse);
            RegisterConversion<string, ulong>(ulong.Parse);
            RegisterConversion<string, float>(float.Parse);
            RegisterConversion<string, double>(double.Parse);
            RegisterConversion<string, decimal>(decimal.Parse);

        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        unsafe static ulong GetKey(Type t1, Type t2)
        {
            var id1 = TypeInfo.Get(t1).Id;
            var id2 = TypeInfo.Get(t2).Id;

            return (((ulong)id1) << 32) | (uint)id2;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        unsafe static ulong GetKey<T1, T2>()
        {
            var id1 = TypeInfo<T1>.Id;
            var id2 = TypeInfo<T2>.Id;

            return (((ulong)id1) << 32) | (uint)id2;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        unsafe static ulong GetKey(int id1, int id2)
        {
            return (((ulong)id1) << 32) | (uint)id2;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        unsafe static void GetIdPair(ulong key, out int id1, out int id2)
        {
            int* pair = stackalloc int[2];

            id1 = (int)(key >> 32);
            id2 = (int)(uint)key;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T1"></typeparam>
        /// <typeparam name="T2"></typeparam>
        /// <param name="castFunc"></param>
        /// <param name="priority">smaller first</param>
        public static void RegisterConversion<T1, T2>(Func<T1, T2> castFunc, int priority = 0)
        {
            var key = GetKey<T1, T2>();
            var existingPriority = s_conversionPriorities.GetValueOrDefault(key);
            if (existingPriority >= priority)
            {
                s_conversions[key] = castFunc;
                s_conversionPriorities[key] = priority;
            }
        }

        private static Func<TFrom, TTo> CreateConversion<TFrom, TTo>()
        {
            // search custom conversions

            var conversion = FindCustomConversion(typeof(TFrom), typeof(TTo), typeof(Func<TFrom, TTo>));

            // search reference conversions

            if (conversion == null)
            {
                if (typeof(TFrom).IsSubclassOf(typeof(TTo)))
                {
                    conversion = (Func<TFrom, TTo>)(source =>
                    {
                        return Unsafe.As<TFrom, TTo>(ref source);
                    });
                }
            }

            // search enum conversions

            if (conversion == null)
            {
                if (typeof(TFrom).IsEnum && !typeof(TTo).IsEnum)
                {
                    var secondConversion = GetConversion<long, TTo>();
                    if (secondConversion != null)
                    {
                        conversion = (Func<TFrom, TTo>)(source =>
                        {
                            return secondConversion(EnumToUnderlying(source));
                        });
                    }
                }
                else if (typeof(TFrom).IsEnum && typeof(TTo).IsEnum)
                {
                    conversion = (Func<TFrom, TTo>)(source =>
                    {
                        return UnderlyingToEnum<TTo>(EnumToUnderlying(source));
                    });
                }
                else if (!typeof(TFrom).IsEnum && typeof(TTo).IsEnum)
                {
                    var firstConversion = GetConversion<TFrom, long>();
                    if (firstConversion != null)
                    {
                        conversion = (Func<TFrom, TTo>)(source =>
                        {
                            return UnderlyingToEnum<TTo>(firstConversion(source));
                        });
                    }
                }
            }

            return conversion as Func<TFrom, TTo>;
        }

        private static Func<TFrom, TTo> GetConversion<TFrom, TTo>()
        {
            var key = GetKey<TFrom, TTo>();
            if (!s_conversions.TryGetValue(key, out var conversion))
            {
                s_conversions[key] = conversion = CreateConversion<TFrom, TTo>();
            }

            return conversion as Func<TFrom, TTo>;
        }

        private static Delegate GetConversion(Type tfrom, Type tto)
        {
            var key = GetKey(tfrom, tto);
            if (!s_conversions.TryGetValue(key, out var conversion))
            {
                s_conversions[key] = conversion = s_miCreateConversion.MakeGenericMethod(tfrom, tto).Invoke(null, null) as Delegate;
            }

            return conversion;
        }

        public static long EnumToUnderlying<T>(T enumValue) //where T : Enum
        {
            return Unsafe.SizeOf<T>() switch
            {
                1 => Unsafe.As<T, byte>(ref enumValue),
                2 => Unsafe.As<T, short>(ref enumValue),
                4 => Unsafe.As<T, int>(ref enumValue),
                8 or _ => Unsafe.As<T, long>(ref enumValue),
            };
        }

        public static T UnderlyingToEnum<T>(long value)// where T : Enum
        {
            var i1 = (byte)value;
            var i2 = (short)value;
            var i4 = (int)value;
            return Unsafe.SizeOf<T>() switch
            {
                1 => Unsafe.As<byte, T>(ref i1),
                2 => Unsafe.As<short, T>(ref i2),
                4 => Unsafe.As<int, T>(ref i4),
                8 or _ => Unsafe.As<long, T>(ref value),
            };
        }

        public static void RegisterDisallowedConversion(Type tfrom, Type tto)
        {
            disallowedCasters.Add(GetKey(tfrom, tto));
        }

        public static void RegisterDisallowedConversion<TFrom, TTo>()
        {
            disallowedCasters.Add(GetKey<TFrom, TTo>());
        }

        private static ObjectCaster_1<TTo> ConvertHelper_1<TFrom, TTo>()
        {
            return Impl;
            static bool Impl(object value, out TTo target)
            {
                if (value is TFrom source)
                {
                    return TryConvertImpl(source, out target);
                }
                else
                {
                    throw new("Runtime error");
                }
            }
        }

        private static ObjectCaster_0 ConvertHelper_0<TFrom, TTo>()
        {
            return Impl;
            static bool Impl(object value, Type targetType, out object target)
            {
                if (value is TFrom source)
                {
                    bool success = TryConvertImpl(source, out TTo targetOrigin);
                    target = targetOrigin;
                    return success;
                }
                else
                {
                    throw new("Runtime error");
                }
            }
        }

        private static bool TryConvertImpl<TFrom, TTo>(TFrom source, out TTo target)
        {
            if (TypeInfo<TFrom>.Id == TypeInfo<TTo>.Id)
            {
                target = Unsafe.As<TFrom, TTo>(ref source);
                return true;
            }

            if (disallowedCasters.Contains(GetKey<TFrom, TTo>()))
            {
                target = default;
                return false;
            }

            if (typeof(TTo) == typeof(string))
            {
                var str = source?.ToString();
                target = Unsafe.As<string, TTo>(ref str);
                return true;
            }

            if (typeof(TTo) == typeof(object))
            {
                object obj = source;
                target = Unsafe.As<object, TTo>(ref obj);
                return true;
            }

            var existingConversion = GetConversion<TFrom, TTo>();
            if (existingConversion != null)
            {
                target = existingConversion.Invoke(source);
                return true;
            }

            target = default;
            return false;
        }

        private static Delegate FindCustomConversion(Type tfrom, Type tto, Type conversionType = null)
        {
            const string ExplicitKeyword = "op_Explicit";
            const string ImplicitKeyword = "op_Implicit";
            const BindingFlags Flags = BindingFlags.FlattenHierarchy | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

            // search for exact convertor

            foreach (var method in tfrom.GetMethods(Flags))
            {
                if (method.Name is not (ExplicitKeyword or ImplicitKeyword)) continue;
                if (method.ReturnType != tto) continue;

                var parameters = method.GetParameters();
                if (parameters.Length != 1) continue;
                if (parameters[0].ParameterType != tfrom) continue;

                conversionType ??= typeof(Func<,>).MakeGenericType(tfrom, tto);
                return method.CreateDelegate(conversionType); ;
            }

            foreach (var method in tto.GetMethods(Flags))
            {
                if (method.Name is not (ExplicitKeyword or ImplicitKeyword)) continue;
                if (method.ReturnType != tto) continue;

                var parameters = method.GetParameters();
                if (parameters.Length != 1) continue;
                if (parameters[0].ParameterType != tfrom) continue;

                conversionType ??= typeof(Func<,>).MakeGenericType(tfrom, tto);
                return method.CreateDelegate(conversionType);
            }

            // search for reference convertor

            foreach (var method in tfrom.GetMethods(Flags))
            {
                if (method.Name is not (ExplicitKeyword or ImplicitKeyword)) continue;
                if (!tto.IsAssignableFrom(method.ReturnType)) continue;

                var parameters = method.GetParameters();
                if (parameters.Length != 1) continue;
                if (!parameters[0].ParameterType.IsAssignableFrom(tfrom)) continue;

                conversionType ??= typeof(Func<,>).MakeGenericType(tfrom, tto);
                return method.CreateDelegate(conversionType);
            }

            foreach (var method in tto.GetMethods(Flags))
            {
                if (method.Name is not (ExplicitKeyword or ImplicitKeyword)) continue;
                if (!tto.IsAssignableFrom(method.ReturnType)) continue;

                var parameters = method.GetParameters();
                if (parameters.Length != 1) continue;
                if (!parameters[0].ParameterType.IsAssignableFrom(tfrom)) continue;

                conversionType ??= typeof(Func<,>).MakeGenericType(tfrom, tto);
                return method.CreateDelegate(conversionType);
            }

            return null;
        }

        private static object PrepareCustomConversion<TFrom, TTo>()
        {
            return FindCustomConversion(typeof(TFrom), typeof(TTo), typeof(Func<TFrom, TTo>));
        }

        private static bool TryCustomConvert<TFrom, TTo>(TFrom value, out TTo target)
        {
            var conversion = PrepareCustomConversion<TFrom, TTo>();
            if (conversion is Func<TFrom, TTo> castFunc)
            {
                target = castFunc(value);
                return true;
            }

            target = default;
            return false;
        }

        public static bool TryConvert<TFrom, TTo>(TFrom source, out TTo target)
        {
            if (typeof(TFrom).IsValueType || source is null || source.GetType() == typeof(TFrom))
            {
                return TryConvertImpl(source, out target);
            }
            else
            {
                return TryConvert<TTo>(source, out target);
            }
        }

        public static bool TryConvert<TTo>(object source, out TTo target)
        {
            if (source is null)
            {
                target = default;
                return true;
            }

            var sourceType = source.GetType();
            var id1 = TypeInfo.Get(sourceType).Id;
            var id2 = TypeInfo<TTo>.Id;
            var key = GetKey(id1, id2);
            if (!finalCasters_1.TryGetValue(key, out var caster))
            {
                finalCasters_1[key] = caster = s_miCastHelper_1.MakeGenericMethod(sourceType, typeof(TTo)).Invoke(null, Array.Empty<object>()) as Delegate;
            }

            return (caster as ObjectCaster_1<TTo>).Invoke(source, out target);
        }

        public static bool TryConvert(object source, Type targetType, out object target)
        {
            if (source is null)
            {
                target = default;
                return true;
            }

            var sourceType = source.GetType();

            var id1 = TypeInfo.Get(sourceType).Id;
            var id2 = TypeInfo.Get(targetType).Id;
            var key = GetKey(id1, id2);
            if (!finalCasters_0.TryGetValue(key, out var caster))
            {
                finalCasters_0[key] = caster = s_miCastHelper_0.MakeGenericMethod(sourceType, targetType).Invoke(null, Array.Empty<object>()) as ObjectCaster_0;
            }

            return (caster as ObjectCaster_0).Invoke(source, targetType, out target);
        }

        public static bool CanConvert(Type tfrom, Type tto)
        {
            if (tfrom == tto)
            {
                return true;
            }

            if (disallowedCasters.Contains(GetKey(tfrom, tto)))
            {
                return false;
            }

            if (tto == typeof(string))
            {
                return true;
            }

            if (tto == typeof(object))
            {
                return true;
            }

            // potential conversion

            if (tto.IsSubclassOf(tfrom))
            {
                return true;
            }

            return GetConversion(tfrom, tto) != null;
        }

        public static TTo Convert<TFrom, TTo>(TFrom source)
        {
            if (TryConvert<TFrom, TTo>(source, out var target))
            {
                return target;

            }
            else
            {
                throw new($"Invalid conversion from {typeof(TFrom)} to {typeof(TTo)}.");
            }
        }

        public static TTo Convert<TTo>(object source)
        {
            if (TryConvert<TTo>(source, out var target))
            {
                return target;
            }
            else
            {
                throw new($"Invalid conversion from {source.GetType()} to {typeof(TTo)}.");
            }
        }

        public static object Convert(object source, Type targetType)
        {
            if (TryConvert(source, targetType, out var target))
            {
                return target;
            }
            else
            {
                throw new($"Invalid conversion from {source.GetType()} to {targetType}.");
            }
        }

        public static bool CanConvert<TFrom, TTo>()
        {
            if (TypeInfo<TFrom>.Id == TypeInfo<TTo>.Id)
            {
                return true;
            }

            if (disallowedCasters.Contains(GetKey<TFrom, TTo>()))
            {
                return false;
            }

            if (typeof(TTo) == typeof(string))
            {
                return true;
            }

            if (typeof(TTo) == typeof(object))
            {
                return true;
            }

            return GetConversion<TFrom, TTo>() != null;
        }

    }
}
