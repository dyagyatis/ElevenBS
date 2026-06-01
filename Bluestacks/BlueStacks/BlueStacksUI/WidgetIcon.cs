using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000260 RID: 608
	public partial class WidgetIcon : Button
	{
		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x0000ED23 File Offset: 0x0000CF23
		// (set) Token: 0x06001608 RID: 5640 RVA: 0x00084B54 File Offset: 0x00082D54
		public string ImageName
		{
			get
			{
				return this.mImageName;
			}
			set
			{
				this.mImageName = value;
				if (this.mImage != null)
				{
					this.mImage.ImageName = this.mImageName;
				}
				if (this.mBusyImage != null)
				{
					this.mBusyImage.ImageName = this.mImageName + this.mBusyImageNamePostFix;
				}
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x0000ED2B File Offset: 0x0000CF2B
		// (set) Token: 0x0600160A RID: 5642 RVA: 0x0000ED3D File Offset: 0x0000CF3D
		public string FooterText
		{
			get
			{
				return base.GetValue(WidgetIcon.MyFooterTextProperty) as string;
			}
			set
			{
				base.SetValue(WidgetIcon.MyFooterTextProperty, value);
			}
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x0000ED4B File Offset: 0x0000CF4B
		public WidgetIcon()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x0000ED64 File Offset: 0x0000CF64
		internal void ShowBusyIcon(Visibility visibility)
		{
			this.mBusyImage.Visibility = visibility;
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x0000ED72 File Offset: 0x0000CF72
		private void Image_Initialized(object sender, EventArgs e)
		{
			if (this.mImage == null)
			{
				this.mImage = sender as CustomPictureBox;
			}
			if (!string.IsNullOrEmpty(this.mImageName))
			{
				this.mImage.ImageName = this.mImageName;
			}
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x0000EDA6 File Offset: 0x0000CFA6
		private void BusyImage_Initialized(object sender, EventArgs e)
		{
			if (this.mBusyImage == null)
			{
				this.mBusyImage = sender as CustomPictureBox;
			}
			if (!string.IsNullOrEmpty(this.mImageName))
			{
				this.mBusyImage.ImageName = this.mImageName + this.mBusyImageNamePostFix;
			}
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x00084BA8 File Offset: 0x00082DA8
		private void CustomPictureBox_IsVisibleChanged(object _1, DependencyPropertyChangedEventArgs _2)
		{
			if (this.mBusyImage.IsVisible)
			{
				if (this.mBusyIconStoryBoard == null)
				{
					this.mBusyIconStoryBoard = new Storyboard();
					DoubleAnimation doubleAnimation = new DoubleAnimation
					{
						From = new double?(0.0),
						To = new double?((double)360),
						RepeatBehavior = RepeatBehavior.Forever,
						Duration = new Duration(new TimeSpan(0, 0, 1))
					};
					Storyboard.SetTarget(doubleAnimation, this.mBusyImage);
					Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(UIElement.RenderTransform).(RotateTransform.Angle)", new object[0]));
					this.mBusyIconStoryBoard.Children.Add(doubleAnimation);
				}
				this.mBusyIconStoryBoard.Begin();
				return;
			}
			this.mBusyIconStoryBoard.Pause();
		}

		// Token: 0x04000D81 RID: 3457
		private CustomPictureBox mImage;

		// Token: 0x04000D82 RID: 3458
		private CustomPictureBox mBusyImage;

		// Token: 0x04000D83 RID: 3459
		private string mBusyImageNamePostFix = "_busy";

		// Token: 0x04000D84 RID: 3460
		private Storyboard mBusyIconStoryBoard;

		// Token: 0x04000D85 RID: 3461
		private string mImageName;

		// Token: 0x04000D86 RID: 3462
		public static readonly DependencyProperty MyFooterTextProperty = DependencyProperty.Register("FooterText", typeof(string), typeof(WidgetIcon));
	}
}
