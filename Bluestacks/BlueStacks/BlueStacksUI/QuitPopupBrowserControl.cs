using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200010B RID: 267
	public partial class QuitPopupBrowserControl : UserControl, IDimOverlayControl
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x000047D2 File Offset: 0x000029D2
		bool IDimOverlayControl.IsCloseOnOverLayClick
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x00009172 File Offset: 0x00007372
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x0000917A File Offset: 0x0000737A
		public bool ShowControlInSeparateWindow { get; set; } = true;

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00009183 File Offset: 0x00007383
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x0000918B File Offset: 0x0000738B
		public bool ShowTransparentWindow { get; set; }

		// Token: 0x06000B20 RID: 2848 RVA: 0x00005AFB File Offset: 0x00003CFB
		bool IDimOverlayControl.Close()
		{
			return true;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00004821 File Offset: 0x00002A21
		bool IDimOverlayControl.Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00009194 File Offset: 0x00007394
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x0000919C File Offset: 0x0000739C
		private MainWindow ParentWindow { get; set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x000091A5 File Offset: 0x000073A5
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x000091AD File Offset: 0x000073AD
		private BrowserControl mBrowser { get; set; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x000091B6 File Offset: 0x000073B6
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x000091BE File Offset: 0x000073BE
		internal string PackageName { get; set; } = "";

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x000091C7 File Offset: 0x000073C7
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x000091CF File Offset: 0x000073CF
		internal string QuitPopupUrl { get; set; } = string.Empty;

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x000091D8 File Offset: 0x000073D8
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x000091E0 File Offset: 0x000073E0
		internal bool IsForceReload { get; set; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x000091E9 File Offset: 0x000073E9
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x000091F1 File Offset: 0x000073F1
		internal bool ShowOnQuit { get; set; }

		// Token: 0x06000B2E RID: 2862 RVA: 0x000091FA File Offset: 0x000073FA
		public QuitPopupBrowserControl(MainWindow mainWindow)
		{
			this.ParentWindow = mainWindow;
			this.InitializeComponent();
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0000922C File Offset: 0x0000742C
		internal void SetQuitPopParams(string url, string package, bool isForceReload, bool showOnQuit)
		{
			this.QuitPopupUrl = url;
			this.IsForceReload = isForceReload;
			this.PackageName = package;
			this.ShowOnQuit = showOnQuit;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0003ED50 File Offset: 0x0003CF50
		internal void Init(string appPackage)
		{
			base.Width = 740.0;
			base.Height = 490.0;
			this.PackageName = appPackage;
			this.mCloseButton.Content = (string.IsNullOrEmpty(appPackage) ? LocaleStrings.GetLocalizedString("STRING_CLOSE_BLUESTACKS", "") : LocaleStrings.GetLocalizedString("STRING_CLOSE_GAME", ""));
			ClientStats.SendMiscellaneousStatsAsync("quitpopupdisplayed", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, this.QuitPopupUrl, this.PackageName, null, null, null, null);
			if (this.mBrowser == null)
			{
				this.LoadBrowser();
			}
			this.ParentWindow.mQuitPopupBrowserLoadGrid.Children.Remove(this.mBrowser);
			this.mBrowserGrid.Children.Add(this.mBrowser);
			this.mBrowser.Visibility = Visibility.Visible;
			this.ParentWindow.ShowDimOverlay(this);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0000924B File Offset: 0x0000744B
		internal void LoadBrowser()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.DisposeBrowser();
				this.mBrowser = new BrowserControl();
				this.mBrowser.InitBaseControl(this.QuitPopupUrl, 0f);
				this.mBrowser.ParentWindow = this.ParentWindow;
				this.ParentWindow.mQuitPopupBrowserLoadGrid.Children.Add(this.mBrowser);
				this.ParentWindow.mQuitPopupBrowserLoadGrid.Visibility = Visibility.Hidden;
				this.mBrowser.CreateNewBrowser();
			}), new object[0]);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0003EE3C File Offset: 0x0003D03C
		internal void RefreshBrowserUrl(string url)
		{
			try
			{
				this.QuitPopupUrl = url;
				this.mBrowser.UpdateUrlAndRefresh(url);
			}
			catch (Exception ex)
			{
				Logger.Warning("Exception in refreshing quitpopup borwser url: " + ex.ToString());
			}
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0003EE88 File Offset: 0x0003D088
		private void DisposeBrowser()
		{
			if (this.mBrowser != null)
			{
				this.mBrowser.DisposeBrowser();
				this.mBrowserGrid.Children.Remove(this.mBrowser);
				this.ParentWindow.mQuitPopupBrowserLoadGrid.Children.Remove(this.mBrowser);
				this.mBrowser = null;
			}
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0000926B File Offset: 0x0000746B
		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0003EEE0 File Offset: 0x0003D0E0
		internal void Close()
		{
			try
			{
				base.Dispatcher.Invoke(new Action(delegate
				{
					this.DisposeBrowser();
					this.ParentWindow.mTopBar.mAppTabButtons.mLastPackageForQuitPopupDisplayed = "";
					base.Visibility = Visibility.Hidden;
					ClientStats.SendMiscellaneousStatsAsync("quitpopupclosed", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, this.QuitPopupUrl, this.PackageName, null, null, null, null);
					this.ParentWindow.HideDimOverlay();
					if (string.IsNullOrEmpty(this.PackageName))
					{
						this.ParentWindow.ForceCloseWindow(false);
						return;
					}
					this.ParentWindow.mTopBar.mAppTabButtons.CloseTab(this.PackageName, true, false, false, false, "");
				}), new object[0]);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception when trying to close quit popup. " + ex.ToString());
			}
		}
	}
}


