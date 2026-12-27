// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using ManagedBass;
using ManagedBass.Mix;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.Statistics;

namespace Synesthesia.Engine.Audio;

public class SoundInstance : IPlaybackAudioControl, IDisposableState
{
    public bool IsDisposed { get; private set; }

    public float Progress
    {
        get
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);

            if (Sound.PlaybackMode == PlaybackMode.Decoded)
            {
                var pcm = Sound.Buffer.PcmData;
                return Math.Clamp(PcmReader!.Position / (float)pcm.Data.Length, 0f, 1f);
            }

            var length = Bass.ChannelGetLength(StreamHandle);
            var position = Bass.ChannelGetPosition(StreamHandle);

            if (length <= 0) return 0f;

            return position < 0 ? 0f : Math.Clamp((float)position / length, 0f, 1f);
        }
    }

    public bool IsPaused { get; private set; }

    public float Pitch
    {
        get;
        set
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);

            field = value;
            Bass.ChannelGetInfo(StreamHandle, out var info);
            Bass.ChannelSetAttribute(StreamHandle, ChannelAttribute.Frequency, info.Frequency * field);
        }
    } = 1f;

    public float Panning
    {
        get
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);

            Bass.ChannelGetAttribute(StreamHandle, ChannelAttribute.Pan, out var pan);
            return pan;
        }
        set
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);

            Bass.ChannelSetAttribute(StreamHandle, ChannelAttribute.Pan, Math.Clamp(value, -1f, 1f));
        }
    }

    public SoundInstance(Sound sound, AudioMixer owningAudioMixer, int streamHandle)
    {
        Sound = sound;
        OwningAudioMixer = owningAudioMixer;
        StreamHandle = streamHandle;

        EngineStatistics.Increment(EngineStatistics.Type.PlayingSounds);
    }

    public float Volume
    {
        get;
        set
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);

            field = value;
            Bass.ChannelSetAttribute(StreamHandle, ChannelAttribute.Volume, field);
        }
    } = 1f;

    public Sound Sound { get; init; }
    public AudioMixer OwningAudioMixer { get; init; }
    public int StreamHandle { get; init; }
    public PcmReader? PcmReader { get; set; } = null;

    public void Seek(double seconds)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);
        seconds = Math.Max(0.0, seconds);

        if (PcmReader != null)
        {
            PcmReader.SeekFrame((long)(seconds * Sound.Buffer.Frequency));
            flushMixerBuffer();
            return;
        }

        Seek(Bass.ChannelSeconds2Bytes(StreamHandle, seconds));
    }

    public void Seek(long bytes)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        if (PcmReader != null)
        {
            // bytes of float PCM -> frames
            PcmReader.SeekFrame(bytes / (sizeof(float) * Sound.Buffer.Channels));
            flushMixerBuffer();
            return;
        }

        BassMix.ChannelSetPosition(StreamHandle, bytes, PositionFlags.Bytes | PositionFlags.MixerReset);
    }

    private void flushMixerBuffer() => BassMix.ChannelSetPosition(StreamHandle, 0, PositionFlags.Bytes | PositionFlags.MixerReset);

    public void Pause()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        BassMix.ChannelAddFlag(StreamHandle, BassFlags.MixerChanPause);
        IsPaused = true;
    }

    public void Toggle()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        if (IsPaused)
            Resume();
        else
            Pause();
    }

    public void Resume()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        BassMix.ChannelRemoveFlag(StreamHandle, BassFlags.MixerChanPause);
        IsPaused = false;
    }

    public void Restart()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        Seek(Sound.RestartPoint);
        IsPaused = false;
    }

    public void Stop()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        Bass.ChannelStop(StreamHandle);
    }

    public void Dispose()
    {
        if (IsDisposed) return;
        IsDisposed = true;

        BassMix.MixerRemoveChannel(StreamHandle);
        Bass.StreamFree(StreamHandle);
        EngineStatistics.Decrement(EngineStatistics.Type.PlayingSounds);
    }
}
