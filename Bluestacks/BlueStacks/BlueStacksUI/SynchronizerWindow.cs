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
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200012B RID: 299
	public partial class SynchronizerWindow : CustomWindow
	{
		// Token: 0x06000C00 RID: 3072 RVA: 0x00042F78 File Offset: 0x00041178
		public SynchronizerWindow(MainWindow parent)
		{
			this.ParentWindow = parent;
			base.Owner = parent;
			base.IsShowGLWindow = true;
			this.InitializeComponent();
			string text = WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				WebHelper.GetServerHost(),
				"help_articles"
			})) + "&article=";
			this.mHyperLink.NavigateUri = new Uri(text + "operation_synchronization");
			this.mHyperLink.Inlines.Clear();
			this.mHyperLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_SYNC_HELP", ""));
			BlueStacksUIBinding.Instance.PropertyChanged += this.Binding_PropertyChanged;
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				this.mSyncHelp.Visibility = Visibility.Collapsed;
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00043054 File Offset: 0x00041254
		private void Binding_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "LocaleModel")
			{
				this.mHyperLink.Inlines.Clear();
				this.mHyperLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_SYNC_HELP", ""));
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x000430A4 File Offset: 0x000412A4
		internal void Init()
		{
			this.mIsActiveWindowPresent = false;
			this.mActiveWindowsPanel.Children.Clear();
			foreach (KeyValuePair<string, MainWindow> keyValuePair in BlueStacksUIUtils.DictWindows)
			{
				if (keyValuePair.Key != this.ParentWindow.mVmName && (!BlueStacksUIUtils.sSyncInvolvedInstances.Contains(keyValuePair.Key) || this.ParentWindow.mSelectedInstancesForSync.Contains(keyValuePair.Key)))
				{
					CustomCheckbox customCheckbox = new CustomCheckbox
					{
						Content = SynchronizerWindow.GetInstanceGameOrDisplayName(keyValuePair.Key),
						Tag = keyValuePair.Key
					};
					if (customCheckbox.Image != null)
					{
						customCheckbox.Image.Height = 16.0;
						customCheckbox.Image.Width = 16.0;
					}
					customCheckbox.Height = 25.0;
					customCheckbox.FontSize = 16.0;
					customCheckbox.Margin = new Thickness(12.0, 8.0, 0.0, 0.0);
					if (this.ParentWindow.mSelectedInstancesForSync.Contains(customCheckbox.Tag.ToString()))
					{
						customCheckbox.IsChecked = new bool?(true);
					}
					else
					{
						customCheckbox.IsChecked = new bool?(false);
					}
					customCheckbox.MouseEnter += this.InstanceCheckbox_MouseEnter;
					customCheckbox.MouseLeave += this.InstanceCheckbox_MouseLeave;
					customCheckbox.Checked += this.InstanceCheckbox_Checked;
					customCheckbox.Unchecked += this.InstanceCheckbox_Unchecked;
					this.mActiveWindowsPanel.Children.Add(customCheckbox);
					this.mIsActiveWindowPresent = true;
					this.mActiveWindowsListScrollbar.Visibility = Visibility.Visible;
				}
			}
			if (this.mIsActiveWindowPresent)
			{
				this.mLaunchInstanceManagerBtn.Visibility = Visibility.Collapsed;
				this.mNoActiveWindowsGrid.Visibility = Visibility.Collapsed;
				this.mStartSyncBtn.Visibility = Visibility.Visible;
				if (this.ParentWindow.mIsSynchronisationActive)
				{
					this.mStartSyncBtn.IsEnabled = false;
				}
				else
				{
					this.ToggleStartSyncButton();
				}
				this.ToggleSelectAllCheckboxSelection();
				return;
			}
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				this.Close_MouseLeftButtonUp(null, null);
				return;
			}
			this.mActiveWindowsListScrollbar.Visibility = Visibility.Collapsed;
			this.mNoActiveWindowsGrid.Visibility = Visibility.Visible;
			this.mStartSyncBtn.Visibility = Visibility.Collapsed;
			this.mLaunchInstanceManagerBtn.Visibility = Visibility.Visible;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00043344 File Offset: 0x00041544
		private void InstanceCheckbox_Unchecked(object sender, RoutedEventArgs e)
		{
			if (this.mStopEventFromPropagatingFurther)
			{
				return;
			}
			this.mStopEventFromPropagatingFurther = true;
			CustomCheckbox customCheckbox = sender as CustomCheckbox;
			customCheckbox.IsChecked = new bool?(false);
			this.ParentWindow.mSelectedInstancesForSync.Remove(customCheckbox.Tag.ToString());
			this.ToggleSelectAllCheckboxSelection();
			if (this.ParentWindow.mIsSynchronisationActive)
			{
				HTTPUtils.SendRequestToEngineAsync("stopSyncConsumer", null, customCheckbox.Tag.ToString(), 0, null, false, 1, 0);
				BlueStacksUIUtils.DictWindows[customCheckbox.Tag.ToString()]._TopBar.HideSyncPanel();
				if (BlueStacksUIUtils.sSyncInvolvedInstances.Contains(customCheckbox.Tag.ToString()))
				{
					BlueStacksUIUtils.sSyncInvolvedInstances.Remove(customCheckbox.Tag.ToString());
				}
				if (this.ParentWindow.mSelectedInstancesForSync.Count == 0)
				{
					this.ParentWindow.mIsSynchronisationActive = false;
					this.ParentWindow.mIsSyncMaster = false;
					if (BlueStacksUIUtils.sSyncInvolvedInstances.Contains(this.ParentWindow.mVmName))
					{
						BlueStacksUIUtils.sSyncInvolvedInstances.Remove(this.ParentWindow.mVmName);
					}
					this.ParentWindow._TopBar.HideSyncPanel();
					this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("stopOperationsSync", new Dictionary<string, string>());
				}
				this.UpdateOtherSyncWindows();
			}
			if (!this.ParentWindow.mIsSynchronisationActive)
			{
				this.ToggleStartSyncButton();
			}
			this.mStopEventFromPropagatingFurther = false;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x000434B0 File Offset: 0x000416B0
		private void InstanceCheckbox_Checked(object sender, RoutedEventArgs e)
		{
			if (this.mStopEventFromPropagatingFurther)
			{
				return;
			}
			this.mStopEventFromPropagatingFurther = true;
			CustomCheckbox customCheckbox = sender as CustomCheckbox;
			customCheckbox.IsChecked = new bool?(true);
			this.ParentWindow.mSelectedInstancesForSync.Add(customCheckbox.Tag.ToString());
			this.ToggleSelectAllCheckboxSelection();
			if (this.ParentWindow.mIsSynchronisationActive)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string> { 
				{
					"instance",
					this.ParentWindow.mVmName
				} };
				HTTPUtils.SendRequestToEngineAsync("startSyncConsumer", dictionary, BlueStacksUIUtils.DictWindows[(sender as CustomCheckbox).Tag.ToString()].mVmName, 0, null, false, 1, 0);
				BlueStacksUIUtils.DictWindows[customCheckbox.Tag.ToString()]._TopBar.ShowSyncPanel(false);
				if (!BlueStacksUIUtils.sSyncInvolvedInstances.Contains(customCheckbox.Tag.ToString()))
				{
					BlueStacksUIUtils.sSyncInvolvedInstances.Add(customCheckbox.Tag.ToString());
				}
				this.UpdateOtherSyncWindows();
			}
			else
			{
				this.ToggleStartSyncButton();
			}
			this.mStopEventFromPropagatingFurther = false;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x000435C0 File Offset: 0x000417C0
		private void mSelectAll_Checked(object sender, RoutedEventArgs e)
		{
			if (this.mStopEventFromPropagatingFurther)
			{
				return;
			}
			this.mStopEventFromPropagatingFurther = true;
			foreach (object obj in this.mActiveWindowsPanel.Children)
			{
				CustomCheckbox customCheckbox = (CustomCheckbox)obj;
				customCheckbox.IsChecked = new bool?(true);
				if (!this.ParentWindow.mSelectedInstancesForSync.Contains(customCheckbox.Tag.ToString()))
				{
					this.ParentWindow.mSelectedInstancesForSync.Add(customCheckbox.Tag.ToString());
					if (this.ParentWindow.mIsSynchronisationActive)
					{
						Dictionary<string, string> dictionary = new Dictionary<string, string> { 
						{
							"instance",
							this.ParentWindow.mVmName
						} };
						HTTPUtils.SendRequestToEngineAsync("startSyncConsumer", dictionary, customCheckbox.Tag.ToString(), 0, null, false, 1, 0);
						BlueStacksUIUtils.DictWindows[customCheckbox.Tag.ToString()]._TopBar.ShowSyncPanel(false);
						if (!BlueStacksUIUtils.sSyncInvolvedInstances.Contains(customCheckbox.Tag.ToString()))
						{
							BlueStacksUIUtils.sSyncInvolvedInstances.Add(customCheckbox.Tag.ToString());
						}
						this.UpdateOtherSyncWindows();
					}
				}
			}
			this.ToggleStartSyncButton();
			this.mStopEventFromPropagatingFurther = false;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0004371C File Offset: 0x0004191C
		private void mSelectAll_Unchecked(object sender, RoutedEventArgs e)
		{
			if (this.mStopEventFromPropagatingFurther)
			{
				return;
			}
			this.mStopEventFromPropagatingFurther = true;
			foreach (object obj in this.mActiveWindowsPanel.Children)
			{
				CustomCheckbox customCheckbox = (CustomCheckbox)obj;
				customCheckbox.IsChecked = new bool?(false);
				if (this.ParentWindow.mSelectedInstancesForSync.Contains(customCheckbox.Tag.ToString()))
				{
					this.ParentWindow.mSelectedInstancesForSync.Remove(customCheckbox.Tag.ToString());
					if (this.ParentWindow.mIsSynchronisationActive)
					{
						HTTPUtils.SendRequestToEngineAsync("stopSyncConsumer", null, customCheckbox.Tag.ToString(), 0, null, false, 1, 0);
						BlueStacksUIUtils.DictWindows[customCheckbox.Tag.ToString()]._TopBar.HideSyncPanel();
						if (BlueStacksUIUtils.sSyncInvolvedInstances.Contains(customCheckbox.Tag.ToString()))
						{
							BlueStacksUIUtils.sSyncInvolvedInstances.Remove(customCheckbox.Tag.ToString());
						}
					}
				}
			}
			if (this.ParentWindow.mIsSynchronisationActive)
			{
				this.ParentWindow.mIsSynchronisationActive = false;
				this.ParentWindow.mIsSyncMaster = false;
				if (BlueStacksUIUtils.sSyncInvolvedInstances.Contains(this.ParentWindow.mVmName))
				{
					BlueStacksUIUtils.sSyncInvolvedInstances.Remove(this.ParentWindow.mVmName);
				}
				this.ParentWindow._TopBar.HideSyncPanel();
				this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("stopOperationsSync", new Dictionary<string, string>());
				this.UpdateOtherSyncWindows();
			}
			this.ToggleStartSyncButton();
			this.mStopEventFromPropagatingFurther = false;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00009A6D File Offset: 0x00007C6D
		private void InstanceCheckbox_MouseLeave(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as CustomCheckbox, Control.BackgroundProperty, "SettingsWindowBackground");
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00009A84 File Offset: 0x00007C84
		private void InstanceCheckbox_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as CustomCheckbox, Control.BackgroundProperty, "GameControlNavigationBackgroundColor");
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
		private void Topbar_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (!e.OriginalSource.GetType().Equals(typeof(CustomPictureBox)))
			{
				try
				{
					base.DragMove();
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x000438D4 File Offset: 0x00041AD4
		private void mStartSyncBtn_Click(object sender, RoutedEventArgs e)
		{
			this.mStartSyncBtn.IsEnabled = false;
			this.ParentWindow._TopBar.ShowSyncPanel(true);
			this.ParentWindow.mIsSyncMaster = true;
			if (!RegistryManager.Instance.IsSynchronizerUsedStatSent)
			{
				ClientStats.SendMiscellaneousStatsAsync("MultipleInstancesSynced", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null, null, null);
				RegistryManager.Instance.IsSynchronizerUsedStatSent = true;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			IEnumerable<CustomCheckbox> enumerable = this.mActiveWindowsPanel.Children.OfType<CustomCheckbox>().Where(delegate(CustomCheckbox _)
			{
				bool? isChecked = _.IsChecked;
				bool flag = true;
				return (isChecked.GetValueOrDefault() == flag) & (isChecked != null);
			});
			if (enumerable.Any<CustomCheckbox>())
			{
				this.ParentWindow.mIsSynchronisationActive = true;
				dictionary.Add("instances", string.Join(",", enumerable.Select((CustomCheckbox _) => _.Tag.ToString()).ToArray<string>()));
				this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("startOperationsSync", dictionary);
				enumerable.ToList<CustomCheckbox>().ForEach(delegate(CustomCheckbox customCheckbox)
				{
					BlueStacksUIUtils.DictWindows[customCheckbox.Tag.ToString()]._TopBar.ShowSyncPanel(false);
				});
			}
			foreach (CustomCheckbox customCheckbox2 in enumerable.ToList<CustomCheckbox>())
			{
				if (!BlueStacksUIUtils.sSyncInvolvedInstances.Contains(customCheckbox2.Tag.ToString()))
				{
					BlueStacksUIUtils.sSyncInvolvedInstances.Add(customCheckbox2.Tag.ToString());
				}
			}
			if (!BlueStacksUIUtils.sSyncInvolvedInstances.Contains(this.ParentWindow.mVmName))
			{
				BlueStacksUIUtils.sSyncInvolvedInstances.Add(this.ParentWindow.mVmName);
			}
			this.UpdateOtherSyncWindows();
			this.Close_MouseLeftButtonUp(null, null);
			if (RegistryManager.Instance.IsShowToastNotification)
			{
				this.ParentWindow.ShowGeneralToast(LocaleStrings.GetLocalizedString("STRING_SYNC_STARTED", ""));
			}
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00009A9B File Offset: 0x00007C9B
		private void Close_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			base.Hide();
			this.ShowWithParentWindow = false;
			if (this.ParentWindow != null)
			{
				this.ParentWindow.Focus();
			}
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0004298C File Offset: 0x00040B8C
		private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
		{
			try
			{
				Logger.Info("Opening url: " + e.Uri.AbsoluteUri);
				BlueStacksUIUtils.OpenUrl(e.Uri.AbsoluteUri);
				e.Handled = true;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in opening url" + ex.ToString());
			}
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00043AF4 File Offset: 0x00041CF4
		private void mLaunchInstanceManagerBtn_Click(object sender, RoutedEventArgs e)
		{
			BlueStacksUIUtils.LaunchMultiInstanceManager();
			ClientStats.SendMiscellaneousStatsAsync("syncWindow", RegistryManager.Instance.UserGuid, "MultiInstance", "shortcut", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00009ABE File Offset: 0x00007CBE
		private void ToggleStartSyncButton()
		{
			if (this.ParentWindow.mSelectedInstancesForSync.Count > 0)
			{
				this.mStartSyncBtn.IsEnabled = true;
				return;
			}
			this.mStartSyncBtn.IsEnabled = false;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00043B44 File Offset: 0x00041D44
		private void ToggleSelectAllCheckboxSelection()
		{
			this.mStopEventFromPropagatingFurther = true;
			if (this.ParentWindow.mSelectedInstancesForSync.Count == this.mActiveWindowsPanel.Children.Count)
			{
				this.mSelectAllCheckbox.IsChecked = new bool?(true);
			}
			else
			{
				this.mSelectAllCheckbox.IsChecked = new bool?(false);
			}
			this.mStopEventFromPropagatingFurther = false;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00043BA8 File Offset: 0x00041DA8
		private void SynchronizerWindow_Activated(object sender, EventArgs e)
		{
			if (this.mActiveWindowsPanel.Children.Count == 0)
			{
				if (FeatureManager.Instance.IsCustomUIForNCSoft)
				{
					this.Close_MouseLeftButtonUp(null, null);
				}
				else
				{
					this.mIsActiveWindowPresent = false;
					this.mActiveWindowsListScrollbar.Visibility = Visibility.Collapsed;
					this.mStartSyncBtn.Visibility = Visibility.Collapsed;
					this.mNoActiveWindowsGrid.Visibility = Visibility.Visible;
					this.mLaunchInstanceManagerBtn.Visibility = Visibility.Visible;
					this.mNoActiveWindowsGrid.Height = double.NaN;
					base.SizeToContent = SizeToContent.WidthAndHeight;
				}
			}
			base.Left = this.ParentWindow.Left + (this.ParentWindow.Width - base.Width) / 2.0;
			base.Top = this.ParentWindow.Top + (this.ParentWindow.Height - base.Height) / 2.0;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00043C8C File Offset: 0x00041E8C
		internal void PauseAllSyncOperations()
		{
			if (this.mStopEventFromPropagatingFurther)
			{
				return;
			}
			this.mStopEventFromPropagatingFurther = true;
			foreach (string text in this.ParentWindow.mSelectedInstancesForSync)
			{
				BlueStacksUIUtils.DictWindows[text]._TopBar.HideSyncPanel();
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string> { { "pause", "true" } };
			HTTPUtils.SendRequestToEngineAsync("playPauseSync", dictionary, this.ParentWindow.mVmName, 0, null, false, 1, 0);
			this.mStopEventFromPropagatingFurther = false;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00043D3C File Offset: 0x00041F3C
		internal void StopAllSyncOperations()
		{
			if (this.mStopEventFromPropagatingFurther)
			{
				return;
			}
			this.mStopEventFromPropagatingFurther = true;
			this.ParentWindow.mIsSynchronisationActive = false;
			this.ParentWindow.mIsSyncMaster = false;
			foreach (string text in this.ParentWindow.mSelectedInstancesForSync)
			{
				BlueStacksUIUtils.DictWindows[text]._TopBar.HideSyncPanel();
				if (BlueStacksUIUtils.sSyncInvolvedInstances.Contains(text))
				{
					BlueStacksUIUtils.sSyncInvolvedInstances.Remove(text);
				}
			}
			if (BlueStacksUIUtils.sSyncInvolvedInstances.Contains(this.ParentWindow.mVmName))
			{
				BlueStacksUIUtils.sSyncInvolvedInstances.Remove(this.ParentWindow.mVmName);
			}
			this.UpdateOtherSyncWindows();
			this.ParentWindow.mSelectedInstancesForSync.Clear();
			this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("stopOperationsSync", new Dictionary<string, string>());
			this.Init();
			this.mStopEventFromPropagatingFurther = false;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00043E50 File Offset: 0x00042050
		internal void PlayAllSyncOperations()
		{
			if (this.mStopEventFromPropagatingFurther)
			{
				return;
			}
			this.mStopEventFromPropagatingFurther = true;
			foreach (string text in this.ParentWindow.mSelectedInstancesForSync)
			{
				BlueStacksUIUtils.DictWindows[text]._TopBar.ShowSyncPanel(false);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string> { { "pause", "false" } };
			HTTPUtils.SendRequestToEngineAsync("playPauseSync", dictionary, this.ParentWindow.mVmName, 0, null, false, 1, 0);
			this.mStopEventFromPropagatingFurther = false;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00043F00 File Offset: 0x00042100
		private void UpdateOtherSyncWindows()
		{
			try
			{
				base.Dispatcher.Invoke(new Action(delegate
				{
					foreach (KeyValuePair<string, MainWindow> keyValuePair in BlueStacksUIUtils.DictWindows)
					{
						if (keyValuePair.Key != this.ParentWindow.mVmName && keyValuePair.Value.mSynchronizerWindow != null && keyValuePair.Value.mSynchronizerWindow.IsVisible)
						{
							keyValuePair.Value.mSynchronizerWindow.Init();
						}
					}
				}), new object[0]);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in updating instances for sync operation: " + ex.ToString());
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00043F58 File Offset: 0x00042158
		private static string GetInstanceGameOrDisplayName(string vmName)
		{
			string appName = BlueStacksUIUtils.DictWindows[vmName]._TopBar.AppName;
			string characterName = BlueStacksUIUtils.DictWindows[vmName]._TopBar.CharacterName;
			string text;
			if (!string.IsNullOrEmpty(appName) && !string.IsNullOrEmpty(characterName))
			{
				text = appName + " " + characterName;
			}
			else
			{
				text = Utils.GetDisplayName(vmName, "bgp64");
			}
			return text;
		}

		// Token: 0x04000764 RID: 1892
		private MainWindow ParentWindow;

		// Token: 0x04000765 RID: 1893
		private bool mIsActiveWindowPresent;

		// Token: 0x04000766 RID: 1894
		private bool mStopEventFromPropagatingFurther;
	}
}


