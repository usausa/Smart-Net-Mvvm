namespace Smart.Mvvm.ViewModels;

public sealed class DisposablesTests
{
    //------------------------------------------------------------
    // Dispose
    //------------------------------------------------------------

    [Fact]
    public void DisposeDisposesAllWhenOneThrows()
    {
        using var disposables = new Disposables();
        using var first = new TestDisposable();
        using var failing = new TestDisposable(static () => throw new InvalidOperationException());
        using var last = new TestDisposable();
        disposables.Add(first);
        disposables.Add(failing);
        disposables.Add(last);

        Assert.Throws<InvalidOperationException>(disposables.Dispose);

        Assert.Equal(1, first.DisposeCount);
        Assert.Equal(1, last.DisposeCount);
    }

    [Fact]
    public void DisposeAgainAfterExceptionDoesNotDisposeTwice()
    {
        var disposables = new Disposables();
        using var first = new TestDisposable();
        using var failing = new TestDisposable(static () => throw new InvalidOperationException());
        disposables.Add(first);
        disposables.Add(failing);
        Assert.Throws<InvalidOperationException>(disposables.Dispose);

        disposables.Dispose();

        Assert.Equal(1, first.DisposeCount);
        Assert.Equal(1, failing.DisposeCount);
    }

    [Fact]
    public void DisposeThrowsLastExceptionWhenSeveralThrow()
    {
        using var disposables = new Disposables();
        using var invalid = new TestDisposable(static () => throw new InvalidOperationException());
        using var unsupported = new TestDisposable(static () => throw new NotSupportedException());
        disposables.Add(invalid);
        disposables.Add(unsupported);

        Assert.Throws<NotSupportedException>(disposables.Dispose);

        Assert.Equal(1, invalid.DisposeCount);
        Assert.Equal(1, unsupported.DisposeCount);
    }

    //------------------------------------------------------------
    // Add after dispose
    //------------------------------------------------------------

    [Fact]
    public void AddAfterDisposeDisposesImmediately()
    {
        var disposables = new Disposables();
        disposables.Dispose();
        using var disposable = new TestDisposable();

        disposables.Add(disposable);

        Assert.Equal(1, disposable.DisposeCount);
    }

    [Fact]
    public void ViewModelAddAfterDisposeDisposesImmediately()
    {
        var vm = new DisposablesViewModel();
        vm.Dispose();
        using var disposable = new TestDisposable();

        vm.Track(disposable);

        Assert.Equal(1, disposable.DisposeCount);
    }

    [Fact]
    public void ViewModelAddAfterDisposeDisposesImmediatelyWhenUsedBefore()
    {
        var vm = new DisposablesViewModel();
        using var before = new TestDisposable();
        vm.Track(before);
        vm.Dispose();
        using var after = new TestDisposable();

        vm.Track(after);

        Assert.Equal(1, before.DisposeCount);
        Assert.Equal(1, after.DisposeCount);
    }

    private sealed class DisposablesViewModel : ViewModelBase
    {
        public void Track(IDisposable disposable) => Disposables.Add(disposable);
    }

    private sealed class TestDisposable : IDisposable
    {
        private readonly Action? onFirstDispose;

        public int DisposeCount { get; private set; }

        public TestDisposable(Action? onFirstDispose = null)
        {
            this.onFirstDispose = onFirstDispose;
        }

        public void Dispose()
        {
            DisposeCount++;
            if (DisposeCount == 1)
            {
                onFirstDispose?.Invoke();
            }
        }
    }
}
