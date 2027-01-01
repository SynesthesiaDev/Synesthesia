// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;
using Synesthesia.Localization;

namespace Synesthesia.Engine.Components.Two.Default;

public class LabelledToggle : DisableableDrawable2D
{
    private Text2D text = null!;

    public readonly State<bool> Checked = new State<bool>(defaultValue: false);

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
    } = "Do thingy?";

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
                    new DefaultToggle
                    {
                        Checked = { Ref = Checked },
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                    },
                ],
            },
        ];
        base.OnLoading();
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
        Checked.Dispose();
        base.Dispose(isDisposing);
    }
}
