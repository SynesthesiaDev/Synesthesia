// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components.Two;

/// <summary>
/// Overlay used for handling hover or disabled overlays over components
/// </summary>
public class ColorOverlay2D : Box2D
{
    private const long transform_length = 150;
    private const float max_opacity = 0.7f;

    public float Strength { get; set; } = 1f;
    public readonly State<bool> Active = new State<bool>(false);

    private float target => max_opacity * Strength;

    protected override void OnLoading()
    {
        Alpha = Active.Value ? target: 0f;
        base.OnLoading();
    }

    protected override void LoadComplete()
    {
        Active.OnChange(e =>
        {
            FadeTo(e.NewValue ? target : 0f, transform_length, e.NewValue ? Easing.OutCubic : Easing.InCubic);
        });
        base.LoadComplete();
    }

    protected override void Dispose(bool isDisposing)
    {
        Active.Dispose();
        base.Dispose(isDisposing);
    }

    protected internal override void OnDraw()
    {
        if (Alpha <= 0) return;
        base.OnDraw();
    }

    public void In() => Active.Value = true;
    public void Out() => Active.Value = false;
}
