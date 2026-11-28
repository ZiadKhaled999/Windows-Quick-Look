namespace QuickLook.Preview;

public sealed record PreviewRequest(
    string Path,
    string? DisplayName = null,
    long SizeBytes = 0,
    DateTimeOffset Modified = default,
    bool IsFolder = false,
    bool IsCloudPlaceholder = false);
