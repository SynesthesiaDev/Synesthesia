// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Common.Utils;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Utils.Randomness;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class ScrollableContainerDemo : DemoSceneDrawable2D
{
    private string[] lorem = "Lorem ipsum dolor sit amet consectetur adipiscing elit. Quisque faucibus ex sapien vitae pellentesque sem placerat. In id cursus mi pretium tellus duis convallis. Tempus leo eu aenean sed diam urna tempor. Pulvinar vivamus fringilla lacus nec metus bibendum egestas. Iaculis massa nisl malesuada lacinia integer nunc posuere. Ut hendrerit semper vel class aptent taciti sociosqu. Ad litora torquent per conubia nostra inceptos himenaeos.".Split(" ");

    private ScrollableContainer scrollableContainer = null!;
    private FillFlowContainer2D fillFlow = null!;
    private static readonly Vector2 container_size = new Vector2(540, 960) / 1.5f;

    protected override void OnLoading()
    {
        Children =
        [
            scrollableContainer = new ScrollableContainer
            {
                Size = container_size,
                BorderColor = Color.Red.ToGradient(),
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                BorderThickness = 2,
                ScrollContent =
                [
                    fillFlow = new FillFlowContainer2D
                    {
                        AutoSizeAxes = Axes.Both,
                        Spacing = 8f,
                        Direction = Direction.Vertical
                    }
                ]
            }
        ];
        base.OnLoading();
    }

    private void addContent(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            var text = new Text2D
            {
                Text = lorem.Random(),
                FontSize = Rng.RandomFloat(12f, 36f),
                Color = Color.Random()
            };

            fillFlow.AddChild(text);
        }
    }

    protected override void LoadComplete()
    {
        addContent(100);
        base.LoadComplete();
    }
}
