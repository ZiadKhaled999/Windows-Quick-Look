using Microsoft.UI.Xaml;

namespace QuickLook.Preview;

public interface IPreviewHost : IAsyncDisposable
{
    Task LoadAsync(PreviewRequest request, CancellationToken ct);
    void Unload();
    UIElement? Visual { get; }
}
