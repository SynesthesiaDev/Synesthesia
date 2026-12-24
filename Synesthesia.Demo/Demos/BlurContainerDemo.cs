// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class BlurContainerDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 container_size = new Vector2(960, 540) / 1.5f;
    private static readonly Vector2 button_size = new Vector2(960, 52 * 1.5f) / 1.5f;

    private readonly State<float> strength = new State<float>(30f);
    private readonly State<float> steps = new State<float>(30f);
    private BlurContainer blurContainer = null!;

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
                    blurContainer = new BlurContainer
                    {
                        Size = container_size,
                        Strength = { Ref = strength },
                        Steps = { Ref = steps },
                        Children =
                        [
                            new Box2D
                            {
                                RelativeSizeAxes = Axes.Both,
                                ResolvedTexture = "Synesthesia.Resources.Textures.BG.jpg",
                            },
                        ]
                    },

                    new LabelledSlidebar
                    {
                        Size = button_size,
                        Text = "Blur Strength",
                        Min = 0f,
                        Max = 50f,
                        Precision = 1f,
                        Current = { Ref = strength }
                    },

                    new LabelledSlidebar
                    {
                        Size = button_size,
                        Text = "Blur Steps",
                        Min = 0f,
                        Max = 100,
                        Precision = 1f,
                        Current = { Ref = steps }
                    },
                    new DefaultButton
                    {
                        Size = button_size,
                        Text = "Blur to 50",
                        OnClick = () =>
                        {
                            blurContainer.BlurTo(50f, 500, Easing.OutQuad);
                        }
                    },
                    new DefaultButton
                    {
                        Size = button_size,
                        Text = "Blur to 0",
                        OnClick = () =>
                        {
                            blurContainer.BlurTo(0f, 500, Easing.OutQuad);
                        }
                    }
                ],
            },
        ];
    }

    protected override void Dispose(bool isDisposing)
    {
        strength.Dispose();
        steps.Dispose();

        base.Dispose(isDisposing);
    }
}
