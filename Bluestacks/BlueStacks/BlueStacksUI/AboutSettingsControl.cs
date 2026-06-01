using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Navigation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001AE RID: 430
	public partial class AboutSettingsControl : UserControl
	{
        private MainWindow ParentWindow;
		// Token: 0x06001109 RID: 4361 RVA: 0x0006AA5C File Offset: 0x00068C5C
		public AboutSettingsControl(MainWindow window, SettingsWindow _)
		{
			this.ParentWindow = window;
			this.InitializeComponent();
			base.Visibility = Visibility.Hidden;
			base.Loaded += this.AboutSettingsControl_Loaded;
			AppPlayerModel appPlayerModel = InstalledOem.GetAppPlayerModel("bgp64", Utils.GetValueInBootParams("abivalue", "Android", string.Empty, "bgp64"));
			this.mVersionLabel.Content = "v" + RegistryManager.Instance.Version;
			BlueStacksUIBinding.Bind(this.mSupportLabel, "STRING_SUPPORT");
			this.mSupportLabel.ContentStringFormat = "{0} - ";
			BlueStacksUIBinding.Bind(this.mWebsiteLabel, "STRING_WEBSITE");
			this.mWebsiteLabel.ContentStringFormat = "{0} - ";
			BlueStacksUIBinding.Bind(this.mSupportMailLabel, "STRING_SUPPORT_EMAIL");
			this.mSupportMailLabel.ContentStringFormat = "{0} - ";
			if (Oem.Instance.IsProductBeta)
			{
				Label label = this.mVersionLabel;
				object content = label.Content;
				label.Content = ((content != null) ? content.ToString() : null) + LocaleStrings.GetLocalizedString("STRING_BETA", "");
			}
			if (appPlayerModel != null && appPlayerModel.AppPlayerOsArch != null)
			{
				Label label2 = this.mVersionLabel;
				object content2 = label2.Content;
				label2.Content = ((content2 != null) ? content2.ToString() : null) + ", " + appPlayerModel.AppPlayerOsArch;
			}
			else if (Oem.Instance.IsAndroid64Bit)
			{
				Label label3 = this.mVersionLabel;
				object content3 = label3.Content;
				label3.Content = ((content3 != null) ? content3.ToString() : null) + ", " + LocaleStrings.GetLocalizedString("STRING_64BIT_ANDROID", "");
			}
			else
			{
				Label label4 = this.mVersionLabel;
				object content4 = label4.Content;
				label4.Content = ((content4 != null) ? content4.ToString() : null) + ", " + LocaleStrings.GetLocalizedString("STRING_32BIT_ANDROID", "");
			}
			string text = WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				WebHelper.GetServerHost(),
				"help_articles"
			})) + "&article=";
			this.mTermsOfUseLink.NavigateUri = new Uri(text + "terms_of_use");
			this.mDetailedChangeLogs.Inlines.Clear();
			this.mDetailedChangeLogs.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_LEARN_WHATS_NEW", "Learn What's New"));
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0006ACA8 File Offset: 0x00068EA8
		private void AboutSettingsControl_Loaded(object sender, RoutedEventArgs e)
		{
			if (FeatureManager.Instance.IsCustomUIForDMMSandbox)
			{
				this.ContactInfoGrid.Visibility = Visibility.Hidden;
			}
			if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
			{
				this.mPoweredByBSGrid.Visibility = Visibility.Visible;
				this.mBSIconAndNameGrid.Visibility = Visibility.Hidden;
			}
			if (Oem.Instance.IsProductBeta)
			{
				string text = "beta-support@bluestacks.com";
				this.mSupportEMailHyperlink.Inlines.Clear();
				this.mSupportEMailHyperlink.Inlines.Add(text);
				this.mSupportEMailHyperlink.NavigateUri = new Uri("mailto:" + text);
			}
			this.HandleUpdateStateGridVisibility(BlueStacksUpdater.SUpdateState);
			BlueStacksUpdater.StateChanged -= this.BlueStacksUpdater_StateChanged;
			BlueStacksUpdater.StateChanged += this.BlueStacksUpdater_StateChanged;
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0000C40E File Offset: 0x0000A60E
		private void BlueStacksUpdater_StateChanged()
		{
			this.HandleUpdateStateGridVisibility(BlueStacksUpdater.SUpdateState);
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0006AD70 File Offset: 0x00068F70
		private void HandleUpdateStateGridVisibility(BlueStacksUpdater.UpdateState state)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				switch (state)
				{
				case BlueStacksUpdater.UpdateState.NO_UPDATE:
					this.mUpdateInfoGrid.Visibility = Visibility.Collapsed;
					this.mCheckUpdateBtn.HorizontalAlignment = HorizontalAlignment.Left;
					this.mCheckUpdateBtn.Visibility = Visibility.Visible;
					BlueStacksUIBinding.Bind(this.mCheckUpdateBtn, "STRING_CHECK_UPDATES");
					this.mStatusLabel.Visibility = Visibility.Collapsed;
					this.mCheckingGrid.Visibility = Visibility.Collapsed;
					return;
				case BlueStacksUpdater.UpdateState.UPDATE_AVAILABLE:
					this.mUpdateInfoGrid.Visibility = Visibility.Visible;
					BlueStacksUIBinding.Bind(this.bodyLabel, "STRING_UPDATE_AVAILABLE");
					this.mDetailedChangeLogs.NavigateUri = new Uri(BlueStacksUpdater.sBstUpdateData.DetailedChangeLogsUrl);
					this.mLabelVersion.Content = "v" + BlueStacksUpdater.sBstUpdateData.EngineVersion;
					this.mCheckUpdateBtn.HorizontalAlignment = HorizontalAlignment.Right;
					this.mCheckUpdateBtn.Visibility = Visibility.Visible;
					BlueStacksUIBinding.Bind(this.mCheckUpdateBtn, "STRING_DOWNLOAD_UPDATE");
					this.mStatusLabel.Visibility = Visibility.Collapsed;
					this.mCheckingGrid.Visibility = Visibility.Collapsed;
					return;
				case BlueStacksUpdater.UpdateState.DOWNLOADING:
					this.mUpdateInfoGrid.Visibility = Visibility.Visible;
					BlueStacksUIBinding.Bind(this.bodyLabel, "STRING_DOWNLOADING_UPDATE");
					this.mDetailedChangeLogs.NavigateUri = new Uri(BlueStacksUpdater.sBstUpdateData.DetailedChangeLogsUrl);
					this.mLabelVersion.Content = "v" + BlueStacksUpdater.sBstUpdateData.EngineVersion;
					this.mCheckUpdateBtn.Visibility = Visibility.Collapsed;
					this.mStatusLabel.Visibility = Visibility.Collapsed;
					this.mCheckingGrid.Visibility = Visibility.Collapsed;
					return;
				case BlueStacksUpdater.UpdateState.DOWNLOADED:
					this.mUpdateInfoGrid.Visibility = Visibility.Visible;
					BlueStacksUIBinding.Bind(this.bodyLabel, "STRING_UPDATES_READY_TO_INSTALL");
					this.mDetailedChangeLogs.NavigateUri = new Uri(BlueStacksUpdater.sBstUpdateData.DetailedChangeLogsUrl);
					this.mLabelVersion.Content = "v" + BlueStacksUpdater.sBstUpdateData.EngineVersion;
					this.mCheckUpdateBtn.HorizontalAlignment = HorizontalAlignment.Right;
					this.mCheckUpdateBtn.Visibility = Visibility.Visible;
					BlueStacksUIBinding.Bind(this.mCheckUpdateBtn, "STRING_INSTALL_UPDATE");
					this.mStatusLabel.Visibility = Visibility.Collapsed;
					this.mCheckingGrid.Visibility = Visibility.Collapsed;
					return;
				default:
					return;
				}
			}), new object[0]);
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0000C41B File Offset: 0x0000A61B
		private void ShowCheckingForUpdateGrid()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mUpdateInfoGrid.Visibility = Visibility.Collapsed;
				this.mCheckUpdateBtn.Visibility = Visibility.Collapsed;
				this.mStatusLabel.Visibility = Visibility.Collapsed;
				this.mCheckingGrid.Visibility = Visibility.Visible;
			}), new object[0]);
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0000C43B File Offset: 0x0000A63B
		private void ShowLatestVersionGrid()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mUpdateInfoGrid.Visibility = Visibility.Collapsed;
				this.mCheckUpdateBtn.Visibility = Visibility.Collapsed;
				this.mStatusLabel.Visibility = Visibility.Visible;
				BlueStacksUIBinding.Bind(this.mStatusLabel, "STRING_LATEST_VERSION", "");
				this.mCheckingGrid.Visibility = Visibility.Collapsed;
			}), new object[0]);
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x0000C45B File Offset: 0x0000A65B
		private void ShowInternetConnectionErrorGrid()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mUpdateInfoGrid.Visibility = Visibility.Collapsed;
				this.mCheckUpdateBtn.HorizontalAlignment = HorizontalAlignment.Right;
				this.mCheckUpdateBtn.Visibility = Visibility.Visible;
				BlueStacksUIBinding.Bind(this.mCheckUpdateBtn, "STRING_RETRY_CONNECTION_ISSUE_TEXT1");
				this.mStatusLabel.Visibility = Visibility.Visible;
				BlueStacksUIBinding.Bind(this.mStatusLabel, "STRING_POST_OTS_FAILED_WARNING_MESSAGE", "");
				this.mCheckingGrid.Visibility = Visibility.Collapsed;
			}), new object[0]);
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0006ADB0 File Offset: 0x00068FB0
		private void mCheckUpdateBtn_Click(object sender, RoutedEventArgs e)
		{
			if (string.Equals(this.mCheckUpdateBtn.Content.ToString(), LocaleStrings.GetLocalizedString("STRING_DOWNLOAD_UPDATE", ""), StringComparison.InvariantCulture))
			{
				BlueStacksUpdater.DownloadNow(BlueStacksUpdater.sBstUpdateData, false);
				ClientStats.SendBluestacksUpdaterUIStatsAsync(ClientStatsEvent.SettingDownloadUpdate, "");
				return;
			}
			if (string.Equals(this.mCheckUpdateBtn.Content.ToString(), LocaleStrings.GetLocalizedString("STRING_INSTALL_UPDATE", ""), StringComparison.InvariantCulture))
			{
				this.ParentWindow.ShowInstallPopup();
				ClientStats.SendBluestacksUpdaterUIStatsAsync(ClientStatsEvent.SettingInstallUpdate, "");
				return;
			}
			if (string.Equals(this.mCheckUpdateBtn.Content.ToString(), LocaleStrings.GetLocalizedString("STRING_CHECK_UPDATES", ""), StringComparison.InvariantCulture) || string.Equals(this.mCheckUpdateBtn.Content.ToString(), LocaleStrings.GetLocalizedString("STRING_RETRY_CONNECTION_ISSUE_TEXT1", ""), StringComparison.InvariantCulture))
			{
				this.ShowCheckingForUpdateGrid();
				BlueStacksUpdater.sCheckUpdateBackgroundWorker.RunWorkerCompleted -= this.HandleCheckForUpdateResult;
				BlueStacksUpdater.sCheckUpdateBackgroundWorker.RunWorkerCompleted += this.HandleCheckForUpdateResult;
				BlueStacksUpdater.SetupBlueStacksUpdater(this.ParentWindow, false);
				ClientStats.SendBluestacksUpdaterUIStatsAsync(ClientStatsEvent.SettingCheckUpdate, "");
			}
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0006AEDC File Offset: 0x000690DC
		private void HandleCheckForUpdateResult(object sender, RunWorkerCompletedEventArgs e)
		{
			if (BlueStacksUpdater.sBstUpdateData.IsUpdateAvailble)
			{
				this.HandleUpdateStateGridVisibility(BlueStacksUpdater.SUpdateState);
				ClientStats.SendBluestacksUpdaterUIStatsAsync(ClientStatsEvent.SettingUpdateAvailable, "");
				return;
			}
			if (BlueStacksUpdater.sBstUpdateData.IsTryAgain)
			{
				this.ShowInternetConnectionErrorGrid();
				return;
			}
			this.ShowLatestVersionGrid();
			ClientStats.SendBluestacksUpdaterUIStatsAsync(ClientStatsEvent.SettingUpdateNotAvailable, "");
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0000C47B File Offset: 0x0000A67B
		private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
		{
			BlueStacksUIUtils.OpenUrl(e.Uri.OriginalString);
			e.Handled = true;
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x0000C494 File Offset: 0x0000A694
		private void mTermsOfUseLink_Loaded(object sender, RoutedEventArgs e)
		{
			this.mTermsOfUseLink.Inlines.Clear();
			this.mTermsOfUseLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_TERMS_OF_USE_LINK", ""));
		}
	}
}


