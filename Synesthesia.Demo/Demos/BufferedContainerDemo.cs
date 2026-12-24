// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class BufferedContainerDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 container_size = new Vector2(960, 540) / 1.5f;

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
                    new BufferedContainer
                    {
                        Size = container_size,
                        Children =
                        [
                            new Box2D
                            {
                                RelativeSizeAxes = Axes.Both,
                                ResolvedTexture = "Synesthesia.Resources.Textures.BG.jpg"
                            },
                            new Demo.DemoContainer
                            {
                                Depth = 1,
                                RelativeSizeAxes = Axes.Both,
                                Scale = new Vector2(0.8f),
                                Origin = Anchor.Centre,
                                Anchor = Anchor.Centre,
                            },
                        ]
                    },
                    new Text2D
                    {
                        Text = "Everything inside `BufferedContainer` is drawn into texture first"
                    },
                    new Text2D
                    {
                        Text = "allowing for the use of post processing shaders"
                    },
                    new Text2D
                    {
                        Text = "Yes this is demo inception",
                        Color = Color.Gray
                    },
                ],
            },
        ];
    }
}
