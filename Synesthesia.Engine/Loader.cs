// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Diagnostics;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Util.Future;
using Synesthesia.Utils.Events;
using Synesthesia.Utils.Tasks;

namespace Synesthesia.Engine;

public class Loader
{
    private Queue<LoadTask> queue = new Queue<LoadTask>();

    public long TasksFinished { get; private set; }
    public long TasksTotal { get; private set; }

    public readonly EventDispatcher<LoadTask> OnTask = new EventDispatcher<LoadTask>();
    public readonly EventDispatcher<Nothing> AllFinished = new EventDispatcher<Nothing>();

    public void Load<T>(T drawable, Action<T>? finished = null, bool showProgress = true) where T : Drawable
    {
        var name = drawable.GetType().Name;
        var task = new LoadTask($"Load {name}", drawable.Load, () => finished?.Invoke(drawable), showProgress);

        Push(task);
    }

    public void CacheDrawable<T>(T drawable, Action<T>? finished = null, bool showProgress = true) where T : Drawable
    {
        var name = drawable.GetType().Name;
        var task = new LoadTask($"{name}", drawable.Load, () =>
        {
            finished?.Invoke(drawable);
            DependencyContainer.AddSingleton(drawable);
        }, showProgress);

        Push(task);
    }

    public void Push(LoadTask task)
    {
        queue.Enqueue(task);
        TasksTotal = queue.Count(x => x.ShowProgress);
    }

    public void Push(string name, Action perform, Action? finished = null, bool showProgress = true)
    {
        queue.Enqueue(new LoadTask(name, perform, finished, showProgress));
        TasksTotal = queue.Count(x => x.ShowProgress);
    }

    public void Run()
    {
        Task.Run(() =>
        {
            try
            {
                foreach (var task in queue)
                {
                    OnTask.Dispatch(task);

                    var sw = new Stopwatch();
                    sw.Start();

                    Logger.Verbose($"Running '{task.Name}'..", Logger.Runtime);
                    task.Perform.Invoke();
                    sw.Stop();
                    Logger.Verbose($"'{task.Name}' took {sw.ElapsedMilliseconds}ms.", Logger.Runtime);
                    TasksFinished++;
                }
            }
            catch (Exception e)
            {
                Logger.Exception(e, Logger.Runtime);
            }
        }).Then(() => AllFinished.Dispatch(Nothing.INSTANCE));
    }

    public record LoadTask(string Name, Action Perform, Action? Finished, bool ShowProgress = true)
    {
        public override string ToString() => $"LoadTask(Name={Name})";
    }
}
