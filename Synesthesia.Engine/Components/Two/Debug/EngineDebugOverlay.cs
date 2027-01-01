// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Input.ActionBindings;
using Synesthesia.Engine.Timing;
using Synesthesia.Utils;
using Synesthesia.Utils.Extensions;

namespace Synesthesia.Engine.Components.Two.Debug;

public class EngineDebugOverlay : CompositeDrawable2D
{
    private const long toggle_animation_length = 100;
    private const Easing toggle_animation_easing = Easing.Linear;

    public static Anchor OverlayAnchor { get; set; } = Anchor.TopLeft;

    private readonly PlatformActionBinding toggleFrameCounter = new ActionBindingBuilder()
        .AddKeyboard(Key.F1, Key.LControl)
        .Build();

    private readonly PlatformActionBinding toggleStatisticsPanel = new ActionBindingBuilder()
        .AddKeyboard(Key.F2, Key.LControl)
        .Build();

    private readonly PlatformActionBinding toggleAudioLevels = new ActionBindingBuilder()
        .AddKeyboard(Key.F3, Key.LControl)
        .Build();

    private readonly PlatformActionBinding toggleLogOverlay = new ActionBindingBuilder()
        .AddKeyboard(Key.F4, Key.LControl)
        .Build();

    private Dictionary<PlatformActionBinding, Drawable2D> engineDebugElements = [];

    protected internal override void OnUpdate(FrameInfo frameInfo)
    {
        if (!Visible) return;
        base.OnUpdate(frameInfo);
    }

    private FrameCounter frameCounter = null!;
    private StatisticsPanel statisticsPanel = null!;
    private AudioLevels audioLevels = null!;
    private DebugPopup debugPopup = null!;
    private LogOverlay logOverlay = null!;
    private readonly int offset = OverlayAnchor.HasFlagFast(Anchor.Left) ? 10 : -10;

    public bool FrameCounterVisible
    {
        get => IsLoaded ? frameCounter.Visible : field;
        set
        {
            field = value;
            if (IsLoaded)
            {
                frameCounter.Visible = value;
            }
        }
    } = true;

    public bool StatisticsPanelVisible
    {
        get => IsLoaded ? statisticsPanel.Visible : field;
        set
        {
            field = value;
            if (IsLoaded)
            {
                statisticsPanel.Visible = value;
            }
        }
    } = false;

    public bool AudioLevelsVisible
    {
        get => IsLoaded ? audioLevels.Visible : field;
        set
        {
            field = value;
            if (IsLoaded)
            {
                audioLevels.Visible = value;
            }
        }
    } = false;

    public bool LogOverlayVisible
    {
        get => IsLoaded ? logOverlay.Visible : field;
        set
        {
            field = value;
            if (IsLoaded)
            {
                logOverlay.Visible = value;
            }
        }
    } = true;

    protected override void OnLoading()
    {
        Visible = true;
        Children =
        [
            new Container2D
            {
                RelativeSizeAxes = Axes.Both,
                Anchor = OverlayAnchor,
                Origin = OverlayAnchor,
                Children =
                [
                    new FillFlowContainer2D
                    {
                        Position = new Vector2(offset, 10),
                        AutoSizeAxes = Axes.Both,
                        Direction = Direction.Vertical,
                        Anchor = OverlayAnchor,
                        Origin = OverlayAnchor,
                        Spacing = 10f,
                        Children =
                        [
                            frameCounter = new FrameCounter
                            {
                                Visible = FrameCounterVisible,
                                Anchor = Anchor.TopLeft,
                                Origin = Anchor.TopLeft,
                            },
                            statisticsPanel = new StatisticsPanel
                            {
                                Visible = StatisticsPanelVisible,
                                Anchor = Anchor.TopLeft,
                                Origin = Anchor.TopLeft,
                            },
                            audioLevels = new AudioLevels
                            {
                                Visible = AudioLevelsVisible,
                                Anchor = Anchor.TopLeft,
                                Origin = Anchor.TopLeft,
                            }
                        ],
                    },
                ],
            },

            debugPopup = new DebugPopup
            {
                Anchor = Anchor.BottomCentre,
                Origin = Anchor.BottomCentre,
                Y = -60,
                Visible = false,
            },
            logOverlay = new LogOverlay
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.BottomLeft,
                Origin = Anchor.BottomLeft,
                Position = new Vector2(10, -10),
                Visible = LogOverlayVisible,
            }
        ];

        base.OnLoading();
    }

    public void PushPopup(string title, string text) => debugPopup.Push(title, text);

    protected override void LoadComplete()
    {
        engineDebugElements = Maps.Of<PlatformActionBinding, Drawable2D>
        (
            (toggleFrameCounter, frameCounter),
            (toggleStatisticsPanel, statisticsPanel),
            (toggleAudioLevels, audioLevels),
            (toggleLogOverlay, logOverlay)
        );

        foreach (var (binding, _) in engineDebugElements)
        {
            binding.Register();
        }
    }

    protected override void Dispose(bool isDisposing)
    {
        toggleFrameCounter.Dispose();
        toggleStatisticsPanel.Dispose();
        toggleAudioLevels.Dispose();
        base.Dispose(isDisposing);
    }

    protected internal override bool OnPlatformBindingDown(PlatformActionBinding e)
    {
        var drawable = engineDebugElements.GetOrNull(e);
        if (drawable == null) return false;

        if (drawable.Visible)
        {
            drawable.FadeTo(0f, toggle_animation_length, toggle_animation_easing).ThenHide(drawable);
        }
        else
        {
            drawable.Visible = true;
            drawable.FadeFromTo(0f, 1f, toggle_animation_length, toggle_animation_easing);
        }

        return true;
    }
}
