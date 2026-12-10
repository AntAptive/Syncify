using Syncify.Interop;
using Syncify.Services;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Syncify.Core;

internal static unsafe class Plugin
{
    internal static void Initialize(nint module)
    {
        LogService.Info("Initializing Syncify...");

        ConfigService.Initialize(module);

        Obs.obs_frontend_add_tools_menu_item(
            "Syncify", &OnMenuClicked, module);

        LogService.Debug("Tools menu registered");
        LogService.Info("Initialization complete!");
        LogService.Info($"Brought to you by bees! Copyright © AntAptive {DateTime.Now.Year}");
    }

    internal static void PostLoad()
    {
        LogService.Info("Post-load initialization complete.");
    }

    internal static void Shutdown()
    {
        LogService.Info("Shutting down Syncify...");
        LogService.Info("Shutdown complete. Bai bai :D");
    }

    [UnmanagedCallersOnly(
    CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnMenuClicked(nint data)
    {
        try
        {
            Qt.ShowMessage(
                data,
                "Syncify 2.0",
                "Brought to you by bees!");
        }
        catch (Exception ex)
        {
            LogService.Error($"Failed to open dialog: {ex}");
        }
    }
}