// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Level.Components;

namespace Synesthesia.Level;

public record Entity(string Id, Transform Transform, EntityComponentPatch ComponentPatch)
{

}
