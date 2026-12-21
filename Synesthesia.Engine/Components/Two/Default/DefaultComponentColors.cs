// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Util;

namespace Synesthesia.Engine.Components.Two.Default;

public record DefaultComponentColors(Color Background, Color Foreground, int BorderWidth, ComplexColor BorderColor, float AdditiveLayerMultiplier)
{
    public static readonly DefaultComponentColors PRIMARY = new DefaultComponentColors(
        EngineBranding.NEW_BUTTON_LIGHT_BG,
        EngineBranding.NEW_BLACK_TEXT,
        0,
        ComplexColor.Black,
        0.5f
    );

    public static readonly DefaultComponentColors SECONDARY = new DefaultComponentColors(
        EngineBranding.NEW_BUTTON_DARK_BG,
        EngineBranding.NEW_TEXT,
        0,
        ComplexColor.Black,
        0.2f
    );
}
