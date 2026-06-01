using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001B7 RID: 439
	public partial class UpdatePrompt : UserControl
	{
		// Token: 0x0600116D RID: 4461 RVA: 0x0006E084 File Offset: 0x0006C284
		internal UpdatePrompt(BlueStacksUpdateData bstUpdateData)
		{
			this.InitializeComponent();
			this.mBstUpdateData = bstUpdateData;
			if (string.IsNullOrEmpty(bstUpdateData.EngineVersion))
			{
				this.mLabelVersion.Content = "";
				this.mLabelVersion.Visibility = Visibility.Collapsed;
			}
			else
			{
				this.mLabelVersion.Content = "v" + bstUpdateData.EngineVersion;
			}
			BlueStacksUIBinding.Bind(this.titleLabel, "STRING_BLUESTACKS_UPDATE_AVAILABLE");
			BlueStacksUIBinding.Bind(this.bodyLabel, "STRING_UPDATE_AVAILABLE");
			BlueStacksUIBinding.Bind(this.mDownloadNewButton, "STRING_DOWNLOAD_UPDATE");
			this.mCloseBtn.Visibility = Visibility.Visible;
			this.mDetailedChangeLogs.NavigateUri = new Uri(bstUpdateData.DetailedChangeLogsUrl);
			this.mDetailedChangeLogs.Inlines.Clear();
			this.mDetailedChangeLogs.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_LEARN_WHATS_NEW", "Learn What's New"));
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0000C802 File Offset: 0x0000AA02
		private void CloseBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked UpdateNow Menu Close button");
			RegistryManager.Instance.LastUpdateSkippedVersion = this.mBstUpdateData.EngineVersion;
			ClientStats.SendBluestacksUpdaterUIStatsAsync(ClientStatsEvent.UpgradePopupCross, "");
			BlueStacksUIUtils.CloseContainerWindow(this);
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x0000C838 File Offset: 0x0000AA38
		private void DownloadNowButton_Click(object sender, RoutedEventArgs e)
		{
			Logger.Info("Clicked Download_Now button");
			ClientStats.SendBluestacksUpdaterUIStatsAsync(ClientStatsEvent.UpgradePopupDwnld, "");
			BlueStacksUpdater.DownloadNow(this.mBstUpdateData, false);
			BlueStacksUIUtils.CloseContainerWindow(this);
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x0000C47B File Offset: 0x0000A67B
		private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
		{
			BlueStacksUIUtils.OpenUrl(e.Uri.OriginalString);
			e.Handled = true;
		}

		// Token: 0x04000B73 RID: 2931
		private BlueStacksUpdateData mBstUpdateData;
	}
}
