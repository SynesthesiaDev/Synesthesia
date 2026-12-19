// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Runtime.InteropServices;

namespace Synesthesia.Engine.Util.StateManagement;

[StructLayout(LayoutKind.Auto)]
public readonly struct StateChangedEvent<T>(T oldValue, T newValue)
{
    public readonly T OldValue = oldValue;
    public readonly T NewValue = newValue;
}
