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
	// Token: 0x02000269 RID: 617
	public partial class DimControlWithProgresBar : UserControl
	{
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x0600166C RID: 5740 RVA: 0x0000F183 File Offset: 0x0000D383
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

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600166D RID: 5741 RVA: 0x0000F1A4 File Offset: 0x0000D3A4
		// (set) Token: 0x0600166E RID: 5742 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		public Control ParentControl { get; set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x0000F1B5 File Offset: 0x0000D3B5
		// (set) Token: 0x06001670 RID: 5744 RVA: 0x0000F1BD File Offset: 0x0000D3BD
		public Panel ChildControl { get; set; }

		// Token: 0x06001671 RID: 5745 RVA: 0x0000F1C6 File Offset: 0x0000D3C6
		public DimControlWithProgresBar()
		{
			this.InitializeComponent();
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x0008654C File Offset: 0x0008474C
		internal void Init(Control parentControl, Panel childControl, bool isWindowForced, bool _)
		{
			this.ParentControl = parentControl;
			this.ChildControl = childControl;
			this.FixUpUILayout();
			if (isWindowForced)
			{
				this.mBackButton.Visibility = Visibility.Hidden;
				this.mCloseButton.Visibility = Visibility.Hidden;
			}
			this.ParentWindow.SizeChanged += this.MainWindow_SizeChanged;
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x0000F1D4 File Offset: 0x0000D3D4
		private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.FixUpUILayout();
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x000865A0 File Offset: 0x000847A0
		private void FixUpUILayout()
		{
			this.mControlGrid.Height = (double)((long)((int)(this.ParentWindow.mWelcomeTab.ActualHeight * 0.8 / (double)this.ParentWindow.mAspectRatio.Denominator)) * this.ParentWindow.mAspectRatio.Denominator);
			if (this.ParentWindow.mWelcomeTab.ActualHeight * 0.9 - this.mControlGrid.Height > 10.0)
			{
				this.mControlGrid.Height = this.ParentWindow.mWelcomeTab.ActualHeight * 0.8;
			}
			this.mControlGrid.Height += 50.0;
			this.mControlGrid.Width = (this.mControlGrid.Height - 50.0) * this.ParentWindow.mAspectRatio.DoubleValue + 10.0;
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x000866A4 File Offset: 0x000848A4
		internal void ShowContent()
		{
			this.DimBackground();
			if (this.ChildControl != null)
			{
				if (this.ChildControl.Parent != null)
				{
					(this.ChildControl.Parent as Panel).Children.Remove(this.ChildControl);
				}
				this.mControlParentGrid.Children.Add(this.ChildControl);
			}
			this.mControlGrid.Visibility = Visibility.Visible;
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x0000F1DC File Offset: 0x0000D3DC
		private void CloseButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Cicked DimControl close button");
			this.HideWindow();
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x0000F1EE File Offset: 0x0000D3EE
		internal void DimBackground()
		{
			Logger.Info("Diming popup window");
			if (this.ParentControl != null)
			{
				this.ParentControl.Visibility = Visibility.Visible;
			}
			base.Visibility = Visibility.Visible;
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x0000F215 File Offset: 0x0000D415
		private void BackButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked Back Button");
			this.ParentWindow.mCommonHandler.BackButtonHandler(false);
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x0000F232 File Offset: 0x0000D432
		internal void HideWindow()
		{
			Logger.Debug("Hiding popup window");
			base.Visibility = Visibility.Hidden;
			this.mControlGrid.Visibility = Visibility.Hidden;
			if (this.ParentControl != null)
			{
				this.ParentControl.Visibility = Visibility.Hidden;
			}
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x00086710 File Offset: 0x00084910

		// Token: 0x04000DB8 RID: 3512
		private MainWindow mMainWindow;
	}
}
