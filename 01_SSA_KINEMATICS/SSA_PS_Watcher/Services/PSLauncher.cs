using SSA_PS_Watcher.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace SSA_PS_Watcher.Services
{
    public static class PSLauncher
    {
        private static readonly string EMPowerFolder =
            @"C:\Program Files\Tecnomatix_2301.0\eMPower";

        public static void OpenPS()
        {
            if (!File.Exists(Settings.PsStudy))
                throw new FileNotFoundException("PS study not found", Settings.PsStudy);

            File.WriteAllText(
                Path.Combine(Settings.Root, "AUTO_RUN.flag"),
                DateTime.Now.ToString());

            if (IsPSRunning())
            {
                Logger.Info("PS already running. Auto-run flag created.");
                return;
            }

            Thread.Sleep(3000);

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = Settings.PsStudy;
            psi.WorkingDirectory = EMPowerFolder;
            psi.UseShellExecute = true;
            psi.Verb = "open";
            psi.WindowStyle = ProcessWindowStyle.Minimized;

            Process.Start(psi);

            Logger.Info("Process Simulate opened: " + Settings.PsStudy);
        }

        private static bool IsPSRunning()
        {
            foreach (Process p in Process.GetProcesses())
            {
                string n = p.ProcessName.ToUpperInvariant();

                if (n.Contains("TUNE") ||
                    n.Contains("TECNOMATIX") ||
                    n.Contains("PROCESS"))
                    return true;
            }

            return false;
        }
    }
}