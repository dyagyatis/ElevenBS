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
	// Token: 0x020000D4 RID: 212
	public partial class ScreenLockControl : UserControl, IDimOverlayControl
	{
		// Token: 0x06000898 RID: 2200 RVA: 0x0000787D File Offset: 0x00005A7D
		public ScreenLockControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x000047D2 File Offset: 0x000029D2
		bool IDimOverlayControl.IsCloseOnOverLayClick
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x0000788B File Offset: 0x00005A8B
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x00007893 File Offset: 0x00005A93
		public bool ShowControlInSeparateWindow { get; set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0000789C File Offset: 0x00005A9C
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x000078A4 File Offset: 0x00005AA4
		public bool ShowTransparentWindow { get; set; }

		// Token: 0x0600089F RID: 2207 RVA: 0x000078AD File Offset: 0x00005AAD
		public bool Close()
		{
			base.Visibility = Visibility.Hidden;
			return true;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00004821 File Offset: 0x00002A21
		public bool Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}
	}
}
