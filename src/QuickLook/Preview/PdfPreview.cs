using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Data.Pdf;
using Windows.Storage;
using Windows.Storage.Streams;
using QuickLook.Preview;
using QuickLook.Core;

namespace QuickLook.Preview;

public sealed class PdfPreview : IPreviewHost
{
    private Image? _image;
    public UIElement? Visual { get; private set; }

    public async Task LoadAsync(PreviewRequest request, CancellationToken ct)
    {
        var file = await StorageFile.GetFileFromPathAsync(request.FullPath);
        var doc = await PdfDocument.LoadFromFileAsync(file);
        if (doc.PageCount == 0) return;
        var page = doc.GetPage(0);
        using var stream = new InMemoryRandomAccessStream();
        await page.RenderToStreamAsync(stream);
        var bitmap = new Microsoft.UI.Xaml.Media.Imaging.BitmapImage();
        stream.Seek(0);
        await bitmap.SetSourceAsync(stream);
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
