using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Navigation;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000049 RID: 73
	public partial class GameSettingView : UserControl
	{
		// Token: 0x06000402 RID: 1026 RVA: 0x000049AF File Offset: 0x00002BAF
		public GameSettingView()
		{
			this.InitializeComponent();
			this.mKnowMoreLink.Inlines.Clear();
			this.mKnowMoreLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_KNOW_MORE", ""));
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x000049EC File Offset: 0x00002BEC
		private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
		{
			BluestacksUIColor.ScrollBarScrollChanged(sender, e);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001ACB8 File Offset: 0x00018EB8
		private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
		{
			try
			{
				Logger.Info("Opening url: " + e.Uri.AbsoluteUri);
				Utils.OpenUrl(e.Uri.AbsoluteUri);
				e.Handled = true;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in opening url" + ex.ToString());
			}
		}
	}
}
