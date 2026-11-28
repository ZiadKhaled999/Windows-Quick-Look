// src/QuickLook/Services/ComApartment.cs
using System;
using System.Threading;
using QuickLook.Interop;

namespace QuickLook.Services;

/// <summary>
/// RAII wrapper around CoInitializeEx / CoUninitialize for one thread.
///
/// Usage:
///     using var _ = ComApartment.Enter();          // STA (default)
///     using var _ = ComApartment.Enter(ApartmentState.MTA);
///
/// Correctly handles three cases:
///   S_OK (0)              – this call initialized the thread → dispose uninitializes.
///   S_FALSE (1)           – the thread was already initialized with the same
///                            mode → we did NOT initialize it, dispose is a no-op.
///   RPC_E_CHANGED_MODE    – the thread is already in a *different* apartment
///                            (e.g. MTA already set, caller wants STA). We did
///                            not initialize it; calls must tolerate the
///                            existing apartment or fail. Dispose is a no-op.
///
/// Any other failure throws.
/// </summary>
public sealed class ComApartment : IDisposable
{
    private bool _ownsInit;
    private bool _disposed;

    private ComApartment(bool ownsInit)
    {
        _ownsInit = ownsInit;
    }

    public static ComApartment Enter(ApartmentState state = ApartmentState.STA)
    {
        uint flags = state switch
        {
            ApartmentState.STA =>
                ComHelpers.COINIT_APARTMENTTHREADED | ComHelpers.COINIT_DISABLE_OLE1DDE,
            ApartmentState.MTA =>
                ComHelpers.COINIT_MULTITHREADED | ComHelpers.COINIT_DISABLE_OLE1DDE,
            _ => throw new ArgumentOutOfRangeException(nameof(state),
                    "Only STA and MTA are supported.")
        };

        int hr = ComHelpers.CoInitializeEx(IntPtr.Zero, flags);

        if (hr < 0 && hr != ComHelpers.RPC_E_CHANGED_MODE)
        {
            Marshal_ThrowIfFailed(hr);
        }

        // Only S_OK (0) means *we* initialized the apartment and must
        // uninitialize it. S_FALSE and RPC_E_CHANGED_MODE both mean the
        // thread was already initialized by someone else.
        bool ownsInit = hr == 0;
        return new ComApartment(ownsInit);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_ownsInit)
        {
            _ownsInit = false;
            ComHelpers.CoUninitialize();
        }
    }

    private static void Marshal_ThrowIfFailed(int hr)
    {
        System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
    }
}
