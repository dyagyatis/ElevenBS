using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200012D RID: 301
	public partial class PopupBrowserControl : UserControl, IDimOverlayControl
	{
		// Token: 0x06000C1E RID: 3102 RVA: 0x00009B27 File Offset: 0x00007D27
		bool IDimOverlayControl.Close()
		{
			base.Visibility = Visibility.Hidden;
			this.ClosePopupBrowser();
			return true;
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x000047D2 File Offset: 0x000029D2
		bool IDimOverlayControl.IsCloseOnOverLayClick
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00004821 File Offset: 0x00002A21
		bool IDimOverlayControl.Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x00009B37 File Offset: 0x00007D37
		// (set) Token: 0x06000C23 RID: 3107 RVA: 0x00009B3F File Offset: 0x00007D3F
		public bool ShowControlInSeparateWindow { get; set; } = true;

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00009B48 File Offset: 0x00007D48
		// (set) Token: 0x06000C25 RID: 3109 RVA: 0x00009B50 File Offset: 0x00007D50
		public bool ShowTransparentWindow { get; set; }

		// Token: 0x06000C26 RID: 3110 RVA: 0x00009B59 File Offset: 0x00007D59
		public PopupBrowserControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00044270 File Offset: 0x00042470
		public void Init(string url, string title, MainWindow window)
		{
			this.mTitle.Text = title;
			this.mBrowser.mUrl = url;
			this.mBrowser.mGrid = new Grid();
			this.mBrowser.Content = this.mBrowser.mGrid;
			this.mBrowser.CreateNewBrowser();
			if (window != null)
			{
				window.SizeChanged += this.Window_SizeChanged;
			}
			this.ParentWindow = window;
			this.mBrowser.ParentWindow = window;
			this.FixUpUILayout();
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00009B6E File Offset: 0x00007D6E
		private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.FixUpUILayout();
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x000442F4 File Offset: 0x000424F4
		private void FixUpUILayout()
		{
			if (this.ParentWindow.mIsFullScreen || this.ParentWindow.WindowState == WindowState.Maximized)
			{
				base.Width = 880.0;
				base.Height = 530.0;
				return;
			}
			base.Width = 780.0;
			base.Height = 480.0;
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0004435C File Offset: 0x0004255C
		public void ClosePopupBrowser()
		{
			ClientStats.SendPopupBrowserStatsInMiscASync("closed", this.mBrowser.mUrl);
			if (this.ParentWindow != null)
			{
				this.ParentWindow.HideDimOverlay();
			}
			if (this.mBrowser.CefBrowser != null)
			{
				this.mBrowser.DisposeBrowser();
			}
			base.Visibility = Visibility.Hidden;
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00009B76 File Offset: 0x00007D76
		private void CloseBtn_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ClosePopupBrowser();
		}

		// Token: 0x04000779 RID: 1913
		private MainWindow ParentWindow;
	}
}
