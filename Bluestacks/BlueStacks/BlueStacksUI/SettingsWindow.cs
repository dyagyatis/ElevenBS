using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000110 RID: 272
	public class SettingsWindow : SettingsWindowBase
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x000094B2 File Offset: 0x000076B2
		public MainWindow ParentWindow { get; }

		// Token: 0x06000B6F RID: 2927 RVA: 0x0003F964 File Offset: 0x0003DB64
		public SettingsWindow(MainWindow window, string startUpTab)
		{
			this.ParentWindow = window;
			base.SettingsControlNameList.Add("STRING_DISPLAY_SETTINGS");
			base.SettingsControlNameList.Add("STRING_ENGINE_SETTING");
			if (window != null)
			{
				if (window.mGuestBootCompleted)
				{

				}
				if (window.mCommonHandler.mShortcutsConfigInstance != null)
				{

				}
				else
				{
					Logger.Warning("Not showing shortcuts settings as the config instance is null");
				}
			}
			base.SettingsControlNameList.Add("STRING_ABOUT_SETTING");
			this.UpdateSettingsListAndStartTabForCustomOEMs();
			base.Loaded += delegate(object sender, RoutedEventArgs e)
			{
				this.SettingsWindow_Loaded(window);
			};
			if (!string.IsNullOrEmpty(startUpTab))
			{
				base.StartUpTab = startUpTab;
			}
			this.CreateAllButtons(base.StartUpTab);
			this.ChangeSettingsTab(window, base.StartUpTab);
		}

        // Token: 0x06000B70 RID: 2928 RVA: 0x0003FAB8 File Offset: 0x0003DCB8
        public void ChangeSettingsTab(MainWindow window, string tab)
        {
            // ЖЕСТКИЙ ПЕРЕХВАТ: Если эмулятор просит открыть вкладку, 
            // для которой мы удалили кнопку слева (например, настройки игры),
            // принудительно заменяем приказ на открытие вкладки "Экран".
            if (this.mSettingsButtons != null && !this.mSettingsButtons.ContainsKey(tab))
            {
                tab = "STRING_DISPLAY_SETTINGS";
            }

            UserControl userControl = this.GetUserControl(tab, window);
            if (userControl == null)
            {
                userControl = this.GetUserControl("STRING_DISPLAY_SETTINGS", window);
                tab = "STRING_DISPLAY_SETTINGS";
            }

            base.AddControlInGridAndDict(tab, userControl);
            base.BringToFront(userControl);

            // Теперь кнопка точно найдется и подсветится
            if (this.mSettingsButtons != null && this.mSettingsButtons.ContainsKey(tab))
            {
                if (!this.mSettingsButtons[tab].IsSelected)
                {
                    this.mSettingsButtons[tab].IsSelected = true;
                    this.mSettingsButtons[tab].IsEnabled = true;
                }
            }
        }

        // Token: 0x06000B71 RID: 2929 RVA: 0x0003FB24 File Offset: 0x0003DD24
        public void UpdateSettingsListAndStartTabForCustomOEMs()
		{
			if (FeatureManager.Instance.IsCustomUIForDMM)
			{
				base.SettingsControlNameList = new List<string> { "STRING_DISPLAY_SETTINGS", "STRING_ENGINE_SETTING", "STRING_SCREENSHOT" };
				return;
			}
			if (FeatureManager.Instance.IsCustomUIForDMMSandbox)
			{
				base.SettingsControlNameList = new List<string> { "STRING_ABOUT_SETTING" };
				base.StartUpTab = "STRING_ABOUT_SETTING";
				return;
			}
			if (string.Equals(Oem.Instance.OEM, "yoozoo", StringComparison.InvariantCulture))
			{
				base.SettingsControlNameList = new List<string> { "STRING_DISPLAY_SETTINGS", "STRING_ENGINE_SETTING", "STRING_PREFERENCES" };
				return;
			}
			if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
			{
				base.SettingsControlNameList = new List<string> { "STRING_DISPLAY_SETTINGS", "STRING_ENGINE_SETTING", "STRING_ABOUT_SETTING" };
				return;
			}
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				base.SettingsControlNameList = new List<string> { "STRING_DISPLAY_SETTINGS", "STRING_ENGINE_SETTING", "STRING_PREFERENCES", "STRING_SHORTCUT_KEY_SETTINGS", "STRING_USER_DATA_SETTINGS" };
			}
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0003FC64 File Offset: 0x0003DE64
		private UserControl GetUserControl(string controlName, MainWindow window)
		{
			switch (controlName)
			{
				case "STRING_NOTIFICATION":
					return new NotificationsSettings(window);
				case "STRING_ENGINE_SETTING":
					return SettingsWindow.GetEngineView(window);
				case "STRING_DISPLAY_SETTINGS":
					return new DisplaySettingsControl(window);
				case "STRING_ADVANCED":
					return new DeviceProfileControl(window);
				case "STRING_SCREENSHOT":
					return new DMMScreenshotSettingControl(window);
				case "STRING_GAME_SETTINGS":
					return SettingsWindow.GetGameSettingView(window);
				case "STRING_USER_DATA_SETTINGS":
					return new BackupRestoreSettingsControl(window);
				case "STRING_SHORTCUT_KEY_SETTINGS":
					return new ShortcutKeysControl(window, this);
				case "STRING_PREFERENCES":
					return new PreferencesSettingsControl(window);
				case "STRING_ABOUT_SETTING":
					return new AboutSettingsControl(window, this);
				default:
					return null;
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0003FE28 File Offset: 0x0003E028
		private static GameSettingView GetGameSettingView(MainWindow window)
		{
			GameSettingViewModel gameSettingViewModel = new GameSettingViewModel(window);
			GameSettingView gameSettingView = new GameSettingView
			{
				Visibility = Visibility.Collapsed,
				DataContext = gameSettingViewModel
			};
			gameSettingViewModel.View = gameSettingView;
			return gameSettingView;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0003FE58 File Offset: 0x0003E058
		private static EngineSettingBase GetEngineView(MainWindow window)
		{
			EngineSettingBase engineSettingBase = new EngineSettingBase
			{
				Visibility = Visibility.Collapsed
			};
			EngineSettingViewModel engineSettingViewModel = new EngineSettingViewModel(window, window.mVmName, engineSettingBase);
			engineSettingBase.DataContext = engineSettingViewModel;
			return engineSettingBase;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0003FE88 File Offset: 0x0003E088
		private void SettingsWindow_Loaded(MainWindow window)
		{
			Window.GetWindow(this).Closing += this.SettingWindow_Closing;
			new Thread((ThreadStart)delegate
			{
				Thread.Sleep(500);
				using (List<string>.Enumerator enumerator = this.SettingsControlNameList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string settingName = enumerator.Current;
						if (!string.Equals(settingName, this.StartUpTab, StringComparison.InvariantCulture))
						{
							this.Dispatcher.Invoke(new Action(delegate
							{
								UserControl userControl = this.GetUserControl(settingName, window);
								if (userControl != null)
								{
									this.AddControlInGridAndDict(settingName, userControl);
									foreach (object obj in this.SettingsWindowStackPanel.Children)
									{
										CustomSettingsButton customSettingsButton = (CustomSettingsButton)obj;
										if (customSettingsButton.Name == settingName)
										{
											customSettingsButton.IsEnabled = true;
										}
									}
								}
							}), new object[0]);
						}
					}
				}
			})
			{
				IsBackground = true
			}.Start();
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0003FEDC File Offset: 0x0003E0DC
		private void SettingWindow_Closing(object sender, CancelEventArgs e)
		{
			try
			{
				MainWindow.CloseSettingsWindow(null);
				if (this.mIsShortcutEdited && this.mIsShortcutSaveBtnEnabled)
				{
					CommonHandlers.ReloadShortcutsForAllInstances();
				}
			}
			catch (Exception ex)
			{
				string text = "Exception in SettingsWindowClosing. Exception: ";
				Exception ex2 = ex;
				Logger.Error(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0003FF38 File Offset: 0x0003E138
		private void CreateAllButtons(string mstartUpTab)
		{
			foreach (string text in base.SettingsControlNameList)
			{
				CustomSettingsButton customSettingsButton = new CustomSettingsButton
				{
					Name = text,
					Group = "Settings"
				};
				this.mSettingsButtons.Add(text, customSettingsButton);
				TextBlock textBlock = new TextBlock
				{
					FontSize = 15.0,
					TextWrapping = TextWrapping.Wrap
				};
				BlueStacksUIBinding.Bind(textBlock, text, "");
				customSettingsButton.Content = textBlock;
				customSettingsButton.MinHeight = 40.0;
				customSettingsButton.FontWeight = FontWeights.Normal;
				customSettingsButton.IsTabStop = false;
				customSettingsButton.FocusVisualStyle = null;
				customSettingsButton.IsEnabled = false;
				customSettingsButton.PreviewMouseDown += this.ValidateAndSwitchTab;
				base.SettingsWindowStackPanel.Children.Add(customSettingsButton);
				if (mstartUpTab == text)
				{
					customSettingsButton.IsEnabled = true;
					customSettingsButton.IsSelected = true;
				}
			}
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00040048 File Offset: 0x0003E248
		private void ValidateAndSwitchTab(object sender, MouseButtonEventArgs args)
		{
			CustomSettingsButton customSettingsButton = sender as CustomSettingsButton;
			if (base.SettingsWindowControlsDict[customSettingsButton.Name].GetType() == base.visibleControl.GetType())
			{
				return;
			}
			EngineSettingBase engineSettingBase = base.visibleControl as EngineSettingBase;
			if (engineSettingBase != null)
			{
				EngineSettingBaseViewModel engineSettingBaseViewModel = engineSettingBase.DataContext as EngineSettingBaseViewModel;
				if (engineSettingBaseViewModel != null)
				{
					if (engineSettingBaseViewModel.Status == Status.Progress)
					{
						Logger.Info("Compatibility check is running");
						return;
					}
					if (engineSettingBaseViewModel.IsDirty())
					{
						CustomMessageWindow customMessageWindow = new CustomMessageWindow();
						customMessageWindow.Owner = engineSettingBaseViewModel.Owner;
						customMessageWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
						BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_DISCARD_CHANGES", "");
						BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_SETTING_TAB_CHANGE_MESSAGE", "");
						customMessageWindow.AddButton(ButtonColors.Blue, "STRING_NO", delegate(object o, EventArgs e)
						{
							args.Handled = true;
						}, null, false, null);
						customMessageWindow.AddButton(ButtonColors.White, "STRING_DISCARD_CHANGES", delegate(object o, EventArgs e)
						{
							this.SettingsBtn_Click(sender, null);
						}, null, false, null);
						customMessageWindow.ShowDialog();
						return;
					}
					base.SettingsBtn_Click(sender, null);
					return;
				}
			}
			UserControl userControl = base.visibleControl;
			DisplaySettingsControl displaySetting = userControl as DisplaySettingsControl;
			if (displaySetting != null && displaySetting.IsDirty())
			{
				CustomMessageWindow customMessageWindow2 = new CustomMessageWindow();
				customMessageWindow2.Owner = displaySetting.ParentWindow;
				customMessageWindow2.WindowStartupLocation = WindowStartupLocation.CenterOwner;
				BlueStacksUIBinding.Bind(customMessageWindow2.TitleTextBlock, "STRING_DISCARD_CHANGES", "");
				BlueStacksUIBinding.Bind(customMessageWindow2.BodyTextBlock, "STRING_SETTING_TAB_CHANGE_MESSAGE", "");
				customMessageWindow2.AddButton(ButtonColors.Blue, "STRING_NO", delegate(object o, EventArgs e)
				{
					args.Handled = true;
				}, null, false, null);
				customMessageWindow2.AddButton(ButtonColors.White, "STRING_DISCARD_CHANGES", delegate(object o, EventArgs e)
				{
					displaySetting.DiscardCurrentChangingModel();
					this.SettingsBtn_Click(sender, null);
				}, null, false, null);
				customMessageWindow2.ShowDialog();
				return;
			}
			GameSettingView gameSettingView = base.visibleControl as GameSettingView;
			if (gameSettingView != null)
			{
				object dataContext = gameSettingView.DataContext;
				GameSettingViewModel gameSettingViewModel = dataContext as GameSettingViewModel;
				if (gameSettingViewModel != null && gameSettingViewModel.IsDirty())
				{
					CustomMessageWindow customMessageWindow3 = new CustomMessageWindow();
					customMessageWindow3.Owner = this.ParentWindow;
					customMessageWindow3.WindowStartupLocation = WindowStartupLocation.CenterOwner;
					BlueStacksUIBinding.Bind(customMessageWindow3.TitleTextBlock, "STRING_DISCARD_CHANGES", "");
					BlueStacksUIBinding.Bind(customMessageWindow3.BodyTextBlock, "STRING_SETTING_TAB_CHANGE_MESSAGE", "");
					customMessageWindow3.AddButton(ButtonColors.Blue, "STRING_NO", delegate(object o, EventArgs e)
					{
						args.Handled = true;
					}, null, false, null);
					customMessageWindow3.AddButton(ButtonColors.White, "STRING_DISCARD_CHANGES", delegate(object o, EventArgs e)
					{
						gameSettingViewModel.Reset();
						gameSettingViewModel.Init();
						this.SettingsBtn_Click(sender, null);
					}, null, false, null);
					customMessageWindow3.ShowDialog();
					return;
				}
			}
			userControl = base.visibleControl;
			DeviceProfileControl deviceSetting = userControl as DeviceProfileControl;
			if (deviceSetting != null && deviceSetting.IsDirty())
			{
				CustomMessageWindow customMessageWindow4 = new CustomMessageWindow();
				customMessageWindow4.Owner = this.ParentWindow;
				customMessageWindow4.WindowStartupLocation = WindowStartupLocation.CenterOwner;
				BlueStacksUIBinding.Bind(customMessageWindow4.TitleTextBlock, "STRING_DISCARD_CHANGES", "");
				BlueStacksUIBinding.Bind(customMessageWindow4.BodyTextBlock, "STRING_SETTING_TAB_CHANGE_MESSAGE", "");
				customMessageWindow4.AddButton(ButtonColors.Blue, "STRING_NO", delegate(object o, EventArgs e)
				{
					args.Handled = true;
				}, null, false, null);
				customMessageWindow4.AddButton(ButtonColors.White, "STRING_DISCARD_CHANGES", delegate(object o, EventArgs e)
				{
					deviceSetting.Init();
					this.SettingsBtn_Click(sender, null);
				}, null, false, null);
				customMessageWindow4.ShowDialog();
				return;
			}
			base.SettingsBtn_Click(sender, null);
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x000094BA File Offset: 0x000076BA
		protected override void SetPopupOffset()
		{
			new Thread((ThreadStart)delegate
			{
				base.Dispatcher.Invoke(new Action(delegate
				{
					if (this.ParentWindow.mTopBar.mSnailMode == PerformanceState.VtxDisabled && !base.IsVtxLearned && base.CheckWidth())
					{
						base.EnableVTPopup.HorizontalOffset = base.SettingsWindowStackPanel.ActualWidth;
						base.EnableVTPopup.Width = base.SettingsWindowGrid.ActualWidth;
						base.EnableVTPopup.IsOpen = true;
						base.EnableVTPopup.StaysOpen = true;
					}
				}), DispatcherPriority.Render, new object[0]);
			})
			{
				IsBackground = true
			}.Start();
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x00040410 File Offset: 0x0003E610
		public override void CloseButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked settings menu close button");
			bool staysOpen = false;
			bool hasChanges = false;
			UserControl visibleControl = base.visibleControl;
			EngineSettingBase engineSettingBase = visibleControl as EngineSettingBase;
			if (engineSettingBase == null)
			{
				DisplaySettingsControl displaySettingsControl = visibleControl as DisplaySettingsControl;
				if (displaySettingsControl == null)
				{
					GameSettingView gameSettingView = visibleControl as GameSettingView;
					if (gameSettingView == null)
					{
						DeviceProfileControl deviceProfileControl = visibleControl as DeviceProfileControl;
						if (deviceProfileControl != null)
						{
							hasChanges = deviceProfileControl.IsDirty();
						}
					}
					else
					{
						GameSettingViewModel gameSettingViewModel = gameSettingView.DataContext as GameSettingViewModel;
						hasChanges = gameSettingViewModel.IsDirty();
					}
				}
				else
				{
					hasChanges = displaySettingsControl.IsDirty();
				}
			}
			else
			{
				EngineSettingViewModel engineSettingViewModel = engineSettingBase.DataContext as EngineSettingViewModel;
				if (engineSettingViewModel.Status == Status.Progress)
				{
					Logger.Info("Compatibility check is running");
					return;
				}
				hasChanges = engineSettingViewModel.IsDirty();
			}
			if (hasChanges)
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_DISCARD_CHANGES", "");
				BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_SETTING_CLOSE_MESSAGE", ""), new object[] { "bluestacks" }), "");
				customMessageWindow.AddButton(ButtonColors.Blue, "STRING_NO", delegate(object o, EventArgs evt)
				{
				}, null, false, null);
				customMessageWindow.AddButton(ButtonColors.White, "STRING_DISCARD_CHANGES", delegate(object o, EventArgs evt)
				{
					GameSettingViewModel gameSettingViewModel2 = this.visibleControl.DataContext as GameSettingViewModel;
					if (gameSettingViewModel2 != null)
					{
						gameSettingViewModel2.Reset();
					}
					hasChanges = false;
				}, null, false, null);
				customMessageWindow.Owner = this.ParentWindow;
				customMessageWindow.ShowDialog();
			}
			if (hasChanges)
			{
				return;
			}
			GrmHandler.RequirementConfigUpdated(this.ParentWindow.mVmName);
			if (this.mIsShortcutEdited && this.mIsShortcutSaveBtnEnabled)
			{
				CustomMessageWindow customMessageWindow2 = new CustomMessageWindow();
				BlueStacksUIBinding.Bind(customMessageWindow2.TitleTextBlock, "STRING_SAVE_CHANGES_QUESTION", "");
				BlueStacksUIBinding.Bind(customMessageWindow2.BodyTextBlock, "STRING_UNSAVED_CHANGES", "");
				customMessageWindow2.AddButton(ButtonColors.Blue, "STRING_SAVE_CHANGES", delegate(object o, EventArgs evt)
				{
					this.ParentWindow.mCommonHandler.SaveAndReloadShortcuts();
					this.mIsShortcutEdited = false;
				}, null, false, null);
				customMessageWindow2.AddButton(ButtonColors.White, "STRING_DISCARD", delegate(object o, EventArgs evt)
				{
					CommonHandlers.ReloadShortcutsForAllInstances();
				}, null, false, null);
				customMessageWindow2.Owner = this.ParentWindow;
				customMessageWindow2.CloseButton.PreviewMouseLeftButtonUp += delegate(object o, MouseButtonEventArgs evt)
				{
					staysOpen = true;
				};
				customMessageWindow2.ShowDialog();
			}
			else if (this.mDuplicateShortcutsList.Count > 0)
			{
				CommonHandlers.ReloadShortcutsForAllInstances();
			}
			if (staysOpen)
			{
				return;
			}
			BlueStacksUIUtils.CloseContainerWindow(this);
		}

		// Token: 0x040006F0 RID: 1776
		internal CustomSettingsButton updateButton;

		// Token: 0x040006F1 RID: 1777
		internal CustomSettingsButton gameSettingsButton;

		// Token: 0x040006F2 RID: 1778
		internal bool mIsShortcutEdited;

		// Token: 0x040006F3 RID: 1779
		internal bool mIsShortcutSaveBtnEnabled;

		// Token: 0x040006F4 RID: 1780
		internal List<string> mDuplicateShortcutsList = new List<string>();

		// Token: 0x040006F5 RID: 1781
		internal Dictionary<string, CustomSettingsButton> mSettingsButtons = new Dictionary<string, CustomSettingsButton>();
	}
}

