using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000103 RID: 259
	public partial class PikaNotificationControl : UserControl
	{
		// Token: 0x06000ACE RID: 2766 RVA: 0x00008E61 File Offset: 0x00007061
		public PikaNotificationControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0003D1F8 File Offset: 0x0003B3F8
		private void pikanotificationcontrol_MouseUp(object sender, MouseButtonEventArgs e)
		{
			if (this.ParentWindow != null && this.ParentWindow.mGuestBootCompleted)
			{
				this.ParentWindow.Utils.HandleGenericActionFromDictionary(this.mNotificationItem.ExtraPayload, "notification_ribbon", this.mNotificationItem.NotificationMenuImageName);
				ClientStats.SendMiscellaneousStatsAsync("RibbonClicked", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, this.mNotificationItem.Id, this.mNotificationItem.Title, JsonConvert.SerializeObject(this.mNotificationItem.ExtraPayload), null, null, null);
				List<string> list = new List<string>();
				list.Add(this.mNotificationItem.Id);
				GenericNotificationManager.MarkNotification(list, delegate(GenericNotificationItem x)
				{
					x.IsRead = true;
				});
				IEnumerable<NotificationDrawerItem> enumerable = from _ in (this.ParentWindow.mTopBar.mNotificationDrawerControl.mNotificationScroll.Content as StackPanel).Children.OfType<NotificationDrawerItem>()
					where _.Id == this.mNotificationItem.Id
					select _;
				if (enumerable.Any<NotificationDrawerItem>())
				{
					enumerable.First<NotificationDrawerItem>().ChangeToReadBackground();
				}
				this.ParentWindow.mTopBar.RefreshNotificationCentreButton();
				this.CloseClicked(sender, e);
			}
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0003D338 File Offset: 0x0003B538
		private void ApplyHoverColors(bool hover)
		{
			if (hover)
			{
				if (string.IsNullOrEmpty(this.mNotificationItem.NotificationDesignItem.HoverBorderColor))
				{
					this.mNotificationItem.NotificationDesignItem.HoverBorderColor = this.mNotificationItem.NotificationDesignItem.BorderColor;
				}
				this.notificationBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(this.mNotificationItem.NotificationDesignItem.HoverBorderColor));
				if (string.IsNullOrEmpty(this.mNotificationItem.NotificationDesignItem.HoverRibboncolor))
				{
					this.mNotificationItem.NotificationDesignItem.HoverRibboncolor = this.mNotificationItem.NotificationDesignItem.Ribboncolor;
				}
				this.ribbonStroke.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(this.mNotificationItem.NotificationDesignItem.HoverBorderColor));
				this.ribbonBack.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(this.mNotificationItem.NotificationDesignItem.HoverRibboncolor));
				if (this.mNotificationItem.NotificationDesignItem.HoverBackGroundGradient.Count == 0)
				{
					this.mNotificationItem.NotificationDesignItem.HoverBackGroundGradient.ClearAddRange(this.mNotificationItem.NotificationDesignItem.BackgroundGradient);
				}
				this.backgroundPanel.Background = new LinearGradientBrush(new GradientStopCollection(this.mNotificationItem.NotificationDesignItem.HoverBackGroundGradient.Select((SerializableKeyValuePair<string, double> _) => new GradientStop((Color)ColorConverter.ConvertFromString(_.Key), _.Value))));
				return;
			}
			this.notificationBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(this.mNotificationItem.NotificationDesignItem.BorderColor));
			this.ribbonStroke.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(this.mNotificationItem.NotificationDesignItem.BorderColor));
			this.ribbonBack.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(this.mNotificationItem.NotificationDesignItem.Ribboncolor));
			this.backgroundPanel.Background = new LinearGradientBrush(new GradientStopCollection(this.mNotificationItem.NotificationDesignItem.BackgroundGradient.Select((SerializableKeyValuePair<string, double> _) => new GradientStop((Color)ColorConverter.ConvertFromString(_.Key), _.Value))));
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0003D584 File Offset: 0x0003B784
		internal void Init(GenericNotificationItem notifItem)
		{
			this.mNotificationItem = notifItem;
			this.titleText.Text = notifItem.Title;
			this.titleText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(notifItem.NotificationDesignItem.TitleForeGroundColor));
			this.messageText.Text = notifItem.Message;
			this.messageText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(notifItem.NotificationDesignItem.MessageForeGroundColor));
			this.notificationBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(notifItem.NotificationDesignItem.BorderColor));
			this.ribbonStroke.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(notifItem.NotificationDesignItem.BorderColor));
			if (notifItem.NotificationDesignItem.BackgroundGradient.Count == 0)
			{
				notifItem.NotificationDesignItem.BackgroundGradient.Add(new SerializableKeyValuePair<string, double>("#FFF350", 0.0));
				notifItem.NotificationDesignItem.BackgroundGradient.Add(new SerializableKeyValuePair<string, double>("#FFF8AF", 0.3));
				notifItem.NotificationDesignItem.BackgroundGradient.Add(new SerializableKeyValuePair<string, double>("#FFE940", 0.6));
				notifItem.NotificationDesignItem.BackgroundGradient.Add(new SerializableKeyValuePair<string, double>("#FCE74E", 0.8));
				notifItem.NotificationDesignItem.BackgroundGradient.Add(new SerializableKeyValuePair<string, double>("#FDF09C", 0.9));
				notifItem.NotificationDesignItem.BackgroundGradient.Add(new SerializableKeyValuePair<string, double>("#FFE227", 1.0));
			}
			this.backgroundPanel.Background = new LinearGradientBrush(new GradientStopCollection(notifItem.NotificationDesignItem.BackgroundGradient.Select((SerializableKeyValuePair<string, double> _) => new GradientStop((Color)ColorConverter.ConvertFromString(_.Key), _.Value))));
			if (string.IsNullOrEmpty(notifItem.NotificationDesignItem.Ribboncolor))
			{
				this.ribbonBack.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF350"));
			}
			else
			{
				this.ribbonBack.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(notifItem.NotificationDesignItem.Ribboncolor));
			}
			if (string.IsNullOrEmpty(notifItem.NotificationDesignItem.LeftGifName))
			{
				this.pikaGif.Visibility = Visibility.Collapsed;
			}
			else
			{
				this.pikaGif.Visibility = Visibility.Visible;
				this.pikaGif.ImageName = notifItem.NotificationDesignItem.LeftGifName;
			}
			Canvas.SetLeft(this, 0.0);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00008E6F File Offset: 0x0000706F
		private void PikaNotificationControl_MouseLeave(object sender, MouseEventArgs e)
		{
			this.mCloseBtn.Visibility = Visibility.Hidden;
			this.ApplyHoverColors(false);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00008E84 File Offset: 0x00007084
		private void PikaNotificationControl_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mCloseBtn.Visibility = Visibility.Visible;
			this.ApplyHoverColors(true);
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000AD4 RID: 2772 RVA: 0x0003D824 File Offset: 0x0003BA24
		// (remove) Token: 0x06000AD5 RID: 2773 RVA: 0x0003D85C File Offset: 0x0003BA5C
		public event EventHandler CloseClicked;

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00008E99 File Offset: 0x00007099
		private void CloseBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Pika notification close button clicked");
			this.CloseClicked(sender, e);
			e.Handled = true;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0003D894 File Offset: 0x0003BA94
		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				if (File.Exists(global::System.IO.Path.Combine(RegistryStrings.PromotionDirectory, this.pikaGif.ImageName)))
				{
					ImageSource imageSource = new BitmapImage(new Uri(global::System.IO.Path.Combine(RegistryStrings.PromotionDirectory, this.pikaGif.ImageName)));
					ImageBehavior.SetAnimatedSource(this.pikaGif, imageSource);
				}
				else if (File.Exists(global::System.IO.Path.Combine(CustomPictureBox.AssetsDir, this.pikaGif.ImageName)))
				{
					ImageSource imageSource2 = new BitmapImage(new Uri(global::System.IO.Path.Combine(CustomPictureBox.AssetsDir, this.pikaGif.ImageName)));
					ImageBehavior.SetAnimatedSource(this.pikaGif, imageSource2);
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while loading pika notification. " + ex.ToString());
			}
		}

		// Token: 0x0400067A RID: 1658
		internal MainWindow ParentWindow;

		// Token: 0x0400067B RID: 1659
		private GenericNotificationItem mNotificationItem;
	}
}


