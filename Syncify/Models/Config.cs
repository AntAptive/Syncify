namespace Syncify.Models;

internal sealed class Config
{
    public int SchemaVersion { get; set; } = 1;
    public int ServerPort { get; set; } = 8080;
}