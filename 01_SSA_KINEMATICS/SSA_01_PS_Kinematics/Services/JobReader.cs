using System.Collections;
using System.IO;
using SSA_01_PS_Kinematics.Models;

namespace SSA_01_PS_Kinematics.Services
{
    public static class JobReader
    {
        public static JobInfo[] ReadJobs()
        {
            Directory.CreateDirectory(Settings.Jobs);

            string[] files = Directory.GetFiles(Settings.Jobs, "*.job");
            ArrayList list = new ArrayList();

            foreach (string file in files)
            {
                JobInfo job = new JobInfo();
                job.JobFile = file;
                job.ComponentType = "Fixture";

                foreach (string line in File.ReadAllLines(file))
                {
                    if (line.StartsWith("COJT="))
                        job.CojtPath = line.Substring(5).Trim();

                    if (line.StartsWith("TYPE="))
                        job.ComponentType = line.Substring(5).Trim();
                }

                if (!string.IsNullOrEmpty(job.CojtPath))
                    list.Add(job);
            }

            return (JobInfo[])list.ToArray(typeof(JobInfo));
        }

        public static void MoveToDone(JobInfo job)
        {
            Directory.CreateDirectory(Settings.Done);

            string target = Path.Combine(Settings.Done, Path.GetFileName(job.JobFile));

            if (File.Exists(target))
                File.Delete(target);

            File.Move(job.JobFile, target);
        }

        public static void MoveToError(JobInfo job)
        {
            Directory.CreateDirectory(Settings.Error);

            string target = Path.Combine(Settings.Error, Path.GetFileName(job.JobFile));

            if (File.Exists(target))
                File.Delete(target);

            File.Move(job.JobFile, target);
        }
    }
}