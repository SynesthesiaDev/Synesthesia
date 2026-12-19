// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Codon.Codec;
using SynesthesiaDev.ConfigLibrary;

namespace Synesthesia.Demo;

public record DemoConfig(string? LastViewedDemoClass) : IConfigModel
{
    public static readonly DemoConfig DEFAULT = new DemoConfig(LastViewedDemoClass: null);

    public static readonly Codec<DemoConfig> CODEC = StructCodec.For<DemoConfig>()
        .Field("LastViewedDemoClass", Codecs.STRING.Optional(), c => c.LastViewedDemoClass.ToOptional())
        .Build(last => new DemoConfig(last.Value));
}
