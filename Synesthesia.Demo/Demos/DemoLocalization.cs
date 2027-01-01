// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Localization;

namespace Synesthesia.Demo.Demos;

[LocalizationHolder]
public class DemoLocalization
{
    public static readonly LocalizableString DEMO_TITLE = Loc.Text("Demo.Title", "Localization Demo");
    public static readonly LocalizableString DEMO_DESCRIPTION = Loc.Text("Demo.Description", "Even this text is localizable. See below!");
    public static readonly LocalizableString DEMO_THING = Loc.Plural("Demo.Things", new PluralString("I have <count> apples", null, "I have <count> apple", null, null, "I have <count> apples"));

    public static readonly LocalizableString DEMO_BUTTON_EN = Loc.Text("Demo.Buttons.En", "English");
    public static readonly LocalizableString DEMO_BUTTON_CZ = Loc.Text("Demo.Buttons.Cs", "Czech");
    public static readonly LocalizableString DEMO_BUTTON_ID = Loc.Text("Demo.Buttons.Id", "Indonesian");
    public static readonly LocalizableString DEMO_BUTTON_ES = Loc.Text("Demo.Buttons.Es", "Spanish");
}
