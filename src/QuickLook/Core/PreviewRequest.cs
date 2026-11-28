namespace QuickLook.Core;

public enum PreviewKind
{
    Folder,
    Text,
    Markdown,
    Image,
    Pdf,
    Media,
    Office,
    Font,
    Archive,
    Properties
}

public sealed record PreviewRequest(
    string FullPath,
    string DisplayName,
    PreviewKind Kind,
    bool IsFolder,
    long SizeBytes = 0,
    DateTime? ModifiedUtc = null,
    int Generation = 0);
