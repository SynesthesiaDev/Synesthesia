// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components.Two;

public class DisableableDrawable2D : CompositeDrawable2D
{
    private const long transform_length = 150;
    private Box2D disabledOverlay = null!;

    public readonly State<bool> Disabled = new State<bool>(defaultValue: false);

    protected override void OnLoading()
    {
        disabledOverlay = new Box2D
        {
            RelativeSizeAxes = Axes.Both,
            Color = Color.Black.WithOpacity(0.5f),
            BlendMode = BlendMode.Multiply,
            Alpha = Disabled.Value ? 1f : 0f,
        };

        AddChild(disabledOverlay);
        base.OnLoading();
    }

    protected override void LoadComplete()
    {
        Disabled.OnChange(e =>
        {
            disabledOverlay.FadeTo(e.NewValue ? 1f : 0f, transform_length, Easing.OutCubic);
        });
        base.LoadComplete();
    }

    protected override void Dispose(bool isDisposing)
    {
        Disabled.Dispose();
        base.Dispose(isDisposing);
    }
}
