using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using QuickLook.Preview;
using QuickLook.Core;

namespace QuickLook.Preview;

public sealed class TextPreview : IPreviewHost
{
    private const int CapBytes = 200 * 1024;
    private TextBox? _box;
    public UIElement? Visual { get; private set; }

    public async Task LoadAsync(PreviewRequest request, CancellationToken ct)
    {
        var bytes = await Task.Run(() =>
        {
            using var fs = new FileStream(request.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var len = Math.Min((int)fs.Length, CapBytes);
            var buf = new byte[len];
            fs.ReadExactly(buf, 0, len);
            return buf;
        }, ct);

        ct.ThrowIfCancellationRequested();
        var text = Decode(bytes);
        await Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().EnqueueAsync(() =>
        {
            _box = new TextBox
            {
                Text = text,
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = Microsoft.UI.Xaml.TextWrapping.NoWrap,
                FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
            };
            Visual = _box;
        });
    }

    private static string Decode(byte[] bytes)
    {
        // BOM sniffing
        if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
        if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
            return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
        // ANSI fallback
        try { return Encoding.UTF8.GetString(bytes); }
        catch { return Encoding.Default.GetString(bytes); }
    }

    public void Unload() { }

    public ValueTask DisposeAsync()
    {
        Visual = null;
        _box = null;
        return ValueTask.CompletedTask;
    }
}

internal static class DispatcherExtensions
{
    public static Task EnqueueAsync(this Microsoft.UI.Dispatching.DispatcherQueue dq, Action action)
    {
        var tcs = new TaskCompletionSource();
        dq.TryEnqueue(() => { try { action(); tcs.SetResult(); } catch (Exception e) { tcs.SetException(e); } });
        return tcs.Task;
    }

    public static Task EnqueueAsync(this Microsoft.UI.Dispatching.DispatcherQueue dq, Func<Task> action)
    {
        var tcs = new TaskCompletionSource();
        dq.TryEnqueue(async () => { try { await action(); tcs.SetResult(); } catch (Exception e) { tcs.SetException(e); } });
        return tcs.Task;
    }
}
