using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000047 RID: 71
	public partial class TopbarOptions : UserControl
	{
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000048E6 File Offset: 0x00002AE6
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

		// Token: 0x060003F0 RID: 1008 RVA: 0x00004907 File Offset: 0x00002B07
		public TopbarOptions()
		{
			this.InitializeComponent();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00004920 File Offset: 0x00002B20
		private void Topbar_Loaded(object sender, RoutedEventArgs e)
		{
			if (!this.mIsLoadedOnce)
			{
				this.mIsLoadedOnce = true;
				this.BindEvents();
			}
			this.SetLabel();
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001A698 File Offset: 0x00018898
		public void SetLabel()
		{
			this.mFullScreenTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_EXIT_FULL_SCREEN", "") + " (" + this.ParentWindow.mCommonHandler.GetShortcutKeyFromName("STRING_UPDATED_FULLSCREEN_BUTTON_TOOLTIP", false) + ")";
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000493D File Offset: 0x00002B3D
		internal void BindEvents()
		{
			this.ParentWindow.FullScreenChanged += this.ParentWindow_FullScreenChangedEvent;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0001A6E4 File Offset: 0x000188E4
		private void ParentWindow_FullScreenChangedEvent(object sender, MainWindowEventArgs.FullScreenChangedEventArgs args)
		{
			object obj = this.mSyncRoot;
			lock (obj)
			{
				this.mIsInFullscreenMode = args.IsFullscreen;
				if (!this.mIsInFullscreenMode)
				{
					this.ParentWindow.mFullscreenTopbarPopupButton.IsOpen = false;
					this.ParentWindow.mFullscreenTopbarPopup.IsOpen = false;
				}
				else
				{
					ColumnDefinition gameGuideColumn = this.GameGuideColumn;
					GridLength gridLength;
					if (this.ParentWindow.SelectedConfig != null && this.ParentWindow.SelectedConfig.SelectedControlScheme != null && this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls != null)
					{
						if (this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Any((IMAction action) => action.Guidance.Any<KeyValuePair<string, string>>()))
						{
							gridLength = new GridLength(1.0, GridUnitType.Star);
							goto IL_00DF;
						}
					}
					gridLength = new GridLength(0.0, GridUnitType.Star);
					IL_00DF:
					gameGuideColumn.Width = gridLength;
				}
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00004956 File Offset: 0x00002B56
		internal void HideTopBarInFullscreen()
		{
			this.ParentWindow.mFullscreenTopbarPopupButton.IsOpen = false;
			this.ParentWindow.mFullscreenTopbarPopup.IsOpen = false;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001A7F0 File Offset: 0x000189F0
		internal void ToggleTopbarButtonVisibilityInFullscreen(bool isVisible)
		{
			if (isVisible && !this.ParentWindow.mFullscreenTopbarPopup.IsOpen && !this.ParentWindow.mFullscreenSidebarPopup.IsOpen)
			{
				this.ParentWindow.mFullscreenTopbarPopupButtonInnerGrid.Width = this.ParentWindow.MainGrid.ActualWidth;
				this.ParentWindow.mFullscreenTopbarPopupButton.Width = this.ParentWindow.MainGrid.ActualWidth;
				this.ParentWindow.mFullscreenTopbarPopupButton.VerticalOffset = -(this.ParentWindow.MainGrid.ActualHeight / 2.0);
				this.ParentWindow.mFullscreenTopbarPopupButton.IsOpen = this.mIsInFullscreenMode;
				return;
			}
			if (!isVisible)
			{
				this.ParentWindow.mFullscreenTopbarPopupButton.IsOpen = false;
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0001A8C4 File Offset: 0x00018AC4
		internal void ToggleTopbarVisibilityInFullscreen(bool isVisible)
		{
			if (isVisible)
			{
				this.ParentWindow.mFullscreenTopbarPopup.Width = this.ParentWindow.MainGrid.ActualWidth;
				this.ParentWindow.mFullscreenTopbarPopup.VerticalOffset = -(this.ParentWindow.MainGrid.ActualHeight / 2.0);
				this.ParentWindow.mFullscreenTopbarPopupInnerGrid.Width = this.ParentWindow.MainGrid.ActualWidth;
				ClientStats.SendMiscellaneousStatsAsync("fullscreen", RegistryManager.Instance.UserGuid, "topBarButton", "MouseClick", RegistryManager.Instance.ClientVersion, Oem.Instance.OEM, null, null, null);
			}
			this.ParentWindow.mFullscreenTopbarPopup.IsOpen = isVisible;
			this.ParentWindow.mFullscreenTopbarPopupButton.IsOpen = false;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001A99C File Offset: 0x00018B9C
		private void Label_MouseEnter(object sender, MouseEventArgs e)
		{
			Label label = sender as Label;
			if (label != null)
			{
				SolidColorBrush solidColorBrush = base.TryFindResource("LabelMouseHoverBackground") as SolidColorBrush;
				if (solidColorBrush != null)
				{
					label.Background = solidColorBrush;
				}
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001A9D0 File Offset: 0x00018BD0
		private void Label_MouseLeave(object sender, MouseEventArgs e)
		{
			Label label = sender as Label;
			if (label != null)
			{
				SolidColorBrush solidColorBrush = base.TryFindResource("LabelBackground") as SolidColorBrush;
				if (solidColorBrush != null)
				{
					label.Background = solidColorBrush;
				}
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000497A File Offset: 0x00002B7A
		private void FullScreen_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.ParentWindow.mStreamingModeEnabled)
			{
				this.ParentWindow.mCommonHandler.FullScreenButtonHandler("topbar", "MouseClick");
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001AA04 File Offset: 0x00018C04
		private void GameGuide_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.ParentWindow.mCommonHandler.ToggleGamepadAndKeyboardGuidance("gamepad"))
			{
				KMManager.HandleInputMapperWindow(this.ParentWindow, "gamepad");
			}
			string text = "topbar";
			string userGuid = RegistryManager.Instance.UserGuid;
			string text2 = "gameGuide";
			string text3 = "MouseClick";
			string clientVersion = RegistryManager.Instance.ClientVersion;
			string version = RegistryManager.Instance.Version;
			string oem = RegistryManager.Instance.Oem;
			AppTabButton selectedTab = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab;
			ClientStats.SendMiscellaneousStatsAsync(text, userGuid, text2, text3, clientVersion, version, oem, (selectedTab != null) ? selectedTab.PackageName : null, null);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001AA98 File Offset: 0x00018C98
		private void Setting_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			string text = string.Empty;
			if (this.ParentWindow.StaticComponents.mSelectedTabButton.mTabType == TabType.AppTab && !PackageActivityNames.SystemApps.Contains(this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName))
			{
				text = "STRING_GAME_SETTINGS";
			}
			ClientStats.SendMiscellaneousStatsAsync("topbar", RegistryManager.Instance.UserGuid, "Settings", "MouseClick", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
			this.ParentWindow.mCommonHandler.LaunchSettingsWindow(text);
		}

		// Token: 0x04000212 RID: 530
		private bool mIsLoadedOnce;

		// Token: 0x04000213 RID: 531
		private bool mIsInFullscreenMode;

		// Token: 0x04000214 RID: 532
		private readonly object mSyncRoot = new object();

		// Token: 0x04000215 RID: 533
		private MainWindow mMainWindow;
	}
}


