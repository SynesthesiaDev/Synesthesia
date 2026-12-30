// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using ManagedBass;
using ManagedBass.Fx;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Audio.Effects;

public class LowpassAudioEffect : AudioEffect<BQFParameters>
{
    public const int MAX_LOWPASS_CUTOFF_HZ = 17640; // nyquist - 1hz

    public readonly State<float> Cutoff;

    public LowpassAudioEffect(float initialCutoff = MAX_LOWPASS_CUTOFF_HZ)
    {
        Cutoff = new State<float>(initialCutoff);

        Parameters = new BQFParameters
        {
            lFilter = BQFType.LowPass,
            fQ = .7f,
            fBandwidth = 0,
            fCenter = initialCutoff
        };

        Cutoff.OnChange(e =>
        {
            Parameters.fCenter = e.NewValue;
            ApplyToStream();
        }, true);

        Cutoff.Value = initialCutoff;
    }

    protected override EffectType GetEffectType() => EffectType.BQF;

    protected override int GetEffectPriority() => 1;

    public override void Dispose()
    {
        Cutoff.Dispose();
    }
}
