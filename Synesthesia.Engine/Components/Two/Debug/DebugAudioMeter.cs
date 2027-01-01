// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Audio;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Timing;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components.Two.Debug;

public class DebugAudioMeter : CompositeDrawable2D
{
    public readonly State<BassAudioHandler?> AudioSource = new State<BassAudioHandler?>(null);

    private DefaultProgressBar right = null!;
    private DefaultProgressBar left = null!;

    private ThrottledUpdater throttledUpdater = new ThrottledUpdater(100);

    protected internal override void OnUpdate(FrameInfo frameInfo)
    {
        if (AudioSource.Value != null)
        {
            if (throttledUpdater.TryUpdate(frameInfo.Delta))
            {
                var peak = AudioSource.Value.Peak;
                left.Current.Value = peak.PeakLeft;
                right.Current.Value = peak.PeakRight;
            }
        }

        base.OnUpdate(frameInfo);
    }

    protected override void OnLoading()
    {
        Children =
        [
            new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Spacing = 10f,
                Direction = Direction.Horizontal,
                Children =
                [
                    new AudioLevelText
                    {
                        Color = EngineBranding.TEXT2,
                        Source = AudioSource.Value,
                    },
                    new FillFlowContainer2D
                    {
                        AutoSizeAxes = Axes.Both,
                        Spacing = 5f,
                        Direction = Direction.Vertical,
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        Children =
                        [
                            left = new DefaultProgressBar
                            {
                                Size = new Vector2(64, 4),
                            },
                            right = new DefaultProgressBar
                            {
                                Size = new Vector2(64, 4),
                            },
                        ]
                    },
                ],
            },
        ];
        base.OnLoading();
    }

    private class AudioLevelText : Text2D
    {
        public BassAudioHandler? Source { get; set; }

        private double lastLevel = double.NaN;

        private ThrottledUpdater throttledUpdater = new(20);

        protected internal override void OnUpdate(FrameInfo frameInfo)
        {
            if (throttledUpdater.TryUpdate(frameInfo.Delta))
            {
                if (Source?.Peak.Peak == null)
                {
                    if (!string.Equals(ResolvedText, "-Inf", StringComparison.Ordinal)) Text = "-Inf";
                    return;
                }

                var currentLevel = MathUtil.LevelToDb(Source.Peak.Peak);

                if (!Precision.IsSame(currentLevel, lastLevel, 0.1))
                {
                    lastLevel = currentLevel;
                    Text = currentLevel <= -90 ? "-Inf" : $"{currentLevel:F1}db";
                }
            }

            base.OnUpdate(frameInfo);
        }
    }

    protected override void Dispose(bool isDisposing)
    {
        AudioSource.Dispose();
        base.Dispose(isDisposing);
    }
}
