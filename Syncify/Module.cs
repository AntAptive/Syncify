
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Syncify.Interop;
using Syncify.Services;

namespace Syncify;

public static unsafe class Module
{
    private static nint _module;

    // Byte constants for native OBS boolean return values.
    // ANT: no, these are not exit codes. so dumb.
    private const byte TRUE = 1;
    private const byte FALSE = 0;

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
        try
        {
            LogService.Info("Initializing Syncify...");

            Obs.obs_frontend_add_tools_menu_item(
                "Syncify", &OnMenuClicked, 0);

            LogService.Debug("Tools menu registered");
            LogService.Info("Initialization complete!");
            LogService.Info($"Brought to you by bees! Copyright © AntAptive {DateTime.Now.Year}");

            return TRUE;
        }
        catch (Exception ex)
        {
            LogService.Error($"Initialization failed: {ex}");
            return FALSE;
        }
        
    }

    [UnmanagedCallersOnly(
        CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnMenuClicked(nint data)
    {
        try
        {
            Qt.ShowMessage(
                _module,
                "Syncify 2.0",
                "Brought to you by bees!");
        }
        catch (Exception ex)
        {
            LogService.Error($"Failed to open dialog: {ex}");
        }
    }

    // ANT: Added these in case we need them later. We may not.
    //      Oh well. Bai bai :D
    [UnmanagedCallersOnly(
        EntryPoint = "obs_module_post_load",
        CallConvs = new[] { typeof(CallConvCdecl) })]
    public static void PostLoad()
    {
        LogService.Info("Post-load initialization complete.");
    }

    [UnmanagedCallersOnly(
        EntryPoint = "obs_module_unload",
        CallConvs = new[] { typeof(CallConvCdecl) })]
    public static void Unload()
    {
        LogService.Info("Shutting down Syncify...");
        LogService.Info("Shutdown complete. Bai bai :D");
    }
}
