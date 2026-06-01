using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000F6 RID: 246
	public partial class MacroRecorderWindow : CustomWindow, IDisposable
	{
		// Token: 0x06000A61 RID: 2657 RVA: 0x0003A3CC File Offset: 0x000385CC
		public MacroRecorderWindow(MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			base.Owner = this.ParentWindow;
			base.IsShowGLWindow = true;
			this.mScriptsStackPanel = this.mScriptsListScrollbar.Content as StackPanel;
			base.WindowStartupLocation = WindowStartupLocation.CenterOwner;
			if (window != null)
			{
				window.mCommonHandler.MacroSettingChangedEvent += this.ParentWindow_MacroSettingChangedEvent;
			}
			this.Init();
			if (this.ParentWindow != null)
			{
				if (FeatureManager.Instance.IsCustomUIForNCSoft)
				{
					this.ParentWindow.mNCTopBar.mMacroPlayControl.ScriptPlayEvent -= this.ParentWindow_ScriptPlayEvent;
					this.ParentWindow.mNCTopBar.mMacroPlayControl.ScriptStopEvent -= this.MacroPlayControl_ScriptStopEvent;
					this.ParentWindow.mNCTopBar.mMacroPlayControl.ScriptPlayEvent += this.ParentWindow_ScriptPlayEvent;
					this.ParentWindow.mNCTopBar.mMacroPlayControl.ScriptStopEvent += this.MacroPlayControl_ScriptStopEvent;
					return;
				}
				this.ParentWindow.mTopBar.mMacroPlayControl.ScriptPlayEvent -= this.ParentWindow_ScriptPlayEvent;
				this.ParentWindow.mTopBar.mMacroPlayControl.ScriptStopEvent -= this.MacroPlayControl_ScriptStopEvent;
				this.ParentWindow.mTopBar.mMacroPlayControl.ScriptPlayEvent += this.ParentWindow_ScriptPlayEvent;
				this.ParentWindow.mTopBar.mMacroPlayControl.ScriptStopEvent += this.MacroPlayControl_ScriptStopEvent;
			}
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0003A578 File Offset: 0x00038778
		public void ShowAtCenter()
		{
			base.Show();
			RECT rect;
			NativeMethods.GetWindowRect((base.Owner as MainWindow).Handle, out rect);
			RECT rect2;
			NativeMethods.GetWindowRect(new WindowInteropHelper(this).Handle, out rect2);
			RECT rect3 = new RECT
			{
				Left = (rect.Right - rect.Left - rect2.Right + rect2.Left) / 2 + rect.Left,
				Top = (rect.Bottom - rect.Top - rect2.Bottom + rect2.Top) / 2 + rect.Top
			};
			rect3.Right = rect3.Left + rect2.Right - rect2.Left;
			rect3.Bottom = rect3.Top + rect2.Bottom - rect2.Top;
			WindowPlacement.SetPlacement(new WindowInteropHelper(this).Handle, rect3);
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0003A670 File Offset: 0x00038870
		private void ParentWindow_MacroSettingChangedEvent(MacroRecording record)
		{
			if (record.PlayOnStart)
			{
				foreach (object obj in this.mScriptsStackPanel.Children)
				{
					SingleMacroControl singleMacroControl = (SingleMacroControl)obj;
					if (singleMacroControl.mRecording.Name.ToLower(CultureInfo.InvariantCulture).Trim() == record.Name.ToLower(CultureInfo.InvariantCulture).Trim())
					{
						this.ChangeAutorunImageVisibility(singleMacroControl.mAutorunImage, Visibility.Visible);
					}
					else
					{
						this.ChangeAutorunImageVisibility(singleMacroControl.mAutorunImage, Visibility.Hidden);
						if (singleMacroControl.mRecording.PlayOnStart)
						{
							singleMacroControl.mRecording.PlayOnStart = false;
							if (singleMacroControl.mMacroSettingsWindow != null)
							{
								singleMacroControl.mMacroSettingsWindow.mPlayOnStartCheckBox.IsChecked = new bool?(false);
							}
							JsonSerializerSettings serializerSettings = Utils.GetSerializerSettings();
							serializerSettings.Formatting = Formatting.Indented;
							string text = JsonConvert.SerializeObject(singleMacroControl.mRecording, serializerSettings);
							File.WriteAllText(CommonHandlers.GetCompleteMacroRecordingPath(singleMacroControl.mRecording.Name), text);
						}
					}
				}
			}
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0003A794 File Offset: 0x00038994
		private void ChangeAutorunImageVisibility(CustomPictureBox cpb, Visibility visibility)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				cpb.Visibility = visibility;
			}), new object[0]);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0003A7D4 File Offset: 0x000389D4
		private void MacroPlayControl_ScriptStopEvent(string tag)
		{
			SingleMacroControl controlFromTag = this.GetControlFromTag(tag);
			if (controlFromTag != null)
			{
				controlFromTag.ToggleScriptPlayPauseUi(false);
			}
			if ((controlFromTag == null || !controlFromTag.mRecording.DonotShowWindowOnFinish) && !this.ParentWindow.IsClosed)
			{
				this.ParentWindow.mCommonHandler.ShowMacroRecorderWindow();
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0003A820 File Offset: 0x00038A20
		private void ParentWindow_ScriptPlayEvent(string tag)
		{
			SingleMacroControl controlFromTag = this.GetControlFromTag(tag);
			if (controlFromTag != null)
			{
				controlFromTag.ToggleScriptPlayPauseUi(true);
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0003A840 File Offset: 0x00038A40
		public void Init()
		{
			this.ParentWindow.mIsScriptsPresent = false;
			this.mAlternateBackgroundColor = false;
			this.AddScriptsToStackPanel();
			if (!this.ParentWindow.mIsScriptsPresent)
			{
				this.mNoScriptsGrid.Visibility = Visibility.Visible;
				this.mExport.IsEnabled = false;
				this.mExport.Opacity = 0.4;
			}
			else
			{
				this.mNoScriptsGrid.Visibility = Visibility.Collapsed;
				this.mExport.IsEnabled = true;
				this.mExport.Opacity = 1.0;
			}
			if (this.ParentWindow.mIsMacroRecorderActive)
			{
				this.mStartMacroRecordingBtn.Visibility = Visibility.Collapsed;
				this.mStopMacroRecordingBtn.Visibility = Visibility.Visible;
			}
			else
			{
				this.mStartMacroRecordingBtn.Visibility = Visibility.Visible;
				this.mStopMacroRecordingBtn.Visibility = Visibility.Collapsed;
			}
			this.ToggleUI(this.ParentWindow.mIsMacroRecorderActive);
			if (this.ParentWindow.mIsMacroPlaying)
			{
				this.mStartMacroRecordingBtn.Visibility = Visibility.Hidden;
				this.mStopMacroRecordingBtn.Visibility = Visibility.Hidden;
			}
			this.ShowLoadingGrid(false);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0003A94C File Offset: 0x00038B4C
		private void AddScriptsToStackPanel()
		{
			foreach (MacroRecording macroRecording in from MacroRecording macro in MacroGraph.Instance.Vertices
				orderby DateTime.ParseExact(macro.TimeCreated, "yyyyMMddTHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal)
				select macro)
			{
				if (macroRecording != null && !string.IsNullOrEmpty(macroRecording.Name) && !string.IsNullOrEmpty(macroRecording.TimeCreated))
				{
					if (macroRecording.Events == null)
					{
						ObservableCollection<MergedMacroConfiguration> mergedMacroConfigurations = macroRecording.MergedMacroConfigurations;
						if (mergedMacroConfigurations == null || mergedMacroConfigurations.Count <= 0)
						{
							continue;
						}
					}
					this.ParentWindow.mIsScriptsPresent = true;
					SingleMacroControl singleMacroControl = new SingleMacroControl(this.ParentWindow, macroRecording, this)
					{
						Tag = macroRecording.Name
					};
					if (this.ParentWindow.mIsMacroPlaying && !string.Equals(this.ParentWindow.mMacroPlaying, macroRecording.Name, StringComparison.InvariantCulture))
					{
						CommonHandlers.DisableScriptControl(singleMacroControl);
					}
					else if (this.ParentWindow.mIsMacroPlaying)
					{
						singleMacroControl.mEditNameImg.IsEnabled = false;
					}
					else if (this.ParentWindow.mIsMacroRecorderActive)
					{
						CommonHandlers.DisableScriptControl(singleMacroControl);
					}
					if (macroRecording.PlayOnStart)
					{
						singleMacroControl.mAutorunImage.Visibility = Visibility.Visible;
					}
					if (this.mAlternateBackgroundColor)
					{
						BlueStacksUIBinding.BindColor(singleMacroControl, global::System.Windows.Controls.Control.BackgroundProperty, "DarkBandingColor");
					}
					else
					{
						BlueStacksUIBinding.BindColor(singleMacroControl, global::System.Windows.Controls.Control.BackgroundProperty, "LightBandingColor");
					}
					this.mAlternateBackgroundColor = !this.mAlternateBackgroundColor;
					this.mScriptsStackPanel.Children.Add(singleMacroControl);
				}
			}
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0003AAFC File Offset: 0x00038CFC
		private SingleMacroControl GetControlFromTag(string tag)
		{
			foreach (object obj in this.mScriptsStackPanel.Children)
			{
				SingleMacroControl singleMacroControl = (SingleMacroControl)obj;
				if ((string)singleMacroControl.Tag == tag)
				{
					return singleMacroControl;
				}
			}
			return null;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0003AB70 File Offset: 0x00038D70
		private void OpenScriptFolder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (Directory.Exists(RegistryStrings.MacroRecordingsFolderPath))
			{
				using (Process process = new Process())
				{
					process.StartInfo.UseShellExecute = true;
					process.StartInfo.FileName = RegistryStrings.MacroRecordingsFolderPath;
					process.Start();
				}
			}
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00008B2B File Offset: 0x00006D2B
		private void Close_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.HideMacroRecorderWindow();
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0003ABD0 File Offset: 0x00038DD0
		private void mStartMacroRecordingBtn_Click(object sender, RoutedEventArgs e)
		{
			this.ParentWindow.mCommonHandler.StartMacroRecording();
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "new_macro_record", null, RecordingTypes.SingleRecording.ToString(), null, null, null);
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0003AC24 File Offset: 0x00038E24
		private void mStopMacroRecordingBtn_Click(object sender, RoutedEventArgs e)
		{
			this.ParentWindow.mCommonHandler.StopMacroRecording();
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_record_stop", null, RecordingTypes.SingleRecording.ToString(), null, null, null);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00008B3D File Offset: 0x00006D3D
		internal void PerformStopMacroAfterSave()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.ParentWindow.mTopBar.HideRecordingIcons();
				this.ParentWindow.mCommonHandler.ShowMacroRecorderWindow();
				this.mStartMacroRecordingBtn.Visibility = Visibility.Visible;
				this.mStopMacroRecordingBtn.Visibility = Visibility.Collapsed;
				this.ParentWindow.mIsMacroRecorderActive = false;
			}), new object[0]);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0003AC78 File Offset: 0x00038E78
		internal void SaveOperation(string events)
		{
			try
			{
				if (!string.Equals(events, "[]", StringComparison.InvariantCulture))
				{
					string macroRecordingsFolderPath = RegistryStrings.MacroRecordingsFolderPath;
					MacroRecording macroRecording = new MacroRecording();
					string text = DateTime.Now.ToString("yyyyMMddTHHmmss", CultureInfo.InvariantCulture);
					macroRecording.TimeCreated = text;
					macroRecording.Name = CommonHandlers.GetMacroName("Macro");
					macroRecording.Events = JsonConvert.DeserializeObject<List<MacroEvents>>(events, Utils.GetSerializerSettings());
					this.SaveMacroRecord(macroRecording);
				}
				else
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_OPERATION_MESSAGE", ""), 4.0, true);
				}
				this.PerformStopMacroAfterSave();
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in SaveOperations. Exception: " + ex.ToString());
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0003AD44 File Offset: 0x00038F44
		internal void SaveMacroRecord(MacroRecording record)
		{
			CommonHandlers.SaveMacroJson(record, record.Name + ".json");
			MacroGraph.Instance.AddVertex(record);
			MacroGraph.LinkMacroChilds(record);
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.ParentWindow.mIsMacroRecorderActive = false;
				foreach (KeyValuePair<string, MainWindow> keyValuePair in BlueStacksUIUtils.DictWindows)
				{
					if (keyValuePair.Value.MacroRecorderWindow != null)
					{
						new SingleMacroControl(keyValuePair.Value, record, this).Tag = record.Name;
						keyValuePair.Value.MacroRecorderWindow.mNoScriptsGrid.Visibility = Visibility.Collapsed;
						this.mExport.IsEnabled = true;
						this.mExport.Opacity = 1.0;
						if (!keyValuePair.Value.mIsScriptsPresent)
						{
							keyValuePair.Value.mIsScriptsPresent = true;
						}
						keyValuePair.Value.MacroRecorderWindow.mScriptsStackPanel.Children.Clear();
						keyValuePair.Value.MacroRecorderWindow.Init();
						keyValuePair.Value.MacroRecorderWindow.mScriptsListScrollbar.ScrollToEnd();
						int num = keyValuePair.Value.MacroRecorderWindow.mScriptsStackPanel.Children.Count - 1;
						SingleMacroControl singleMacroControl = keyValuePair.Value.MacroRecorderWindow.mScriptsStackPanel.Children[num] as SingleMacroControl;
						BlueStacksUIBinding.BindColor(singleMacroControl.mGrid, global::System.Windows.Controls.Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
						BlueStacksUIBinding.BindColor(singleMacroControl.mScriptName, TextBlock.ForegroundProperty, "WhiteMouseOutBorderBackground");
						BlueStacksUIBinding.BindColor(singleMacroControl.mMacroShortcutTextBox, TextBlock.ForegroundProperty, "DualTextBlockForeground");
					}
				}
			}), new object[0]);
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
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

		// Token: 0x06000A72 RID: 2674 RVA: 0x0003ADC0 File Offset: 0x00038FC0
		internal void ToggleUI(bool isRecording)
		{
			if (isRecording)
			{
				this.mStopMacroRecordingBtn.Visibility = Visibility.Visible;
				this.mStartMacroRecordingBtn.Visibility = Visibility.Collapsed;
				this.mNoScriptsGrid.Visibility = Visibility.Collapsed;
				this.mScriptsGrid.Visibility = Visibility.Visible;
				return;
			}
			this.mStopMacroRecordingBtn.Visibility = Visibility.Collapsed;
			this.mStartMacroRecordingBtn.Visibility = Visibility.Visible;
			if (this.ParentWindow.mIsScriptsPresent)
			{
				this.mNoScriptsGrid.Visibility = Visibility.Collapsed;
				this.mScriptsGrid.Visibility = Visibility.Visible;
				return;
			}
			this.mNoScriptsGrid.Visibility = Visibility.Visible;
			this.mScriptsGrid.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0003AE58 File Offset: 0x00039058
		private void ShowLoadingGrid(bool isShow)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (isShow)
				{
					this.mLoadingGrid.Visibility = Visibility.Visible;
					return;
				}
				this.mLoadingGrid.Visibility = Visibility.Collapsed;
			}), new object[0]);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0003AE98 File Offset: 0x00039098
		private void ExportBtn_Click(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_window_export", null, null, null, null, null);
			if (this.ParentWindow.mIsScriptsPresent)
			{
				this.mOverlayGrid.Visibility = Visibility.Visible;
				if (this.mExportMacroWindow == null)
				{
					this.mExportMacroWindow = new ExportMacroWindow(this, this.ParentWindow)
					{
						Owner = this
					};
					this.mExportMacroWindow.Init();
					this.mExportMacroWindow.ShowDialog();
					return;
				}
			}
			else
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_MACRO_AVAILABLE", ""), 4.0, true);
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0003AF4C File Offset: 0x0003914C
		private void MergeMacroBtn_Click(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_icon", null, null, null, null, null);
			if (this.ParentWindow.mIsScriptsPresent)
			{
				this.mOverlayGrid.Visibility = Visibility.Visible;
				if (this.mMergeMacroWindow == null)
				{
					this.mMergeMacroWindow = new MergeMacroWindow(this, this.ParentWindow)
					{
						Owner = this.ParentWindow
					};
					this.mMergeMacroWindow.Init(null, null);
					this.mMergeMacroWindow.Show();
					return;
				}
			}
			else
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_MACRO_AVAILABLE", ""), 4.0, true);
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0003B004 File Offset: 0x00039204
		private void ImportBtn_Click(object sender, MouseButtonEventArgs e)
		{
			try
			{
				if (this.ParentWindow.mIsMacroPlaying)
				{
					CustomMessageWindow customMessageWindow = new CustomMessageWindow();
					customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_IMPORT_MACRO_WARNING", "");
					customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_MACRO_WARNING", "");
					customMessageWindow.AddButton(ButtonColors.Blue, LocaleStrings.GetLocalizedString("STRING_STOP_IMPORT", ""), delegate(object o, EventArgs e)
					{
						this.ParentWindow.mTopBar.mMacroPlayControl.StopMacro();
						this.ImportMacro();
					}, null, false, null);
					customMessageWindow.Owner = this;
					customMessageWindow.ShowDialog();
				}
				else
				{
					this.ImportMacro();
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in Importing file. err: " + ex.ToString());
				this.ShowLoadingGrid(false);
			}
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0003B0C4 File Offset: 0x000392C4
		private void ImportMacro()
		{
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_window_import", null, null, null, null, null);
			using (OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Multiselect = true,
				Filter = "Json files (*.json)|*.json"
			})
			{
				if (openFileDialog.ShowDialog() == global::System.Windows.Forms.DialogResult.OK && openFileDialog.FileNames.Length != 0)
				{
					if (string.Equals(Path.GetDirectoryName(openFileDialog.FileNames[0]), RegistryStrings.MacroRecordingsFolderPath, StringComparison.InvariantCultureIgnoreCase))
					{
						CustomMessageWindow customMessageWindow = new CustomMessageWindow();
						customMessageWindow.Owner = this;
						BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_SAME_MACRO_EXISTS", "");
						customMessageWindow.AddButton(ButtonColors.Blue, "STRING_OK", delegate(object o, EventArgs evt)
						{
						}, null, false, null);
						customMessageWindow.ShowDialog();
					}
					else
					{
						this.RunImportMacroScriptBacgroundWorker(openFileDialog.FileNames.ToList<string>());
					}
				}
			}
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0003B1C8 File Offset: 0x000393C8
		internal void RunImportMacroScriptBacgroundWorker(List<string> fileNames)
		{
			using (BackgroundWorker backgroundWorker = new BackgroundWorker())
			{
				backgroundWorker.DoWork += this.BgImport_DoWork;
				backgroundWorker.RunWorkerCompleted += this.BgImport_RunWorkerCompleted;
				this.ShowLoadingGrid(true);
				backgroundWorker.RunWorkerAsync(fileNames);
			}
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0003B22C File Offset: 0x0003942C
		private void BgImport_DoWork(object sender, DoWorkEventArgs e)
		{
			try
			{
				e.Result = this.CopyMacroScriptIfFileFormatSupported(e.Argument as List<string>);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in Importing file. err: " + ex.ToString());
				e.Result = true;
			}
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00008B5D File Offset: 0x00006D5D
		private void BgImport_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			this.ValidateReturnCode((int)e.Result);
			if ((int)e.Result == 0)
			{
				CommonHandlers.RefreshAllMacroWindowWithScroll();
			}
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0003B28C File Offset: 0x0003948C
		internal void ValidateReturnCode(int retCode)
		{
			this.ShowLoadingGrid(false);
			if (retCode == 2)
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_FILE_FORMAT_NOT_SUPPORTED", ""), 4.0, true);
				return;
			}
			if (retCode == 3)
			{
				this.ShowMacroImportWizard();
				if (this.mNewlyAddedMacrosList.Count > 0)
				{
					CommonHandlers.RefreshAllMacroWindowWithScroll();
					this.ShowMacroImportSuccessPopup();
					return;
				}
			}
			else
			{
				if (retCode == 1)
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_IMPORTING_CANCELLED", ""), 4.0, true);
					return;
				}
				if (retCode == 0)
				{
					if (!Directory.Exists(RegistryStrings.MacroRecordingsFolderPath))
					{
						Directory.CreateDirectory(RegistryStrings.MacroRecordingsFolderPath);
					}
					this.ShowMacroImportSuccessPopup();
				}
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0003B344 File Offset: 0x00039544
		internal int CopyMacroScriptIfFileFormatSupported(List<string> selectedFileNames)
		{
			int num2;
			try
			{
				this.mRenamingMacrosList.Clear();
				bool flag = false;
				List<string> list = new List<string>();
				List<MacroRecording> list2 = new List<MacroRecording>();
				foreach (string text in selectedFileNames)
				{
					MacroRecording macroRecording = JsonConvert.DeserializeObject<MacroRecording>(File.ReadAllText(text), Utils.GetSerializerSettings());
					if (macroRecording == null || string.IsNullOrEmpty(macroRecording.Name) || string.IsNullOrEmpty(macroRecording.TimeCreated) || (macroRecording.RecordingType == RecordingTypes.MultiRecording && (macroRecording.SourceRecordings == null || !macroRecording.SourceRecordings.Any<string>())))
					{
						list.Add(Path.GetFileNameWithoutExtension(text));
					}
					else
					{
						list2.Add(macroRecording);
					}
				}
				if (list2.Any((MacroRecording x) => x.RecordingType == RecordingTypes.MultiRecording))
				{
					this.AskUserHowToImportMultiMacro();
					if (this.mImportMultiMacroAsUnified == null)
					{
						return 1;
					}
				}
				int num = this.ImportMacroRecordings(list2, ref flag);
				if (num != 0)
				{
					num2 = num;
				}
				else
				{
					if (list.Count > 0)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_INVALID_FILES_LIST", ""), new object[] { string.Join(", ", list.ToArray()) });
						this.ParentWindow.mCommonHandler.AddToastPopup(this, text2, 4.0, true);
						if (list2.Count <= 0)
						{
							return 4;
						}
					}
					if (flag)
					{
						num2 = 3;
					}
					else
					{
						num2 = 0;
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Wrong file format wont import. err:" + ex.ToString());
				num2 = 2;
			}
			return num2;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0003B520 File Offset: 0x00039720
		internal int ImportMacroRecordings(List<MacroRecording> recordingsToImport, ref bool isShowRenameWizard)
		{
			try
			{
				this.mNewlyAddedMacrosList.Clear();
				foreach (MacroRecording macroRecording in recordingsToImport)
				{
					macroRecording.Shortcut = string.Empty;
					macroRecording.PlayOnStart = false;
					if (MacroRecorderWindow.CheckIfDuplicateMacroInImport(macroRecording.Name.ToLower(CultureInfo.InvariantCulture).Trim()))
					{
						isShowRenameWizard = true;
						this.mRenamingMacrosList.Add(macroRecording);
					}
					if (macroRecording.RecordingType == RecordingTypes.MultiRecording)
					{
						bool flag = false;
						bool? flag2 = this.mImportMultiMacroAsUnified;
						if (((flag == flag2.GetValueOrDefault()) & (flag2 != null)) && !this.mRenamingMacrosList.Contains(macroRecording))
						{
							new List<string>();
							if (MacroRecorderWindow.CheckIfDuplicateMacroInImport(macroRecording.Name, macroRecording.MergedMacroConfigurations.SelectMany((MergedMacroConfiguration macro) => macro.MacrosToRun)))
							{
								isShowRenameWizard = true;
								this.mRenamingMacrosList.AddIfNotContain(macroRecording);
							}
						}
					}
					if (!this.mRenamingMacrosList.Contains(macroRecording))
					{
						macroRecording.Name = macroRecording.Name.Trim();
						if (macroRecording.RecordingType == RecordingTypes.SingleRecording)
						{
							MacroGraph.Instance.AddVertex(macroRecording);
							this.mNewlyAddedMacrosList.Add(macroRecording);
							CommonHandlers.SaveMacroJson(macroRecording, macroRecording.Name + ".json");
						}
						else
						{
							this.ImportMultiMacro(macroRecording, this.mImportMultiMacroAsUnified.Value, this.mNewlyAddedMacrosList, null);
						}
					}
				}
				foreach (MacroRecording macroRecording2 in this.mNewlyAddedMacrosList)
				{
					MacroGraph.LinkMacroChilds(macroRecording2);
				}
			}
			catch
			{
				throw;
			}
			return 0;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00008B82 File Offset: 0x00006D82
		private void AskUserHowToImportMultiMacro()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_IMPORT_DEPENDENT_MACRO", "");
				customMessageWindow.AddButton(ButtonColors.Blue, "STRING_IMPORT_ALL_MACROS", delegate(object o, EventArgs evt)
				{
					this.mImportMultiMacroAsUnified = new bool?(false);
					ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_import_all", null, null, null, null, null);
				}, null, false, null);
				customMessageWindow.AddButton(ButtonColors.White, "STRING_IMPORT_UNIFIED", delegate(object o, EventArgs evt)
				{
					this.mImportMultiMacroAsUnified = new bool?(true);
					ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_import_unify", null, null, null, null, null);
				}, null, false, null);
				BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_IMPORT_DEPENDENT_MACRO_UNIFIED", "");
				customMessageWindow.BodyWarningTextBlock.Visibility = Visibility.Visible;
				BlueStacksUIBinding.Bind(customMessageWindow.BodyWarningTextBlock, "STRING_UNIFIYING_LOSE_CONFIGURE", "");
				customMessageWindow.CloseButtonHandle(delegate(object o, EventArgs evt)
				{
					ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_import_cancel", null, null, null, null, null);
					this.mImportMultiMacroAsUnified = null;
				}, null);
				customMessageWindow.Owner = this;
				customMessageWindow.ShowDialog();
			}), new object[0]);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0003B718 File Offset: 0x00039918
		private List<MacroEvents> GetFlattenedEventsFromMultiRecording(MacroRecording srcRecording, long initialTime, out long elapsedTime, bool isExternalMacro = false)
		{
			List<MacroEvents> list = new List<MacroEvents>();
			elapsedTime = initialTime;
			List<MacroRecording> list2 = MacroGraph.Instance.Vertices.Cast<MacroRecording>().ToList<MacroRecording>();
			if (isExternalMacro)
			{
				list2.Clear();
				foreach (string text in srcRecording.SourceRecordings)
				{
					MacroRecording macroRecording = JsonConvert.DeserializeObject<MacroRecording>(text, Utils.GetSerializerSettings());
					list2.Add(macroRecording);
				}
			}
			try
			{
				foreach (MergedMacroConfiguration mergedMacroConfiguration in srcRecording.MergedMacroConfigurations)
				{
					for (int i = 0; i < mergedMacroConfiguration.LoopCount; i++)
					{
						using (IEnumerator<string> enumerator3 = mergedMacroConfiguration.MacrosToRun.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								string gMacro = enumerator3.Current;
								MacroRecording macroRecording2 = list2.Where((MacroRecording macro) => string.Equals(gMacro, macro.Name, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault<MacroRecording>();
								if (macroRecording2.RecordingType == RecordingTypes.SingleRecording)
								{
									list.AddRange(MacroRecorderWindow.GetRecordingEventsFromSourceRecording(macroRecording2, mergedMacroConfiguration.Acceleration, elapsedTime, ref elapsedTime));
								}
								else
								{
									list.AddRange(this.GetFlattenedEventsFromMultiRecording(macroRecording2, elapsedTime, out elapsedTime, false));
								}
								elapsedTime += (long)(mergedMacroConfiguration.LoopInterval * 1000);
							}
						}
						elapsedTime += (long)(mergedMacroConfiguration.DelayNextScript * 1000);
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Couldn't get flattened events. Ex: {0}", new object[] { ex });
			}
			return list;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0003B910 File Offset: 0x00039B10
		internal void FlattenRecording(MacroRecording srcRecording, bool isExternalMacro = false)
		{
			Logger.Info("Will attempt to flatten {0}", new object[] { srcRecording.Name });
			long num;
			srcRecording.Events = this.GetFlattenedEventsFromMultiRecording(srcRecording, 0L, out num, isExternalMacro);
			srcRecording.SourceRecordings = null;
			srcRecording.MergedMacroConfigurations = null;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0003B958 File Offset: 0x00039B58
		private static MacroRecording GetFixedMultiMacroSourceRecording(MacroRecording record, string baseChildRecordingName)
		{
			try
			{
				MacroRecording macroRecording = record.DeepCopy<MacroRecording>();
				macroRecording.Name = MacroRecorderWindow.GetDependentRecordingName(baseChildRecordingName, macroRecording.Name);
				macroRecording.MergedMacroConfigurations.Clear();
				foreach (MergedMacroConfiguration mergedMacroConfiguration in record.MergedMacroConfigurations)
				{
					MergedMacroConfiguration mergedMacroConfiguration2 = mergedMacroConfiguration.DeepCopy<MergedMacroConfiguration>();
					mergedMacroConfiguration2.MacrosToRun.Clear();
					foreach (string text in mergedMacroConfiguration.MacrosToRun)
					{
						mergedMacroConfiguration2.MacrosToRun.Add(MacroRecorderWindow.GetDependentRecordingName(baseChildRecordingName, text));
					}
					macroRecording.MergedMacroConfigurations.Add(mergedMacroConfiguration2);
				}
				record = macroRecording;
				record.SourceRecordings = null;
			}
			catch (Exception ex)
			{
				Logger.Error("Some error occured while fixing dependent source multi macro: Ex: {0}", new object[] { ex });
			}
			return record;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0003BA5C File Offset: 0x00039C5C
		internal void ImportMultiMacro(MacroRecording record, bool flatten, List<MacroRecording> newlyAddedMacro, Dictionary<string, string> dependentMacroNewNamesDict = null)
		{
			if (flatten)
			{
				this.FlattenRecording(record, true);
				if (dependentMacroNewNamesDict != null && dependentMacroNewNamesDict.ContainsKey(record.Name))
				{
					record.Name = dependentMacroNewNamesDict[record.Name];
				}
			}
			else
			{
				try
				{
					MacroRecording macroRecording = record.DeepCopy<MacroRecording>();
					string text = record.Name;
					if (dependentMacroNewNamesDict != null && dependentMacroNewNamesDict.ContainsKey(record.Name))
					{
						text = dependentMacroNewNamesDict[record.Name];
						macroRecording.Name = text;
					}
					foreach (string text2 in record.SourceRecordings)
					{
						MacroRecording macroRecording2 = JsonConvert.DeserializeObject<MacroRecording>(text2, Utils.GetSerializerSettings());
						if (macroRecording2.RecordingType == RecordingTypes.MultiRecording)
						{
							macroRecording2 = MacroRecorderWindow.GetFixedMultiMacroSourceRecording(macroRecording2, text);
						}
						else
						{
							string name = macroRecording2.Name;
							string text3 = MacroRecorderWindow.GetDependentRecordingName(text, name);
							if (dependentMacroNewNamesDict != null && dependentMacroNewNamesDict.ContainsKey(name))
							{
								text3 = dependentMacroNewNamesDict[name];
							}
							macroRecording2.Name = text3;
						}
						MacroGraph.Instance.AddVertex(macroRecording2);
						newlyAddedMacro.Add(macroRecording2);
						CommonHandlers.SaveMacroJson(macroRecording2, macroRecording2.Name + ".json");
					}
					macroRecording.MergedMacroConfigurations.Clear();
					foreach (MergedMacroConfiguration mergedMacroConfiguration in record.MergedMacroConfigurations)
					{
						MergedMacroConfiguration mergedMacroConfiguration2 = mergedMacroConfiguration.DeepCopy<MergedMacroConfiguration>();
						mergedMacroConfiguration2.MacrosToRun.Clear();
						new ObservableCollection<string>();
						foreach (string text4 in mergedMacroConfiguration.MacrosToRun)
						{
							string text5 = MacroRecorderWindow.GetDependentRecordingName(text, text4);
							if (dependentMacroNewNamesDict != null && dependentMacroNewNamesDict.ContainsKey(text4))
							{
								text5 = dependentMacroNewNamesDict[text4];
							}
							mergedMacroConfiguration2.MacrosToRun.Add(text5);
						}
						macroRecording.MergedMacroConfigurations.Add(mergedMacroConfiguration2);
					}
					record = macroRecording;
				}
				catch (Exception ex)
				{
					Logger.Error("Some error occured: Ex: {0}", new object[] { ex });
				}
				record.SourceRecordings = null;
			}
			MacroGraph.Instance.AddVertex(record);
			newlyAddedMacro.Add(record);
			CommonHandlers.SaveMacroJson(record, record.Name + ".json");
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0003BD00 File Offset: 0x00039F00
		private static List<MacroEvents> GetRecordingEventsFromSourceRecording(MacroRecording srcRecording, double acceleration, long initialTime, ref long elapsedTime)
		{
			if (srcRecording == null)
			{
				throw new Exception("Source recording now found in multiMacro");
			}
			List<MacroEvents> list = new List<MacroEvents>();
			foreach (MacroEvents macroEvents in srcRecording.Events)
			{
				MacroEvents macroEvents2 = macroEvents.DeepCopy<MacroEvents>();
				macroEvents2.Timestamp = (long)Math.Floor((double)macroEvents.Timestamp / acceleration);
				macroEvents2.Timestamp += initialTime;
				elapsedTime = macroEvents2.Timestamp;
				list.Add(macroEvents2);
			}
			return list;
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x0003BD9C File Offset: 0x00039F9C
		private static bool CheckIfDuplicateMacroInImport(string origMacroName, IEnumerable<string> lsMacros)
		{
			foreach (string text in lsMacros)
			{
				string dependentRecordingName = MacroRecorderWindow.GetDependentRecordingName(text, origMacroName);
				if ((from MacroRecording macro in MacroGraph.Instance.Vertices
					select macro.Name.ToLower(CultureInfo.InvariantCulture)).Contains(dependentRecordingName.ToLower(CultureInfo.InvariantCulture)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00008BA2 File Offset: 0x00006DA2
		internal static string GetDependentRecordingName(string originalMacroName, string dependentMacroName)
		{
			return originalMacroName + "-" + dependentMacroName;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0003BE30 File Offset: 0x0003A030
		private static bool CheckIfDuplicateMacroInImport(string macroName)
		{
			return (from MacroRecording macro in MacroGraph.Instance.Vertices
				select macro.Name.ToLower(CultureInfo.InvariantCulture)).Contains(macroName.ToLower(CultureInfo.InvariantCulture));
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00008BB0 File Offset: 0x00006DB0
		private void ShowMacroImportWizard()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mOverlayGrid.Visibility = Visibility.Visible;
				if (this.mImportMacroWindow == null)
				{
					this.mImportMacroWindow = new ImportMacroWindow(this, this.ParentWindow)
					{
						Owner = this
					};
					this.mImportMacroWindow.Init();
					this.mImportMacroWindow.ShowDialog();
				}
			}), new object[0]);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00008BD0 File Offset: 0x00006DD0
		private void MImportBtn_Click(object sender, RoutedEventArgs e)
		{
			CommonHandlers.RefreshAllMacroWindowWithScroll();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0003BE88 File Offset: 0x0003A088
		private void mBGMacroPlaybackWorker_DoWork(BackgroundWorker bg, MacroRecording record)
		{
			if (File.Exists(CommonHandlers.GetCompleteMacroRecordingPath(record.Name)) && !this.ParentWindow.mIsMacroPlaying)
			{
				Logger.Debug("Macro Playback started");
				this.ParentWindow.mIsMacroPlaying = true;
				this.ParentWindow.mFrontendHandler.SendFrontendRequest("initMacroPlayback", new Dictionary<string, string> { 
				{
					"scriptFilePath",
					CommonHandlers.GetCompleteMacroRecordingPath(record.Name)
				} });
				switch (record.LoopType)
				{
				case OperationsLoopType.TillLoopNumber:
					this.HandleMacroPlaybackTillLoopNumber(bg, record);
					return;
				case OperationsLoopType.TillTime:
					this.HandleMacroPlaybackTillTime(bg, record);
					return;
				case OperationsLoopType.UntilStopped:
					this.HandleMacroPlaybackUntillStopped(bg, record);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0003BF34 File Offset: 0x0003A134
		internal void RunMacroOperation(MacroRecording record)
		{
			BackgroundWorker bg = new BackgroundWorker
			{
				WorkerSupportsCancellation = true
			};
			bg.DoWork += delegate(object obj, DoWorkEventArgs e)
			{
				this.mBGMacroPlaybackWorker_DoWork(bg, record);
			};
			this.mBGMacroPlaybackWorker = bg;
			bg.RunWorkerAsync();
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0003BF98 File Offset: 0x0003A198
		private void HandleMacroPlaybackUntillStopped(BackgroundWorker bg, MacroRecording record)
		{
			try
			{
				EventWaitHandle eventWaitHandle = null;
				string macroPlaybackEventName = BlueStacksUIUtils.GetMacroPlaybackEventName(this.ParentWindow.mVmName);
				this.ParentWindow.mCommonHandler.InitUiOnMacroPlayback(record);
				int num = 1;
				this.UpdateMacroPlayBackUI(num, record);
				while (this.ParentWindow.mIsMacroPlaying && !bg.CancellationPending)
				{
					this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("runMacroUnit", null);
					if (eventWaitHandle == null)
					{
						eventWaitHandle = new EventWaitHandle(false, EventResetMode.AutoReset, macroPlaybackEventName);
					}
					this.UpdateMacroPlayBackUI(num, record);
					num++;
					eventWaitHandle.WaitOne();
					Thread.Sleep(record.LoopInterval * 1000);
				}
				eventWaitHandle.Close();
			}
			catch (Exception ex)
			{
				Logger.Error("Error in macroplaybackuntil stopped. err:" + ex.ToString());
			}
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0003C060 File Offset: 0x0003A260
		private void HandleMacroPlaybackTillTime(BackgroundWorker bg, MacroRecording record)
		{
			try
			{
				if (record.LoopTime > 0)
				{
					EventWaitHandle eventWaitHandle = null;
					string macroPlaybackEventName = BlueStacksUIUtils.GetMacroPlaybackEventName(this.ParentWindow.mVmName);
					this.mMacroLoopTimer = new global::System.Timers.Timer((double)record.LoopTime)
					{
						Interval = (double)(record.LoopTime * 1000)
					};
					this.mMacroLoopTimer.Elapsed += delegate(object sender, ElapsedEventArgs e)
					{
						this.MacroLoopTimer_Elapsed(record.Name);
					};
					DateTime now = DateTime.Now;
					TimeSpan timeSpan = DateTime.Now - now;
					this.ParentWindow.mCommonHandler.InitUiOnMacroPlayback(record);
					this.mMacroLoopTimer.Enabled = true;
					int num = 1;
					this.UpdateMacroPlayBackUI(num, record);
					while (timeSpan.TotalSeconds < (double)record.LoopTime && this.ParentWindow.mIsMacroPlaying && !bg.CancellationPending)
					{
						this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("runMacroUnit", null);
						if (eventWaitHandle == null)
						{
							eventWaitHandle = new EventWaitHandle(false, EventResetMode.AutoReset, macroPlaybackEventName);
						}
						eventWaitHandle.WaitOne();
						Thread.Sleep(record.LoopInterval * 1000);
						timeSpan = DateTime.Now - now;
					}
					eventWaitHandle.Close();
				}
				else
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_TIMER_SET", ""), 4.0, true);
					Logger.Debug("Macro timer set to ZERO");
					this.SendStopMacroEventsAndUpdateUi(record.Name);
				}
				if (this.mMacroLoopTimer != null)
				{
					this.mMacroLoopTimer.Enabled = false;
					this.mMacroLoopTimer = null;
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in MacroPlaybacktillTime. err:" + ex.ToString());
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00008BD7 File Offset: 0x00006DD7
		private void MacroLoopTimer_Elapsed(string fileName)
		{
			Logger.Debug("Macro timer finished");
			this.SendStopMacroEventsAndUpdateUi(fileName);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0003C24C File Offset: 0x0003A44C
		private void SendStopMacroEventsAndUpdateUi(string fileName)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				this.ParentWindow.mCommonHandler.StopMacroScriptHandling();
				if (FeatureManager.Instance.IsCustomUIForNCSoft)
				{
					this.ParentWindow.mNCTopBar.mMacroPlayControl.OnScriptStopEvent(fileName);
					return;
				}
				this.ParentWindow.mTopBar.mMacroPlayControl.OnScriptStopEvent(fileName);
			}), new object[0]);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0003C290 File Offset: 0x0003A490
		private void HandleMacroPlaybackTillLoopNumber(BackgroundWorker bg, MacroRecording record)
		{
			try
			{
				string macroPlaybackEventName = BlueStacksUIUtils.GetMacroPlaybackEventName(this.ParentWindow.mVmName);
				if (record.LoopNumber >= 1)
				{
					this.ParentWindow.mCommonHandler.InitUiOnMacroPlayback(record);
				}
				else
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_LOOP_ITERATION_SET", ""), 4.0, true);
					Logger.Debug("Macro loop iterations set to ZERO");
				}
				EventWaitHandle eventWaitHandle = new EventWaitHandle(false, EventResetMode.AutoReset, macroPlaybackEventName);
				int num = 1;
				while (num <= record.LoopNumber && this.ParentWindow.mIsMacroPlaying && !bg.CancellationPending)
				{
					this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("runMacroUnit", null);
					this.UpdateMacroPlayBackUI(num, record);
					eventWaitHandle.WaitOne();
					if (num != record.LoopNumber)
					{
						Thread.Sleep(record.LoopInterval * 1000);
					}
					num++;
				}
				eventWaitHandle.Close();
				if (!bg.CancellationPending && this.ParentWindow.mIsMacroPlaying)
				{
					this.ParentWindow.Dispatcher.Invoke(new Action(delegate
					{
						this.ParentWindow.mCommonHandler.StopMacroPlaybackOperation();
						if (FeatureManager.Instance.IsCustomUIForNCSoft)
						{
							this.ParentWindow.mNCTopBar.mMacroPlayControl.OnScriptStopEvent(record.Name);
							return;
						}
						this.ParentWindow.mTopBar.mMacroPlayControl.OnScriptStopEvent(record.Name);
					}), new object[0]);
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception err: " + ex.ToString());
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0003C414 File Offset: 0x0003A614
		private void UpdateMacroPlayBackUI(int i, MacroRecording record)
		{
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (record.LoopType == OperationsLoopType.TillLoopNumber)
				{
					if (FeatureManager.Instance.IsCustomUIForNCSoft)
					{
						this.ParentWindow.mNCTopBar.mMacroPlayControl.mTimerDisplay.Visibility = Visibility.Collapsed;
						this.ParentWindow.mNCTopBar.mMacroPlayControl.mRunningIterations.Visibility = Visibility.Visible;
						this.ParentWindow.mNCTopBar.mMacroPlayControl.IncreaseIteration(i);
						return;
					}
					this.ParentWindow.mTopBar.mMacroPlayControl.mTimerDisplay.Visibility = Visibility.Collapsed;
					this.ParentWindow.mTopBar.mMacroPlayControl.mRunningIterations.Visibility = Visibility.Visible;
					this.ParentWindow.mTopBar.mMacroPlayControl.IncreaseIteration(i);
					return;
				}
				else if (record.LoopType == OperationsLoopType.TillTime)
				{
					if (FeatureManager.Instance.IsCustomUIForNCSoft)
					{
						this.ParentWindow.mNCTopBar.mMacroPlayControl.UpdateUiForIterationTillTime();
						return;
					}
					this.ParentWindow.mTopBar.mMacroPlayControl.UpdateUiForIterationTillTime();
					return;
				}
				else
				{
					if (FeatureManager.Instance.IsCustomUIForNCSoft)
					{
						this.ParentWindow.mNCTopBar.mMacroPlayControl.UpdateUiMacroPlaybackForInfiniteTime(i);
						return;
					}
					this.ParentWindow.mTopBar.mMacroPlayControl.UpdateUiMacroPlaybackForInfiniteTime(i);
					return;
				}
			}), new object[0]);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0003C460 File Offset: 0x0003A660
		private void OpenFolder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			try
			{
				if (!Directory.Exists(RegistryStrings.MacroRecordingsFolderPath))
				{
					Directory.CreateDirectory(RegistryStrings.MacroRecordingsFolderPath);
				}
				using (Process process = new Process())
				{
					process.StartInfo.UseShellExecute = true;
					process.StartInfo.FileName = RegistryStrings.MacroRecordingsFolderPath;
					process.Start();
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Some error in Open folder err: " + ex.ToString());
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00008BEA File Offset: 0x00006DEA
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				BackgroundWorker backgroundWorker = this.mBGMacroPlaybackWorker;
				if (backgroundWorker != null)
				{
					backgroundWorker.Dispose();
				}
				global::System.Timers.Timer timer = this.mMacroLoopTimer;
				if (timer != null)
				{
					timer.Dispose();
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0003C4F0 File Offset: 0x0003A6F0
		~MacroRecorderWindow()
		{
			this.Dispose(false);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00008C1F File Offset: 0x00006E1F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0003C520 File Offset: 0x0003A720
		private void OpenCommunityBtn_Click(object sender, RoutedEventArgs e)
		{
			if (string.Equals((sender as CustomButton).Name, "mOpenCommunityBtn", StringComparison.InvariantCultureIgnoreCase))
			{
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_community_opened", "Open_Community_Button", null, null, null, null);
			}
			else
			{
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_community_opened", "Get_Macro_Button", null, null, null, null);
			}
			AppTabButton selectedTab = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab;
			this.OpenCommunityAndCloseMacroWindow(BlueStacksUIUtils.GetMacroCommunityUrl((selectedTab != null) ? selectedTab.PackageName : null));
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0003C5CC File Offset: 0x0003A7CC
		internal void OpenCommunityAndCloseMacroWindow(string url)
		{
			AppTabButtons mAppTabButtons = this.ParentWindow.mTopBar.mAppTabButtons;
			string text = url;
			if (url == null)
			{
				AppTabButton selectedTab = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab;
				text = BlueStacksUIUtils.GetMacroCommunityUrl((selectedTab != null) ? selectedTab.PackageName : null);
			}
			mAppTabButtons.AddWebTab(text, "STRING_MACRO_COMMUNITY", "community_big", true, "STRING_MACRO_COMMUNITY", false);
			this.ParentWindow.mCommonHandler.HideMacroRecorderWindow();
			this.ParentWindow.Focus();
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00008C2E File Offset: 0x00006E2E
		internal void ShowMacroImportSuccessPopup()
		{
			this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_MACRO_IMPORT_SUCCESS", ""), 2.0, true);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00008C5A File Offset: 0x00006E5A
		private void CustomWindow_Closing(object sender, CancelEventArgs e)
		{
			base.Visibility = Visibility.Hidden;
			e.Cancel = true;
		}

		// Token: 0x04000637 RID: 1591
		private MainWindow ParentWindow;

		// Token: 0x04000638 RID: 1592
		internal string mMacroOnRestart;

		// Token: 0x04000639 RID: 1593
		internal StackPanel mScriptsStackPanel;

		// Token: 0x0400063A RID: 1594
		private global::System.Timers.Timer mMacroLoopTimer;

		// Token: 0x0400063B RID: 1595
		internal ExportMacroWindow mExportMacroWindow;

		// Token: 0x0400063C RID: 1596
		internal MergeMacroWindow mMergeMacroWindow;

		// Token: 0x0400063D RID: 1597
		internal ImportMacroWindow mImportMacroWindow;

		// Token: 0x0400063E RID: 1598
		internal List<MacroRecording> mRenamingMacrosList = new List<MacroRecording>();

		// Token: 0x0400063F RID: 1599
		internal List<MacroRecording> mNewlyAddedMacrosList = new List<MacroRecording>();

		// Token: 0x04000640 RID: 1600
		internal bool? mImportMultiMacroAsUnified;

		// Token: 0x04000641 RID: 1601
		private bool mAlternateBackgroundColor;

		// Token: 0x04000642 RID: 1602
		internal BackgroundWorker mBGMacroPlaybackWorker;

		// Token: 0x04000643 RID: 1603
		private bool disposedValue;
	}
}


