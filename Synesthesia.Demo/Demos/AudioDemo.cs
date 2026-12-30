// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine;
using Synesthesia.Engine.Audio;
using Synesthesia.Engine.Audio.Effects;
using Synesthesia.Engine.Components.Two.Debug;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Resources;
using Synesthesia.Engine.Timing;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class AudioDemo : DemoSceneDrawable2D
{
    private DefaultButton button = null!;
    private static readonly Vector2 button_size = new Vector2(440, 52);
    private bool playing;

    [Injected]
    private IResourceStore<AudioBuffer> audioResourceStore = null!;

    [Injected]
    private Game game = null!;

    private Sound sound = null!;
    private AudioMixer master = null!;
    private DefaultSlidebar progressSlidebar = null!;
    private SoundInstance? instance;
    private readonly State<float> progress = new State<float>(0f);
    private readonly State<float> volume = new State<float>(1.0f);
    private readonly State<float> panning = new State<float>(0f);
    private readonly State<float> pitch = new State<float>(1f);
    private readonly State<bool> wasapi = new State<bool>(true);
    private readonly State<float> lowpass = new State<float>(LowpassAudioEffect.MAX_LOWPASS_CUTOFF_HZ);
    private readonly State<float> highpass = new State<float>(0f);
    private LowpassAudioEffect? lowpassEffect;
    private HighpassAudioEffect? highpassEffect;

    protected override void OnLoading()
    {
        var audioBuffer = audioResourceStore.Get("Synesthesia.Resources.Audio.ghost.mp3");
        sound = new Sound(audioBuffer)
        {
            PlaybackMode = PlaybackMode.Streamed
        };
        master = game.MasterAudioMixer;

        Children =
        [
            new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Spacing = 15f,

                Children =
                [
                    new AudioLevels
                    {
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                    },
                    progressSlidebar = new DefaultSlidebar
                    {
                        Size = new Vector2(440, 21),
                        Current = { Ref = progress },
                        Min = 0f,
                        Max = 1f,
                        Precision = 0.01f,
                    },
                    button = new DefaultButton
                    {
                        Size = button_size,
                        Text = "Play",
                        OnClick = playPause,
                        Style = DefaultComponentColors.SECONDARY,
                    },
                    new LabelledSlidebar
                    {
                        Text = "Volume",
                        Size = button_size,
                        Current = { Ref = volume },
                        Min = 0f,
                        Max = 1f,
                        Precision = 0.01f,
                    },
                    new LabelledSlidebar
                    {
                        Text = "Panning",
                        Size = button_size,
                        Current = { Ref = panning },
                        Min = -1f,
                        Max = 1f,
                        Precision = 0.01f,
                    },
                    new LabelledSlidebar
                    {
                        Text = "Pitch",
                        Size = button_size,
                        Current = { Ref = pitch },
                        Min = 0f,
                        Max = 2f,
                        Precision = 0.01f,
                    },
                    new LabelledSlidebar
                    {
                        Text = "Lowpass Filter",
                        Size = button_size,
                        Current = { Ref = lowpass },
                        Min = 0f,
                        Max = LowpassAudioEffect.MAX_LOWPASS_CUTOFF_HZ,
                        Precision = 1f,
                    },
                    new LabelledSlidebar
                    {
                        Text = "Highpass Filter",
                        Size = button_size,
                        Current = { Ref = highpass },
                        Min = 0f,
                        Max = HighpassAudioEffect.MAX_HIGHPASS_CUTOFF_HZ,
                        Precision = 1f,
                    },
                    new LabelledToggle
                    {
                        Text = "Use WASAPI (realtime audio)",
                        Size = button_size,
                        Checked = { Ref = wasapi },
                        Disabled = { Value = !OperatingSystem.IsWindows() }
                    }
                ],
            }
        ];
    }

    protected override void LoadComplete()
    {
        volume.OnChange(e => instance?.Volume = e.NewValue, true);
        panning.OnChange(e => instance?.Panning = e.NewValue, true);
        pitch.OnChange(e => instance?.Pitch = e.NewValue, true);
        wasapi.OnChange(e => game.AudioManager.UseWasapi = e.NewValue);

        progressSlidebar.OnDragged.Subscribe(e =>
        {
            if (instance == null) return;
            instance.Seek(e * instance.Sound.Length);
        });

        wasapi.Value = game.AudioManager.UseWasapi;

        base.LoadComplete();
    }

    private void playPause()
    {
        playing = !playing;
        button.Text = playing ? "Pause" : "Play";

        if (instance == null)
        {
            if (playing)
            {
                instance = master.Play(sound, volume.Value);
                master.AddEffect(lowpassEffect = new LowpassAudioEffect(0f));
                master.AddEffect(highpassEffect = new HighpassAudioEffect(0f));
                lowpassEffect.Cutoff.BindTo(lowpass);
                highpassEffect.Cutoff.BindTo(highpass);
            }
        }
        else
        {
            instance?.Toggle();
        }
    }

    protected override void OnUpdate(FrameInfo frameInfo)
    {
        if (instance != null)
        {
            progress.Value = instance.Progress;
        }

        base.OnUpdate(frameInfo);
    }

    protected override void Dispose(bool isDisposing)
    {
        instance?.Stop();

        lowpass.Dispose();
        highpass.Dispose();
        wasapi.Dispose();
        progress.Dispose();
        volume.Dispose();
        panning.Dispose();
        pitch.Dispose();
        instance?.Dispose();
        sound.Dispose();
        master.RemoveAndDisposeAllEffects();

        base.Dispose(isDisposing);
    }
}
