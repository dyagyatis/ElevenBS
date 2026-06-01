using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000EF RID: 239
	public partial class NCSoftTopBar : UserControl, ITopBar
	{
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x00008641 File Offset: 0x00006841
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

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00008662 File Offset: 0x00006862
		// (set) Token: 0x06000A06 RID: 2566 RVA: 0x0000866F File Offset: 0x0000686F
		string ITopBar.AppName
		{
			get
			{
				return this.mAppName.Text;
			}
			set
			{
				this.mAppName.Text = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0000867D File Offset: 0x0000687D
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x0000868A File Offset: 0x0000688A
		string ITopBar.CharacterName
		{
			get
			{
				return this.mCharacterName.Text;
			}
			set
			{
				this.mCharacterName.Text = value;
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00008698 File Offset: 0x00006898
		public NCSoftTopBar()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000086A6 File Offset: 0x000068A6
		public void ChangeTopBarColor(string color)
		{
			BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, color);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0003804C File Offset: 0x0003624C
		private void ParentWindow_GuestBootCompletedEvent(object sender, EventArgs args)
		{
			if (this.ParentWindow.EngineInstanceRegistry.IsSidebarVisible && base.Visibility == Visibility.Visible && this.ParentWindow.mSidebar.Visibility != Visibility.Visible && !FeatureManager.Instance.IsCustomUIForDMM)
			{
				this.ParentWindow.Dispatcher.Invoke(new Action(delegate
				{
					this.ParentWindow.mCommonHandler.FlipSidebarVisibility(this.mSidebarButtonImage, this.mSidebarButtonText);
				}), new object[0]);
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000380B4 File Offset: 0x000362B4
		private void NCSoftTopBar_Loaded(object sender, RoutedEventArgs e)
		{
			if (!this.ParentWindow.mGuestBootCompleted)
			{
				this.ParentWindow.mCommonHandler.SetSidebarImageProperties(false, this.mSidebarButtonImage, this.mSidebarButtonText);
				this.ParentWindow.GuestBootCompleted += this.ParentWindow_GuestBootCompletedEvent;
			}
			this.ParentWindow.mCommonHandler.ScreenRecordingStateChangedEvent += this.NCTopBar_ScreenRecordingStateChangedEvent;
			VideoRecordingStatus videoRecordingStatus = this.mVideoRecordStatusControl;
			videoRecordingStatus.RecordingStoppedEvent = (Action)Delegate.Combine(videoRecordingStatus.RecordingStoppedEvent, new Action(this.NCTopBar_RecordingStoppedEvent));
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00038148 File Offset: 0x00036348
		private void NCTopBar_ScreenRecordingStateChangedEvent(bool isRecording)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (isRecording)
				{
					if (this.mVideoRecordingStatusGrid.Visibility != Visibility.Visible && CommonHandlers.sIsRecordingVideo)
					{
						this.mVideoRecordStatusControl.Init(this.ParentWindow);
						this.mVideoRecordingStatusGrid.Visibility = Visibility.Visible;
						return;
					}
				}
				else
				{
					this.mVideoRecordStatusControl.ResetTimer();
					this.mVideoRecordingStatusGrid.Visibility = Visibility.Collapsed;
				}
			}), new object[0]);
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x000086B4 File Offset: 0x000068B4
		private void NCTopBar_RecordingStoppedEvent()
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				this.mVideoRecordingStatusGrid.Visibility = Visibility.Collapsed;
			}), new object[0]);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x000086D9 File Offset: 0x000068D9
		private void MinimizeButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked minimize button");
			this.ParentWindow.MinimizeWindow();
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000086F0 File Offset: 0x000068F0
		internal void MaxmizeButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked Maximize\\Restore button");
			if (this.ParentWindow.WindowState == WindowState.Normal)
			{
				this.ParentWindow.MaximizeWindow();
				return;
			}
			this.ParentWindow.RestoreWindows(false);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00008721 File Offset: 0x00006921
		private void CloseButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked close Bluestacks button");
			this.ParentWindow.CloseWindow();
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0003818C File Offset: 0x0003638C
		private void SettingsButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if ((sender as Grid).Children[0].Visibility == Visibility.Visible)
			{
				this.mSettingsDropDownControl.LateInit();
				this.mSettingsDropdownPopup.IsOpen = true;
				this.mSettingsButtonImage.ImageName = "cfgmenu_selected";
				return;
			}
			this.ParentWindow.mCommonHandler.LaunchSettingsWindow("");
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x000381F0 File Offset: 0x000363F0
		private void PinOnTop_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (!this.ParentWindow.EngineInstanceRegistry.IsClientOnTop)
			{
				this.ParentWindow.EngineInstanceRegistry.IsClientOnTop = true;
				this.ParentWindow.Topmost = true;
				return;
			}
			this.ParentWindow.EngineInstanceRegistry.IsClientOnTop = false;
			this.ParentWindow.Topmost = false;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x00008738 File Offset: 0x00006938
		private void MSidebarButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.FlipSidebarVisibility(this.mSidebarButtonImage, this.mSidebarButtonText);
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00008756 File Offset: 0x00006956
		internal void ShowMacroPlaybackOnTopBar(MacroRecording record)
		{
			if (this.ParentWindow.IsUIInPortraitMode)
			{
				this.mSettingsButton.Visibility = Visibility.Collapsed;
			}
			this.mMacroPlayControl.Init(this.ParentWindow, record);
			this.mMacroPlayGrid.Visibility = Visibility.Visible;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0000878F File Offset: 0x0000698F
		internal void HideMacroPlaybackFromTopBar()
		{
			this.mSettingsButton.Visibility = Visibility.Visible;
			this.mMacroPlayGrid.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0003824C File Offset: 0x0003644C
		internal void ShowRecordingIcons()
		{
			if (this.ParentWindow.IsUIInPortraitMode)
			{
				this.mSettingsButton.Visibility = Visibility.Collapsed;
			}
			this.mMacroRecordControl.Init(this.ParentWindow);
			this.mMacroRecordGrid.Visibility = Visibility.Visible;
			this.mMacroRecordControl.StartTimer();
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x000087A9 File Offset: 0x000069A9
		internal void HideRecordingIcons()
		{
			this.mSettingsButton.Visibility = Visibility.Visible;
			this.mMacroRecordGrid.Visibility = Visibility.Collapsed;
			this.mMacroRecorderToolTipPopup.IsOpen = false;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x000087CF File Offset: 0x000069CF
		private void NCSoftTopBar_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			DesignerProperties.GetIsInDesignMode(this);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void SettingsDropDownControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x000087D8 File Offset: 0x000069D8
		private void SettingsPopup_Opened(object sender, EventArgs e)
		{
			this.mSettingsDropdownPopup.IsEnabled = false;
			this.mSettingsButtonImage.ImageName = "cfgmenu";
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x000087F6 File Offset: 0x000069F6
		private void SettingsPopup_Closed(object sender, EventArgs e)
		{
			this.mSettingsDropdownPopup.IsEnabled = true;
			this.mSettingsButtonImage.ImageName = "cfgmenu";
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00008814 File Offset: 0x00006A14
		void ITopBar.ShowSyncPanel(bool isSource)
		{
			this.mOperationsSyncGrid.Visibility = Visibility.Visible;
			if (isSource)
			{
				this.mStopSyncButton.Visibility = Visibility.Visible;
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00008831 File Offset: 0x00006A31
		void ITopBar.HideSyncPanel()
		{
			this.mOperationsSyncGrid.Visibility = Visibility.Collapsed;
			this.mStopSyncButton.Visibility = Visibility.Collapsed;
			this.mSyncInstancesToolTipPopup.IsOpen = false;
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0003829C File Offset: 0x0003649C
		private void PlayPauseSyncButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if ((sender as CustomPictureBox).ImageName.Equals("pause_title_bar", StringComparison.InvariantCultureIgnoreCase))
			{
				(sender as CustomPictureBox).ImageName = "play_title_bar";
				this.ParentWindow.mSynchronizerWindow.PauseAllSyncOperations();
				return;
			}
			(sender as CustomPictureBox).ImageName = "pause_title_bar";
			this.ParentWindow.mSynchronizerWindow.PlayAllSyncOperations();
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00008857 File Offset: 0x00006A57
		private void StopSyncButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			((ITopBar)this).HideSyncPanel();
			this.ParentWindow.mSynchronizerWindow.StopAllSyncOperations();
			if (RegistryManager.Instance.IsShowToastNotification)
			{
				this.ParentWindow.ShowGeneralToast(LocaleStrings.GetLocalizedString("STRING_SYNC_STOPPED", ""));
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00008895 File Offset: 0x00006A95
		private void OperationsSyncGrid_MouseEnter(object sender, MouseEventArgs e)
		{
			if (this.ParentWindow.mIsSynchronisationActive)
			{
				this.mSyncInstancesToolTipPopup.IsOpen = true;
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000088B0 File Offset: 0x00006AB0
		private void OperationsSyncGrid_MouseLeave(object sender, MouseEventArgs e)
		{
			if (this.ParentWindow.mIsSynchronisationActive && !this.mOperationsSyncGrid.IsMouseOver && !this.mSyncInstancesToolTipPopup.IsMouseOver)
			{
				this.mSyncInstancesToolTipPopup.IsOpen = false;
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000088E5 File Offset: 0x00006AE5
		private void SyncInstancesToolTip_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.mOperationsSyncGrid.IsMouseOver && !this.mSyncInstancesToolTipPopup.IsMouseOver)
			{
				this.mSyncInstancesToolTipPopup.IsOpen = false;
			}
		}

		// Token: 0x040005D9 RID: 1497
		private MainWindow mMainWindow;
	}
}
