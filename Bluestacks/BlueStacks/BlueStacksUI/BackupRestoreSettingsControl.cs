using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001B0 RID: 432
	public partial class BackupRestoreSettingsControl : UserControl
	{
		// Token: 0x0600111B RID: 4379 RVA: 0x0006B4E4 File Offset: 0x000696E4
		public BackupRestoreSettingsControl(MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			if (this.ParentWindow != null && !this.ParentWindow.IsDefaultVM)
			{
				this.mBackupRestoreGrid.Visibility = Visibility.Collapsed;
				this.mLineSeperator.Visibility = Visibility.Collapsed;
			}
			base.Visibility = Visibility.Hidden;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0006B538 File Offset: 0x00069738
		private void RestoreBtn_Click(object sender, RoutedEventArgs e)
		{
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			customMessageWindow.ImageName = "backup_restore_popup_window";
			BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_RESTORE_BACKUP", "");
			BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_MAKE_SURE_LATEST_WARNING", "");
			customMessageWindow.AddButton(ButtonColors.Blue, "STRING_RESTORE_BUTTON", delegate(object sender1, EventArgs e1)
			{
				this.LaunchDataManager("restore");
			}, null, false, null);
			customMessageWindow.AddButton(ButtonColors.White, "STRING_CANCEL", null, null, false, null);
			customMessageWindow.Owner = this.ParentWindow;
			customMessageWindow.ShowDialog();
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0006B5BC File Offset: 0x000697BC
		private void BackupBtn_Click(object sender, RoutedEventArgs e)
		{
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			customMessageWindow.ImageName = "backup_restore_popup_window";
			BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_BACKUP_WARNING", "");
			BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_BLUESTACKS_BACKUP_PROMPT", "");
			customMessageWindow.AddButton(ButtonColors.Blue, "STRING_BACKUP", delegate(object sender1, EventArgs e1)
			{
				this.LaunchDataManager("backup");
			}, null, false, null);
			customMessageWindow.AddButton(ButtonColors.White, "STRING_CANCEL", null, null, false, null);
			customMessageWindow.Owner = this.ParentWindow;
			customMessageWindow.ShowDialog();
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0006B640 File Offset: 0x00069840
		private void DiskCleanupBtn_Click(object sender, RoutedEventArgs e)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (ProcessUtils.IsAlreadyRunning("Global\\BlueStacks_DiskCompactor_Lockbgp64"))
				{
					CustomMessageWindow customMessageWindow = new CustomMessageWindow();
					customMessageWindow.ImageName = "disk_cleanup_popup_window";
					customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DISK_CLEANUP_MULTIPLE_RUN_HEADING", "");
					customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DISK_CLEANUP_MULTIPLE_RUN_MESSAGE", "");
					customMessageWindow.AddButton(ButtonColors.Blue, "STRING_OK", null, null, false, null);
					customMessageWindow.CloseButtonHandle(null, null);
					customMessageWindow.Owner = this.ParentWindow;
					customMessageWindow.ShowDialog();
					return;
				}
				CustomMessageWindow customMessageWindow2 = new CustomMessageWindow();
				customMessageWindow2.ImageName = "disk_cleanup_popup_window";
				customMessageWindow2.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DISK_CLEANUP", "");
				customMessageWindow2.BodyTextBlockTitle.Text = LocaleStrings.GetLocalizedString("STRING_DISK_CLEANUP_MESSAGE", "");
				customMessageWindow2.BodyTextBlockTitle.Visibility = Visibility.Visible;
				customMessageWindow2.BodyTextBlockTitle.FontWeight = FontWeights.Regular;
				customMessageWindow2.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_CONTINUE_CONFIRMATION", "");
				customMessageWindow2.AddButton(ButtonColors.White, "STRING_CLOSE", null, null, false, null);
				ButtonColors buttonColors = ButtonColors.Blue;
				string text = "STRING_CONTINUE";
				customMessageWindow2.AddButton(buttonColors, text, delegate(object sender1, EventArgs e1)
				{
					this.LaunchDiskCompaction(sender, null);
				}, null, false, null);
				customMessageWindow2.CloseButtonHandle(null, null);
				customMessageWindow2.Owner = this.ParentWindow;
				customMessageWindow2.ShowDialog();
			}), new object[0]);
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0006B684 File Offset: 0x00069884
		private void LaunchDataManager(string argument)
		{
			foreach (MainWindow mainWindow in BlueStacksUIUtils.DictWindows.Values.ToList<MainWindow>())
			{
				MainWindow.sIsClosingForBackupRestore = true;
				if (argument == "backup")
				{
					mainWindow.CloseAllWindowAndPerform(new EventHandler(this.Closing_WindowHandlerForBackup));
				}
				else if (argument == "restore")
				{
					mainWindow.CloseAllWindowAndPerform(new EventHandler(this.Closing_WindowHandlerForRestore));
				}
			}
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0006B720 File Offset: 0x00069920
		private void LaunchDiskCompaction(object sender, MouseButtonEventArgs e)
		{
			try
			{
				this.ParentWindow.mFrontendHandler.IsRestartFrontendWhenClosed = false;
				BlueStacksUIUtils.HideUnhideBlueStacks(true);
				using (Process process = new Process())
				{
					process.StartInfo.FileName = global::System.IO.Path.Combine(RegistryStrings.InstallDir, "DiskCompactionTool.exe");
					process.StartInfo.Arguments = string.Format(CultureInfo.InvariantCulture, "-vmname:{0} -relaunch", new object[] { this.ParentWindow.mVmName });
					process.Start();
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in starting disk compaction" + ex.ToString());
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0006B7DC File Offset: 0x000699DC
		internal void Closing_WindowHandlerForBackup(object sender, EventArgs e)
		{
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "relaunch", "true" },
					{ "sendResponseImmediately", "true" }
				};
				HTTPUtils.SendRequestToAgent("backup", dictionary, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64", true);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in closing window handler for backup" + ex.ToString());
			}
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0006B85C File Offset: 0x00069A5C
		internal void Closing_WindowHandlerForRestore(object sender, EventArgs e)
		{
			try
			{
				Utils.KillCurrentOemProcessByName("HD-MultiInstanceManager", null);
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "relaunch", "true" },
					{ "sendResponseImmediately", "true" }
				};
				HTTPUtils.SendRequestToAgent("restore", dictionary, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64", true);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in closing window handler for restore" + ex.ToString());
			}
		}

		// Token: 0x04000B18 RID: 2840
		private MainWindow ParentWindow;
	}
}
