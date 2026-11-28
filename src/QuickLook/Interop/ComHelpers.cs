using System;
using System.Runtime.InteropServices;

namespace QuickLook.Interop;

public static class ComHelpers
{
    public static void CoInitializeSta() => _ = CoInitializeEx(IntPtr.Zero, 0x2 | 0x4);

    public static void CoUninitialize() => CoUninitializeNative();

    [LibraryImport("ole32.dll", EntryPoint = "CoInitializeEx")]
    private static partial int CoInitializeEx(IntPtr pvReserved, uint dwCoInit);

    [LibraryImport("ole32.dll", EntryPoint = "CoUninitialize")]
    private static partial void CoUninitializeNative();
}
