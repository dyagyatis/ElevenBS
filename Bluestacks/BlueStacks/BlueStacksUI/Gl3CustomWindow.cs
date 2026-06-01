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
	// Token: 0x020000E6 RID: 230
	public partial class Gl3CustomWindow : CustomWindow
	{
		// Token: 0x060009A0 RID: 2464 RVA: 0x00008295 File Offset: 0x00006495
		public Gl3CustomWindow(MainWindow parentWindow)
		{
			this.mParentWindow = parentWindow;
			this.InitializeComponent();
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000361F8 File Offset: 0x000343F8
		private void mGetButton_Click(object sender, RoutedEventArgs e)
		{
			Logger.Info("Clicked Restart to opengl button");
			if (RegistryManager.Instance.GLES3 && this.mParentWindow.EngineInstanceRegistry.GlRenderMode != 1)
			{
				this.mParentWindow.EngineInstanceRegistry.GlRenderMode = 1;
				BlueStacksUIUtils.RestartInstance(this.mParentWindow.mVmName);
				return;
			}
			base.Close();
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x000082AA File Offset: 0x000064AA
		private void Close_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked Gl3 custom window close button");
			base.Close();
		}

		// Token: 0x0400058D RID: 1421
		private MainWindow mParentWindow;
	}
}
