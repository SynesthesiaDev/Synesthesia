// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Util;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultLoadingScreen(Loader loader) : LoadingContainer(loader)
{
    private Text2D text = null!;

    protected override void OnLoading()
    {
        Children =
        [
            new Box2D
            {
                Color = EngineBranding.NEW_DARKEST,
                RelativeSizeAxes = Axes.Both,
            },

            text = new Text2D
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Text = "Loading..",
                Color = EngineBranding.NEW_TEXT,
            },
        ];
    }

    protected override void OnTask(Loader.LoadTask task)
    {
        text.Text = $"Loading {task.Name}..";
    }

    protected override void OnFinished()
    {
        text.Text = string.Empty;
        FadeTo(0f, 200, Easing.Linear).ThenDispose(this);
    }
}
