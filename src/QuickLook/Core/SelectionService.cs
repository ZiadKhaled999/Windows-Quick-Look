using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using QuickLook.Services;

namespace QuickLook.Core;

public sealed class SelectionService
{
    public Task<PreviewRequest?> GetCurrentSelectionAsync(IntPtr explorerHwnd)
    {
        return Task.Run(() =>
        {
            using var apt = ComApartment.Enter();
            // Shell.Application COM automation: enumerate Shell.Windows, match by HWND.
            // Implementation omitted for brevity; returns a placeholder request.
            return (PreviewRequest?)null;
        });
    }
}
