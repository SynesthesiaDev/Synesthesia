// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components.Two.Barebones;

public abstract class BarebonesToggle : CompositeDrawable2D
{
    public readonly State<bool> Checked = new State<bool>(defaultValue: false);

    protected abstract void OnToggle(bool toggled);

    protected override void LoadComplete()
    {
        Checked.OnChange(e => OnToggle(e.NewValue), runNow: true);
        base.LoadComplete();
    }

    protected internal override void OnMouseUp(ICursorInputEvent e)
    {
        if(!Contains(InputHandler.MousePosition)) return;
        Checked.Value = !Checked.Value;
    }

    protected internal override bool OnMouseDown(ICursorInputEvent e)
    {
        return true;
    }

    protected override void Dispose(bool isDisposing)
    {
        Checked.Dispose();
        base.Dispose(isDisposing);
    }
}
