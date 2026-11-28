using System;
using System.Runtime.InteropServices;

namespace QuickLook.Interop;

public static class ComHelpers
{
    public static void CoInitializeSta() =>
        _ = Windows.Win32.PInvoke.CoInitializeEx(IntPtr.Zero, Windows.Win32.System.Com.COINIT.COINIT_APARTMENTTHREADED);

    public static void CoUninitialize() => Windows.Win32.PInvoke.CoUninitialize();
}
