// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;

namespace Synesthesia.Engine.Components.Two;

public class HoverOverlay2D : ColorOverlay2D
{
    protected override void OnLoading()
    {
        RelativeSizeAxes = Axes.Both;
        BlendMode = BlendMode.Additive;
        Color = Color.White;
        base.OnLoading();
    }
}
