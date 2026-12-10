using Syncify.Services;
using System.Runtime.InteropServices;

namespace Syncify.Interop;

internal static class Qt
{
    private static nint _library;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void ShowMessageDelegate(
        nint parent,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string title,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string message);


    private static void EnsureLoaded(nint module)
    {
        if (_library != 0)
            return;

        string modulePath = Path.GetFullPath(
            Marshal.PtrToStringUTF8(
                Obs.obs_get_module_binary_path(module))!);

        string bridgePath = Path.Combine(
            Path.GetDirectoryName(modulePath)!,
            "native",
            "Syncify.Qt.dll");

        LogService.Debug($"Module path: {modulePath}");
        LogService.Debug($"Qt bridge path: {bridgePath}");

        if (!File.Exists(bridgePath))
            throw new FileNotFoundException(
                "Qt bridge not found.", bridgePath);

        _library = NativeLibrary.Load(bridgePath);

        LogService.Debug("Qt bridge loaded successfully.");
    }


    internal static void ShowMessage(
        nint module, string title, string message)
    {
        EnsureLoaded(module);

        nint export = NativeLibrary.GetExport(
            _library, "ShowMessage");

        var showMessage =
            Marshal.GetDelegateForFunctionPointer
                <ShowMessageDelegate>(export);

        showMessage(
            Obs.obs_frontend_get_main_window(),
            title,
            message);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int ShowSettingsDelegate(
    nint parent,
    [MarshalAs(UnmanagedType.LPUTF8Str)] string json,
    out nint resultJson);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void FreeSettingsJsonDelegate(nint json);


    internal static string? ShowSettings(
        nint module, string json)
    {
        EnsureLoaded(module);

        var showSettings =
            Marshal.GetDelegateForFunctionPointer
                <ShowSettingsDelegate>(
                    NativeLibrary.GetExport(
                        _library, "ShowSettingsJson"));

        var freeSettingsJson =
            Marshal.GetDelegateForFunctionPointer
                <FreeSettingsJsonDelegate>(
                    NativeLibrary.GetExport(
                        _library, "FreeSettingsJson"));

        nint resultJson = 0;

        try
        {
            int result = showSettings(
                Obs.obs_frontend_get_main_window(),
                json,
                out resultJson);

            if (result == 0)
                return null;

            if (result != 1 || resultJson == 0)
                throw new InvalidOperationException(
                    "Failed to retrieve settings from Qt.");

            return Marshal.PtrToStringUTF8(resultJson)
                ?? throw new InvalidDataException(
                    "Invalid settings response.");
        }
        finally
        {
            if (resultJson != 0)
                freeSettingsJson(resultJson);
        }
    }
}