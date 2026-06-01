using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000C3 RID: 195
	public partial class MacroToAdd : UserControl
	{
		// Token: 0x060007BF RID: 1983 RVA: 0x00006FAB File Offset: 0x000051AB
		public MacroToAdd(MergeMacroWindow window, string macroName)
		{
			this.InitializeComponent();
			this.mMergeMacroWindow = window;
			base.Tag = macroName;
			this.mMacroName.Text = macroName;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0002BB6C File Offset: 0x00029D6C
		private void AddMacro_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			MergedMacroConfiguration mergedMacroConfiguration = new MergedMacroConfiguration();
			mergedMacroConfiguration.MacrosToRun.Add(this.mMacroName.Text);
			MergedMacroConfiguration mergedMacroConfiguration2 = mergedMacroConfiguration;
			MergeMacroWindow mergeMacroWindow = this.mMergeMacroWindow;
			int mAddedMacroTag = mergeMacroWindow.mAddedMacroTag;
			mergeMacroWindow.mAddedMacroTag = mAddedMacroTag + 1;
			mergedMacroConfiguration2.Tag = mAddedMacroTag;
			if (this.mMergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations == null)
			{
				this.mMergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations = new ObservableCollection<MergedMacroConfiguration>();
			}
			this.mMergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations.Add(mergedMacroConfiguration);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00006F8B File Offset: 0x0000518B
		private void MacroName_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			(sender as TextBlock).SetTextblockTooltip();
		}

		// Token: 0x0400042E RID: 1070
		private MergeMacroWindow mMergeMacroWindow;
	}
}
