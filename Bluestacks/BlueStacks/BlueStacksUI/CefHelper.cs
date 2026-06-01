using System;
using System.IO;
using System.Windows;
using BlueStacks.Common;
using Xilium.CefGlue;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000261 RID: 609
	internal class CefHelper : CefApp
	{
		// Token: 0x06001614 RID: 5652 RVA: 0x0000EE24 File Offset: 0x0000D024
		public CefHelper()
		{
			if (RegistryManager.Instance.CefDevEnv == 0)
			{
				this.mDevToolEnable = false;
			}
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x0000EE3F File Offset: 0x0000D03F
		protected override CefRenderProcessHandler GetRenderProcessHandler()
		{
			return new RenderProcessHandler();
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x00084CFC File Offset: 0x00082EFC
		protected override void OnBeforeCommandLineProcessing(string processType, CefCommandLine commandLine)
		{
			if (string.IsNullOrEmpty(processType))
			{
				commandLine.AppendSwitch("disable-gpu");
				commandLine.AppendSwitch("disable-gpu-compositing");
				commandLine.AppendSwitch("disable-smooth-scrolling");
				commandLine.AppendSwitch("--enable-system-flash");
				commandLine.AppendSwitch("ppapi-flash-path", Path.Combine(RegistryManager.Instance.CefDataPath, "pepflashplayer.dll"));
				commandLine.AppendSwitch("plugin-policy", "allow");
				commandLine.AppendSwitch("enable-media-stream", "1");
				if (this.mDevToolEnable)
				{
					commandLine.AppendSwitch("enable-begin-frame-scheduling");
				}
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x0000EE46 File Offset: 0x0000D046
		// (set) Token: 0x06001618 RID: 5656 RVA: 0x0000EE4D File Offset: 0x0000D04D
		internal static bool CefInited { get; set; }

		// Token: 0x06001619 RID: 5657 RVA: 0x00084D90 File Offset: 0x00082F90
		internal static bool InitCef(string[] args, string mBSTProcessIdentifier)
		{
			try
			{
				Logger.Info("Install Boot: CefRuntime.Load");
				CefRuntime.Load(RegistryManager.Instance.CefDataPath);
			}
			catch (DllNotFoundException ex)
			{
				Logger.Info("Install Boot: DllNotFoundException");
				MessageBox.Show(ex.Message, "Error!", MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
			catch (CefRuntimeException ex2)
			{
				Logger.Info("Install Boot: CefRuntimeException");
				MessageBox.Show(ex2.Message, "Error!", MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
			catch (Exception ex3)
			{
				Logger.Info("Install Boot: ex");
				MessageBox.Show(ex3.ToString(), "Error!", MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
			CefMainArgs cefMainArgs = new CefMainArgs(args);
			CefHelper cefHelper = new CefHelper();
			CefRuntime.EnableHighDpiSupport();
			if (CefRuntime.ExecuteProcess(cefMainArgs, cefHelper, IntPtr.Zero) != -1)
			{
				return false;
			}
			string text = "Mozilla/5.0(Windows NT 6.2; Win64; x64) AppleWebKit/537.36(KHTML, like Gecko) Chrome/63.0.3239.132 Safari/537.36" + mBSTProcessIdentifier;
			if (!SystemUtils.IsOs64Bit())
			{
				text = "Mozilla/5.0(Windows NT 6.2; WOW64) AppleWebKit/537.36(KHTML, like Gecko) Chrome/63.0.3239.132 Safari/537.36" + mBSTProcessIdentifier;
			}
			CefSettings cefSettings = new CefSettings
			{
				SingleProcess = false,
				WindowlessRenderingEnabled = true,
				MultiThreadedMessageLoop = true,
				LogSeverity = CefLogSeverity.Verbose,
				BackgroundColor = new CefColor(byte.MaxValue, 39, 41, 65),
				CachePath = Path.Combine(RegistryManager.Instance.CefDataPath, "Cache"),
				PersistSessionCookies = true,
				UserAgent = text,
				Locale = RegistryManager.Instance.UserSelectedLocale
			};
			if (RegistryManager.Instance.CefDebugPort != 0)
			{
				cefSettings.RemoteDebuggingPort = RegistryManager.Instance.CefDebugPort;
			}
			try
			{
				CefRuntime.Initialize(cefMainArgs, cefSettings, cefHelper, IntPtr.Zero);
				Logger.Info("Install Boot: cef Initialized");
			}
			catch (CefRuntimeException ex4)
			{
				MessageBox.Show(ex4.ToString(), "Error!", MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
			CefHelper.CefInited = true;
			Logger.Info("Install Boot: cef Initialize completed");
			return true;
		}

		// Token: 0x04000D89 RID: 3465
		private bool mDevToolEnable;
	}
}
