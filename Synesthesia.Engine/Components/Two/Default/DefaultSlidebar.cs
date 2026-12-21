// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultSlidebar : CompositeDrawable2D
{
    private static readonly Color primary_color = EngineBranding.NEW_BUTTON_LIGHT_BG;
    private static readonly Color background_color = EngineBranding.NEW_DARKEST;
    private const float corner_radius = 20f;

    public Drawable2D OwningDrawable => this;

    public State<float> Current = new State<float>(0.5f);
    public float Precision { get; set; } = 0f;

    protected override void OnLoading()
    {
        Children =
        [
            new Container2D
            {
                RelativeSizeAxes = Axes.Both,
                Children =
                [
                    new Box2D
                    {
                        Color = background_color,
                        RelativeSizeAxes = Axes.Both,
                        CornerRadius = corner_radius,
                        BorderThickness = 2,
                        BorderColor = Gradient.Single(primary_color),
                    },

                    // new Box2D()
                ],
            },
        ];
    }
}
