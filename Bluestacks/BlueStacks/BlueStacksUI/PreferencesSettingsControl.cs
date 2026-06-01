using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001B4 RID: 436
	public partial class PreferencesSettingsControl : UserControl
	{
		// Token: 0x06001155 RID: 4437 RVA: 0x0006C6C0 File Offset: 0x0006A8C0
		public PreferencesSettingsControl(MainWindow window)
		{
			this.InitializeComponent();
			this.mChangePrefGrid.Visibility = Visibility.Visible;
			this.mChangeLocaleGrid.Visibility = Visibility.Collapsed;
			this.ParentWindow = window;
			base.Visibility = Visibility.Hidden;
			this.InitSettings();
			this.AddLanguages();
			this.AddQuitOptions();
			if (!FeatureManager.Instance.IsShowLanguagePreference)
			{
				this.mLanguageSettingsGrid.Visibility = Visibility.Collapsed;
				this.mLanguagePreferencePaddingGrid.Visibility = Visibility.Collapsed;
			}
			if (!FeatureManager.Instance.IsShowDesktopShortcutPreference)
			{
				this.mAddDesktopShortcuts.Visibility = Visibility.Collapsed;
			}
			if (!FeatureManager.Instance.IsShowGamingSummaryPreference)
			{
				this.mShowGamingSummary.Visibility = Visibility.Collapsed;
			}
			if (!FeatureManager.Instance.IsShowPerformancePreference)
			{
				this.mPerformancePreference.Visibility = Visibility.Collapsed;
				this.mPerformancePreferencePaddingGrid.Visibility = Visibility.Collapsed;
			}
			if (!FeatureManager.Instance.IsShowDiscordPreference)
			{
				this.mDiscordCheckBox.Visibility = Visibility.Collapsed;
			}
			if (!FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				this.mQuitOptionsGrid.Visibility = Visibility.Collapsed;
			}
			this.mScrollBar.ScrollChanged += BluestacksUIColor.ScrollBarScrollChanged;
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0006C7DC File Offset: 0x0006A9DC
		private void AddQuitOptions()
		{
			ComboBoxItem comboBoxItem = null;
			foreach (string text in LocaleStringsConstants.ExitOptions)
			{
				ComboBoxItem comboBoxItem2 = new ComboBoxItem
				{
					Content = LocaleStrings.GetLocalizedString(text, ""),
					Tag = text
				};
				this.mQuitOptionsComboBox.Items.Add(comboBoxItem2);
				if (text == RegistryManager.Instance.QuitDefaultOption)
				{
					comboBoxItem = comboBoxItem2;
				}
			}
			foreach (string text2 in LocaleStringsConstants.RestartOptions)
			{
				ComboBoxItem comboBoxItem3 = new ComboBoxItem
				{
					Content = LocaleStrings.GetLocalizedString(text2, "")
				};
				this.mQuitOptionsComboBox.Items.Add(comboBoxItem3);
				comboBoxItem3.Tag = text2;
				if (text2 == RegistryManager.Instance.QuitDefaultOption)
				{
					comboBoxItem = comboBoxItem3;
				}
			}
			if (comboBoxItem == null)
			{
				this.mQuitOptionsComboBox.SelectedIndex = 0;
				return;
			}
			this.mQuitOptionsComboBox.SelectedItem = comboBoxItem;
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0006C8CC File Offset: 0x0006AACC
		private void AddLanguages()
		{
			foreach (string text in Globalization.sSupportedLocales.Keys)
			{
				ComboBoxItem comboBoxItem = new ComboBoxItem
				{
					Content = Globalization.sSupportedLocales[text].ToString(CultureInfo.InvariantCulture)
				};
				this.dictComboBoxItems.Add(comboBoxItem.Content.ToString(), comboBoxItem);
				this.mLanguageCombobox.Items.Add(comboBoxItem);
			}
			this.SelectDefaultValue();
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0006C96C File Offset: 0x0006AB6C
		private void SelectDefaultValue()
		{
			this.mLanguageCombobox.SelectionChanged -= this.mLanguageCombobox_SelectionChanged;
			string text = RegistryManager.Instance.UserSelectedLocale;
			if (string.IsNullOrEmpty(text))
			{
				text = LocaleStrings.GetLocaleName("Android", false);
				RegistryManager.Instance.UserSelectedLocale = text;
			}
			else if (!Globalization.sSupportedLocales.ContainsKey(text))
			{
				string locale = text;
				text = "en-US";
				string text2 = Globalization.sSupportedLocales.Keys.FirstOrDefault((string x) => x.StartsWith(locale.Substring(0, 2), StringComparison.InvariantCulture));
				if (!string.IsNullOrEmpty(text2))
				{
					text = text2;
				}
			}
			this.mLanguageCombobox.SelectedItem = this.dictComboBoxItems[Globalization.sSupportedLocales[text].ToString(CultureInfo.InvariantCulture)];
			this.mLanguageCombobox.SelectionChanged += this.mLanguageCombobox_SelectionChanged;
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0006CA44 File Offset: 0x0006AC44
		private void InitSettings()
		{
			if (!this.ParentWindow.IsDefaultVM)
			{
				this.mAddDesktopShortcuts.Visibility = Visibility.Collapsed;
			}
			if (RegistryManager.Instance.AddDesktopShortcuts)
			{
				this.mAddDesktopShortcuts.IsChecked = new bool?(true);
			}
			if (RegistryManager.Instance.SwitchToAndroidHome)
			{
				this.mSwitchToHome.IsChecked = new bool?(true);
			}
			else
			{
				this.mSwitchToHome.IsChecked = new bool?(false);
			}
			if (RegistryManager.Instance.SwitchKillWebTab)
			{
				this.mSwitchKillWebTab.IsChecked = new bool?(true);
			}
			else
			{
				this.mSwitchKillWebTab.IsChecked = new bool?(false);
			}
			this.mEnableMemoryTrim.IsChecked = new bool?(RegistryManager.Instance.EnableMemoryTrim);
			if (RegistryManager.Instance.ShowGamingSummary)
			{
				this.mShowGamingSummary.IsChecked = new bool?(true);
			}
			else
			{
				this.mShowGamingSummary.IsChecked = new bool?(false);
			}
			if (FeatureManager.Instance.IsMacroRecorderEnabled)
			{
				this.mShowMacroDeleteWarning.IsChecked = new bool?(this.ParentWindow.EngineInstanceRegistry.ShowMacroDeletePopup);
			}
			else
			{
				this.mShowMacroDeleteWarning.Visibility = Visibility.Collapsed;
			}
			this.mShowSchemeDeleteWarning.IsChecked = new bool?(this.ParentWindow.EngineInstanceRegistry.ShowSchemeDeletePopup);
			if (PromotionObject.Instance != null && !string.IsNullOrEmpty(PromotionObject.Instance.DiscordClientID) && this.ParentWindow.IsDefaultVM)
			{
				this.mDiscordCheckBox.Visibility = Visibility.Visible;
				if (RegistryManager.Instance.DiscordEnabled)
				{
					this.mDiscordCheckBox.IsChecked = new bool?(true);
				}
				else
				{
					this.mDiscordCheckBox.IsChecked = new bool?(false);
				}
			}
			else
			{
				this.mDiscordCheckBox.Visibility = Visibility.Collapsed;
			}
			this.mEnableGamePadCheckbox.IsChecked = new bool?(RegistryManager.Instance.GamepadDetectionEnabled);
			bool? isChecked = this.mEnableGamePadCheckbox.IsChecked;
			bool flag = true;
			if ((isChecked.GetValueOrDefault() == flag) & (isChecked != null))
			{
				this.mEnableNativeGamepad.IsEnabled = true;
			}
			else
			{
				this.mEnableNativeGamepad.IsEnabled = false;
			}
			this.InitNativeGamepadSettings(false);
			if (FeatureManager.Instance.AllowADBSettingToggle)
			{
				try
				{
					if (this.ParentWindow.mGuestBootCompleted)
					{
						this.CheckIfAdbIsEnabled();
					}
					else
					{
						this.mEnableAdbCheckBox.Visibility = Visibility.Collapsed;
						this.mEnableAdbWarning.Visibility = Visibility.Collapsed;
					}
					goto IL_0289;
				}
				catch (Exception ex)
				{
					Logger.Error("Exception when initialising adb checkbox " + ex.ToString());
					this.mEnableAdbCheckBox.Visibility = Visibility.Collapsed;
					this.mEnableAdbWarning.Visibility = Visibility.Collapsed;
					goto IL_0289;
				}
			}
			this.mEnableAdbCheckBox.Visibility = Visibility.Collapsed;
			this.mEnableAdbWarning.Visibility = Visibility.Collapsed;
			IL_0289:
			if (FeatureManager.Instance.IsShowAndroidInputDebugSetting)
			{
				try
				{
					if (this.ParentWindow.mGuestBootCompleted)
					{
						this.CheckIfAndroidTouchPointsEnabled();
					}
					else
					{
						this.mInputGrid.Visibility = Visibility.Collapsed;
					}
					goto IL_02E8;
				}
				catch (Exception ex2)
				{
					Logger.Error("Exception when initialising android input debugging checkbox " + ex2.ToString());
					this.mInputGrid.Visibility = Visibility.Collapsed;
					goto IL_02E8;
				}
			}
			this.mInputGrid.Visibility = Visibility.Collapsed;
			IL_02E8:
			if (StringExtensions.IsValidPath(RegistryManager.Instance.ScreenShotsPath))
			{
				this.mScreenShotPathLable.Text = RegistryManager.Instance.ScreenShotsPath;
			}
			else
			{
				try
				{
					string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), Strings.ProductTopBarDisplayName);
					Logger.Info("Path to save screenshots and recording is ", new object[] { text });
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					RegistryManager.Instance.ScreenShotsPath = text;
					this.mScreenShotPathLable.Text = text;
				}
				catch (Exception ex3)
				{
					Logger.Error("Exception while creating picutres directory: " + ex3.ToString());
				}
			}
			if (!RegistryManager.Instance.Guest[this.ParentWindow.mVmName].IsGoogleSigninDone)
			{
				this.mLanguageSettingsGrid.Visibility = Visibility.Collapsed;
				this.mLanguagePreferencePaddingGrid.Visibility = Visibility.Collapsed;
			}
			this.mShowOnExitCheckbox.IsChecked = new bool?(!RegistryManager.Instance.IsQuitOptionSaved);
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0006CE50 File Offset: 0x0006B050
		private void InitNativeGamepadSettings(bool isUpdate = false)
		{
			string text = "false";
			switch (this.ParentWindow.EngineInstanceRegistry.NativeGamepadState)
			{
			case NativeGamepadState.ForceOn:
				this.mForcedOnMode.IsChecked = new bool?(true);
				text = "true";
				this.mNativeGamepadInfo.Visibility = Visibility.Visible;
				break;
			case NativeGamepadState.ForceOff:
				this.mForcedOffMode.IsChecked = new bool?(true);
				text = "false";
				this.mNativeGamepadInfo.Visibility = Visibility.Collapsed;
				break;
			case NativeGamepadState.Auto:
				this.mAutoMode.IsChecked = new bool?(true);
				if (this.ParentWindow.mGuestBootCompleted)
				{
					text = this.ParentWindow.mCommonHandler.CheckNativeGamepadState(this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName).ToString(CultureInfo.InvariantCulture);
				}
				this.mNativeGamepadInfo.Visibility = Visibility.Collapsed;
				break;
			}
			if (isUpdate)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string> { { "isEnabled", text } };
				this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("enableNativeGamepad", dictionary);
			}
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0006CF68 File Offset: 0x0006B168
		private void CheckIfAdbIsEnabled()
		{
			string text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_ADB_CONNECTED_PORT_0", ""), new object[] { this.ParentWindow.EngineInstanceRegistry.BstAdbPort });
			this.mEnableAdbWarning.Text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				LocaleStrings.GetLocalizedString("STRING_ENABLE_ADB_WARNING", ""),
				text
			});
			JObject jobject = JsonConvert.DeserializeObject(HTTPUtils.SendRequestToGuest("checkADBStatus", null, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64"), Utils.GetSerializerSettings()) as JObject;
			if (string.Compare("ok", jobject["result"].Value<string>(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				this.mEnableAdbCheckBox.IsChecked = new bool?(true);
			}
			else
			{
				this.mEnableAdbCheckBox.IsChecked = new bool?(false);
			}
			this.mEnableAdbCheckBox.Visibility = Visibility.Visible;
			this.mEnableAdbWarning.Visibility = Visibility.Visible;
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0006D06C File Offset: 0x0006B26C
		private void CheckIfAndroidTouchPointsEnabled()
		{
			JObject jobject = JObject.Parse(HTTPUtils.SendRequestToGuest("checkTouchPointState", null, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64"));
			string text = jobject["touchPoint"].ToString().Trim();
			string text2 = jobject["pointerLocation"].ToString().Trim();
			this.mEnableTouchPointsCheckBox.IsChecked = new bool?(string.Equals("enabled", text, StringComparison.InvariantCultureIgnoreCase));
			this.mEnableTouchCoordinatesCheckbox.IsChecked = new bool?(string.Equals("enabled", text2, StringComparison.InvariantCultureIgnoreCase));
			this.mInputGrid.Visibility = Visibility.Visible;
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0006D110 File Offset: 0x0006B310
		private void CheckBox_Click(object sender, RoutedEventArgs e)
		{
			this.mChangeLocaleGrid.Visibility = Visibility.Collapsed;
			this.mChangePrefGrid.Visibility = Visibility.Visible;
			CustomCheckbox customCheckbox = sender as CustomCheckbox;
			if (customCheckbox == this.mAddDesktopShortcuts)
			{
				bool flag = true;
				bool? flag2 = this.mAddDesktopShortcuts.IsChecked;
				if ((flag == flag2.GetValueOrDefault()) & (flag2 != null))
				{
					RegistryManager.Instance.AddDesktopShortcuts = true;
					return;
				}
				RegistryManager.Instance.AddDesktopShortcuts = false;
				return;
			}
			else
			{
				bool? flag2;
				bool flag3;
				if (customCheckbox != this.mShowGamingSummary)
				{
					if (customCheckbox == this.mDiscordCheckBox)
					{
						flag2 = this.mDiscordCheckBox.IsChecked;
						flag3 = true;
						if (!((flag2.GetValueOrDefault() == flag3) & (flag2 != null)))
						{
							RegistryManager.Instance.DiscordEnabled = false;
							if (this.ParentWindow.mDiscordhandler != null)
							{
								this.ParentWindow.mDiscordhandler.ToggleDiscordState(false);
							}
							this.ParentWindow.mDiscordhandler = null;
							return;
						}
						RegistryManager.Instance.DiscordEnabled = true;
						if (this.ParentWindow.mAppHandler.IsOneTimeSetupCompleted && this.ParentWindow.mGuestBootCompleted)
						{
							if (this.ParentWindow.mDiscordhandler == null)
							{
								this.ParentWindow.InitDiscord();
								return;
							}
							this.ParentWindow.mDiscordhandler.ToggleDiscordState(true);
							return;
						}
					}
					else if (customCheckbox == this.mEnableAdbCheckBox)
					{
						flag2 = this.mEnableAdbCheckBox.IsChecked;
						flag3 = true;
						HTTPUtils.SendRequestToGuestAsync(((flag2.GetValueOrDefault() == flag3) & (flag2 != null)) ? "connectHost?d=permanent" : "disconnectHost?d=permanent", null, this.ParentWindow.mVmName, 0, null, false, 1, 0);
						flag2 = this.mEnableAdbCheckBox.IsChecked;
						flag3 = true;
						if (((flag2.GetValueOrDefault() == flag3) & (flag2 != null)) && SecurityMetrics.SecurityMetricsInstanceList.ContainsKey(this.ParentWindow.mVmName))
						{
							SecurityMetrics.SecurityMetricsInstanceList[this.ParentWindow.mVmName].AddSecurityBreach(SecurityBreach.DEVICE_PROBED, "");
							return;
						}
					}
					else
					{
						if (customCheckbox == this.mEnableTouchPointsCheckBox)
						{
							flag2 = this.mEnableTouchPointsCheckBox.IsChecked;
							flag3 = true;
							string text = (((flag2.GetValueOrDefault() == flag3) & (flag2 != null)) ? "enable" : "disable");
							flag2 = this.mEnableTouchCoordinatesCheckbox.IsChecked;
							flag3 = true;
							string text2 = (((flag2.GetValueOrDefault() == flag3) & (flag2 != null)) ? "enable" : "disable");
							string text3 = "{";
							text3 += string.Format(CultureInfo.InvariantCulture, "\"touchPoint\":\"{0}\",", new object[] { text });
							text3 += string.Format(CultureInfo.InvariantCulture, "\"pointerLocation\":\"{0}\"", new object[] { text2 });
							text3 += "}";
							Dictionary<string, string> dictionary = new Dictionary<string, string> { { "data", text3 } };
							HTTPUtils.SendRequestToGuest("showTouchPoints", dictionary, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
							return;
						}
						if (customCheckbox == this.mEnableTouchCoordinatesCheckbox)
						{
							flag2 = this.mEnableTouchPointsCheckBox.IsChecked;
							flag3 = true;
							string text4 = (((flag2.GetValueOrDefault() == flag3) & (flag2 != null)) ? "enable" : "disable");
							flag2 = this.mEnableTouchCoordinatesCheckbox.IsChecked;
							flag3 = true;
							string text5 = (((flag2.GetValueOrDefault() == flag3) & (flag2 != null)) ? "enable" : "disable");
							string text6 = "{";
							text6 += string.Format(CultureInfo.InvariantCulture, "\"touchPoint\":\"{0}\",", new object[] { text4 });
							text6 += string.Format(CultureInfo.InvariantCulture, "\"pointerLocation\":\"{0}\"", new object[] { text5 });
							text6 += "}";
							Dictionary<string, string> dictionary2 = new Dictionary<string, string> { { "data", text6 } };
							HTTPUtils.SendRequestToGuest("showTouchPoints", dictionary2, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
							return;
						}
						if (customCheckbox == this.mShowMacroDeleteWarning)
						{
							this.ParentWindow.EngineInstanceRegistry.ShowMacroDeletePopup = this.mShowMacroDeleteWarning.IsChecked.Value;
							return;
						}
						if (customCheckbox == this.mShowSchemeDeleteWarning)
						{
							this.ParentWindow.EngineInstanceRegistry.ShowSchemeDeletePopup = this.mShowSchemeDeleteWarning.IsChecked.Value;
							return;
						}
						if (customCheckbox == this.mEnableGamePadCheckbox)
						{
							flag2 = this.mEnableGamePadCheckbox.IsChecked;
							flag3 = true;
							if ((flag2.GetValueOrDefault() == flag3) & (flag2 != null))
							{
								RegistryManager.Instance.GamepadDetectionEnabled = true;
								this.mEnableNativeGamepad.IsEnabled = true;
								this.InitNativeGamepadSettings(true);
							}
							else
							{
								RegistryManager.Instance.GamepadDetectionEnabled = false;
								Dictionary<string, string> dictionary3 = new Dictionary<string, string> { 
								{
									"isEnabled",
									RegistryManager.Instance.GamepadDetectionEnabled.ToString(CultureInfo.InvariantCulture)
								} };
								this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("enableNativeGamepad", dictionary3);
								this.mEnableNativeGamepad.IsEnabled = false;
							}
							Dictionary<string, string> dictionary4 = new Dictionary<string, string> { 
							{
								"enable",
								RegistryManager.Instance.GamepadDetectionEnabled.ToString(CultureInfo.InvariantCulture)
							} };
							this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("enableGamepad", dictionary4);
						}
					}
					return;
				}
				ClientStats.SendMiscellaneousStatsAsync("gamingSummaryCheckboxClicked", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "checked" + this.mShowGamingSummary.IsChecked.ToString(), null, null, null, null, null);
				flag2 = this.mShowGamingSummary.IsChecked;
				flag3 = true;
				if ((flag2.GetValueOrDefault() == flag3) & (flag2 != null))
				{
					RegistryManager.Instance.ShowGamingSummary = true;
					return;
				}
				RegistryManager.Instance.ShowGamingSummary = false;
				return;
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0006D6B4 File Offset: 0x0006B8B4
		private void mLanguageCombobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			try
			{
				string selectedLocale = (this.mLanguageCombobox.SelectedItem as ComboBoxItem).Content.ToString();
				if (selectedLocale != null)
				{
					this.mChangePrefGrid.Visibility = Visibility.Visible;
					string key = Globalization.sSupportedLocales.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == selectedLocale).Key;
					if (!string.Equals(RegistryManager.Instance.UserSelectedLocale, key, StringComparison.InvariantCultureIgnoreCase))
					{
						RegistryManager.Instance.UserSelectedLocale = key;
						BlueStacksUIUtils.UpdateLocale(key, "");
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in set locale" + ex.ToString());
			}
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0006D770 File Offset: 0x0006B970
		private void mSwitchToHome_Click(object sender, RoutedEventArgs e)
		{
			bool? isChecked = this.mSwitchToHome.IsChecked;
			bool flag = true;
			if ((isChecked.GetValueOrDefault() == flag) & (isChecked != null))
			{
				RegistryManager.Instance.SwitchToAndroidHome = true;
				return;
			}
			RegistryManager.Instance.SwitchToAndroidHome = false;
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x0006D7B8 File Offset: 0x0006B9B8
		private void SwitchKillWebTab_Click(object sender, RoutedEventArgs e)
		{
			bool? isChecked = this.mSwitchKillWebTab.IsChecked;
			bool flag = true;
			if ((isChecked.GetValueOrDefault() == flag) & (isChecked != null))
			{
				RegistryManager.Instance.SwitchKillWebTab = true;
				return;
			}
			RegistryManager.Instance.SwitchKillWebTab = false;
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0006D800 File Offset: 0x0006BA00
		private void mChangePathBtn_Click(object sender, RoutedEventArgs e)
		{
			string text = this.mScreenShotPathLable.Text;
			this.ParentWindow.mCommonHandler.ShowFolderBrowserDialog(text);
			this.mScreenShotPathLable.Text = RegistryManager.Instance.ScreenShotsPath;
			ClientStats.SendMiscellaneousStatsAsync("MediaFilesPathSet", RegistryManager.Instance.UserGuid, "PathChangeFromPreferences", text, RegistryManager.Instance.ScreenShotsPath, RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null);
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0000C777 File Offset: 0x0000A977
		private void MQuitOptionsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			RegistryManager.Instance.QuitDefaultOption = (this.mQuitOptionsComboBox.SelectedItem as ComboBoxItem).Tag.ToString();
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0006D884 File Offset: 0x0006BA84
		private void MShowOnExitCheckbox_Click(object sender, RoutedEventArgs e)
		{
			CustomCheckbox customCheckbox = sender as CustomCheckbox;
			RegistryManager.Instance.IsQuitOptionSaved = !customCheckbox.IsChecked.Value;
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0000C79D File Offset: 0x0000A99D
		private void HelpIconPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Utils.OpenUrl(WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				WebHelper.GetServerHost(),
				"help_articles"
			})) + "&article=native_gamepad_help");
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0006D8B4 File Offset: 0x0006BAB4
		private void NativeGamepadMode_Click(object sender, RoutedEventArgs e)
		{
			string text = string.Empty;
			string name = (sender as CustomRadioButton).Name;
			if (name != null)
			{
				if (!(name == "mForcedOnMode"))
				{
					if (!(name == "mForcedOffMode"))
					{
						if (name == "mAutoMode")
						{
							if (this.ParentWindow.mGuestBootCompleted)
							{
								text = this.ParentWindow.mCommonHandler.CheckNativeGamepadState(this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName).ToString(CultureInfo.InvariantCulture);
							}
							this.ParentWindow.EngineInstanceRegistry.NativeGamepadState = NativeGamepadState.Auto;
							this.mNativeGamepadInfo.Visibility = Visibility.Collapsed;
							ClientStats.SendMiscellaneousStatsAsync("GamepadModeChanged", RegistryManager.Instance.UserGuid, "Auto", "SettingsWindow", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
						}
					}
					else
					{
						text = "false";
						this.ParentWindow.EngineInstanceRegistry.NativeGamepadState = NativeGamepadState.ForceOff;
						this.mNativeGamepadInfo.Visibility = Visibility.Collapsed;
						ClientStats.SendMiscellaneousStatsAsync("GamepadModeChanged", RegistryManager.Instance.UserGuid, "ForcedOff", "SettingsWindow", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
					}
				}
				else
				{
					text = RegistryManager.Instance.GamepadDetectionEnabled.ToString(CultureInfo.InvariantCulture);
					this.ParentWindow.EngineInstanceRegistry.NativeGamepadState = NativeGamepadState.ForceOn;
					this.mNativeGamepadInfo.Visibility = Visibility.Visible;
					ClientStats.SendMiscellaneousStatsAsync("GamepadModeChanged", RegistryManager.Instance.UserGuid, "ForcedOn", "SettingsWindow", RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, null, null);
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string> { { "isEnabled", text } };
			this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("enableNativeGamepad", dictionary);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0006DAB4 File Offset: 0x0006BCB4
		private void EnableMemoryTrim_Click(object sender, RoutedEventArgs e)
		{
			RegistryManager instance = RegistryManager.Instance;
			bool? flag = this.mEnableMemoryTrim.IsChecked;
			bool flag2 = true;
			instance.EnableMemoryTrim = (flag.GetValueOrDefault() == flag2) & (flag != null);
			flag = this.mEnableMemoryTrim.IsChecked;
			flag2 = true;
			if ((flag.GetValueOrDefault() == flag2) & (flag != null))
			{
				foreach (string text in BlueStacksUIUtils.DictWindows.Keys.ToList<string>())
				{
					HTTPUtils.SendRequestToEngineAsync("enableMemoryTrim", null, text, 0, null, false, 1, 0);
				}
			}
		}

		// Token: 0x04000B41 RID: 2881
		private Dictionary<string, ComboBoxItem> dictComboBoxItems = new Dictionary<string, ComboBoxItem>();

		// Token: 0x04000B42 RID: 2882
		private MainWindow ParentWindow;
	}
}


