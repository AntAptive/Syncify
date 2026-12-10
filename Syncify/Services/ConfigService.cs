
using Syncify.Interop;
using Syncify.Models;
using System.Text.Json;
using System.Runtime.InteropServices;

namespace Syncify.Services;

internal static class ConfigService
{
    internal static string ConfigDirectory { get; private set; }
        = string.Empty;

    internal static string ConfigPath { get; private set; }
        = string.Empty;

    internal static Config Current { get; private set; } = new();

    internal static void Initialize(nint module)
    {
        nint ptr = Obs.obs_module_get_config_path(
            module, "config.json");

        if (ptr == 0)
            throw new InvalidOperationException(
                "Failed to resolve configuration path.");

        try
        {
            ConfigPath = Path.GetFullPath(
                Marshal.PtrToStringUTF8(ptr)!);
        }
        finally
        {
            Obs.bfree(ptr);
        }

        ConfigDirectory = Path.GetDirectoryName(ConfigPath)!;

        Directory.CreateDirectory(ConfigDirectory);

        LogService.Debug($"Configuration directory: {ConfigDirectory}");
        LogService.Debug($"Configuration path: {ConfigPath}");

        Load();

        LogService.Debug("Configuration service initialized.");
    }

    internal static void Load()
    {
        if (!File.Exists(ConfigPath))
        {
            LogService.Info(
                "Configuration not found. Creating defaults...");

            Save(new Config());
            return;
        }

        Current = Deserialize(File.ReadAllText(ConfigPath));

        LogService.Info("Configuration loaded.");
    }

    internal static void Save() => Save(Current);

    internal static void Save(Config config)
    {
        string json = Serialize(config);
        string tempPath = ConfigPath + ".tmp";

        File.WriteAllText(tempPath, json);
        File.Move(tempPath, ConfigPath, overwrite: true);

        Current = config;

        LogService.Info("Configuration saved.");
    }

    internal static string Serialize(Config config)
    {
        return JsonSerializer.Serialize(
            config,
            ConfigJsonContext.Default.Config);
    }

    internal static Config Deserialize(string json)
    {
        return JsonSerializer.Deserialize(
            json,
            ConfigJsonContext.Default.Config)
            ?? throw new InvalidDataException(
                "Invalid configuration.");
    }
}
