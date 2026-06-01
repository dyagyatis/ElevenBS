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
	// Token: 0x0200010C RID: 268
	public partial class QuitPopupControl : UserControl, IDimOverlayControl
	{
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x000047D2 File Offset: 0x000029D2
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

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00009273 File Offset: 0x00007473
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x0000927B File Offset: 0x0000747B
		public bool ShowControlInSeparateWindow { get; set; } = true;

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00009284 File Offset: 0x00007484
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x0000928C File Offset: 0x0000748C
		public bool ShowTransparentWindow { get; set; }

		// Token: 0x06000B40 RID: 2880 RVA: 0x00009295 File Offset: 0x00007495
		bool IDimOverlayControl.Close()
		{
			this.Close();
			return true;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00004821 File Offset: 0x00002A21
		bool IDimOverlayControl.Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0000929F File Offset: 0x0000749F
		public QuitPopupControl(MainWindow window)
		{
			this.ParentWindow = window;
			this.InitializeComponent();
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x000092C6 File Offset: 0x000074C6
		private void Close_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.Close();
			ClientStats.SendLocalQuitPopupStatsAsync(this.CurrentPopupTag, "click_action_close");
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x000092DF File Offset: 0x000074DF
		public TextBlock TitleTextBlock
		{
			get
			{
				return this.mTitleText;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x000092E7 File Offset: 0x000074E7
		public CustomButton CloseBlueStacksButton
		{
			get
			{
				return this.mCloseBlueStacksButton;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x000092EF File Offset: 0x000074EF
		public CustomButton ReturnBlueStacksButton
		{
			get
			{
				return this.mReturnBlueStacksButton;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x000092F7 File Offset: 0x000074F7
		public CustomPictureBox CrossButtonPictureBox
		{
			get
			{
				return this.mCrossButtonPictureBox;
			}
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x000092FF File Offset: 0x000074FF
		private void CloseBlueStacksButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.Close();
			if (this.HasSuccessfulEventOccured)
			{
				ClientStats.SendLocalQuitPopupStatsAsync(this.CurrentPopupTag, "click_action_continue_bluestacks");
				return;
			}
			ClientStats.SendLocalQuitPopupStatsAsync(this.CurrentPopupTag, "popup_closed");
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x00009331 File Offset: 0x00007531
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00009339 File Offset: 0x00007539
		public bool HasSuccessfulEventOccured
		{
			get
			{
				return this.mHasSuccessfulEventOccured;
			}
			set
			{
				if (value)
				{
					this.mHasSuccessfulEventOccured = value;
					this.mTitleGrid.Background = (SolidColorBrush)new BrushConverter().ConvertFrom("#0BA200");
				}
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00009364 File Offset: 0x00007564
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x0000936C File Offset: 0x0000756C
		public string CurrentPopupTag { get; set; } = string.Empty;

		// Token: 0x06000B4D RID: 2893 RVA: 0x0003F0FC File Offset: 0x0003D2FC
		public void AddQuitActionItem(QuitActionItem item)
		{
			bool flag = this.mQuitElementStackPanel.Children.Count != 0;
			QuitActionElement quitActionElement = new QuitActionElement(this.ParentWindow, this)
			{
				Width = 210.0,
				ActionElement = item,
				ParentPopupTag = this.CurrentPopupTag
			};
			if (flag)
			{
				quitActionElement.Margin = new Thickness(32.0, 0.0, 0.0, 0.0);
			}
			this.mQuitElementStackPanel.Children.Add(quitActionElement);
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0003F190 File Offset: 0x0003D390
		internal bool Close()
		{
			try
			{
				this.ParentWindow.HideDimOverlay();
				return true;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while trying to close quitpopup from dimoverlay " + ex.ToString());
			}
			return false;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00009375 File Offset: 0x00007575
		private void ReturnBlueStacksButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.Close();
			ClientStats.SendLocalQuitPopupStatsAsync(this.CurrentPopupTag, "click_action_return_bluestacks");
		}

		// Token: 0x040006CF RID: 1743
		private MainWindow ParentWindow;

		// Token: 0x040006D0 RID: 1744
		private bool mHasSuccessfulEventOccured;
	}
}
