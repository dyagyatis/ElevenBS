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
	// Token: 0x020000E5 RID: 229
	public partial class DMMProgressControl : UserControl
	{
		// Token: 0x0600099D RID: 2461 RVA: 0x00036164 File Offset: 0x00034364
		public DMMProgressControl()
		{
			this.InitializeComponent();
			if (!DesignerProperties.GetIsInDesignMode(this))
			{
				BlueStacksUIBinding.Bind(this.BootText, "STRING_BOOT_TIME", "");
				if (RegistryManager.Instance.LastBootTime / 400 <= 0)
				{
					RegistryManager.Instance.LastBootTime = 120000;
					RegistryManager.Instance.NoOfBootCompleted = 0;
				}
			}
		}
	}
}
