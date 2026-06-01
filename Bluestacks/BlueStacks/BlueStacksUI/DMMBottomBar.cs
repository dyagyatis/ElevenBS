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
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000CA RID: 202
	public partial class DMMBottomBar : UserControl
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x000073A5 File Offset: 0x000055A5
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x0002DC60 File Offset: 0x0002BE60
		internal double CurrentTransparency
		{
			get
			{
				return DMMBottomBar.sCurrentTransparency;
			}
			set
			{
				DMMBottomBar.sCurrentTransparency = value;
				this.transSlider.ValueChanged -= this.TransparencySlider_ValueChanged;
				if (this.ParentWindow.mDMMFST != null)
				{
					this.ParentWindow.mDMMFST.transSlider.ValueChanged -= this.ParentWindow.mDMMFST.TransparencySlider_ValueChanged;
				}
				this.transSlider.Value = DMMBottomBar.sCurrentTransparency;
				if (this.ParentWindow.mDMMFST != null)
				{
					this.ParentWindow.mDMMFST.transSlider.Value = DMMBottomBar.sCurrentTransparency;
				}
				this.transSlider.ValueChanged += this.TransparencySlider_ValueChanged;
				if (this.ParentWindow.mDMMFST != null)
				{
					this.ParentWindow.mDMMFST.transSlider.ValueChanged += this.ParentWindow.mDMMFST.TransparencySlider_ValueChanged;
				}
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x000073AC File Offset: 0x000055AC
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x0002DD48 File Offset: 0x0002BF48
		internal int CurrentVolume
		{
			get
			{
				return DMMBottomBar.sCurrentVolume;
			}
			set
			{
				DMMBottomBar.sCurrentVolume = value;
				this.mVolumeSlider.Value = (double)DMMBottomBar.sCurrentVolume;
				if (this.ParentWindow.mDMMFST != null && this.ParentWindow.mDMMFST.mVolumeSlider != null)
				{
					this.ParentWindow.mDMMFST.mVolumeSlider.Value = (double)DMMBottomBar.sCurrentVolume;
				}
				if (DMMBottomBar.sCurrentVolume < 1)
				{
					this.VolumeImageName = "volume_mute";
					return;
				}
				if (DMMBottomBar.sCurrentVolume <= 50)
				{
					this.VolumeImageName = "volume_small";
					return;
				}
				this.VolumeImageName = "volume_large";
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x000073B3 File Offset: 0x000055B3
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x000073C5 File Offset: 0x000055C5
		public string VolumeImageName
		{
			get
			{
				return (string)base.GetValue(DMMBottomBar.VolumeImageNameProperty);
			}
			set
			{
				base.SetValue(DMMBottomBar.VolumeImageNameProperty, value);
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0002DDDC File Offset: 0x0002BFDC
		private static void OnVolumeImageNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			(d as DMMBottomBar).ParentWindow.mDmmBottomBar.mVolumeBtn.ImageName = e.NewValue.ToString();
			(d as DMMBottomBar).ParentWindow.mDmmBottomBar.volumesSliderImage.ImageName = e.NewValue.ToString();
			(d as DMMBottomBar).ParentWindow.mDMMFST.mVolumeBtn.ImageName = e.NewValue.ToString();
			(d as DMMBottomBar).ParentWindow.mDMMFST.volumeSliderImage.ImageName = e.NewValue.ToString();
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x000073D3 File Offset: 0x000055D3
		public DMMBottomBar()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0002DE84 File Offset: 0x0002C084
		public void Init(MainWindow window)
		{
			this.ParentWindow = window;
			this.VolumeImageName = "volume_small";
			this.mVolumeBtn.ImageName = "volume_small";
			this.CurrentTransparency = (DMMBottomBar.sPreviousTransparency = RegistryManager.Instance.TranslucentControlsTransparency);
			if (this.ParentWindow != null)
			{
				this.ParentWindow.mCommonHandler.VolumeChangedEvent += this.DMMBottomBar_VolumeChangedEvent;
				this.ParentWindow.mCommonHandler.VolumeMutedEvent += this.DMMBottomBar_VolumeMutedEvent;
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x000073E1 File Offset: 0x000055E1
		private void DMMBottomBar_VolumeMutedEvent(bool muted)
		{
			if (muted)
			{
				this.VolumeImageName = "volume_mute";
				return;
			}
			this.CurrentVolume = (int)this.mVolumeSlider.Value;
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0002DF0C File Offset: 0x0002C10C
		private void DMMBottomBar_VolumeChangedEvent(int volumeLevel)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.CurrentVolume = volumeLevel;
			}), new object[0]);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00007404 File Offset: 0x00005604
		internal void Tab_Changed(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.SetDMMKeymapButtonsAndTransparency();
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00007416 File Offset: 0x00005616
		private void FullScreenBtn_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.FullScreenButtonHandler("bottombarDmm", "MouseClick");
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00007432 File Offset: 0x00005632
		private void ScreenshotBtn_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.ScreenShotButtonHandler();
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00007444 File Offset: 0x00005644
		private void VolumeBtn_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.mVolumePopup.IsOpen = !this.mVolumePopup.IsOpen;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0000745F File Offset: 0x0000565F
		private void SettingsBtn_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.LaunchSettingsWindow("");
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0002DF4C File Offset: 0x0002C14C
		private void RecommendedWindowBtn_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.ParentWindow.WindowState == WindowState.Normal)
			{
				if (this.ParentWindow.mDMMRecommendedWindow == null)
				{
					this.ParentWindow.mDMMRecommendedWindow = new DMMRecommendedWindow(this.ParentWindow);
					this.ParentWindow.mDMMRecommendedWindow.Init(RegistryManager.Instance.DMMRecommendedWindowUrl);
				}
				if (this.ParentWindow.mDMMRecommendedWindow.Visibility != Visibility.Visible)
				{
					this.ParentWindow.mDMMRecommendedWindow.Visibility = Visibility.Visible;
					this.ParentWindow.mIsDMMRecommendedWindowOpen = true;
				}
				else
				{
					this.ParentWindow.mDMMRecommendedWindow.Visibility = Visibility.Hidden;
					this.ParentWindow.mIsDMMRecommendedWindowOpen = false;
				}
				ThreadPool.QueueUserWorkItem(delegate(object obj)
				{
					Thread.Sleep(500);
					this.ParentWindow.Dispatcher.Invoke(new Action(delegate
					{
						this.ParentWindow.Activate();
					}), new object[0]);
				});
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0002E008 File Offset: 0x0002C208
		private void DoNotPromptManageGP_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (string.Equals(this.mDoNotPromptChkBx.ImageName, "bgpcheckbox", StringComparison.InvariantCulture))
			{
				this.mDoNotPromptChkBx.ImageName = "bgpcheckbox_checked";
				RegistryManager.Instance.KeyMappingAvailablePromptEnabled = false;
			}
			else
			{
				this.mDoNotPromptChkBx.ImageName = "bgpcheckbox";
				RegistryManager.Instance.KeyMappingAvailablePromptEnabled = true;
			}
			e.Handled = true;
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00007476 File Offset: 0x00005676
		private void ClosePopup_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mKeyMapPopup.IsOpen = false;
			e.Handled = true;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0000748B File Offset: 0x0000568B
		private void KeyMapPopup_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mKeyMapPopup.IsOpen = false;
			this.ParentWindow.mCommonHandler.KeyMapButtonHandler("MouseClick", "bottombarpopup");
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x000074B3 File Offset: 0x000056B3
		private void SwitchKeyMapButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.DMMSwitchKeyMapButtonHandler();
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0002E06C File Offset: 0x0002C26C
		private void KeyMapButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab != null && this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName != null)
			{
				this.ParentWindow.mCommonHandler.KeyMapButtonHandler("MouseClick", "bottombar");
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x000074C5 File Offset: 0x000056C5
		private void TranslucentControlsButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.transSlider.Value = RegistryManager.Instance.TranslucentControlsTransparency;
			this.mChangeTransparencyPopup.PlacementTarget = this.mTranslucentControlsButton;
			this.mChangeTransparencyPopup.IsOpen = true;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x000074F9 File Offset: 0x000056F9
		private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			if (!DesignerProperties.GetIsInDesignMode(this))
			{
				this.UpdateLayoutAndBounds();
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00007509 File Offset: 0x00005709
		internal void UpdateLayoutAndBounds()
		{
			if (this.mKeyMapPopup.IsOpen)
			{
				this.ShowKeyMapPopup(true);
			}
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0002E0C8 File Offset: 0x0002C2C8
		internal void ShowKeyMapPopup(bool isShow)
		{
			if (isShow)
			{
				new Thread((ThreadStart)delegate
				{
					Thread.Sleep(500);
					base.Dispatcher.Invoke(new Action(delegate
					{
						this.mKeyMapPopup.IsOpen = false;
						this.mKeyMapPopup.PlacementTarget = this.mKeyMapButton;
						if (!Array.Exists<string>(RegistryManager.Instance.DisabledGuidancePackages, (string element) => element == this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName) && RegistryManager.Instance.IsAutoShowGuidance && !this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.mIsKeyMappingTipDisplayed)
						{
							this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.mIsKeyMappingTipDisplayed = true;
							KMManager.HandleInputMapperWindow(this.ParentWindow, "");
							return;
						}
						if (RegistryManager.Instance.KeyMappingAvailablePromptEnabled)
						{
							this.mKeyMapPopup.IsOpen = true;
						}
					}), new object[0]);
				})
				{
					IsBackground = true
				}.Start();
				return;
			}
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mKeyMapPopup.IsOpen = false;
			}), new object[0]);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0000751F File Offset: 0x0000571F
		internal void TransparencySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			this.CurrentTransparency = e.NewValue;
			DMMBottomBar.sPreviousTransparency = e.NewValue;
			this.ChangeTransparency();
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0002E114 File Offset: 0x0002C314
		private void ChangeTransparency()
		{
			KMManager.ChangeTransparency(this.ParentWindow, this.CurrentTransparency);
			if (this.CurrentTransparency == 0.0)
			{
				KMManager.ShowOverlayWindow(this.ParentWindow, false, false);
				this.ParentWindow.mCommonHandler.SetTranslucentControlsBtnImageForDMM("eye_off");
				return;
			}
			KMManager.ShowOverlayWindow(this.ParentWindow, true, false);
			this.ParentWindow.mCommonHandler.SetTranslucentControlsBtnImageForDMM("eye");
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0002E188 File Offset: 0x0002C388
		internal void VolumeSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Slider slider = (Slider)sender;
			if (this.ParentWindow != null)
			{
				this.ParentWindow.Utils.SetVolumeInFrontendAsync((int)slider.Value);
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0000753E File Offset: 0x0000573E
		internal void mTranslucentControlsSliderButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.CurrentTransparency = ((this.CurrentTransparency == 0.0) ? DMMBottomBar.sPreviousTransparency : 0.0);
			this.ChangeTransparency();
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0000756D File Offset: 0x0000576D
		internal void VolumeSliderImage_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.ParentWindow != null)
			{
				if (this.ParentWindow.EngineInstanceRegistry.IsMuted)
				{
					this.ParentWindow.Utils.UnmuteApplication(false);
					return;
				}
				this.ParentWindow.Utils.MuteApplication(false);
			}
		}

		// Token: 0x0400047C RID: 1148
		private MainWindow ParentWindow;

		// Token: 0x0400047D RID: 1149
		private static double sCurrentTransparency = 0.0;

		// Token: 0x0400047E RID: 1150
		private static double sPreviousTransparency = 0.0;

		// Token: 0x0400047F RID: 1151
		private static int sCurrentVolume = 33;

		// Token: 0x04000480 RID: 1152
		public static readonly DependencyProperty VolumeImageNameProperty = DependencyProperty.Register("VolumeImageName", typeof(string), typeof(DMMBottomBar), new FrameworkPropertyMetadata("volume_small", new PropertyChangedCallback(DMMBottomBar.OnVolumeImageNameChanged)));
	}
}

