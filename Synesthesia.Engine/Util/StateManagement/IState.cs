// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace Synesthesia.Engine.Util.StateManagement;

public interface IState<T> : IDisposable, IDisposableState
{
    T Value { get; }
    T Default { get; }

    IDisposable OnChange(Action<StateChangedEvent<T>> onChange, bool runNow = false);
    event Action<StateChangedEvent<T>>? ValueChanged;

    IState<T> GetBoundCopy();
}
