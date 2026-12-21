// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace Synesthesia.Engine.Util;

public static class StringUtil
{
    private static readonly Dictionary<Type, string> type_aliases = new()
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
        { typeof(short), "short" },
        { typeof(ushort), "ushort" },
        { typeof(string), "string" },
        { typeof(object), "object" }
    };

    public static string FormatTypeName(Type type)
    {
        if (type_aliases.TryGetValue(type, out var alias))
            return alias;

        if (Nullable.GetUnderlyingType(type) is { } underlying)
            return $"{FormatTypeName(underlying)}?";

        if (type.IsArray)
            return $"{FormatTypeName(type.GetElementType()!)}[]";

        if (!type.IsGenericType)
            return type.Name;

        var tickIndex = type.Name.IndexOf('`');
        var baseName = tickIndex >= 0 ? type.Name[..tickIndex] : type.Name;
        var args = string.Join(", ", type.GetGenericArguments().Select(FormatTypeName));
        return $"{baseName}<{args}>";
    }

    public static string FileName(string path) => string.Join('.', path.Split('.').TakeLast(2));

    public static bool IsNumber(this char character) => character is >= '0' and <= '9';
}
