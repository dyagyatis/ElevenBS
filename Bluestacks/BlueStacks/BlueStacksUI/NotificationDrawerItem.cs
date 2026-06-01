using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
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
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000ED RID: 237
	public partial class NotificationDrawerItem : UserControl
	{
		// Token: 0x060009ED RID: 2541 RVA: 0x00008569 File Offset: 0x00006769
		public NotificationDrawerItem()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x00008577 File Offset: 0x00006777
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x0000857F File Offset: 0x0000677F
		public string PackageName { get; set; }

		// Token: 0x060009F0 RID: 2544 RVA: 0x00037464 File Offset: 0x00035664
		internal void InitFromGenricNotificationItem(GenericNotificationItem item, MainWindow parentWin)
		{
			this.ParentWindow = parentWin;
			this.Id = item.Id;
			this.PackageName = item.Package;
			this.titleText.Text = item.Title;
			this.messageText.Text = item.Message;
			if (!item.IsRead)
			{
				this.ChangeToUnreadBackground();
			}
			else
			{
				this.ChangeToReadBackground();
			}
			if (string.Equals(item.Title, Strings.ProductDisplayName, StringComparison.InvariantCultureIgnoreCase))
			{
				this.mSnoozeBtn.IsEnabled = false;
				this.mSnoozeBtn.Opacity = 0.5;
			}
			if (!string.IsNullOrEmpty(item.NotificationMenuImageName) && !string.IsNullOrEmpty(item.NotificationMenuImageUrl) && !File.Exists(Path.Combine(RegistryStrings.PromotionDirectory, item.NotificationMenuImageName)))
			{
				item.NotificationMenuImageName = Utils.TinyDownloader(item.NotificationMenuImageUrl, item.NotificationMenuImageName, RegistryStrings.PromotionDirectory, false);
			}
			this.icon.ImageName = item.NotificationMenuImageName;
			this.dateText.Text = DateTimeHelper.GetReadableDateTimeString(item.CreationTime);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00037570 File Offset: 0x00035770
		private void UserControl_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			string text = RegistryStrings.InstallDir + "\\HD-RunApp.exe";
			GenericNotificationItem notificationItem = GenericNotificationManager.Instance.GetNotificationItem(this.Id);
			JsonParser jsonParser = new JsonParser(this.ParentWindow.mVmName);
			if (this.ParentWindow != null && this.ParentWindow.mGuestBootCompleted)
			{
				if (notificationItem == null)
				{
					return;
				}
				ClientStats.SendMiscellaneousStatsAsync("NotificationDrawerItemClicked", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, notificationItem.Id, notificationItem.Title, JsonConvert.SerializeObject(notificationItem.ExtraPayload), notificationItem.ExtraPayload.ContainsKey("campaign_id") ? notificationItem.ExtraPayload["campaign_id"] : "", null, null);
				List<string> list = new List<string>();
				list.Add(notificationItem.Id);
				GenericNotificationManager.MarkNotification(list, delegate(GenericNotificationItem x)
				{
					x.IsRead = true;
				});
				this.ChangeToReadBackground();
				this.ParentWindow.mTopBar.RefreshNotificationCentreButton();
				if (notificationItem.ExtraPayload.Keys.Count > 0)
				{
					this.ParentWindow.Utils.HandleGenericActionFromDictionary(notificationItem.ExtraPayload, "notification_drawer", notificationItem.NotificationMenuImageName);
					return;
				}
				try
				{
					if (string.Compare(notificationItem.Title, "Successfully copied files:", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(notificationItem.Title, "Cannot copy files:", StringComparison.OrdinalIgnoreCase) == 0)
					{
						NotificationPopup.LaunchExplorer(notificationItem.Message);
						return;
					}
					Logger.Info("launching " + notificationItem.Title);
					AppInfo appInfoFromPackageName = jsonParser.GetAppInfoFromPackageName(this.PackageName);
					if (appInfoFromPackageName != null)
					{
						JObject jobject = new JObject
						{
							{ "app_icon_url", "" },
							{ "app_name", appInfoFromPackageName.Name },
							{ "app_url", "" },
							{ "app_pkg", this.PackageName }
						};
						string text2 = "-json \"" + jobject.ToString(Formatting.None, new JsonConverter[0]).Replace("\"", "\\\"") + "\"";
						Process.Start(text, string.Format(CultureInfo.InvariantCulture, "{0} -vmname {1}", new object[]
						{
							text2,
							this.ParentWindow.mVmName
						}));
					}
					else
					{
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						dictionary.Add("click_generic_action", GenericAction.InstallPlay.ToString());
						dictionary.Add("click_action_packagename", notificationItem.Package);
						this.ParentWindow.Utils.HandleGenericActionFromDictionary(dictionary, "notification_drawer", "");
					}
					return;
				}
				catch (Exception ex)
				{
					Logger.Error(ex.ToString());
					return;
				}
				finally
				{
					this.ParentWindow.mTopBar.mNotificationCentrePopup.IsOpen = false;
				}
			}
			if (notificationItem != null)
			{
				this.ParentWindow.mPostBootNotificationAction = this.PackageName;
				this.ParentWindow.mTopBar.mNotificationCentrePopup.IsOpen = false;
			}
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00008588 File Offset: 0x00006788
		internal void ChangeToUnreadBackground()
		{
			base.Background = Brushes.Transparent;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00008595 File Offset: 0x00006795
		internal void ChangeToReadBackground()
		{
			base.Opacity = 0.5;
			base.Background = Brushes.Transparent;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x000085B1 File Offset: 0x000067B1
		private void UserControl_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mNotificationActions.Visibility = Visibility.Visible;
			BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x000378A0 File Offset: 0x00035AA0
		private void UserControl_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.mMutePopup.IsOpen)
			{
				this.mNotificationActions.Visibility = Visibility.Collapsed;
				if (GenericNotificationManager.Instance.GetNotificationItem(this.Id) != null)
				{
					if (!GenericNotificationManager.Instance.GetNotificationItem(this.Id).IsRead)
					{
						this.ChangeToUnreadBackground();
						return;
					}
					this.ChangeToReadBackground();
				}
			}
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000085CF File Offset: 0x000067CF
		private void mCloseBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBar.mNotificationDrawerControl.RemoveNotificationItem(this.Id);
			e.Handled = true;
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000085F3 File Offset: 0x000067F3
		private void Grid_MouseLeave(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundColor");
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00007CFA File Offset: 0x00005EFA
		private void Grid_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x000378FC File Offset: 0x00035AFC
		private void Lbl1Hour_MouseUp(object sender, MouseButtonEventArgs e)
		{
			NotificationManager.Instance.UpdateMuteState(MuteState.MutedFor1Hour, this.titleText.Text);
			string text;
			string text2;
			string text3;
			new JsonParser(this.ParentWindow.mVmName).GetAppInfoFromAppName(this.titleText.Text, out text, out text2, out text3);
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "app_notifications_snoozed", "Android", text, "Muted_" + (sender as TextBlock).Text, "");
			this.mMutePopup.IsOpen = false;
			this.ParentWindow.mTopBar.mNotificationDrawerControl.RemoveNotificationItem(this.Id);
			this.ParentWindow.mTopBar.mNotificationDrawerControl.mSnoozeInfoGrid.Visibility = Visibility.Visible;
			this.ParentWindow.mTopBar.mNotificationDrawerControl.mSnoozeInfoBlock.Text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_PACKAGE_SNOOZED", ""), new object[]
			{
				this.titleText.Text,
				(sender as TextBlock).Text
			});
			NotificationDrawer.SnoozeInfoGridTimer.Start();
			e.Handled = true;
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00037A20 File Offset: 0x00035C20
		private void Lbl1Day_MouseUp(object sender, MouseButtonEventArgs e)
		{
			NotificationManager.Instance.UpdateMuteState(MuteState.MutedFor1Day, this.titleText.Text);
			string text;
			string text2;
			string text3;
			new JsonParser(this.ParentWindow.mVmName).GetAppInfoFromAppName(this.titleText.Text, out text, out text2, out text3);
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "app_notifications_snoozed", "Android", text, "Muted_" + (sender as TextBlock).Text, "");
			this.mMutePopup.IsOpen = false;
			this.ParentWindow.mTopBar.mNotificationDrawerControl.RemoveNotificationItem(this.Id);
			this.ParentWindow.mTopBar.mNotificationDrawerControl.mSnoozeInfoGrid.Visibility = Visibility.Visible;
			this.ParentWindow.mTopBar.mNotificationDrawerControl.mSnoozeInfoBlock.Text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_PACKAGE_SNOOZED", ""), new object[]
			{
				this.titleText.Text,
				(sender as TextBlock).Text
			});
			NotificationDrawer.SnoozeInfoGridTimer.Start();
			e.Handled = true;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00037B44 File Offset: 0x00035D44
		private void Lbl1Week_MouseUp(object sender, MouseButtonEventArgs e)
		{
			NotificationManager.Instance.UpdateMuteState(MuteState.MutedFor1Week, this.titleText.Text);
			string text;
			string text2;
			string text3;
			new JsonParser(this.ParentWindow.mVmName).GetAppInfoFromAppName(this.titleText.Text, out text, out text2, out text3);
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "app_notifications_snoozed", "Android", text, "Muted_" + (sender as TextBlock).Text, "");
			this.mMutePopup.IsOpen = false;
			this.ParentWindow.mTopBar.mNotificationDrawerControl.RemoveNotificationItem(this.Id);
			this.ParentWindow.mTopBar.mNotificationDrawerControl.mSnoozeInfoGrid.Visibility = Visibility.Visible;
			this.ParentWindow.mTopBar.mNotificationDrawerControl.mSnoozeInfoBlock.Text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_PACKAGE_SNOOZED", ""), new object[]
			{
				this.titleText.Text,
				(sender as TextBlock).Text
			});
			NotificationDrawer.SnoozeInfoGridTimer.Start();
			e.Handled = true;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00037C68 File Offset: 0x00035E68
		private void LblForever_MouseUp(object sender, MouseButtonEventArgs e)
		{
			NotificationManager.Instance.UpdateMuteState(MuteState.MutedForever, this.titleText.Text);
			string text;
			string text2;
			string text3;
			new JsonParser(this.ParentWindow.mVmName).GetAppInfoFromAppName(this.titleText.Text, out text, out text2, out text3);
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "app_notifications_snoozed", "Android", text, "Muted_" + (sender as TextBlock).Text, "");
			this.mMutePopup.IsOpen = false;
			this.ParentWindow.mTopBar.mNotificationDrawerControl.RemoveNotificationItem(this.Id);
			this.ParentWindow.mTopBar.mNotificationDrawerControl.mSnoozeInfoGrid.Visibility = Visibility.Visible;
			this.ParentWindow.mTopBar.mNotificationDrawerControl.mSnoozeInfoBlock.Text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_PACKAGE_SNOOZED", ""), new object[]
			{
				this.titleText.Text,
				(sender as TextBlock).Text
			});
			NotificationDrawer.SnoozeInfoGridTimer.Start();
			e.Handled = true;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0000860A File Offset: 0x0000680A
		private void mSnoozeBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mMutePopup.IsOpen = !this.mMutePopup.IsOpen;
			e.Handled = true;
		}

		// Token: 0x040005C7 RID: 1479
		internal string Id;

		// Token: 0x040005C8 RID: 1480
		private MainWindow ParentWindow;
	}
}


