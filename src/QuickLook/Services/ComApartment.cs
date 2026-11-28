using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace QuickLook.Services;

public sealed class ComApartment : IDisposable
{
    private const uint COINIT_APARTMENTTHREADED = 0x2;
    private const uint COINIT_MULTITHREADED = 0x0;
    private const uint COINIT_DISABLE_OLE1DDE = 0x4;
    private const int S_FALSE = 1;
    private const int RPC_E_CHANGED_MODE = unchecked((int)0x80010106);

    private readonly bool _shouldUninitialize;
    private bool _disposed;

    private ComApartment(bool shouldUninitialize) => _shouldUninitialize = shouldUninitialize;

    public static ComApartment Enter(bool sta = true)
    {
        uint flags = sta
            ? COINIT_APARTMENTTHREADED | COINIT_DISABLE_OLE1DDE
            : COINIT_MULTITHREADED;
        int hr = CoInitializeEx(IntPtr.Zero, flags);
        if (hr < 0 && hr != RPC_E_CHANGED_MODE)
        {
            Marshal.ThrowExceptionForHR(hr);
        }
        bool shouldUninit = hr >= 0 && hr != S_FALSE;
        return new ComApartment(shouldUninit);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_shouldUninitialize)
        {
            CoUninitialize();
        }
    }

    [LibraryImport("ole32.dll")]
    private static partial int CoInitializeEx(IntPtr pvReserved, uint dwCoInit);

    [LibraryImport("ole32.dll")]
    private static partial void CoUninitialize();
}
