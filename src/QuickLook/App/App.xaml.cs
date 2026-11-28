using Microsoft.UI.Xaml;
using QuickLook.Core;
using QuickLook.Preview;
using QuickLook.Services;

namespace QuickLook;

public partial class App : Application
{
    public static PreviewManager? PreviewManager { get; private set; }
    private Window? _window;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        PreviewManager = new PreviewManager(req => CreatePreview(req));
        _window = new MainWindow();
        _window.Activate();
    }

    private static IPreviewHost CreatePreview(PreviewRequest req)
    {
        if (req.IsFolder) return new FolderPreview();
        var ext = System.IO.Path.GetExtension(req.FullPath).ToLowerInvariant();
        return ext switch
        {
            ".md" or ".markdown" => new MarkdownPreview(),
            ".pdf" => new PdfPreview(),
            ".docx" or ".xlsx" or ".pptx" or ".odt" or ".ods" or ".odp" or ".rtf" or ".epub" => new OfficePreview(),
            ".png" or ".jpg" or ".jpeg" or ".gif" or ".bmp" or ".tif" or ".tiff" or ".ico" or ".webp" or ".avif" => new ImagePreview(),
            ".mp4" or ".mkv" or ".avi" or ".mov" or ".mp3" or ".wav" or ".flac" or ".m4a" => new MediaPreview(),
            _ when IsText(req.FullPath) => new TextPreview(),
            _ => new PropertiesPreview(),
        };
    }

    private static bool IsText(string path)
    {
        try
        {
            using var fs = System.IO.File.OpenRead(path);
            var buf = new byte[512];
            var n = fs.Read(buf, 0, buf.Length);
            for (int i = 0; i < n; i++)
                if (buf[i] == 0) return false;
            return true;
        }
        catch { return false; }
    }
}
