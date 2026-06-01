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
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200015A RID: 346
	public partial class ExportSchemesWindow : CustomWindow
	{
		// Token: 0x06000E63 RID: 3683 RVA: 0x0000ACCA File Offset: 0x00008ECA
		public ExportSchemesWindow(KeymapCanvasWindow window, MainWindow mainWindow)
		{
			this.InitializeComponent();
			this.CanvasWindow = window;
			this.ParentWindow = mainWindow;
			this.mSchemesStackPanel = this.mSchemesListScrollbar.Content as StackPanel;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0000AD07 File Offset: 0x00008F07
		private void Close_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.CloseWindow();
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0000AD0F File Offset: 0x00008F0F
		private void CloseWindow()
		{
			base.Close();
			this.CanvasWindow.SidebarWindow.mExportSchemesWindow = null;
			this.CanvasWindow.SidebarWindow.mOverlayGrid.Visibility = Visibility.Hidden;
			this.CanvasWindow.SidebarWindow.Focus();
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0005B700 File Offset: 0x00059900
		internal void Init()
		{
			try
			{
				this.mNumberOfSchemesSelectedForExport = 0;
				this.ParentWindow.OriginalLoadedConfig.ControlSchemes.Where((IMControlScheme scheme) => scheme.BuiltIn).ToList<IMControlScheme>().ForEach(delegate(IMControlScheme scheme)
				{
					this.AddSchemeToExportCheckbox(scheme);
				});
				this.ParentWindow.OriginalLoadedConfig.ControlSchemes.Where((IMControlScheme scheme) => !scheme.BuiltIn).ToList<IMControlScheme>().ForEach(delegate(IMControlScheme scheme)
				{
					if (this.dict.Keys.Contains(scheme.Name.ToLower(CultureInfo.InvariantCulture).Trim()))
					{
						scheme.Name += " (Edited)";
						scheme.Name = KMManager.GetUniqueName(scheme.Name, this.ParentWindow.OriginalLoadedConfig.ControlSchemesDict.Keys);
					}
					this.AddSchemeToExportCheckbox(scheme);
				});
			}
			catch (Exception ex)
			{
				Logger.Error("Error in export window init err: " + ex.ToString());
			}
		}

		private void AddSchemeToExportCheckbox(IMControlScheme scheme)
		{
			this.dict.Add(scheme.Name.ToLower(CultureInfo.InvariantCulture).Trim(), scheme);
			CustomCheckbox customCheckbox = new CustomCheckbox
			{
				Content = scheme.Name,
				TextFontSize = 14.0,
				ImageMargin = new Thickness(2.0),
				Margin = new Thickness(0.0, 1.0, 0.0, 1.0),
				MaxHeight = 20.0
			};
			customCheckbox.Checked += this.Box_Checked;
			customCheckbox.Unchecked += this.Box_Unchecked;
			this.mSchemesStackPanel.Children.Add(customCheckbox);
		}

		private void Box_Unchecked(object sender, RoutedEventArgs e)
		{
			this.mNumberOfSchemesSelectedForExport--;
			if (this.mNumberOfSchemesSelectedForExport == this.mSchemesStackPanel.Children.Count - 1)
			{
				this.mSelectAllBtn.IsChecked = new bool?(false);
			}
			if (this.mNumberOfSchemesSelectedForExport == 0)
			{
				this.mExportBtn.IsEnabled = false;
			}
		}

		private void Box_Checked(object sender, RoutedEventArgs e)
		{
			this.mNumberOfSchemesSelectedForExport++;
			if (this.mNumberOfSchemesSelectedForExport == this.mSchemesStackPanel.Children.Count)
			{
				this.mSelectAllBtn.IsChecked = new bool?(true);
			}
			if (this.mNumberOfSchemesSelectedForExport == 1)
			{
				this.mExportBtn.IsEnabled = true;
			}
		}

		private void ExportBtn_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				int num = 0;
				List<IMControlScheme> list = new List<IMControlScheme>();
				foreach (object obj in this.mSchemesStackPanel.Children)
				{
					bool? isChecked = (obj as CustomCheckbox).IsChecked;
					bool flag = true;
					if ((isChecked.GetValueOrDefault() == flag) & (isChecked != null))
					{
						list.Add(this.dict.ElementAt(num).Value);
					}
					num++;
				}
				if (list.Count != 0)
				{
					using (SaveFileDialog saveFileDialog = new SaveFileDialog
					{
						AddExtension = true,
						DefaultExt = ".cfg",
						Filter = "Cfg files(*.cfg) | *.cfg",
						FileName = this.ParentWindow.StaticComponents.mSelectedTabButton.AppName
					})
					{
						if (saveFileDialog.ShowDialog() == global::System.Windows.Forms.DialogResult.OK)
						{
							using (BackgroundWorker backgroundWorker = new BackgroundWorker())
							{
								backgroundWorker.DoWork += this.BgExport_DoWork;
								backgroundWorker.RunWorkerCompleted += this.BgExport_RunWorkerCompleted;
								this.ShowLoadingGrid(true);
								backgroundWorker.RunWorkerAsync(new List<object> { saveFileDialog.FileName, list });
								return;
							}
						}
						this.ToggleCheckBoxForExport();
					}
				}
				else
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_SCHEME_SELECTED", ""), 1.3, false);
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error while exporting script. err:" + ex.ToString());
			}
		}

		private void BgExport_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			this.ShowLoadingGrid(false);
			this.ToggleCheckBoxForExport();
			this.CloseWindow();
		}

		private void ToggleCheckBoxForExport()
		{
			foreach (object obj in this.mSchemesStackPanel.Children)
			{
				(obj as CustomCheckbox).IsChecked = new bool?(false);
			}
		}

		private void BgExport_DoWork(object sender, DoWorkEventArgs e)
		{
			try
			{
				List<object> list = e.Argument as List<object>;
				string text = list[0] as string;
				List<IMControlScheme> list2 = list[1] as List<IMControlScheme>;
				IMConfig imconfig = new IMConfig();
				imconfig.Strings = this.ParentWindow.OriginalLoadedConfig.Strings.DeepCopy<Dictionary<string, Dictionary<string, string>>>();
				imconfig.ControlSchemes = list2;
				JsonSerializerSettings serializerSettings = Utils.GetSerializerSettings();
				serializerSettings.Formatting = Formatting.Indented;
				string text2 = JsonConvert.SerializeObject(imconfig, serializerSettings);
				File.WriteAllText(text, text2);
				this.ParentWindow.mCommonHandler.AddToastPopup(this.CanvasWindow.SidebarWindow, LocaleStrings.GetLocalizedString("STRING_CONTROLS_EXPORTED", ""), 1.3, false);
			}
			catch (Exception ex)
			{
				Logger.Error("Error in creating exported file " + ex.ToString());
			}
		}

		private void ShowLoadingGrid(bool isShow)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (isShow)
				{
					this.mLoadingGrid.Visibility = Visibility.Visible;
					return;
				}
				this.mLoadingGrid.Visibility = Visibility.Hidden;
			}), new object[0]);
		}

		private void SelectAllBtn_Click(object sender, RoutedEventArgs e)
		{
			if (this.mSelectAllBtn.IsChecked.Value)
			{
				foreach (object obj in this.mSchemesStackPanel.Children)
				{
					(obj as CustomCheckbox).IsChecked = new bool?(true);
				}
			}
			else
			{
				foreach (object obj in this.mSchemesStackPanel.Children)
				{
					(obj as CustomCheckbox).IsChecked = new bool?(false);
				}
			}
		}

		private KeymapCanvasWindow CanvasWindow;
		private MainWindow ParentWindow;
		internal StackPanel mSchemesStackPanel;
		internal int mNumberOfSchemesSelectedForExport;
		private Dictionary<string, IMControlScheme> dict = new Dictionary<string, IMControlScheme>();
	}
}

