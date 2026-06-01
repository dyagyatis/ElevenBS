using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Markup;
using BlueStacks.Common;
using Microsoft.Win32;
using Xilium.CefGlue;

namespace BlueStacks.BlueStacksUI
{
    // Класс помечен как partial, но БЕЗ реализации IComponentConnector и сгенерированных методов
    public partial class App : global::System.Windows.Application
    {
        // Token: 0x04000B1A RID: 2842
        private static Mutex mBluestacksUILock;

        // Token: 0x04000B1C RID: 2844
        internal static Fraction defaultResolution;

        // ПОЛЕ _contentLoaded УДАЛЕНО

        // Token: 0x1700035B RID: 859
        // (get) Token: 0x060013C1 RID: 5057
        // (set) Token: 0x060013C2 RID: 5058
        public static Mutex BlueStacksUILock
        {
            get
            {
                return App.mBluestacksUILock;
            }
            set
            {
                App.mBluestacksUILock = value;
            }
        }

        // Token: 0x1700035C RID: 860
        // (get) Token: 0x060013C3 RID: 5059
        // (set) Token: 0x060013C4 RID: 5060
        internal static bool IsApplicationActive { get; set; }

        // Token: 0x060013C5 RID: 5061
        [STAThread]
        public static void Main(string[] args)
        {
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
            App.InitExceptionAndLogging();
            ProcessUtils.LogParentProcessDetails();
            if (args != null)
            {
                App.ParseWebMagnetArgs(ref args);
                Opt.Instance.Parse(args);
            }
            Oem.CurrentOemFilePath = Path.Combine(Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory.Trim(new char[] { '\\' })).FullName, "Engine"), "Oem.cfg");
            PortableInstaller.CheckAndRunPortableInstaller();
            if (!RegistryManager.Instance.Guest.ContainsKey(Opt.Instance.vmname))
            {
                Opt.Instance.vmname = "Android";
            }
            Strings.CurrentDefaultVmName = Opt.Instance.vmname;
            if (Opt.Instance.mergeCfg)
            {
                KMManager.MergeConfig(Opt.Instance.newPDPath);
                Environment.Exit(0);
            }
            string text = "Bluestacks/" + RegistryManager.Instance.ClientVersion;
            if (!string.Join(string.Empty, args).Contains(text))
            {
                Logger.Info("BOOT_STAGE: Client starting");
                RegistryManager.ClientThemeName = RegistryManager.Instance.GetClientThemeNameFromRegistry();
                if (FeatureManager.Instance.IsCustomUIForDMM || !BlueStacksUpdater.CheckIfDownloadedFileExist())
                {
                    App app = new App();
                    app.Startup += App.Application_Startup;
                    app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                    app.InitializeComponent(); // Этот вызов остается, так как метод будет в сгенерированной части
                    App.CheckIfAlreadyRunning();
                    RegistryManager.Instance.ClientLaunchParams = Opt.Instance.Json;
                    App.defaultResolution = new Fraction((long)RegistryManager.Instance.Guest[Strings.CurrentDefaultVmName].GuestWidth, (long)RegistryManager.Instance.Guest[Strings.CurrentDefaultVmName].GuestHeight);
                    SystemEvents.DisplaySettingsChanged += App.HandleDisplaySettingsChanged;
                    BGPHelper.InitHttpServerAsync();
                    BlueStacksUIUtils.RunInstance(Strings.CurrentDefaultVmName, Opt.Instance.h);
                    RegistryManager.Instance.CurrentFarmModeStatus = false;
                    AppUsageTimer.SessionEventHandler();
                    if (!FeatureManager.Instance.IsCustomUIForDMM)
                    {
                        PromotionManager.ReloadPromotionsAsync();
                        GrmManager.UpdateGrmAsync(null);
                        GuidanceCloudInfoManager.Instance.AppsGuidanceCloudInfoRefresh();
                    }
                    if (!FeatureManager.Instance.IsHtmlHome)
                    {
                        BlueStacksUIUtils.DictWindows[Strings.CurrentDefaultVmName].CreateFirebaseBrowserControl();
                    }
                    MemoryManager.TrimMemory(true);
                    app.Run();
                }
                else
                {
                    BlueStacksUpdater.HandleUpgrade(RegistryManager.Instance.DownloadedUpdateFile);
                }
            }
            else
            {
                CefHelper.InitCef(args, text);
            }
            AppUsageTimer.DetachSessionEventHandler();
            CefRuntime.Shutdown();
            App.ExitApplication();
        }

        // Token: 0x060013C6 RID: 5062
        private static void HandleDisplaySettingsChanged(object sender, EventArgs e)
        {
            try
            {
                foreach (MainWindow mainWindow in BlueStacksUIUtils.DictWindows.Values.ToList<MainWindow>())
                {
                    if (mainWindow != null && !mainWindow.mClosed)
                    {
                        mainWindow.HandleDisplaySettingsChanged();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Exception in HandleDisplaySettingsChanged. Exception: " + ex.ToString());
            }
        }

        // Token: 0x060013C7 RID: 5063
        private static void ParseWebMagnetArgs(ref string[] args)
        {
            if (args.Length != 0 && args[0].StartsWith("bluestacksgp:", StringComparison.InvariantCultureIgnoreCase))
            {
                Logger.Info("Handling web uri: " + args[0]);
                string[] array = args[0].Split(new char[] { ':' }, 2);
                string[] array2 = new string[args.Length + 1];
                string[] array3 = Uri.UnescapeDataString(array[1]).TrimStart(new char[0]).Split(new char[] { ' ' }, 2);
                if (array3.Length > 1)
                {
                    Array.Copy(array3, 0, array2, 0, 2);
                    Array.Copy(args, 1, array2, 2, args.Length - 1);
                    args = array2;
                    return;
                }
                args[0] = array3[0];
            }
        }

        // Token: 0x060013C8 RID: 5064
        private static void InitExceptionAndLogging()
        {
            Logger.InitLog("BlueStacksUI", "BlueStacksUI", true);
            global::System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            global::System.Windows.Forms.Application.ThreadException += App.Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += App.CurrentDomain_UnhandledException;
        }

        // Token: 0x060013C9 RID: 5065
        private static void Application_Startup(object sender, StartupEventArgs e)
        {
            Logger.Info("In Application_Startup");
            ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback(App.ValidateRemoteCertificate));
            ServicePointManager.DefaultConnectionLimit = 1000;
        }

        // Token: 0x060013CA RID: 5066
        private static bool ValidateRemoteCertificate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors policyErrors)
        {
            return true;
        }

        // Token: 0x060013CB RID: 5067
        private static void CheckIfAlreadyRunning()
        {
            try
            {
                if (ProcessUtils.IsAlreadyRunning("Global\\BlueStacks_DiskCompactor_Lockbgp64"))
                {
                    Logger.Info("Disk compaction is running in background");
                    using (List<string>.Enumerator enumerator = GetProcessExecutionPath.GetApplicationPath(Process.GetProcessesByName("DiskCompactionTool")).GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            if (enumerator.Current.Equals(Path.Combine(RegistryStrings.InstallDir, "DiskCompactionTool.exe"), StringComparison.InvariantCultureIgnoreCase))
                            {
                                CustomMessageWindow customMessageWindow = new CustomMessageWindow();
                                customMessageWindow.ImageName = "ProductLogo";
                                customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_EXIT_BLUESTACKS_DUE_TO_DISK_COMPACTION_HEADING", "");
                                customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_EXIT_BLUESTACKS_DUE_TO_DISK_COMPACTION_MESSAGE", "");
                                customMessageWindow.AddButton(ButtonColors.Blue, "STRING_OK", null, null, false, null);
                                customMessageWindow.CloseButtonHandle(null, null);
                                customMessageWindow.ShowDialog();
                                Logger.Info("Disk compaction running for this instance. Exiting this instance");
                                App.ExitApplication();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to check if disk compaction is running: " + ex.Message);
            }
            string text;
            if (!Opt.Instance.force && ProcessUtils.IsAnyInstallerProcesRunning(out text) && !string.IsNullOrEmpty(text))
            {
                Logger.Info(text + " process is running. Exiting BlueStacks");
                App.ExitApplication();
            }
            if (ProcessUtils.CheckAlreadyRunningAndTakeLock("Global\\BlueStacks_BlueStacksUI_Lockbgp64", out App.mBluestacksUILock))
            {
                try
                {
                    Logger.Info("Relaunching client for vm : " + Opt.Instance.vmname);
                    Dictionary<string, string> dictionary = new Dictionary<string, string>
                    {
                        { "vmname", Opt.Instance.vmname },
                        { "hidden", Opt.Instance.h.ToString(CultureInfo.InvariantCulture) }
                    };
                    if (Opt.Instance.launchedFromSysTray)
                    {
                        dictionary.Add("all", "True");
                    }
                    if (!string.IsNullOrEmpty(Opt.Instance.Json))
                    {
                        dictionary.Add("json", Opt.Instance.Json);
                        string text2 = HTTPUtils.SendRequestToClient("openPackage", dictionary, Opt.Instance.vmname, 0, null, false, 1, 0, "bgp64");
                        Logger.Debug("OpenPackage result: " + text2);
                    }
                    else
                    {
                        string text3 = HTTPUtils.SendRequestToClient("showWindow", dictionary, Opt.Instance.vmname, 0, null, false, 1, 0, "bgp64");
                        Logger.Debug("ShowWindow result: " + text3);
                    }
                }
                catch (Exception ex2)
                {
                    Logger.Error(ex2.ToString());
                }
                Logger.Info("BlueStacksUI already running. Exiting this instance");
                App.ExitApplication();
                return;
            }
            try
            {
                Logger.Debug("Checking for existing process not exited");
                List<Process> list = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).ToList<Process>();
                if (ProcessUtils.IsLockInUse("Global\\BlueStacks_BlueStacksUI_Closing_Lockbgp64"))
                {
                    foreach (Process process in list)
                    {
                        if (process.Id != Process.GetCurrentProcess().Id)
                        {
                            process.Kill();
                        }
                    }
                }
            }
            catch (Exception ex3)
            {
                Logger.Warning("Ignoring error closing previous instances" + ex3.ToString());
            }
        }

        // Token: 0x060013CC RID: 5068
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            if (App.CheckForIgnoredExceptions(e.Exception.ToString()))
            {
                Logger.Error("Unhandled Thread Exception:");
                Logger.Error(e.Exception.ToString());
                if (!FeatureManager.Instance.IsCustomUIForNCSoft)
                {
                    global::System.Windows.Forms.MessageBox.Show("BlueStacks App Player.\nError: " + e.Exception.ToString());
                }
                App.ExitApplication();
            }
        }

        // Token: 0x060013CD RID: 5069
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (App.CheckForIgnoredExceptions(((Exception)e.ExceptionObject).ToString()))
            {
                App.CheckForIgnoredExceptions(((Exception)e.ExceptionObject).ToString());
                Logger.Error("Unhandled Application Exception.");
                Logger.Error("Err: " + e.ExceptionObject.ToString());
                if (!FeatureManager.Instance.IsCustomUIForNCSoft)
                {
                    global::System.Windows.Forms.MessageBox.Show("BlueStacks App Player.\nError: " + ((Exception)e.ExceptionObject).ToString());
                }
                App.ExitApplication();
            }
        }

        // Token: 0x060013CE RID: 5070
        private static bool CheckForIgnoredExceptions(string s)
        {
            if (s.Contains("GetFocusedElementFromWinEvent"))
            {
                Logger.Warning("Ignoring Unhandled Application Exception: " + s);
                return false;
            }
            return true;
        }

        // Token: 0x060013CF RID: 5071
        internal static void ExitApplication()
        {
            foreach (MainWindow mainWindow in BlueStacksUIUtils.DictWindows.Values.ToList<MainWindow>())
            {
                if (mainWindow != null && !mainWindow.mClosed)
                {
                    mainWindow.ForceCloseWindow(false);
                }
            }
            App.UnwindEvents();
            App.ReleaseLock();
            Process.GetCurrentProcess().Kill();
        }

        // Token: 0x060013D0 RID: 5072
        internal static void UnwindEvents()
        {
            try
            {
                SystemEvents.DisplaySettingsChanged -= App.HandleDisplaySettingsChanged;
            }
            catch (Exception ex)
            {
                string text = "Couldn't unwind events properly; ";
                Exception ex2 = ex;
                Logger.Error(text + ((ex2 != null) ? ex2.ToString() : null));
            }
        }

        // Token: 0x060013D1 RID: 5073
        internal static void ReleaseLock()
        {
            try
            {
                BluestacksProcessHelper.TakeLock("Global\\BlueStacks_BlueStacksUI_Closing_Lockbgp64");
                if (App.BlueStacksUILock != null)
                {
                    App.BlueStacksUILock.Close();
                    App.BlueStacksUILock = null;
                }
            }
            catch (Exception ex)
            {
                Logger.Warning("Ignoring Exception while releasing lock. Err : " + ex.ToString());
            }
        }

        // Token: 0x060013D2 RID: 5074
        private void Application_Activated(object sender, EventArgs e)
        {
            App.IsApplicationActive = true;
            foreach (MainWindow mainWindow in BlueStacksUIUtils.DictWindows.Values.ToList<MainWindow>())
            {
                mainWindow.SendTempGamepadState(true);
            }
        }

        // Token: 0x060013D3 RID: 5075
        private void Application_Deactivated(object sender, EventArgs e)
        {
            App.IsApplicationActive = false;
            foreach (MainWindow mainWindow in BlueStacksUIUtils.DictWindows.Values.ToList<MainWindow>())
            {
                if (mainWindow.mStreamingModeEnabled)
                {
                    mainWindow.SendTempGamepadState(true);
                }
                else
                {
                    mainWindow.SendTempGamepadState(false);
                }
            }
        }

        // МЕТОД InitializeComponent УДАЛЕН

        // РЕАЛИЗАЦИЯ IComponentConnector.Connect УДАЛЕНА

        // Token: 0x060013D6 RID: 5078
        public App()
        {
            // Здесь можно оставить конструктор, если он нужен
        }
    }
}