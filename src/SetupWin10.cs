using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Microsoft.Win32;

[assembly: AssemblyTitle("UNLOCK DIGITAL Desktop Widgets Setup")]
[assembly: AssemblyDescription("Native C# WPF Installer for UNLOCK DIGITAL Desktop Widgets v1.5.0")]
[assembly: AssemblyCompany("UNLOCK DIGITAL")]
[assembly: AssemblyProduct("UNLOCK DIGITAL Desktop Widgets")]
[assembly: AssemblyVersion("1.5.0.0")]
[assembly: AssemblyFileVersion("1.5.0.0")]

namespace UnlockDigital.Setup
{
    public class SetupWindow : Window
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        private CheckBox chkAutoStart;
        private CheckBox chkShortcuts;
        private CheckBox chkWallpaper;
        private CheckBox chkLaunch;
        private ProgressBar progress;
        private TextBlock statusTxt;
        private Button btnInstall;
        private Button btnClose;
        private readonly string pkgRoot;

        public SetupWindow()
        {
            pkgRoot = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');

            Title = "UNLOCK DIGITAL Desktop Widgets — Setup v1.5.0";
            Width = 500;
            Height = 470;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;

            var root = new Border
            {
                CornerRadius = new CornerRadius(18),
                BorderThickness = new Thickness(1),
                BorderBrush = Br("#2EFFFFFF"),
                Background = LinearGrad("#F50C1220", "#F5060A12", 0.1, 0, 0.9, 1),
                Effect = new DropShadowEffect { BlurRadius = 28, ShadowDepth = 0, Opacity = 0.7, Color = Colors.Black }
            };

            var outer = new Grid();
            outer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(3) });
            outer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var accent = new Border
            {
                Height = 3,
                CornerRadius = new CornerRadius(17, 17, 0, 0),
                Background = AccentGrad()
            };
            Grid.SetRow(accent, 0);
            outer.Children.Add(accent);

            var body = new StackPanel { Margin = new Thickness(24, 18, 24, 22) };
            Grid.SetRow(body, 1);
            outer.Children.Add(body);

            // Header
            var hdr = new DockPanel { Margin = new Thickness(0, 0, 0, 14), Background = Brushes.Transparent };
            hdr.MouseLeftButtonDown += (s, e) => { try { DragMove(); } catch { } };

            btnClose = new Button
            {
                Content = "✕",
                Width = 30,
                Height = 28,
                Background = Br("#14FFFFFF"),
                Foreground = Br("#CBD5E1"),
                BorderBrush = Br("#22FFFFFF"),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();
            DockPanel.SetDock(btnClose, Dock.Right);
            hdr.Children.Add(btnClose);

            var titleStack = new StackPanel();
            titleStack.Children.Add(Txt("UNLOCK DIGITAL Widgets", 19, "#F8FAFC", FontWeights.Bold));
            titleStack.Children.Add(Txt("v1.5.0  •  Native C# WPF Setup Wizard", 11, "#38BDF8", FontWeights.SemiBold));
            hdr.Children.Add(titleStack);
            body.Children.Add(hdr);

            // Info card
            var infoCard = new Border
            {
                CornerRadius = new CornerRadius(12),
                Background = Br("#10FFFFFF"),
                BorderBrush = Br("#18FFFFFF"),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 14)
            };
            string targetDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UNLOCK DIGITAL", "Widgets");
            var infoStack = new StackPanel();
            infoStack.Children.Add(Txt("Install Location (Per-User, No Admin Required):", 10.5, "#94A3B8", FontWeights.SemiBold));
            var pathTxt = Txt(targetDir, 10.5, "#E2E8F0", FontWeights.Normal);
            pathTxt.Margin = new Thickness(0, 3, 0, 0);
            pathTxt.TextTrimming = TextTrimming.CharacterEllipsis;
            infoStack.Children.Add(pathTxt);
            infoCard.Child = infoStack;
            body.Children.Add(infoCard);

            // Options
            chkAutoStart = MakeCheck("Start automatically when I sign in to Windows", true);
            chkShortcuts = MakeCheck("Create Start Menu & Desktop shortcuts", true);
            chkWallpaper = MakeCheck("Apply UNLOCK DIGITAL 4K Wallpaper", true);
            chkLaunch = MakeCheck("Launch Desktop Widgets after installation", true);

            body.Children.Add(chkAutoStart);
            body.Children.Add(chkShortcuts);
            body.Children.Add(chkWallpaper);
            body.Children.Add(chkLaunch);

            // Progress
            statusTxt = Txt("Ready to install UNLOCK DIGITAL Desktop Widgets v1.5.0", 10.5, "#94A3B8", FontWeights.Normal);
            statusTxt.Margin = new Thickness(0, 14, 0, 6);
            body.Children.Add(statusTxt);

            progress = new ProgressBar
            {
                Height = 8,
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Background = Br("#1AFFFFFF"),
                Foreground = Br("#38BDF8"),
                BorderThickness = new Thickness(0)
            };
            body.Children.Add(progress);

            // Action row
            var btnRow = new DockPanel { Margin = new Thickness(0, 20, 0, 0) };
            var verNote = Txt("Windows 10 / 11 • Glassmorphic Suite", 9.5, "#64748B", FontWeights.Normal);
            verNote.VerticalAlignment = VerticalAlignment.Center;
            btnRow.Children.Add(verNote);

            btnInstall = new Button
            {
                Content = "Install Now",
                Padding = new Thickness(22, 9, 22, 9),
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                Background = AccentGrad(),
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            DockPanel.SetDock(btnInstall, Dock.Right);
            btnInstall.Click += OnInstallClick;
            btnRow.Children.Add(btnInstall);
            body.Children.Add(btnRow);

            root.Child = outer;
            Content = root;
        }

        private async void OnInstallClick(object sender, RoutedEventArgs e)
        {
            btnInstall.IsEnabled = false;
            btnClose.IsEnabled = false;
            bool doAuto = chkAutoStart.IsChecked == true;
            bool doShort = chkShortcuts.IsChecked == true;
            bool doWall = chkWallpaper.IsChecked == true;
            bool doLaunch = chkLaunch.IsChecked == true;

            try
            {
                await Task.Run(() => RunInstall(doAuto, doShort, doWall, doLaunch));
                SetStatus("Installation complete! Enjoy your new desktop.", 100, "#34D399");
                btnInstall.Content = "Done (Close)";
                btnInstall.IsEnabled = true;
                btnClose.IsEnabled = true;
                btnInstall.Click -= OnInstallClick;
                btnInstall.Click += (s2, e2) => Close();
            }
            catch (Exception ex)
            {
                SetStatus("Error: " + ex.Message, 0, "#F87171");
                btnInstall.IsEnabled = true;
                btnClose.IsEnabled = true;
            }
        }

        private void RunInstall(bool doAuto, bool doShort, bool doWall, bool doLaunch)
        {
            string payloadDir = Path.Combine(pkgRoot, "payload");
            string setupDir = Path.Combine(pkgRoot, "setup");
            if (!Directory.Exists(payloadDir))
                throw new DirectoryNotFoundException("Missing payload folder next to Setup-Win10.exe");

            string installDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "UNLOCK DIGITAL", "Widgets"
            );

            SetStatus("Stopping any running widget instances...", 15, "#38BDF8");
            try
            {
                foreach (var p in Process.GetProcessesByName("UnlockDigitalWidgets"))
                {
                    try { p.Kill(); p.WaitForExit(1500); } catch { }
                }
            }
            catch { }

            SetStatus("Copying application files...", 35, "#38BDF8");
            Directory.CreateDirectory(installDir);
            foreach (string file in Directory.GetFiles(payloadDir))
            {
                string dest = Path.Combine(installDir, Path.GetFileName(file));
                File.Copy(file, dest, true);
            }
            string uninstSrc = Path.Combine(setupDir, "Uninstall.ps1");
            if (File.Exists(uninstSrc))
                File.Copy(uninstSrc, Path.Combine(installDir, "Uninstall.ps1"), true);

            SetStatus("Configuring Windows Registry & Auto-Start...", 60, "#38BDF8");
            string exePath = Path.Combine(installDir, "UnlockDigitalWidgets.exe");
            string vbsPath = Path.Combine(installDir, "ProDesktopWidgets.vbs");
            string launchTarget = File.Exists(exePath) ? exePath : vbsPath;

            if (doAuto)
            {
                using (var runKey = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                {
                    runKey.SetValue("UNLOCK DIGITAL Widgets", "\"" + launchTarget + "\"");
                }
            }

            using (var unKey = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\UNLOCK DIGITAL Widgets"))
            {
                unKey.SetValue("DisplayName", "UNLOCK DIGITAL Desktop Widgets");
                unKey.SetValue("DisplayVersion", "1.5.0");
                unKey.SetValue("Publisher", "UNLOCK DIGITAL");
                unKey.SetValue("InstallLocation", installDir);
                unKey.SetValue("DisplayIcon", Path.Combine(installDir, "UNLOCK-DIGITAL.ico"));
                unKey.SetValue("UninstallString", "powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File \"" + Path.Combine(installDir, "Uninstall.ps1") + "\"");
                unKey.SetValue("NoModify", 1);
                unKey.SetValue("NoRepair", 1);
            }

            if (doShort)
            {
                SetStatus("Creating Start Menu & Desktop shortcuts...", 78, "#38BDF8");
                string smDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "UNLOCK DIGITAL");
                Directory.CreateDirectory(smDir);
                string ico = Path.Combine(installDir, "UNLOCK-DIGITAL.ico");
                CreateShortcut(Path.Combine(smDir, "Desktop Widgets.lnk"), launchTarget, "", installDir, ico);
                CreateShortcut(Path.Combine(smDir, "Widgets Settings.lnk"), "powershell.exe", "-NoProfile -STA -WindowStyle Hidden -ExecutionPolicy Bypass -File \"" + Path.Combine(installDir, "ProDesktopWidgets.ps1") + "\" -WidgetsManager", installDir, ico);
                CreateShortcut(Path.Combine(smDir, "Uninstall Widgets.lnk"), "powershell.exe", "-NoProfile -STA -ExecutionPolicy Bypass -File \"" + Path.Combine(installDir, "Uninstall.ps1") + "\"", installDir, ico);

                string desktopLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "UNLOCK DIGITAL Widgets.lnk");
                CreateShortcut(desktopLnk, launchTarget, "", installDir, ico);
            }

            if (doWall)
            {
                string wp = Path.Combine(installDir, "wallpaper.png");
                if (File.Exists(wp))
                {
                    SetStatus("Applying 4K Glassmorphic Wallpaper...", 88, "#38BDF8");
                    SystemParametersInfo(0x0014, 0, wp, 0x01 | 0x02);
                }
            }

            if (doLaunch)
            {
                SetStatus("Launching UNLOCK DIGITAL Widgets...", 95, "#38BDF8");
                Process.Start(new ProcessStartInfo
                {
                    FileName = launchTarget,
                    WorkingDirectory = installDir,
                    UseShellExecute = true
                });
            }
        }

        private void CreateShortcut(string lnkPath, string target, string args, string workDir, string iconPath)
        {
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                dynamic shell = Activator.CreateInstance(t);
                var sc = shell.CreateShortcut(lnkPath);
                sc.TargetPath = target;
                sc.Arguments = args;
                sc.WorkingDirectory = workDir;
                if (File.Exists(iconPath)) sc.IconLocation = iconPath + ",0";
                sc.Save();
            }
            catch { }
        }

        private void SetStatus(string text, double pct, string hex)
        {
            Dispatcher.Invoke(() =>
            {
                statusTxt.Text = text;
                statusTxt.Foreground = Br(hex);
                progress.Value = pct;
            });
        }

        private static CheckBox MakeCheck(string text, bool isChecked)
        {
            return new CheckBox
            {
                Content = text,
                IsChecked = isChecked,
                Foreground = Br("#E2E8F0"),
                FontSize = 11.5,
                Margin = new Thickness(0, 0, 0, 8),
                Cursor = Cursors.Hand
            };
        }

        private static TextBlock Txt(string text, double size, string hex, FontWeight weight)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = size,
                Foreground = Br(hex),
                FontWeight = weight,
                FontFamily = new FontFamily("Segoe UI")
            };
        }

        private static SolidColorBrush Br(string hex)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();
            return b;
        }

        private static LinearGradientBrush LinearGrad(string c1, string c2, double x1, double y1, double x2, double y2)
        {
            var g = new LinearGradientBrush { StartPoint = new Point(x1, y1), EndPoint = new Point(x2, y2) };
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(c1), 0));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(c2), 1));
            return g;
        }

        private static LinearGradientBrush AccentGrad()
        {
            var g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#38BDF8"), 0));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#8B5CF6"), 0.55));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#34D399"), 1));
            return g;
        }

        [STAThread]
        public static void Main()
        {
            var app = new Application();
            app.Run(new SetupWindow());
        }
    }
}
