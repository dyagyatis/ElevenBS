using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000045 RID: 69
	public partial class AppNotificationsToggleButton : UserControl
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0001A31C File Offset: 0x0001851C
		public AppNotificationsToggleButton(MainWindow window, string name, string imagePath, string packageName)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			this.PackageName = packageName;
			this.mAppTitle.Text = name;
			this.mAppIcon.Source = CustomPictureBox.GetBitmapImage(imagePath, "", true);
			if (NotificationManager.Instance.DictNotificationItems.Keys.Contains(name))
			{
				if (NotificationManager.Instance.DictNotificationItems[name].MuteState != MuteState.MutedForever)
				{
					this.mAppNotificationStatus.BoolValue = true;
					return;
				}
				this.mAppNotificationStatus.BoolValue = false;
				return;
			}
			else
			{
				NotificationManager instance = NotificationManager.Instance;
				MainWindow parentWindow = this.ParentWindow;
				MuteState defaultState = instance.GetDefaultState((parentWindow != null) ? parentWindow.mVmName : null);
				NotificationManager.Instance.DictNotificationItems.Add(name, new NotificationItem(name, defaultState, DateTime.Now));
				if (defaultState != MuteState.MutedForever)
				{
					this.mAppNotificationStatus.BoolValue = true;
					return;
				}
				this.mAppNotificationStatus.BoolValue = false;
				return;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000488A File Offset: 0x00002A8A
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00004892 File Offset: 0x00002A92
		public MainWindow ParentWindow { get; private set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000489B File Offset: 0x00002A9B
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x000048A3 File Offset: 0x00002AA3
		public string PackageName { get; private set; }

		// Token: 0x060003E7 RID: 999 RVA: 0x0001A408 File Offset: 0x00018608
		private void CustomToggleButtonWithState_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.mAppNotificationStatus.BoolValue)
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.MutedForever, this.mAppTitle.Text);
				ClientStats.SendMiscellaneousStatsAsync("notification_mode", "app_notifications_preferences", "Android", this.PackageName, "Mute", "");
				return;
			}
			NotificationManager.Instance.UpdateMuteState(MuteState.NotMuted, this.mAppTitle.Text);
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "app_notifications_preferences", "Android", this.PackageName, "UnMute", "");
		}
	}
}

