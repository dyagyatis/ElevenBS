using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000071 RID: 113
	public partial class GameOnboardingControl : UserControl, IDimOverlayControl
	{
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x000047D2 File Offset: 0x000029D2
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

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00005AD9 File Offset: 0x00003CD9
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00005AE1 File Offset: 0x00003CE1
		public bool ShowControlInSeparateWindow { get; set; } = true;

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00005AEA File Offset: 0x00003CEA
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x00005AF2 File Offset: 0x00003CF2
		public bool ShowTransparentWindow { get; set; } = true;

		// Token: 0x06000577 RID: 1399 RVA: 0x00005AFB File Offset: 0x00003CFB
		bool IDimOverlayControl.Close()
		{
			return true;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00004821 File Offset: 0x00002A21
		bool IDimOverlayControl.Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00005AFE File Offset: 0x00003CFE
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00005B06 File Offset: 0x00003D06
		private BrowserControl mBrowser { get; set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00005B0F File Offset: 0x00003D0F
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00005B17 File Offset: 0x00003D17
		public string PackageName { get; set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00005B20 File Offset: 0x00003D20
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00005B28 File Offset: 0x00003D28
		public MainWindow ParentWindow { get; set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00005B31 File Offset: 0x00003D31
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00005B39 File Offset: 0x00003D39
		public Grid controlGrid { get; set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00005B42 File Offset: 0x00003D42
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00005B4A File Offset: 0x00003D4A
		public string InitiatedSource { get; set; }

		// Token: 0x06000583 RID: 1411 RVA: 0x00005B53 File Offset: 0x00003D53
		public GameOnboardingControl(MainWindow mainWindow, string packageName, string source)
		{
			this.PackageName = packageName;
			this.ParentWindow = mainWindow;
			this.InitiatedSource = source;
			this.InitializeComponent();
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x000209B8 File Offset: 0x0001EBB8
		private void Control_Loaded(object sender, RoutedEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("onboarding-tutorial", "client_impression", this.ParentWindow.mVmName, this.PackageName, "", "");
			this.mBrowser = new BrowserControl();
			this.mBrowser.BrowserLoadCompleteEvent += this.BrowserLoadCompleteEvent;
			this.mBrowser.InitBaseControl(BlueStacksUIUtils.GetOnboardingUrl(this.PackageName, this.InitiatedSource), 0f);
			this.mBrowser.Visibility = Visibility.Visible;
			this.mBrowser.ParentWindow = this.ParentWindow;
			this.mBrowserGrid.Children.Add(this.mBrowser);
			this.controlGrid = this.AddBrowser();
			this.controlGrid.Visibility = Visibility.Visible;
			this.mBrowserGrid.Children.Add(this.controlGrid);
			this.dispatcherTimer = new DispatcherTimer();
			this.dispatcherTimer.Tick += this.DispatcherTimer_Tick;
			this.dispatcherTimer.Interval = new TimeSpan(0, 0, PostBootCloudInfoManager.Instance.mPostBootCloudInfo.OnBoardingInfo.OnBoardingSkipTimer);
			this.dispatcherTimer.Start();
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00020AE8 File Offset: 0x0001ECE8
		internal Grid AddBrowser()
		{
			Grid grid = new Grid();
			CustomPictureBox customPictureBox = new CustomPictureBox
			{
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				Height = 30.0,
				Width = 30.0,
				ImageName = "loader",
				IsImageToBeRotated = true
			};
			grid.Children.Add(customPictureBox);
			grid.Visibility = Visibility.Hidden;
			return grid;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00020B54 File Offset: 0x0001ED54
		private void BrowserLoadCompleteEvent()
		{
			AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][this.PackageName].IsAppOnboardingCompleted = true;
			this.mBrowserGrid.Children.Remove(this.controlGrid);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00005B84 File Offset: 0x00003D84
		private void DispatcherTimer_Tick(object _1, EventArgs _2)
		{
			this.mSkipOnboardingButton.Visibility = Visibility.Visible;
			this.dispatcherTimer.Stop();
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00020BA4 File Offset: 0x0001EDA4
		private void SkipOnboardingButton_Click(object sender, RoutedEventArgs e)
		{
			AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][this.PackageName].IsAppOnboardingCompleted = true;
			ClientStats.SendMiscellaneousStatsAsync("onboarding-tutorial", "onboarding_skipped", this.ParentWindow.mVmName, this.PackageName, "", "");
			this.Close();
			GuidanceWindow sGuidanceWindow = KMManager.sGuidanceWindow;
			if (sGuidanceWindow != null)
			{
				sGuidanceWindow.DimOverLayVisibility(Visibility.Collapsed);
			}
			if (!AppConfigurationManager.Instance.CheckIfTrueInAnyVm(this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName, (AppSettings appSettings) => appSettings.IsGeneralAppOnBoardingCompleted))
			{
				this.ParentWindow.StaticComponents.mSelectedTabButton.ShowDefaultBlurbOnboarding();
			}
			this.ParentWindow.HideDimOverlay();
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00005B9D File Offset: 0x00003D9D
		private void Control_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.System && e.SystemKey == Key.F4)
			{
				e.Handled = true;
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00020C84 File Offset: 0x0001EE84
		internal bool Close()
		{
			try
			{
				if (this.mBrowser != null)
				{
					this.mBrowser.DisposeBrowser();
					this.mBrowserGrid.Children.Remove(this.mBrowser);
					this.mBrowser = null;
				}
				BlueStacksUIUtils.CloseContainerWindow(this);
				base.Visibility = Visibility.Hidden;
				ClientStats.SendMiscellaneousStatsAsync("onboarding-tutorial", "client_closed", this.ParentWindow.mVmName, this.PackageName, "", "");
				return true;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while trying to close gameonboardingcontrol from dimoverlay " + ex.ToString());
			}
			return false;
		}

		// Token: 0x040002DA RID: 730
		private DispatcherTimer dispatcherTimer;
	}
}

