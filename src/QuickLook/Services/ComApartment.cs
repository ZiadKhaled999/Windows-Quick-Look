using System;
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
        var hr = PInvoke.CoInitializeEx(IntPtr.Zero, state == ApartmentState.STA ? COINIT.COINIT_APARTMENTTHREADED : COINIT.COINIT_MULTITHREADED);
        // S_OK or S_FALSE (already initialized) are acceptable
        _initialized = hr == HRESULT.S_OK || hr == HRESULT.S_FALSE;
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
