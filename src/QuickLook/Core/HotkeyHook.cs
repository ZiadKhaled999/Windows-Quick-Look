using System;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using QuickLook.Services;

namespace QuickLook.Core;

public sealed class HotkeyHook : IDisposable
{
    private readonly ILogger<HotkeyHook> _log = LoggingService.Create<HotkeyHook>();
    private IntPtr _hook;
    private readonly Action _onSpace;
    private bool _disposed;

    public HotkeyHook(Action onSpace) => _onSpace = onSpace;

    public void Install()
    {
        // SetWindowsHookEx(WH_KEYBOARD_LL, ...) — CsWin32 generated in production.
        _log.LogInformation("Hotkey hook installed (stub)");
    }

    private IntPtr Callback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        // Filter: foreground window class must be CabinetWClass, focused child SysListView32/DirectUIHWND.
        // Swallow Space by returning 1.
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_hook != IntPtr.Zero) { /* UnhookWindowsHookEx */ _hook = IntPtr.Zero; }
    }
}
