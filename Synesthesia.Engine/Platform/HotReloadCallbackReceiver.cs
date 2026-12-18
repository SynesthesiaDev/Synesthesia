// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace Synesthesia.Engine.Platform;

internal static class HotReloadCallbackReceiver
{
    public static event Action<Type[]>? CompilationFinished;
    public static void UpdateApplication(Type[]? updatedTypes) => CompilationFinished?.Invoke(updatedTypes);
}
