using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Navigation;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000F1 RID: 241
	public partial class SingleMacroControl : UserControl
	{
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0000891B File Offset: 0x00006B1B
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x00008923 File Offset: 0x00006B23
		public bool IsBookmarked
		{
			get
			{
				return this.mIsBookmarked;
			}
			set
			{
				this.mIsBookmarked = value;
				this.ToggleBookmarkIcon(value);
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00008933 File Offset: 0x00006B33
		private void ToggleBookmarkIcon(bool isBookmarked)
		{
			if (isBookmarked)
			{
				this.mBookmarkImg.ImageName = "bookmarked";
				return;
			}
			this.mBookmarkImg.ImageName = "bookmark";
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0003882C File Offset: 0x00036A2C
		internal SingleMacroControl(MainWindow parentWindow, MacroRecording record, MacroRecorderWindow recorderWindow)
		{
			this.InitializeComponent();
			this.mRecording = record;
			this.ParentWindow = parentWindow;
			this.mMacroRecorderWindow = recorderWindow;
			InputMethod.SetIsInputMethodEnabled(this.mMacroShortcutTextBox, false);
			this.mTimestamp.Text = DateTime.ParseExact(this.mRecording.TimeCreated, "yyyyMMddTHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal).ToString("yyyy.MM.dd HH.mm.ss", CultureInfo.InvariantCulture);
			this.mScriptName.Text = this.mRecording.Name;
			this.mMacroShortcutTextBox.Text = IMAPKeys.GetStringForUI(this.mRecording.Shortcut);
			this.mScriptName.ToolTip = this.mScriptName.Text;
			if (record.RecordingType == RecordingTypes.MultiRecording)
			{
				this.mScriptSettingsImg.Visibility = Visibility.Collapsed;
				this.mMergeScriptSettingsImg.Visibility = Visibility.Visible;
			}
			if (!string.IsNullOrEmpty(this.mRecording.Shortcut))
			{
				Key key = IMAPKeys.mDictKeys.FirstOrDefault((KeyValuePair<Key, string> x) => x.Value == this.mRecording.Shortcut).Key;
				this.mMacroShortcutTextBox.Tag = IMAPKeys.GetStringForFile(key);
				MainWindow.sMacroMapping[this.mMacroShortcutTextBox.Tag.ToString()] = this.mScriptName.Text;
			}
			else
			{
				this.mMacroShortcutTextBox.Tag = "";
			}
			this.IsBookmarked = BlueStacksUIUtils.CheckIfMacroScriptBookmarked(this.mRecording.Name);
			if (record.PlayOnStart)
			{
				this.mAutorunImage.Visibility = Visibility.Visible;
			}
			if (this.ParentWindow.mIsMacroPlaying && string.Equals(this.mRecording.Name, this.ParentWindow.mMacroPlaying, StringComparison.InvariantCulture))
			{
				this.ToggleScriptPlayPauseUi(true);
				return;
			}
			this.ToggleScriptPlayPauseUi(false);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00008959 File Offset: 0x00006B59
		public void UpdateMacroRecordingObject(MacroRecording record)
		{
			this.mRecording = record;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0002A720 File Offset: 0x00028920
		public static bool DeleteScriptNameFromBookmarkedScriptListIfPresent(string fileName)
		{
			if (RegistryManager.Instance.BookmarkedScriptList.Contains(fileName))
			{
				List<string> list = new List<string>(RegistryManager.Instance.BookmarkedScriptList);
				list.Remove(fileName);
				RegistryManager.Instance.BookmarkedScriptList = list.ToArray();
				return true;
			}
			return false;
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x000389E4 File Offset: 0x00036BE4
		public bool AddScriptNameToBookmarkedScriptListIfNotPresent(string fileName)
		{
			if (!RegistryManager.Instance.BookmarkedScriptList.Contains(this.mRecording.Name))
			{
				List<string> list = new List<string>(RegistryManager.Instance.BookmarkedScriptList) { fileName };
				RegistryManager.Instance.BookmarkedScriptList = list.ToArray();
				return true;
			}
			return false;
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00038A38 File Offset: 0x00036C38
		private void UpdateMacroDeleteWindowSettings()
		{
			this.ParentWindow.EngineInstanceRegistry.ShowMacroDeletePopup = !this.mDeleteScriptMessageWindow.CheckBox.IsChecked.Value;
			this.mDeleteScriptMessageWindow = null;
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00038A78 File Offset: 0x00036C78
		private void DeleteMacroScript()
		{
			string text = Path.Combine(RegistryStrings.MacroRecordingsFolderPath, this.mRecording.Name + ".json");
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			if (this.mRecording.Shortcut != null && MainWindow.sMacroMapping.ContainsKey(this.mRecording.Shortcut))
			{
				MainWindow.sMacroMapping.Remove(this.mRecording.Shortcut);
			}
			SingleMacroControl.DeleteScriptNameFromBookmarkedScriptListIfPresent(this.mRecording.Name);
			MacroRecording macroRecording = (from MacroRecording macro in MacroGraph.Instance.Vertices
				where string.Equals(macro.Name, this.mRecording.Name, StringComparison.InvariantCultureIgnoreCase)
				select macro).FirstOrDefault<MacroRecording>();
			MacroGraph.Instance.RemoveVertex(macroRecording);
			if (this.ParentWindow.mAutoRunMacro != null && this.ParentWindow.mAutoRunMacro.Name.ToLower(CultureInfo.InvariantCulture).Trim() == this.mRecording.Name.ToLower(CultureInfo.InvariantCulture).Trim())
			{
				this.ParentWindow.mAutoRunMacro = null;
			}
			CommonHandlers.RefreshAllMacroRecorderWindow();
			CommonHandlers.OnMacroDeleted(this.mRecording.Name);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00008962 File Offset: 0x00006B62
		private void SingleMacroControl_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this.mGrid, Control.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
			this.mEditNameImg.Visibility = Visibility.Visible;
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00008985 File Offset: 0x00006B85
		private void SingleMacroControl_MouseLeave(object sender, MouseEventArgs e)
		{
			this.mGrid.Background = new SolidColorBrush(Colors.Transparent);
			this.mEditNameImg.Visibility = Visibility.Hidden;
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x000047D2 File Offset: 0x000029D2
		private void PauseScriptImg_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00038BA0 File Offset: 0x00036DA0
		private void StopScriptImg_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ToggleScriptPlayPauseUi(false);
			this.ParentWindow.mCommonHandler.StopMacroScriptHandling();
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_stop", null, this.mRecording.RecordingType.ToString(), null, null, null);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000089A8 File Offset: 0x00006BA8
		internal void ToggleScriptPlayPauseUi(bool isScriptRunning)
		{
			if (isScriptRunning)
			{
				this.mScriptPlayPanel.Visibility = Visibility.Collapsed;
				this.mScriptRunningPanel.Visibility = Visibility.Visible;
				return;
			}
			this.mScriptPlayPanel.Visibility = Visibility.Visible;
			this.mScriptRunningPanel.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00038C04 File Offset: 0x00036E04
		private void ScriptSettingsImg_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mMacroRecorderWindow.mOverlayGrid.Visibility = Visibility.Visible;
			MacroRecording macroRecording = (from MacroRecording macro in MacroGraph.Instance.Vertices
				where macro.Equals(this.mRecording)
				select macro).FirstOrDefault<MacroRecording>();
			MacroRecording macroRecording2 = this.mRecording;
			if (macroRecording2 != null && macroRecording2.RecordingType == RecordingTypes.MultiRecording)
			{
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_macro_edit", null, null, null, null, null);
				if (this.mMacroRecorderWindow.mMergeMacroWindow == null)
				{
					this.mMacroRecorderWindow.mMergeMacroWindow = new MergeMacroWindow(this.mMacroRecorderWindow, this.ParentWindow)
					{
						Owner = this.ParentWindow
					};
				}
				this.mMacroRecorderWindow.mMergeMacroWindow.Init(macroRecording, this);
				this.mMacroRecorderWindow.mMergeMacroWindow.Show();
				return;
			}
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_window_settings", null, this.mRecording.RecordingType.ToString(), null, null, null);
			if (this.mMacroSettingsWindow == null || this.mMacroSettingsWindow.IsClosed)
			{
				this.mMacroSettingsWindow = new MacroSettingsWindow(this.ParentWindow, macroRecording, this.mMacroRecorderWindow);
			}
			this.mMacroSettingsWindow.ShowDialog();
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00038D5C File Offset: 0x00036F5C
		private void BookMarkScriptImg_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.IsBookmarked)
			{
				this.IsBookmarked = false;
				SingleMacroControl.DeleteScriptNameFromBookmarkedScriptListIfPresent(this.mRecording.Name);
				this.ParentWindow.mCommonHandler.OnMacroBookmarkChanged(this.mRecording.Name, false);
			}
			else if (RegistryManager.Instance.BookmarkedScriptList.Length < 5)
			{
				this.IsBookmarked = true;
				this.AddScriptNameToBookmarkedScriptListIfNotPresent(this.mRecording.Name);
				this.ParentWindow.mCommonHandler.OnMacroBookmarkChanged(this.mRecording.Name, true);
			}
			else
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this.mMacroRecorderWindow, LocaleStrings.GetLocalizedString("STRING_BOOKMARK_MACRO_WARNING", ""), 4.0, true);
			}
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_window_bookmark", null, this.mRecording.RecordingType.ToString(), null, null, null);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00038E5C File Offset: 0x0003705C
		private void DeleteScriptImg_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			MacroRecording currentRecording = (from MacroRecording macro in MacroGraph.Instance.Vertices
				where string.Equals(macro.Name, this.mRecording.Name, StringComparison.InvariantCultureIgnoreCase)
				select macro).FirstOrDefault<MacroRecording>();
			if (currentRecording == null)
			{
				return;
			}
			if (currentRecording.Parents.Count > 0)
			{
				this.mDeleteScriptMessageWindow = new CustomMessageWindow();
				this.mDeleteScriptMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DELETE_DEPENDENT_MACRO", "");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(LocaleStrings.GetLocalizedString("STRING_MACRO_IN_USE_BY_OTHER_MACROS", ""));
				stringBuilder.Append(" ");
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_MACRO_LOSE_CONFIGURABILITY", ""), new object[] { this.mRecording.Name }));
				this.mDeleteScriptMessageWindow.BodyTextBlock.Text = stringBuilder.ToString();
				this.mDeleteScriptMessageWindow.AddButton(ButtonColors.Red, LocaleStrings.GetLocalizedString("STRING_DELETE_ANYWAY", ""), delegate(object o, EventArgs evt)
				{
					int i;
					int j;
					for (i = currentRecording.Parents.Count - 1; i >= 0; i = j - 1)
					{
						MacroRecording macroRecording = (from MacroRecording macro in MacroGraph.Instance.Vertices
							where macro.Equals(currentRecording.Parents[i])
							select macro).FirstOrDefault<MacroRecording>();
						this.mMacroRecorderWindow.FlattenRecording(currentRecording.Parents[i] as MacroRecording, false);
						CommonHandlers.SaveMacroJson(currentRecording.Parents[i] as MacroRecording, (currentRecording.Parents[i] as MacroRecording).Name + ".json");
						foreach (object obj in this.mMacroRecorderWindow.mScriptsStackPanel.Children)
						{
							SingleMacroControl singleMacroControl = (SingleMacroControl)obj;
							if (singleMacroControl.mRecording.Name.ToLower(CultureInfo.InvariantCulture).Trim() == macroRecording.Name.ToLower(CultureInfo.InvariantCulture).Trim())
							{
								singleMacroControl.mScriptSettingsImg.ImageName = "macro_settings";
							}
						}
						MacroGraph.Instance.DeLinkMacroChild(currentRecording.Parents[i] as MacroRecording);
						j = i;
					}
					this.DeleteMacroScript();
					CommonHandlers.RefreshAllMacroRecorderWindow();
				}, null, false, null);
				this.mDeleteScriptMessageWindow.AddButton(ButtonColors.White, LocaleStrings.GetLocalizedString("STRING_DONT_DELETE", ""), delegate(object o, EventArgs evt)
				{
				}, null, false, null);
				this.mDeleteScriptMessageWindow.CloseButtonHandle(delegate(object o, EventArgs evt)
				{
				}, null);
				this.mDeleteScriptMessageWindow.Owner = this.ParentWindow;
				this.mDeleteScriptMessageWindow.ShowDialog();
				return;
			}
			if (!this.ParentWindow.EngineInstanceRegistry.ShowMacroDeletePopup)
			{
				this.DeleteMacroScript();
				return;
			}
			this.mDeleteScriptMessageWindow = new CustomMessageWindow();
			this.mDeleteScriptMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DELETE_MACRO", "");
			this.mDeleteScriptMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DELETE_SCRIPT", "");
			this.mDeleteScriptMessageWindow.CheckBox.Content = LocaleStrings.GetLocalizedString("STRING_DOWNLOAD_GOOGLE_APP_POPUP_STRING_04", "");
			this.mDeleteScriptMessageWindow.CheckBox.Visibility = Visibility.Visible;
			this.mDeleteScriptMessageWindow.CheckBox.IsChecked = new bool?(false);
			this.mDeleteScriptMessageWindow.AddButton(ButtonColors.Red, LocaleStrings.GetLocalizedString("STRING_DELETE", ""), new EventHandler(this.FlattenTargetMacrosAndDeleteSourceMacro), null, false, null);
			this.mDeleteScriptMessageWindow.AddButton(ButtonColors.White, LocaleStrings.GetLocalizedString("STRING_CANCEL", ""), delegate(object o, EventArgs evt)
			{
				this.ParentWindow.EngineInstanceRegistry.ShowMacroDeletePopup = !this.mDeleteScriptMessageWindow.CheckBox.IsChecked.Value;
			}, null, false, null);
			this.mDeleteScriptMessageWindow.CloseButtonHandle(delegate(object o, EventArgs evt)
			{
			}, null);
			this.mDeleteScriptMessageWindow.Owner = this.ParentWindow;
			this.mDeleteScriptMessageWindow.ShowDialog();
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x000089DE File Offset: 0x00006BDE
		private void FlattenTargetMacrosAndDeleteSourceMacro(object sender, EventArgs e)
		{
			this.UpdateMacroDeleteWindowSettings();
			this.DeleteMacroScript();
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00039150 File Offset: 0x00037350
		private void PlayScriptImg_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.ParentWindow.mIsMacroPlaying)
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this.mMacroRecorderWindow, LocaleStrings.GetLocalizedString("STRING_STOP_THE_SCRIPT", ""), 4.0, true);
				return;
			}
			if (MacroGraph.CheckIfDependentMacrosAreAvailable(this.mRecording))
			{
				this.ToggleScriptPlayPauseUi(true);
				this.ParentWindow.mCommonHandler.PlayMacroScript(this.mRecording);
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_play", "macro_popup", this.mRecording.RecordingType.ToString(), string.IsNullOrEmpty(this.mRecording.MacroId) ? "local" : "community", null, null);
				this.ParentWindow.mCommonHandler.HideMacroRecorderWindow();
				return;
			}
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			customMessageWindow.Owner = this.mMacroRecorderWindow;
			BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_ERROR_IN_MERGE_MACRO", "");
			customMessageWindow.AddButton(ButtonColors.Blue, "STRING_OK", delegate(object o, EventArgs evt)
			{
			}, null, false, null);
			customMessageWindow.ShowDialog();
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00039298 File Offset: 0x00037498
		private void EditMacroName_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (string.Equals(this.mEditNameImg.ImageName, "edit_icon", StringComparison.InvariantCulture))
			{
				e.Handled = true;
				this.mScriptName.IsEnabled = true;
				this.mEditNameImg.ImageName = "macro_name_save";
				this.mScriptName.Width = this.mScriptNameGrid.ActualWidth - this.mEditNameImg.ActualWidth - this.mTimestamp.ActualWidth - this.mPrefix.ActualWidth - 30.0;
				this.mLastScriptName = this.mScriptName.Text;
				this.mScriptName.Focusable = true;
				this.mScriptName.IsReadOnly = false;
				this.mScriptName.Focus();
				BlueStacksUIBinding.Bind(this.mEditNameImg, "STRING_SAVE");
				this.mScriptName.CaretIndex = this.mScriptName.Text.Length;
				return;
			}
			this.PerformSaveMacroNameOperations();
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00039390 File Offset: 0x00037590
		private void PerformSaveMacroNameOperations()
		{
			this.mScriptName.IsEnabled = false;
			this.mScriptName.Focusable = false;
			this.mScriptName.IsReadOnly = true;
			this.mScriptName.BorderThickness = new Thickness(0.0);
			this.mEditNameImg.ImageName = "edit_icon";
			BlueStacksUIBinding.Bind(this.mEditNameImg, "STRING_RENAME");
			this.SaveMacroName();
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00039400 File Offset: 0x00037600
		private void SaveMacroName()
		{
			if (string.IsNullOrEmpty(this.mScriptName.Text.Trim()))
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this.ParentWindow.MacroRecorderWindow, LocaleStrings.GetLocalizedString("STRING_MACRO_NAME_NULL_MESSAGE", ""), 4.0, true);
				this.mScriptName.Text = this.mLastScriptName;
				return;
			}
			if ((from MacroRecording macro in MacroGraph.Instance.Vertices
				select macro.Name.ToLower(CultureInfo.InvariantCulture)).Contains(this.mScriptName.Text.ToLower(CultureInfo.InvariantCulture).Trim()) && !(this.mScriptName.Text.ToLower(CultureInfo.InvariantCulture).Trim() == this.mRecording.Name.ToLower(CultureInfo.InvariantCulture).Trim()))
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this.ParentWindow.MacroRecorderWindow, LocaleStrings.GetLocalizedString("STRING_MACRO_NOT_SAVED_MESSAGE", ""), 4.0, true);
				this.mScriptName.Text = this.mLastScriptName;
				return;
			}
			if (this.mScriptName.Text.Trim().IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", new object[]
				{
					LocaleStrings.GetLocalizedString("STRING_MACRO_NAME_ERROR", ""),
					Environment.NewLine,
					"\\ / : * ? \" < > |"
				});
				this.ParentWindow.mCommonHandler.AddToastPopup(this.ParentWindow.MacroRecorderWindow, text, 4.0, true);
				this.mScriptName.Text = this.mLastScriptName;
				return;
			}
			if (Constants.ReservedFileNamesList.Contains(this.mScriptName.Text.Trim().ToLower(CultureInfo.InvariantCulture)))
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this.ParentWindow.MacroRecorderWindow, LocaleStrings.GetLocalizedString("STRING_MACRO_FILE_NAME_ERROR", ""), 4.0, true);
				this.mScriptName.Text = this.mLastScriptName;
				return;
			}
			this.SaveScriptSettings();
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00039644 File Offset: 0x00037844
		private void SaveScriptSettings()
		{
			try
			{
				if (!string.Equals(this.mRecording.Shortcut, this.mMacroShortcutTextBox.Tag.ToString(), StringComparison.InvariantCulture) || !string.Equals(this.mRecording.Name.Trim(), this.mScriptName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase))
				{
					JsonSerializerSettings serializerSettings = Utils.GetSerializerSettings();
					serializerSettings.Formatting = Formatting.Indented;
					string text = Path.Combine(RegistryStrings.MacroRecordingsFolderPath, this.mRecording.Name + ".json");
					if (this.mRecording.Shortcut != this.mMacroShortcutTextBox.Tag.ToString())
					{
						if (!string.IsNullOrEmpty(this.mRecording.Shortcut) && MainWindow.sMacroMapping.ContainsKey(this.mRecording.Shortcut))
						{
							MainWindow.sMacroMapping.Remove(this.mRecording.Shortcut);
						}
						if (this.mMacroShortcutTextBox.Tag != null && !string.IsNullOrEmpty(this.mMacroShortcutTextBox.Tag.ToString()))
						{
							MainWindow.sMacroMapping[this.mMacroShortcutTextBox.Tag.ToString()] = this.mScriptName.Text;
						}
						if (this.mRecording.Shortcut != null && this.mMacroShortcutTextBox.Tag != null && !string.Equals(this.mRecording.Shortcut, this.mMacroShortcutTextBox.Tag.ToString(), StringComparison.InvariantCulture))
						{
							ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_window_shortcutkey", null, this.mRecording.RecordingType.ToString(), null, null, null);
						}
						if (this.mMacroShortcutTextBox.Tag != null)
						{
							this.mRecording.Shortcut = this.mMacroShortcutTextBox.Tag.ToString();
						}
						if (this.mRecording.PlayOnStart)
						{
							this.ParentWindow.mAutoRunMacro = this.mRecording;
						}
						string text2 = JsonConvert.SerializeObject(this.mRecording, serializerSettings);
						File.WriteAllText(text, text2);
					}
					if (!string.Equals(this.mRecording.Name.Trim(), this.mScriptName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase))
					{
						string oldMacroName = this.mRecording.Name;
						MacroRecording macroRecording = (from MacroRecording macro in MacroGraph.Instance.Vertices
							where string.Equals(macro.Name, this.mRecording.Name, StringComparison.InvariantCultureIgnoreCase)
							select macro).FirstOrDefault<MacroRecording>();
						macroRecording.Name = this.mScriptName.Text.ToLower(CultureInfo.InvariantCulture).Trim();
						this.mRecording.Name = this.mScriptName.Text.Trim();
						if (this.mRecording.PlayOnStart)
						{
							this.ParentWindow.mAutoRunMacro = this.mRecording;
						}
						string text3 = JsonConvert.SerializeObject(this.mRecording, serializerSettings);
						File.WriteAllText(text, text3);
						string text4 = Path.Combine(RegistryStrings.MacroRecordingsFolderPath, this.mScriptName.Text.Trim() + ".json");
						File.Move(text, text4);
						foreach (MacroRecording macroRecording2 in macroRecording.Parents.Cast<MacroRecording>())
						{
							foreach (MergedMacroConfiguration mergedMacroConfiguration in macroRecording2.MergedMacroConfigurations)
							{
								List<string> list = new List<string>();
								IEnumerable<string> macrosToRun = mergedMacroConfiguration.MacrosToRun;
								
								foreach (string text5 in macrosToRun.Select(macroToRun => 
								{
									if (!string.Equals(oldMacroName, macroToRun, StringComparison.CurrentCultureIgnoreCase))
									{
										return macroToRun;
									}
									return macroToRun.Replace(macroToRun, this.mRecording.Name);
								}))
								{
									list.Add(text5);
								}
								mergedMacroConfiguration.MacrosToRun.Clear();
								foreach (string text6 in list)
								{
									mergedMacroConfiguration.MacrosToRun.Add(text6);
								}
							}
							CommonHandlers.SaveMacroJson(macroRecording2, CommonHandlers.GetCompleteMacroRecordingPath(macroRecording2.Name));
							CommonHandlers.OnMacroSettingChanged(macroRecording2);
						}
						if (this.IsBookmarked)
						{
							SingleMacroControl.DeleteScriptNameFromBookmarkedScriptListIfPresent(oldMacroName);
							this.AddScriptNameToBookmarkedScriptListIfNotPresent(this.mRecording.Name);
						}
					}
					CommonHandlers.OnMacroSettingChanged(this.mRecording);
					CommonHandlers.RefreshAllMacroRecorderWindow();
					CommonHandlers.ReloadMacroShortcutsForAllInstances();
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error in saving macro settings: " + ex.ToString());
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x000089EC File Offset: 0x00006BEC
		private void NoSelection_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.mScriptName.SelectionLength = 0;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00039B70 File Offset: 0x00037D70
		private bool Valid(Key key)
		{
			if (key == Key.Escape || key == Key.LeftAlt || key == Key.RightAlt || key == Key.LeftCtrl || key == Key.RightCtrl || key == Key.RightShift || key == Key.LeftShift || key == Key.Capital || key == Key.Return || key == Key.Space || key == Key.Delete)
			{
				return false;
			}
			if (this.ParentWindow.mCommonHandler.mShortcutsConfigInstance != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0} + {1} + {2}", new object[]
				{
					IMAPKeys.GetStringForFile(Key.LeftCtrl),
					IMAPKeys.GetStringForFile(Key.LeftAlt),
					IMAPKeys.GetStringForFile(key)
				});
				using (List<ShortcutKeys>.Enumerator enumerator = this.ParentWindow.mCommonHandler.mShortcutsConfigInstance.Shortcut.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (string.Equals(enumerator.Current.ShortcutKey, text, StringComparison.InvariantCulture))
						{
							this.ParentWindow.mCommonHandler.AddToastPopup(this.ParentWindow.MacroRecorderWindow, LocaleStrings.GetLocalizedString("STRING_ALREADY_IN_USE_MESSAGE", ""), 4.0, true);
							return false;
						}
					}
				}
			}
			if (!MainWindow.sMacroMapping.ContainsKey(IMAPKeys.GetStringForFile(key)))
			{
				return true;
			}
			if (MainWindow.sMacroMapping[IMAPKeys.GetStringForFile(key)] != this.mRecording.Name)
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this.ParentWindow.MacroRecorderWindow, LocaleStrings.GetLocalizedString("STRING_ALREADY_IN_USE_MESSAGE", ""), 4.0, true);
				return false;
			}
			return true;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00039D04 File Offset: 0x00037F04
		private void MacroShortcutPreviewKeyDown(object sender, KeyEventArgs e)
		{
			this.mMacroShortcutTextBox.Text = "";
			this.mMacroShortcutTextBox.Tag = "";
			Key key = ((e.Key == Key.System) ? e.SystemKey : e.Key);
			if (IMAPKeys.mDictKeys.ContainsKey(key) && this.Valid(key))
			{
				this.mMacroShortcutTextBox.Text = IMAPKeys.GetStringForUI(key);
				this.mMacroShortcutTextBox.Tag = IMAPKeys.GetStringForFile(key);
			}
			else
			{
				this.mMacroShortcutTextBox.Text = "";
				this.mMacroShortcutTextBox.Tag = "";
			}
			e.Handled = true;
			this.SaveScriptSettings();
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x000089FA File Offset: 0x00006BFA
		private void ScriptName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Return)
			{
				this.PerformSaveMacroNameOperations();
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00008A0B File Offset: 0x00006C0B
		private void ScriptName_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.PerformSaveMacroNameOperations();
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00008A0B File Offset: 0x00006C0B
		private void ScriptName_LostFocus(object sender, RoutedEventArgs e)
		{
			this.PerformSaveMacroNameOperations();
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00008A13 File Offset: 0x00006C13
		private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
		{
			this.mMacroRecorderWindow.OpenCommunityAndCloseMacroWindow(this.mRecording.AuthorPageUrl.ToString());
			e.Handled = true;
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00039DB4 File Offset: 0x00037FB4
		private void UserNameHyperlink_Loaded(object sender, RoutedEventArgs e)
		{
			if (!string.IsNullOrEmpty(this.mRecording.User))
			{
				this.mUserNameHyperlink.Inlines.Clear();
				this.mUserNameHyperlink.Inlines.Add(this.mRecording.User);
				if (this.mRecording.AuthorPageUrl != null && !string.IsNullOrEmpty(this.mRecording.AuthorPageUrl.ToString()))
				{
					this.mUserNameHyperlink.NavigateUri = this.mRecording.AuthorPageUrl;
				}
				this.mScriptName.FontSize = 13.0;
				this.mUserNameTextblock.Visibility = Visibility.Visible;
			}
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00008A37 File Offset: 0x00006C37
		private void CommunityMacroPage_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mMacroRecorderWindow.OpenCommunityAndCloseMacroWindow(this.mRecording.MacroPageUrl.ToString());
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00008A54 File Offset: 0x00006C54
		private void ScriptControl_Loaded(object sender, RoutedEventArgs e)
		{
			if (!string.IsNullOrEmpty(this.mRecording.User))
			{
				this.mCommunityMacroImage.Visibility = Visibility.Visible;
			}
		}

		// Token: 0x0400060E RID: 1550
		private MainWindow ParentWindow;

		// Token: 0x0400060F RID: 1551
		internal MacroRecorderWindow mMacroRecorderWindow;

		// Token: 0x04000610 RID: 1552
		internal MacroRecording mRecording;

		// Token: 0x04000611 RID: 1553
		internal MacroSettingsWindow mMacroSettingsWindow;

		// Token: 0x04000612 RID: 1554
		private CustomMessageWindow mDeleteScriptMessageWindow;

		// Token: 0x04000613 RID: 1555
		private bool mIsBookmarked;

		// Token: 0x04000614 RID: 1556
		private string mLastScriptName;
	}
}


