using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000C8 RID: 200
	public partial class MacroSettingsWindow : CustomWindow
	{
		// Token: 0x060007F2 RID: 2034 RVA: 0x0002C48C File Offset: 0x0002A68C
		internal MacroSettingsWindow(MainWindow window, MacroRecording record, MacroRecorderWindow singleMacroControl)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			base.Owner = this.ParentWindow;
			this.mMacroRecorderWindow = singleMacroControl;
			this.mRecording = record;
			InputMethod.SetIsInputMethodEnabled(this.mLoopCountTextBox, false);
			InputMethod.SetIsInputMethodEnabled(this.mLoopHours, false);
			InputMethod.SetIsInputMethodEnabled(this.mLoopMinutes, false);
			InputMethod.SetIsInputMethodEnabled(this.mLoopSeconds, false);
			InputMethod.SetIsInputMethodEnabled(this.mLoopIntervalMinsTextBox, false);
			InputMethod.SetIsInputMethodEnabled(this.mRestartPlayerIntervalTextBox, false);
			InputMethod.SetIsInputMethodEnabled(this.mLoopIntervalSecondsTextBox, false);
			this.InitSettings();
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002C520 File Offset: 0x0002A720
		private void InitSettings()
		{
			this.mSettingsHeaderText.Text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				this.mRecording.Name,
				LocaleStrings.GetLocalizedString("STRING_SETTINGS", "").ToLower(CultureInfo.InvariantCulture)
			});
			this.mLoopCountTextBox.Text = this.mRecording.LoopNumber.ToString(CultureInfo.InvariantCulture);
			this.mLoopHours.Text = (this.mRecording.LoopTime / 3600).ToString(CultureInfo.InvariantCulture);
			this.mLoopMinutes.Text = (this.mRecording.LoopTime / 60 % 60).ToString(CultureInfo.InvariantCulture);
			this.mLoopSeconds.Text = (this.mRecording.LoopTime % 60).ToString(CultureInfo.InvariantCulture);
			this.mLoopIntervalMinsTextBox.Text = (this.mRecording.LoopInterval / 60).ToString(CultureInfo.InvariantCulture);
			this.mLoopIntervalSecondsTextBox.Text = (this.mRecording.LoopInterval % 60).ToString(CultureInfo.InvariantCulture);
			this.mRestartPlayerCheckBox.IsChecked = new bool?(this.mRecording.RestartPlayer);
			this.mPlayOnStartCheckBox.IsChecked = new bool?(this.mRecording.PlayOnStart);
			this.mDonotShowWindowOnFinishCheckBox.IsChecked = new bool?(this.mRecording.DonotShowWindowOnFinish);
			this.mRestartPlayerIntervalTextBox.Text = this.mRecording.RestartPlayerAfterMinutes.ToString(CultureInfo.InvariantCulture);
			this.mAccelerationCombobox.Items.Clear();
			for (int i = 0; i <= 8; i++)
			{
				ComboBoxItem comboBoxItem = new ComboBoxItem();
				comboBoxItem.Content = ((double)(i + 2) * 0.5).ToString(CultureInfo.InvariantCulture) + "x";
				this.mAccelerationCombobox.Items.Add(comboBoxItem);
			}
			if (this.mRecording.Acceleration == 0.0)
			{
				this.mAccelerationCombobox.SelectedIndex = 0;
			}
			else
			{
				this.mAccelerationCombobox.SelectedIndex = (int)(this.mRecording.Acceleration / 0.5 - 2.0);
			}
			this.mRestartTextBlock.ToolTip = string.Format(CultureInfo.InvariantCulture, string.Concat(new string[]
			{
				LocaleStrings.GetLocalizedString("STRING_AFTER", ""),
				" ",
				this.mRestartPlayerIntervalTextBox.Text,
				" ",
				LocaleStrings.GetLocalizedString("STRING_RESTART_PLAYER_AFTER", "")
			}), new object[0]);
			this.SelectRepeatExecutionSetting();
			this.mLoopCountTextBox.TextChanged += this.LoopCountTextBox_TextChanged;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002C808 File Offset: 0x0002AA08
		private void SelectRepeatExecutionSetting()
		{
			switch (this.mRecording.LoopType)
			{
			case OperationsLoopType.TillLoopNumber:
				this.mRepeatActionTimePanelGrid.IsEnabled = false;
				this.mRepeatActionInSession.IsChecked = new bool?(true);
				return;
			case OperationsLoopType.TillTime:
				this.mRepeatActionInSessionGrid.IsEnabled = false;
				this.mRepeatActionTime.IsChecked = new bool?(true);
				return;
			case OperationsLoopType.UntilStopped:
				this.mRepeatActionTimePanelGrid.IsEnabled = false;
				this.mRepeatActionInSessionGrid.IsEnabled = false;
				this.mRepeatSessionInfinite.IsChecked = new bool?(true);
				return;
			default:
				return;
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x000071E3 File Offset: 0x000053E3
		private void Close_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.IsMacroSettingsChanged())
			{
				this.GetUnsavedChangesWindow().ShowDialog();
			}
			this.CloseWindow();
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0002C89C File Offset: 0x0002AA9C
		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			if (string.IsNullOrEmpty(this.mLoopHours.Text))
			{
				this.mLoopHours.Text = "0";
			}
			if (string.IsNullOrEmpty(this.mLoopMinutes.Text))
			{
				this.mLoopMinutes.Text = "0";
			}
			if (string.IsNullOrEmpty(this.mLoopSeconds.Text))
			{
				this.mLoopSeconds.Text = "0";
			}
			if (string.IsNullOrEmpty(this.mLoopCountTextBox.Text))
			{
				this.mLoopCountTextBox.Text = "0";
			}
			if (string.IsNullOrEmpty(this.mLoopIntervalMinsTextBox.Text))
			{
				this.mLoopIntervalMinsTextBox.Text = "0";
			}
			if (string.IsNullOrEmpty(this.mLoopIntervalSecondsTextBox.Text))
			{
				this.mLoopIntervalSecondsTextBox.Text = "0";
			}
			if (string.IsNullOrEmpty(this.mRestartPlayerIntervalTextBox.Text))
			{
				this.mRestartPlayerIntervalTextBox.Text = "0";
			}
			bool flag = this.IsMacroSettingsChanged();
			if (!string.IsNullOrEmpty(this.mRestartPlayerIntervalTextBox.Text) && int.Parse(this.mRestartPlayerIntervalTextBox.Text, CultureInfo.InvariantCulture) > 0)
			{
				if (!flag)
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_CHANGES_SAVE", ""), 4.0, true);
					return;
				}
				this.SaveScriptSettings();
				if (sender != null)
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_CHANGES_SAVED", ""), 4.0, true);
					return;
				}
			}
			else
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_MACRO_RESTART_INTERVAL_NULL", ""), 4.0, true);
				this.mRestartPlayerIntervalTextBox.Text = this.mRecording.RestartPlayerAfterMinutes.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002CA7C File Offset: 0x0002AC7C
		private CustomMessageWindow GetUnsavedChangesWindow()
		{
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_MACRO_TOOL", "");
			customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_UNSAVED_CHANGES_CLOSE_WINDOW", "");
			customMessageWindow.IsWindowClosable = false;
			customMessageWindow.AddButton(ButtonColors.Blue, LocaleStrings.GetLocalizedString("STRING_SAVE_CHANGES", ""), delegate(object s, EventArgs e)
			{
				this.SaveAndCloseWindow();
			}, null, false, null);
			customMessageWindow.AddButton(ButtonColors.White, LocaleStrings.GetLocalizedString("STRING_CLOSE", ""), null, null, false, null);
			customMessageWindow.Owner = this.ParentWindow;
			return customMessageWindow;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x000071FF File Offset: 0x000053FF
		protected override void OnClosed(EventArgs e)
		{
			base.OnClosed(e);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00007208 File Offset: 0x00005408
		private void CloseWindow()
		{
			base.Close();
			this.mMacroRecorderWindow.mOverlayGrid.Visibility = Visibility.Hidden;
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00007221 File Offset: 0x00005421
		private void SaveAndCloseWindow()
		{
			this.SaveButton_Click(null, null);
			this.ParentWindow.mCommonHandler.AddToastPopup(this.mMacroRecorderWindow, LocaleStrings.GetLocalizedString("STRING_CHANGES_SAVED", ""), 4.0, true);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000071E3 File Offset: 0x000053E3
		private void CancelButton_Click(object sender, RoutedEventArgs e)
		{
			if (this.IsMacroSettingsChanged())
			{
				this.GetUnsavedChangesWindow().ShowDialog();
			}
			this.CloseWindow();
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0002CB14 File Offset: 0x0002AD14
		private void SaveScriptSettings()
		{
			try
			{
				this.mRecording.LoopType = this.FindLoopType();
				if ((double)this.mAccelerationCombobox.SelectedIndex < 0.0)
				{
					this.mRecording.Acceleration = 1.0;
				}
				else
				{
					this.mRecording.Acceleration = (double)(this.mAccelerationCombobox.SelectedIndex + 2) * 0.5;
				}
				bool? isChecked = this.mPlayOnStartCheckBox.IsChecked;
				bool flag = true;
				if ((isChecked.GetValueOrDefault() == flag) & (isChecked != null))
				{
					if (this.ParentWindow.mAutoRunMacro != null)
					{
						this.ParentWindow.mAutoRunMacro.PlayOnStart = false;
						CommonHandlers.SaveMacroJson(this.ParentWindow.mAutoRunMacro, this.ParentWindow.mAutoRunMacro.Name + ".json");
					}
					foreach (object obj in this.ParentWindow.MacroRecorderWindow.mScriptsStackPanel.Children)
					{
						SingleMacroControl singleMacroControl = (SingleMacroControl)obj;
						if (this.ParentWindow.mAutoRunMacro != null && singleMacroControl.mScriptName.Text == this.ParentWindow.mAutoRunMacro.Name)
						{
							singleMacroControl.mAutorunImage.Visibility = Visibility.Hidden;
						}
						if (singleMacroControl.mScriptName.Text == this.mRecording.Name)
						{
							singleMacroControl.mAutorunImage.Visibility = Visibility.Visible;
						}
					}
					this.ParentWindow.mAutoRunMacro = this.mRecording;
				}
				this.mRecording.LoopTime = Convert.ToInt32(this.mLoopHours.Text, CultureInfo.InvariantCulture) * 3600 + Convert.ToInt32(this.mLoopMinutes.Text, CultureInfo.InvariantCulture) * 60 + Convert.ToInt32(this.mLoopSeconds.Text, CultureInfo.InvariantCulture);
				if (this.mLoopCountTextBox.InputTextValidity == TextValidityOptions.Success)
				{
					this.mRecording.LoopNumber = Convert.ToInt32(this.mLoopCountTextBox.Text, CultureInfo.InvariantCulture);
				}
				this.mRecording.LoopInterval = Convert.ToInt32(this.mLoopIntervalMinsTextBox.Text, CultureInfo.InvariantCulture) * 60 + Convert.ToInt32(this.mLoopIntervalSecondsTextBox.Text, CultureInfo.InvariantCulture);
				this.mRecording.PlayOnStart = Convert.ToBoolean(this.mPlayOnStartCheckBox.IsChecked, CultureInfo.InvariantCulture);
				this.mRecording.DonotShowWindowOnFinish = Convert.ToBoolean(this.mDonotShowWindowOnFinishCheckBox.IsChecked, CultureInfo.InvariantCulture);
				this.mRecording.RestartPlayer = Convert.ToBoolean(this.mRestartPlayerCheckBox.IsChecked, CultureInfo.InvariantCulture);
				this.mRecording.RestartPlayerAfterMinutes = Convert.ToInt32(this.mRestartPlayerIntervalTextBox.Text, CultureInfo.InvariantCulture);
				if (this.mRecording.RecordingType == RecordingTypes.SingleRecording)
				{
					CommonHandlers.SaveMacroJson(this.mRecording, this.mRecording.Name + ".json");
				}
				CommonHandlers.RefreshAllMacroRecorderWindow();
				CommonHandlers.OnMacroSettingChanged(this.mRecording);
				this.InitSettings();
			}
			catch (Exception ex)
			{
				Logger.Error("Error in saving macro settings: " + ex.ToString());
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0002CE8C File Offset: 0x0002B08C
		private OperationsLoopType FindLoopType()
		{
			if (this.mRepeatActionInSession.IsChecked.Value)
			{
				return OperationsLoopType.TillLoopNumber;
			}
			if (this.mRepeatActionTime.IsChecked.Value)
			{
				return OperationsLoopType.TillTime;
			}
			return OperationsLoopType.UntilStopped;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
		private void TopBar_MouseDown(object sender, MouseButtonEventArgs e)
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

		// Token: 0x060007FF RID: 2047 RVA: 0x0000725A File Offset: 0x0000545A
		private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			e.Handled = !this.IsTextAllowed(e.Text);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00006F4D File Offset: 0x0000514D
		private bool IsTextAllowed(string text)
		{
			return new Regex("^[0-9]+$").IsMatch(text) && text.IndexOf(' ') == -1;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0002CF0C File Offset: 0x0002B10C
		private void NumericTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
		{
			if (e.DataObject.GetDataPresent(typeof(string)))
			{
				string text = (string)e.DataObject.GetData(typeof(string));
				if (!this.IsTextAllowed(text))
				{
					e.CancelCommand();
					return;
				}
			}
			else
			{
				e.CancelCommand();
			}
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00006F3A File Offset: 0x0000513A
		private void NumericTextBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Space)
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0002CF64 File Offset: 0x0002B164
		private bool IsMacroSettingsChanged()
		{
			if (this.mLoopHours.Text != (this.mRecording.LoopTime / 3600).ToString(CultureInfo.InvariantCulture))
			{
				return true;
			}
			if (this.mLoopMinutes.Text != (this.mRecording.LoopTime / 60 % 60).ToString(CultureInfo.InvariantCulture))
			{
				return true;
			}
			if (this.mLoopSeconds.Text != (this.mRecording.LoopTime % 60).ToString(CultureInfo.InvariantCulture))
			{
				return true;
			}
			if (this.mLoopCountTextBox.Text != this.mRecording.LoopNumber.ToString(CultureInfo.InvariantCulture))
			{
				return true;
			}
			if (this.mLoopIntervalMinsTextBox.Text != (this.mRecording.LoopInterval / 60).ToString(CultureInfo.InvariantCulture))
			{
				return true;
			}
			if (this.mLoopIntervalSecondsTextBox.Text != (this.mRecording.LoopInterval % 60).ToString(CultureInfo.InvariantCulture))
			{
				return true;
			}
			bool? flag = this.mRestartPlayerCheckBox.IsChecked;
			bool flag2 = this.mRecording.RestartPlayer;
			if (!((flag.GetValueOrDefault() == flag2) & (flag != null)))
			{
				return true;
			}
			flag = this.mPlayOnStartCheckBox.IsChecked;
			flag2 = this.mRecording.PlayOnStart;
			if (!((flag.GetValueOrDefault() == flag2) & (flag != null)))
			{
				return true;
			}
			flag = this.mDonotShowWindowOnFinishCheckBox.IsChecked;
			flag2 = this.mRecording.DonotShowWindowOnFinish;
			return !((flag.GetValueOrDefault() == flag2) & (flag != null)) || this.mRestartPlayerIntervalTextBox.Text != this.mRecording.RestartPlayerAfterMinutes.ToString(CultureInfo.InvariantCulture) || this.FindLoopType() != this.mRecording.LoopType || (this.mAccelerationCombobox.SelectedIndex != 0 && this.mRecording.Acceleration == 0.0) || this.mAccelerationCombobox.SelectedIndex != (int)(this.mRecording.Acceleration / 0.5 - 2.0);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0002D1B0 File Offset: 0x0002B3B0
		private void RestartTextBlock_ToolTipOpening(object sender, ToolTipEventArgs e)
		{
			this.mRestartTextBlock.ToolTip = string.Format(CultureInfo.InvariantCulture, string.Concat(new string[]
			{
				LocaleStrings.GetLocalizedString("STRING_AFTER", ""),
				" ",
				this.mRestartPlayerIntervalTextBox.Text,
				" ",
				LocaleStrings.GetLocalizedString("STRING_RESTART_PLAYER_AFTER", "")
			}), new object[0]);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0002D228 File Offset: 0x0002B428
		private void RepeatAction_Checked(object sender, RoutedEventArgs e)
		{
			switch (this.FindLoopType())
			{
			case OperationsLoopType.TillLoopNumber:
				this.mRepeatActionTimePanelGrid.IsEnabled = false;
				this.mRepeatActionInSessionGrid.IsEnabled = true;
				this.mRepeatActionInSession.IsChecked = new bool?(true);
				return;
			case OperationsLoopType.TillTime:
				this.mRepeatActionInSessionGrid.IsEnabled = false;
				this.mRepeatActionTimePanelGrid.IsEnabled = true;
				this.mRepeatActionTime.IsChecked = new bool?(true);
				return;
			case OperationsLoopType.UntilStopped:
				this.mRepeatActionTimePanelGrid.IsEnabled = false;
				this.mRepeatActionInSessionGrid.IsEnabled = false;
				this.mRepeatSessionInfinite.IsChecked = new bool?(true);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0002D2CC File Offset: 0x0002B4CC
		private void LoopCountTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			CustomTextBox customTextBox = sender as CustomTextBox;
			customTextBox.InputTextValidity = ((string.IsNullOrEmpty(customTextBox.Text) || Convert.ToInt32(this.mLoopCountTextBox.Text, CultureInfo.InvariantCulture) == 0) ? TextValidityOptions.Error : TextValidityOptions.Success);
			this.mErrorNamePopup.IsOpen = customTextBox.InputTextValidity == TextValidityOptions.Error;
			this.mSaveButton.IsEnabled = customTextBox.InputTextValidity == TextValidityOptions.Success;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00007271 File Offset: 0x00005471
		private void LoopCountTextBox_MouseEnter(object sender, MouseEventArgs e)
		{
			if (this.mLoopCountTextBox.InputTextValidity == TextValidityOptions.Error)
			{
				this.mErrorNamePopup.IsOpen = true;
				this.mErrorNamePopup.StaysOpen = true;
				return;
			}
			this.mErrorNamePopup.IsOpen = false;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x000072A6 File Offset: 0x000054A6
		private void LoopCountTextBox_MouseLeave(object sender, MouseEventArgs e)
		{
			this.mErrorNamePopup.IsOpen = false;
		}

		// Token: 0x0400044F RID: 1103
		private MainWindow ParentWindow;

		// Token: 0x04000450 RID: 1104
		private MacroRecorderWindow mMacroRecorderWindow;

		// Token: 0x04000451 RID: 1105
		private MacroRecording mRecording;
	}
}
