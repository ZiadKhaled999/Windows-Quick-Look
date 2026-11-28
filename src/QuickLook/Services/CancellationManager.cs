using System;
using System.Threading;

namespace QuickLook.Services;

public sealed class CancellationManager : IDisposable
{
    private CancellationTokenSource? _cts;
    private readonly object _gate = new();

    public CancellationToken Token
    {
        get { lock (_gate) { _cts ??= new CancellationTokenSource(); return _cts.Token; } }
    }

    public void Cancel()
    {
        lock (_gate)
        {
            try { _cts?.Cancel(); } catch { }
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
        }
    }

    public void Dispose()
    {
        lock (_gate) { _cts?.Dispose(); _cts = null; }
    }
}
