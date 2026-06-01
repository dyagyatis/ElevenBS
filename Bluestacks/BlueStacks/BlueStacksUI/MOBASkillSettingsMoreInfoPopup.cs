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
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000077 RID: 119
	public partial class MOBASkillSettingsMoreInfoPopup : CustomPopUp
	{
		// Token: 0x060005BE RID: 1470 RVA: 0x00005D98 File Offset: 0x00003F98
		public MOBASkillSettingsMoreInfoPopup(CanvasElement canvasElement)
		{
			this.mCanvasElement = canvasElement;
			this.InitializeComponent();
			CanvasElement canvasElement2 = this.mCanvasElement;
			base.PlacementTarget = ((canvasElement2 != null) ? canvasElement2.MOBASkillSettingsPopup.mHelpIcon : null);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00021488 File Offset: 0x0001F688
		private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
		{
			try
			{
				Logger.Info("Opening url: " + e.Uri.AbsoluteUri);
				this.mCanvasElement.SendMOBAStats("read_more_clicked", "");
				BlueStacksUIUtils.OpenUrl(e.Uri.AbsoluteUri);
				e.Handled = true;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in opening url" + ex.ToString());
			}
		}

		// Token: 0x04000304 RID: 772
		private CanvasElement mCanvasElement;
	}
}
