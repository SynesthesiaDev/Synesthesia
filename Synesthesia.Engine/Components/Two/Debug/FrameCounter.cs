// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Threading;
using Synesthesia.Engine.Timing;
using Synesthesia.Engine.Util;

namespace Synesthesia.Engine.Components.Two.Debug;

public class FrameCounter : EngineDebugElement
{
    [Injected]
    private Game game = null!;

    private Box2D backgroundBox = null!;

    protected override void OnLoading()
    {
        Size = new Vector2(310, 124);
        Children =
        [
            new Container2D
            {
                RelativeSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Children =
                [
                    backgroundBox = new Box2D
                    {
                        RelativeSizeAxes = Axes.Both,
                        Color = EngineBranding.BACKGROUND2,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        CornerRadius = 10,
                    },
                    new FillFlowContainer2D
                    {
                        AutoSizeAxes = Axes.Both,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Children =
                        [
                            new HeaderComponent(EngineLocalization.DEBUG_OVERLAY_FRAME_COUNTER_TITLE),
                            new PerformanceMonitorElement(game.RenderThread),
                            new PerformanceMonitorElement(game.UpdateThread),
                            new PerformanceMonitorElement(game.InputThread),
                            new PerformanceMonitorElement(game.AudioThread),
                        ],
                        Direction = Direction.Vertical,
                    },
                ],
            },
        ];
    }

    protected internal override void OnUpdate(FrameInfo frameInfo)
    {
        if (!Visible) return;
        base.OnUpdate(frameInfo);
    }

    protected internal override bool OnHover(IPositionalInputEvent e)
    {
        backgroundBox.FadeColorTo(EngineBranding.BACKGROUND3, 150, Easing.OutQuad);
        return true;
    }

    protected internal override void OnHoverLost(IPositionalInputEvent e)
    {
        backgroundBox.FadeColorTo(EngineBranding.BACKGROUND2, 150, Easing.InQuad);
    }

    private class PerformanceMonitorElement(ThreadRunner thread) : CompositeDrawable2D
    {
        private double lastFps;
        private double lastFrameTime;

        private long maxFps = thread.ActiveUpdateRate.Value;

        private Text2D fpsText = null!;
        private Text2D frameTimeText = null!;
        private Text2D maxFpsText = null!;

        private IDisposable activeThreadState = null!;

        protected override void OnLoading()
        {
            var name = thread.Type switch
            {
                ThreadType.Draw => EngineLocalization.DEBUG_OVERLAY_FRAME_COUNTER_DRAW,
                ThreadType.Update => EngineLocalization.DEBUG_OVERLAY_FRAME_COUNTER_UPDATE,
                ThreadType.Input => EngineLocalization.DEBUG_OVERLAY_FRAME_COUNTER_INPUT,
                ThreadType.Audio => EngineLocalization.DEBUG_OVERLAY_FRAME_COUNTER_AUDIO,
                _ => throw new ArgumentOutOfRangeException(nameof(thread))
            };

            Size = new Vector2(270, 16);

            Children =
            [
                new Container2D
                {
                    RelativeSizeAxes = Axes.Both,
                    Children =
                    [
                        new Text2D
                        {
                            Text = name,
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Color = EngineBranding.TEXT1,
                        },
                        new Container2D
                        {
                            Anchor = Anchor.Centre,
                            Origin = Anchor.CentreRight,
                            AutoSizeAxes = Axes.Both,
                            Children =
                            [
                                fpsText = new Text2D
                                {
                                    Text = string.Empty,
                                    Anchor = Anchor.Centre,
                                    Origin = Anchor.CentreRight,
                                    Color = EngineBranding.TEXT2,
                                },
                                maxFpsText = new Text2D
                                {
                                    Text = $"/{maxFps}",
                                    Anchor = Anchor.Centre,
                                    Origin = Anchor.CentreLeft,
                                    Color = EngineBranding.TEXT2,
                                },
                            ],
                        },
                        frameTimeText = new Text2D
                        {
                            Text = "(± 0.000ms)",
                            Anchor = Anchor.CentreRight,
                            Origin = Anchor.CentreRight,
                            Color = EngineBranding.TEXT1,
                        },
                    ],
                },
            ];
        }

        protected override void LoadComplete()
        {
            activeThreadState = thread.IsActive.OnChange(e =>
            {
                maxFps = e.NewValue ? thread.ActiveUpdateRate.Value : thread.InactiveUpdateRate.Value;
                maxFpsText.Text = $"/{maxFps}";
            });
        }


        protected internal override void OnUpdate(FrameInfo frameInfo)
        {
            var currentFps = thread.Fps;
            var currentFrameTime = thread.FrameTimeDeviance;

            if (!Precision.IsSame(currentFps, lastFps))
            {
                lastFps = currentFps;
                fpsText.Text = $"{currentFps:0}";
            }

            if (!Precision.IsSame(currentFrameTime, lastFrameTime, 0.009))
            {
                lastFrameTime = currentFrameTime;
                frameTimeText.Text = $"(± {currentFrameTime:0.000}ms)";
            }

            base.OnUpdate(frameInfo);
        }

        protected override void Dispose(bool isDisposing)
        {
            activeThreadState.Dispose();
            base.Dispose(isDisposing);
        }
    }
}
