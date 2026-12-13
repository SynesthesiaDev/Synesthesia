// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Codon.Binary;

namespace Synesthesia.Level;

public record Transform(Vector3 Position, Vector3 Size, Vector3 Scale, Quaternion Rotation)
{
    public static readonly IBinaryCodec<Transform> BINARY_CODEC = BinaryCodecs.For<Transform>()
        .Field(BinaryCodecs.VECTOR_3, c => c.Position)
        .Field(BinaryCodecs.VECTOR_3, c => c.Size)
        .Field(BinaryCodecs.VECTOR_3, c => c.Scale)
        .Field(BinaryCodecs.QUATERNION, c => c.Rotation)
        .Build((position, size, scale, rotation) => new Transform(position, size, scale, rotation));
}
