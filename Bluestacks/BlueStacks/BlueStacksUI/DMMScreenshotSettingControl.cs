using System;
using System.CodeDom.Compiler;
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
	// Token: 0x02000124 RID: 292
	public partial class DMMScreenshotSettingControl : UserControl
	{
		// Token: 0x06000BC9 RID: 3017 RVA: 0x0000973A File Offset: 0x0000793A
		public DMMScreenshotSettingControl(MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			base.Visibility = Visibility.Hidden;
			this.mChooseFolderTextBlock.Text = RegistryManager.Instance.ScreenShotsPath;
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0000976B File Offset: 0x0000796B
		private void ChooseScreenshotFolder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.DMMScreenshotHandler();
			this.mChooseFolderTextBlock.Text = RegistryManager.Instance.ScreenShotsPath;
		}

		// Token: 0x04000739 RID: 1849
		private MainWindow ParentWindow;
	}
}
