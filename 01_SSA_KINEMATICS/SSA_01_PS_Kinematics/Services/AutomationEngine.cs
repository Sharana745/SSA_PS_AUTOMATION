using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Tecnomatix.Engineering;
using SSA_01_PS_Kinematics.Models;

namespace SSA_01_PS_Kinematics.Services
{
    public static class AutomationEngine
    {
        public static void Run()
        {
            int success = 0;
            int failed = 0;

            StringBuilder summary = new StringBuilder();

            try
            {
                Logger.Info("SSA Automation started.");

                JobInfo[] jobs = JobReader.ReadJobs();

                if (jobs.Length == 0)
                {
                    MessageBox.Show("No jobs found.", "SSA Conversion Summary");
                    CloseProcessSimulate();
                    return;
                }

                foreach (JobInfo job in jobs)
                {
                    try
                    {
                        Logger.Info("Processing: " + job.Name);

                        TuneDataCreator.Create(job);

                        TxComponent comp = ComponentInserter.Insert(job);

                        UnitKinematicsProcessor.Process(comp);

                        JobReader.MoveToDone(job);

                        success++;

                        summary.AppendLine(job.Name + "  -  CONVERTED");
                        Logger.Info("SUCCESS: " + job.Name);
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message == "__NO_JOINT__")
                        {
                            success++;

                            summary.AppendLine(job.Name + " - CONVERTED");
                            summary.AppendLine("    No Joint Created (axis1 / axis2 not found)");
                            summary.AppendLine();

                            Logger.Info(job.Name + " converted without joint.");

                            JobReader.MoveToDone(job);

                            continue;
                        }

                        failed++;

                        string reason = GetShortReason(ex);

                        summary.AppendLine(job.Name + "  -  ERROR");
                        summary.AppendLine("    Reason: " + reason);
                        summary.AppendLine();

                        Logger.Error("FAILED: " + job.Name);
                        Logger.Error(ex.ToString());

                        try
                        {
                            JobReader.MoveToError(job);
                        }
                        catch { }
                    }
                }

                string message =
                    "SSA Conversion Completed" + Environment.NewLine +
                    "Success = " + success + Environment.NewLine +
                    "Failed = " + failed + Environment.NewLine +
                    Environment.NewLine +
                    summary.ToString();

                MessageBox.Show(message, "SSA Conversion Summary");

                CloseProcessSimulate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "SSA automation failed:" + Environment.NewLine + ex.Message,
                    "SSA Conversion Error");

                Logger.Error(ex.ToString());

                CloseProcessSimulate();
            }
        }

        private static string GetShortReason(Exception ex)
        {
            string msg = ex.Message;

            if (msg.Contains("COJT folder does not exist"))
                return "COJT input folder missing.";

            if (msg.Contains("axis1 or axis2 missing"))
                return "axis1 / axis2 missing in input JT.";

            if (msg.Contains("MOBILE_PARTS.2 missing"))
                return "MOBILE_PARTS.2 missing. Open position geometry missing.";

            if (msg.Contains("Link objects missing"))
                return "Link objects missing. Check MOBILE_PARTS.1 / fixed geometry.";

            if (msg.Contains("Inserted object is not TxComponent"))
                return "Inserted unit is not a valid component.";

            return msg;
        }

        private static void CloseProcessSimulate()
        {
            try
            {
                Thread.Sleep(3000);
                Process.GetCurrentProcess().Kill();
            }
            catch
            {
            }
        }
    }
}