using Microsoft.UI.Xaml.Controls;

namespace QuickLook.Rendering;

public sealed class TextRenderer
{
    public TextBox Create() => new TextBox { IsReadOnly = true, AcceptsReturn = true };
}
