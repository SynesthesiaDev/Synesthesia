// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class TextboxDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 button_size = new Vector2(440, 52);
    private readonly State<bool> disabled = new State<bool>(false);
    private readonly State<bool> password = new State<bool>(false);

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
                        Size = button_size,
                        IsPassword = { Ref = password },
                        MaxLength = 10,
                        Disabled = { Ref = disabled }
                    },
                    new LabelledToggle
                    {
                        Text = "Disabled",
                        Size = button_size,
                        Checked = { Ref = disabled },
                    },
                    new LabelledToggle
                    {
                        Text = "Password",
                        Size = button_size,
                        Checked = { Ref = password },
                    },
                ]
            }
        ];

        base.OnLoading();
    }

    protected override void Dispose(bool isDisposing)
    {
        password.Dispose();
        disabled.Dispose();
        base.Dispose(isDisposing);
    }
}
