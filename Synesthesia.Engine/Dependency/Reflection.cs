// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Reflection;
using System.Runtime.InteropServices;
using Silk.NET.OpenGL;
using Synesthesia.Engine.Animations;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Util.Bindables;

namespace Synesthesia.Engine.Dependency;

public static class Reflection
{
    private static readonly Type[] disposing_warning_targets =
    [
        typeof(IBindable),
        typeof(IEventDispatcher),
    ];

    public static void ResolveDependencies(object target)
    {
        var type = target.GetType();
        var currentType = type;

        while (currentType != null && currentType != typeof(object))
        {
            var fields = currentType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            foreach (var field in fields)
            {
                if (field.GetCustomAttribute<Injected>() == null)
                    continue;

                var service = DependencyContainer.Get(field.FieldType);
                field.SetValue(target, service);
            }

            currentType = currentType.BaseType;
        }
    }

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

    public static void CheckForDisposing(object target)
    {
        var currentType = target.GetType();

        while (currentType != null && currentType != typeof(object))
        {
            var fields = currentType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(f => !Attribute.IsDefined(f, typeof(ExternalOwnershipAttribute)))
                .Where(f => disposing_warning_targets.Any(interfaceType => interfaceType.IsAssignableFrom(f.FieldType)));

            foreach (var field in fields)
            {
                var value = field.GetValue(target);

                switch (value)
                {
                    case IBindable { IsDisposed: false }:
                        Logger.Warning($"Bindable {field.Name} (declared in {currentType.Name}) has not been disposed!", Logger.Runtime);
                        break;
                    case IEventDispatcher { IsPooled: false, IsDisposed: false }:
                        Logger.Warning($"EventDispatcher {field.Name} (declared in {currentType.Name}) has not been disposed!", Logger.Runtime);
                        break;
                    case Animator { IsDisposed: false }:
                        Logger.Warning($"Animator {field.Name} (declared in {currentType.Name}) has not been disposed!", Logger.Runtime);
                        break;
                }
            }

            currentType = currentType.BaseType;
        }
    }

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
}
