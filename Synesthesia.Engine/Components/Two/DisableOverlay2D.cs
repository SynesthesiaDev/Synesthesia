// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;

namespace Synesthesia.Engine.Components.Two;

public class DisableOverlay2D : ColorOverlay2D
{
    protected override void OnLoading()
    {
        RelativeSizeAxes = Axes.Both;
        BlendMode = BlendMode.Alpha;
        Color = Color.Black;
        Strength = 0.7f;
        base.OnLoading();
    }
}
