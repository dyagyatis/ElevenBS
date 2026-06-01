using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000B7 RID: 183
	public partial class FullScreenToastPopupControl : UserControl
	{
		// Token: 0x06000761 RID: 1889 RVA: 0x00006D27 File Offset: 0x00004F27
		public FullScreenToastPopupControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00028EA8 File Offset: 0x000270A8
		public FullScreenToastPopupControl(MainWindow window)
		{
			this.InitializeComponent();
			if (window != null)
			{
				this.ParentWindow = window;
				Grid grid = new Grid();
				object content = window.Content;
				window.Content = grid;
				grid.Children.Add(content as UIElement);
				grid.Children.Add(this);
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00028F00 File Offset: 0x00027100
		public void Init(MainWindow window, string text)
		{
			if (window != null)
			{
				this.ParentWindow = window;
				this.mToastPanel.MaxWidth = this.ParentWindow.ActualWidth - 15.0;
			}
			this.mTipTextblock.Text = text;
			this.mInfoTextblock.Visibility = Visibility.Collapsed;
			this.mKeyBorder.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00028F5C File Offset: 0x0002715C
		public void Init(MainWindow window, string tip, string key, string info)
		{
			if (window != null)
			{
				this.ParentWindow = window;
				this.mToastPanel.MaxWidth = this.ParentWindow.ActualWidth - 15.0;
			}
			this.mTipTextblock.Text = tip;
			this.mKeyTextBlock.Text = key;
			this.mInfoTextblock.Text = info;
			this.mInfoTextblock.Visibility = Visibility.Visible;
			this.mKeyBorder.Visibility = Visibility.Visible;
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00028FD0 File Offset: 0x000271D0
		public void ShowPopup(double seconds = 4.0)
		{
			base.Visibility = Visibility.Visible;
			base.Opacity = 0.0;
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = new double?(0.0),
				To = new double?(seconds),
				Duration = new Duration(TimeSpan.FromSeconds(0.3))
			};
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(doubleAnimation);
			Storyboard.SetTarget(doubleAnimation, this);
			Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(UIElement.OpacityProperty));
			storyboard.Completed += delegate
			{
				this.Visibility = Visibility.Visible;
				DoubleAnimation doubleAnimation2 = new DoubleAnimation
				{
					From = new double?(seconds),
					To = new double?(0.0),
					FillBehavior = FillBehavior.Stop,
					BeginTime = new TimeSpan?(TimeSpan.FromSeconds(seconds)),
					Duration = new Duration(TimeSpan.FromSeconds(seconds / 2.0))
				};
				Storyboard storyboard2 = new Storyboard();
				storyboard2.Children.Add(doubleAnimation2);
				Storyboard.SetTarget(doubleAnimation2, this);
				Storyboard.SetTargetProperty(doubleAnimation2, new PropertyPath(UIElement.OpacityProperty));
				storyboard2.Completed += delegate
				{
					this.Visibility = Visibility.Collapsed;
				};
				storyboard2.Begin();
			};
			storyboard.Begin();
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00006D35 File Offset: 0x00004F35
		private void ToastIcon_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.CloseFullScreenToastAndStopTimer();
		}

		// Token: 0x040003F0 RID: 1008
		private MainWindow ParentWindow;
	}
}
