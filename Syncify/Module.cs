
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Syncify.Services;
using Syncify.Core;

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
            Plugin.Initialize(_module);
            return TRUE;
        }
        catch (Exception ex)
        {
            LogService.Error($"Initialization failed: {ex}");
            return FALSE;
        }  
    }

    [UnmanagedCallersOnly(
    EntryPoint = "obs_module_post_load",
    CallConvs = new[] { typeof(CallConvCdecl) })]
    public static void PostLoad()
    {
        try
        {
            Plugin.PostLoad();
        }
        catch (Exception ex)
        {
            LogService.Error($"Post-load initialization failed: {ex}");
        }
    }

    [UnmanagedCallersOnly(
        EntryPoint = "obs_module_unload",
        CallConvs = new[] { typeof(CallConvCdecl) })]
    public static void Unload()
    {
        try
        {
            Plugin.Shutdown();
        }
        catch (Exception ex)
        {
            LogService.Error($"Shutdown failed: {ex}");
        }
    }
}
