using Tecnomatix.Engineering;
using SSA_01_PS_Kinematics.Engine;

namespace SSA_01_PS_Kinematics.Services
{
    public static class UnitKinematicsProcessor
    {
        public static void Process(TxComponent component)
        {
            Logger.Info("Starting kinematics: " + component.Name);

            KinematicsEngine.Run(component);

            Logger.Info("Kinematics completed: " + component.Name);
        }
    }
}