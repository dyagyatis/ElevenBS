using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000D5 RID: 213
	public partial class SettingsWindowDropdown : UserControl
	{
		// Token: 0x060008A3 RID: 2211 RVA: 0x000078E4 File Offset: 0x00005AE4
		public SettingsWindowDropdown()
		{
			this.InitializeComponent();
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000078F2 File Offset: 0x00005AF2
		internal void Init(MainWindow window)
		{
			this.ParentWindow = window;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00030A1C File Offset: 0x0002EC1C
		private void Grid_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
			foreach (object obj in (sender as Grid).Children)
			{
				UIElement uielement = (UIElement)obj;
				if (uielement is CustomPictureBox)
				{
					(uielement as CustomPictureBox).ImageName = (uielement as CustomPictureBox).ImageName + "_hover";
				}
				if (uielement is TextBlock)
				{
					BlueStacksUIBinding.BindColor(uielement as TextBlock, Control.ForegroundProperty, "SettingsWindowTabMenuItemSelectedForeground");
				}
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00030AD0 File Offset: 0x0002ECD0
		private void Grid_MouseLeave(object sender, MouseEventArgs e)
		{
			(sender as Grid).Background = Brushes.Transparent;
			foreach (object obj in (sender as Grid).Children)
			{
				UIElement uielement = (UIElement)obj;
				if (uielement is CustomPictureBox)
				{
					(uielement as CustomPictureBox).ImageName = (uielement as CustomPictureBox).ImageName.Replace("_hover", "");
				}
				if (uielement is TextBlock)
				{
					BlueStacksUIBinding.BindColor(uielement as TextBlock, Control.ForegroundProperty, "SettingsWindowTabMenuItemForeground");
				}
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x000078FB File Offset: 0x00005AFB
		private void SettingsButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mNCTopBar.mSettingsDropdownPopup.IsOpen = false;
			this.ParentWindow.mCommonHandler.LaunchSettingsWindow("");
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00030B84 File Offset: 0x0002ED84
		private void FullscreenButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mNCTopBar.mSettingsDropdownPopup.IsOpen = false;
			if (!this.ParentWindow.mResizeHandler.IsMinMaxEnabled)
			{
				return;
			}
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (FeatureManager.Instance.IsCustomUIForDMM || this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.mTabType == TabType.AppTab)
				{
					if (this.ParentWindow.mIsFullScreen)
					{
						this.ParentWindow.RestoreWindows(false);
						return;
					}
					this.ParentWindow.FullScreenWindow();
				}
			}), new object[0]);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00007928 File Offset: 0x00005B28
		private void SortingButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mNCTopBar.mSettingsDropdownPopup.IsOpen = false;
			CommonHandlers.ArrangeWindow();
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00030BE0 File Offset: 0x0002EDE0
		private void AccountButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mNCTopBar.mSettingsDropdownPopup.IsOpen = false;
			if (this.ParentWindow.mGuestBootCompleted)
			{
				this.ParentWindow.mTopBar.mAppTabButtons.AddAppTab("STRING_ACCOUNT", BlueStacksUIUtils.sAndroidSettingsPackageName, BlueStacksUIUtils.sAndroidAccountSettingsActivityName, "account_tab", true, true, false);
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00030C3C File Offset: 0x0002EE3C
		private void PinOnTop_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			CustomPictureBox customPictureBox = sender as CustomPictureBox;
			if (customPictureBox.ImageName.Contains("_off"))
			{
				customPictureBox.ImageName = "toggle_on";
				this.ParentWindow.EngineInstanceRegistry.IsClientOnTop = true;
				this.ParentWindow.Topmost = true;
				return;
			}
			customPictureBox.ImageName = "toggle_off";
			this.ParentWindow.EngineInstanceRegistry.IsClientOnTop = false;
			this.ParentWindow.Topmost = false;
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00030CB4 File Offset: 0x0002EEB4
		internal void LateInit()
		{
			if (BlueStacksUIUtils.DictWindows.Keys.Count == 1)
			{
				this.mSyncOperationsButtonGrid.PreviewMouseLeftButtonUp -= this.SyncOperationsButton_PreviewMouseLeftButtonUp;
				this.mSyncOperationsButtonGrid.MouseEnter -= this.Grid_MouseEnter;
				this.mSyncOperationsButtonGrid.Opacity = 0.5;
				this.mSortingGrid.PreviewMouseLeftButtonUp -= this.SortingButton_MouseLeftButtonUp;
				this.mSortingGrid.MouseEnter -= this.Grid_MouseEnter;
				this.mSortingGrid.Opacity = 0.5;
			}
			else
			{
				this.mSortingGrid.PreviewMouseLeftButtonUp -= this.SortingButton_MouseLeftButtonUp;
				this.mSortingGrid.PreviewMouseLeftButtonUp += this.SortingButton_MouseLeftButtonUp;
				this.mSortingGrid.MouseEnter -= this.Grid_MouseEnter;
				this.mSortingGrid.MouseEnter += this.Grid_MouseEnter;
				this.mSortingGrid.Opacity = 1.0;
				if ((BlueStacksUIUtils.sSyncInvolvedInstances.Contains(this.ParentWindow.mVmName) && this.ParentWindow.mIsSyncMaster) || (!BlueStacksUIUtils.sSyncInvolvedInstances.Contains(this.ParentWindow.mVmName) && BlueStacksUIUtils.DictWindows.Keys.Count - BlueStacksUIUtils.sSyncInvolvedInstances.Count > 1))
				{
					this.mSyncOperationsButtonGrid.PreviewMouseLeftButtonUp -= this.SyncOperationsButton_PreviewMouseLeftButtonUp;
					this.mSyncOperationsButtonGrid.PreviewMouseLeftButtonUp += this.SyncOperationsButton_PreviewMouseLeftButtonUp;
					this.mSyncOperationsButtonGrid.MouseEnter -= this.Grid_MouseEnter;
					this.mSyncOperationsButtonGrid.MouseEnter += this.Grid_MouseEnter;
					this.mSyncOperationsButtonGrid.Opacity = 1.0;
				}
				else
				{
					this.mSyncOperationsButtonGrid.PreviewMouseLeftButtonUp -= this.SyncOperationsButton_PreviewMouseLeftButtonUp;
					this.mSyncOperationsButtonGrid.MouseEnter -= this.Grid_MouseEnter;
					this.mSyncOperationsButtonGrid.Opacity = 0.5;
				}
			}
			if (this.ParentWindow.EngineInstanceRegistry.IsClientOnTop)
			{
				this.mPinOnTopToggleButton.ImageName = "toggle_on";
				return;
			}
			this.mPinOnTopToggleButton.ImageName = "toggle_off";
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00007945 File Offset: 0x00005B45
		private void SyncOperationsButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mNCTopBar.mSettingsDropdownPopup.IsOpen = false;
			this.ParentWindow.ShowSynchronizerWindow();
		}

		// Token: 0x040004E3 RID: 1251
		private MainWindow ParentWindow;
	}
}
