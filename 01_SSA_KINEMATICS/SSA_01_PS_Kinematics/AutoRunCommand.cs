using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Tecnomatix.Engineering;

namespace SSA_01_PS_Kinematics
{
    [ComVisible(true)]
    [Guid("8F9B2F74-48D3-4B34-8B9F-91E4BDB28A11")]
    public class AutoRunCommand : ITxCommand
    {
        public ITxCommandEnabler CommandEnabler
        {
            get { return null; }
        }

        public bool Connect()
        {
            return true;
        }

        public void Disconnect()
        {
        }

        public void Execute(object cmdParams)
        {
            try
            {
                Type workerType = Assembly
                    .GetExecutingAssembly()
                    .GetType("SSA_01_PS_Kinematics.Services.AutomationEngine");

                if (workerType == null)
                    throw new Exception("AutomationWorker class not found.");

                MethodInfo runMethod = workerType.GetMethod(
                    "Run",
                    BindingFlags.Public | BindingFlags.Static);

                if (runMethod == null)
                    throw new Exception("AutomationWorker.Run method not found.");

                runMethod.Invoke(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("SSA command failed:" + Environment.NewLine + ex.ToString());
            }
        }
    }
}