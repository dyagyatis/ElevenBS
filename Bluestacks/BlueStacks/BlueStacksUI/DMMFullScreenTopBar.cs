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
	// Token: 0x020000E4 RID: 228
	public partial class DMMFullScreenTopBar : UserControl
	{
		// Token: 0x0600098C RID: 2444 RVA: 0x00008119 File Offset: 0x00006319
		public DMMFullScreenTopBar()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00008127 File Offset: 0x00006327
		internal void Init(MainWindow window)
		{
			this.ParentWindow = window;
			if (!DesignerProperties.GetIsInDesignMode(this) && !RegistryManager.Instance.UseEscapeToExitFullScreen)
			{
				this.mEscCheckbox.ImageName = "checkbox_new";
			}
			this.mVolumeBtn.ImageName = "volume_small";
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00035E54 File Offset: 0x00034054
		private void mEscCheckbox_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (RegistryManager.Instance.UseEscapeToExitFullScreen)
			{
				this.mEscCheckbox.ImageName = "checkbox_new";
				RegistryManager.Instance.UseEscapeToExitFullScreen = false;
				return;
			}
			this.mEscCheckbox.ImageName = "checkbox_new_checked";
			RegistryManager.Instance.UseEscapeToExitFullScreen = true;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00008164 File Offset: 0x00006364
		private void ScreenshotBtn_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBarPopup.IsOpen = false;
			this.ParentWindow.mCommonHandler.ScreenShotButtonHandler();
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00008187 File Offset: 0x00006387
		private void VolumeBtn_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.mVolumePopup.IsOpen = !this.mVolumePopup.IsOpen;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000081A2 File Offset: 0x000063A2
		private void WindowedBtn_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.FullScreenButtonHandler("fullscreentopbarDmm", "MouseClick");
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000081BE File Offset: 0x000063BE
		private void SettingsBtn_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.LaunchSettingsWindow("");
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x000081D5 File Offset: 0x000063D5
		internal void VolumeSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.ParentWindow != null)
			{
				this.ParentWindow.mDmmBottomBar.VolumeSlider_PreviewMouseLeftButtonUp(sender, e);
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000081F1 File Offset: 0x000063F1
		private void VolumeSliderImage_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.ParentWindow != null)
			{
				this.ParentWindow.mDmmBottomBar.VolumeSliderImage_PreviewMouseLeftButtonUp(sender, e);
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0000820D File Offset: 0x0000640D
		private void SwitchKeyMapButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.DMMSwitchKeyMapButtonHandler();
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00035EA4 File Offset: 0x000340A4
		private void KeyMapButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBarPopup.IsOpen = false;
			if (this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab != null && this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName != null)
			{
				this.ParentWindow.mCommonHandler.KeyMapButtonHandler("MouseClick", "fullscreentopbar");
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0000821F File Offset: 0x0000641F
		private void TranslucentControlsButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.transSlider.Value = RegistryManager.Instance.TranslucentControlsTransparency;
			this.mChangeTransparencyPopup.PlacementTarget = this.mTranslucentControlsButton;
			this.mChangeTransparencyPopup.IsOpen = true;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00008253 File Offset: 0x00006453
		internal void mTranslucentControlsSliderButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mDmmBottomBar.mTranslucentControlsSliderButton_PreviewMouseLeftButtonUp(sender, e);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00008267 File Offset: 0x00006467
		internal void TransparencySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			this.ParentWindow.mDmmBottomBar.TransparencySlider_ValueChanged(sender, e);
		}

		// Token: 0x0400057B RID: 1403
		private MainWindow ParentWindow;
	}
}
