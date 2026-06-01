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
	// Token: 0x02000070 RID: 112
	public partial class MinimizeBlueStacksOnCloseView : UserControl
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x00005ABF File Offset: 0x00003CBF
		public MinimizeBlueStacksOnCloseView(MainWindow window)
		{
			this.InitializeComponent();
			base.DataContext = new MinimizeBlueStacksOnCloseViewModel(window);
		}
	}
}
