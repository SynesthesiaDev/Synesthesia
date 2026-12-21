// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Util.Pooling;

namespace Synesthesia.Engine.Util.StateManagement;

public class State<T>(T defaultValue) : IState<T>
{
    private T current = defaultValue;
    private List<State<T>>? peers;

    public T Default { get; } = defaultValue;
    public event Action<StateChangedEvent<T>>? ValueChanged;

    public bool IsDisposed { get; private set; }

    public override string ToString() => $"State<{typeof(T).Name}>(Default={Default}, Value={Value}, Peers={peers?.Count}, IsDisposed={IsDisposed})";

    public T Value
    {
        get => current;
        set => setValue(value);
    }

    public IState<T> Ref
    {
        set => BindTo((State<T>)value);
    }

    private void setValue(T value)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, "State is already disposed");
        if (EqualityComparer<T>.Default.Equals(current, value)) return;

        var old = current;
        current = value;
        ValueChanged?.Invoke(new StateChangedEvent<T>(old, current));

        if (peers == null) return;

        using var snapshot = Snapshot.Rent(peers);
        foreach (ref State<T> state in snapshot.Span)
        {
            state.setValue(value);
        }
    }

    public void TriggerChange()
    {
        ValueChanged?.Invoke(new StateChangedEvent<T>(current, current));
    }

    public void BindTo(State<T> other)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, "State is already disposed");
        if (ReferenceEquals(other, this)) throw new InvalidOperationException("Cannot bind to self");
        if (peers?.Contains(other) == true) return;

        (peers ??= []).Add(other);
        (other.peers ??= []).Add(this);

        setValue(other.current);
    }

    public void UnbindAll()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, "State is already disposed");
        if (peers == null) return;
        foreach (var p in peers.ToArray()) Unbind(p);
    }

    public void Unbind(State<T> other)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, "State is already disposed");
        peers?.Remove(other);
        other.peers?.Remove(this);
    }

    public IDisposable OnChange(Action<StateChangedEvent<T>> onChange, bool runNow = false)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, "State is already disposed");
        ValueChanged += onChange;
        if (runNow) onChange(new StateChangedEvent<T>(current, current));
        return new StateSubscriber(() => ValueChanged -= onChange);
    }

    public IState<T> GetBoundCopy()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, "State is already disposed");
        var copy = new State<T>(Default);
        copy.BindTo(this);
        return copy;
    }

    public void Dispose()
    {
        if(IsDisposed) return;

        UnbindAll();
        ValueChanged = null;
        IsDisposed = true;
    }

}
