// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultProgressBar : CompositeDrawable2D
{
    private static readonly Color primary_color = EngineBranding.NEW_TEXT;
    private static readonly Color background_color = EngineBranding.NEW_TEXT.WithOpacity(0.5f);
    private const float corner_radius = 999f;

    public readonly State<float> Current = new State<float>(defaultValue: 0f);
    public State<bool> Disabled { get; } = new State<bool>(false);

    private Container2D barContainer = null!;
    private HoverOverlay2D hoverOverlay = null!;
    private HoverOverlay2D barHoverOverlay = null!;

    protected override void OnLoading()
    {
        Children =
        [
            new Container2D
            {
                RelativeSizeAxes = Axes.Both,
                CornerRadius = corner_radius,
                Masking = true,
                Children =
                [
                    new Box2D
                    {
                        Color = background_color,
                        RelativeSizeAxes = Axes.Both,
                        CornerRadius = corner_radius,
                    },

                    hoverOverlay = new HoverOverlay2D
                    {
                        CornerRadius = corner_radius,
                        Strength = 0.12f,
                    },

                    barContainer = new Container2D
                    {
                        RelativeSizeAxes = Axes.Y,
                        Width = getBarWidth(Current.Value),
                        Children =
                        [
                            new Box2D
                            {
                                Color = primary_color,
                                RelativeSizeAxes = Axes.Both,
                            },

                            barHoverOverlay = new HoverOverlay2D
                            {
                                RelativeSizeAxes = Axes.Both,
                                Strength = 0.5f,
                            },
                        ],
                    },

                    new DisableOverlay2D
                    {
                        CornerRadius = corner_radius,
                        Active = { Ref = Disabled },
                    },
                ],
            },
        ];
        base.OnLoading();
    }

    protected internal override bool OnHover(IPositionalInputEvent e)
    {
        if (!Disabled.Value)
        {
            hoverOverlay.In();
            barHoverOverlay.In();
            return true;
        }
        return base.OnHover(e);
    }

    protected internal override void OnHoverLost(IPositionalInputEvent e)
    {
        if (!Disabled.Value)
        {
            hoverOverlay.Out();
            barHoverOverlay.Out();
        }

        base.OnHoverLost(e);
    }

    protected override void LoadComplete()
    {
        Current.OnChange(e =>
        {
            barContainer.ResizeWidthTo(getBarWidth(e.NewValue), 150, Easing.OutQuart);
        }, true);
        base.LoadComplete();
    }

    protected override void Dispose(bool isDisposing)
    {
        Current.Dispose();
        Disabled.Dispose();
        base.Dispose(isDisposing);
    }

    private float getBarWidth(float value) => MathUtil.ValueOf(value, Size.X);


}
