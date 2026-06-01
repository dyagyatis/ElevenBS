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
	// Token: 0x020001B3 RID: 435
	public partial class NotificationsSettings : UserControl
	{
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x0000C730 File Offset: 0x0000A930
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x0000C737 File Offset: 0x0000A937
		public static NotificationsSettings Instance { get; set; }

		// Token: 0x06001142 RID: 4418 RVA: 0x0006BD8C File Offset: 0x00069F8C
		public NotificationsSettings(MainWindow window)
		{
			NotificationsSettings.Instance = this;
			this.InitializeComponent();
			this.ParentWindow = window;
			base.Visibility = Visibility.Hidden;
			this.mVmName = ((window != null) ? window.mVmName : null);
			this.mNotificationModeToggleButton.BoolValue = RegistryManager.Instance.IsNotificationModeAlwaysOn;
			this.mNotificationSoundToggleButton.BoolValue = RegistryManager.Instance.IsNotificationSoundsActive;
			this.mRibbonNotificationsToggleButton.BoolValue = RegistryManager.Instance.IsShowRibbonNotification;
			this.mToastNotificationsToggleButton.BoolValue = RegistryManager.Instance.IsShowToastNotification;
			if (!string.Equals(this.mVmName, "Android", StringComparison.InvariantCultureIgnoreCase))
			{
				this.mNotificationModeSettingsSection.Visibility = Visibility.Collapsed;
				this.mMinimzeOnCloseCheckBox.Visibility = Visibility.Collapsed;
			}
			else
			{
				this.mExpandededArrow.Visibility = Visibility.Collapsed;
				this.mNotifModeInfoGrid.Visibility = Visibility.Collapsed;
				this.mCollapsedArrow.Visibility = Visibility.Visible;
			}
			this.mScroll.ScrollChanged += BluestacksUIColor.ScrollBarScrollChanged;
			this.mMinimzeOnCloseCheckBox.IsChecked = new bool?(!this.ParentWindow.EngineInstanceRegistry.IsShowMinimizeBlueStacksPopupOnClose);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0006BEB8 File Offset: 0x0006A0B8
		private void NotificationSettings_Loaded(object sender, RoutedEventArgs e)
		{
			NotificationManager.Instance.ReloadNotificationDetails();
			List<AppInfo> list = new JsonParser(this.mVmName).GetAppList().ToList<AppInfo>();
			bool flag = true;
			foreach (AppInfo appInfo in list)
			{
				bool flag2 = !this.AddNotificationToggleButton(appInfo.Name, appInfo.Img, appInfo.Package);
				flag = flag && flag2;
			}
			if (list.Count > 0)
			{
				this.mAppSpecificNotificationsToggleButton.BoolValue = !flag;
			}
			else
			{
				this.mAppSpecificNotificationsToggleButton.BoolValue = true;
			}
			if (this.mAppSpecificNotificationsToggleButton.BoolValue)
			{
				this.mStackPanel.Visibility = Visibility.Visible;
				return;
			}
			this.mStackPanel.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0006BF90 File Offset: 0x0006A190
		private bool AddNotificationToggleButton(string name, string imageName, string package)
		{
			string text = global::System.IO.Path.Combine(RegistryStrings.GadgetDir, imageName);
			AppNotificationsToggleButton appNotificationsToggleButton = new AppNotificationsToggleButton(this.ParentWindow, name, text, package)
			{
				Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
			};
			this.mStackPanel.Children.Add(appNotificationsToggleButton);
			return appNotificationsToggleButton.mAppNotificationStatus.BoolValue;
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0006C004 File Offset: 0x0006A204
		private void CheckBox_Click(object sender, RoutedEventArgs e)
		{
			InstanceRegistry engineInstanceRegistry = this.ParentWindow.EngineInstanceRegistry;
			bool? isChecked = this.mMinimzeOnCloseCheckBox.IsChecked;
			bool flag = true;
			engineInstanceRegistry.IsShowMinimizeBlueStacksPopupOnClose = !((isChecked.GetValueOrDefault() == flag) & (isChecked != null));
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "donotshow_checkbox", "Android", string.Empty, (!this.ParentWindow.EngineInstanceRegistry.IsShowMinimizeBlueStacksPopupOnClose).ToString(CultureInfo.InvariantCulture), "");
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0006C084 File Offset: 0x0006A284
		private void ReadMoreLinkMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "readarticle", this.ParentWindow.mVmName, KMManager.sPackageName, "", "");
			Utils.OpenUrl(WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				WebHelper.GetServerHost(),
				"help_articles"
			})) + "&article=notification_mode_help");
			e.Handled = true;
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x0006C0FC File Offset: 0x0006A2FC
		private void mReadMoreSection_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.mCollapsedArrow.Visibility == Visibility.Visible)
			{
				this.mCollapsedArrow.Visibility = Visibility.Collapsed;
				this.mExpandededArrow.Visibility = Visibility.Visible;
				this.mNotifModeInfoGrid.Visibility = Visibility.Visible;
				return;
			}
			this.mExpandededArrow.Visibility = Visibility.Collapsed;
			this.mNotifModeInfoGrid.Visibility = Visibility.Collapsed;
			this.mCollapsedArrow.Visibility = Visibility.Visible;
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0006C160 File Offset: 0x0006A360
		private void mNotificationModeToggleButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			RegistryManager.Instance.IsNotificationModeAlwaysOn = !this.mNotificationModeToggleButton.BoolValue;
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", RegistryManager.Instance.IsNotificationModeAlwaysOn ? "toggle_on" : "toggle_off", "Android", "", "", "");
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0006C1BC File Offset: 0x0006A3BC
		private void mNotificationSoundToggleButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			RegistryManager.Instance.IsNotificationSoundsActive = !this.mNotificationSoundToggleButton.BoolValue;
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "notification_sound_toggle", "Android", string.Empty, RegistryManager.Instance.IsNotificationSoundsActive.ToString(CultureInfo.InvariantCulture), "");
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x0006C218 File Offset: 0x0006A418
		private void mToastNotificationsToggleButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			RegistryManager.Instance.IsShowToastNotification = !this.mToastNotificationsToggleButton.BoolValue;
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "toast_notification_toggle", "Android", string.Empty, RegistryManager.Instance.IsShowToastNotification.ToString(CultureInfo.InvariantCulture), "");
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x0006C274 File Offset: 0x0006A474
		private void mRibbonNotificationsToggleButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			RegistryManager.Instance.IsShowRibbonNotification = !this.mRibbonNotificationsToggleButton.BoolValue;
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "ribbon_notification_toggle", "Android", string.Empty, RegistryManager.Instance.IsShowRibbonNotification.ToString(CultureInfo.InvariantCulture), "");
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0006C2D0 File Offset: 0x0006A4D0
		private void mAppSpecificNotificationsToggleButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "all_apps_notifications_muted_toggle", "Android", string.Empty, (!this.mAppSpecificNotificationsToggleButton.BoolValue).ToString(CultureInfo.InvariantCulture), "");
			if (!this.mAppSpecificNotificationsToggleButton.BoolValue)
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.NotMuted, NotificationManager.Instance.ShowNotificationText);
				this.mStackPanel.Visibility = Visibility.Visible;
			}
			else
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.MutedForever, NotificationManager.Instance.ShowNotificationText);
				this.mStackPanel.Visibility = Visibility.Collapsed;
			}
			foreach (object obj in this.mStackPanel.Children)
			{
				AppNotificationsToggleButton appNotificationsToggleButton = (AppNotificationsToggleButton)obj;
				appNotificationsToggleButton.mAppNotificationStatus.BoolValue = !this.mAppSpecificNotificationsToggleButton.BoolValue;
				if (appNotificationsToggleButton.mAppNotificationStatus.BoolValue)
				{
					NotificationManager.Instance.UpdateMuteState(MuteState.NotMuted, appNotificationsToggleButton.mAppTitle.Text);
				}
				else
				{
					NotificationManager.Instance.UpdateMuteState(MuteState.MutedForever, appNotificationsToggleButton.mAppTitle.Text);
				}
			}
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0000C73F File Offset: 0x0000A93F
		private void mRibbonHelp_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mRibbonPopup.IsOpen = true;
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0000C74D File Offset: 0x0000A94D
		private void mRibbonHelp_MouseLeave(object sender, MouseEventArgs e)
		{
			this.mRibbonPopup.IsOpen = false;
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0000C75B File Offset: 0x0000A95B
		private void mToastHelp_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mToastPopup.IsOpen = true;
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0000C769 File Offset: 0x0000A969
		private void mToastHelp_MouseLeave(object sender, MouseEventArgs e)
		{
			this.mToastPopup.IsOpen = false;
		}

		// Token: 0x04000B2C RID: 2860
		private MainWindow ParentWindow;

		// Token: 0x04000B2D RID: 2861
		private string mVmName = "Android";
	}
}

