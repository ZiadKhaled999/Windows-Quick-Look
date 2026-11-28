using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using QuickLook.Preview;
using QuickLook.Services;

namespace QuickLook.Core;

public sealed class PreviewManager : IDisposable
{
    private readonly ILogger<PreviewManager> _log = LoggingService.Create<PreviewManager>();
    private readonly Func<PreviewRequest, IPreviewHost> _factory;
    private IPreviewHost? _current;
    private CancellationTokenSource? _cts;
    private readonly object _gate = new();

    public PreviewManager(Func<PreviewRequest, IPreviewHost> factory) => _factory = factory;

    public UIElement? CurrentVisual => _current?.Visual;

    public async Task ShowAsync(PreviewRequest request)
    {
        CancellationTokenSource? prevCts;
        IPreviewHost? prevHost;
        lock (_gate)
        {
            prevCts = _cts;
            prevHost = _current;
            _cts = new CancellationTokenSource();
            _current = _factory(request);
        }

        // Cancel previous load cooperatively
        try { prevCts?.Cancel(); } catch { }
        if (prevHost is not null)
        {
            try { await Task.Run(() => prevHost.Unload(), CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(3)); }
            catch (Exception ex) { _log.LogWarning(ex, "Previous preview unload exceeded bound"); }
            try { await prevHost.DisposeAsync(); } catch { }
        }

        var ct = _cts.Token;
        try
        {
            await _current.LoadAsync(request, ct);
        }
        catch (OperationCanceledException)
        {
            _log.LogDebug("Preview load cancelled for {Path}", request.FullPath);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Preview load failed for {Path}; falling back", request.FullPath);
            await FallbackAsync(request, ct);
        }
    }

    private async Task FallbackAsync(PreviewRequest request, CancellationToken ct)
    {
        try
        {
            var fb = new PropertiesPreview();
            lock (_gate) { _current = fb; }
            await fb.LoadAsync(request, ct);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Fallback preview also failed for {Path}", request.FullPath);
        }
    }

    public void Close()
    {
        try { _cts?.Cancel(); } catch { }
        var host = _current;
        _current = null;
        if (host is not null)
        {
            try { Task.Run(() => host.Unload()).Wait(TimeSpan.FromSeconds(3)); } catch { }
            try { host.DisposeAsync().AsTask().Wait(TimeSpan.FromSeconds(1)); } catch { }
        }
    }

    public void Dispose() => Close();
}
