// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Util.StateManagement;
using Synesthesia.Localization;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultButton : CompositeDrawable2D, ICanBeDisabled
{
    private const float corner_radius = 20f;

    private Box2D background = null!;
    private Container2D container = null!;
    private Text2D text2D = null!;
    private ColorOverlay2D hoverOverlay = null!;
    private ColorOverlay2D disableOverlay = null!;

    public Action? OnClick { get; set; }
    public State<bool> Disabled { get; } = new State<bool>(false);

    public LocalizableString Text
    {
        get;
        set
        {
            field = value;
            if (IsLoaded)
            {
                text2D.Text = value;
            }
        }
    } = "Button";

    public float FontSize
    {
        get;
        set
        {
            field = value;
            if (IsLoaded)
            {
                text2D.FontSize = value;
            }
        }
    } = 20f;

    public DefaultComponentColors Style
    {
        get;
        set
        {
            field = value;
            if (IsLoaded)
                applyStyle();
        }
    } = DefaultComponentColors.PRIMARY;

    private void applyStyle()
    {
        background.Color = Style.Background;
        text2D.Color = Style.Foreground;
    }

    protected internal override bool OnHover(IPositionalInputEvent e)
    {
        hoverOverlay.In();
        return true;
    }

    protected internal override void OnHoverLost(IPositionalInputEvent e)
    {
        hoverOverlay.Out();
    }

    protected internal override bool OnMouseDown(ICursorInputEvent e)
    {
        if (Disabled.Value) return false;
        container.ScaleTo(0.9f, 2000, Easing.OutQuint);
        return true;
    }

    protected internal override void OnMouseUp(ICursorInputEvent e)
    {
        if (Disabled.Value) return;
        container.ScaleTo(1f, 1000, Easing.OutElastic);
        if (Contains(InputHandler.MousePosition)) OnClick?.Invoke();
    }

    protected override void OnLoading()
    {
        Children =
        [
            container = new Container2D
            {
                RelativeSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Children =
                [
                    background = new Box2D
                    {
                        RelativeSizeAxes = Axes.Both,
                        Color = Style.Background,
                        CornerRadius = corner_radius,
                        BorderThickness = Style.BorderWidth,
                        BorderColor = Style.BorderColor,
                    },

                    hoverOverlay = new HoverOverlay2D
                    {
                        CornerRadius = corner_radius,
                        Strength = Style.AdditiveLayerMultiplier,
                    },

                    text2D = new Text2D
                    {
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Text = Text,
                        Color = Style.Foreground,
                        FontSize = FontSize,
                    },

                    disableOverlay = new DisableOverlay2D
                    {
                        CornerRadius = corner_radius,
                        Active = { Ref = Disabled },
                    },
                ],
            },
        ];

        base.OnLoading();
    }
}
