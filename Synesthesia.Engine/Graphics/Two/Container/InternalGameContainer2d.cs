// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Components.Two.Debug;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics.Layout;

namespace Synesthesia.Engine.Graphics.Two.Container;

public class InternalGameContainer2D : CompositeDrawable2D
{
    public DrawableScene2D DrawableScene2D { get; private set; } = null!;
    private EngineDebugOverlay debugOverlay = null!;

    protected override void OnLoading()
    {
        Game.ON_HOT_RELOAD.Subscribe(types =>
        {
            var frameCounterVisible = debugOverlay.FrameCounterVisible;
            var statisticsPaneLVisible = debugOverlay.StatisticsPanelVisible;
            var audioLevelsVisible = debugOverlay.AudioLevelsVisible;
            debugOverlay.Dispose();

            AddChild(debugOverlay = new EngineDebugOverlay
            {
                RelativeSizeAxes = Axes.Both,
                FrameCounterVisible = frameCounterVisible,
                StatisticsPanelVisible = statisticsPaneLVisible,
                AudioLevelsVisible = audioLevelsVisible,
            });

            debugOverlay.PushPopup("Apply Hot Reload Changes", $"{types.Length} classes swapped");
        });

        Children =
        [
            DrawableScene2D = new DrawableScene2D
            {
                RelativeSizeAxes = Axes.Both,
            },
            debugOverlay = new EngineDebugOverlay
            {
                RelativeSizeAxes = Axes.Both,
            },
        ];

        DependencyContainer.AddSingleton(debugOverlay);
    }
}
