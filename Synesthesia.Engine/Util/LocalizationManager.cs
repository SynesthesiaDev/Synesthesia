// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Globalization;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Util.StateManagement;
using Synesthesia.Localization;
using Synesthesia.Utils.Types;

namespace Synesthesia.Engine.Util;

public class LocalizationManager : IDisposable
{
    private readonly Dictionary<string, Locale> locales = [];

    public IReadOnlyDictionary<string, Locale> Locales => locales;

    public void AddLocale(string name, Locale locale)
    {
        var edited = locale with { IsoName = name };
        locales[name] = edited;
        Logger.Verbose($"Added locale {name} with {locale.Strings.Count} strings");
    }

    public readonly State<Locale?> Current = new State<Locale?>(null);


    public string GetString(LocalizableString reference, long? count = null)
    {
        var resolved = reference;
        var lang = "en";

        if (reference.Id == null) return reference.FormAsBasic();

        if (Current.Value is { } locale)
        {
            if (locale.Strings.TryGetValue(reference.Id, out var translated))
            {
                resolved = translated;
                lang = locale.IsoName;
            }
            else
            {
                Logger.Warning($"Untranslated string `{reference.Id}` in locale {Current.Value.IsoName}");
            }
        }

        string? template = resolved.Form switch
        {
            Left<string, PluralString> plain => plain.Value,
            Right<string, PluralString> plural when count is not null => PickForPlural(lang, count.Value, plural.Value),
            _ => null
        };

        if (template == null)
        {
            Logger.Warning($"Plural string `{reference.Id}` needs a count");
            return reference.Id;
        }

        return count is not null
            ? template.Replace("<count>", count.Value.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)
            : template;
    }

    public static string PickForPlural(string isoLangName, long number, PluralString plural)
    {
        if (string.Equals(isoLangName, "ja", StringComparison.OrdinalIgnoreCase)) return plural.Base;

        if (string.Equals(isoLangName, "cs", StringComparison.OrdinalIgnoreCase))
        {
            if (number == 0) return plural.Zero ?? plural.Base;
            if (number == 1) return plural.One ?? plural.Base;
            if (number is > 1 and <= 5) return plural.Few ?? plural.Base;
            if (number > 5) return plural.Many ?? plural.Base;
        }

        if (string.Equals(isoLangName, "id", StringComparison.OrdinalIgnoreCase))
        {
            if (number == 0) return plural.Zero ?? plural.Base;
            return plural.Base;
        }

        if (string.Equals(isoLangName, "en", StringComparison.OrdinalIgnoreCase))
        {
            if (number == 0) return plural.Zero ?? plural.Base;
            if (number == 1) return plural.One ?? plural.Base;
            if (number > 1) return plural.Many ?? plural.Base;
        }

        if (string.Equals(isoLangName, "es", StringComparison.OrdinalIgnoreCase))
        {
            return number == 1 ? plural.One ?? plural.Base
                : number != 0 && number % 1_000_000 == 0 ? plural.Many ?? plural.Base
                : plural.Base;
        }

        Logger.Warning($"Language {isoLangName} doesn't have implementation for Pick in LocalizationManager!!");
        return plural.Base;
    }

    public void Dispose()
    {
        Current.Dispose();
    }
}
