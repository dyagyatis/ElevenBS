using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using BlueStacks.Common;
using Xilium.CefGlue.WPF;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000AB RID: 171
	public class Browser : WpfCefBrowser
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0000687E File Offset: 0x00004A7E
		public MainWindow ParentWindow
		{
			get
			{
				if (this.mMainWindow == null)
				{
					this.mMainWindow = Window.GetWindow(this) as MainWindow;
				}
				return this.mMainWindow;
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00026CE8 File Offset: 0x00024EE8
		public Browser(float zoomLevel = 0f)
		{
			if (!CefHelper.CefInited)
			{
				string text = "Bluestacks/" + RegistryManager.Instance.ClientVersion;
				string[] array = new string[0];
				Logger.Info("Init cef");
				CefHelper.InitCef(array, text);
			}
			base.Loaded += this.Browser_Loaded;
			base.LoadingStateChange += this.Browser_LoadingStateChange;
			this.mCustomZoomLevel = zoomLevel;
			if (RegistryManager.Instance.CefDevEnv == 1)
			{
				base.mAllowDevTool = true;
				base.mDevToolHeader = base.StartUrl;
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0000689F File Offset: 0x00004A9F
		public Browser(string url)
		{
			this.url = url;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00026D7C File Offset: 0x00024F7C
		private void Browser_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				this.isLoaded = true;
				Matrix transformToDevice = PresentationSource.FromVisual((Visual)sender).CompositionTarget.TransformToDevice;
				ScaleTransform scaleTransform = new ScaleTransform(1.0 / transformToDevice.M11, 1.0 / transformToDevice.M22);
				if (scaleTransform.CanFreeze)
				{
					scaleTransform.Freeze();
				}
				base.LayoutTransform = scaleTransform;
				this.zoomLevel = Math.Log(transformToDevice.M11) / Math.Log(1.2);
				if (this.mCustomZoomLevel != 0f)
				{
					double num = Math.Log10((double)this.mCustomZoomLevel) / Math.Log10(1.2);
					this.zoomLevel += num;
				}
			}
			catch (Exception ex)
			{
				Logger.Warning("Failed to get zoom factor of browser with url {0} and error :{1}", new object[]
				{
					this.url,
					ex.ToString()
				});
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00026E74 File Offset: 0x00025074
		private void Browser_LoadingStateChange(object sender, LoadingStateChangeEventArgs e)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				try
				{
					string text = base.getURL();
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = text.Substring(text.LastIndexOf("=", StringComparison.InvariantCulture) + 1);
						if (text.Contains("play.google.com"))
						{
							this.ParentWindow.mAppHandler.LaunchPlayRequestAsync(text2);
						}
					}
				}
				catch (Exception)
				{
				}
			}), new object[0]);
			if (!e.IsLoading)
			{
				try
				{
					base.SetZoomLevel(this.zoomLevel);
				}
				catch (Exception ex)
				{
					Logger.Error("Error while setting zoom in browser with url {0} and error :{1}", new object[]
					{
						this.url,
						ex.ToString()
					});
				}
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00026EEC File Offset: 0x000250EC
		public void CallJs(string methodName, object[] args)
		{
			if (this.isLoaded)
			{
				new Thread((ThreadStart)delegate
				{
					try
					{
						if (args.Length == 1)
						{
							string text = args[0].ToString();
							text = text.Replace("%27", "&#39;").Replace("'", "&#39;");
							string text2 = string.Format(CultureInfo.InvariantCulture, "javascript:{0}('{1}')", new object[] { methodName, text });
							Logger.Info("calling " + methodName);
							this.ExecuteJavaScript(text2, this.getURL(), 0);
						}
						else if (args.Length == 0)
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "javascript:{0}()", new object[] { methodName });
							Logger.Info("calling " + methodName);
							this.ExecuteJavaScript(text3, this.getURL(), 0);
						}
						else
						{
							Logger.Error("Error: function supported for one length array object to be changed later");
						}
					}
					catch (Exception ex)
					{
						Logger.Error(ex.ToString());
					}
				})
				{
					IsBackground = true
				}.Start();
			}
		}

		// Token: 0x040003A3 RID: 931
		private bool isLoaded;

		// Token: 0x040003A4 RID: 932
		private string url;

		// Token: 0x040003A5 RID: 933
		private double zoomLevel;

		// Token: 0x040003A6 RID: 934
		private float mCustomZoomLevel;

		// Token: 0x040003A7 RID: 935
		private MainWindow mMainWindow;
	}
}

