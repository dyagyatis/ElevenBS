using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Navigation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000129 RID: 297
	public partial class SpeedUpBluestacksUserControl : UserControl
	{
		// Token: 0x06000BF5 RID: 3061 RVA: 0x00009A08 File Offset: 0x00007C08
		public SpeedUpBluestacksUserControl()
		{
			this.InitializeComponent();
			if (FeatureManager.Instance.IsCustomUIForDMM)
			{
				this.mHyperLink.Foreground = (SolidColorBrush)new BrushConverter().ConvertFrom("#FF328CF2");
			}
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0004298C File Offset: 0x00040B8C
		private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
		{
			try
			{
				Logger.Info("Opening url: " + e.Uri.AbsoluteUri);
				BlueStacksUIUtils.OpenUrl(e.Uri.AbsoluteUri);
				e.Handled = true;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in opening url" + ex.ToString());
			}
		}
	}
}
