// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Timing;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Graphics.Two.Container;

public class ParallaxContainer : Container2D
{
    private readonly Container2D content = new Container2D
    {
        RelativeSizeAxes = Axes.Both,
        Anchor = Anchor.Centre,
        Origin = Anchor.Centre,
    };

    public IEnumerable<Drawable2D> Content
    {
        get => content.Children;
        set => content.Children = [.. value];
    }

    public readonly State<bool> Enabled = new State<bool>(true);
    public readonly State<bool> HoverOnly = new State<bool>(false);
    public readonly State<float> Strength = new State<float>(0.05f);
    public readonly State<float> Duration = new State<float>(500);

    private Vector2 lastPosition;

    protected internal override void OnUpdate(FrameInfo frameInfo)
    {
        base.OnUpdate(frameInfo);

        if (!Enabled.Value) return;
        if (HoverOnly.Value && !Contains(InputHandler.MousePosition))
        {
            lastPosition = Vector2.Zero;
        }
        else
        {
            lastPosition = InputHandler.MousePosition;
        }

        var half = Size / 2;
        var relative = ToLocalSpace(lastPosition) - half;

        relative.X = (float)(Math.Sign(relative.X) * MathUtil.Damp(0, 1, .999f, Math.Abs(relative.X)));
        relative.Y = (float)(Math.Sign(relative.Y) * MathUtil.Damp(0, 1, .999f, Math.Abs(relative.Y)));

        var elapsed = Math.Clamp((int)frameInfo.Delta, 0, Duration.Value);
        content.Position = Transforms.VECTOR2.GetValueAt(elapsed, content.Position, relative * half * Strength.Value, 0, Duration.Value, Easing.Out);
        content.Scale = Transforms.VECTOR2.GetValueAt(elapsed, content.Scale, new Vector2(1 + Math.Abs(Strength.Value)), 0, Duration.Value, Easing.Out);
    }

    protected override void LoadComplete()
    {
        Enabled.OnChange(e =>
        {
            if (e.NewValue) return;
            content.MoveTo(Vector2.Zero, (int)Duration.Value, Easing.OutQuint);
            content.ScaleTo(Vector2.One, (int)Duration.Value, Easing.OutQuint);
        });

        base.LoadComplete();
    }

    protected override void OnLoading()
    {
        Masking = true;
        Children = [content];

        base.OnLoading();
    }

    protected override void Dispose(bool isDisposing)
    {
        HoverOnly.Dispose();
        Enabled.Dispose();
        Strength.Dispose();
        Duration.Dispose();

        base.Dispose(isDisposing);
    }
}
