// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using DotNetty.Buffers;
using Synesthesia.Level.Components;

namespace Synesthesia.Level;

public interface IRegistryItem
{
    void Encode(IByteBuffer buffer);
    EntityComponent Decode(IByteBuffer buffer);
}
