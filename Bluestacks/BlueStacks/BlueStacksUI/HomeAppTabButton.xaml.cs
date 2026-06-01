using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200026F RID: 623
	public partial class HomeAppTabButton : Button
	{
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x0000F623 File Offset: 0x0000D823
		// (set) Token: 0x060016CF RID: 5839 RVA: 0x0000F62B File Offset: 0x0000D82B
		public string Key { get; set; } = string.Empty;

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x0000F634 File Offset: 0x0000D834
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

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x0000F655 File Offset: 0x0000D855
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x0000F662 File Offset: 0x0000D862
		public string Text
		{
			get
			{
				return this.mTabHeader.Text;
			}
			set
			{
				this.Key = value + "-Normal";
				this.ImageBox.ImageName = this.Key;
				BlueStacksUIBinding.Bind(this.mTabHeader, value, "");
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x0000F697 File Offset: 0x0000D897
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x0000F69F File Offset: 0x0000D89F
		public int Column { get; internal set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x0000F6A8 File Offset: 0x0000D8A8
		// (set) Token: 0x060016D6 RID: 5846 RVA: 0x0000F6B0 File Offset: 0x0000D8B0
		public BrowserControl AssociatedUserControl
		{
			get
			{
				return this.mAssociatedUserControl;
			}
			set
			{
				this.mAssociatedUserControl = value;
				if (this.mAssociatedUserControl != null)
				{
					this.mAssociatedUserControl.RenderTransform = this.mTranslateTransform;
				}
			}
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x00088940 File Offset: 0x00086B40
		private void AssociatedGrid_LayoutUpdated(object sender, EventArgs e)
		{
			try
			{
				if (!this.IsSelected && Math.Abs(Math.Abs(this.mTranslateTransform.X) - this.mAssociatedUserControl.ActualWidth) <= 10.0)
				{
					this.mAssociatedUserControl.Visibility = Visibility.Hidden;
					this.mAssociatedUserControl.LayoutUpdated -= this.AssociatedGrid_LayoutUpdated;
				}
			}
			catch (Exception ex)
			{
				Logger.Info("Error updating " + ex.ToString());
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x0000F6D2 File Offset: 0x0000D8D2
		// (set) Token: 0x060016D9 RID: 5849 RVA: 0x000889D0 File Offset: 0x00086BD0
		public bool IsSelected
		{
			get
			{
				return this.mIsSelected;
			}
			set
			{
				if (this.ParentWindow.StaticComponents.mSelectedHomeAppTabButton != this || !value)
				{
					this.mIsSelected = value;
					if (this.ParentWindow.StaticComponents.mSelectedHomeAppTabButton != null)
					{
						HomeAppTabButton mSelectedHomeAppTabButton = this.ParentWindow.StaticComponents.mSelectedHomeAppTabButton;
						if (this.Column > mSelectedHomeAppTabButton.Column)
						{
							HomeAppTabButton.mIsSwipeDirectonLeft = true;
						}
						else
						{
							HomeAppTabButton.mIsSwipeDirectonLeft = false;
						}
						this.ParentWindow.StaticComponents.mSelectedHomeAppTabButton = null;
						if (this.mAssociatedUserControl == mSelectedHomeAppTabButton.mAssociatedUserControl)
						{
							mSelectedHomeAppTabButton.IsAnimationIgnored = true;
							this.IsAnimationIgnored = true;
						}
						mSelectedHomeAppTabButton.IsSelected = false;
					}
					if (this.mIsSelected)
					{
						BlueStacksUIBinding.BindColor(this.mTabHeader, TextBlock.ForegroundProperty, "SelectedHomeAppTabForegroundColor");
						BlueStacksUIBinding.BindColor(this.mBottomGrid, Panel.BackgroundProperty, "HomeAppTabBackgroundColor");
						this.ParentWindow.StaticComponents.mSelectedHomeAppTabButton = this;
						this.ParentWindow.Utils.ResetPendingUIOperations();
						this.mGridHighlighterBox.Visibility = Visibility.Visible;
						this.AnimateAssociatedGrid(true);
						this.ImageBox.ImageName = this.Key.Replace("Normal", "Active");
						if (this.mAssociatedUserControl.CefBrowser != null)
						{
							this.ParentWindow.mWelcomeTab.mHomeAppManager.SetSearchTextBoxFocus(this.animationTime + 100);
							MiscUtils.SetFocusAsync(this.mAssociatedUserControl.CefBrowser, 0);
							return;
						}
					}
					else
					{
						BlueStacksUIBinding.BindColor(this.mTabHeader, TextBlock.ForegroundProperty, "HomeAppTabForegroundColor");
						this.mGridHighlighterBox.Visibility = Visibility.Hidden;
						this.AnimateAssociatedGrid(false);
						this.ImageBox.ImageName = this.Key.Replace("Active", "Normal");
					}
				}
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060016DA RID: 5850 RVA: 0x0000F6DA File Offset: 0x0000D8DA
		// (set) Token: 0x060016DB RID: 5851 RVA: 0x0000F6E2 File Offset: 0x0000D8E2
		public bool IsAnimationIgnored { get; set; }

		// Token: 0x060016DC RID: 5852 RVA: 0x00088B80 File Offset: 0x00086D80
		private void AnimateAssociatedGrid(bool show)
		{
			if (this.IsAnimationIgnored)
			{
				this.IsAnimationIgnored = false;
				return;
			}
			this.mAssociatedUserControl.LayoutUpdated += this.AssociatedGrid_LayoutUpdated;
			DoubleAnimation doubleAnimation;
			if (show)
			{
				this.mAssociatedUserControl.Visibility = Visibility.Visible;
				if (HomeAppTabButton.mIsSwipeDirectonLeft)
				{
					doubleAnimation = new DoubleAnimation(this.mAssociatedUserControl.ActualWidth, 0.0, TimeSpan.FromMilliseconds((double)this.animationTime));
				}
				else
				{
					doubleAnimation = new DoubleAnimation(-1.0 * this.mAssociatedUserControl.ActualWidth, 0.0, TimeSpan.FromMilliseconds((double)this.animationTime));
				}
			}
			else if (HomeAppTabButton.mIsSwipeDirectonLeft)
			{
				doubleAnimation = new DoubleAnimation(0.0, -1.0 * this.mAssociatedUserControl.ActualWidth, TimeSpan.FromMilliseconds((double)this.animationTime));
			}
			else
			{
				doubleAnimation = new DoubleAnimation(0.0, this.mAssociatedUserControl.ActualWidth, TimeSpan.FromMilliseconds((double)this.animationTime));
			}
			this.mTranslateTransform.BeginAnimation(TranslateTransform.XProperty, doubleAnimation);
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x0000F6EB File Offset: 0x0000D8EB
		public HomeAppTabButton()
		{
			this.InitializeComponent();
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x0000F71A File Offset: 0x0000D91A
		private void Button_Click(object sender, RoutedEventArgs e)
		{
			this.IsSelected = true;
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x0000F723 File Offset: 0x0000D923
		private void Button_MouseEnter(object sender, MouseEventArgs e)
		{
			if (!this.IsSelected)
			{
				BlueStacksUIBinding.BindColor(this.mBottomGrid, Panel.BackgroundProperty, "HomeAppTabBackgroundHoverColor");
				BlueStacksUIBinding.BindColor(this.mTabHeader, TextBlock.ForegroundProperty, "HomeAppTabForegroundHoverColor");
			}
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x0000F757 File Offset: 0x0000D957
		private void Button_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.IsSelected)
			{
				BlueStacksUIBinding.BindColor(this.mBottomGrid, Panel.BackgroundProperty, "HomeAppTabBackgroundColor");
				BlueStacksUIBinding.BindColor(this.mTabHeader, TextBlock.ForegroundProperty, "HomeAppTabForegroundColor");
			}
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x0000F78B File Offset: 0x0000D98B
		private void Button_Loaded(object sender, RoutedEventArgs e)
		{
			this.SetMaxWidth(0.0);
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x00088CAC File Offset: 0x00086EAC
		internal void SetMaxWidth(double extraWidth = 0.0)
		{
			double num = 0.0;
			Typeface typeface = new Typeface(this.mTabHeader.FontFamily, this.mTabHeader.FontStyle, this.mTabHeader.FontWeight, this.mTabHeader.FontStretch);
			FormattedText formattedText = new FormattedText(this.mTabHeader.Text, Thread.CurrentThread.CurrentCulture, this.mTabHeader.FlowDirection, typeface, this.mTabHeader.FontSize, this.mTabHeader.Foreground);
			num += this.mAppTabNotificationCountBorder.ActualWidth;
			num += formattedText.WidthIncludingTrailingWhitespace;
			num += this.tabGrid.ActualHeight;
			num += 30.0;
			if (extraWidth == 1.7976931348623157E+308)
			{
				if (this.tabGrid.ColumnDefinitions[0].Width.IsStar)
				{
					num += 50.0;
				}
			}
			else
			{
				num += extraWidth;
			}
			int num2 = Grid.GetColumn(this.mTabHeader);
			if ((extraWidth > 0.0 && extraWidth < 1.7976931348623157E+308) || (this.tabGrid.ColumnDefinitions[0].Width.IsStar && extraWidth == 1.7976931348623157E+308))
			{
				this.tabGrid.ColumnDefinitions[num2].Width = new GridLength(1.0, GridUnitType.Auto);
				this.tabGrid.ColumnDefinitions[0].Width = new GridLength(1.0, GridUnitType.Star);
				this.tabGrid.ColumnDefinitions[5].Width = new GridLength(1.0, GridUnitType.Star);
			}
			else
			{
				this.tabGrid.ColumnDefinitions[num2].Width = new GridLength(1.0, GridUnitType.Star);
				this.tabGrid.ColumnDefinitions[0].Width = new GridLength(0.0, GridUnitType.Pixel);
				this.tabGrid.ColumnDefinitions[5].Width = new GridLength(0.0, GridUnitType.Pixel);
			}
			num2 = Grid.GetColumn(this);
			((Grid)base.Parent).ColumnDefinitions[num2].MaxWidth = num;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x0000F78B File Offset: 0x0000D98B
		private void mAppTabNotificationCountBorder_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.SetMaxWidth(0.0);
		}

		// Token: 0x04000E10 RID: 3600
		private int animationTime = 150;

		// Token: 0x04000E11 RID: 3601
		private MainWindow mMainWindow;

		// Token: 0x04000E13 RID: 3603
		private static bool mIsSwipeDirectonLeft = true;

		// Token: 0x04000E14 RID: 3604
		private TranslateTransform mTranslateTransform = new TranslateTransform();

		// Token: 0x04000E15 RID: 3605
		private BrowserControl mAssociatedUserControl;

		// Token: 0x04000E16 RID: 3606
		private bool mIsSelected;
	}
}
