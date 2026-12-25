// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class ParallaxContainerDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 container_size = new Vector2(960, 540) / 1.5f;
    private static readonly Vector2 button_size = new Vector2(960, 52 * 1.5f) / 1.5f;

    private readonly State<bool> enabled = new State<bool>(true);
    private readonly State<bool> hoverOnly = new State<bool>(false);
    private readonly State<float> strength = new State<float>(0.05f);
    private readonly State<float> duration = new State<float>(500);

    protected override void OnLoading()
    {
        Children =
        [
            new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Spacing = 10f,
                Children =
                [
                    new ParallaxContainer
                    {
                        Size = container_size,
                        Strength = { Ref = strength },
                        Duration = { Ref = duration },
                        HoverOnly = { Ref = hoverOnly },
                        Enabled = { Ref = enabled },
                        Content =
                        [
                            new Box2D
                            {
                                RelativeSizeAxes = Axes.Both,
                                ResolvedTexture = "Synesthesia.Resources.Textures.BG.jpg",
                            },
                        ]
                    },

                    new LabelledToggle
                    {
                        Size = button_size,
                        Text = "Enabled",
                        Checked = { Ref = enabled }
                    },

                    new LabelledToggle
                    {
                        Size = button_size,
                        Text = "Hover only",
                        Checked = { Ref = hoverOnly }
                    },

                    new LabelledSlidebar
                    {
                        Size = button_size,
                        Text = "Parallax Strength",
                        Min = 0f,
                        Max = 1f,
                        Precision = 0.01f,
                        Current = { Ref = strength }
                    },

                    new LabelledSlidebar
                    {
                        Size = button_size,
                        Text = "Parallax Duration",
                        Min = 50f,
                        Max = 5000,
                        Precision = 50f,
                        Current = { Ref = duration }
                    },
                ],
            },
        ];

        base.OnLoading();
    }

    protected override void Dispose(bool isDisposing)
    {
        enabled.Dispose();
        hoverOnly.Dispose();
        strength.Dispose();
        duration.Dispose();

        base.Dispose(isDisposing);
    }
}
