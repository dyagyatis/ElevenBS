using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001DA RID: 474
	public partial class UpdateDownloadProgress : CustomWindow
	{
		// Token: 0x060012B1 RID: 4785 RVA: 0x000722C0 File Offset: 0x000704C0
		public UpdateDownloadProgress()
		{
			this.InitializeComponent();
			base.IsShowGLWindow = true;
			this.mDetailedChangeLogs.Inlines.Clear();
			this.mDetailedChangeLogs.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_LEARN_WHATS_NEW", "Learn What's New"));
			this.mDetailedChangeLogs.NavigateUri = new Uri(BlueStacksUpdater.sBstUpdateData.DetailedChangeLogsUrl);
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
		private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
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

		// Token: 0x060012B3 RID: 4787 RVA: 0x00006C67 File Offset: 0x00004E67
		private void HideBtn_Click(object sender, RoutedEventArgs e)
		{
			base.Hide();
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00006C67 File Offset: 0x00004E67
		private void mCloseBtn_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			base.Hide();
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0000C47B File Offset: 0x0000A67B
		private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
		{
			BlueStacksUIUtils.OpenUrl(e.Uri.OriginalString);
			e.Handled = true;
		}
	}
}
