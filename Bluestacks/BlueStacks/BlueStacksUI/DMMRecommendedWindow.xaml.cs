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
using Xilium.CefGlue.WPF;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200016F RID: 367
	public partial class DMMRecommendedWindow : CustomWindow
	{
		// Token: 0x06000EB7 RID: 3767 RVA: 0x0005D650 File Offset: 0x0005B850
		public DMMRecommendedWindow(MainWindow window)
		{
			this.InitializeComponent();
			base.IsShowGLWindow = true;
			this.ParentWindow = window;
			base.Owner = this.ParentWindow;
			base.Topmost = false;
			base.Left = ((this.ParentWindow != null) ? this.ParentWindow.Left : 0.0) + ((this.ParentWindow != null) ? this.ParentWindow.ActualWidth : 0.0);
			base.Top = ((this.ParentWindow != null) ? this.ParentWindow.Top : 0.0);
			base.Height = ((this.ParentWindow != null) ? this.ParentWindow.Height : 0.0);
			base.Width = (base.Height - (double)(((this.ParentWindow != null) ? this.ParentWindow.ParentWindowHeightDiff : 0) * 9)) / 16.0 + (double)((this.ParentWindow != null) ? this.ParentWindow.ParentWindowWidthDiff : 0);
			base.Closing += this.RecommendedWindow_Closing;
			base.IsVisibleChanged += this.RecommendedWindow_IsVisibleChanged;
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0005D784 File Offset: 0x0005B984
		private void RecommendedWindow_IsVisibleChanged(object _1, DependencyPropertyChangedEventArgs _2)
		{
			if (base.Visibility == Visibility.Visible)
			{
				this.ParentWindow.mDmmBottomBar.mRecommendedWindowBtn.ImageName = "recommend_click";
			}
			else
			{
				this.ParentWindow.mDmmBottomBar.mRecommendedWindowBtn.ImageName = "recommend";
			}
			this.UpdateSize();
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0000B00D File Offset: 0x0000920D
		private void RecommendedWindow_Closing(object sender, CancelEventArgs e)
		{
			this.ParentWindow.mDMMRecommendedWindow.mRecommendedBrowserControl.DisposeBrowser();
			this.ParentWindow.mDMMRecommendedWindow = null;
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0005D7D8 File Offset: 0x0005B9D8
		public void Init(string url)
		{
			this.mRecommendedBrowserControl.mUrl = url;
			this.mRecommendedBrowserControl.mGrid = new Grid();
			this.mRecommendedBrowserControl.Content = this.mRecommendedBrowserControl.mGrid;
			this.mRecommendedBrowserControl.CreateNewBrowser();
			this.mRecommendedBrowserControl.ProcessMessageRecieved += this.MRecommendedBrowserControl_ProcessMessageRecieved;
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0005D83C File Offset: 0x0005BA3C
		public void UpdateSize()
		{
			base.Top = this.ParentWindow.Top;
			base.Left = this.ParentWindow.Left + this.ParentWindow.Width;
			base.Height = this.ParentWindow.Height;
			base.Width = (this.ParentWindow.Height - (double)this.ParentWindow.ParentWindowHeightDiff) * 9.0 / 16.0 + (double)this.ParentWindow.ParentWindowWidthDiff;
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0000B030 File Offset: 0x00009230
		public void UpdateLocation()
		{
			base.Top = this.ParentWindow.Top;
			base.Left = this.ParentWindow.Left + this.ParentWindow.Width;
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x000047D2 File Offset: 0x000029D2
		private void MRecommendedBrowserControl_ProcessMessageRecieved(object sender, ProcessMessageEventArgs e)
		{
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x0005D8C8 File Offset: 0x0005BAC8
		private void mCloseBtn_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mIsDMMRecommendedWindowOpen = false;
			base.Hide();
			InteropWindow.ShowWindow(this.ParentWindow.Handle, 9);
			if (!this.ParentWindow.Topmost)
			{
				this.ParentWindow.Topmost = true;
				this.ParentWindow.Topmost = false;
			}
		}

		// Token: 0x040009AC RID: 2476
		private MainWindow ParentWindow;
	}
}
