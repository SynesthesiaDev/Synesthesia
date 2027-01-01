// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Localization;

namespace Synesthesia.Engine;

[LocalizationHolder]
public class EngineLocalization
{
    public static readonly LocalizableString DEBUG_OVERLAY_FRAME_COUNTER_TITLE = Loc.Text("Engine.DebugOverlay.FrameCounter.Title", "Frame Counter (Ctrl + F1)");
    public static readonly LocalizableString DEBUG_OVERLAY_FRAME_COUNTER_DRAW = Loc.Text("Engine.DebugOverlay.FrameCounter.Draw", "Draw:");
    public static readonly LocalizableString DEBUG_OVERLAY_FRAME_COUNTER_UPDATE = Loc.Text("Engine.DebugOverlay.FrameCounter.Update", "Update:");
    public static readonly LocalizableString DEBUG_OVERLAY_FRAME_COUNTER_AUDIO = Loc.Text("Engine.DebugOverlay.FrameCounter.Audio", "Audio:");
    public static readonly LocalizableString DEBUG_OVERLAY_FRAME_COUNTER_INPUT = Loc.Text("Engine.DebugOverlay.FrameCounter.Input", "Input:");

    public static readonly LocalizableString DEBUG_OVERLAY_STATISTICS_PANEL_TITLE = Loc.Text("Engine.DebugOverlay.StatisticsPanel.Title", "Statistics Panel (Ctrl + F2)");

    public static readonly LocalizableString DEBUG_OVERLAY_AUDIO_MIXER_TITLE = Loc.Text("Engine.DebugOverlay.AudioMixer.Title", "Audio Mixer (Ctrl + F3)");
}
