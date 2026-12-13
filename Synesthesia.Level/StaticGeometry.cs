// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Codon.Binary;
using Codon.Optionals;

namespace Synesthesia.Level;

public record StaticGeometry(string ModelIdentifier, string MaterialIdentifier, Transform Transform, string? CustomId)
{
    public static readonly IBinaryCodec<StaticGeometry> BINARY_CODEC = BinaryCodecs.For<StaticGeometry>()
        .Field(BinaryCodecs.STRING, c => c.ModelIdentifier)
        .Field(BinaryCodecs.STRING, c => c.MaterialIdentifier)
        .Field(Transform.BINARY_CODEC, c => c.Transform)
        .Field(BinaryCodecs.STRING.Optional(), c => Optional.Of<string>(c.CustomId))
        .Build((modelidentifier, materialidentifier, transform, customid) => new StaticGeometry(modelidentifier, materialidentifier, transform, customid.ToNullableClass()));
}
