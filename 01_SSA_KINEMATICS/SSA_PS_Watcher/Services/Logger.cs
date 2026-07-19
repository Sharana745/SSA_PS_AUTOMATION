using System;
using System.IO;
using SSA_PS_Watcher.Models;

namespace SSA_PS_Watcher.Services
{
    public static class Logger
    {
        private static readonly string LogFile =
            Path.Combine(Settings.Log,
            "SSA_" + DateTime.Now.ToString("yyyyMMdd") + ".log");

        public static void Info(string message)
        {
            Write("INFO", message);
        }

        public static void Error(string message)
        {
            Write("ERROR", message);
        }

        private static void Write(string level, string message)
        {
            Directory.CreateDirectory(Settings.Log);

            File.AppendAllText(
                LogFile,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                + " | "
                + level
                + " | "
                + message
                + Environment.NewLine);
        }
    }
}