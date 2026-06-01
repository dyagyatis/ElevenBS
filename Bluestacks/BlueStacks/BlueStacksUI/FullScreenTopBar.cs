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
	// Token: 0x0200026A RID: 618
	public partial class FullScreenTopBar : UserControl
	{
		// Token: 0x0600167C RID: 5756 RVA: 0x0000F265 File Offset: 0x0000D465
		public FullScreenTopBar()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x000867F4 File Offset: 0x000849F4
		internal void Init(MainWindow window)
		{
			this.ParentWindow = window;
			if (!DesignerProperties.GetIsInDesignMode(this) && !RegistryManager.Instance.UseEscapeToExitFullScreen)
			{
				this.mEscCheckbox.ImageName = "checkbox_new";
			}
			this.transSlider.Value = RegistryManager.Instance.TranslucentControlsTransparency;
			if (FeatureManager.Instance.IsCustomUIForDMMSandbox)
			{
				this.mKeyMapSwitchFullScreen.Visibility = Visibility.Collapsed;
				this.mKeyMapButtonFullScreen.Visibility = Visibility.Collapsed;
				this.mLocationButtonFullScreen.Visibility = Visibility.Collapsed;
				this.mShakeButtonFullScreen.Visibility = Visibility.Collapsed;
				this.mGamePadButtonFullScreen.Visibility = Visibility.Collapsed;
				this.mTranslucentControlsButtonFullScreen.Visibility = Visibility.Collapsed;
			}
			this.mMacroRecorderFullScreen.Visibility = Visibility.Collapsed;
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x0000F273 File Offset: 0x0000D473
		private void BackButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.BackButtonHandler(false);
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x0000F286 File Offset: 0x0000D486
		private void HomeButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.HomeButtonHandler(true, false);
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x000868A4 File Offset: 0x00084AA4
		private void SwitchKeyMapButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("SwitchKeyMapClicked", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "fullscreentopbar", null, null, null, null, null);
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x0000F29A File Offset: 0x0000D49A
		private void KeyMapButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBarPopup.IsOpen = false;
			this.ParentWindow.mCommonHandler.KeyMapButtonHandler("MouseClick", "fullscreentopbar");
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x0000F2C7 File Offset: 0x0000D4C7
		private void FullScreenButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.FullScreenButtonHandler("fullScreenTopbar", "MouseClick");
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x0000F2E3 File Offset: 0x0000D4E3
		private void LocationButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.LocationButtonHandler();
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x0000F2F5 File Offset: 0x0000D4F5
		private void ScreenShotButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBarPopup.IsOpen = false;
			this.ParentWindow.mCommonHandler.ScreenShotButtonHandler();
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x0000F318 File Offset: 0x0000D518
		private void ShakeButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.ShakeButtonHandler();
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x000868DC File Offset: 0x00084ADC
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

		// Token: 0x06001687 RID: 5767 RVA: 0x0000F32A File Offset: 0x0000D52A
		private void mMacroRecorderLandscape_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.ShowMacroRecorderWindow();
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x0000F33C File Offset: 0x0000D53C
		private void GamePadButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mTopBarPopup.IsOpen = false;
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x0008692C File Offset: 0x00084B2C
		private void TranslucentControlsButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			RegistryManager.Instance.ShowKeyControlsOverlay = true;
			RegistryManager.Instance.OverlayAvailablePromptEnabled = false;
			KMManager.ShowOverlayWindow(this.ParentWindow, true, true);
			this.mChangeTransparencyPopup.PlacementTarget = this.mTranslucentControlsButtonFullScreen;
			this.mChangeTransparencyPopup.IsOpen = true;
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x0008697C File Offset: 0x00084B7C
		private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			KMManager.ChangeTransparency(this.ParentWindow, this.transSlider.Value);
			if (this.transSlider.Value == 0.0)
			{
				if (!RegistryManager.Instance.ShowKeyControlsOverlay)
				{
					KMManager.ShowOverlayWindow(this.ParentWindow, false, false);
				}
				this.ParentWindow.mCommonHandler.OnOverlayStateChanged(false);
			}
			else
			{
				KMManager.ShowOverlayWindow(this.ParentWindow, true, false);
				this.ParentWindow.mCommonHandler.OnOverlayStateChanged(true);
			}
			this.lastSliderValue = this.transSlider.Value;
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x00086A10 File Offset: 0x00084C10
		private void mTranslucentControlsSliderButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.transSlider.Value == 0.0)
			{
				this.transSlider.Value = this.lastSliderValue;
				return;
			}
			double value = this.transSlider.Value;
			this.transSlider.Value = 0.0;
			this.lastSliderValue = value;
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x0000F34F File Offset: 0x0000D54F
		private void mChangeTransparencyPopup_Closed(object sender, EventArgs e)
		{
			if (!this.ParentWindow.mFullScreenTopBar.IsMouseOver)
			{
				this.ParentWindow.mTopBarPopup.IsOpen = false;
			}
		}

		// Token: 0x04000DC2 RID: 3522
		private MainWindow ParentWindow;

		// Token: 0x04000DC3 RID: 3523
		private double lastSliderValue;
	}
}


