using System.Runtime.InteropServices;

namespace Syncify.Interop;

internal static unsafe class Obs
{
    [DllImport("obs-frontend-api.dll",
    CallingConvention = CallingConvention.Cdecl)]
    internal static extern void obs_frontend_add_tools_menu_item(
    [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
    delegate* unmanaged[Cdecl]<nint, void> callback,
    nint data);

    [DllImport("obs-frontend-api.dll",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern nint obs_frontend_get_main_window();

    [DllImport("obs.dll",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern nint obs_get_module_binary_path(
        nint module);

    [DllImport("obs.dll",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern void blog(
        int logLevel,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string format,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string message);

    [DllImport("obs.dll",
    CallingConvention = CallingConvention.Cdecl)]
    internal static extern nint obs_module_get_config_path(
    nint module,
    [MarshalAs(UnmanagedType.LPUTF8Str)] string file);

    [DllImport("obs.dll",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern void bfree(nint ptr);
}
