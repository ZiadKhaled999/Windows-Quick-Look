using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Markdig;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using QuickLook.Preview;
using QuickLook.Core;

namespace QuickLook.Preview;

public sealed class MarkdownPreview : IPreviewHost
{
    private WebView2? _web;
    public UIElement? Visual { get; private set; }

    public async Task LoadAsync(PreviewRequest request, CancellationToken ct)
    {
        var md = await Task.Run(() => File.ReadAllText(request.FullPath), ct);
        ct.ThrowIfCancellationRequested();
        var pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();
        var html = Markdown.ToHtml(md, pipeline);
        var dir = Path.GetDirectoryName(request.FullPath) ?? string.Empty;
        var full = $"<html><head><meta charset='utf-8'></head><body>{html}</body></html>";

        await Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().EnqueueAsync(async () =>
        {
            _web = new WebView2();
            await _web.EnsureCoreWebView2Async();
            _web.CoreWebView2.NavigateToString(full);
            Visual = _web;
        });
    }

    public void Unload() { }

    public ValueTask DisposeAsync()
    {
        Visual = null;
        _web = null;
        return ValueTask.CompletedTask;
    }
}
