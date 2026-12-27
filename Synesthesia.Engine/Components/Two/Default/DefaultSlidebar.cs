// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Timing;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;
using Synesthesia.Utils.Events;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultSlidebar : CompositeDrawable2D, ICanBeDisabled
{
    private static readonly Color primary_color = EngineBranding.NEW_BUTTON_LIGHT_BG;
    private static readonly Color background_color = EngineBranding.NEW_DARKEST;
    private const float corner_radius = 20f;

    public State<float> Current { get; } = new State<float>(100f);
    public State<bool> Disabled { get; } = new State<bool>(false);
    public EventDispatcher<float> OnDragged = new EventDispatcher<float>();

    public float Min
    {
        get;
        set
        {
            field = value;
            if (Current.Value < value)
            {
                Current.Value = Math.Clamp(Current.Value, value, Max);
            }
        }
    } = 0;

    public float Max
    {
        get;
        set
        {
            field = value;
            if (Current.Value < value)
            {
                Current.Value = Math.Clamp(Current.Value, Min, value);
            }
        }
    } = 100;

    private Container2D barContainer = null!;
    private HoverOverlay2D hoverOverlay = null!;
    private HoverOverlay2D barHoverOverlay = null!;
    public float Precision { get; set; } = 1f;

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
                        BorderThickness = 2,
                        BorderColor = Gradient.Single(primary_color),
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

    private bool hovered;

    protected internal override bool OnHover(IPositionalInputEvent e)
    {
        hoverOverlay.In();
        barHoverOverlay.In();
        hovered = true;
        return true;
    }

    protected internal override void OnHoverLost(IPositionalInputEvent e)
    {
        if (IsMouseDown && !Disabled.Value) return; //Technically still hovering and dragging the slider
        hoverOverlay.Out();
        barHoverOverlay.Out();
        hovered = false;
    }

    protected internal override bool OnMouseDown(ICursorInputEvent e)
    {
        if (Disabled.Value) return base.OnMouseDown(e);

        updateFromPositional(InputHandler.MousePosition);
        IsMouseDown = true;
        return true;
    }

    protected internal override void OnMouseUp(ICursorInputEvent e)
    {
        if (Disabled.Value) return;
        IsMouseDown = false;

        if (!hovered) return;
        hovered = false;
        hoverOverlay.Out();
        barHoverOverlay.Out();
    }

    protected internal override void OnUpdate(FrameInfo frameInfo)
    {
        if (IsMouseDown)
        {
            if (Disabled.Value)
            {
                IsMouseDown = false;
                return;
            }

            updateFromPositional(InputHandler.MousePosition);
        }

        base.OnUpdate(frameInfo);
    }

    private void updateFromPositional(Vector2 positon)
    {
        var localX = ToLocalSpace(positon).X;
        var clamped = Math.Clamp(localX, 0, Size.X);

        var progress = clamped / Size.X;
        var rawValue = Min + progress * (Max - Min);

        float finalValue;
        if (Precision > 0)
        {
            var decPrecision = decimal.CreateTruncating(Precision);
            decimal accurateResult = decimal.CreateTruncating(rawValue);
            accurateResult = Math.Round(accurateResult / decPrecision, MidpointRounding.AwayFromZero) * decPrecision;
            finalValue = float.CreateTruncating(accurateResult);
        }
        else
        {
            finalValue = rawValue;
        }

        Current.Value = finalValue;
        OnDragged.Dispatch(finalValue);
    }

    protected override void LoadComplete()
    {
        Current.OnChange(e =>
        {
            barContainer.ResizeWidthTo(getBarWidth(e.NewValue), 150, Easing.OutQuart);
        }, true);
    }

    protected override void Dispose(bool isDisposing)
    {
        Disabled.Dispose();
        Current.Dispose();
        base.Dispose(isDisposing);
    }

    private float getBarWidth(float value)
    {
        var range = Max - Min;
        if (range <= 0) return 0;

        return Math.Clamp((value - Min) / range, 0f, 1f) * Size.X;
    }
}
