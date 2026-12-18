// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class TextboxDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 button_size = new Vector2(440, 52);

    protected override void OnLoading()
    {
        Children =
        [
            new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Children =
                [
                    new DefaultTextbox
                    {
                        Size = button_size
                    }
                ]
            }
        ];

        base.OnLoading();
    }
}
