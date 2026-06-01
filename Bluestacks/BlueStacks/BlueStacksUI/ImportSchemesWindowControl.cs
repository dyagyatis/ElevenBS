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
	// Token: 0x02000161 RID: 353
	public partial class ImportSchemesWindowControl : UserControl
	{
		// Token: 0x06000E9D RID: 3741 RVA: 0x0000AEE1 File Offset: 0x000090E1
		public ImportSchemesWindowControl(ImportSchemesWindow importSchemesWindow, MainWindow window)
		{
			this.InitializeComponent();
			this.mImportSchemesWindow = importSchemesWindow;
			this.ParentWindow = window;
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x0000AEFD File Offset: 0x000090FD
		private void box_Checked(object sender, RoutedEventArgs e)
		{
			this.mImportSchemesWindow.Box_Checked(sender, e);
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x0000AF0C File Offset: 0x0000910C
		private void box_Unchecked(object sender, RoutedEventArgs e)
		{
			this.mImportSchemesWindow.Box_Unchecked(sender, e);
		}

		// Token: 0x0400095F RID: 2399
		internal ImportSchemesWindow mImportSchemesWindow;

		// Token: 0x04000960 RID: 2400
		internal MainWindow ParentWindow;
	}
}
