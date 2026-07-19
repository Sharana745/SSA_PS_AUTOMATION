using SSA_PS_Watcher.Models;
using SSA_PS_Watcher.Services;
using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace SSA_PS_Watcher
{
    public partial class MainForm : Form
    {
        private FileSystemWatcher watcher;

        public MainForm()
        {
            InitializeComponent();

            FolderService.EnsureAllFolders();
            Logger.Info("SSA Watcher Started");

            StartWatching();

            MessageBox.Show("SSA Watcher Started");
        }

        private void StartWatching()
        {
            watcher = new FileSystemWatcher();
            watcher.Path = Settings.Input;
            watcher.Filter = "*.jt";
            watcher.Created += Watcher_Created;
            watcher.EnableRaisingEvents = true;

            Logger.Info("Watching INPUT: " + Settings.Input);
        }

        private void Watcher_Created(object sender, FileSystemEventArgs e)
        {
            try
            {
                Thread.Sleep(1000);

                JobService.CreateJob(e.FullPath);

                PSLauncher.OpenPS();

                Logger.Info("JT detected and job created: " + e.Name);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.ToString());
            }
        }
    }
}