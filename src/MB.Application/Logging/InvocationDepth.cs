namespace MB.Application.Logging;

public static class InvocationDepth
{
    private static readonly AsyncLocal<int> DepthLocal = new() { Value = -1 };

    public static int Current => DepthLocal.Value;

    public static IDisposable Begin()
    {
        DepthLocal.Value = DepthLocal.Value + 1;
        return new PopWhenDisposed();
    }

    private sealed class PopWhenDisposed : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            DepthLocal.Value = Math.Max(-1, DepthLocal.Value - 1);
        }
    }
}

