using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using QuickLook.Preview;
using QuickLook.Core;

namespace QuickLook.Preview;

public sealed class ImagePreview : IPreviewHost
{
    private Image? _image;
    public UIElement? Visual { get; private set; }

    public async Task LoadAsync(PreviewRequest request, CancellationToken ct)
    {
        var bitmap = new BitmapImage();
        await Task.Run(() => bitmap.UriSource = new Uri(request.FullPath), ct);
        await Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().EnqueueAsync(() =>
        {
            _image = new Image { Source = bitmap, Stretch = Microsoft.UI.Xaml.Media.Stretch.Uniform };
            Visual = _image;
        });
    }

    public void Unload() { }

    public ValueTask DisposeAsync()
    {
        Visual = null;
        _image = null;
        return ValueTask.CompletedTask;
    }
}
