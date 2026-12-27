// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultLoadingScreen(Loader loader) : LoadingContainer(loader)
{
    private Text2D text = null!;
    private readonly State<float> progress = new State<float>(0f);
    private readonly Loader loader = loader;
    private static readonly Vector2 progress_size = new Vector2(440, 12);

    protected override void OnLoading()
    {
        Children =
        [
            new Box2D
            {
                Color = EngineBranding.NEW_DARKEST,
                RelativeSizeAxes = Axes.Both,
            },

            new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Spacing = 10f,
                Children = [
                    text = new Text2D
                    {
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                        Text = "Loading..",
                        Color = EngineBranding.NEW_TEXT,
                    },

                    new DefaultProgressBar
                    {
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                        Size = progress_size,
                        Current =  { Ref = progress }
                    },
                ],
            },
        ];
    }

    protected override void OnTask(Loader.LoadTask task)
    {
        progress.Value = (float)loader.TasksFinished / loader.TasksTotal;
        text.Text = $"Loading {task.Name}..";
    }

    protected override void OnFinished()
    {
        text.Text = string.Empty;
        FadeTo(0f, 200, Easing.Linear).ThenDispose(this);
    }

    protected override void Dispose(bool isDisposing)
    {
        progress.Dispose();
        base.Dispose(isDisposing);
    }
}
