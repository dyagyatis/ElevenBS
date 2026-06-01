using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using System.Windows.Threading;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000D6 RID: 214
	public partial class Sidebar : UserControl
	{
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00007968 File Offset: 0x00005B68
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

		// Token: 0x060008B2 RID: 2226 RVA: 0x000312A4 File Offset: 0x0002F4A4
		public Sidebar()
		{
			this.InitializeComponent();
			this.mMoreButton.Image.ImageName = "sidebar_options_close";
			if (this.mListPopups == null)
			{
				this.mListPopups = new List<CustomPopUp>(8) { this.mChangeTransparencyPopup, this.mVolumeSliderPopup, this.mOverlayTooltip, this.mMacroButtonPopup, this.mGameControlButtonPopup, this.mRecordScreenPopup, this.mScreenshotPopup, this.mMoreElements };
			}
			BlueStacksUIBinding.Instance.PropertyChanged += this.BlueStacksUIBinding_PropertyChanged;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00007989 File Offset: 0x00005B89
		private void BlueStacksUIBinding_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "LocaleModel")
			{
				this.ParentWindow.mCommonHandler.ReloadTooltips();
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00031380 File Offset: 0x0002F580
		internal void BindEvents()
		{
			this.ParentWindow.CursorLockChangedEvent += this.ParentWindow_CursorLockChangedEvent;
			this.ParentWindow.FullScreenChanged += this.ParentWindow_FullScreenChangedEvent;
			this.ParentWindow.FrontendGridVisibilityChanged += this.ParentWindow_FrontendGridVisibleChangedEvent;
			this.ParentWindow.mCommonHandler.ScreenRecordingStateChangedEvent += this.ParentWindow_ScreenRecordingStateChangedEvent;
			this.ParentWindow.mCommonHandler.OverlayStateChangedEvent += this.ParentWindow_OverlayStateChangedEvent;
			this.ParentWindow.mCommonHandler.MacroButtonVisibilityChangedEvent += this.ParentWindow_MacroButtonVisibilityChangedEvent;
			this.ParentWindow.mCommonHandler.OperationSyncButtonVisibilityChangedEvent += this.ParentWindow_OperationSyncButtonVisibilityChangedEvent;
			this.ParentWindow.mCommonHandler.ScreenRecorderStateTransitioningEvent += this.ParentWindow_ScreenRecordingInitingEvent;
			this.ParentWindow.mCommonHandler.OBSResponseTimeoutEvent += this.ParentWindow_OBSResponseTimeoutEvent;
			this.ParentWindow.mCommonHandler.BTvDownloaderMinimizedEvent += this.ParentWindow_BTvDownloaderMinimizedEvent;
			this.ParentWindow.mCommonHandler.GamepadButtonVisibilityChangedEvent += this.ParentWindow_GamepadButtonVisibilityChangedEvent;
			this.ParentWindow.mCommonHandler.VolumeChangedEvent += this.ParentWindow_VolumeChangedEvent;
			this.ParentWindow.mCommonHandler.VolumeMutedEvent += this.ParentWindow_VolumeMutedEvent;
			PromotionObject.AppSpecificRulesHandler = (EventHandler)Delegate.Combine(PromotionObject.AppSpecificRulesHandler, new EventHandler(this.PromotionUpdated));
			this.ParentWindow.mCommonHandler.GameGuideButtonVisibilityChangedEvent += this.ParentWindow_GameGuideButtonVisibilityChangedEvent;
			if (this.ParentWindow.mGuestBootCompleted)
			{
				this.ToggleBootCompletedState();
				return;
			}
			this.ParentWindow.GuestBootCompleted += this.ParentWindow_GuestBootCompletedEvent;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x000079AD File Offset: 0x00005BAD
		private void ParentWindow_GameGuideButtonVisibilityChangedEvent(bool visibility)
		{
			this.ChangeElementState("sidebar_gameguide", visibility);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x000079BB File Offset: 0x00005BBB
		private void PromotionUpdated(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.ToggleMacroAndSyncVisibility();
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x000079CD File Offset: 0x00005BCD
		public void UpdateMuteAllInstancesCheckbox()
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (RegistryManager.Instance.AreAllInstancesMuted)
				{
					this.mMuteInstancesCheckboxImage.ImageName = "bgpcheckbox_checked";
					return;
				}
				this.mMuteInstancesCheckboxImage.ImageName = "bgpcheckbox";
			}), new object[0]);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00031554 File Offset: 0x0002F754
		private void ParentWindow_VolumeMutedEvent(bool muted)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (muted)
				{
					this.mVolumeMuteUnmuteImage.ImageName = "sidebar_volume_muted_popup";
					this.UpdateImage("sidebar_volume", "sidebar_volume_muted");
				}
				else
				{
					this.mVolumeMuteUnmuteImage.ImageName = "sidebar_volume_popup";
					this.UpdateToDefaultImage("sidebar_volume");
				}
				this.UpdateMuteAllInstancesCheckbox();
			}), new object[0]);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00031598 File Offset: 0x0002F798
		private void ParentWindow_VolumeChangedEvent(int volumeLevel)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				this.mVolumeSlider.Value = (double)volumeLevel;
				this.mCurrentVolumeValue.Text = volumeLevel.ToString(CultureInfo.InvariantCulture);
			}), new object[0]);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x000079F2 File Offset: 0x00005BF2
		private void ParentWindow_GamepadButtonVisibilityChangedEvent(bool visibility)
		{
			this.ChangeElementState("sidebar_gamepad", visibility);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x000315DC File Offset: 0x0002F7DC
		private void ParentWindow_BTvDownloaderMinimizedEvent()
		{
			this.RecordScreenPopupHeader.Visibility = Visibility.Collapsed;
			this.RecordScreenPopupBody.Visibility = Visibility.Visible;
			this.RecordScreenPopupHyperlink.Visibility = Visibility.Collapsed;
			BlueStacksUIBinding.Bind(this.RecordScreenPopupBody, "STRING_DOWNLOAD_BACKGROUND", "");
			this.mRecordScreenPopup.StaysOpen = false;
			this.mRecordScreenPopup.IsOpen = true;
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00007A00 File Offset: 0x00005C00
		private void ParentWindow_OBSResponseTimeoutEvent()
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				SidebarElement elementFromTag = this.GetElementFromTag("sidebar_video_capture");
				elementFromTag.Image.IsImageToBeRotated = false;
				Sidebar.UpdateToDefaultImage(elementFromTag);
			}), new object[0]);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0003163C File Offset: 0x0002F83C
		private void ParentWindow_ScreenRecordingInitingEvent()
		{
			SidebarElement elementFromTag = this.GetElementFromTag("sidebar_video_capture");
			Sidebar.UpdateImage(elementFromTag, "sidebar_video_loading");
			elementFromTag.Image.Visibility = Visibility.Hidden;
			elementFromTag.Image.IsImageToBeRotated = true;
			elementFromTag.Image.Visibility = Visibility.Visible;
			this.RecordScreenPopupHyperlink.Visibility = Visibility.Collapsed;
			this.RecordScreenPopupBody.Visibility = Visibility.Collapsed;
			this.mRecordScreenClose.Visibility = Visibility.Collapsed;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00007A25 File Offset: 0x00005C25
		private void ParentWindow_OperationSyncButtonVisibilityChangedEvent(bool isVisible)
		{
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				return;
			}
			this.ToggleElementVisibilty("sidebar_operation", isVisible);
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x000316A8 File Offset: 0x0002F8A8
		private void ToggleElementVisibilty(SidebarElement ele, bool isVisible)
		{
			if (ele != null)
			{
				if (isVisible)
				{
					ele.Visibility = Visibility.Visible;
				}
				else
				{
					ele.Visibility = Visibility.Collapsed;
				}
				if (ele.IsInMainSidebar)
				{
					int num = this.mElementsStackPanel.Children.IndexOf(ele);
					int num2 = this.mListSidebarElements.IndexOf(ele);
					if (num != -1 && num != num2)
					{
						this.mElementsStackPanel.Children.RemoveAt(num);
						int count = this.mElementsStackPanel.Children.Count;
						if (num2 >= count)
						{
							ele.IsInMainSidebar = false;
						}
						else
						{
							this.mElementsStackPanel.Children.Insert(num2 + 1, ele);
						}
					}
				}
				this.FixMarginOfSurroundingElement(ele);
				this.UpdateTotalVisibleElementCount();
				this.ArrangeAllSidebarElements();
			}
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00031754 File Offset: 0x0002F954
		private SidebarElement GetPreviousVisibleSidebarElement(SidebarElement ele)
		{
			SidebarElement previousSidebarElement = this.GetPreviousSidebarElement(ele);
			if (previousSidebarElement.Visibility != Visibility.Visible)
			{
				return this.GetPreviousSidebarElement(previousSidebarElement);
			}
			return previousSidebarElement;
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0003177C File Offset: 0x0002F97C
		private SidebarElement GetPreviousSidebarElement(SidebarElement ele)
		{
			int num = this.mListSidebarElements.IndexOf(ele);
			if (num != 0)
			{
				return this.mListSidebarElements[num - 1];
			}
			return ele;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000317AC File Offset: 0x0002F9AC
		private void FixMarginOfSurroundingElement(SidebarElement currentElement)
		{
			if (currentElement != null && currentElement.Visibility == Visibility.Visible)
			{
				if (currentElement.IsLastElementOfGroup)
				{
					if (currentElement.IsCurrentLastElementOfGroup)
					{
						return;
					}
					currentElement.IsCurrentLastElementOfGroup = true;
					Sidebar.IncreaseElementBottomMarginIfLast(currentElement);
					SidebarElement previousVisibleSidebarElement = this.GetPreviousVisibleSidebarElement(currentElement);
					if (previousVisibleSidebarElement != currentElement)
					{
						previousVisibleSidebarElement.IsCurrentLastElementOfGroup = false;
						Sidebar.DecreaseElementBottomMargin(previousVisibleSidebarElement);
						Thickness margin = previousVisibleSidebarElement.Margin;
						margin.Bottom = 2.0;
						previousVisibleSidebarElement.Margin = margin;
						return;
					}
				}
			}
			else if (currentElement.IsCurrentLastElementOfGroup)
			{
				currentElement.IsCurrentLastElementOfGroup = false;
				SidebarElement previousVisibleSidebarElement2 = this.GetPreviousVisibleSidebarElement(currentElement);
				if (previousVisibleSidebarElement2 != currentElement)
				{
					previousVisibleSidebarElement2.IsCurrentLastElementOfGroup = true;
					Sidebar.IncreaseElementBottomMarginIfLast(previousVisibleSidebarElement2);
				}
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00031844 File Offset: 0x0002FA44
		private void ToggleElementVisibilty(string elementKey, bool isVisible)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				this.ToggleElementVisibilty(this.GetElementFromTag(elementKey), isVisible);
			}), new object[0]);
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00007A40 File Offset: 0x00005C40
		private void ParentWindow_MacroButtonVisibilityChangedEvent(bool isVisible)
		{
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				return;
			}
			this.ToggleElementVisibilty("sidebar_macro", isVisible);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00031890 File Offset: 0x0002FA90
		private void ParentWindow_OverlayStateChangedEvent(bool isEnabled)
		{
			SidebarElement elementFromTag = this.GetElementFromTag("sidebar_overlay");
			if (isEnabled)
			{
				Sidebar.UpdateToDefaultImage(elementFromTag);
				if (RegistryManager.Instance.TranslucentControlsTransparency == 0.0)
				{
					if (this.mLastSliderValue == 0.0)
					{
						RegistryManager.Instance.TranslucentControlsTransparency = 0.5;
						this.transSlider.Value = 0.5;
					}
					else
					{
						RegistryManager.Instance.TranslucentControlsTransparency = this.mLastSliderValue;
						this.transSlider.Value = this.mLastSliderValue;
					}
				}
			}
			else
			{
				Sidebar.UpdateImage(elementFromTag, "sidebar_overlay_inactive");
				double value = this.transSlider.Value;
				this.transSlider.Value = 0.0;
				this.mLastSliderValue = value;
			}
			KMManager.ShowOverlayWindow(this.ParentWindow, true, false);
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00007A5B File Offset: 0x00005C5B
		private void MSidebarPopup_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.mMoreElements.IsOpen)
			{
				this.mMoreElements.IsOpen = false;
			}
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00031968 File Offset: 0x0002FB68
		private void ParentWindow_ScreenRecordingStateChangedEvent(bool isRecording)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				SidebarElement elementFromTag = this.GetElementFromTag("sidebar_video_capture");
				elementFromTag.Image.IsImageToBeRotated = false;
				if (isRecording)
				{
					Sidebar.UpdateImage(elementFromTag, "sidebar_video_capture_active");
					this.ChangeElementState("sidebar_fullscreen", false);
					BlueStacksUIBinding.Bind(this.RecordScreenPopupHeader, "STRING_STOP_RECORDING", "");
					this.RecordScreenPopupHeader.Visibility = Visibility.Visible;
					this.RecordScreenPopupHyperlink.Visibility = Visibility.Collapsed;
					this.RecordScreenPopupBody.Visibility = Visibility.Collapsed;
					this.mRecordScreenClose.Visibility = Visibility.Collapsed;
				}
				else
				{
					Sidebar.UpdateToDefaultImage(elementFromTag);
					this.RecordScreenPopupBody.Visibility = Visibility.Visible;
					this.RecordScreenPopupHeader.Visibility = Visibility.Visible;
					BlueStacksUIBinding.Bind(this.RecordScreenPopupHeader, "STRING_RECORDING_SAVED", "");
					BlueStacksUIBinding.Bind(this.RecordScreenPopupBody, "STRING_CLICK_TO_SEE_VIDEO", "");
					this.RecordScreenPopupBody.Visibility = Visibility.Collapsed;
					this.RecordScreenPopupHyperlink.Visibility = Visibility.Visible;
					BlueStacksUIBinding.Bind(this.mRecorderClickLink, "STRING_CLICK_TO_SEE_VIDEO", "");
					this.RecordScreenPopupBody.Visibility = Visibility.Visible;
					this.mRecordScreenClose.Visibility = Visibility.Visible;
					if (this.ParentWindow.mIsWindowInFocus && elementFromTag.IsInMainSidebar)
					{
						this.mRecordScreenPopup.PlacementTarget = elementFromTag;
						this.mRecordScreenPopup.StaysOpen = false;
						this.mRecordScreenPopup.IsOpen = true;
					}
					if (RegistryManager.Instance.IsShowToastNotification)
					{
						this.ParentWindow.ShowGeneralToast(LocaleStrings.GetLocalizedString("STRING_RECORDING_SAVED", ""));
					}
					if (this.ParentWindow.mFrontendGrid.IsVisible)
					{
						this.ChangeElementState("sidebar_fullscreen", true);
					}
				}
				this.SetVideoRecordingTooltip(isRecording);
			}), new object[0]);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x000319AC File Offset: 0x0002FBAC
		internal void ShowScreenshotSavedPopup(string screenshotPath)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				SidebarElement elementFromTag = this.GetElementFromTag("sidebar_screenshot");
				this.SetSidebarElementTooltip(elementFromTag, "STRING_TOOLBAR_CAMERA");
				if (this.ParentWindow.mIsWindowInFocus && elementFromTag.IsInMainSidebar)
				{
					this.mScreenshotPopup.PlacementTarget = elementFromTag;
					this.mScreenshotPopup.StaysOpen = false;
					this.mScreenshotPopup.IsOpen = true;
					this.currentScreenshotSavedPath = screenshotPath;
				}
			}), new object[0]);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x000319F0 File Offset: 0x0002FBF0
		private void ParentWindow_FrontendGridVisibleChangedEvent(object sender, MainWindowEventArgs.FrontendGridVisibilityChangedEventArgs args)
		{
			this.ChangeElementState("sidebar_lock_cursor", args.IsVisible);
			if (!CommonHandlers.sIsRecordingVideo)
			{
				this.ChangeElementState("sidebar_fullscreen", args.IsVisible);
			}
			this.ChangeElementState("sidebar_toggle", args.IsVisible);
			this.ChangeElementState("sidebar_controls", args.IsVisible);
			this.ChangeElementState("sidebar_overlay", args.IsVisible);
			this.ChangeElementState("sidebar_back", args.IsVisible);
			this.ChangeElementState("sidebar_home", args.IsVisible);
			this.ChangeElementState("sidebar_screenshot", args.IsVisible);
			this.ChangeElementState("sidebar_video_capture", args.IsVisible);
			if (!args.IsVisible)
			{
				this.ChangeElementState("sidebar_gamepad", args.IsVisible);
				this.ChangeElementState("sidebar_gameguide", args.IsVisible);
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00031AC8 File Offset: 0x0002FCC8
		private void InitDefaultSettings()
		{
			if (this.ParentWindow.mIsFullScreen)
			{
				this.UpdateImage("sidebar_fullscreen", "sidebar_fullscreen_minimize");
			}
			if (!FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				this.ToggleElementVisibilty("sidebar_macro", false);
				this.ToggleElementVisibilty("sidebar_operation", false);
				if (RegistryManager.Instance.TranslucentControlsTransparency == 0.0)
				{
					this.UpdateImage("sidebar_overlay", "sidebar_overlay_inactive");
					this.mTranslucentControlsSliderButton.ImageName = "sidebar_overlay_inactive_popup";
				}
			}
			else
			{
				this.ToggleElementVisibilty("sidebar_overlay", false);
				this.ToggleElementVisibilty("sidebar_overlay_inactive", false);
			}
			this.SetupVolumeInitState();
			this.transSlider.Value = RegistryManager.Instance.TranslucentControlsTransparency;
			this.mOverlayPopUpMessage.Text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_ON_SCREEN_CONTROLS_BODY", ""), new object[] { this.ParentWindow.mCommonHandler.GetShortcutKeyFromName("STRING_TOGGLE_OVERLAY", false) });
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00031BC4 File Offset: 0x0002FDC4
		private void SetupVolumeInitState()
		{
			if (this.ParentWindow.EngineInstanceRegistry.IsMuted)
			{
				this.UpdateImage("sidebar_volume", "sidebar_volume_muted");
				this.mVolumeMuteUnmuteImage.ImageName = "sidebar_volume_muted_popup";
			}
			this.UpdateMuteAllInstancesCheckbox();
			this.mVolumeSlider.Value = (double)this.ParentWindow.Utils.CurrentVolumeLevel;
			this.mCurrentVolumeValue.Text = this.ParentWindow.Utils.CurrentVolumeLevel.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00007A76 File Offset: 0x00005C76
		internal void HideSideBarInFullscreen()
		{
			this.ParentWindow.mFullscreenSidebarPopupButton.IsOpen = false;
			this.ParentWindow.mFullscreenSidebarPopup.IsOpen = false;
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00031C50 File Offset: 0x0002FE50
		internal void ToggleSidebarVisibilityInFullscreen(bool isVisible)
		{
			if (isVisible)
			{
				this.ParentWindow.mFullscreenSidebarPopup.Height = this.ParentWindow.MainGrid.ActualHeight;
				this.ParentWindow.mFullscreenSidebarPopup.HorizontalOffset = this.ParentWindow.MainGrid.ActualWidth / 2.0;
				this.ParentWindow.mFullscreenSidebarPopupInnerGrid.Height = this.ParentWindow.MainGrid.ActualHeight;
				ClientStats.SendMiscellaneousStatsAsync("fullscreen", RegistryManager.Instance.UserGuid, "sideBarButton", "MouseClick", RegistryManager.Instance.ClientVersion, Oem.Instance.OEM, null, null, null);
			}
			else
			{
				this.mListPopups.All((CustomPopUp x) => x.IsOpen = false);
			}
			this.ParentWindow.mFullscreenSidebarPopup.IsOpen = isVisible;
			this.ParentWindow.mFullscreenSidebarPopupButton.IsOpen = false;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00031D54 File Offset: 0x0002FF54
		internal void ToggleSidebarButtonVisibilityInFullscreen(bool isVisible)
		{
			if (isVisible && !this.ParentWindow.mFullscreenTopbarPopup.IsOpen && !this.ParentWindow.mFullscreenSidebarPopup.IsOpen)
			{
				this.ParentWindow.mFullscreenSidebarPopupButtonInnerGrid.Height = this.ParentWindow.MainGrid.ActualHeight;
				this.ParentWindow.mFullscreenSidebarPopupButton.Height = this.ParentWindow.MainGrid.ActualHeight;
				this.ParentWindow.mFullscreenSidebarPopupButton.HorizontalOffset = this.ParentWindow.MainGrid.ActualWidth / 2.0;
				this.ParentWindow.mFullscreenSidebarPopupButton.IsOpen = true;
				return;
			}
			if (!isVisible)
			{
				this.mListPopups.All((CustomPopUp x) => x.IsOpen = false);
				this.ParentWindow.mFullscreenSidebarPopupButton.IsOpen = false;
			}
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00031E4C File Offset: 0x0003004C
		private void ParentWindow_FullScreenChangedEvent(object sender, MainWindowEventArgs.FullScreenChangedEventArgs args)
		{
			object obj = this.mSyncRoot;
			lock (obj)
			{
				this.mIsInFullscreenMode = args.IsFullscreen;
				this.SetupSidebarForFullscreen(this.mIsInFullscreenMode);
				if (this.mIsInFullscreenMode)
				{
					this.UpdateImage("sidebar_fullscreen", "sidebar_fullscreen_minimize");
				}
				else
				{
					this.UpdateImage("sidebar_fullscreen", "sidebar_fullscreen");
					this.ParentWindow.mFullscreenSidebarPopup.IsOpen = false;
					this.ParentWindow.mFullscreenSidebarPopupButton.IsOpen = false;
				}
				this.ArrangeAllSidebarElements();
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00031EEC File Offset: 0x000300EC
		private void SetupSidebarForFullscreen(bool isFullScreen)
		{
			if (isFullScreen)
			{
				if (this.ParentWindow.mMainWindowTopGrid.Children.Contains(this))
				{
					this.ParentWindow.mMainWindowTopGrid.Children.Remove(this);
					this.ParentWindow.mFullscreenSidebarPopupInnerGrid.Children.Add(this);
				}
				base.Visibility = Visibility.Visible;
				return;
			}
			if (this.ParentWindow.mFullscreenSidebarPopupInnerGrid.Children.Contains(this))
			{
				this.ParentWindow.mFullscreenSidebarPopupInnerGrid.Children.Remove(this);
				this.ParentWindow.mMainWindowTopGrid.Children.Add(this);
			}
			if (this.ParentWindow.EngineInstanceRegistry.IsSidebarVisible)
			{
				base.Visibility = Visibility.Visible;
				return;
			}
			base.Visibility = Visibility.Collapsed;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00007A9A File Offset: 0x00005C9A
		private void ParentWindow_CursorLockChangedEvent(object sender, MainWindowEventArgs.CursorLockChangedEventArgs args)
		{
			if (args.IsLocked)
			{
				this.UpdateImage("sidebar_lock_cursor", "sidebar_lock_cursor_active");
				return;
			}
			this.UpdateImage("sidebar_lock_cursor", "sidebar_lock_cursor");
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00007AC5 File Offset: 0x00005CC5
		private void ParentWindow_GuestBootCompletedEvent(object sender, EventArgs args)
		{
			this.ToggleBootCompletedState();
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00007ACD File Offset: 0x00005CCD
		private void ToggleBootCompletedState()
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				this.ChangeElementState("sidebar_stream_video", true);
				this.ChangeElementState("sidebar_volume", true);
				this.ChangeElementState("sidebar_macro", true);
				this.ChangeElementState("sidebar_operation", true);
				this.ChangeElementState("sidebar_location", true);
				this.ChangeElementState("sidebar_rotate", true);
			}), new object[0]);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00007AF2 File Offset: 0x00005CF2
		private static void ChangeElementState(SidebarElement ele, bool isEnabled)
		{
			if (ele != null)
			{
				ele.IsEnabled = isEnabled;
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00007AFE File Offset: 0x00005CFE
		private void ChangeElementState(string elementTag, bool isEnabled)
		{
			Sidebar.ChangeElementState(this.GetElementFromTag(elementTag), isEnabled);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00031FB0 File Offset: 0x000301B0
		private void Sidebar_Loaded(object sender, RoutedEventArgs e)
		{
			if (FeatureManager.Instance.IsCustomUIForDMM)
			{
				return;
			}
			if (!this.mIsLoadedOnce)
			{
				this.mIsLoadedOnce = true;
				this.BindEvents();
				this.SetPlacementTargets();
				this.InitDefaultSettings();
				this.mMacroBookmarkPopup.SetParentWindowAndBindEvents(this.ParentWindow);
				this.ParentWindow.mCommonHandler.ToggleMacroAndSyncVisibility();
			}
			this.ParentWindow.mCommonHandler.ClipMouseCursorHandler(false, false, "", "");
			this.SetVideoRecordingTooltipForNCSoft();
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00032030 File Offset: 0x00030230
		private void MMacroButtonAndPopup_MouseLeave(object sender, MouseEventArgs e)
		{
			if (this.mMacroButtonPopup.IsOpen)
			{
				if (this.mMacroBookmarkTimer == null)
				{
					this.mMacroBookmarkTimer = new DispatcherTimer
					{
						Interval = new TimeSpan(0, 0, 0, 0, 500)
					};
					this.mMacroBookmarkTimer.Tick += this.MMacroBookmarkTimer_Tick;
				}
				else
				{
					this.mMacroBookmarkTimer.Stop();
				}
				this.mMacroBookmarkTimer.Start();
			}
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x000320A0 File Offset: 0x000302A0
		private void MMacroBookmarkTimer_Tick(object sender, EventArgs e)
		{
			if (!this.mMacroButtonPopup.IsMouseOver && !this.GetElementFromTag("sidebar_macro").IsMouseOver)
			{
				this.mMacroButtonPopup.IsOpen = false;
				if (this.mIsInFullscreenMode && !base.IsMouseOver)
				{
					this.ToggleSidebarVisibilityInFullscreen(false);
				}
			}
			(sender as DispatcherTimer).Stop();
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x000320FC File Offset: 0x000302FC
		private void MacroButtonHandler(object sender, EventArgs e)
		{
			if (this.ParentWindow.mIsMacroRecorderActive)
			{
				this.ParentWindow.ShowToast(LocaleStrings.GetLocalizedString("STRING_STOP_RECORDING_FIRST", ""), "", "", false);
				return;
			}
			if (RegistryManager.Instance.BookmarkedScriptList.Length != 0 && !this.mMoreElements.IsOpen)
			{
				this.mMacroButtonPopup.IsOpen = true;
				return;
			}
			this.ParentWindow.mCommonHandler.ShowMacroRecorderWindow();
			this.mMacroButtonPopup.IsOpen = false;
			this.ToggleSidebarVisibilityInFullscreen(false);
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "MacroRecorder", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x000321C4 File Offset: 0x000303C4
		private void OperationSyncHandler(object sender, EventArgs e)
		{
			this.ParentWindow.ShowSynchronizerWindow();
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "OperationSync", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00007B0D File Offset: 0x00005D0D
		private void KeymapToggleHandler(object sender, EventArgs e)
		{
			this.KeyMapSwitchButtonHandler(sender as SidebarElement);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0003221C File Offset: 0x0003041C
		private void KeyMapControlsButton_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Right Click on keymap control UI button ");
			try
			{
				KMManager.sIsDeveloperModeOn = (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)) && (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt));
				KMManager.LoadIMActions(this.ParentWindow, this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName);
				KMManager.ShowAdvancedSettings(this.ParentWindow);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception on right click on keymap button: " + ex.ToString());
			}
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x000322BC File Offset: 0x000304BC
		internal void KeyMapSwitchButtonHandler(SidebarElement ele)
		{
			bool fromSideBar = true;
			if (ele == null)
			{
				ele = this.GetElementFromTag("sidebar_toggle");
				fromSideBar = false;
			}
			if (ele == null)
			{
				return;
			}
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (!KMManager.sIsComboRecordingOn)
				{
					if (string.Equals(ele.Image.ImageName, "sidebar_toggle_off", StringComparison.InvariantCulture))
					{
						Sidebar.UpdateToDefaultImage(ele);
						this.ParentWindow.mFrontendHandler.EnableKeyMapping(true);
						ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "ToggleKeymapOn", fromSideBar ? "MouseClick" : "Shortcut", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
						return;
					}
					Sidebar.UpdateImage(ele, "sidebar_toggle_off");
					this.ParentWindow.mFrontendHandler.EnableKeyMapping(false);
					ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "ToggleKeymapOff", fromSideBar ? "MouseClick" : "Shortcut", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
				}
			}), new object[0]);
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00032330 File Offset: 0x00030530
		private void SetPlacementTargets()
		{
			this.mChangeTransparencyPopup.PlacementTarget = this.GetElementFromTag("sidebar_overlay");
			this.mVolumeSliderPopup.PlacementTarget = this.GetElementFromTag("sidebar_volume");
			this.mOverlayTooltip.PlacementTarget = this.GetElementFromTag("sidebar_overlay");
			this.mRecordScreenPopup.PlacementTarget = this.GetElementFromTag("sidebar_video_capture");
			this.mScreenshotPopup.PlacementTarget = this.GetElementFromTag("sidebar_screenshot");
			this.mMacroButtonPopup.PlacementTarget = this.GetElementFromTag("sidebar_macro");
			this.mGameControlButtonPopup.PlacementTarget = this.GetElementFromTag("sidebar_controls");
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x000323D8 File Offset: 0x000305D8
		internal void InitElements()
		{
			SidebarConfig.sFilePath = global::System.IO.Path.Combine(RegistryStrings.GadgetDir, string.Format(CultureInfo.InvariantCulture, "SidebarConfig_{0}.json", new object[] { this.ParentWindow.mVmName }));
			foreach (List<string> list in SidebarConfig.Instance.GroupElements)
			{
				this.CreateAndAddElementsToStackPanel(list);
			}
			this.InitStaticElements();
			this.UpdateTotalVisibleElementCount();
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00032470 File Offset: 0x00030670
		private void UpdateTotalVisibleElementCount()
		{
			this.mTotalVisibleElements = this.mListSidebarElements.Where((SidebarElement item) => item.Visibility == Visibility.Visible).Count<SidebarElement>();
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				this.mTotalVisibleElements--;
				return;
			}
			this.mTotalVisibleElements -= 3;
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x000324DC File Offset: 0x000306DC
		private void InitStaticElements()
		{
			SidebarElement sidebarElement = this.CreateElement("sidebar_gameguide", "STRING_TOGGLE_KEYMAP_WINDOW", new EventHandler(this.OpenGameGuideButtonHandler));
			this.AddElement(sidebarElement, true);
			Sidebar.ChangeElementState(sidebarElement, false);
			if (!FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				sidebarElement = this.CreateElement("sidebar_settings", "STRING_SETTINGS", new EventHandler(this.GoSettingsHandler));
				this.AddElement(sidebarElement, true);
			}
			sidebarElement = this.CreateElement("sidebar_back", "STRING_BACK", new EventHandler(this.GoBackHandler));
			this.AddElement(sidebarElement, true);
			Sidebar.ChangeElementState(sidebarElement, false);
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00032574 File Offset: 0x00030774
		private void CreateAndAddElementsToStackPanel(List<string> ls)
		{
			SidebarElement sidebarElement = null;
			foreach (string text in ls)
			{
				bool found = true;
				switch (text)
				{
					case "sidebar_lock_cursor":
						sidebarElement = this.CreateElement("sidebar_lock_cursor", "STRING_TOGGLE_LOCK_CURSOR", new EventHandler(this.LockCursorHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_gamepad":
						sidebarElement = this.CreateElement("sidebar_gamepad", "STRING_GAMEPAD_CONTROLS", new EventHandler(this.GamepadControlsWindowHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_rotate":
						sidebarElement = this.CreateElement("sidebar_rotate", "STRING_ROTATE", new EventHandler(this.RotateHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_macro":
						sidebarElement = this.CreateElement("sidebar_macro", "STRING_MACRO_RECORDER", new EventHandler(this.MacroButtonHandler));
						sidebarElement.MouseLeave += this.MMacroButtonAndPopup_MouseLeave;
						this.AddElement(sidebarElement, false);
						break;
					case "sidebar_video_capture":
						sidebarElement = this.CreateElement("sidebar_video_capture", "STRING_RECORD_SCREEN", new EventHandler(this.ScreenRecorderButtonHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_shake":
						sidebarElement = this.CreateElement("sidebar_shake", "STRING_SHAKE", new EventHandler(this.ShakeHandler));
						this.AddElement(sidebarElement, false);
						break;
					case "sidebar_location":
						sidebarElement = this.CreateElement("sidebar_location", "STRING_SET_LOCATION", new EventHandler(this.LocationHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_screenshot":
						sidebarElement = this.CreateElement("sidebar_screenshot", "STRING_TOOLBAR_CAMERA", new EventHandler(this.ScreenshotHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_controls":
						sidebarElement = this.CreateElement("sidebar_controls", "STRING_CONTROLS_EDITOR", new EventHandler(this.GameControlButtonHandler));
						sidebarElement.PreviewMouseRightButtonUp += this.KeyMapControlsButton_PreviewMouseRightButtonUp;
						sidebarElement.MouseLeave += this.GameControlButtonPopup_MouseLeave;
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_stream_video":
						sidebarElement = this.CreateElement("sidebar_stream_video", "STRING_START_STREAMING", new EventHandler(this.StreamingHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_operation":
						sidebarElement = this.CreateElement("sidebar_operation", "STRING_SYNCHRONISER", new EventHandler(this.OperationSyncHandler));
						this.AddElement(sidebarElement, false);
						break;
					case "sidebar_media_folder":
						sidebarElement = this.CreateElement("sidebar_media_folder", "STRING_OPEN_MEDIA_FOLDER", new EventHandler(this.MediaFolderHandler));
						this.AddElement(sidebarElement, false);
						break;
					case "sidebar_fullscreen":
						sidebarElement = this.CreateElement("sidebar_fullscreen", "STRING_UPDATED_FULLSCREEN_BUTTON_TOOLTIP", new EventHandler(this.FullScreenHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_toggle":
						sidebarElement = this.CreateElement("sidebar_toggle", "STRING_TOGGLE_KEYMAPPING_STATE", new EventHandler(this.KeymapToggleHandler));
						this.AddElement(sidebarElement, false);
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_overlay":
						sidebarElement = this.CreateElement("sidebar_overlay", "STRING_TOGGLE_OVERLAY", new EventHandler(this.KeymappingControlsTransparencyButtonHandler));
						this.AddElement(sidebarElement, false);
						sidebarElement.MouseLeave += this.ChangeTransparencyPopup_MouseLeave;
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_volume":
						sidebarElement = this.CreateElement("sidebar_volume", "STRING_CHANGE_VOLUME", new EventHandler(this.VolumeButtonHandler));
						this.AddElement(sidebarElement, false);
						sidebarElement.MouseLeave += this.VolumeSliderPopup_MouseLeave;
						Sidebar.ChangeElementState(sidebarElement, false);
						break;
					case "sidebar_mm":
						sidebarElement = this.CreateElement("sidebar_mm", "STRING_TOGGLE_MULTIINSTANCE_WINDOW", new EventHandler(this.MIManagerHandler));
						this.AddElement(sidebarElement, false);
						break;
					default:
						found = false;
						Logger.Warning("Unhandled sidebar element found: {0}", new object[] { text });
						break;
				}

				if (found && text == ls.Last<string>())
				{
					sidebarElement.IsLastElementOfGroup = true;
					sidebarElement.IsCurrentLastElementOfGroup = true;
					Sidebar.IncreaseElementBottomMarginIfLast(sidebarElement);
				}
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00032BF8 File Offset: 0x00030DF8
		private void StreamingHandler(object sender, EventArgs e)
		{
			bool mIsStreaming = this.ParentWindow.mIsStreaming;
			NCSoftUtils.Instance.SendStreamingEvent(this.ParentWindow.mVmName, mIsStreaming ? "off" : "on");
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, mIsStreaming ? "StreamVideoOff" : "StreamVideoOn", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00032C80 File Offset: 0x00030E80
		private void GamepadControlsWindowHandler(object sender, EventArgs e)
		{
			if (!this.ParentWindow.mCommonHandler.ToggleGamepadAndKeyboardGuidance("gamepad"))
			{
				KMManager.HandleInputMapperWindow(this.ParentWindow, "gamepad");
			}
			string text = "sidebar";
			string userGuid = RegistryManager.Instance.UserGuid;
			string text2 = "GamePad";
			string text3 = "MouseClick";
			string clientVersion = RegistryManager.Instance.ClientVersion;
			string version = RegistryManager.Instance.Version;
			string oem = RegistryManager.Instance.Oem;
			AppTabButton selectedTab = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab;
			ClientStats.SendMiscellaneousStatsAsync(text, userGuid, text2, text3, clientVersion, version, oem, (selectedTab != null) ? selectedTab.PackageName : null, null);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00032D14 File Offset: 0x00030F14
		private void MediaFolderHandler(object sender, EventArgs e)
		{
			CommonHandlers.OpenMediaFolder();
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "MediaFolder", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00032D64 File Offset: 0x00030F64
		private void GoBackHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.BackButtonHandler(false);
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "Back", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00007B1B File Offset: 0x00005D1B
		private void GoHomeHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.HomeButtonHandler(true, false);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00032DC0 File Offset: 0x00030FC0
		private void GoSettingsHandler(object sender, EventArgs e)
		{
			string text = string.Empty;
			if (this.ParentWindow.StaticComponents.mSelectedTabButton.mTabType == TabType.AppTab && !PackageActivityNames.SystemApps.Contains(this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName))
			{
				text = "STRING_GAME_SETTINGS";
			}
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "Settings", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			this.ParentWindow.mCommonHandler.LaunchSettingsWindow(text);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00032E60 File Offset: 0x00031060
		private void MIManagerHandler(object sender, EventArgs e)
		{
			try
			{
				Process.Start(global::System.IO.Path.Combine(RegistryStrings.InstallDir, "HD-MultiInstanceManager.exe"), "-IsMIMLaunchedFromClient");
				ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "MultiInstance", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			}
			catch (Exception ex)
			{
				Logger.Error("Couldn't launch MI Manager. Ex: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00007B2F File Offset: 0x00005D2F
		private void RotateHandler(object sender, EventArgs e)
		{
			this.RotateButtonHandler("MouseClick");
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00032EF4 File Offset: 0x000310F4
		internal void RotateButtonHandler(string action)
		{
			this.mIsUIInPortraitModeBeforeChange = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.IsPortraitModeTab;
			this.ParentWindow.AppForcedOrientationDict[this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName] = !this.mIsUIInPortraitModeBeforeChange;
			this.ParentWindow.ChangeOrientationFromClient(!this.mIsUIInPortraitModeBeforeChange, true);
			string text = (this.mIsUIInPortraitModeBeforeChange ? "landscape" : "portrait");
			string text2 = "sidebar";
			string userGuid = RegistryManager.Instance.UserGuid;
			string text3 = "Rotate";
			string clientVersion = RegistryManager.Instance.ClientVersion;
			string version = RegistryManager.Instance.Version;
			string oem = RegistryManager.Instance.Oem;
			string text4 = text;
			AppTabButton selectedTab = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab;
			ClientStats.SendMiscellaneousStatsAsync(text2, userGuid, text3, action, clientVersion, version, oem, text4, (selectedTab != null) ? selectedTab.PackageName : null);
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00032FE0 File Offset: 0x000311E0
		private void ShakeHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.ShakeButtonHandler();
			string text = "sidebar";
			string userGuid = RegistryManager.Instance.UserGuid;
			string text2 = "Shake";
			string text3 = "MouseClick";
			string clientVersion = RegistryManager.Instance.ClientVersion;
			string version = RegistryManager.Instance.Version;
			string oem = RegistryManager.Instance.Oem;
			AppTabButton selectedTab = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab;
			ClientStats.SendMiscellaneousStatsAsync(text, userGuid, text2, text3, clientVersion, version, oem, (selectedTab != null) ? selectedTab.PackageName : null, null);
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0003305C File Offset: 0x0003125C
		private void LocationHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.LocationButtonHandler();
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "SetLocation", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00007B3C File Offset: 0x00005D3C
		private void LockCursorHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.ClipMouseCursorHandler(false, true, "MouseClick", "sidebar");
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00007B5A File Offset: 0x00005D5A
		private void ScreenshotHandler(object sender, EventArgs e)
		{
			ToolTipService.SetToolTip(sender as SidebarElement, null);
			this.mScreenshotPopup.IsOpen = false;
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				Thread.Sleep(100);
				this.ParentWindow.mCommonHandler.ScreenShotButtonHandler();
				ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "Screenshot", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			});
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x000330B8 File Offset: 0x000312B8
		private void VolumeButtonHandler(object sender, EventArgs e)
		{
			if (!this.GetElementFromTag("sidebar_volume").IsInMainSidebar)
			{
				this.mVolumeSliderPopup.StaysOpen = false;
			}
			else
			{
				this.mVolumeSliderPopup.StaysOpen = true;
			}
			if (this.mVolumeSliderPopup.IsOpen)
			{
				this.mVolumeSliderPopup.IsOpen = false;
				return;
			}
			this.mVolumeSliderPopup.IsOpen = true;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00007B86 File Offset: 0x00005D86
		private void FullScreenHandler(object sender, EventArgs e)
		{
			if (!this.ParentWindow.mStreamingModeEnabled)
			{
				this.ParentWindow.mCommonHandler.FullScreenButtonHandler("sidebar", "MouseClick");
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00033118 File Offset: 0x00031318
		internal SidebarElement GetElementFromTag(string tag)
		{
			if (this.mListSidebarElements.Count >= 1)
			{
				return this.mListSidebarElements.Where((SidebarElement item) => (string)item.Tag == tag).FirstOrDefault<SidebarElement>();
			}
			return null;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00007BAF File Offset: 0x00005DAF
		public void AddElement(SidebarElement ele, bool isStaticElement = false)
		{
			if (isStaticElement)
			{
				this.mStaticButtonsStackPanel.Children.Add(ele);
				return;
			}
			this.mElementsStackPanel.Children.Add(ele);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00007BD9 File Offset: 0x00005DD9
		public void UpdateToDefaultImage(string tag)
		{
			Sidebar.UpdateToDefaultImage(this.GetElementFromTag(tag));
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00007BE7 File Offset: 0x00005DE7
		public void UpdateImage(string tag, string newImage)
		{
			Sidebar.UpdateImage(this.GetElementFromTag(tag), newImage);
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00007BF6 File Offset: 0x00005DF6
		public static void UpdateToDefaultImage(SidebarElement ele)
		{
			if (ele != null)
			{
				ele.Image.ImageName = (string)ele.Tag;
			}
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00007C11 File Offset: 0x00005E11
		public static void UpdateImage(SidebarElement ele, string newImage)
		{
			if (ele != null)
			{
				ele.Image.ImageName = newImage;
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00033160 File Offset: 0x00031360
		private static void DecreaseElementBottomMargin(SidebarElement ele)
		{
			Thickness margin = ele.Margin;
			margin.Bottom = 2.0;
			ele.Margin = margin;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0003318C File Offset: 0x0003138C
		private static void IncreaseElementBottomMarginIfLast(SidebarElement ele)
		{
			if (ele.IsCurrentLastElementOfGroup)
			{
				Thickness margin = ele.Margin;
				margin.Bottom = 10.0;
				ele.Margin = margin;
			}
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x000331C0 File Offset: 0x000313C0
		private SidebarElement CreateElement(string imageName, string toolTipKey, EventHandler evt)
		{
			SidebarElement sidebarElement = new SidebarElement
			{
				Margin = new Thickness(0.0, 2.0, 0.0, 2.0),
				Visibility = Visibility.Visible,
				mSidebarElementTooltipKey = toolTipKey
			};
			sidebarElement.Image.ImageName = imageName;
			sidebarElement.Tag = imageName;
			sidebarElement.PreviewMouseLeftButtonUp += this.SidebarElement_PreviewMouseLeftButtonUp;
			sidebarElement.IsVisibleChanged += this.SidebarElement_IsVisibleChanged;
			this.SetSidebarElementTooltip(sidebarElement, toolTipKey);
			this.mDictActions.Add(sidebarElement, evt);
			this.mListSidebarElements.Add(sidebarElement);
			return sidebarElement;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0003326C File Offset: 0x0003146C
		internal void SetSidebarElementTooltip(SidebarElement ele, string toolTipKey)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				string text;
				if (ele.Tag.ToString() == "sidebar_volume")
				{
					text = Sidebar.GetTooltip(LocaleStrings.GetLocalizedString("STRING_INCREASE_VOLUME", ""), this.ParentWindow.mCommonHandler.GetShortcutKeyFromName("STRING_INCREASE_VOLUME", false), " ");
					text = text + "\n" + Sidebar.GetTooltip(LocaleStrings.GetLocalizedString("STRING_DECREASE_VOLUME", ""), this.ParentWindow.mCommonHandler.GetShortcutKeyFromName("STRING_DECREASE_VOLUME", false), " ");
					this.mVolumeMuteUnmuteImage.ToolTip = Sidebar.GetTooltip(LocaleStrings.GetLocalizedString("STRING_TOGGLE_MUTE_STATE", ""), this.ParentWindow.mCommonHandler.GetShortcutKeyFromName("STRING_TOGGLE_MUTE_STATE", false), "\n");
				}
				else
				{
					text = Sidebar.GetTooltip(LocaleStrings.GetLocalizedString(toolTipKey, ""), this.ParentWindow.mCommonHandler.GetShortcutKeyFromName(toolTipKey, false), "\n");
				}
				ele.ToolTip = new ToolTip
				{
					Content = text
				};
			}), new object[0]);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000332B8 File Offset: 0x000314B8
		private static string GetTooltip(string text, string shortcut, string delimiter = "\n")
		{
			if (!string.IsNullOrEmpty(shortcut))
			{
				return string.Format(CultureInfo.InvariantCulture, string.Concat(new string[] { text, delimiter, "(", shortcut, ")" }), new object[0]);
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return null;
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00033310 File Offset: 0x00031510
		private void SidebarElement_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (!this.mIsOneSidebarElementLoadedBinded && (bool)e.NewValue)
			{
				this.mIsOneSidebarElementLoadedBinded = true;
				SidebarElement sidebarElement = sender as SidebarElement;
				if (sidebarElement != null && this.mSidebarElementApproxHeight == 0.0)
				{
					int num = (int)sidebarElement.Height + 2 * (int)sidebarElement.Margin.Top;
					int num2 = this.mListSidebarElements.Where((SidebarElement item) => item.IsLastElementOfGroup).Count<SidebarElement>();
					int num3 = num * this.mElementsStackPanel.Children.Count + (num2 - 1) * 8;
					this.mSidebarElementApproxHeight = (double)(num3 / this.mElementsStackPanel.Children.Count + 2);
					Logger.Info("Aprrox: {0}", new object[] { this.mSidebarElementApproxHeight });
				}
			}
			this.UpdateTotalVisibleElementCount();
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00033404 File Offset: 0x00031604
		private void SidebarElement_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			SidebarElement sidebarElement = sender as SidebarElement;
			if (this.mDictActions.ContainsKey(sidebarElement))
			{
				EventHandler eventHandler = this.mDictActions[sidebarElement];
				if (eventHandler == null)
				{
					return;
				}
				eventHandler(sidebarElement, new EventArgs());
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00007C22 File Offset: 0x00005E22
		private void MSidebar_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.ArrangeAllSidebarElements();
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00033444 File Offset: 0x00031644
		internal void ArrangeAllSidebarElements()
		{
			try
			{
				if (base.Visibility == Visibility.Visible)
				{
					int num = Math.Min((int)(Math.Max(0.0, base.ActualHeight - this.mBottomGrid.ActualHeight - 54.0) / this.mSidebarElementApproxHeight), this.mTotalVisibleElements);
					List<SidebarElement> list = (from item in this.mElementsStackPanel.Children.OfType<SidebarElement>()
						where item.Visibility == Visibility.Visible
						select item).ToList<SidebarElement>();
					int count = list.Count;
					if (count > num)
					{
						int num2 = count - num;
						for (int i = 1; i <= num2; i++)
						{
							SidebarElement sidebarElement = list[count - i];
							this.mElementsStackPanel.Children.Remove(sidebarElement);
							sidebarElement.IsInMainSidebar = false;
						}
					}
					else if (count < num)
					{
						int num3 = num - count;
						SidebarElement[] array = this.mListSidebarElements.Where((SidebarElement item) => !item.IsInMainSidebar).ToArray<SidebarElement>();
						for (int j = 0; j < num3; j++)
						{
							if (array.Length > j)
							{
								SidebarElement sidebarElement2 = array[j];
								sidebarElement2.IsInMainSidebar = true;
								this.AddToVisibleElementsPanel(sidebarElement2);
							}
						}
					}
					if (this.mListSidebarElements.Any((SidebarElement x) => !x.IsInMainSidebar))
					{
						this.mMoreButton.Visibility = Visibility.Visible;
					}
					else
					{
						this.mMoreButton.Visibility = Visibility.Collapsed;
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Warning("XXX SR: An error occured while rearranging elements. Ex: {0}", new object[] { ex });
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00033604 File Offset: 0x00031804
		private void AddToVisibleElementsPanel(SidebarElement ele)
		{
			StackPanel stackPanel = ele.Parent as StackPanel;
			if (stackPanel != null)
			{
				stackPanel.Children.Remove(ele);
			}
			this.mElementsStackPanel.Children.Add(ele);
			Sidebar.IncreaseElementBottomMarginIfLast(ele);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00007C2A File Offset: 0x00005E2A
		public void SetHeight()
		{
			base.Height = this.ParentWindow.mContentGrid.ActualHeight;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00033644 File Offset: 0x00031844
		private void MMoreElements_Opened(object sender, EventArgs e)
		{
			this.SidebarPopupContentClear();
			this.mSidebarPopup.InitAllElements(this.mListSidebarElements.Where((SidebarElement x) => !x.IsInMainSidebar));
			Sidebar.UpdateImage(this.mMoreButton, "sidebar_options_open");
			BlueStacksUIBinding.Bind(this.mMoreButton, "STRING_CLOSE");
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00007C42 File Offset: 0x00005E42
		private void MMoreElements_Closed(object sender, EventArgs e)
		{
			this.SidebarPopupContentClear();
			Sidebar.UpdateImage(this.mMoreButton, "sidebar_options_close");
			BlueStacksUIBinding.Bind(this.mMoreButton, "STRING_MORE_BUTTON");
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x000336AC File Offset: 0x000318AC
		private void SidebarPopupContentClear()
		{
			foreach (object obj in this.mSidebarPopup.mMainStackPanel.Children)
			{
				((StackPanel)obj).Children.Clear();
			}
			this.mSidebarPopup.mMainStackPanel.Children.Clear();
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void MSidebarPopup_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00007C73 File Offset: 0x00005E73
		private void MMoreButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mMoreElements.IsOpen = !this.mMoreElements.IsOpen;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00033728 File Offset: 0x00031928
		private void MMoreButton_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.mMoreButton.IsMouseOver)
			{
				if (this.mListPopups.All((CustomPopUp x) => !x.IsMouseOver) && this.mMoreElements.IsOpen)
				{
					if (this.mSidebarPopupTimer == null)
					{
						this.mSidebarPopupTimer = new DispatcherTimer
						{
							Interval = new TimeSpan(0, 0, 0, 0, 500)
						};
						this.mSidebarPopupTimer.Tick += this.SidebarPopupTimer_Tick;
					}
					else
					{
						this.mSidebarPopupTimer.Stop();
					}
					this.mSidebarPopupTimer.Start();
				}
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x000337D4 File Offset: 0x000319D4
		private void SidebarPopupTimer_Tick(object sender, EventArgs e)
		{
			if (!this.mMoreButton.IsMouseOver)
			{
				if (this.mListPopups.All((CustomPopUp x) => !x.IsMouseOver))
				{
					this.mListPopups.Select(delegate(CustomPopUp c)
					{
						c.IsOpen = false;
						return c;
					}).ToList<CustomPopUp>();
					if (this.mIsInFullscreenMode && !base.IsMouseOver)
					{
						this.ToggleSidebarVisibilityInFullscreen(false);
					}
				}
			}
			(sender as DispatcherTimer).Stop();
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void ClosePopup_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0003386C File Offset: 0x00031A6C
		private void mTranslucentControlsSliderButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.transSlider.Value == 0.0)
			{
				this.transSlider.Value = this.mLastSliderValue;
				this.mTranslucentControlsSliderButton.ImageName = "sidebar_overlay_popup";
				return;
			}
			double value = this.transSlider.Value;
			this.transSlider.Value = 0.0;
			this.mLastSliderValue = value;
			this.mTranslucentControlsSliderButton.ImageName = "sidebar_overlay_inactive_popup";
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x000338E8 File Offset: 0x00031AE8
		private void TransparencySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			KMManager.ChangeTransparency(this.ParentWindow, this.transSlider.Value);
			if (this.transSlider.Value == 0.0)
			{
				this.mTranslucentControlsSliderButton.ImageName = "sidebar_overlay_inactive_popup";
				if (!RegistryManager.Instance.ShowKeyControlsOverlay)
				{
					KMManager.ShowOverlayWindow(this.ParentWindow, false, false);
				}
				this.ParentWindow_OverlayStateChangedEvent(false);
			}
			else
			{
				this.mTranslucentControlsSliderButton.ImageName = "sidebar_overlay_popup";
				KMManager.ShowOverlayWindow(this.ParentWindow, true, false);
				this.ParentWindow_OverlayStateChangedEvent(true);
			}
			this.mLastSliderValue = this.transSlider.Value;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00007C8E File Offset: 0x00005E8E
		private void OverlayTooltipCPB_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mOverlayTooltip.IsOpen = false;
			this.mIsOverlayTooltipClosed = true;
			e.Handled = true;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00033988 File Offset: 0x00031B88
		private void OverlayDoNotShowCheckbox_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (string.Equals(this.mOverlayDoNotShowCheckboxImage.ImageName, "bgpcheckbox", StringComparison.InvariantCulture))
			{
				this.mOverlayDoNotShowCheckboxImage.ImageName = "bgpcheckbox_checked";
				RegistryManager.Instance.OverlayAvailablePromptEnabled = false;
			}
			else
			{
				this.mOverlayDoNotShowCheckboxImage.ImageName = "bgpcheckbox";
				RegistryManager.Instance.OverlayAvailablePromptEnabled = true;
			}
			e.Handled = true;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00007CAA File Offset: 0x00005EAA
		private void ScreenRecorderButtonHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.DownloadAndLaunchRecording("sidebar", "MouseClick");
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00007CC6 File Offset: 0x00005EC6
		private void RecordScreenPopupClose_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mRecordScreenPopup.IsOpen = false;
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x000339EC File Offset: 0x00031BEC
		private void RecordScreenPopup_Closed(object sender, EventArgs e)
		{
			if (CommonHandlers.sIsRecordingVideo)
			{
				BlueStacksUIBinding.Bind(this.RecordScreenPopupHeader, "STRING_STOP_RECORDING", "");
				this.RecordScreenPopupHeader.Visibility = Visibility.Visible;
				this.RecordScreenPopupBody.Visibility = Visibility.Collapsed;
				this.mRecordScreenClose.Visibility = Visibility.Collapsed;
			}
			else
			{
				BlueStacksUIBinding.Bind(this.RecordScreenPopupHeader, "STRING_RECORD_SCREEN", "");
				BlueStacksUIBinding.Bind(this.RecordScreenPopupBody, "STRING_RECORD_SCREEN_PLAYING", "");
				this.RecordScreenPopupHeader.Visibility = Visibility.Visible;
				this.RecordScreenPopupBody.Visibility = Visibility.Visible;
				this.mRecordScreenClose.Visibility = Visibility.Collapsed;
			}
			this.mRecordScreenPopup.StaysOpen = true;
			this.RecordScreenPopupHyperlink.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00033AA4 File Offset: 0x00031CA4
		private void KeymappingControlsTransparencyButtonHandler(object sender, EventArgs e)
		{
			RegistryManager.Instance.ShowKeyControlsOverlay = true;
			RegistryManager.Instance.OverlayAvailablePromptEnabled = false;
			KMManager.ShowOverlayWindow(this.ParentWindow, true, false);
			if (!this.GetElementFromTag("sidebar_overlay").IsInMainSidebar)
			{
				this.mChangeTransparencyPopup.StaysOpen = false;
			}
			else
			{
				this.mChangeTransparencyPopup.StaysOpen = true;
			}
			this.mChangeTransparencyPopup.IsOpen = true;
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "Overlay", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00007CD4 File Offset: 0x00005ED4
		private void RecordScreenPopupHyperlink_Click(object sender, RoutedEventArgs e)
		{
			CommonHandlers.OpenMediaFolderWithFileSelected(CommonHandlers.mSavedVideoRecordingFilePath);
			this.mRecordScreenPopup.IsOpen = false;
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00033B4C File Offset: 0x00031D4C
		private void RecordScreenClose_IsVisibleChanged(object _, DependencyPropertyChangedEventArgs e)
		{
			if ((bool)e.NewValue)
			{
				this.RecordScreenPopupHeader.Margin = new Thickness(0.0, 0.0, 20.0, 0.0);
				return;
			}
			this.RecordScreenPopupHeader.Margin = new Thickness(0.0);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00033BB8 File Offset: 0x00031DB8
		internal void SidebarVisiblityChanged(Visibility currentVisibility)
		{
			if (!this.mIsInFullscreenMode && base.IsLoaded)
			{
				if (currentVisibility == Visibility.Visible)
				{
					this.ParentWindow.ParentWindowWidthDiff = 62;
					this.ParentWindow.Width = this.ParentWindow.ActualWidth + base.Width;
					this.ArrangeAllSidebarElements();
				}
				else
				{
					this.ParentWindow.ParentWindowWidthDiff = 2;
					this.ParentWindow.Width = Math.Max(this.ParentWindow.ActualWidth - base.Width, this.ParentWindow.MinWidth);
				}
				this.ParentWindow.HandleDisplaySettingsChanged();
				this.ParentWindow.Height = this.ParentWindow.GetHeightFromWidth(this.ParentWindow.Width, false, false);
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00007CEC File Offset: 0x00005EEC
		private void MMacroButtonPopup_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mMacroButtonPopup.IsOpen = true;
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00033C78 File Offset: 0x00031E78
		internal void ShowOverlayTooltip(bool isShow, bool force = false)
		{
			if (this.GetElementFromTag("sidebar_overlay") == null || !RegistryManager.Instance.OverlayAvailablePromptEnabled)
			{
				return;
			}
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (isShow)
				{
					this.mIsPendingShowOverlayTooltip = true;
					this.ActualOverlayTooltip(force);
					return;
				}
				this.mOverlayTooltip.IsOpen = false;
			}), new object[0]);
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00033CD8 File Offset: 0x00031ED8
		private void ActualOverlayTooltip(bool force = false)
		{
			if (RegistryManager.Instance.OverlayAvailablePromptEnabled && !this.mIsOverlayTooltipClosed && this.mIsPendingShowOverlayTooltip && (!RegistryManager.Instance.IsAutoShowGuidance || Array.Exists<string>(RegistryManager.Instance.DisabledGuidancePackages, (string element) => element == this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName) || force) && !this.mIsInFullscreenMode && !FeatureManager.Instance.IsCustomUIForNCSoft && base.Visibility == Visibility.Visible)
			{
				this.mIsPendingShowOverlayTooltip = false;
				this.mOverlayTooltip.IsOpen = true;
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00033D60 File Offset: 0x00031F60
		private void ActualKeymapPopup()
		{
			if (!RegistryManager.Instance.OverlayAvailablePromptEnabled || this.mIsOverlayTooltipClosed)
			{
				string packageName = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName;
				if (!AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName].ContainsKey(packageName))
				{
					AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][packageName] = new AppSettings();
				}
				if (AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][packageName].IsKeymappingTooltipShown)
				{
					return;
				}
				AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][packageName].IsKeymappingTooltipShown = true;
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00033E34 File Offset: 0x00032034
		internal void ShowKeyMapPopup(bool isShow)
		{
			if (this.GetElementFromTag("sidebar_controls") == null)
			{
				return;
			}
			if (isShow)
			{
				if (!Array.Exists<string>(RegistryManager.Instance.DisabledGuidancePackages, (string element) => element == this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName) && RegistryManager.Instance.IsAutoShowGuidance)
				{
					KMManager.HandleInputMapperWindow(this.ParentWindow, "");
					return;
				}
				this.ActualKeymapPopup();
			}
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00033E94 File Offset: 0x00032094
		private void OpenMacroGridPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.ShowMacroRecorderWindow();
			this.mMacroButtonPopup.IsOpen = false;
			this.ToggleSidebarVisibilityInFullscreen(false);
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "MacroRecorder", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, "MacroBookmarkPopup", null);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00007CFA File Offset: 0x00005EFA
		private void OpenMacroGridMouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00007D11 File Offset: 0x00005F11
		private void OpenMacroGridMouseLeave(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "SidebarBackground");
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00033F08 File Offset: 0x00032108
		private void VolumeImage_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.MuteUnmuteButtonHanlder();
			if (this.ParentWindow.EngineInstanceRegistry.IsMuted)
			{
				ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "VolumeOn", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
				return;
			}
			ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "VolumeOff", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00033FB4 File Offset: 0x000321B4
		private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			this.mCurrentVolumeValue.Text = Math.Round(e.NewValue).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00033FE4 File Offset: 0x000321E4
		private void VolumeSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			int num = Convert.ToInt32(this.mVolumeSlider.Value);
			this.ParentWindow.Utils.SetVolumeInFrontendAsync(num);
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00034014 File Offset: 0x00032214
		private void MuteInstancesCheckboxImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.mMuteInstancesCheckboxImage.ImageName.Equals("bgpcheckbox", StringComparison.OrdinalIgnoreCase))
			{
				this.mMuteInstancesCheckboxImage.ImageName = "bgpcheckbox_checked";
				RegistryManager.Instance.AreAllInstancesMuted = true;
				this.SendMuteUnmuteRequestToAllInstances(true);
				ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "VolumeOffAll", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			}
			else
			{
				this.mMuteInstancesCheckboxImage.ImageName = "bgpcheckbox";
				RegistryManager.Instance.AreAllInstancesMuted = false;
				this.SendMuteUnmuteRequestToAllInstances(false);
				ClientStats.SendMiscellaneousStatsAsync("sidebar", RegistryManager.Instance.UserGuid, "VolumeOnAll", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			}
			e.Handled = true;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00034104 File Offset: 0x00032304
		private void SendMuteUnmuteRequestToAllInstances(bool isMute)
		{
			foreach (string text in RegistryManager.Instance.VmList)
			{
				if (isMute)
				{
					if (BlueStacksUIUtils.DictWindows.Keys.Contains(text))
					{
						BlueStacksUIUtils.DictWindows[text].Utils.MuteApplication(true);
					}
				}
				else if (BlueStacksUIUtils.DictWindows.Keys.Contains(text))
				{
					BlueStacksUIUtils.DictWindows[text].Utils.UnmuteApplication(true);
				}
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00034184 File Offset: 0x00032384
		private void ChangeTransparencyPopup_MouseLeave(object sender, MouseEventArgs e)
		{
			if (this.mChangeTransparencyPopup.IsOpen)
			{
				if (this.mChangeTransparencyPopupTimer == null)
				{
					this.mChangeTransparencyPopupTimer = new DispatcherTimer
					{
						Interval = new TimeSpan(0, 0, 0, 0, 500)
					};
					this.mChangeTransparencyPopupTimer.Tick += this.ChangeTransparencyPopupTimer_Tick;
				}
				else
				{
					this.mChangeTransparencyPopupTimer.Stop();
				}
				this.mChangeTransparencyPopupTimer.Start();
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x000341F4 File Offset: 0x000323F4
		private void ChangeTransparencyPopupTimer_Tick(object sender, EventArgs e)
		{
			if (!this.mChangeTransparencyPopup.IsMouseOver && !this.GetElementFromTag("sidebar_overlay").IsMouseOver)
			{
				this.mChangeTransparencyPopup.IsOpen = false;
				if (this.mIsInFullscreenMode && !base.IsMouseOver)
				{
					this.ToggleSidebarVisibilityInFullscreen(false);
				}
			}
			(sender as DispatcherTimer).Stop();
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00007D28 File Offset: 0x00005F28
		private void ChangeTransparencyPopup_MouseEnter(object sender, MouseEventArgs e)
		{
			if (!this.GetElementFromTag("sidebar_overlay").IsInMainSidebar)
			{
				this.mChangeTransparencyPopup.StaysOpen = false;
			}
			else
			{
				this.mChangeTransparencyPopup.StaysOpen = true;
			}
			this.mChangeTransparencyPopup.IsOpen = true;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00007D62 File Offset: 0x00005F62
		private void VolumeSliderPopup_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mVolumeSliderPopup.IsOpen = true;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00034250 File Offset: 0x00032450
		private void VolumeSliderPopup_MouseLeave(object sender, MouseEventArgs e)
		{
			if (this.mVolumeSliderPopup.IsOpen)
			{
				if (this.mVolumeSliderPopupTimer == null)
				{
					this.mVolumeSliderPopupTimer = new DispatcherTimer
					{
						Interval = new TimeSpan(0, 0, 1)
					};
					this.mVolumeSliderPopupTimer.Tick += this.VolumeSliderPopupTimer_Tick;
				}
				else
				{
					this.mVolumeSliderPopupTimer.Stop();
				}
				this.mVolumeSliderPopupTimer.Start();
			}
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x000342BC File Offset: 0x000324BC
		internal void VolumeSliderPopupTimer_Tick(object sender, EventArgs e)
		{
			if (!this.mVolumeSliderPopup.IsMouseOver && !this.GetElementFromTag("sidebar_volume").IsMouseOver)
			{
				this.mVolumeSliderPopup.IsOpen = false;
				if (this.mIsInFullscreenMode && !base.IsMouseOver)
				{
					this.ToggleSidebarVisibilityInFullscreen(false);
				}
			}
			(sender as DispatcherTimer).Stop();
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00007D70 File Offset: 0x00005F70
		private void ScreenshotPopupClose_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mScreenshotPopup.IsOpen = false;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00007D7E File Offset: 0x00005F7E
		private void ScreenshotPopupHyperlink_Click(object sender, RoutedEventArgs e)
		{
			CommonHandlers.OpenMediaFolderWithFileSelected(this.currentScreenshotSavedPath);
			this.mScreenshotPopup.IsOpen = false;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00007D97 File Offset: 0x00005F97
		private void GameControlButtonPopup_MouseEnter(object sender, MouseEventArgs e)
		{
			if (!this.GetElementFromTag("sidebar_controls").IsInMainSidebar)
			{
				this.mGameControlButtonPopup.StaysOpen = false;
			}
			else
			{
				this.mGameControlButtonPopup.StaysOpen = true;
			}
			this.mGameControlButtonPopup.IsOpen = true;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00034318 File Offset: 0x00032518
		private void GameControlButtonPopup_MouseLeave(object sender, MouseEventArgs e)
		{
			if (this.mGameControlButtonPopup.IsOpen)
			{
				if (this.mGameControlBookmarkTimer == null)
				{
					this.mGameControlBookmarkTimer = new DispatcherTimer
					{
						Interval = new TimeSpan(0, 0, 0, 0, 500)
					};
					this.mGameControlBookmarkTimer.Tick += this.GameControlBookmarkTimer_Tick;
				}
				else
				{
					this.mGameControlBookmarkTimer.Stop();
				}
				this.mGameControlBookmarkTimer.Start();
			}
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00034388 File Offset: 0x00032588
		private void GameControlBookmarkTimer_Tick(object sender, EventArgs e)
		{
			if (!this.mGameControlButtonPopup.IsMouseOver && !this.GetElementFromTag("sidebar_controls").IsMouseOver)
			{
				this.mGameControlButtonPopup.IsOpen = false;
				if (this.ParentWindow.mIsFullScreen)
				{
					this.ToggleSidebarVisibilityInFullscreen(false);
				}
			}
			(sender as DispatcherTimer).Stop();
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x000343E0 File Offset: 0x000325E0
		private void GameControlButtonHandler(object sender, EventArgs e)
		{
			bool flag = true;
			this.mBookmarkedSchemesStackPanel.Children.Clear();
			foreach (IMControlScheme imcontrolScheme in this.ParentWindow.SelectedConfig.ControlSchemes)
			{
				if (imcontrolScheme.IsBookMarked)
				{
					SchemeBookmarkControl schemeBookmarkControl = new SchemeBookmarkControl(imcontrolScheme, this.ParentWindow);
					this.mBookmarkedSchemesStackPanel.Children.Add(schemeBookmarkControl);
					flag = false;
				}
			}
			if (!flag)
			{
				if (KMManager.sGuidanceWindow != null && !KMManager.sGuidanceWindow.IsClosed)
				{
					KMManager.sGuidanceWindow.Close();
				}
				if (!this.GetElementFromTag("sidebar_controls").IsInMainSidebar)
				{
					this.mGameControlButtonPopup.StaysOpen = false;
				}
				else
				{
					this.mGameControlButtonPopup.StaysOpen = true;
				}
				this.mGameControlButtonPopup.IsOpen = true;
				return;
			}
			this.ParentWindow.mCommonHandler.KeyMapButtonHandler("MouseClick", "sidebar");
			this.mGameControlButtonPopup.IsOpen = false;
			this.ToggleSidebarVisibilityInFullscreen(false);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00007DD1 File Offset: 0x00005FD1
		private void OpenGameControlPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.KeyMapButtonHandler("MouseClick", "sidebar");
			this.mGameControlButtonPopup.IsOpen = false;
			this.ToggleSidebarVisibilityInFullscreen(false);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x00007CFA File Offset: 0x00005EFA
		private void OpenGameControlMouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00007E00 File Offset: 0x00006000
		private void OpenGameControlMouseLeave(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ComboBoxBackgroundColor");
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x000344F8 File Offset: 0x000326F8
		internal void ChangeVideoRecordingImage(string imageName)
		{
			SidebarElement elementFromTag = this.GetElementFromTag("sidebar_video_capture");
			if (elementFromTag != null)
			{
				elementFromTag.Image.IsImageToBeRotated = false;
				Sidebar.UpdateImage(elementFromTag, imageName);
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00034528 File Offset: 0x00032728
		private void SetVideoRecordingTooltipForNCSoft()
		{
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				SidebarElement elementFromTag = this.GetElementFromTag("sidebar_video_capture");
				if (elementFromTag != null)
				{
					ToolTip toolTip = elementFromTag.ToolTip as ToolTip;
					toolTip.Content = Convert.ToString(toolTip.Content, CultureInfo.InvariantCulture).Replace(LocaleStrings.GetLocalizedString("STRING_RECORD_SCREEN", ""), LocaleStrings.GetLocalizedString("STRING_RECORD_SCREEN_WITHOUT_BETA", ""));
				}
			}
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00034594 File Offset: 0x00032794
		internal void SetVideoRecordingTooltip(bool isRecording)
		{
			SidebarElement elementFromTag = this.GetElementFromTag("sidebar_video_capture");
			if (elementFromTag != null)
			{
				ToolTip toolTip = elementFromTag.ToolTip as ToolTip;
				if (isRecording)
				{
					if (FeatureManager.Instance.IsCustomUIForNCSoft)
					{
						toolTip.Content = Convert.ToString(toolTip.Content, CultureInfo.InvariantCulture).Replace(LocaleStrings.GetLocalizedString("STRING_RECORD_SCREEN_WITHOUT_BETA", ""), LocaleStrings.GetLocalizedString("STRING_STOP_RECORDING", ""));
						return;
					}
					toolTip.Content = Convert.ToString(toolTip.Content, CultureInfo.InvariantCulture).Replace(LocaleStrings.GetLocalizedString("STRING_RECORD_SCREEN", ""), LocaleStrings.GetLocalizedString("STRING_STOP_RECORDING", ""));
					return;
				}
				else
				{
					if (FeatureManager.Instance.IsCustomUIForNCSoft)
					{
						toolTip.Content = Convert.ToString(toolTip.Content, CultureInfo.InvariantCulture).Replace(LocaleStrings.GetLocalizedString("STRING_STOP_RECORDING", ""), LocaleStrings.GetLocalizedString("STRING_RECORD_SCREEN_WITHOUT_BETA", ""));
						return;
					}
					toolTip.Content = Convert.ToString(toolTip.Content, CultureInfo.InvariantCulture).Replace(LocaleStrings.GetLocalizedString("STRING_STOP_RECORDING", ""), LocaleStrings.GetLocalizedString("STRING_RECORD_SCREEN", ""));
				}
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00007E17 File Offset: 0x00006017
		private void VolumeSliderPopup_Closed(object sender, EventArgs e)
		{
			if (!this.GetElementFromTag("sidebar_volume").IsInMainSidebar)
			{
				this.MMoreButton_MouseLeave(null, null);
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00007E33 File Offset: 0x00006033
		private void GameControlButtonPopup_Closed(object sender, EventArgs e)
		{
			if (!this.GetElementFromTag("sidebar_controls").IsInMainSidebar)
			{
				this.MMoreButton_MouseLeave(null, null);
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00007E4F File Offset: 0x0000604F
		private void ChangeTransparencyPopup_Closed(object sender, EventArgs e)
		{
			if (!this.GetElementFromTag("sidebar_overlay").IsInMainSidebar)
			{
				this.MMoreButton_MouseLeave(null, null);
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00007E6B File Offset: 0x0000606B
		private void OpenGameGuideButtonHandler(object sender, EventArgs e)
		{
			this.ParentWindow.mCommonHandler.GameGuideButtonHandler("MouseClick", "sidebar");
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x000346C4 File Offset: 0x000328C4
		public OnBoardingPopupWindow FullscreenOnboardingBlurb()
		{
			if (this.ParentWindow.mSidebar.Visibility == Visibility.Collapsed || string.IsNullOrEmpty(this.ParentWindow.mCommonHandler.GetShortcutKeyFromName("STRING_UPDATED_FULLSCREEN_BUTTON_TOOLTIP", false)))
			{
				return null;
			}
			SidebarElement sidebarElement = (from SidebarElement s in this.ParentWindow.mSidebar.mElementsStackPanel.Children
				where s.Image.ImageName == "sidebar_fullscreen"
				select s).FirstOrDefault<SidebarElement>();
			if (sidebarElement == null)
			{
				return null;
			}
			OnBoardingPopupWindow onBoardingPopupWindow = new OnBoardingPopupWindow(this.ParentWindow, this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName)
			{
				Owner = this.ParentWindow,
				PlacementTarget = sidebarElement,
				Title = "FullScreenBlurb",
				LeftMargin = 310,
				TopMargin = 45,
				IsBlurbRelatedToGuidance = false,
				HeaderContent = LocaleStrings.GetLocalizedString("STRING_PLAY_BIGGER_HEADER", "")
			};
			onBoardingPopupWindow.bodyTextBlock.Visibility = Visibility.Collapsed;
			onBoardingPopupWindow.bodyContentBlurbControl.Visibility = Visibility.Visible;
			onBoardingPopupWindow.bodyContentBlurbControl.FirstMessage.Text = LocaleStrings.GetLocalizedString("STRING_PLAY_BIGGER_MESSAGE", "");
			onBoardingPopupWindow.bodyContentBlurbControl.KeyMessage.Text = this.ParentWindow.mCommonHandler.GetShortcutKeyFromName("STRING_UPDATED_FULLSCREEN_BUTTON_TOOLTIP", false);
			onBoardingPopupWindow.bodyContentBlurbControl.SecondMessage.Text = LocaleStrings.GetLocalizedString("STRING_PLAY_BIGGER_FULL_SCREEN_MESSAGE", "");
			onBoardingPopupWindow.PopArrowAlignment = PopupArrowAlignment.Right;
			onBoardingPopupWindow.SetValue(Window.LeftProperty, sidebarElement.PointToScreen(new Point(0.0, 0.0)).X / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.LeftMargin);
			onBoardingPopupWindow.SetValue(Window.TopProperty, sidebarElement.PointToScreen(new Point(0.0, 0.0)).Y / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.TopMargin);
			onBoardingPopupWindow.RightArrow.Margin = new Thickness(0.0, 20.0, 0.0, 0.0);
			onBoardingPopupWindow.RightArrow.VerticalAlignment = VerticalAlignment.Top;
			return onBoardingPopupWindow;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0003490C File Offset: 0x00032B0C
		public void ShowViewGuidancePopup()
		{
			SidebarElement sidebarElement = (from SidebarElement s in this.ParentWindow.mSidebar.mStaticButtonsStackPanel.Children
				where s.Image.ImageName == "sidebar_gameguide" || s.Image.ImageName == "sidebar_gameguide_active"
				select s).FirstOrDefault<SidebarElement>();
			if (sidebarElement == null)
			{
				return;
			}
			this.mGameControlsBlurbPopup.PlacementTarget = sidebarElement;
			this.mGameControlsBlurbPopup.IsOpen = true;
			this.mGameControlsBlurbPopup.IsTopmost = true;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00034988 File Offset: 0x00032B88
		private void OnBoardingPopupNext_Click(object sender, RoutedEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("general-onboarding", "okay_clicked", this.ParentWindow.mVmName, this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName, "ViewControlBlurb", "");
			this.mGameControlsBlurbPopup.IsOpen = false;
		}

		// Token: 0x040004F8 RID: 1272
		private Dictionary<SidebarElement, EventHandler> mDictActions = new Dictionary<SidebarElement, EventHandler>();

		// Token: 0x040004F9 RID: 1273
		internal List<SidebarElement> mListSidebarElements = new List<SidebarElement>();

		// Token: 0x040004FA RID: 1274
		private int mTotalVisibleElements;

		// Token: 0x040004FB RID: 1275
		private double mSidebarElementApproxHeight;

		// Token: 0x040004FC RID: 1276
		internal bool mIsUIInPortraitModeBeforeChange;

		// Token: 0x040004FD RID: 1277
		internal bool mIsOverlayTooltipClosed;

		// Token: 0x040004FE RID: 1278
		private bool mIsPendingShowOverlayTooltip;

		// Token: 0x040004FF RID: 1279
		internal double mLastSliderValue;

		// Token: 0x04000500 RID: 1280
		private bool mIsLoadedOnce;

		// Token: 0x04000501 RID: 1281
		private bool mIsInFullscreenMode;

		// Token: 0x04000502 RID: 1282
		private DispatcherTimer mMacroBookmarkTimer;

		// Token: 0x04000503 RID: 1283
		private DispatcherTimer mGameControlBookmarkTimer;

		// Token: 0x04000504 RID: 1284
		private DispatcherTimer mChangeTransparencyPopupTimer;

		// Token: 0x04000505 RID: 1285
		internal DispatcherTimer mVolumeSliderPopupTimer;

		// Token: 0x04000506 RID: 1286
		private DispatcherTimer mSidebarPopupTimer;

		// Token: 0x04000507 RID: 1287
		private string currentScreenshotSavedPath;

		// Token: 0x04000508 RID: 1288
		private readonly object mSyncRoot = new object();

		// Token: 0x04000509 RID: 1289
		private MainWindow mMainWindow;

		// Token: 0x0400050A RID: 1290
		private bool mIsOneSidebarElementLoadedBinded;

		// Token: 0x0400050B RID: 1291
		internal List<CustomPopUp> mListPopups;
	}
}


