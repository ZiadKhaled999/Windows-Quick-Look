// src/QuickLook/Interop/ComHelpers.cs
using System;
using System.Runtime.InteropServices;

namespace QuickLook.Interop;

/// <summary>
/// Low-level COM interop declarations. All native P/Invokes live here so the
/// rest of the codebase never declares [LibraryImport] directly.
/// Every method is `static partial` and the containing type is `partial`,
/// which is required by the P/Invoke source generator.
/// </summary>
internal static partial class ComHelpers
{
    // CoInitializeEx apartment flags.
    public const uint COINIT_APARTMENTTHREADED = 0x2;
    public const uint COINIT_MULTITHREADED     = 0x0;
    public const uint COINIT_DISABLE_OLE1DDE   = 0x4;

    // CoCreateInstance context flags.
    public const uint CLSCTX_INPROC_SERVER  = 0x1;
    public const uint CLSCTX_INPROC_HANDLER = 0x2;
    public const uint CLSCTX_LOCAL_SERVER   = 0x4;
    public const uint CLSCTX_REMOTE_SERVER  = 0x10;
    public const uint CLSCTX_ALL            = CLSCTX_INPROC_SERVER
                                            | CLSCTX_INPROC_HANDLER
                                            | CLSCTX_LOCAL_SERVER
                                            | CLSCTX_REMOTE_SERVER;

    // HRESULTs we branch on.
    public const int S_FALSE            = 1;
    public const int RPC_E_CHANGED_MODE = unchecked((int)0x80010106);

    // --- P/Invoke source-generated methods ---------------------------------

    [LibraryImport("ole32.dll")]
    public static partial int CoInitializeEx(IntPtr pvReserved, uint dwCoInit);

    [LibraryImport("ole32.dll")]
    public static partial void CoUninitialize();

    [LibraryImport("ole32.dll")]
    public static partial void CoTaskMemFree(IntPtr ptr);

    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstanceRaw(
        in Guid rclsid,
        IntPtr pUnkOuter,
        uint dwClsContext,
        in Guid riid,
        out IntPtr ppv);

    // --- Managed helpers ---------------------------------------------------

    /// <summary>
    /// Creates a COM object and returns the managed RCW for it.
    /// The returned object is owned by the caller; release it exactly once
    /// via <see cref="ReleaseComObject"/>.
    /// </summary>
    public static T CreateInstance<T>(Guid clsid) where T : class
    {
        Guid iid = typeof(T).GUID;
        if (iid == Guid.Empty)
        {
            throw new InvalidOperationException(
                $"Type {typeof(T).FullName} has no [Guid] attribute; cannot use as a COM interface.");
        }

        int hr = CoCreateInstanceRaw(clsid, IntPtr.Zero, CLSCTX_ALL, iid, out IntPtr ppv);
        Marshal.ThrowExceptionForHR(hr);

        try
        {
            return (T)Marshal.GetObjectForIUnknown(ppv);
        }
        finally
        {
            // GetObjectForIUnknown AddRef'd; the original reference from
            // CoCreateInstance must be released.
            Marshal.Release(ppv);
        }
    }

    /// <summary>Releases a COM object exactly once. Null-safe.</summary>
    public static void ReleaseComObject(object? comObject)
    {
        if (comObject is not null && Marshal.IsComObject(comObject))
        {
            Marshal.ReleaseComObject(comObject);
        }
    }

    /// <summary>
    /// Releases a COM reference and nulls the field in one call, so the
    /// field cannot be accidentally released twice.
    /// </summary>
    public static void ReleaseComObject<T>(ref T? comObject) where T : class
    {
        if (comObject is not null && Marshal.IsComObject(comObject))
        {
            Marshal.ReleaseComObject(comObject);
        }
        comObject = null;
    }
}
