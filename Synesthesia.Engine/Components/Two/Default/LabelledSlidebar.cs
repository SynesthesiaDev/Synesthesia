// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;
using Synesthesia.Localization;

namespace Synesthesia.Engine.Components.Two.Default;

public class LabelledSlidebar : DisableableDrawable2D
{
    public readonly State<float> Current = new State<float>(defaultValue: 0f);

    public LocalizableString Text
    {
        get => IsLoaded ? text.ResolvedText : field;
        set
        {
            field = value;
            if (IsLoaded)
            {
                text.Text = value;
            }
        }
    } = "Progress";

    private Text2D valueText = null!;
    private Text2D text = null!;
    private DefaultSlidebar slidebar = null!;

    public float Min
    {
        get;
        set
        {
            field = value;
            if (IsLoaded)
            {
                slidebar.Min = value;
            }
        }
    } = 0;

    public float Max
    {
        get;
        set
        {
            field = value;
            if (IsLoaded)
            {
                slidebar.Max = value;
            }
        }
    } = 200;

    public float Precision
    {
        get;
        set
        {
            field = value;
            if (IsLoaded)
            {
                slidebar.Precision = value;
            }
        }
    } = 1f;

    protected override void OnLoading()
    {
        Children =
        [
            new Container2D
            {
                RelativeSizeAxes = Axes.Both,
                Children =
                [
                    text = new Text2D
                    {
                        Text = Text,
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        Color = EngineBranding.NEW_TEXT.WithOpacity(0.70f),
                    },

                    new FillFlowContainer2D
                    {
                        AutoSizeAxes = Axes.Both,
                        Direction = Direction.Horizontal,
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                        Spacing = 10,
                        Children =
                        [
                            valueText = new Text2D
                            {
                                Text = $"{Current.Value}",
                                Color = EngineBranding.NEW_TEXT_HIGHLIGHT,
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Weight = FontWeight.Bold,
                            },
                            slidebar = new DefaultSlidebar
                            {
                                Size = new Vector2(210, 26),
                                Height = 26,
                                Min = Min,
                                Max = Max,
                                Precision = Precision,
                                Current = { Ref = Current },
                            },
                        ],
                    },
                ],
            },
        ];
        base.OnLoading();
    }

    protected override void LoadComplete()
    {
        Current.OnChange(e =>
        {
            valueText.Text = $"{e.NewValue}";
        });


        base.LoadComplete();
    }

    protected internal override bool OnMouseDown(ICursorInputEvent e)
    {
        return Disabled.Value || base.OnMouseDown(e);
    }

    protected internal override void OnMouseUp(ICursorInputEvent e)
    {
        if (Disabled.Value) return;
        base.OnMouseUp(e);
    }

    protected override void Dispose(bool isDisposing)
    {
        Current.Dispose();
        base.Dispose(isDisposing);
    }
}
