// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class ButtonsDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 button_size = new Vector2(440, 52);

    private readonly State<bool> disabled = new State<bool>(false);

    protected override void OnLoading()
    {
        Children =
        [
            new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Spacing = 15f,
                Children =
                [
                    new DefaultButton
                    {
                        Size = button_size,
                        Style = DefaultComponentColors.PRIMARY,
                        Disabled = { Ref = disabled }
                    },
                    new DefaultButton
                    {
                        Size = button_size,
                        Style = DefaultComponentColors.SECONDARY,
                        Disabled = { Ref = disabled }
                    },
                    new LabelledToggle
                    {
                        Text = "Disabled",
                        Size = button_size,
                        Checked = { Ref = disabled },
                    },
                ]
            }
        ];
        base.OnLoading();
    }

    protected override void Dispose(bool isDisposing)
    {
        disabled.Dispose();
        base.Dispose(isDisposing);
    }
}
