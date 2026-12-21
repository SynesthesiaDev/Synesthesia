// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Components;

public interface ICanBeDisabled
{
    State<bool> Disabled { get; }
}
