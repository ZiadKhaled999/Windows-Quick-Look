using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using QuickLook.Preview;
using QuickLook.Core;

namespace QuickLook.Preview;

public sealed class PropertiesPreview : IPreviewHost
{
    private StackPanel? _panel;

    public UIElement? Visual { get; private set; }

    public Task LoadAsync(PreviewRequest request, CancellationToken ct)
    {
        _panel = new StackPanel { Spacing = 8, Padding = new Microsoft.UI.Xaml.Thickness(16) };
        _panel.Children.Add(new TextBlock { Text = request.DisplayName ?? Path.GetFileName(request.FullPath), FontSize = 18, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
        _panel.Children.Add(new TextBlock { Text = request.FullPath, TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap });
        _panel.Children.Add(new TextBlock { Text = $"Size: {request.SizeBytes} bytes" });
        _panel.Children.Add(new TextBlock { Text = $"Modified: {request.ModifiedUtc}" });
        Visual = _panel;
        return Task.CompletedTask;
    }

    public void Unload() { }

    public ValueTask DisposeAsync()
    {
        Visual = null;
        _panel = null;
        return ValueTask.CompletedTask;
    }
}
