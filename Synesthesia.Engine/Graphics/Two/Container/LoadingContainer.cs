// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Util.Future;
using Synesthesia.Utils.Events;

namespace Synesthesia.Engine.Graphics.Two.Container;

public abstract class LoadingContainer : Container2D
{
    private readonly EventSubscriber<Loader.LoadTask> subscriber;
    private readonly EventSubscriber<Nothing> finished;

    protected LoadingContainer(Loader loader)
    {
        subscriber = loader.OnTask.Subscribe(e => OnTask(e));
        finished = loader.AllFinished.Subscribe(_ => OnFinished());
    }

    protected abstract void OnTask(Loader.LoadTask task);
    protected abstract void OnFinished();

}
