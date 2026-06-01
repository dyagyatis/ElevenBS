using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000B2 RID: 178
	public partial class CustomPersistentToastPopupControl : UserControl
	{
		// Token: 0x06000721 RID: 1825 RVA: 0x00006A70 File Offset: 0x00004C70
		public CustomPersistentToastPopupControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00027C14 File Offset: 0x00025E14
		public CustomPersistentToastPopupControl(Window window)
		{
			this.InitializeComponent();
			if (window != null)
			{
				Grid grid = new Grid();
				object content = window.Content;
				window.Content = grid;
				grid.Children.Add(content as UIElement);
				grid.Children.Add(this);
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00027C64 File Offset: 0x00025E64
		public bool Init(MainWindow window, string text)
		{
			this.ParentWindow = window;
			if (this.ParentWindow != null && this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.IsShootingModeTooltipEnabled && RegistryManager.Instance.IsShootingModeTooltipVisible)
			{
				base.Visibility = Visibility.Visible;
				this.mPersistentToastTextblock.Text = text;
				this.mPersistentToastPopupBorder.HorizontalAlignment = HorizontalAlignment.Center;
				this.mPersistentToastPopupBorder.VerticalAlignment = VerticalAlignment.Center;
				base.UpdateLayout();
				return true;
			}
			return false;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00006A7E File Offset: 0x00004C7E
		private void MCloseIcon_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mCloseSettingsPopup.IsOpen = true;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00006A8C File Offset: 0x00004C8C
		private void Grid_MouseEnter(object sender, MouseEventArgs e)
		{
			(sender as Grid).Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#33FFFFFF"));
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00006AAD File Offset: 0x00004CAD
		private void Grid_MouseLeave(object sender, MouseEventArgs e)
		{
			(sender as Grid).Background = Brushes.Transparent;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00006ABF File Offset: 0x00004CBF
		private void mNeverShowAgain_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mCloseSettingsPopup.IsOpen = false;
			base.Visibility = Visibility.Collapsed;
			RegistryManager.Instance.IsShootingModeTooltipVisible = false;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00006ADF File Offset: 0x00004CDF
		private void Close_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mCloseSettingsPopup.IsOpen = false;
			base.Visibility = Visibility.Collapsed;
			this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.IsShootingModeTooltipEnabled = false;
		}

		// Token: 0x040003C5 RID: 965
		private MainWindow ParentWindow;
	}
}
