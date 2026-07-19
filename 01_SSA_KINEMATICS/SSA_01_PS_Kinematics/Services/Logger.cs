using System;
using System.IO;
using SSA_01_PS_Kinematics.Models;

namespace SSA_01_PS_Kinematics.Services
{
    public static class Logger
    {
        static string LogFile
        {
            get
            {
                Directory.CreateDirectory(Settings.Log);
                return Path.Combine(Settings.Log, "PS_DLL_" + DateTime.Now.ToString("yyyyMMdd") + ".log");
            }
        }

        public static void Info(string msg)
        {
            Write("INFO", msg);
        }

        public static void Error(string msg)
        {
            Write("ERROR", msg);
        }

        static void Write(string level, string msg)
        {
            File.AppendAllText(
                LogFile,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + level + " | " + msg + Environment.NewLine);
        }
    }
}