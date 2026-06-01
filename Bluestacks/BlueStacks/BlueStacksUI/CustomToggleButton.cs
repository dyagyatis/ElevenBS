using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001B2 RID: 434
	public partial class CustomToggleButton : UserControl
	{
		// Token: 0x170002F3 RID: 755
		// (set) Token: 0x0600112A RID: 4394 RVA: 0x0000C525 File Offset: 0x0000A725
		public bool HideIcon
		{
			set
			{
				if (value)
				{
					this.mIconColDef.Width = new GridLength(0.0);
				}
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0000C543 File Offset: 0x0000A743
		// (set) Token: 0x0600112C RID: 4396 RVA: 0x0000C550 File Offset: 0x0000A750
		public string AppLabel
		{
			get
			{
				return this.mAppLabel.Text;
			}
			set
			{
				BlueStacksUIBinding.Bind(this.mAppLabel, value, "");
			}
		}

		// Token: 0x170002F5 RID: 757
		// (set) Token: 0x0600112D RID: 4397 RVA: 0x0000C563 File Offset: 0x0000A763
		public Orientation CheckBoxOrientation
		{
			set
			{
				this.mMuteCheckBox.Orientation = value;
				this.mAutoHideCheckBox.Orientation = value;
				Grid.SetRow(this.mAppLabel, 1);
				Grid.SetRowSpan(this.mAppLabel, 1);
			}
		}

		// Token: 0x170002F6 RID: 758
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x0000C595 File Offset: 0x0000A795
		public bool IsThreeStateCheckBox
		{
			set
			{
				this.mMuteCheckBox.IsThreeState = value;
				this.mAutoHideCheckBox.IsThreeState = value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x0000C5AF File Offset: 0x0000A7AF
		public Visibility CheckBoxLabelVisibility
		{
			set
			{
				this.mMuteCheckBox.LabelVisibility = value;
				this.mAutoHideCheckBox.LabelVisibility = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x0000C5C9 File Offset: 0x0000A7C9
		public BitmapImage Image
		{
			set
			{
				this.mAppImage.Source = value;
				if (value != null)
				{
					this.mAppImage.ImageName = string.Empty;
				}
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0000C5EA File Offset: 0x0000A7EA
		public bool? IsMuted
		{
			get
			{
				return this.mMuteCheckBox.IsChecked;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x0000C5F7 File Offset: 0x0000A7F7
		public bool? IsAutoHide
		{
			get
			{
				return this.mAutoHideCheckBox.IsChecked;
			}
		}

		// Token: 0x06001133 RID: 4404 RVA: 0x0000C604 File Offset: 0x0000A804
		public void HideAppLable()
		{
			this.mAppLableColDef.Width = new GridLength(0.0);
			this.mIconColDef.Width = new GridLength(0.0);
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0000C638 File Offset: 0x0000A838
		public void HideShowButton()
		{
			this.mShowColDef.Width = new GridLength(0.0);
			this.mIconColDef.Width = new GridLength(0.0);
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0000C66C File Offset: 0x0000A86C
		public CustomToggleButton()
		{
			this.InitializeComponent();
			this.SetProperties();
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x0000C680 File Offset: 0x0000A880
		private void SetProperties()
		{
			BlueStacksUIBinding.Bind(this.mMuteCheckBox, "STRING_SHOW");
			BlueStacksUIBinding.Bind(this.mAutoHideCheckBox, "STRING_AUTO_HIDE");
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x0006BB48 File Offset: 0x00069D48
		private void MuteButton_Checked(object sender, RoutedEventArgs e)
		{
			if (this.mAutoHideCheckBox.IsChecked != null && !this.mAutoHideCheckBox.IsChecked.Value && base.IsLoaded)
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.NotMuted, this.AppLabel);
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0000C6A2 File Offset: 0x0000A8A2
		private void MuteButton_Unchecked(object sender, RoutedEventArgs e)
		{
			this.mAutoHideCheckBox.IsChecked = new bool?(false);
			if (base.IsLoaded)
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.MutedForever, this.AppLabel);
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x0000C6CE File Offset: 0x0000A8CE
		private void MuteCheckBox_Indeterminate(object sender, RoutedEventArgs e)
		{
			if (base.IsLoaded)
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.MutedForever, this.AppLabel);
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0000C6E9 File Offset: 0x0000A8E9
		private void AutoHideButton_Checked(object sender, RoutedEventArgs e)
		{
			this.mMuteCheckBox.IsChecked = new bool?(true);
			if (base.IsLoaded)
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.AutoHide, this.AppLabel);
			}
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0000C715 File Offset: 0x0000A915
		private void AutoHideButton_Unchecked(object sender, RoutedEventArgs e)
		{
			if (base.IsLoaded)
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.NotMuted, this.AppLabel);
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0000C6CE File Offset: 0x0000A8CE
		private void AutoHideCheckBox_Indeterminate(object sender, RoutedEventArgs e)
		{
			if (base.IsLoaded)
			{
				NotificationManager.Instance.UpdateMuteState(MuteState.MutedForever, this.AppLabel);
			}
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0006BB98 File Offset: 0x00069D98
		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			if (NotificationManager.Instance.IsNotificationMutedForKey(this.AppLabel, "Android") == MuteState.AutoHide)
			{
				this.mAutoHideCheckBox.IsChecked = new bool?(true);
				return;
			}
			if (NotificationManager.Instance.IsNotificationMutedForKey(this.AppLabel, "Android") == MuteState.NotMuted)
			{
				this.mMuteCheckBox.IsChecked = new bool?(true);
				return;
			}
			this.mMuteCheckBox.IsChecked = new bool?(false);
			this.mAutoHideCheckBox.IsChecked = new bool?(false);
		}
	}
}
