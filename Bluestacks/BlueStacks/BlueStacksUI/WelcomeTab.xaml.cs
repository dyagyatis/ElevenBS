using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000284 RID: 644
	public partial class WelcomeTab : UserControl
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001768 RID: 5992 RVA: 0x0000FCBF File Offset: 0x0000DEBF
		// (set) Token: 0x06001769 RID: 5993 RVA: 0x0000FCC7 File Offset: 0x0000DEC7
		private BrowserControl mBrowser { get; set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x0600176A RID: 5994 RVA: 0x0000FCD0 File Offset: 0x0000DED0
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

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x0000FCF1 File Offset: 0x0000DEF1
		internal bool IsPromotionVisible
		{
			get
			{
				return this.mPromotionGrid.Visibility == Visibility.Visible;
			}
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x0000FD01 File Offset: 0x0000DF01
		public WelcomeTab()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x0008BF60 File Offset: 0x0008A160
		internal void Init()
		{
			HomeApp homeApp = null;
			if (FeatureManager.Instance.IsHtmlHome)
			{
				this.mBrowser = this.AddBrowser(this.ParentWindow.Utils.GetHtmlHomeUrl(), true);
			}
			else
			{
				homeApp = new HomeApp(this.ParentWindow);
				if (!this.mContentGrid.Children.Contains(homeApp))
				{
					this.mContentGrid.Children.Add(homeApp);
				}
			}
			this.mHomeAppManager = new HomeAppManager(homeApp, this.ParentWindow);
			if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
			{
				this.mHomeAppManager.ChangeHomeAppVisibility(Visibility.Hidden);
				this.mBackground.ImageName = Path.Combine(RegistryManager.Instance.ClientInstallDir, "Promo\\boot_promo_0.png");
				this.mBackground.Visibility = Visibility.Visible;
			}
			if (FeatureManager.Instance.IsPromotionDisabled || Opt.Instance.hiddenBootMode)
			{
				this.RemovePromotionGrid();
				this.mHomeAppManager.ChangeHomeAppLoadingGridVisibility(Visibility.Visible);
			}
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0008C04C File Offset: 0x0008A24C
		private void BrowserFallbackUrlEvent()
		{
			if (!string.IsNullOrEmpty(RegistryManager.Instance.OfflineHtmlHomeUrl))
			{
				this.mBrowser.UpdateUrlAndRefresh(RegistryManager.Instance.OfflineHtmlHomeUrl);
				ClientStats.SendMiscellaneousStatsAsync("html_home", "OfflineHtmlHome_loaded", this.ParentWindow.mVmName, "", "", "");
			}
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x0008C0A8 File Offset: 0x0008A2A8
		private BrowserControl AddBrowser(string url, bool isFallbackUrlRequired = false)
		{
			BrowserControl browserControl = new BrowserControl();
			if (isFallbackUrlRequired)
			{
				browserControl.BrowserFallbackUrlEvent += this.BrowserFallbackUrlEvent;
			}
			browserControl.InitBaseControl(url, 0f);
			browserControl.Visibility = Visibility.Visible;
			browserControl.ParentWindow = this.ParentWindow;
			this.mContentGrid.Children.Add(browserControl);
			return browserControl;
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x0000FD0F File Offset: 0x0000DF0F
		internal void ReInitHtmlHome()
		{
			this.mBrowser.UpdateUrlAndRefresh(this.ParentWindow.Utils.GetHtmlHomeUrl());
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x0000FD2C File Offset: 0x0000DF2C
		internal void DisposeHtmHomeBrowser()
		{
			if (this.mBrowser != null)
			{
				this.mBrowser.DisposeBrowser();
				this.mContentGrid.Children.Remove(this.mBrowser);
				this.mBrowser = null;
			}
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0000FD5E File Offset: 0x0000DF5E
		internal void RemovePromotionGrid()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mPromotionGrid.Visibility = Visibility.Hidden;
				this.mPromotionControl.Stop();
				HomeAppManager homeAppManager = this.mHomeAppManager;
				if (homeAppManager == null)
				{
					return;
				}
				homeAppManager.EnableSearchTextBox(true);
			}), new object[0]);
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x0008C104 File Offset: 0x0008A304
		internal void OpenFrontendAppTabControl(string packageName, PlayStoreAction action)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (action == PlayStoreAction.OpenApp && this.ParentWindow.mAppHandler.IsAppInstalled(packageName) && !"com.android.vending".Equals(packageName, StringComparison.InvariantCultureIgnoreCase))
				{
					AppIconModel appIcon = this.mHomeAppManager.GetAppIcon(packageName);
					if (appIcon != null)
					{
						if (appIcon.AppIncompatType != AppIncompatType.None)
						{
							GrmHandler.HandleCompatibility(appIcon.PackageName, this.ParentWindow.mVmName);
							return;
						}
						this.ParentWindow.mTopBar.mAppTabButtons.AddAppTab(appIcon.AppName, appIcon.PackageName, appIcon.ActivityName, appIcon.ImageName, true, true, false);
						return;
					}
				}
				else if (!string.IsNullOrEmpty(packageName))
				{
					AppIconModel appIcon2 = this.mHomeAppManager.GetAppIcon("com.android.vending");
					if (appIcon2 != null)
					{
						if (action == PlayStoreAction.OpenApp)
						{
							this.ParentWindow.mTopBar.mAppTabButtons.AddAppTab(appIcon2.AppName, appIcon2.PackageName, appIcon2.ActivityName, appIcon2.ImageName, false, true, false);
							this.ParentWindow.mAppHandler.SwitchWhenPackageNameRecieved = "com.android.vending";
							this.ParentWindow.mAppHandler.LaunchPlayRequestAsync(packageName);
							return;
						}
						if (action == PlayStoreAction.SearchApp)
						{
							this.ParentWindow.mTopBar.mAppTabButtons.AddAppTab(appIcon2.AppName, appIcon2.PackageName, appIcon2.ActivityName, appIcon2.ImageName, false, true, false);
							this.ParentWindow.mAppHandler.SwitchWhenPackageNameRecieved = "com.android.vending";
							this.ParentWindow.mAppHandler.SendSearchPlayRequestAsync(packageName);
						}
					}
				}
			}), new object[0]);
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x0000FD7E File Offset: 0x0000DF7E
		internal void ReloadHomeTabIME()
		{
			BrowserControl mBrowser = this.mBrowser;
			if (mBrowser != null)
			{
				Browser cefBrowser = mBrowser.CefBrowser;
				if (cefBrowser != null)
				{
					cefBrowser.Focus();
				}
			}
			BrowserControl mBrowser2 = this.mBrowser;
			if (mBrowser2 == null)
			{
				return;
			}
			Browser cefBrowser2 = mBrowser2.CefBrowser;
			if (cefBrowser2 == null)
			{
				return;
			}
			cefBrowser2.ReloadIME();
		}

		// Token: 0x04000EC0 RID: 3776
		internal HomeAppManager mHomeAppManager;

		// Token: 0x04000EC2 RID: 3778
		private MainWindow mMainWindow;
	}
}

