using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200015D RID: 349
	public partial class GuidanceVideoWindow : CustomWindow, IDisposable
	{
		// Token: 0x06000E7B RID: 3707 RVA: 0x0000ADA6 File Offset: 0x00008FA6
		public GuidanceVideoWindow(MainWindow parentWindow)
		{
			this.ParentWindow = parentWindow;
			this.InitializeComponent();
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x0005BF0C File Offset: 0x0005A10C
		private void GuidanceVideoWindow_IsVisibleChanged(object _1, DependencyPropertyChangedEventArgs eventArgs)
		{
			if (base.IsVisible)
			{
				ClientStats.SendKeyMappingUIStatsAsync("video_clicked", KMManager.sPackageName, KMManager.sVideoMode.ToString());
				this.mBrowser = new BrowserControl();
				BrowserControl browserControl = this.mBrowser;
				string sPackageName = KMManager.sPackageName;
				string text = KMManager.sVideoMode.ToString().ToLower(CultureInfo.InvariantCulture);
				MainWindow parentWindow = this.ParentWindow;
				string text2;
				if (parentWindow == null)
				{
					text2 = null;
				}
				else
				{
					IMConfig selectedConfig = parentWindow.SelectedConfig;
					if (selectedConfig == null)
					{
						text2 = null;
					}
					else
					{
						IMControlScheme selectedControlScheme = selectedConfig.SelectedControlScheme;
						text2 = ((selectedControlScheme != null) ? selectedControlScheme.Name : null);
					}
				}
				browserControl.InitBaseControl(BlueStacksUIUtils.GetVideoTutorialUrl(sPackageName, text, text2), 0f);
				this.mBrowser.ParentWindow = this.ParentWindow;
				this.mBrowser.Visibility = Visibility.Visible;
				this.mBrowserGrid.Children.Add(this.mBrowser);
			}
			try
			{
				if ((bool)eventArgs.NewValue)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary["allInstances"] = "False";
					dictionary["explicit"] = "False";
					Dictionary<string, string> dictionary2 = dictionary;
					HTTPUtils.SendRequestToEngineAsync("mute", dictionary2, this.ParentWindow.mVmName, 0, null, false, 1, 0);
					this.ParentWindow.mCommonHandler.OnVolumeMuted(true);
				}
				else if (!RegistryManager.Instance.AreAllInstancesMuted && !this.ParentWindow.EngineInstanceRegistry.IsMuted)
				{
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
					dictionary3["allInstances"] = "False";
					Dictionary<string, string> dictionary4 = dictionary3;
					HTTPUtils.SendRequestToEngineAsync("unmute", dictionary4, this.ParentWindow.mVmName, 0, null, false, 1, 0);
					this.ParentWindow.mCommonHandler.OnVolumeMuted(false);
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Failed to send mute to frontend. Ex: " + ex.Message);
			}
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x0000ADBB File Offset: 0x00008FBB
		internal void CloseWindow()
		{
			if (this.mBrowser != null)
			{
				this.mBrowser.DisposeBrowser();
				this.mBrowserGrid.Children.Remove(this.mBrowser);
				this.mBrowser = null;
			}
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00006DAD File Offset: 0x00004FAD
		private void CloseButton_PreviewMouseUp(object sender, MouseButtonEventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0000ADED File Offset: 0x00008FED
		private void mWindow_Closing(object sender, CancelEventArgs e)
		{
			this.CloseWindow();
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x0000ADF5 File Offset: 0x00008FF5
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				BrowserControl browserControl = this.mBrowser;
				if (browserControl != null)
				{
					browserControl.Dispose();
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0005C0D0 File Offset: 0x0005A2D0
		~GuidanceVideoWindow()
		{
			this.Dispose(false);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x0000AE19 File Offset: 0x00009019
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000944 RID: 2372
		private BrowserControl mBrowser;

		// Token: 0x04000945 RID: 2373
		internal MainWindow ParentWindow;

		// Token: 0x04000946 RID: 2374
		private bool disposedValue;
	}
}
