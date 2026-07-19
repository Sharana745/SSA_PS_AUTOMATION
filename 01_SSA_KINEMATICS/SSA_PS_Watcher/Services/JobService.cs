using System;
using System.IO;
using SSA_PS_Watcher.Models;

namespace SSA_PS_Watcher.Services
{
    public static class JobService
    {
        public static void CreateJob(string jtFile)
        {
            if (!File.Exists(jtFile))
                return;

            string name = Path.GetFileNameWithoutExtension(jtFile);

            string cojt =
                Path.Combine(Settings.Output, name + ".cojt");

            // Always start with a clean COJT document.
            // Old TuneData can prevent the new Fixture/Gripper type
            // from being applied correctly.
            if (Directory.Exists(cojt))
            {
                Directory.Delete(cojt, true);
            }

            Directory.CreateDirectory(cojt);

            string targetJt =
                Path.Combine(cojt, Path.GetFileName(jtFile));

            if (File.Exists(targetJt))
                File.Delete(targetJt);

            File.Move(jtFile, targetJt);

            string type = DetectType(name);

            string job =
                Path.Combine(Settings.Jobs, name + ".job");

            using (StreamWriter sw = new StreamWriter(job, false))
            {
                sw.WriteLine("COJT=" + cojt);
                sw.WriteLine("TYPE=" + type);
            }

            Logger.Info("COJT folder created: " + cojt);
            Logger.Info("JT moved to COJT: " + targetJt);
            Logger.Info("JOB created: " + Path.GetFileName(job));
        }

        private static string DetectType(string name)
        {
            string upper = name.ToUpperInvariant();

            if (upper.Contains("_GR") || upper.Contains("_GG"))
                return "Gripper";

            return "Fixture";
        }
    }
}