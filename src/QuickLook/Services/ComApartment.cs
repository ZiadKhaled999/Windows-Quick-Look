using System;
using System.Threading;
using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.System.Com;

namespace QuickLook.Services;

/// <summary>
/// RAII wrapper ensuring every COM-touching worker thread calls CoInitializeEx on entry.
/// </summary>
public sealed class ComApartment : IDisposable
{
    private readonly ApartmentState _state;
    private bool _initialized;
    private bool _disposed;

    public ComApartment(ApartmentState state = ApartmentState.STA)
    {
        _state = state;
        PInvoke.CoInitializeEx(null, state == ApartmentState.STA ? COINIT.COINIT_APARTMENTTHREADED : COINIT.COINIT_MULTITHREADED);
        _initialized = true;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_initialized)
        {
            PInvoke.CoUninitialize();
            _initialized = false;
        }
    }
}
