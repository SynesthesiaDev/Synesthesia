// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Utils.Types;

namespace Synesthesia.Localization;

public static class Loc
{
    public static LocalizableString Text(string id, string english) => new LocalizableString(id, new Left<string, PluralString>(english), null);

    public static LocalizableString Plural(string key, PluralString pluralString) => new(key, new Right<string, PluralString>(pluralString), null);
}
