using System.IO;
using SSA_PS_Watcher.Models;

namespace SSA_PS_Watcher.Services
{
    public static class FolderService
    {
        public static void EnsureAllFolders()
        {
            Directory.CreateDirectory(Settings.Root);
            Directory.CreateDirectory(Settings.Input);
            Directory.CreateDirectory(Settings.Output);
            Directory.CreateDirectory(Settings.Jobs);
            Directory.CreateDirectory(Settings.Done);
            Directory.CreateDirectory(Settings.Error);
            Directory.CreateDirectory(Settings.Log);
            Directory.CreateDirectory(Settings.Template);
            Directory.CreateDirectory(Settings.DllFolder);
        }
    }
}