using System;
using System.IO;
using SSA_01_PS_Kinematics.Models;
using Tecnomatix.Engineering.DataTypes;
using Tecnomatix.Engineering.Utilities;

namespace SSA_01_PS_Kinematics.Services
{
    public static class TuneDataCreator
    {
        public static void Create(JobInfo job)
        {
            if (job == null)
                throw new ArgumentNullException("job");

            if (!Directory.Exists(job.CojtPath))
            {
                throw new Exception(
                    "COJT folder does not exist: " +
                    job.CojtPath);
            }

            string planningType =
                NormalizePlanningType(job.ComponentType);

            Logger.Info(
                "Creating TuneData. Unit=" + job.Name +
                " | PlanningType=" + planningType +
                " | COJT=" + job.CojtPath);

            TxTunePmDocumentManager manager =
                new TxTunePmDocumentManager();

            TxTunePmDocumentPrototypeData prototype =
                manager.CreatePrototypeData(planningType);

            if (prototype == null)
            {
                throw new Exception(
                    "Process Simulate did not create prototype data for planning type: " +
                    planningType);
            }

            manager.SavePrototypeDataToDocument(
                job.CojtPath,
                prototype);

            Logger.Info(
                "TuneData saved successfully. PlanningType=" +
                planningType);
        }

        private static string NormalizePlanningType(string value)
        {
            string type =
                (value ?? string.Empty).Trim();

            if (type.Equals(
                    "Fixture",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Fixture";
            }

            if (type.Equals(
                    "Gripper",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Gripper";
            }

            throw new Exception(
                "Unsupported planning type: '" +
                type +
                "'. Expected Fixture or Gripper.");
        }
    }
}