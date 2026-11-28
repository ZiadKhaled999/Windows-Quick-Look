using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using QuickLook.Preview;
using QuickLook.Core;

namespace QuickLook.Preview;

public sealed class OfficePreview : IPreviewHost
{
    private TextBlock? _block;
    public UIElement? Visual { get; private set; }

    public async Task LoadAsync(PreviewRequest request, CancellationToken ct)
    {
        var text = await Task.Run(() => Extract(request.FullPath), ct);
        await Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().EnqueueAsync(() =>
        {
            _block = new TextBlock { Text = text, TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap };
            Visual = _block;
        });
    }

    private static string Extract(string path)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        using var zip = ZipFile.OpenRead(path);
        string? entryName = ext switch
        {
            ".docx" => "word/document.xml",
            ".xlsx" => "xl/sharedStrings.xml",
            ".pptx" => "ppt/slides/slide1.xml",
            ".odt" or ".ods" or ".odp" => "content.xml",
            _ => null,
        };
        if (entryName is null) return string.Empty;
        var entry = zip.GetEntry(entryName);
        if (entry is null) return string.Empty;
        using var s = entry.Open();
        using var r = new StreamReader(s, Encoding.UTF8);
        return StripTags(r.ReadToEnd());
    }

    private static string StripTags(string xml)
    {
        var sb = new StringBuilder();
        var inTag = false;
        foreach (var c in xml)
        {
            if (c == '<') { inTag = true; continue; }
            if (c == '>') { inTag = false; sb.Append(' '); continue; }
            if (!inTag) sb.Append(c);
        }
        return sb.ToString();
    }

    public void Unload() { }

    public ValueTask DisposeAsync()
    {
        Visual = null;
        _block = null;
        return ValueTask.CompletedTask;
    }
}
