using System;
using System.IO;
using SSA_01_PS_Kinematics.Models;
using Tecnomatix.Engineering;

namespace SSA_01_PS_Kinematics.Services
{
    public static class ComponentInserter
    {
        public static TxComponent Insert(JobInfo job)
        {
            string name = Path.GetFileNameWithoutExtension(job.CojtPath);

            ITxComponentCreation root =
                TxApplication.ActiveDocument.PhysicalRoot as ITxComponentCreation;

            if (root == null)
                throw new Exception("PhysicalRoot cannot insert components.");

            TxInsertComponentCreationData data =
                new TxInsertComponentCreationData(name, job.CojtPath);

            ITxComponent inserted = root.InsertComponent(data);

            TxComponent comp = inserted as TxComponent;

            if (comp == null)
                throw new Exception("Inserted object is not TxComponent. Type = " + inserted.GetType().FullName);

            Logger.Info("Component inserted: " + comp.Name);

            return comp;
        }
    }
}