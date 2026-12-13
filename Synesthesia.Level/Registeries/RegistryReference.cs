// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Codon.Binary;

namespace Synesthesia.Level.Registeries;

public record RegistryReference(string Id, Type Type, IBinaryCodec<IRegistryItem> Codec);

