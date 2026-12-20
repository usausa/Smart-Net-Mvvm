namespace Smart.Mvvm.ViewModels;

using System.Diagnostics;

using Smart.Mvvm.Internal;

[DebuggerDisplay("Count = {" + nameof(Count) + "}")]
public sealed class Disposables : IDisposable
{
    private const int DefaultCapacity = 16;

    private PooledList<IDisposable>? disposables;

    private bool disposed;

    internal static Disposables Closed { get; } = new() { disposed = true };

    private int Count => disposables?.Count ?? 0;

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        var localDisposables = disposables;
        if (localDisposables is null)
        {
            return;
        }

        disposables = null;
        try
        {
            DisposeFrom(localDisposables, 0);
        }
        finally
        {
            localDisposables.Dispose();
        }
    }

    public void Add(IDisposable disposable)
    {
        if (disposed)
        {
            disposable.Dispose();
            return;
        }

        disposables ??= new PooledList<IDisposable>(DefaultCapacity);
        disposables.Add(disposable);
    }

    private static void DisposeFrom(PooledList<IDisposable> list, int start)
    {
        for (var i = start; i < list.Count; i++)
        {
            var completed = false;
            try
            {
                list[i].Dispose();
                completed = true;
            }
            finally
            {
                if (!completed)
                {
                    DisposeFrom(list, i + 1);
                }
            }
        }
    }
}
