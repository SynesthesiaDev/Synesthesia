// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Runtime.InteropServices;
using ManagedBass;

namespace Synesthesia.Engine.Audio;

public sealed class PcmReader
{
    private readonly DecodedPcm pcm;
    private readonly bool looping;
    private int position;
    private int pendingSeek = -1;

    public StreamProcedure Procedure { get; }
    public int Position => Volatile.Read(ref position);
    public int Length => pcm.Data.Length;

    public PcmReader(DecodedPcm pcm, bool looping)
    {
        this.pcm = pcm;
        this.looping = looping;
        Procedure = read; // keep in field otherwise gc blablabla you get it
    }

    public void SeekFrame(long frame)
    {
        var frames = pcm.Data.Length / pcm.Channels;
        var clamped = (int)Math.Clamp(frame, 0, frames);
        Interlocked.Exchange(ref pendingSeek, clamped * pcm.Channels);
    }

    private int read(int handle, IntPtr buffer, int length, IntPtr user)
    {
        var seek = Interlocked.Exchange(ref pendingSeek, -1);
        if (seek >= 0) Volatile.Write(ref position, seek);

        var data = pcm.Data;
        var wanted = length / sizeof(float);
        var written = 0;

        while (written < wanted)
        {
            var n = Math.Min(wanted - written, data.Length - position);
            if (n > 0)
            {
                Marshal.Copy(data, position, buffer + written * sizeof(float), n);
                position += n;
                written += n;
            }

            if (position >= data.Length)
            {
                if (!looping) return written * sizeof(float) | unchecked((int)0x80000000); // end of stream
                position = 0;
            }
        }

        return written * sizeof(float);
    }
}
