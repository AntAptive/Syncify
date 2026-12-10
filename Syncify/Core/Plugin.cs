using Syncify.Interop;
using Syncify.Models;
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
            string json = ConfigService.Serialize(
                ConfigService.Current);

            string? result = Qt.ShowSettings(data, json);

            if (result is null)
                return;

            Config config = ConfigService.Deserialize(result);

            if (config.SchemaVersion !=
                ConfigService.Current.SchemaVersion)
                throw new InvalidDataException(
                    "Invalid configuration schema version.");

            if (config.ServerPort is < 1 or > 65535)
                throw new InvalidDataException(
                    "Invalid server port.");

            ConfigService.Save(config);

            LogService.Info("Settings applied successfully.");
        }
        catch (Exception ex)
        {
            LogService.Error($"Failed to apply settings: {ex}");
        }
    }
}