// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Util.Bindables;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultButton : CompositeDrawable2D
{
    private const long transform_length = 150;

    private Box2D background = null!;
    private Container2D container = null!;
    private Text2D text2D = null!;

    private Box2D disabledOverlay = null!;
    private Box2D hoverOverlay = null!;

    public readonly Bindable<bool> Disabled = new Bindable<bool>(false);

    public Action? OnClick { get; set; }

    public string Text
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

        if (Disabled.Value)
            disabledOverlay.Alpha = 1f * Style.AdditiveLayerMultiplier;
    }

    protected internal override bool OnHover(IPositionalInputEvent e)
    {
        hoverOverlay.FadeTo(0.7f * Style.AdditiveLayerMultiplier, transform_length, Easing.OutCubic);
        return true;
    }

    protected internal override void OnHoverLost(IPositionalInputEvent e)
    {
        hoverOverlay.FadeTo(0f, transform_length, Easing.InCubic);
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
                        CornerRadius = 20,
                        BorderThickness = Style.BorderWidth,
                        BorderColor = Style.BorderColor,
                    },
                    hoverOverlay = new Box2D
                    {
                        RelativeSizeAxes = Axes.Both,
                        Color = Color.White.WithOpacity(0.2f),
                        BlendMode = BlendMode.Additive,
                        CornerRadius = 20,
                        Alpha = 0f,
                    },
                    text2D = new Text2D
                    {
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Text = Text,
                        Color = Style.Foreground,
                        FontSize = FontSize,
                    },
                    disabledOverlay = new Box2D
                    {
                        RelativeSizeAxes = Axes.Both,
                        Color = Color.Black.WithOpacity(0.5f),
                        BlendMode = BlendMode.Additive,
                        CornerRadius = 20,
                        Alpha = 0f,
                    },
                ],
            },
        ];

        Disabled.OnValueChange(e =>
        {
            if (IsLoaded)
                disabledOverlay.FadeTo(e.NewValue ? 1f * Style.AdditiveLayerMultiplier : 0f, transform_length, Easing.OutCubic);
        }, triggerOnce: true);
    }

    protected override void Dispose(bool isDisposing)
    {
        Disabled.Dispose();
        base.Dispose(isDisposing);
    }
}
