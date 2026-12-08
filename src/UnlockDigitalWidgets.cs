using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

[assembly: AssemblyTitle("UNLOCK DIGITAL Desktop Widgets")]
[assembly: AssemblyDescription("Glassmorphic Desktop Widgets & Dock Suite for Windows")]
[assembly: AssemblyCompany("UNLOCK DIGITAL")]
[assembly: AssemblyProduct("UNLOCK DIGITAL Desktop Widgets")]
[assembly: AssemblyVersion("1.5.0.0")]
[assembly: AssemblyFileVersion("1.5.0.0")]

namespace UnlockDigital.Widgets
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string scriptPath = Path.Combine(baseDir, "ProDesktopWidgets.ps1");

            if (!File.Exists(scriptPath))
            {
                string localFallback = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "UNLOCK DIGITAL", "Widgets", "ProDesktopWidgets.ps1"
                );
                if (File.Exists(localFallback))
                    scriptPath = localFallback;
            }

            if (!File.Exists(scriptPath))
            {
                MessageBox.Show(
                    "Could not locate ProDesktopWidgets.ps1.\nPlease reinstall UNLOCK DIGITAL Desktop Widgets.",
                    "UNLOCK DIGITAL Widgets",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
                return;
            }

            string extraArgs = (args != null && args.Length > 0) ? " " + string.Join(" ", args) : "";
            string psExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"WindowsPowerShell\v1.0\powershell.exe");
            if (!File.Exists(psExe)) psExe = "powershell.exe";

            var psi = new ProcessStartInfo
            {
                FileName = psExe,
                Arguments = string.Format("-NoProfile -STA -WindowStyle Hidden -ExecutionPolicy Bypass -File \"{0}\"{1}", scriptPath, extraArgs),
                WorkingDirectory = Path.GetDirectoryName(scriptPath),
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            try
            {
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to launch widgets: " + ex.Message, "UNLOCK DIGITAL Widgets", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
