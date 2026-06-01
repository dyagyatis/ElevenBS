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
	// Token: 0x020001A4 RID: 420
	public partial class NoInternetControl : UserControl
	{
		// Token: 0x060010CF RID: 4303 RVA: 0x0000C1A4 File Offset: 0x0000A3A4
		public NoInternetControl(BrowserControl browserControl)
		{
			this.InitializeComponent();
			this.AssociatedControl = browserControl;
			BlueStacksUIBinding.Bind(this.mFailureTextBox, "STRING_NAVIGATE_FAILED", "");
			BlueStacksUIBinding.Bind(this.mBlueButton, "STRING_RETRY_CONNECTION_ISSUE_TEXT1");
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0000C1DE File Offset: 0x0000A3DE
		private void mBlueButton_Click(object sender, RoutedEventArgs e)
		{
			this.AssociatedControl.NavigateTo(this.AssociatedControl.mFailedUrl);
		}

		// Token: 0x04000ACA RID: 2762
		private BrowserControl AssociatedControl;
	}
}
