// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Level.Components;

namespace Synesthesia.Level.Registeries;

public static class EntityComponents
{
    public static readonly EntityComponentRegistry REGISTRY = new EntityComponentRegistry();

    public static readonly RegistryReference PHYSICS = REGISTRY.Add("engine:physics", PhysicsComponent.BINARY_CODEC);
}
