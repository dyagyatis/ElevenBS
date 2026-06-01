using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using BlueStacks.BlueStacksUI.BTv;
using BlueStacks.Common;
using Microsoft.VisualBasic.Devices;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000288 RID: 648
	public partial class TopBar : UserControl, ITopBar
	{
		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06001782 RID: 6018 RVA: 0x0000FDF2 File Offset: 0x0000DFF2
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

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06001783 RID: 6019 RVA: 0x0008C3C4 File Offset: 0x0008A5C4
		// (remove) Token: 0x06001784 RID: 6020 RVA: 0x0008C3FC File Offset: 0x0008A5FC
		public event PercentageChangedEventHandler PercentChanged;

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x0000FE13 File Offset: 0x0000E013
		// (set) Token: 0x06001786 RID: 6022 RVA: 0x000047D2 File Offset: 0x000029D2
		string ITopBar.AppName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x0000FE13 File Offset: 0x0000E013
		// (set) Token: 0x06001788 RID: 6024 RVA: 0x000047D2 File Offset: 0x000029D2
		string ITopBar.CharacterName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0008C434 File Offset: 0x0008A634
		public static Point GetMousePosition()
		{
			NativeMethods.Win32Point win32Point = default(NativeMethods.Win32Point);
			NativeMethods.GetCursorPos(ref win32Point);
			return new Point((double)win32Point.X, (double)win32Point.Y);
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0008C464 File Offset: 0x0008A664
		public TopBar()
		{
			this.InitializeComponent();
			if (FeatureManager.Instance.IsCustomUIForDMMSandbox)
			{
				this.TopBarOptionsPanelElementVisibility(this.mUserAccountBtn, false);
				this.TopBarOptionsPanelElementVisibility(this.mWarningButton, false);
			}
			else
			{
				if (!FeatureManager.Instance.IsUserAccountBtnEnabled)
				{
					this.TopBarOptionsPanelElementVisibility(this.mUserAccountBtn, false);
				}
				if (!FeatureManager.Instance.IsWarningBtnEnabled)
				{
					this.TopBarOptionsPanelElementVisibility(this.mWarningButton, false);
				}
				this.TopBarOptionsPanelElementVisibility(this.mHelpButton, FeatureManager.Instance.IsTopbarHelpEnabled);
			}
			if (FeatureManager.Instance.IsCustomUIForDMM)
			{
				this.mConfigButton.Visibility = Visibility.Collapsed;
				this.TopBarOptionsPanelElementVisibility(this.mNotificationGrid, false);
				this.WindowHeaderGrid.Visibility = Visibility.Collapsed;
				this.TopBarOptionsPanelElementVisibility(this.mUserAccountBtn, false);
				this.mWarningButton.ToolTip = null;
				this.mSidebarButton.Visibility = Visibility.Collapsed;
			}
			if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
			{
				this.TopBarOptionsPanelElementVisibility(this.mUserAccountBtn, false);
				this.TopBarOptionsPanelElementVisibility(this.mNotificationGrid, false);
			}
			if (!string.Equals(this.mTitleIcon.ImageName, Strings.TitleBarIconImageName, StringComparison.InvariantCulture))
			{
				this.mTitleIcon.ImageName = Strings.TitleBarIconImageName;
			}
			if (Strings.TitleBarProductIconWidth != null)
			{
				this.mTitleIcon.Width = Strings.TitleBarProductIconWidth.Value;
			}
			if (Strings.TitleBarTextMaxWidth != null)
			{
				this.mTitleText.MaxWidth = Strings.TitleBarTextMaxWidth.Value;
			}
			this.mVersionText.Text = RegistryManager.Instance.ClientVersion;
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x0008C61C File Offset: 0x0008A81C
		private void ParentWindow_GuestBootCompletedEvent(object sender, EventArgs args)
		{
			if (this.ParentWindow.EngineInstanceRegistry.IsSidebarVisible && base.Visibility == Visibility.Visible && this.ParentWindow.mSidebar.Visibility != Visibility.Visible && !FeatureManager.Instance.IsCustomUIForDMM)
			{
				this.ParentWindow.Dispatcher.Invoke(new Action(delegate
				{
					this.ParentWindow.mCommonHandler.FlipSidebarVisibility(this.mSidebarButton, null);
				}), new object[0]);
			}
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x0000FE16 File Offset: 0x0000E016
		internal void ChangeDownloadPercent(int percent)
		{
			PercentageChangedEventHandler percentChanged = this.PercentChanged;
			if (percentChanged == null)
			{
				return;
			}
			percentChanged(this, new PercentageChangedEventArgs
			{
				Percentage = percent
			});
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x0008C684 File Offset: 0x0008A884
		internal void InitializeSnailButton()
		{
			if (FeatureManager.Instance.IsCustomUIForDMMSandbox || !FeatureManager.Instance.IsWarningBtnEnabled)
			{
				return;
			}
			string deviceCaps = RegistryManager.Instance.DeviceCaps;
			if (string.IsNullOrEmpty(deviceCaps))
			{
				this.mSnailMode = PerformanceState.VtxEnabled;
				this.TopBarOptionsPanelElementVisibility(this.mWarningButton, false);
				return;
			}
			JObject deviceCapsData = JObject.Parse(deviceCaps);
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (deviceCapsData["cpu_hvm"].ToString().Equals("True", StringComparison.OrdinalIgnoreCase) && deviceCapsData["bios_hvm"].ToString().Equals("False", StringComparison.OrdinalIgnoreCase))
				{
					if (deviceCapsData["engine_enabled"].ToString().Equals(EngineState.raw.ToString(), StringComparison.OrdinalIgnoreCase))
					{
						this.mSnailMode = PerformanceState.VtxDisabled;
						this.TopBarOptionsPanelElementVisibility(this.mWarningButton, true);
					}
				}
				else if (deviceCapsData["cpu_hvm"].ToString().Equals("False", StringComparison.OrdinalIgnoreCase))
				{
					this.mSnailMode = PerformanceState.NoVtxSupport;
					this.TopBarOptionsPanelElementVisibility(this.mWarningButton, true);
				}
				else if (deviceCapsData["cpu_hvm"].ToString().Equals("True", StringComparison.OrdinalIgnoreCase) && deviceCapsData["bios_hvm"].ToString().Equals("True", StringComparison.OrdinalIgnoreCase))
				{
					this.mSnailMode = PerformanceState.VtxEnabled;
					this.TopBarOptionsPanelElementVisibility(this.mWarningButton, false);
				}
				this.RefreshWarningButton();
			}), new object[0]);
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x0008C70C File Offset: 0x0008A90C
		internal void RefreshWarningButton()
		{
			if (FeatureManager.Instance.IsCustomUIForDMMSandbox || !FeatureManager.Instance.IsWarningBtnEnabled)
			{
				return;
			}
			if (this.mSnailMode != PerformanceState.VtxEnabled)
			{
				this.TopBarOptionsPanelElementVisibility(this.mWarningButton, true);
				this.AddVtxNotification();
				return;
			}
			this.TopBarOptionsPanelElementVisibility(this.mWarningButton, false);
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x0000FE35 File Offset: 0x0000E035
		internal void AddVtxNotification()
		{
			if (FeatureManager.Instance.IsCustomUIForDMM)
			{
				return;
			}
			base.Dispatcher.Invoke(new Action(delegate
			{
				bool flag = true;
				GenericNotificationItem genericNotificationItem = new GenericNotificationItem
				{
					CreationTime = DateTime.Now,
					IsDeferred = false,
					Priority = NotificationPriority.Important,
					ShowRibbon = false,
					Id = "VtxNotification",
					NotificationMenuImageName = "SlowPerformance.png",
					Title = LocaleStrings.GetLocalizedString("STRING_DISABLED_VT_TITLE", ""),
					Message = LocaleStrings.GetLocalizedString("STRING_DISABLED_VT", "")
				};
				SerializableDictionary<string, string> serializableDictionary = new SerializableDictionary<string, string>
				{
					{ "click_generic_action", "UserBrowser" },
					{
						"click_action_value",
						WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
						{
							WebHelper.GetServerHost(),
							"help_articles"
						})) + "&article=enable_virtualization"
					}
				};
				genericNotificationItem.ExtraPayload.ClearAddRange(serializableDictionary);
				GenericNotificationManager.AddNewNotification(genericNotificationItem, flag);
				this.RefreshNotificationCentreButton();
			}), new object[0]);
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x0000FE62 File Offset: 0x0000E062
		internal void AddRamNotification()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				bool flag = true;
				GenericNotificationItem genericNotificationItem = new GenericNotificationItem
				{
					IsDeferred = false,
					Priority = NotificationPriority.Important,
					ShowRibbon = false,
					Id = "ramNotification",
					NotificationMenuImageName = "SlowPerformance.png",
					Title = LocaleStrings.GetLocalizedString("STRING_RAM_NOTIF_TITLE", ""),
					Message = LocaleStrings.GetLocalizedString("STRING_RAM_NOTIF", "")
				};
				SerializableDictionary<string, string> serializableDictionary = new SerializableDictionary<string, string>
				{
					{ "click_generic_action", "UserBrowser" },
					{
						"click_action_value",
						WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
						{
							WebHelper.GetServerHost(),
							"help_articles"
						})) + "&article=bs3_nougat_min_requirements"
					}
				};
				genericNotificationItem.ExtraPayload.ClearAddRange(serializableDictionary);
				GenericNotificationManager.AddNewNotification(genericNotificationItem, flag);
				this.RefreshNotificationCentreButton();
			}), new object[0]);
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x0008C75C File Offset: 0x0008A95C
		private void UserAccountButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked account button");
			if (this.ParentWindow.mGuestBootCompleted && this.ParentWindow.mAppHandler.IsOneTimeSetupCompleted)
			{
				if (FeatureManager.Instance.IsOpenActivityFromAccountIcon)
				{
					this.mAppTabButtons.AddAppTab("STRING_ACCOUNT", BlueStacksUIUtils.sUserAccountPackageName, BlueStacksUIUtils.sUserAccountActivityName, "account_tab", true, true, false);
					return;
				}
				string text = WebHelper.GetUrlWithParams(WebHelper.GetServerHost() + "/bluestacks_account");
				text += "&email=";
				text += RegistryManager.Instance.RegisteredEmail;
				text += "&token=";
				text += RegistryManager.Instance.Token;
				this.mAppTabButtons.AddWebTab(text, "STRING_ACCOUNT", "account_tab", true, "account_tab", false);
			}
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x0008C834 File Offset: 0x0008AA34
		private void ConfigButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mPreferenceDropDownControl.LateInit();
			this.mSettingsMenuPopup.IsOpen = true;
			this.mSettingsMenuPopup.HorizontalOffset = -(this.mPreferenceDropDownBorder.ActualWidth - 40.0);
			this.mConfigButton.ImageName = "cfgmenu_hover";
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x0000FE82 File Offset: 0x0000E082
		private void MinimizeButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked minimize button");
			this.ParentWindow.MinimizeWindow();
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x0000FE99 File Offset: 0x0000E099
		internal void MaxmizeButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked Maximize\\Restore button");
			if (this.ParentWindow.WindowState == WindowState.Normal && !this.ParentWindow.mIsDmmMaximised)
			{
				this.ParentWindow.MaximizeWindow();
				return;
			}
			this.ParentWindow.RestoreWindows(false);
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x0000FED7 File Offset: 0x0000E0D7
		internal void SetConfigIndicator(string config)
		{
			this.mLocalConfigIndicator.Visibility = (string.Equals(config, ".config_user.db", StringComparison.InvariantCultureIgnoreCase) ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x0008C88C File Offset: 0x0008AA8C
		private void CloseButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked close Bluestacks button");
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "BlueStacks_close", this.ParentWindow.mVmName, "", "", "");
			if (!RegistryManager.Instance.IsNotificationModeAlwaysOn || string.Compare("Android", this.ParentWindow.mVmName, StringComparison.InvariantCultureIgnoreCase) != 0)
			{
				ClientStats.SendMiscellaneousStatsAsync("notification_mode", "notification_mode", this.ParentWindow.mVmName, string.Empty, "off", "");
				this.ParentWindow.CloseWindow();
				return;
			}
			if (this.ParentWindow.Utils.CheckQuitPopupLocal())
			{
				return;
			}
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "notification_mode", this.ParentWindow.mVmName, string.Empty, "on", "");
			this.ParentWindow.EngineInstanceRegistry.IsMinimizeSelectedOnReceiveGameNotificationPopup = true;
			this.ParentWindow.IsInNotificationMode = true;
			foreach (string text in this.ParentWindow.AppNotificationCountDictForEachVM.Keys)
			{
				ClientStats.SendMiscellaneousStatsAsync("notification_mode", "notification_number", this.ParentWindow.mVmName, text, this.ParentWindow.AppNotificationCountDictForEachVM[text].ToString(CultureInfo.InvariantCulture), "NM_Off");
			}
			this.ParentWindow.AppNotificationCountDictForEachVM.Clear();
			this.ParentWindow.MinimizeWindowHandler();
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x0000FEF6 File Offset: 0x0000E0F6
		private void NotificationPopup_Opened(object sender, EventArgs e)
		{
			this.mConfigButton.IsEnabled = false;
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x0000FF04 File Offset: 0x0000E104
		private void NotificationPopup_Closed(object sender, EventArgs e)
		{
			this.mConfigButton.IsEnabled = true;
			this.mConfigButton.ImageName = "cfgmenu";
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x0000FF22 File Offset: 0x0000E122
		internal void ChangeUserPremiumButton(bool isPremium)
		{
			if (isPremium)
			{
				this.mUserAccountBtn.ImageName = BlueStacksUIUtils.sPremiumUserImageName;
				return;
			}
			this.mUserAccountBtn.ImageName = BlueStacksUIUtils.sLoggedInImageName;
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void PreferenceDropDownControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x0008CA28 File Offset: 0x0008AC28
		private void mWarningButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked warning button for speed up Bluestacks ");
			this.mWarningButton.ImageName = "warning";
			SpeedUpBlueStacks speedUpBlueStacks = new SpeedUpBlueStacks();
			if (this.mSnailMode == PerformanceState.NoVtxSupport)
			{
				speedUpBlueStacks.mUpgradeComputer.Visibility = Visibility.Visible;
			}
			else if (this.mSnailMode == PerformanceState.VtxDisabled)
			{
				speedUpBlueStacks.mEnableVt.Visibility = Visibility.Visible;
			}
			new ContainerWindow(this.ParentWindow, speedUpBlueStacks, 640.0, 200.0, false, true, false, -1.0, null);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x0000FF48 File Offset: 0x0000E148
		private void mBtvButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked btv button");
			BTVManager.Instance.StartBlueStacksTV();
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x0008CAB0 File Offset: 0x0008ACB0
		private void TopBar_Loaded(object sender, RoutedEventArgs e)
		{
			if (FeatureManager.Instance.IsBTVEnabled && string.Equals(Strings.CurrentDefaultVmName, this.ParentWindow.mVmName, StringComparison.InvariantCulture))
			{
				this.TopBarOptionsPanelElementVisibility(this.mBtvButton, true);
			}
			this.RefreshNotificationCentreButton();
			if (!this.ParentWindow.mGuestBootCompleted)
			{
				this.ParentWindow.mCommonHandler.SetSidebarImageProperties(false, this.mSidebarButton, null);
				this.ParentWindow.GuestBootCompleted += this.ParentWindow_GuestBootCompletedEvent;
			}
			this.ParentWindow.mCommonHandler.ScreenRecordingStateChangedEvent += this.TopBar_ScreenRecordingStateChangedEvent;
			VideoRecordingStatus videoRecordingStatus = this.mVideoRecordStatusControl;
			videoRecordingStatus.RecordingStoppedEvent = (Action)Delegate.Combine(videoRecordingStatus.RecordingStoppedEvent, new Action(this.TopBar_RecordingStoppedEvent));
			if (this.ParentWindow.mVmName == "Android" && this.mTitleIcon.ToolTip.ToString().Equals(Strings.ProductTopBarDisplayName, StringComparison.OrdinalIgnoreCase))
			{
				this.mTitleIcon.ToolTip = new ToolTip
				{
					Content = (Strings.ProductDisplayName ?? "")
				};
			}
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x0000FF5E File Offset: 0x0000E15E
		private void TopBar_RecordingStoppedEvent()
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				this.mVideoRecordStatusControl.Visibility = Visibility.Collapsed;
			}), new object[0]);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0008CBCC File Offset: 0x0008ADCC
		private void TopBar_ScreenRecordingStateChangedEvent(bool isRecording)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (isRecording)
				{
					if (this.mVideoRecordStatusControl.Visibility != Visibility.Visible && CommonHandlers.sIsRecordingVideo)
					{
						this.mVideoRecordStatusControl.Init(this.ParentWindow);
						this.mVideoRecordStatusControl.Visibility = Visibility.Visible;
						return;
					}
				}
				else
				{
					this.mVideoRecordStatusControl.ResetTimer();
					this.mVideoRecordStatusControl.Visibility = Visibility.Collapsed;
				}
			}), new object[0]);
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x0008CC10 File Offset: 0x0008AE10
		public void mNotificationCentreButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked notification_centre button");
			this.mNotificationDrawerControl.Width = 320.0;
			SerializableDictionary<string, GenericNotificationItem> notificationItems = GenericNotificationManager.GetNotificationItems((GenericNotificationItem x) => !x.IsDeleted && (string.Equals(x.VmName, this.ParentWindow.mVmName, StringComparison.InvariantCulture) || !x.IsAndroidNotification));
			this.mNotificationDrawerControl.Populate(notificationItems);
			ClientStats.SendMiscellaneousStatsAsync("NotificationBellIconClicked", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, null, null, null, null, null, null);
			GenericNotificationManager.MarkNotification(notificationItems.Keys, delegate(GenericNotificationItem x)
			{
				if (x.IsReceivedStatSent && !x.IsDeleted && !x.IsShown && !x.IsAndroidNotification)
				{
					x.IsShown = true;
					ClientStats.SendMiscellaneousStatsAsync("notification_shown", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, x.Id, x.Title, x.ExtraPayload.ContainsKey("campaign_id") ? x.ExtraPayload["campaign_id"] : "", null, null, null);
				}
			});
			this.mNotificationDrawerControl.UpdateNotificationCount();
			if (sender != null)
			{
				this.mNotificationCentreButton.ImageName = "notification";
				this.mNotificationCountBadge.Visibility = Visibility.Collapsed;
			}
			else
			{
				NotificationDrawer.DrawerAnimationTimer.Start();
			}
			this.mNotificationCentrePopup.IsOpen = true;
			this.mNotificationDrawerControl.mNotificationScroll.ScrollToTop();
			this.mNotificationCentreButton.ImageName = "notification_hover";
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0008CD0C File Offset: 0x0008AF0C
		internal bool CheckForRam()
		{
			int num = 0;
			try
			{
				num = (int)(ulong.Parse(new ComputerInfo().TotalPhysicalMemory.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) / this.MB_MULTIPLIER);
			}
			catch (Exception ex)
			{
				Logger.Error(ex.ToString());
			}
			return num < 4096;
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x0008CD70 File Offset: 0x0008AF70
		internal void RefreshNotificationCentreButton()
		{
			if (this.ParentWindow.EngineInstanceRegistry.IsGoogleSigninDone && FeatureManager.Instance.IsShowNotificationCentre && RegistryManager.Instance.InstallationType != InstallationTypes.GamingEdition)
			{
				this.TopBarOptionsPanelElementVisibility(this.mNotificationGrid, true);
				if (GenericNotificationManager.GetNotificationItems((GenericNotificationItem x) => !x.IsRead && !x.IsDeleted && x.Priority == NotificationPriority.Important).Count > 0)
				{
					this.mNotificationCentreButton.ImageName = "notification_crucial";
				}
				else
				{
					this.mNotificationCentreButton.ImageName = "notification";
				}
				this.mNotificationDrawerControl.UpdateNotificationCount();
				return;
			}
			this.TopBarOptionsPanelElementVisibility(this.mNotificationGrid, false);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x0008CE20 File Offset: 0x0008B020
		internal void mNotificationCentreDropDownBorder_LayoutUpdated(object sender, EventArgs e)
		{
			RectangleGeometry rectangleGeometry = new RectangleGeometry();
			Rect rect = new Rect
			{
				Height = this.mNotificationCentreDropDownBorder.ActualHeight,
				Width = this.mNotificationCentreDropDownBorder.ActualWidth
			};
			BlueStacksUIBinding.BindCornerRadiusToDouble(rectangleGeometry, RectangleGeometry.RadiusXProperty, "PreferenceDropDownRadius");
			BlueStacksUIBinding.BindCornerRadiusToDouble(rectangleGeometry, RectangleGeometry.RadiusYProperty, "PreferenceDropDownRadius");
			rectangleGeometry.Rect = rect;
			this.mNotificationCentreDropDownBorder.Clip = rectangleGeometry;
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0008CE94 File Offset: 0x0008B094
		internal void ShowRecordingIcons()
		{
			this.mMacroRecordControl.Init(this.ParentWindow);
			this.mMacroRecordControl.Visibility = Visibility.Visible;
			this.mMacroRecordControl.StartTimer();
			if (!this.ParentWindow.mIsFullScreen)
			{
				this.ParentWindow.mTopBar.mMacroRecorderToolTipPopup.IsOpen = true;
				this.ParentWindow.mTopBar.mMacroRecorderToolTipPopup.StaysOpen = true;
				this.mMacroRecordingPopupTimer = new DispatcherTimer
				{
					Interval = new TimeSpan(0, 0, 0, 5, 0)
				};
				this.mMacroRecordingPopupTimer.Tick += this.MacroRecordingPopupTimer_Tick;
				this.mMacroRecordingPopupTimer.Start();
			}
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x0000FF83 File Offset: 0x0000E183
		private void MacroRecordingPopupTimer_Tick(object sender, EventArgs e)
		{
			this.ParentWindow.mTopBar.mMacroRecorderToolTipPopup.IsOpen = false;
			(sender as DispatcherTimer).Stop();
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x0008CF40 File Offset: 0x0008B140
		internal void HideRecordingIcons()
		{
			this.mConfigButton.Visibility = Visibility.Visible;
			if (this.ParentWindow.EngineInstanceRegistry.IsGoogleSigninDone)
			{
				this.TopBarOptionsPanelElementVisibility(this.mNotificationGrid, true);
				this.TopBarOptionsPanelElementVisibility(this.mUserAccountBtn, true);
			}
			this.mMacroRecordControl.Visibility = Visibility.Collapsed;
			this.mMacroRecorderToolTipPopup.IsOpen = false;
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0008CFA0 File Offset: 0x0008B1A0
		internal void ShowMacroPlaybackOnTopBar(MacroRecording record)
		{
			if (!FeatureManager.Instance.IsCustomUIForDMM)
			{
				this.mMacroPlayControl.Init(this.ParentWindow, record);
				this.mMacroPlayControl.Visibility = Visibility.Visible;
				if (!this.ParentWindow.mIsFullScreen)
				{
					this.ParentWindow.mTopBar.mMacroRunningToolTipPopup.IsOpen = true;
					this.ParentWindow.mTopBar.mMacroRunningToolTipPopup.StaysOpen = true;
					this.mMacroRunningPopupTimer = new DispatcherTimer
					{
						Interval = new TimeSpan(0, 0, 0, 5, 0)
					};
					this.mMacroRunningPopupTimer.Tick += this.MacroRunningPopupTimer_Tick;
					this.mMacroRunningPopupTimer.Start();
				}
			}
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0000FFA6 File Offset: 0x0000E1A6
		private void MacroRunningPopupTimer_Tick(object sender, EventArgs e)
		{
			this.ParentWindow.mTopBar.mMacroRunningToolTipPopup.IsOpen = false;
			(sender as DispatcherTimer).Stop();
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x0008D050 File Offset: 0x0008B250
		internal void HideMacroPlaybackFromTopBar()
		{
			if (!FeatureManager.Instance.IsCustomUIForDMM)
			{
				this.mConfigButton.Visibility = Visibility.Visible;
				if (this.ParentWindow.EngineInstanceRegistry.IsGoogleSigninDone)
				{
					this.TopBarOptionsPanelElementVisibility(this.mNotificationGrid, true);
					this.TopBarOptionsPanelElementVisibility(this.mUserAccountBtn, true);
				}
				this.mMacroPlayControl.Visibility = Visibility.Collapsed;
			}
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x0008D0B0 File Offset: 0x0008B2B0
		internal void UpdateMacroRecordingProgress()
		{
			if (this.ParentWindow.mIsMacroPlaying || this.ParentWindow.mIsMacroRecorderActive)
			{
				this.mConfigButton.Visibility = Visibility.Visible;
				if (this.ParentWindow.EngineInstanceRegistry.IsGoogleSigninDone)
				{
					this.TopBarOptionsPanelElementVisibility(this.mNotificationGrid, true);
					this.TopBarOptionsPanelElementVisibility(this.mUserAccountBtn, true);
				}
			}
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x0000FFC9 File Offset: 0x0000E1C9
		internal void ShowSyncIcon()
		{
			this.TopBarOptionsPanelElementVisibility(this.mOperationsSyncGrid, true);
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0000FFD8 File Offset: 0x0000E1D8
		internal void HideSyncIcon()
		{
			this.TopBarOptionsPanelElementVisibility(this.mOperationsSyncGrid, false);
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x0000FFE7 File Offset: 0x0000E1E7
		private void MSidebarButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			MainWindow parentWindow = this.ParentWindow;
			if (parentWindow == null)
			{
				return;
			}
			CommonHandlers mCommonHandler = parentWindow.mCommonHandler;
			if (mCommonHandler == null)
			{
				return;
			}
			mCommonHandler.FlipSidebarVisibility(sender as CustomPictureBox, null);
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x0001000A File Offset: 0x0000E20A
		private void TopBar_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			if (!DesignerProperties.GetIsInDesignMode(this))
			{
				this.TopBarButtonsHandling();
			}
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x0008D110 File Offset: 0x0008B310
		private void TopBarButtonsHandling()
		{
			double num = base.ActualWidth - 180.0 - (double)(this.mAppTabButtons.mDictTabs.Count * 48);
			double num2 = this.mOptionsDockPanel.ActualWidth;
			if (num2 > num)
			{
				using (IEnumerator<KeyValuePair<FrameworkElement, double>> enumerator = this.mOptionsPriorityPanel.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<FrameworkElement, double> keyValuePair = enumerator.Current;
						if (keyValuePair.Key.Visibility == Visibility.Visible)
						{
							keyValuePair.Key.Visibility = Visibility.Collapsed;
							num2 -= keyValuePair.Value;
						}
						if (num2 < num)
						{
							break;
						}
					}
					return;
				}
			}
			for (int i = this.mOptionsPriorityPanel.Count - 1; i >= 0; i--)
			{
				KeyValuePair<FrameworkElement, double> value = this.mOptionsPriorityPanel.ElementAt(i).Value;
				if (value.Key.Visibility == Visibility.Collapsed)
				{
					if (num2 + value.Value >= num)
					{
						break;
					}
					value.Key.Visibility = Visibility.Visible;
					num2 += value.Value;
				}
			}
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x0008D224 File Offset: 0x0008B424
		private bool ContainsKey(FrameworkElement element)
		{
			foreach (KeyValuePair<FrameworkElement, double> keyValuePair in this.mOptionsPriorityPanel.Values)
			{
				if (keyValuePair.Key == element)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x0008D280 File Offset: 0x0008B480
		private void RemoveKey(FrameworkElement element)
		{
			foreach (KeyValuePair<int, KeyValuePair<FrameworkElement, double>> keyValuePair in this.mOptionsPriorityPanel)
			{
				if (keyValuePair.Value.Key == element)
				{
					this.mOptionsPriorityPanel.Remove(keyValuePair.Key);
					break;
				}
			}
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0008D2F0 File Offset: 0x0008B4F0
		internal void TopBarOptionsPanelElementVisibility(FrameworkElement element, bool isVisible)
		{
			if (isVisible)
			{
				double num = base.ActualWidth - 180.0 - (double)(this.mAppTabButtons.mDictTabs.Count * 48);
				if (this.mOptionsDockPanel.ActualWidth + element.Width < num)
				{
					element.Visibility = Visibility.Visible;
				}
				else
				{
					element.Visibility = Visibility.Collapsed;
				}
				if (!this.ContainsKey(element))
				{
					this.mOptionsPriorityPanel.Add(int.Parse(element.Tag.ToString(), CultureInfo.InvariantCulture), new KeyValuePair<FrameworkElement, double>(element, element.Width));
					return;
				}
			}
			else
			{
				element.Visibility = Visibility.Collapsed;
				if (this.ContainsKey(element))
				{
					this.RemoveKey(element);
				}
			}
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0001001A File Offset: 0x0000E21A
		void ITopBar.ShowSyncPanel(bool isSource)
		{
			this.mOperationsSyncGrid.Visibility = Visibility.Visible;
			if (isSource)
			{
				this.mPlayPauseSyncButton.ImageName = "pause_title_bar";
				this.mPlayPauseSyncButton.Visibility = Visibility.Visible;
				this.mStopSyncButton.Visibility = Visibility.Visible;
			}
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x00010053 File Offset: 0x0000E253
		void ITopBar.HideSyncPanel()
		{
			this.mOperationsSyncGrid.Visibility = Visibility.Collapsed;
			this.mPlayPauseSyncButton.Visibility = Visibility.Collapsed;
			this.mStopSyncButton.Visibility = Visibility.Collapsed;
			this.mSyncInstancesToolTipPopup.IsOpen = false;
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0008D39C File Offset: 0x0008B59C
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

		// Token: 0x060017B6 RID: 6070 RVA: 0x00010085 File Offset: 0x0000E285
		private void StopSyncButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			((ITopBar)this).HideSyncPanel();
			this.ParentWindow.mSynchronizerWindow.StopAllSyncOperations();
			if (RegistryManager.Instance.IsShowToastNotification)
			{
				this.ParentWindow.ShowGeneralToast(LocaleStrings.GetLocalizedString("STRING_SYNC_STOPPED", ""));
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000100C3 File Offset: 0x0000E2C3
		private void OperationsSyncGrid_MouseEnter(object sender, MouseEventArgs e)
		{
			if (this.ParentWindow.mIsSynchronisationActive)
			{
				this.mSyncInstancesToolTipPopup.IsOpen = true;
			}
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x000100DE File Offset: 0x0000E2DE
		private void OperationsSyncGrid_MouseLeave(object sender, MouseEventArgs e)
		{
			if (this.ParentWindow.mIsSynchronisationActive && !this.mOperationsSyncGrid.IsMouseOver && !this.mSyncInstancesToolTipPopup.IsMouseOver)
			{
				this.mSyncInstancesToolTipPopup.IsOpen = false;
			}
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x00010113 File Offset: 0x0000E313
		private void SyncInstancesToolTip_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.mOperationsSyncGrid.IsMouseOver && !this.mSyncInstancesToolTipPopup.IsMouseOver)
			{
				this.mSyncInstancesToolTipPopup.IsOpen = false;
			}
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x0008D404 File Offset: 0x0008B604
		internal void ClosePopups()
		{
			if (this.mMacroRecorderToolTipPopup.IsOpen)
			{
				this.mMacroRecorderToolTipPopup.IsOpen = false;
			}
			if (this.mMacroRunningToolTipPopup.IsOpen)
			{
				this.mMacroRunningToolTipPopup.IsOpen = false;
			}
			if (this.mNotificationCentrePopup.IsOpen)
			{
				this.mNotificationCentrePopup.IsOpen = false;
			}
			if (this.mSettingsMenuPopup.IsOpen)
			{
				this.mSettingsMenuPopup.IsOpen = false;
			}
			if (this.mSyncInstancesToolTipPopup.IsOpen)
			{
				this.mSyncInstancesToolTipPopup.IsOpen = false;
			}
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0008D490 File Offset: 0x0008B690
		private void HelpButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			string helpCenterUrl = BlueStacksUIUtils.GetHelpCenterUrl();
			if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
			{
				BlueStacksUIUtils.OpenUrl(helpCenterUrl);
				return;
			}
			this.ParentWindow.mTopBar.mAppTabButtons.AddWebTab(helpCenterUrl, "STRING_FEEDBACK", "help_center", true, "FEEDBACK_TEXT", false);
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x0008D4E0 File Offset: 0x0008B6E0
		private void mNotificationCentrePopup_Closed(object sender, EventArgs e)
		{
			GenericNotificationManager.MarkNotification(new List<string>(GenericNotificationManager.GetNotificationItems((GenericNotificationItem x) => !x.IsDeleted && !x.IsRead && string.Equals(x.VmName, this.ParentWindow.mVmName, StringComparison.InvariantCulture)).Keys), delegate(GenericNotificationItem x)
			{
				x.IsRead = true;
			});
			this.mNotificationDrawerControl.UpdateNotificationCount();
			this.mNotificationCentreButton.ImageName = "notification";
			this.mNotificationCentreButton.IsEnabled = true;
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x0001013B File Offset: 0x0000E33B
		private void mNotificationCentrePopup_Opened(object sender, EventArgs e)
		{
			this.mNotificationCentreButton.IsEnabled = false;
		}

		// Token: 0x04000ECD RID: 3789
		private MainWindow mMainWindow;

		// Token: 0x04000ECF RID: 3791
		private SortedList<int, KeyValuePair<FrameworkElement, double>> mOptionsPriorityPanel = new SortedList<int, KeyValuePair<FrameworkElement, double>>();

		// Token: 0x04000ED0 RID: 3792
		internal double mMinimumExpectedTopBarWidth = 320.0;

		// Token: 0x04000ED1 RID: 3793
		internal PerformanceState mSnailMode;

		// Token: 0x04000ED2 RID: 3794
		private DispatcherTimer mMacroRunningPopupTimer;

		// Token: 0x04000ED3 RID: 3795
		private DispatcherTimer mMacroRecordingPopupTimer;

		// Token: 0x04000ED4 RID: 3796
		private ulong MB_MULTIPLIER = 1048576UL;
	}
}


