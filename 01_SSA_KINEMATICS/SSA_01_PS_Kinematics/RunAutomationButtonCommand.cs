using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Tecnomatix.Engineering;

namespace SSA_01_PS_Kinematics
{
    [ComVisible(true)]
    [Guid("4D98FD4D-980D-4B78-9C55-1B1F3C31F321")]
    public class RunAutomationButtonCommand : TxButtonCommand
    {
        private static Timer timer;
        private static int tickCount;
        private static bool running;

        private static readonly string Root =
            @"C:\SHARANA\AUTOMATION\01_SSA_TOOLS\SSA_PS_KIN_V1";

        private static readonly string FlagFile =
            Path.Combine(Root, "AUTO_RUN.flag");

        public override string Category => "SSA Tools";
        public override string Name => "Run SSA Automation";
        public override string Tooltip => "Run SSA Process Simulate Kinematics Automation";
        public override string Description => "Processes pending SSA kinematics jobs.";
        public override bool Expose => true;

        public override bool Connect()
        {
            StartAutoRunTimer(); 
            return true;
        }

        public override void Execute(object cmdParams)
        {
            RunAutomation();
        }

        private static void StartAutoRunTimer()
        {
            if (timer != null)
                return;

            timer = new Timer();
            timer.Interval = 5000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private static void Timer_Tick(object sender, EventArgs e)
        {
            tickCount++;

            if (running)
                return;

            if (tickCount > 24)
            {
                timer.Stop();
                timer.Dispose();
                timer = null;
                return;
            }

            if (!File.Exists(FlagFile))
                return;

            try
            {
                running = true;

                File.Delete(FlagFile);

                timer.Stop();

                RunAutomation();
            }
            finally
            {
                running = false;
            }
        }

        private static void RunAutomation()
        {
            try
            {
                Type engineType = Assembly
                    .GetExecutingAssembly()
                    .GetType("SSA_01_PS_Kinematics.Services.AutomationEngine");

                if (engineType == null)
                    throw new Exception("AutomationEngine class not found.");

                MethodInfo runMethod = engineType.GetMethod(
                    "Run",
                    BindingFlags.Public | BindingFlags.Static);

                if (runMethod == null)
                    throw new Exception("AutomationEngine.Run method not found.");

                runMethod.Invoke(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Run SSA Automation failed:" + Environment.NewLine + ex);
            }
        }
    }
}