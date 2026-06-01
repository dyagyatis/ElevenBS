using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using BlueStacks.BlueStacksUI.Controls;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000283 RID: 643
	public partial class PreferenceDropDownControl : UserControl
	{
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x0000FB56 File Offset: 0x0000DD56
		// (set) Token: 0x06001739 RID: 5945 RVA: 0x0000FB5E File Offset: 0x0000DD5E
		public MainWindow ParentWindow { get; set; }

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600173A RID: 5946 RVA: 0x0008A4C4 File Offset: 0x000886C4
		// (remove) Token: 0x0600173B RID: 5947 RVA: 0x0008A4FC File Offset: 0x000886FC
		private event EventHandler LogoutConfirmationResetAccountAcceptedHandler;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x0600173C RID: 5948 RVA: 0x0008A534 File Offset: 0x00088734
		// (remove) Token: 0x0600173D RID: 5949 RVA: 0x0008A56C File Offset: 0x0008876C
		private event EventHandler RestoreDefaultConfirmationClicked;

		// Token: 0x0600173E RID: 5950 RVA: 0x0008A5A4 File Offset: 0x000887A4
		public PreferenceDropDownControl()
		{
			this.InitializeComponent();
			this.LogoutConfirmationResetAccountAcceptedHandler += this.PreferenceDropDownControl_CloseWindowConfirmationResetAccountAcceptedHandler;
			this.RestoreDefaultConfirmationClicked += this.PreferenceDropDownControl_RestoreDefaultConfirmationClicked;
			if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
			{
				this.mSpeedUpBstGrid.Visibility = Visibility.Collapsed;
				this.mUpgradeToFullBlueStacks.Visibility = Visibility.Visible;
			}
			if (!FeatureManager.Instance.IsShowSpeedUpTips)
			{
				this.mSpeedUpBstGrid.Visibility = Visibility.Collapsed;
			}
			if (!FeatureManager.Instance.IsShowHelpCenter)
			{
				this.mHelpCenterGrid.Visibility = Visibility.Collapsed;
			}
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x0008A638 File Offset: 0x00088838
		private void PreferenceDropDownControl_RestoreDefaultConfirmationClicked(object sender, EventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "RestoreDefaultWallpaper", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, "Premium", null);
			this.mChooseWallpaperPopup.IsOpen = false;
			this.ParentWindow.Utils.RestoreWallpaperImageForAllVms();
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x0008A6A4 File Offset: 0x000888A4
		internal void Init(MainWindow parentWindow)
		{
			this.ParentWindow = parentWindow;
			if (Oem.Instance.IsRemoveAccountOnExit)
			{
				this.mLogoutButtonGrid.Visibility = Visibility.Visible;
			}
			if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
			{
				this.mUpgradeToFullTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_UPGRADE_TO_STANDARD_BST", "").Replace(GameConfig.Instance.AppName, "BlueStacks");
			}
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x0008A70C File Offset: 0x0008890C
		internal void LateInit()
		{
			if (FeatureManager.Instance.ShowClientOnTopPreference)
			{
				if (this.ParentWindow.EngineInstanceRegistry.IsClientOnTop)
				{
					this.mPinToTopToggleButton.ImageName = this.mPinToTopToggleButton.ImageName.Replace("_off", "_on");
				}
				else
				{
					this.mPinToTopToggleButton.ImageName = this.mPinToTopToggleButton.ImageName.Replace("_on", "_off");
				}
			}
			else
			{
				this.mPinToTopGrid.Visibility = Visibility.Collapsed;
			}
			if (FeatureManager.Instance.IsThemeEnabled && RegistryManager.Instance.InstallationType != InstallationTypes.GamingEdition)
			{
				this.mChangeSkinGrid.Visibility = Visibility.Visible;
			}
			if (this.ParentWindow != null && this.ParentWindow.EngineInstanceRegistry.IsGoogleSigninDone && !FeatureManager.Instance.IsWallpaperChangeDisabled && RegistryManager.Instance.InstallationType != InstallationTypes.GamingEdition && !FeatureManager.Instance.IsHtmlHome)
			{
				this.mChangeWallpaperGrid.Visibility = Visibility.Visible;
			}
			this.mAutoAlignGrid.MouseLeftButtonUp += this.AutoAlign_MouseLeftButtonUp;
			this.mAutoAlignGrid.Opacity = 1.0;
			if (!FeatureManager.Instance.IsOperationsSyncEnabled)
			{
				this.mSyncGrid.Visibility = Visibility.Collapsed;
			}
			else if (BlueStacksUIUtils.sSyncInvolvedInstances.Contains(this.ParentWindow.mVmName) && !this.ParentWindow.mIsSyncMaster)
			{
				this.mSyncGrid.PreviewMouseLeftButtonUp -= this.SyncGrid_MouseLeftButtonUp;
				this.mSyncGrid.MouseEnter -= this.Grid_MouseEnter;
				this.mSyncGrid.Opacity = 0.5;
			}
			else
			{
				this.mSyncGrid.PreviewMouseLeftButtonUp -= this.SyncGrid_MouseLeftButtonUp;
				this.mSyncGrid.PreviewMouseLeftButtonUp += this.SyncGrid_MouseLeftButtonUp;
				this.mSyncGrid.MouseEnter -= this.Grid_MouseEnter;
				this.mSyncGrid.MouseEnter += this.Grid_MouseEnter;
				this.mSyncGrid.Opacity = 1.0;
			}
			this.SectionsTagVisibilityToggling();
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x0000FB67 File Offset: 0x0000DD67
		internal void SectionsTagVisibilityToggling()
		{
			this.mCustomiseSectionTag.Visibility = (PreferenceDropDownControl.CheckSectionTagVisibility(this.mCustomiseSection) ? Visibility.Visible : Visibility.Collapsed);
			this.mHelpandsupportSectionTag.Visibility = (PreferenceDropDownControl.CheckSectionTagVisibility(this.mHelpandsupportSection) ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0008A928 File Offset: 0x00088B28
		private static bool CheckSectionTagVisibility(Grid sectionGrid)
		{
			return false;
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x00007CFA File Offset: 0x00005EFA
		private void Grid_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x00006AAD File Offset: 0x00004CAD
		private void Grid_MouseLeave(object sender, MouseEventArgs e)
		{
			(sender as Grid).Background = Brushes.Transparent;
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x0008A98C File Offset: 0x00088B8C
		private void EngineSettingGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked settings button");
			this.ParentWindow.mTopBar.mSettingsMenuPopup.IsOpen = false;
			string text = string.Empty;
			if (this.ParentWindow.StaticComponents.mSelectedTabButton.mTabType == TabType.AppTab && !PackageActivityNames.SystemApps.Contains(this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName))
			{
				text = "STRING_GAME_SETTINGS";
			}
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "Settings", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			this.ParentWindow.mCommonHandler.LaunchSettingsWindow(text);
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x0008AA4C File Offset: 0x00088C4C
		private void ReportProblemGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked report problem button");
			using (Process process = new Process())
			{
				process.StartInfo.Arguments = "-vmname:" + this.ParentWindow.mVmName;
				process.StartInfo.FileName = global::System.IO.Path.Combine(RegistryStrings.InstallDir, "HD-LogCollector.exe");
				process.Start();
			}
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "ReportProblem", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x0008AB04 File Offset: 0x00088D04
		private void LogoutButtonGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked logout button");
			if (this.ParentWindow.mGuestBootCompleted)
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_LOGOUT_BLUESTACKS3", "");
				BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_REMOVE_GOOGLE_ACCOUNT", "");
				customMessageWindow.AddButton(ButtonColors.Red, "STRING_LOGOUT_BUTTON", this.LogoutConfirmationResetAccountAcceptedHandler, null, false, null);
				customMessageWindow.AddButton(ButtonColors.White, "STRING_CANCEL", null, null, false, null);
				this.ParentWindow.ShowDimOverlay(null);
				customMessageWindow.Owner = this.ParentWindow.mDimOverlay;
				customMessageWindow.ShowDialog();
				this.ParentWindow.HideDimOverlay();
				ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "Logout", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			}
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x0000FBA1 File Offset: 0x0000DDA1
		private void PreferenceDropDownControl_CloseWindowConfirmationResetAccountAcceptedHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mAppHandler.SendRequestToRemoveAccountAndCloseWindowASync(false);
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x0008ABEC File Offset: 0x00088DEC
		private void SpeedUpBstGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked SpeedUp BlueStacks button");
			SpeedUpBlueStacks speedUpBlueStacks = new SpeedUpBlueStacks();
			if (this.ParentWindow.mTopBar.mSnailMode == PerformanceState.VtxDisabled)
			{
				speedUpBlueStacks.mEnableVt.Visibility = Visibility.Visible;
			}
			speedUpBlueStacks.mUpgradeComputer.Visibility = Visibility.Visible;
			speedUpBlueStacks.mPowerPlan.Visibility = Visibility.Visible;
			speedUpBlueStacks.mConfigureAntivirus.Visibility = Visibility.Visible;
			new ContainerWindow(this.ParentWindow, speedUpBlueStacks, 640.0, 440.0, false, true, false, -1.0, null);
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "SpeedUpBlueStacks", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0008ACB8 File Offset: 0x00088EB8
		private void mHelpCenterGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			string helpCenterUrl = BlueStacksUIUtils.GetHelpCenterUrl();
			this.ParentWindow.mTopBar.mSettingsMenuPopup.IsOpen = false;
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "HelpCentre", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
			{
				BlueStacksUIUtils.OpenUrl(helpCenterUrl);
				return;
			}
			this.ParentWindow.mTopBar.mAppTabButtons.AddWebTab(helpCenterUrl, "STRING_FEEDBACK", "help_center", true, "FEEDBACK_TEXT", false);
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x0008AD5C File Offset: 0x00088F5C
		private void mChangeSkinGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			ChangeThemeWindow changeThemeWindow = new ChangeThemeWindow(this.ParentWindow);
			int num = 504;
			int num2 = 652;
			new ContainerWindow(this.ParentWindow, changeThemeWindow, (double)num2, (double)num, false, true, false, -1.0, null);
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "ChangeSkin", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x0000FBB4 File Offset: 0x0000DDB4
		private void NotificationPopup_Opened(object sender, EventArgs e)
		{
			this.dummyGridForSize2.Visibility = Visibility.Visible;
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x0000FBC2 File Offset: 0x0000DDC2
		private void NotificationPopup_Closed(object sender, EventArgs e)
		{
			this.mChangeWallpaperGrid.Background = Brushes.Transparent;
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x0008ADE0 File Offset: 0x00088FE0
		private void ChooseNewGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBar.mSettingsMenuPopup.IsOpen = false;
			if (RegistryManager.Instance.IsPremium)
			{
				ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "ChangeWallPaperButton", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, "Premium", null);
				this.ParentWindow.Utils.ChooseWallpaper();
				return;
			}
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "ChangeWallPaperButton", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, "NonPremium", null);
			string text = "/bluestacks_account?extra=section:plans";
			string text2 = WebHelper.GetUrlWithParams(WebHelper.GetServerHost() + text);
			text2 += "&email=";
			text2 += RegistryManager.Instance.RegisteredEmail;
			text2 += "&token=";
			text2 += RegistryManager.Instance.Token;
			this.ParentWindow.mTopBar.mAppTabButtons.AddWebTab(text2, "STRING_ACCOUNT", "account_tab", true, "account_tab", false);
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0008AF1C File Offset: 0x0008911C
		private void SetDefaultGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (File.Exists(HomeAppManager.BackgroundImagePath))
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_LBL_RESTORE_DEFAULT", "");
				BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_RESTORE_DEFAULT_WALLPAPER", "");
				customMessageWindow.AddButton(ButtonColors.Red, "STRING_RESTORE_BUTTON", this.RestoreDefaultConfirmationClicked, null, false, null);
				customMessageWindow.AddButton(ButtonColors.White, "STRING_CANCEL", null, null, false, null);
				this.ParentWindow.ShowDimOverlay(null);
				customMessageWindow.Owner = this.ParentWindow.mDimOverlay;
				customMessageWindow.ShowDialog();
				this.ParentWindow.HideDimOverlay();
			}
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x0008AFBC File Offset: 0x000891BC
		private void mChangeWallpaperGrid_MouseEnter(object sender, MouseEventArgs e)
		{
			if (File.Exists(HomeAppManager.BackgroundImagePath))
			{
				this.mChangeWallpaperGrid.MouseLeftButtonUp -= this.ChooseNewGrid_MouseLeftButtonUp;
				this.mWallpaperPopup.PlacementTarget = this.mChooseNewGrid;
				this.mChooseWallpaperPopup.IsOpen = false;
				this.mChooseWallpaperPopup.IsOpen = true;
			}
			else
			{
				if (!RegistryManager.Instance.IsPremium)
				{
					this.mWallpaperPopup.PlacementTarget = this.mChangeWallpaperGrid;
					this.mWallpaperPopup.IsOpen = false;
					this.mWallpaperPopup.IsOpen = true;
				}
				this.mChangeWallpaperGrid.MouseLeftButtonUp -= this.ChooseNewGrid_MouseLeftButtonUp;
				this.mChangeWallpaperGrid.MouseLeftButtonUp += this.ChooseNewGrid_MouseLeftButtonUp;
			}
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0008B090 File Offset: 0x00089290
		private void mChangeWallpaperGrid_MouseLeave(object sender, MouseEventArgs e)
		{
			(sender as Grid).Background = Brushes.Transparent;
			if (!this.mChangeWallpaperGrid.IsMouseOver && !this.mChooseWallpaperPopupGrid.IsMouseOver && !this.mWallpaperPopupGrid.IsMouseOver)
			{
				this.mChooseWallpaperPopup.IsOpen = false;
				this.mWallpaperPopup.IsOpen = false;
			}
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x0000FBD4 File Offset: 0x0000DDD4
		private void ChooseNewGrid_MouseEnter(object sender, MouseEventArgs e)
		{
			if (!RegistryManager.Instance.IsPremium)
			{
				this.mWallpaperPopup.IsOpen = true;
			}
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x0000FC03 File Offset: 0x0000DE03
		private void ChooseNewGrid_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.mChooseNewGrid.IsMouseOver && !this.mWallpaperPopupGrid.IsMouseOver)
			{
				this.mWallpaperPopup.IsOpen = false;
			}
			(sender as Grid).Background = Brushes.Transparent;
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x0000FC3B File Offset: 0x0000DE3B
		private void SetDefaultGrid_MouseLeave(object sender, MouseEventArgs e)
		{
			if (File.Exists(HomeAppManager.BackgroundImagePath))
			{
				(sender as Grid).Background = Brushes.Transparent;
			}
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x0000FC59 File Offset: 0x0000DE59
		private void SetDefaultGrid_MouseEnter(object sender, MouseEventArgs e)
		{
			if (File.Exists(HomeAppManager.BackgroundImagePath))
			{
				BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
			}
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x0000FC7C File Offset: 0x0000DE7C
		private void mWallpaperPopup_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.mChooseNewGrid.IsMouseOver)
			{
				this.mWallpaperPopup.IsOpen = false;
			}
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x0008B0EC File Offset: 0x000892EC
		private void mChooseWallpaperPopup_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.mChangeWallpaperGrid.IsMouseOver && !this.mChooseWallpaperPopupGrid.IsMouseOver && !this.mWallpaperPopupGrid.IsMouseOver)
			{
				this.mChooseWallpaperPopup.IsOpen = false;
				this.mWallpaperPopup.IsOpen = false;
			}
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x0008B138 File Offset: 0x00089338
		private void mUpgradeToFullBlueStacks_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			string text = LocaleStrings.GetLocalizedString("STRING_UPGRADE_TO_STANDARD_BST", "");
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				LocaleStrings.GetLocalizedString("STRING_CONTINUING_WILL_UPGRADE_TO_STD_BST", ""),
				LocaleStrings.GetLocalizedString("STRING_LAUNCH_BLUESTACKS_FROM_DESK_SHORTCUT", "")
			});
			text = text.Replace(GameConfig.Instance.AppName, "BlueStacks");
			text2 = text2.Replace(GameConfig.Instance.AppName, "BlueStacks");
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			customMessageWindow.AddButton(ButtonColors.Blue, "STRING_YES", new EventHandler(this.UpgradeToFullBstHandler), null, false, null);
			customMessageWindow.AddButton(ButtonColors.White, "STRING_NO", null, null, false, null);
			BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, text, "");
			BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, text2, "");
			this.ParentWindow.ShowDimOverlay(null);
			customMessageWindow.Owner = this.ParentWindow.mDimOverlay;
			customMessageWindow.ShowDialog();
			this.ParentWindow.HideDimOverlay();
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "UpgradeBlueStacks", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x0008B27C File Offset: 0x0008947C
		private void UpgradeToFullBstHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mWelcomeTab.mBackground.Visibility = Visibility.Visible;
			this.ParentWindow.ShowDimOverlayForUpgrade();
			using (BackgroundWorker backgroundWorker = new BackgroundWorker())
			{
				backgroundWorker.DoWork += this.MBWUpdateToFullVersion_DoWork;
				backgroundWorker.RunWorkerCompleted += this.MBWUpdateToFullVersion_RunWorkerCompleted;
				backgroundWorker.RunWorkerAsync();
			}
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x0000FC97 File Offset: 0x0000DE97
		private void MBWUpdateToFullVersion_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			this.ParentWindow.MainWindow_CloseWindowConfirmationAcceptedHandler(null, null);
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x0000FCA6 File Offset: 0x0000DEA6
		private void MBWUpdateToFullVersion_DoWork(object sender, DoWorkEventArgs e)
		{
			Utils.UpgradeToFullVersionAndCreateBstShortcut(true);
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0008B2F8 File Offset: 0x000894F8
		private void SyncGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBar.mSettingsMenuPopup.IsOpen = false;
			this.ParentWindow.ShowSynchronizerWindow();
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "OperationSync", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x0008B364 File Offset: 0x00089564
		private void mUpgradeBluestacksStatus_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.mUpgradeBluestacksStatusTextBlock.Text.ToString(CultureInfo.InvariantCulture).Equals(LocaleStrings.GetLocalizedString("STRING_DOWNLOAD_UPDATE", ""), StringComparison.OrdinalIgnoreCase))
			{
				ClientStats.SendBluestacksUpdaterUIStatsAsync(ClientStatsEvent.SettingsGearDwnld, "");
				UpdatePrompt updatePrompt = new UpdatePrompt(BlueStacksUpdater.sBstUpdateData)
				{
					Height = 215.0,
					Width = 400.0
				};
				new ContainerWindow(this.ParentWindow, updatePrompt, (double)((int)updatePrompt.Width), (double)((int)updatePrompt.Height), false, true, false, -1.0, null);
				return;
			}
			if (this.mUpgradeBluestacksStatusTextBlock.Text.ToString(CultureInfo.InvariantCulture).Equals(LocaleStrings.GetLocalizedString("STRING_DOWNLOADING_UPDATE", ""), StringComparison.OrdinalIgnoreCase))
			{
				this.ParentWindow.mTopBar.mSettingsMenuPopup.IsOpen = false;
				BlueStacksUpdater.ShowDownloadProgress();
				return;
			}
			if (this.mUpgradeBluestacksStatusTextBlock.Text.ToString(CultureInfo.InvariantCulture).Equals(LocaleStrings.GetLocalizedString("STRING_INSTALL_UPDATE", ""), StringComparison.OrdinalIgnoreCase))
			{
				this.ParentWindow.ShowInstallPopup();
			}
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x0008B480 File Offset: 0x00089680
		internal void ToggleStreamingMode(bool enable)
		{
			if (enable)
			{
				this.mStreaminModeToggleButton.ImageName = this.mStreaminModeToggleButton.ImageName.Replace("_off", "_on");
				return;
			}
			this.mStreaminModeToggleButton.ImageName = this.mStreaminModeToggleButton.ImageName.Replace("_on", "_off");
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x0008B4DC File Offset: 0x000896DC
		private void AutoAlign_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBar.mSettingsMenuPopup.IsOpen = false;
			CommonHandlers.ArrangeWindow();
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "AutoAlign", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x0008B544 File Offset: 0x00089744
		private void PinToTop_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			CustomPictureBox customPictureBox = sender as CustomPictureBox;
			if (customPictureBox.ImageName.Contains("_off"))
			{
				customPictureBox.ImageName = "toggle_on";
				this.ParentWindow.EngineInstanceRegistry.IsClientOnTop = true;
				this.ParentWindow.Topmost = true;
				ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "PinToTopOn", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
				return;
			}
			customPictureBox.ImageName = "toggle_off";
			this.ParentWindow.EngineInstanceRegistry.IsClientOnTop = false;
			this.ParentWindow.Topmost = false;
			ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "PinToTopOff", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x0008B638 File Offset: 0x00089838
		private void Streaming_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			CustomPictureBox customPictureBox = sender as CustomPictureBox;
			if (customPictureBox.ImageName.Contains("_off"))
			{
				customPictureBox.ImageName = "toggle_on";
				this.ParentWindow.mFrontendHandler.ToggleStreamingMode(true);
				ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "StreamingModeStart", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			}
			else
			{
				customPictureBox.ImageName = "toggle_off";
				this.ParentWindow.mFrontendHandler.ToggleStreamingMode(false);
				ClientStats.SendMiscellaneousStatsAsync("hamburgerMenu", RegistryManager.Instance.UserGuid, "StreamingModeStop", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			}
			this.ParentWindow.mTopBar.mSettingsMenuPopup.IsOpen = false;
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x0000FCAE File Offset: 0x0000DEAE
		private void TextBlock_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			if (sender != null)
			{
				(sender as TextBlock).SetTextblockTooltip();
			}
		}
	}
}



