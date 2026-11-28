using System;
using Windows.UI.ViewManagement;

namespace QuickLook.Services;

public sealed class ThemeService
{
    public Windows.UI.Color AccentColor
    {
        get
        {
            var ui = new UISettings();
            return ui.GetColorValue(UIColorType.Accent);
        }
    }
}
