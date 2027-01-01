// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace Synesthesia.Localization;

public record PluralString(string Base, string? Zero = null, string? One = null, string? Two = null, string? Few = null, string? Many = null);
