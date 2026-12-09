using Syncify.Interop;
using System;
using System.Collections.Generic;
using System.Text;

namespace Syncify.Services
{
    internal static class LogService
    {
        private enum LogLevel
        {
            Error = 100,
            Warning = 200,
            Info = 300,
            Debug = 400
        }

        private static void Write(LogLevel level, string message)
        {
            Obs.blog((int)level, "%s", $"[Syncify] {message}");
        }

        internal static void Info(string message) => Write(LogLevel.Info, message);
        internal static void Warning(string message) => Write(LogLevel.Warning, message);
        internal static void Error(string message) => Write(LogLevel.Error, message);
        internal static void Debug(string message) => Write(LogLevel.Debug, message);
    }
}
