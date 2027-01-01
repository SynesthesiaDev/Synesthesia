// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Reflection;
using Synesthesia.Utils.Extensions;
using Synesthesia.Utils.Types;
using SynesthesiaDev.Synx;
using SynesthesiaDev.Synx.Types;

namespace Synesthesia.Localization;

public static class LocalizationParser
{
    private static readonly string[] plural_keys = ["Base", "Zero", "One", "Two", "Few", "Many"];

    public static Action<string, LogType> LoggerCallback { get; set; } = (s, type) => Console.WriteLine($"[{type.GetDisplayNameAttribute()}] {s}");

    public static List<LocalizableString> ScanForLocalizations()
    {
        var classes = findClassesWithAttribute<LocalizationHolderAttribute>();
        List<LocalizableString> strings = [];

        foreach (var fields in classes.Select(clazz => clazz.GetFields(BindingFlags.Static | BindingFlags.Public)))
        {
            strings.AddRange(
                from fieldInfo in fields
                where fieldInfo.FieldType.IsAssignableFrom(typeof(LocalizableString))
                select (LocalizableString)fieldInfo.GetValue(null)!
            );
        }

        return strings;
    }

    public static SynxObject CreateTree(List<LocalizableString> strings)
    {
        var root = new SynxObject([]);

        foreach (var localizableString in strings)
        {
            localizableString.AssertId();
            if (localizableString.Id!.Contains('.'))
            {
                var pathSplit = localizableString.Id.Split(".");

                // Moe.SynDev.SongSelect.Title

                SynxObject lastObject = root;
                foreach (var (index, part) in pathSplit.WithIndex())
                {
                    var isLast = index == pathSplit.Length - 1;
                    if (isLast)
                    {
                        lastObject.Add(part, createObjectFor(localizableString));
                    }
                    else
                    {
                        var level = lastObject!.GetValueOrDefault(part, null);
                        if (level != null)
                        {
                            if (level is SynxObject obj)
                                lastObject = obj;
                            else
                                LoggerCallback.Invoke($"{part} is not object but should be", LogType.Error);
                        }
                        else
                        {
                            var child = new SynxObject([]);
                            lastObject.Add(part, child);
                            lastObject = child;
                        }
                    }
                }
            }
            else
            {
                root.Add(localizableString.Id, createObjectFor(localizableString));
            }
        }

        return root;
    }

    private static ISynxElement createObjectFor(LocalizableString localizableString)
    {
        if (localizableString.Form is Right<string, PluralString> plural)
        {
            var dict = new Dictionary<string, ISynxElement>
            {
                { "Base", primitive(plural.Value.Base) },
                { "Zero", primitive(plural.Value.Zero) },
                { "One", primitive(plural.Value.One) },
                { "Two", primitive(plural.Value.Two) },
                { "Few", primitive(plural.Value.Few) },
                { "Many", primitive(plural.Value.Many) }
            };

            return new SynxObject(dict);
        }
        else
        {
            return new SynxPrimitive(SynxType.String, ((Left<string, PluralString>)localizableString.Form).Value);
        }
    }

    private static ISynxElement primitive(string? value) => value == null ? SynxNull.NULL : new SynxPrimitive(SynxType.String, value);

    public static Locale Parse(string name, SynxObject root)
    {
        var result = new Dictionary<string, LocalizableString>();
        walk(root, "", result);
        return new Locale(name, result);
    }

    public static Locale FromFile(string name, string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException();

        var obj = File.ReadAllText(path).ToSynxObject();
        return Parse(name, obj);
    }

    private static void walk(SynxObject node, string prefix, Dictionary<string, LocalizableString> result)
    {
        foreach (var (key, value) in node)
        {
            var id = prefix.Length == 0 ? key : $"{prefix}.{key}";

            switch (value)
            {
                case SynxObject obj when isPlural(obj):
                    var plural = new PluralString(
                        Base: text(obj, "Base")!,
                        Zero: text(obj, "Zero"),
                        One: text(obj, "One"),
                        Two: text(obj, "Two"),
                        Few: text(obj, "Few"),
                        Many: text(obj, "Many"));

                    result[id] = create(id, new Right<string, PluralString>(plural));
                    break;

                case SynxObject obj:
                    walk(obj, id, result);
                    break;

                case SynxPrimitive primitiveValue:
                    result[id] = create(id, new Left<string, PluralString>(primitiveValue.Value!.ToString()!));
                    break;

                default:
                    LoggerCallback.Invoke($"{id} has unsupported value", LogType.Error);
                    break;
            }
        }
    }

    private static LocalizableString create(string id, IEither<string, PluralString> form) => new(id, form, Count: null);

    private static bool isPlural(SynxObject obj) => plural_keys.All(k => obj!.GetValueOrDefault(k, null) is not (null or SynxObject));

    private static string? text(SynxObject obj, string key) => (obj!.GetValueOrDefault(key, null) as SynxPrimitive)?.Value?.ToString();

    private static List<Type> findClassesWithAttribute<TAttribute>() where TAttribute : Attribute
    {
        return
        [
            .. AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(getLoadableTypes)
                .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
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

    public enum LogType
    {
        Verbose,
        Info,
        Warning,
        Error
    }
}
