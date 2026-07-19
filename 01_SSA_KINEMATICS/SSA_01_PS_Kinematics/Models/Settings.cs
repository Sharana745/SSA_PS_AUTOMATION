using SSA_01_PS_Kinematics.Helpers;

namespace SSA_01_PS_Kinematics.Models
{
    public static class Settings
    {
        public static string Root => SettingsManager.RootFolder;

        public static string Output => SettingsManager.OutputFolder;

        public static string Jobs => SettingsManager.JobsFolder;

        public static string Done => SettingsManager.DoneFolder;

        public static string Error => SettingsManager.ErrorFolder;

        public static string Log => SettingsManager.LogFolder;
    }
}