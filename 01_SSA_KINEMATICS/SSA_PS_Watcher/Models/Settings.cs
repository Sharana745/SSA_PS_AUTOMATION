using SSA_PS_Watcher.Helpers;

namespace SSA_PS_Watcher.Models
{
    public static class Settings
    {
        public static string Root => SettingsManager.RootFolder;

        public static string Input => SettingsManager.InputFolder;

        public static string Output => SettingsManager.OutputFolder;

        public static string Jobs => SettingsManager.JobsFolder;

        public static string Done => SettingsManager.DoneFolder;

        public static string Error => SettingsManager.ErrorFolder;

        public static string Log => SettingsManager.LogFolder;

        public static string Template => SettingsManager.TemplateFolder;

        public static string DllFolder => SettingsManager.DllFolder;

        public static string PsStudy => SettingsManager.StudyFile;
    }
}