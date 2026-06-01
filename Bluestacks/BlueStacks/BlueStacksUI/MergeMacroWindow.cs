using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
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
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000CC RID: 204
	public partial class MergeMacroWindow : CustomWindow
	{
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00007651 File Offset: 0x00005851
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x00007659 File Offset: 0x00005859
		internal MacroRecording MergedMacroRecording { get; set; }

		// Token: 0x06000852 RID: 2130 RVA: 0x00007662 File Offset: 0x00005862
		public MergeMacroWindow(MacroRecorderWindow window, MainWindow mainWindow)
		{
			this.InitializeComponent();
			this.mMacroRecorderWindow = window;
			this.ParentWindow = mainWindow;
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0002E628 File Offset: 0x0002C828
		internal void Init(MacroRecording mergedMacro = null, SingleMacroControl singleMacroControl = null)
		{
			try
			{
				this.mMacroNameStackPanel.Visibility = ((mergedMacro == null) ? Visibility.Visible : Visibility.Collapsed);
				this.mOriginalMacroRecording = mergedMacro;
				int num = 0;
				var listMacro = (from MacroRecording o in MacroGraph.Instance.Vertices
					orderby DateTime.ParseExact(o.TimeCreated, "yyyyMMddTHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal)
					select o).ToList<MacroRecording>();

				foreach (MacroRecording record in listMacro)
				{
					this.ParentWindow.mIsScriptsPresent = true;
					if (!record.Equals(mergedMacro))
					{
						if (mergedMacro != null)
						{
							if (MacroGraph.Instance.DoesParentExist(
								MacroGraph.Instance.Vertices.FirstOrDefault(macro => macro.Equals(mergedMacro)),
								MacroGraph.Instance.Vertices.FirstOrDefault(macro => macro.Equals(record))))
							{
								continue;
							}
						}
						MacroToAdd macroToAdd = new MacroToAdd(this, record.Name);
						if (num % 2 == 0)
						{
							BlueStacksUIBinding.BindColor(macroToAdd, Control.BackgroundProperty, "DarkBandingColor");
						}
						else
						{
							BlueStacksUIBinding.BindColor(macroToAdd, Control.BackgroundProperty, "LightBandingColor");
						}
						this.mCurrentMacroScripts.Children.Add(macroToAdd);
						num++;
					}
				}
				if (singleMacroControl != null)
				{
					this.mSingleMacroControl = singleMacroControl;
				}
				if (mergedMacro == null)
				{
					string text = DateTime.Now.ToString("yyyyMMddTHHmmss", CultureInfo.InvariantCulture);
					this.MergedMacroRecording = new MacroRecording
					{
						Name = CommonHandlers.GetMacroName("Macro"),
						TimeCreated = text,
						MergedMacroConfigurations = new ObservableCollection<MergedMacroConfiguration>()
					};
					this.mUnifyButton.Visibility = Visibility.Collapsed;
					BlueStacksUIBinding.Bind(this.mMergeButton, "STRING_MERGE");
					BlueStacksUIBinding.Bind(this.mMergeMacroWindowHeading, "STRING_MERGE_MACROS", "");
				}
				else
				{
					this.MergedMacroRecording = mergedMacro.DeepCopy<MacroRecording>();
					BlueStacksUIBinding.Bind(this.mMergeButton, "STRING_UPDATE_SETTING");
					BlueStacksUIBinding.Bind(this.mMergeMacroWindowHeading, "STRING_EDIT_MERGED_MACRO", "");
					this.mUnifyButton.Visibility = Visibility.Visible;
				}
				this.MacroName.Text = this.MergedMacroRecording.Name;
				this.mMacroDragControl.Init();
				this.MergedMacroRecording.MergedMacroConfigurations.CollectionChanged -= this.Items_CollectionChanged;
				this.MergedMacroRecording.MergedMacroConfigurations.CollectionChanged += this.Items_CollectionChanged;
				this.Items_CollectionChanged(null, null);
				this.DataModificationTracker.Lock(this.mOriginalMacroRecording, new List<string> { "IsGroupButtonVisible", "IsUnGroupButtonVisible", "IsSettingsVisible", "IsFirstListBoxItem", "IsLastListBoxItem", "Parents", "Childs", "IsVisited" }, true);
				this.CheckIfCanSave();
			}
			catch (Exception ex)
			{
				Logger.Error("Error in export window init err: " + ex.ToString());
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0002E9AC File Offset: 0x0002CBAC
		private void Items_CollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
		{
			if (args != null)
			{
				if (args.OldItems != null)
				{
					foreach (object obj in args.OldItems)
					{
						((INotifyPropertyChanged)obj).PropertyChanged -= this.Item_PropertyChanged;
					}
				}
				if (args.NewItems != null)
				{
					foreach (object obj2 in args.NewItems)
					{
						((INotifyPropertyChanged)obj2).PropertyChanged += this.Item_PropertyChanged;
					}
				}
			}
			else
			{
				foreach (MergedMacroConfiguration mergedMacroConfiguration in this.MergedMacroRecording.MergedMacroConfigurations)
				{
					mergedMacroConfiguration.PropertyChanged += this.Item_PropertyChanged;
				}
			}

			foreach (MergedMacroConfiguration mergedMacroConfiguration2 in this.MergedMacroRecording.MergedMacroConfigurations)
			{
				mergedMacroConfiguration2.IsGroupButtonVisible = true;
				mergedMacroConfiguration2.IsFirstListBoxItem = false;
				mergedMacroConfiguration2.IsLastListBoxItem = false;
				mergedMacroConfiguration2.IsUnGroupButtonVisible = mergedMacroConfiguration2.MacrosToRun.Count > 1;
			}
			if (this.MergedMacroRecording.MergedMacroConfigurations.Count > 0)
			{
				this.MergedMacroRecording.MergedMacroConfigurations[0].IsGroupButtonVisible = false;
				this.MergedMacroRecording.MergedMacroConfigurations[0].IsFirstListBoxItem = true;
				this.MergedMacroRecording.MergedMacroConfigurations[this.MergedMacroRecording.MergedMacroConfigurations.Count - 1].IsLastListBoxItem = true;
				this.MergedMacroRecording.MergedMacroConfigurations[this.MergedMacroRecording.MergedMacroConfigurations.Count - 1].DelayNextScript = 0;
				this.mMergedMacrosHeader.Visibility = Visibility.Visible;
				this.mHelpCenterImage.Visibility = Visibility.Visible;
				this.mMergedMacrosFooter.IsEnabled = true;
			}
			else
			{
				this.mMergedMacrosHeader.Visibility = Visibility.Collapsed;
				this.mHelpCenterImage.Visibility = Visibility.Collapsed;
				this.mMergedMacrosFooter.IsEnabled = false;
			}
			this.CheckIfCanSave();
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00007689 File Offset: 0x00005889
		private void Item_PropertyChanged(object sender, PropertyChangedEventArgs args)
		{
			this.CheckIfCanSave();
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0002EC08 File Offset: 0x0002CE08
		private void CheckIfCanSave()
		{
			bool flag = this.MergedMacroRecording.MergedMacroConfigurations.Count > 0 && (this.MergedMacroRecording.MergedMacroConfigurations.Count > 1 || this.MergedMacroRecording.MergedMacroConfigurations[0].MacrosToRun.Count > 1);
			UIElement uielement = this.mMergeButton;
			bool flag2;
			if ((this.mMacroNameStackPanel.Visibility == Visibility.Collapsed || this.MacroName.InputTextValidity == TextValidityOptions.Success) && flag)
			{
				if (this.MergedMacroRecording.MergedMacroConfigurations.All((MergedMacroConfiguration macro) => macro.LoopCount > 0))
				{
					flag2 = this.DataModificationTracker.HasChanged(this.MergedMacroRecording);
				}
				else
				{
					flag2 = false;
				}
			}
			else
			{
				flag2 = false;
			}
			uielement.IsEnabled = flag2;
			this.mUnifyButton.IsEnabled = flag;
			this.mMacroSettings.IsEnabled = flag;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0002ECEC File Offset: 0x0002CEEC
		private void Close_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_macro_close", null, null, null, null, null);
			this.CloseWindow();
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00007691 File Offset: 0x00005891
		private void CloseWindow()
		{
			base.Close();
			this.mMacroRecorderWindow.mMergeMacroWindow = null;
			this.mMacroRecorderWindow.mOverlayGrid.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0002ED28 File Offset: 0x0002CF28
		private void MergeButton_Click(object sender, RoutedEventArgs e)
		{
			if (this.mOriginalMacroRecording == null)
			{
				this.mOriginalMacroRecording = new MacroRecording();
			}
			this.mOriginalMacroRecording.CopyFrom(this.MergedMacroRecording);
			this.mMacroRecorderWindow.SaveMacroRecord(this.mOriginalMacroRecording);
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_macro_success", null, null, null, null, null);
			this.CloseWindow();
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0002ED98 File Offset: 0x0002CF98
		private void MacroName_TextChanged(object sender, TextChangedEventArgs e)
		{
			if (this.mMacroNameStackPanel.Visibility == Visibility.Visible)
			{
				if (string.IsNullOrEmpty(this.MacroName.Text.Trim()))
				{
					this.mErrorText.Text = LocaleStrings.GetLocalizedString("STRING_MACRO_NAME_NULL_MESSAGE", "");
					this.MacroName.InputTextValidity = TextValidityOptions.Error;
				}
				else if (this.MacroName.Text.Trim().IndexOfAny(global::System.IO.Path.GetInvalidFileNameChars()) >= 0)
				{
					this.mErrorText.Text = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", new object[]
					{
						LocaleStrings.GetLocalizedString("STRING_MACRO_NAME_ERROR", ""),
						Environment.NewLine,
						"\\ / : * ? \" < > |"
					});
					this.MacroName.InputTextValidity = TextValidityOptions.Error;
				}
				else if (Constants.ReservedFileNamesList.Contains(this.MacroName.Text.Trim().ToLower(CultureInfo.InvariantCulture)))
				{
					this.mErrorText.Text = LocaleStrings.GetLocalizedString("STRING_MACRO_FILE_NAME_ERROR", "");
					this.MacroName.InputTextValidity = TextValidityOptions.Error;
				}
				else if (MacroGraph.Instance.Vertices.Cast<MacroRecording>().Any((MacroRecording macro) => string.Equals(macro.Name, this.MacroName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)))
				{
					this.mErrorText.Text = LocaleStrings.GetLocalizedString("STRING_MACRO_NOT_SAVED_MESSAGE", "");
					this.MacroName.InputTextValidity = TextValidityOptions.Error;
				}
				else
				{
					this.MacroName.InputTextValidity = TextValidityOptions.Success;
				}
				this.mErrorNamePopup.IsOpen = this.MacroName.InputTextValidity == TextValidityOptions.Error;
				this.MergedMacroRecording.Name = this.MacroName.Text;
				this.CheckIfCanSave();
			}
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0002EF40 File Offset: 0x0002D140
		private void MacroSettings_Click(object sender, RoutedEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_macro_settings", null, null, null, null, null);
			if (this.mMacroSettingsWindow == null || this.mMacroSettingsWindow.IsClosed)
			{
				this.mMacroSettingsWindow = new MacroSettingsWindow(this.ParentWindow, this.MergedMacroRecording, this.mMacroRecorderWindow);
				this.mMacroSettingsWindow.Closed += delegate(object o, EventArgs e)
				{
					this.CheckIfCanSave();
				};
			}
			this.mMacroSettingsWindow.ShowDialog();
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0002EFCC File Offset: 0x0002D1CC
		private void UnifyButton_Click(object sender, RoutedEventArgs e)
		{
			if (this.mOriginalMacroRecording == null)
			{
				this.mOriginalMacroRecording = new MacroRecording();
			}
			this.mOriginalMacroRecording.CopyFrom(this.MergedMacroRecording);
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			customMessageWindow.TitleTextBlock.Text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_UNIFY_0", ""), new object[] { this.mOriginalMacroRecording.Name });
			BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_UNIFIYING_LOSE_CONFIGURE", "");
			bool closeWindow = false;
			customMessageWindow.AddButton(ButtonColors.Blue, string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_CONTINUE", ""), new object[] { "" }).Trim(), delegate(object o, EventArgs evt)
			{
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_unify", null, null, null, null, null);
				this.mMacroRecorderWindow.FlattenRecording(this.mOriginalMacroRecording, false);
				CommonHandlers.SaveMacroJson(this.mOriginalMacroRecording, this.mOriginalMacroRecording.Name + ".json");
				CommonHandlers.RefreshAllMacroRecorderWindow();
				closeWindow = true;
			}, null, false, null);
			customMessageWindow.AddButton(ButtonColors.White, "STRING_CANCEL", delegate(object o, EventArgs evt)
			{
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_unify_cancel", null, null, null, null, null);
			}, null, false, null);
			customMessageWindow.CloseButtonHandle(delegate(object o, EventArgs e)
			{
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_unify_cancel", null, null, null, null, null);
			}, null);
			customMessageWindow.Owner = this;
			customMessageWindow.ShowDialog();
			if (closeWindow)
			{
				this.CloseWindow();
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x000076B6 File Offset: 0x000058B6
		private void MacroName_MouseEnter(object sender, MouseEventArgs e)
		{
			if (this.MacroName.InputTextValidity == TextValidityOptions.Error)
			{
				this.mErrorNamePopup.IsOpen = true;
				this.mErrorNamePopup.StaysOpen = true;
				return;
			}
			this.mErrorNamePopup.IsOpen = false;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x000076EB File Offset: 0x000058EB
		private void MacroName_MouseLeave(object sender, MouseEventArgs e)
		{
			this.mErrorNamePopup.IsOpen = false;
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x000076F9 File Offset: 0x000058F9
		private void mHelpCenterImage_MouseDown(object sender, MouseButtonEventArgs e)
		{
			Utils.OpenUrl(WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				WebHelper.GetServerHost(),
				"help_articles"
			})) + "&article=MergeMacro_Help");
		}

		private readonly DataModificationTracker DataModificationTracker = new DataModificationTracker();
		private MacroRecorderWindow mMacroRecorderWindow;
		private MainWindow ParentWindow;
		private MacroRecording mOriginalMacroRecording;
		internal int mAddedMacroTag;
		private MacroSettingsWindow mMacroSettingsWindow;
		private SingleMacroControl mSingleMacroControl;
	}
}


