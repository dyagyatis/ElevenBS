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
	// Token: 0x0200025F RID: 607
	public partial class ProgressBar : UserControl, IDimOverlayControl
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060015FA RID: 5626 RVA: 0x0000ECC6 File Offset: 0x0000CEC6
		// (set) Token: 0x060015FB RID: 5627 RVA: 0x0000ECD3 File Offset: 0x0000CED3
		public string ProgressText
		{
			get
			{
				return this.mLabel.Text;
			}
			set
			{
				BlueStacksUIBinding.Bind(this.mLabel, value, "");
				if (string.IsNullOrEmpty(this.mLabel.Text))
				{
					this.mLabel.Visibility = Visibility.Collapsed;
				}
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x060015FD RID: 5629 RVA: 0x000047D2 File Offset: 0x000029D2
		public bool IsCloseOnOverLayClick
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x060015FF RID: 5631 RVA: 0x000047D2 File Offset: 0x000029D2
		public bool ShowControlInSeparateWindow
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x0000ED04 File Offset: 0x0000CF04
		// (set) Token: 0x06001601 RID: 5633 RVA: 0x0000ED0C File Offset: 0x0000CF0C
		public bool ShowTransparentWindow { get; set; }

		// Token: 0x06001602 RID: 5634 RVA: 0x0000ED15 File Offset: 0x0000CF15
		public ProgressBar()
		{
			this.InitializeComponent();
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x000078AD File Offset: 0x00005AAD
		public bool Close()
		{
			base.Visibility = Visibility.Hidden;
			return true;
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x00004821 File Offset: 0x00002A21
		public bool Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}
	}
}
