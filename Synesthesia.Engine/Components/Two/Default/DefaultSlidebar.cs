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
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultSlidebar : CompositeDrawable2D
{
    private static readonly Color primary_color = EngineBranding.NEW_BUTTON_LIGHT_BG;
    private static readonly Color background_color = EngineBranding.NEW_DARKEST;
    private const float corner_radius = 20f;

    public State<float> Current { get; } = new State<float>(0.25f);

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

    private Box2D bar = null!;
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

                    bar = new Box2D
                    {
                        Color = primary_color,
                        RelativeSizeAxes = Axes.Y,
                        Width = getBarWidth(Current.Value),
                    },
                ],
            },
        ];
        base.OnLoading();
    }

    protected internal override bool OnMouseDown(ICursorInputEvent e)
    {
        updateFromPositional(InputHandler.MousePosition);
        return true;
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

        Logger.Verbose($"LocalX={localX}, clamped={clamped}, progress={progress}, raw={rawValue}, final={finalValue}");

        Current.Value = finalValue;
    }


    protected override void LoadComplete()
    {
        Current.OnChange(e =>
        {
            Logger.Verbose($"Resized to {e.NewValue}");
            bar.ResizeWidthTo(getBarWidth(e.NewValue), 150, Easing.OutQuart);
        }, true);
    }

    private float getBarWidth(float value)
    {
        var range = Max - Min;
        if (range <= 0) return 0;

        return Math.Clamp((value - Min) / range, 0f, 1f) * Size.X;
    }
}
