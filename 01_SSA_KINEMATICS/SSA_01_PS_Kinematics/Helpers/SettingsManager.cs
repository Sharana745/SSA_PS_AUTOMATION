using System;
using System.IO;
using System.Xml.Linq;

namespace SSA_01_PS_Kinematics.Helpers
{
    public static class SettingsManager
    {
        private static readonly XDocument Xml;

        static SettingsManager()
        {
            string config = FindConfig();

            if (!File.Exists(config))
            {
                throw new FileNotFoundException(
                    "SSA_Settings.xml not found.",
                    config);
            }

            Xml = XDocument.Load(config);
        }

        private static string FindConfig()
        {
            // Main development / deployment location
            string rootConfig =
                @"C:\SHARANA\AUTOMATION\01_SSA_TOOLS\SSA_PS_KIN_V1\SSA_Settings.xml";

            if (File.Exists(rootConfig))
                return rootConfig;

            string[] paths =
            {
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "SSA_Settings.xml"),

                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..",
                    "SSA_Settings.xml"),

                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..",
                    "..",
                    "SSA_Settings.xml"),

                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..",
                    "..",
                    "..",
                    "SSA_Settings.xml"),

                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..",
                    "..",
                    "..",
                    "..",
                    "SSA_Settings.xml")
            };

            foreach (string path in paths)
            {
                string fullPath = Path.GetFullPath(path);

                if (File.Exists(fullPath))
                    return fullPath;
            }

            return rootConfig;
        }

        private static string Read(string name)
        {
            XElement element = Xml.Root.Element(name);

            if (element == null)
                throw new Exception(name + " missing in SSA_Settings.xml");

            return element.Value.Trim();
        }

        private static string ResolveFromRoot(string settingName)
        {
            string value = Read(settingName);

            if (Path.IsPathRooted(value))
                return value;

            return Path.GetFullPath(
                Path.Combine(RootFolder, value));
        }

        public static string RootFolder =>
            Read("RootFolder");

        public static string InputFolder =>
            ResolveFromRoot("InputFolder");

        public static string OutputFolder =>
            ResolveFromRoot("OutputFolder");

        public static string JobsFolder =>
            ResolveFromRoot("JobsFolder");

        public static string DoneFolder =>
            ResolveFromRoot("DoneFolder");

        public static string ErrorFolder =>
            ResolveFromRoot("ErrorFolder");

        public static string LogFolder =>
            ResolveFromRoot("LogFolder");

        public static string TemplateFolder =>
            ResolveFromRoot("TemplateFolder");

        public static string DllFolder =>
            ResolveFromRoot("DllFolder");

        public static string AppFolder =>
            ResolveFromRoot("AppFolder");

        public static string StudyFile =>
            Path.Combine(
                TemplateFolder,
                Read("StudyFile"));

        public static string DefaultStudy =>
            Path.Combine(
                TemplateFolder,
                Read("DefaultStudy"));
    }
}