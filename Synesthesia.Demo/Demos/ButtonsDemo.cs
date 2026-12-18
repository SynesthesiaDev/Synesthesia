// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Util.Bindables;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class ButtonsDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 button_size = new Vector2(440, 52);

    private FillFlowContainer2D container = null!;
    private readonly Bindable<bool> disabled = new Bindable<bool>(false);
    private DefaultButton primary = null!;
    private DefaultButton secondary = null!;


    protected override void OnLoading()
    {
        Children =
        [
            container = new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Spacing = 15f,
                Children =
                [
                    primary = new DefaultButton
                    {
                        Size = button_size,
                        Style = DefaultComponentColors.PRIMARY
                    },
                    secondary = new DefaultButton
                    {
                        Size = button_size,
                        Style = DefaultComponentColors.SECONDARY
                    },
                    new DefaultToggle
                    {
                        Checked = disabled,
                    },
                ]
            }
        ];

        primary.Disabled.BindTo(disabled);
        secondary.Disabled.BindTo(disabled);
    }

    protected override void Dispose(bool isDisposing)
    {
        disabled.Dispose();
        base.Dispose(isDisposing);
    }
}
