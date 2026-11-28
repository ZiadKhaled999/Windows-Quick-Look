using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Media.Core;
using QuickLook.Preview;
using QuickLook.Core;

namespace QuickLook.Preview;

public sealed class MediaPreview : IPreviewHost
{
    private MediaPlayerElement? _player;
    public UIElement? Visual { get; private set; }

    public async Task LoadAsync(PreviewRequest request, CancellationToken ct)
    {
        await Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().EnqueueAsync(() =>
        {
            _player = new MediaPlayerElement
            {
                Source = MediaSource.CreateFromUri(new Uri(request.FullPath)),
                AutoPlay = true,
                AreTransportControlsEnabled = true,
            };
            Visual = _player;
        });
    }

    public void Unload()
    {
        try { _player?.MediaPlayer?.Pause(); } catch { }
    }

    public ValueTask DisposeAsync()
    {
        Unload();
        Visual = null;
        _player = null;
        return ValueTask.CompletedTask;
    }
}
