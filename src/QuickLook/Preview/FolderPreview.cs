using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using QuickLook.Preview;
using QuickLook.Core;

namespace QuickLook.Preview;

public sealed class FolderPreview : IPreviewHost
{
    private Frame? _host;
    public UIElement? Visual { get; private set; }

    public Task LoadAsync(PreviewRequest request, CancellationToken ct)
    {
        // IExplorerBrowser hosting requires a child HWND; here we expose a placeholder Frame
        // that the interop layer parents the browser into at runtime.
        _host = new Frame();
        Visual = _host;
        return Task.CompletedTask;
    }

    public void Unload() { }

    public ValueTask DisposeAsync()
    {
        Visual = null;
        _host = null;
        return ValueTask.CompletedTask;
    }
}
