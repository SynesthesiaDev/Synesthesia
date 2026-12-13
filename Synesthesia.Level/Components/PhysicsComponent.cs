// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Codon.Binary;

namespace Synesthesia.Level.Components;

public record PhysicsComponent(float Gravity, float Mass) : EntityComponent
{
    public static readonly IBinaryCodec<PhysicsComponent> BINARY_CODEC = BinaryCodecs.For<PhysicsComponent>()
        .Field(BinaryCodecs.FLOAT, c => c.Gravity)
        .Field(BinaryCodecs.FLOAT, c => c.Mass)
        .Build((gravity, mass) => new PhysicsComponent(gravity, mass));

    public override IBinaryCodec<EntityComponent> GetCodec() => (IBinaryCodec<EntityComponent>)BINARY_CODEC;
}
