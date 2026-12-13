// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Codon.Binary;
using DotNetty.Buffers;

namespace Synesthesia.Level.Components;

public abstract record EntityComponent : IRegistryItem
{
    public void Encode(IByteBuffer buffer) => GetCodec().Write(buffer, this);
    public EntityComponent Decode(IByteBuffer buffer) => GetCodec().Read(buffer);

    public abstract IBinaryCodec<EntityComponent> GetCodec();
}
