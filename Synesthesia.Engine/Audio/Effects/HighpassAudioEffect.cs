// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using ManagedBass;
using ManagedBass.Fx;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Audio.Effects;

public class HighpassAudioEffect : AudioEffect<BQFParameters>
{
    public const int MIN_HIGHPASS_CUTOFF_HZ = 10;
    public const int MAX_HIGHPASS_CUTOFF_HZ = 18000;

    public readonly State<float> Cutoff;

    public HighpassAudioEffect(float initialCutoff = MIN_HIGHPASS_CUTOFF_HZ)
    {
        Cutoff = new State<float>(initialCutoff);

        Parameters = new BQFParameters
        {
            lFilter = BQFType.HighPass,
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
