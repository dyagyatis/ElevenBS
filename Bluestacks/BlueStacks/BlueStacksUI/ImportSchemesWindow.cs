using System;
using System.CodeDom.Compiler;
using System.Collections;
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
	// Token: 0x0200015E RID: 350
	public partial class ImportSchemesWindow : CustomWindow
	{
		// Token: 0x06000E85 RID: 3717 RVA: 0x0000AE28 File Offset: 0x00009028
		public ImportSchemesWindow(KeymapCanvasWindow window, MainWindow mainWindow)
		{
			this.InitializeComponent();
			this.CanvasWindow = window;
			this.ParentWindow = mainWindow;
			this.mSchemesStackPanel = this.mSchemesListScrollbar.Content as StackPanel;
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0000AE65 File Offset: 0x00009065
		private void Close_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.CloseWindow();
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0000AE6D File Offset: 0x0000906D
		private void CloseWindow()
		{
			base.Close();
			this.CanvasWindow.SidebarWindow.mImportSchemesWindow = null;
			this.CanvasWindow.SidebarWindow.mOverlayGrid.Visibility = Visibility.Hidden;
			this.CanvasWindow.SidebarWindow.Focus();
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0005C1DC File Offset: 0x0005A3DC
		internal void Init(string fileName)
		{
			try
			{
				List<string> schemeNames = new List<string>();
				foreach (IMControlScheme imcontrolScheme in this.ParentWindow.SelectedConfig.ControlSchemes)
				{
					schemeNames.Add(imcontrolScheme.Name);
				}
				this.mSchemesStackPanel.Children.Clear();
				JObject jobject = JObject.Parse(File.ReadAllText(fileName));
				int? num = ConfigConverter.GetConfigVersion(jobject);
				int num2 = 14;
				IMConfig imconfig;
				if ((num.GetValueOrDefault() < num2) & (num != null))
				{
					object obj = ConfigConverter.Convert(jobject, "14", false, true);
					JsonSerializerSettings serializerSettings = Utils.GetSerializerSettings();
					serializerSettings.Formatting = Formatting.Indented;
					imconfig = KMManager.GetDeserializedIMConfigObject(JsonConvert.SerializeObject(obj, serializerSettings), false);
				}
				else
				{
					num = ConfigConverter.GetConfigVersion(jobject);
					num2 = 16;
					if (((num.GetValueOrDefault() < num2) & (num != null)) && (string.Equals(this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName, "com.dts.freefireth", StringComparison.InvariantCultureIgnoreCase) || PackageActivityNames.ThirdParty.AllCallOfDutyPackageNames.Contains(this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName)))
					{
						JObject jobject2 = jobject;
						foreach (JToken jtoken in ((IEnumerable<JToken>)jobject["ControlSchemes"]))
						{
							JObject jobject3 = (JObject)jtoken;
							jobject3["Images"] = ConfigConverter.ConvertImagesArrayForPV16(jobject3);
						}
						jobject2["MetaData"]["Comment"] = string.Format(CultureInfo.InvariantCulture, "Generated automatically from ver {0}", new object[] { (int)jobject2["MetaData"]["ParserVersion"] });
						jobject2["MetaData"]["ParserVersion"] = 16;
						JsonSerializerSettings serializerSettings2 = Utils.GetSerializerSettings();
						serializerSettings2.Formatting = Formatting.Indented;
						imconfig = KMManager.GetDeserializedIMConfigObject(JsonConvert.SerializeObject(jobject2, serializerSettings2), false);
					}
					else
					{
						imconfig = KMManager.GetDeserializedIMConfigObject(fileName, true);
					}
				}
				this.mStringsToImport = imconfig.Strings;
				this.mNumberOfSchemesSelectedForImport = 0;
				imconfig.ControlSchemes.Where((IMControlScheme scheme) => scheme.BuiltIn).ToList<IMControlScheme>().ForEach(delegate(IMControlScheme scheme)
				{
					this.AddSchemeToImportCheckbox(scheme);
				});
				imconfig.ControlSchemes.Where((IMControlScheme scheme) => !scheme.BuiltIn).ToList<IMControlScheme>().ForEach(delegate(IMControlScheme scheme)
				{
					if (this.dict.Keys.Contains(scheme.Name.ToLower(CultureInfo.InvariantCulture).Trim()))
					{
						scheme.Name += " (Edited)";
						scheme.Name = KMManager.GetUniqueName(scheme.Name, schemeNames);
					}
					this.AddSchemeToImportCheckbox(scheme);
				});
			}
			catch (Exception ex)
			{
				Logger.Error("Error in import window init err: " + ex.ToString());
			}
		}

		private void AddSchemeToImportCheckbox(IMControlScheme scheme)
		{
			this.dict.Add(scheme.Name.ToLower(CultureInfo.InvariantCulture).Trim(), scheme);
			ImportSchemesWindowControl importSchemesWindowControl = new ImportSchemesWindowControl(this, this.ParentWindow)
			{
				Margin = new Thickness(0.0, 1.0, 0.0, 1.0)
			};
			importSchemesWindowControl.mContent.Content = scheme.Name;
			importSchemesWindowControl.mImportName.Text = scheme.Name;
			if (this.ParentWindow.SelectedConfig.ControlSchemesDict.Keys.Select((string key) => key.ToLower(CultureInfo.InvariantCulture).Trim()).Contains(scheme.Name.ToLower(CultureInfo.InvariantCulture).Trim()))
			{
				importSchemesWindowControl.mBlock.Visibility = Visibility.Visible;
			}
			this.mSchemesStackPanel.Children.Add(importSchemesWindowControl);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0005C508 File Offset: 0x0005A708
		internal void Box_Unchecked(object sender, RoutedEventArgs e)
		{
			this.mNumberOfSchemesSelectedForImport--;
			if (this.mNumberOfSchemesSelectedForImport == this.mSchemesStackPanel.Children.Count - 1)
			{
				this.mSelectAllBtn.IsChecked = new bool?(false);
			}
			if (this.mNumberOfSchemesSelectedForImport == 0)
			{
				this.mImportBtn.IsEnabled = false;
			}
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0005C564 File Offset: 0x0005A764
		internal void Box_Checked(object sender, RoutedEventArgs e)
		{
			this.mNumberOfSchemesSelectedForImport++;
			if (this.mNumberOfSchemesSelectedForImport == this.mSchemesStackPanel.Children.Count)
			{
				this.mSelectAllBtn.IsChecked = new bool?(true);
			}
			if (this.mNumberOfSchemesSelectedForImport == 1)
			{
				this.mImportBtn.IsEnabled = true;
			}
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0005C5C0 File Offset: 0x0005A7C0
		private bool EditedNameIsAllowed(string text, ImportSchemesWindowControl item)
		{
			if (string.IsNullOrEmpty(text.Trim()))
			{
				BlueStacksUIBinding.Bind(item.mWarningMsg, LocaleStrings.GetLocalizedString("STRING_INVALID_SCHEME_NAME", ""), "");
				return false;
			}
			if (text.Trim().IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
			{
				BlueStacksUIBinding.Bind(item.mWarningMsg, LocaleStrings.GetLocalizedString("STRING_INVALID_SCHEME_NAME", ""), "");
				return false;
			}
			using (List<IMControlScheme>.Enumerator enumerator = this.ParentWindow.SelectedConfig.ControlSchemes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Name.ToLower(CultureInfo.InvariantCulture).Trim() == text.ToLower(CultureInfo.InvariantCulture).Trim())
					{
						return false;
					}
				}
			}
			foreach (object obj in this.mSchemesStackPanel.Children)
			{
				ImportSchemesWindowControl importSchemesWindowControl = (ImportSchemesWindowControl)obj;
				bool? flag = importSchemesWindowControl.mContent.IsChecked;
				bool flag2 = true;
				if (((flag.GetValueOrDefault() == flag2) & (flag != null)) && importSchemesWindowControl.mBlock.Visibility == Visibility.Visible && importSchemesWindowControl.mImportName.Text.ToLower(CultureInfo.InvariantCulture).Trim() == text.ToLower(CultureInfo.InvariantCulture).Trim() && importSchemesWindowControl.mContent.Content.ToString().Trim().ToLower(CultureInfo.InvariantCulture) != item.mContent.Content.ToString().Trim().ToLower(CultureInfo.InvariantCulture))
				{
					return false;
				}
				flag = importSchemesWindowControl.mContent.IsChecked;
				flag2 = true;
				if (((flag.GetValueOrDefault() == flag2) & (flag != null)) && importSchemesWindowControl.mContent.Content.ToString().ToLower(CultureInfo.InvariantCulture).Trim() == text.ToLower(CultureInfo.InvariantCulture).Trim())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0005C824 File Offset: 0x0005AA24
		private void ImportBtn_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				int num = 0;
				bool flag = true;
				List<IMControlScheme> list = new List<IMControlScheme>();
				foreach (object obj in this.mSchemesStackPanel.Children)
				{
					ImportSchemesWindowControl importSchemesWindowControl = (ImportSchemesWindowControl)obj;
					bool? isChecked = importSchemesWindowControl.mContent.IsChecked;
					bool flag2 = true;
					if ((isChecked.GetValueOrDefault() == flag2) & (isChecked != null))
					{
						list.Add(this.dict.ElementAt(num).Value);
						if (this.ParentWindow.SelectedConfig.ControlSchemesDict.Keys.Select((string key) => key.ToLower(CultureInfo.InvariantCulture).Trim()).Contains(importSchemesWindowControl.mContent.Content.ToString().ToLower(CultureInfo.InvariantCulture).Trim()))
						{
							if (!this.EditedNameIsAllowed(importSchemesWindowControl.mImportName.Text, importSchemesWindowControl))
							{
								importSchemesWindowControl.mImportName.InputTextValidity = TextValidityOptions.Error;
								if (!string.IsNullOrEmpty(importSchemesWindowControl.mImportName.Text) && importSchemesWindowControl.mImportName.Text.Trim().IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
								{
									BlueStacksUIBinding.Bind(importSchemesWindowControl.mWarningMsg, LocaleStrings.GetLocalizedString("STRING_DUPLICATE_SCHEME_NAME_WARNING", ""), "");
								}
								importSchemesWindowControl.mWarningMsg.Visibility = Visibility.Visible;
								flag = false;
							}
							else
							{
								importSchemesWindowControl.mImportName.InputTextValidity = TextValidityOptions.Success;
								importSchemesWindowControl.mWarningMsg.Visibility = Visibility.Collapsed;
							}
						}
					}
					num++;
				}
				if (list.Count == 0)
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_SCHEME_SELECTED", ""), 1.3, false);
				}
				else if (flag)
				{
					foreach (IMControlScheme imcontrolScheme in list)
					{
						ImportSchemesWindowControl controlFromScheme = this.GetControlFromScheme(imcontrolScheme);
						if (this.ParentWindow.SelectedConfig.ControlSchemesDict.Keys.Select((string key) => key.ToLower(CultureInfo.InvariantCulture)).Contains(controlFromScheme.mContent.Content.ToString().ToLower(CultureInfo.InvariantCulture).Trim()))
						{
							imcontrolScheme.Name = controlFromScheme.mImportName.Text.Trim();
						}
					}
					this.mStringsToImport = KMManager.CleanupGuidanceAccordingToSchemes(list, this.mStringsToImport);
					this.ImportSchemes(list, this.mStringsToImport);
					KeymapCanvasWindow.sIsDirty = true;
					KMManager.SaveIMActions(this.ParentWindow, false, false);
					this.CanvasWindow.SidebarWindow.FillProfileCombo();
					this.CanvasWindow.SidebarWindow.ProfileChanged();
					KMManager.SendSchemeChangedStats(this.ParentWindow, "import_scheme");
					this.ParentWindow.mCommonHandler.AddToastPopup(this.CanvasWindow.SidebarWindow, LocaleStrings.GetLocalizedString("STRING_CONTROLS_IMPORTED", ""), 1.3, false);
					this.CloseWindow();
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error while importing script. err:" + ex.ToString());
			}
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x0005CBC0 File Offset: 0x0005ADC0
		private ImportSchemesWindowControl GetControlFromScheme(IMControlScheme scheme)
		{
			foreach (object obj in this.mSchemesStackPanel.Children)
			{
				ImportSchemesWindowControl importSchemesWindowControl = (ImportSchemesWindowControl)obj;
				if (importSchemesWindowControl.mContent.Content.ToString().Trim().ToLower(CultureInfo.InvariantCulture) == scheme.Name.ToLower(CultureInfo.InvariantCulture).Trim())
				{
					return importSchemesWindowControl;
				}
			}
			return null;
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0005CC5C File Offset: 0x0005AE5C
		private void SelectAllBtn_Click(object sender, RoutedEventArgs e)
		{
			if (this.mSelectAllBtn.IsChecked.Value)
			{
				foreach (object obj in this.mSchemesStackPanel.Children)
				{
					((ImportSchemesWindowControl)obj).mContent.IsChecked = new bool?(true);
				}
			}
			else
			{
				foreach (object obj in this.mSchemesStackPanel.Children)
				{
					((ImportSchemesWindowControl)obj).mContent.IsChecked = new bool?(false);
				}
			}
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0005CD2C File Offset: 0x0005AF2C
		internal void ImportSchemes(List<IMControlScheme> toCopyFromSchemes, Dictionary<string, Dictionary<string, string>> stringsToImport)
		{
			bool flag = false;
			bool flag2 = false;
			KMManager.MergeConflictingGuidanceStrings(this.ParentWindow.SelectedConfig, toCopyFromSchemes, stringsToImport);
			if (this.ParentWindow.SelectedConfig.ControlSchemes.Count > 0)
			{
				flag = true;
			}
			foreach (IMControlScheme imcontrolScheme in toCopyFromSchemes)
			{
				IMControlScheme imcontrolScheme2 = imcontrolScheme.DeepCopy();
				if (flag)
				{
					imcontrolScheme2.Selected = false;
				}
				imcontrolScheme2.BuiltIn = false;
				imcontrolScheme2.IsBookMarked = false;
				this.CanvasWindow.SidebarWindow.mSchemeComboBox.mName.Text = imcontrolScheme2.Name;
				this.ParentWindow.SelectedConfig.ControlSchemes.Add(imcontrolScheme2);
				this.ParentWindow.SelectedConfig.ControlSchemesDict.Add(imcontrolScheme2.Name, imcontrolScheme2);
				ComboBoxSchemeControl comboBoxSchemeControl = new ComboBoxSchemeControl(this.CanvasWindow, this.ParentWindow);
				comboBoxSchemeControl.mSchemeName.Text = LocaleStrings.GetLocalizedString(imcontrolScheme2.Name, "");
				comboBoxSchemeControl.IsEnabled = true;
				BlueStacksUIBinding.BindColor(comboBoxSchemeControl, Control.BackgroundProperty, "ComboBoxBackgroundColor");
				this.CanvasWindow.SidebarWindow.mSchemeComboBox.Items.Children.Add(comboBoxSchemeControl);
			}
			if (!flag)
			{
				using (List<IMControlScheme>.Enumerator enumerator = this.ParentWindow.SelectedConfig.ControlSchemes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Selected)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					this.ParentWindow.SelectedConfig.ControlSchemes[0].Selected = true;
				}
			}
		}

		// Token: 0x0400094C RID: 2380
		private KeymapCanvasWindow CanvasWindow;

		// Token: 0x0400094D RID: 2381
		private MainWindow ParentWindow;

		// Token: 0x0400094E RID: 2382
		internal StackPanel mSchemesStackPanel;

		// Token: 0x0400094F RID: 2383
		internal int mNumberOfSchemesSelectedForImport;

		// Token: 0x04000950 RID: 2384
		private Dictionary<string, IMControlScheme> dict = new Dictionary<string, IMControlScheme>();

		// Token: 0x04000951 RID: 2385
		private Dictionary<string, Dictionary<string, string>> mStringsToImport;
	}
}

