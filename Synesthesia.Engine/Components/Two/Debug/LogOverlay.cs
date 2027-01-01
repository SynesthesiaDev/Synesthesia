// Copyright (c) 2027 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Threading.Threads;
using Synesthesia.Engine.Timing;
using Synesthesia.Localization;
using Synesthesia.Utils.Events;

namespace Synesthesia.Engine.Components.Two.Debug;

public class LogOverlay : CompositeDrawable2D
{
    private FillFlowContainer2D logContainer = null!;
    private EventSubscriber<Logger.LogEvent> logCallback = null!;

    [Injected]
    private UpdateThread updateThread = null!;

    private const int max_messages = 10;
    private const long message_lifespan = 5000;

    protected override void OnLoading()
    {
        Children =
        [
            logContainer = new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Spacing = 10f,
            }
        ];

        base.OnLoading();
    }

    protected override void LoadComplete()
    {
        logCallback = Logger.ON_LOG.Subscribe(e =>
        {
            if (!IsLoaded) return;

            var message = new Message(e.Category, e.Message, e.Severity, Environment.TickCount64 + message_lifespan);
            updateThread.Schedule(() =>
            {
                if (logContainer.Children.Count() > max_messages)
                {
                    logContainer.RemoveChild(logContainer.Children.First());
                }

                logContainer.AddChild(message);
            });
        });

        base.LoadComplete();
    }

    protected internal override void OnUpdate(FrameInfo frameInfo)
    {
        base.OnUpdate(frameInfo);

        foreach (var child in logContainer.Children)
        {
            var message = (Message)child;
            if (message.IsDisposing || Environment.TickCount64 < message.ExpiresAt) continue;

            message.IsDisposing = true;
            child.FadeTo(0f, 500, Easing.Out).ThenDispose(message);
        }
    }

    protected override void Dispose(bool isDisposing)
    {
        logCallback.Dispose();
        base.Dispose(isDisposing);
    }

    private class Message(Logger.LogCategory Category, LocalizableString message, Logger.LogSeverity severity, long expiresAtMs) : CompositeDrawable2D
    {
        public readonly long ExpiresAt = expiresAtMs;
        public bool IsDisposing { get; set; }

        protected override void OnLoading()
        {
            AutoSizeAxes = Axes.Both;
            Children =
            [
                new FillFlowContainer2D
                {
                    AutoSizeAxes = Axes.Both,
                    Direction = Direction.Horizontal,
                    Spacing = 10f,
                    Children =
                    [
                        new Text2D
                        {
                            Text = $"[{Category.Name}]",
                            Weight = FontWeight.Bold,
                            Color = Color.FromHex(severity.DebugOverlayColor)
                        },
                        new Text2D
                        {
                            Text = message,
                            Color = Color.FromHex(severity.DebugOverlayColor)
                        },
                    ]
                },

                new Box2D
                {
                    RelativeSizeAxes = Axes.Both,
                    Color = Color.Black,
                    Alpha = 0.3f
                }
            ];

            base.OnLoading();
        }
    }
}
