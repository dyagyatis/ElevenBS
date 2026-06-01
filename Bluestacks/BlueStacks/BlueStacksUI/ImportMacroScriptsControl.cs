using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000B9 RID: 185
	public partial class ImportMacroScriptsControl : UserControl
	{
		// Token: 0x0600076C RID: 1900 RVA: 0x00006D50 File Offset: 0x00004F50
		public ImportMacroScriptsControl(ImportMacroWindow importMacroWindow, MainWindow window)
		{
			this.InitializeComponent();
			this.mImportMacroWindow = importMacroWindow;
			this.ParentWindow = window;
			ImportMacroScriptsControl.mIdCount++;
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00006D78 File Offset: 0x00004F78
		private void Box_Checked(object sender, RoutedEventArgs e)
		{
			this.mImportMacroWindow.Box_Checked(sender, e);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00006D87 File Offset: 0x00004F87
		private void Box_Unchecked(object sender, RoutedEventArgs e)
		{
			this.mImportMacroWindow.Box_Unchecked(sender, e);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00006D96 File Offset: 0x00004F96
		private void ImportName_TextChanged(object sender, TextChangedEventArgs e)
		{
			this.mImportMacroWindow.TextChanged(sender, e);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00029244 File Offset: 0x00027444
		internal void Init(string macroName, bool isSingleRecording)
		{
			this.mRenameBtn.ApplyTemplate();
			this.mReplaceExistingBtn.ApplyTemplate();
			this.mRenameBtn.RadioBtnImage.Width = 14.0;
			this.mRenameBtn.RadioBtnImage.Height = 14.0;
			this.mRenameBtn.GroupName = string.Format("MacroConflictAction_{0}{1}", macroName, ImportMacroScriptsControl.mIdCount);
			this.mReplaceExistingBtn.RadioBtnImage.Width = 14.0;
			this.mReplaceExistingBtn.RadioBtnImage.Height = 14.0;
			this.mReplaceExistingBtn.GroupName = string.Format("MacroConflictAction_{0}{1}", macroName, ImportMacroScriptsControl.mIdCount);
			this.mReplaceExistingBtn.IsChecked = new bool?(true);
			this.mReplaceExistingBtn.Checked += this.ConflictingMacroHandlingRadioBtn_Checked;
			this.mContent.Content = macroName;
			if (isSingleRecording)
			{
				this.mContent.Visibility = Visibility.Collapsed;
				this.mBlock.Margin = new Thickness(0.0);
				this.mMainGrid.Margin = new Thickness(0.0, 0.0, 0.0, 5.0);
				this.mSingleMacroRecordTextblock.Visibility = Visibility.Visible;
				this.mSingleMacroRecordTextblock.Text = macroName;
				this.mWarningMsg.Margin = new Thickness(0.0, 1.0, 0.0, 1.0);
				return;
			}
			this.mMainGrid.Margin = new Thickness(0.0, 5.0, 0.0, 5.0);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00029424 File Offset: 0x00027624
		private void ConflictingMacroHandlingRadioBtn_Checked(object sender, RoutedEventArgs e)
		{
			CustomRadioButton customRadioButton = sender as CustomRadioButton;
			if (customRadioButton != null && this.mImportName != null)
			{
				if (customRadioButton == this.mRenameBtn)
				{
					this.mImportName.Visibility = Visibility.Visible;
					return;
				}
				this.mImportName.Visibility = Visibility.Collapsed;
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00029468 File Offset: 0x00027668
		internal bool IsScriptInRenameMode()
		{
			return this.mRenameBtn.IsChecked != null && this.mRenameBtn.IsChecked.Value;
		}

		// Token: 0x040003FC RID: 1020
		internal ImportMacroWindow mImportMacroWindow;

		// Token: 0x040003FD RID: 1021
		internal MainWindow ParentWindow;

		// Token: 0x040003FE RID: 1022
		private static int mIdCount;
	}
}
