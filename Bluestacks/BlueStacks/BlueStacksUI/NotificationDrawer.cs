using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000EB RID: 235
	public partial class NotificationDrawer : UserControl
	{
		// Token: 0x060009CF RID: 2511 RVA: 0x0000840F File Offset: 0x0000660F
		public NotificationDrawer()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0000841D File Offset: 0x0000661D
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

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0000843E File Offset: 0x0000663E
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x00008445 File Offset: 0x00006645
		public static Timer SnoozeInfoGridTimer
		{
			get
			{
				return NotificationDrawer.snoozeInfoGridTimer;
			}
			set
			{
				NotificationDrawer.snoozeInfoGridTimer = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0000844D File Offset: 0x0000664D
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x00008454 File Offset: 0x00006654
		public static Timer DrawerAnimationTimer { get; set; } = new Timer(2000.0);

		// Token: 0x060009D5 RID: 2517 RVA: 0x00036A24 File Offset: 0x00034C24
		internal void Populate(SerializableDictionary<string, GenericNotificationItem> items)
		{
			new List<NotificationDrawerItem>();
			new List<NotificationDrawerItem>();
			new List<string>();
			new List<string>();
			StackPanel stackPanel = this.mNotificationScroll.Content as StackPanel;
			Panel panel = this.mImportantNotificationScroll.Content as StackPanel;
			stackPanel.Children.Clear();
			panel.Children.Clear();
			this.mSnoozeInfoGrid.Visibility = Visibility.Collapsed;
			NotificationDrawer.SnoozeInfoGridTimer.Elapsed -= this.mSnoozeInfoGridTimer_Elapsed;
			NotificationDrawer.SnoozeInfoGridTimer.Elapsed += this.mSnoozeInfoGridTimer_Elapsed;
			NotificationDrawer.SnoozeInfoGridTimer.AutoReset = false;
			NotificationDrawer.DrawerAnimationTimer.Elapsed -= this.DrawerAnimationTimer_Elapsed;
			NotificationDrawer.DrawerAnimationTimer.Elapsed += this.DrawerAnimationTimer_Elapsed;
			NotificationDrawer.DrawerAnimationTimer.AutoReset = false;
			foreach (KeyValuePair<string, GenericNotificationItem> keyValuePair in items.Where((KeyValuePair<string, GenericNotificationItem> _) => !_.Value.IsDeleted))
			{
				this.AddNotificationItem(keyValuePair.Value);
			}
			this.HideUnhideNoNotification();
			this.UpdateNotificationCount();
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0000845C File Offset: 0x0000665C
		private void DrawerAnimationTimer_Elapsed(object sender, ElapsedEventArgs e)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				BlueStacksUIBinding.BindColor(this.ParentWindow.mTopBar.mNotificationCaret, Shape.FillProperty, "ContextMenuItemBackgroundColor");
				BlueStacksUIBinding.BindColor(this.ParentWindow.mTopBar.mNotificationCaret, Shape.StrokeProperty, "ContextMenuItemBackgroundColor");
				BlueStacksUIBinding.BindColor(this.ParentWindow.mTopBar.mNotificationCentreDropDownBorder, Control.BorderBrushProperty, "PopupBorderBrush");
				this.ParentWindow.mTopBar.mNotificationDrawerControl.mAnimationRect.Visibility = Visibility.Collapsed;
				this.ParentWindow.mTopBar.mNotificationCentreButton.ImageName = "notification";
				this.ParentWindow.mTopBar.mNotificationCountBadge.Visibility = Visibility.Collapsed;
				if (this.ParentWindow.IsActive)
				{
					this.ParentWindow.mTopBar.mNotificationCentrePopup.IsOpen = true;
				}
			}), new object[0]);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0000847C File Offset: 0x0000667C
		private void mSnoozeInfoGridTimer_Elapsed(object sender, ElapsedEventArgs e)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mSnoozeInfoGrid.Visibility = Visibility.Collapsed;
			}), new object[0]);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00036B6C File Offset: 0x00034D6C
		private void HideUnhideNoNotification()
		{
			StackPanel stackPanel = this.mNotificationScroll.Content as StackPanel;
			StackPanel stackPanel2 = this.mImportantNotificationScroll.Content as StackPanel;
			if (!stackPanel2.Children.OfType<NotificationDrawerItem>().Any<NotificationDrawerItem>() && !stackPanel.Children.OfType<NotificationDrawerItem>().Any<NotificationDrawerItem>())
			{
				this.grdImportantUpdates.Visibility = Visibility.Collapsed;
				this.grdNormalUpdates.Visibility = Visibility.Visible;
				this.noNotifControl.Visibility = Visibility.Visible;
				this.mNotificationScroll.Visibility = Visibility.Collapsed;
				this.ParentWindow.mTopBar.mNotificationCentreDropDownBorder_LayoutUpdated(null, null);
				this.noNotification = true;
				return;
			}
			if (!stackPanel2.Children.OfType<NotificationDrawerItem>().Any<NotificationDrawerItem>())
			{
				this.grdImportantUpdates.Visibility = Visibility.Collapsed;
			}
			if (!stackPanel.Children.OfType<NotificationDrawerItem>().Any<NotificationDrawerItem>())
			{
				this.grdNormalUpdates.Visibility = Visibility.Collapsed;
			}
			if (this.noNotification)
			{
				this.noNotifControl.Visibility = Visibility.Collapsed;
				this.mNotificationScroll.Visibility = Visibility.Visible;
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00036C68 File Offset: 0x00034E68
		private void AddNotificationItem(GenericNotificationItem notifItem)
		{
			try
			{
				NotificationDrawerItem notificationDrawerItem = new NotificationDrawerItem();
				notificationDrawerItem.InitFromGenricNotificationItem(notifItem, this.ParentWindow);
				if (notifItem.Priority == NotificationPriority.Important)
				{
					StackPanel stackPanel = this.mImportantNotificationScroll.Content as StackPanel;
					Separator separator = new Separator();
					Style style = base.FindResource(ToolBar.SeparatorStyleKey) as Style;
					if (style != null)
					{
						separator.Style = style;
					}
					BlueStacksUIBinding.BindColor(separator, Panel.BackgroundProperty, "HorizontalSeparator");
					separator.Margin = new Thickness(0.0);
					if (stackPanel.Children.OfType<NotificationDrawerItem>().Any<NotificationDrawerItem>())
					{
						stackPanel.Children.Insert(0, separator);
					}
					stackPanel.Children.Insert(0, notificationDrawerItem);
					this.grdImportantUpdates.Visibility = Visibility.Visible;
				}
				else
				{
					StackPanel stackPanel2 = this.mNotificationScroll.Content as StackPanel;
					Separator separator2 = new Separator();
					Style style2 = base.FindResource(ToolBar.SeparatorStyleKey) as Style;
					if (style2 != null)
					{
						separator2.Style = style2;
					}
					BlueStacksUIBinding.BindColor(separator2, Panel.BackgroundProperty, "HorizontalSeparator");
					separator2.Margin = new Thickness(0.0);
					if (stackPanel2.Children.OfType<NotificationDrawerItem>().Any<NotificationDrawerItem>())
					{
						stackPanel2.Children.Insert(0, separator2);
					}
					stackPanel2.Children.Insert(0, notificationDrawerItem);
					this.grdNormalUpdates.Visibility = Visibility.Visible;
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Could not add notificationdraweritem. Id " + notifItem.Id + "Error:" + ex.ToString());
			}
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0000849C File Offset: 0x0000669C
		private void ClearButton_Click(object sender, RoutedEventArgs e)
		{
			this.RemoveAllNotificationItems();
			e.Handled = true;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00036E04 File Offset: 0x00035004
		public void RemoveAllNotificationItems()
		{
			StackPanel stackPanel = this.mNotificationScroll.Content as StackPanel;
			GenericNotificationManager.MarkNotification(from _ in stackPanel.Children.OfType<NotificationDrawerItem>()
				select _.Id, delegate(GenericNotificationItem _)
			{
				_.IsDeleted = true;
			});
			stackPanel.Children.Clear();
			this.noNotifControl.Visibility = Visibility.Visible;
			this.mNotificationScroll.Visibility = Visibility.Collapsed;
			this.noNotification = true;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00036EA0 File Offset: 0x000350A0
		public void RemoveNotificationItem(string id)
		{
			StackPanel stackPanel = this.mNotificationScroll.Content as StackPanel;
			foreach (NotificationDrawerItem notificationDrawerItem in stackPanel.Children.OfType<NotificationDrawerItem>())
			{
				if (string.Equals(notificationDrawerItem.Id, id, StringComparison.InvariantCultureIgnoreCase))
				{
					List<string> list = new List<string>();
					list.Add(id);
					GenericNotificationManager.MarkNotification(list, delegate(GenericNotificationItem x)
					{
						x.IsDeleted = true;
					});
					int num = stackPanel.Children.IndexOf(notificationDrawerItem);
					stackPanel.Children.Remove(notificationDrawerItem);
					if (stackPanel.Children.Count > num)
					{
						stackPanel.Children.RemoveAt(num);
						break;
					}
					break;
				}
			}
			if (stackPanel.Children.Count == 0)
			{
				this.noNotifControl.Visibility = Visibility.Visible;
				this.mNotificationScroll.Visibility = Visibility.Collapsed;
				this.noNotification = true;
			}
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00036FA0 File Offset: 0x000351A0
		public void UpdateNotificationCount()
		{
			SerializableDictionary<string, GenericNotificationItem> notificationItems = GenericNotificationManager.GetNotificationItems((GenericNotificationItem x) => !x.IsDeleted && !x.IsRead && string.Equals(x.VmName, this.ParentWindow.mVmName, StringComparison.InvariantCulture));
			if (notificationItems.Count > 0 && !this.ParentWindow.mTopBar.mNotificationCentrePopup.IsOpen)
			{
				Border border = new Border
				{
					VerticalAlignment = VerticalAlignment.Center,
					Height = 14.0,
					MaxWidth = 24.0
				};
				TextBlock textBlock = new TextBlock
				{
					Text = notificationItems.Count.ToString(CultureInfo.InvariantCulture),
					FontSize = 10.0,
					MaxWidth = 24.0,
					FontWeight = FontWeights.Bold,
					VerticalAlignment = VerticalAlignment.Center,
					HorizontalAlignment = HorizontalAlignment.Center,
					Padding = new Thickness(3.0, 0.0, 3.0, 1.0)
				};
				if (notificationItems.Count > 99)
				{
					textBlock.Text = "99+";
				}
				BlueStacksUIBinding.BindColor(textBlock, Control.ForegroundProperty, "SettingsWindowTitleBarForeGround");
				BlueStacksUIBinding.BindColor(border, Control.BackgroundProperty, "XPackPopupColor");
				border.CornerRadius = new CornerRadius(7.0);
				border.Child = textBlock;
				Canvas.SetLeft(border, 20.0);
				Canvas.SetTop(border, 9.0);
				if (this.ParentWindow.mTopBar.mNotificationCountBadge != null)
				{
					if (GenericNotificationManager.GetNotificationItems((GenericNotificationItem x) => !x.IsRead && !x.IsDeleted && x.Priority == NotificationPriority.Important).Count > 0)
					{
						this.ParentWindow.mTopBar.mNotificationCountBadge.Visibility = Visibility.Collapsed;
					}
					else
					{
						this.ParentWindow.mTopBar.mNotificationCountBadge.Visibility = Visibility.Visible;
					}
					this.ParentWindow.mTopBar.mNotificationCountBadge.Children.Clear();
					this.ParentWindow.mTopBar.mNotificationCountBadge.Children.Add(border);
					return;
				}
			}
			else
			{
				this.ParentWindow.mTopBar.mNotificationCountBadge.Visibility = Visibility.Collapsed;
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000371C0 File Offset: 0x000353C0
		private void mSettingsbtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			try
			{
				ClientStats.SendMiscellaneousStatsAsync("notification_mode", "bell_settings_clicked", this.ParentWindow.mVmName, "", "", "");
				this.ParentWindow.Dispatcher.Invoke(new Action(delegate
				{
					MainWindow.OpenSettingsWindow(this.ParentWindow, "STRING_NOTIFICATION");
				}), new object[0]);
			}
			catch (Exception ex)
			{
				string text = "Error in opening settings window";
				Exception ex2 = ex;
				Logger.Info(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x040005B2 RID: 1458
		private bool noNotification;

		// Token: 0x040005B3 RID: 1459
		private MainWindow mMainWindow;

		// Token: 0x040005B4 RID: 1460
		private static Timer snoozeInfoGridTimer = new Timer(2000.0);
	}
}

