using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CosmosShared;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Cosmos.Audio;

namespace Cosmos
{
    class Program
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool SetDllDirectory(string path);

        public static bool UpdateReady { get; private set; } = false;
        public static bool UpdateDownloading { get; private set; } = false;

        [STAThread]
        static void Main(string[] args)
        {
#if !DEBUG
            try
            {
#endif
            string applicationDirectory = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
            Directory.SetCurrentDirectory(applicationDirectory);
            string libraryDirectory = Path.Combine(applicationDirectory, "libs");
            if (Directory.Exists(libraryDirectory) && !SetDllDirectory(libraryDirectory))
            {
                string currentPath = Environment.GetEnvironmentVariable("PATH") ?? "";
                Environment.SetEnvironmentVariable("PATH", libraryDirectory + Path.PathSeparator + currentPath);
            }

            MIDIPreRenderAudio.Init();

            var s = new CosmosSettings();
            s.InitSoundfontListner();
            if (s.EnableUpdates)
            {
                if (File.Exists(CosmosUpdates.DefaultUpdatePackagePath))
                {
                    try
                    {
                        using (var z = File.OpenRead(CosmosUpdates.DefaultUpdatePackagePath))
                        using (ZipArchive archive = new ZipArchive(z))
                        { }
                        UpdateReady = true;
                        if (!CosmosUpdates.IsAnotherCosmosRunning())
                        {
                            if (args.Length == 0) Process.Start(CosmosUpdates.InstallerPath, "update -Reopen");
                            else Process.Start(CosmosUpdates.InstallerPath, "update -Reopen -ReopenArg \"" + args[0] + "\"");
                        }
                    }
                    catch (Exception e) { TryDownloadUpdatePackage(s.VersionName); }
                }
                else
                {
                    TryDownloadUpdatePackage(s.VersionName);
                }
            }

            var window = new MainWindow(s);
            if (args.Length != 0)
            {
                window.LoadMidi(args[0]);
            }
            window.ShowDialog();
#if !DEBUG
            }
            catch (Exception e)
            {
                string msg = e.Message + "\n" + e.Data + "\n";
                msg += e.StackTrace;
                MessageBox.Show(msg, "Cosmos has crashed!");
            }
#endif
        }

        static void TryDownloadUpdatePackage(string currVersion)
        {
            Task.Run(() =>
            {
                bool updateAvailable = false;
                try
                {
                    if (CosmosUpdates.GetLatestVersion() != currVersion) updateAvailable = true;
                }
                catch { }
                if (updateAvailable)
                {
                    UpdateDownloading = true;
                    try
                    {
                        var data = CosmosUpdates.DownloadAssetData(CosmosUpdates.DataAssetName);
                        var dest = File.OpenWrite(CosmosUpdates.DefaultUpdatePackagePath);
                        data.CopyTo(dest);
                        data.Close();
                        dest.Close();
                        UpdateReady = true;
                        UpdateDownloading = false;
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show("Couldn't download and save update package", "Update failed");
                        UpdateDownloading = false;
                    }
                }
            });
        }
    }
}
