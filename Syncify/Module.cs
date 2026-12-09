
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Syncify;

public static unsafe class Module
{
    private static nint _module;

    private static nint _qtLibrary;

    [DllImport("obs-frontend-api.dll",
        CallingConvention = CallingConvention.Cdecl)]
    private static extern nint obs_frontend_get_main_window();

    [DllImport("obs.dll",
        CallingConvention = CallingConvention.Cdecl)]
    private static extern nint obs_get_module_binary_path(
        nint module);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void ShowMessageDelegate(
        nint parent,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string title,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string message);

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
        try
        {
            if (_qtLibrary == 0)
            {
                string modulePath = Marshal.PtrToStringUTF8(
                    obs_get_module_binary_path(_module))!;

                string bridgePath = Path.Combine(
                    Path.GetDirectoryName(modulePath)!,
                    "native",
                    "Syncify.Qt.dll");

                _qtLibrary = NativeLibrary.Load(bridgePath);
            }

            nint export = NativeLibrary.GetExport(
                _qtLibrary, "ShowMessage");

            var showMessage =
                Marshal.GetDelegateForFunctionPointer
                    <ShowMessageDelegate>(export);

            showMessage(
                obs_frontend_get_main_window(),
                "Syncify 2.0",
                "Hai! :D This is Syncify 2.0, brought to you by bees!");
        }
        catch (Exception ex)
        {
            MessageBoxW(
                GetActiveWindow(),
                ex.Message,
                "Syncify Error",
                0x10);
        }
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
