// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silk.NET.OpenGL;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Util;

namespace Synesthesia.Engine.Dependency;

public static class Reflection
{
    #region Dependencies

    private static readonly ConcurrentDictionary<Type, FieldInfo[]> cache = new();

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static void ResolveDependencies(object target)
    {
        var fields = cache.GetOrAdd(target.GetType(), static t => findInjectedFields(t));

        foreach (var field in fields)
            field.SetValue(target, DependencyContainer.Get(field.FieldType));
    }

    // ReSharper disable once LoopCanBeConvertedToQuery
    private static FieldInfo[] findInjectedFields(Type type)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                                   BindingFlags.Instance | BindingFlags.DeclaredOnly;

        var result = new List<FieldInfo>();
        for (var t = type; t != null && t != typeof(object); t = t.BaseType)
            foreach (var field in t.GetFields(flags))
                if (Attribute.IsDefined(field, typeof(Injected)))
                    result.Add(field);

        return [.. result];
    }

    #endregion

    #region Demo utils

    public static List<Type> FindClassesWithAttribute<T, TAttribute>() where TAttribute : Attribute
    {
        var baseType = typeof(T);

        return
        [
            .. AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(getLoadableTypes)
                .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
                            && baseType.IsAssignableFrom(t)
                            && t.IsDefined(typeof(TAttribute), inherit: false)),
        ];
    }

    private static IEnumerable<Type> getLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            return e.Types.Where(t => t != null)!;
        }
    }

    #endregion

    #region Dispose watcher/warning

    public static void CheckForDisposing(object target)
    {
        var currentType = target.GetType();

        while (currentType != null && currentType != typeof(object))
        {
            var fields = currentType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(f =>
                    !f.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) &&
                    typeof(IDisposableState).IsAssignableFrom(f.FieldType));

            foreach (var field in fields)
            {
                if (field.GetValue(target) is IDisposableState { IsDisposed: false })
                {
                    Logger.Warning(
                        $"{StringUtil.FormatTypeName(field.FieldType)} {field.Name} (declared in {currentType.Name}) has not been disposed!",
                        Logger.Runtime);
                }
            }

            currentType = currentType.BaseType;
        }
    }

    #endregion

    #region Vertex Attribute setup

    public static unsafe void SetupVertexAttributes<T>(GL gl) where T : unmanaged
    {
        var type = typeof(T);
        var stride = (uint)sizeof(T);

        var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        foreach (var fieldInfo in fields)
        {
            var attributes = fieldInfo.GetCustomAttributes<VertexInfoAttribute>().ToArray();
            if (attributes.Length == 0) continue;

            var baseOffset = (int)Marshal.OffsetOf<T>(fieldInfo.Name);

            for (int i = 0; i < attributes.Length; i++)
            {
                var attr = attributes[i];

                int internalOffset = i * (attr.Count * getSizeOfAttributeType(attr.Type));

                var finalOffset = (void*)(baseOffset + internalOffset);

                gl.EnableVertexAttribArray((uint)attr.Index);
                gl.VertexAttribPointer(
                    (uint)attr.Index,
                    attr.Count,
                    attr.Type,
                    attr.Normalized,
                    stride,
                    finalOffset
                );
                if (attr.AttributeDivisor != -1)
                {
                    gl.VertexAttribDivisor((uint)attr.Index, (uint)attr.AttributeDivisor);
                }
            }
        }
    }


    private static int getSizeOfAttributeType(VertexAttribPointerType type)
    {
        return type switch
        {
            VertexAttribPointerType.Float => sizeof(float),
            VertexAttribPointerType.UnsignedByte => sizeof(byte),
            VertexAttribPointerType.Int => sizeof(int),
            _ => sizeof(float),
        };
    }

    #endregion
}
