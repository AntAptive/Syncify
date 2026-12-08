
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Syncify;

public static unsafe class Module
{
    private static nint _module;

    [UnmanagedCallersOnly(
        EntryPoint = "obs_module_set_pointer",
        CallConvs = new[] { typeof(CallConvCdecl) })]
    public static void SetPointer(nint module)
    {
        _module = module;
    }

    [UnmanagedCallersOnly(
        EntryPoint = "obs_module_ver",
        CallConvs = new[] { typeof(CallConvCdecl) })]
    public static uint Version()
    {
        return 32u << 24;
    }

    [UnmanagedCallersOnly(
        EntryPoint = "obs_module_load",
        CallConvs = new[] { typeof(CallConvCdecl) })]
    public static byte Load()
    {
        obs_frontend_add_tools_menu_item(
            "Syncify", &OnMenuClicked, 0);

        return 1;
    }

    [UnmanagedCallersOnly(
        CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnMenuClicked(nint data)
    {
        MessageBoxW(
            GetActiveWindow(),
            "Hai :D",
            "Syncify 2.0",
            0x40);
    }

    [DllImport("obs-frontend-api.dll",
        CallingConvention = CallingConvention.Cdecl)]
    private static extern void obs_frontend_add_tools_menu_item(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
        delegate* unmanaged[Cdecl]<nint, void> callback,
        nint data);

    [DllImport("user32.dll", ExactSpelling = true,
        CharSet = CharSet.Unicode)]
    private static extern int MessageBoxW(
        nint owner, string text, string caption, uint type);

    [DllImport("user32.dll")]
    private static extern nint GetActiveWindow();
}
