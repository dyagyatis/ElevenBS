using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Shapes;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000079 RID: 121
	public partial class SkillIconToolTipPopup : CustomPopUp
	{
		// Token: 0x060005CF RID: 1487 RVA: 0x00005EE5 File Offset: 0x000040E5
		public SkillIconToolTipPopup(CanvasElement canvasElement)
		{
			this.InitializeComponent();
			base.PlacementTarget = ((canvasElement != null) ? canvasElement.mSkillImage : null);
		}
	}
}
