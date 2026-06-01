using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000E1 RID: 225
	public partial class SidebarElement : UserControl
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x00008025 File Offset: 0x00006225
		public CustomPictureBox Image
		{
			get
			{
				return this.mImage;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x0000802D File Offset: 0x0000622D
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x00008035 File Offset: 0x00006235
		public bool IsLastElementOfGroup { get; set; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x0000803E File Offset: 0x0000623E
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x00008046 File Offset: 0x00006246
		public bool IsCurrentLastElementOfGroup { get; set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0000804F File Offset: 0x0000624F
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x00008057 File Offset: 0x00006257
		public bool IsInMainSidebar { get; set; } = true;

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00008060 File Offset: 0x00006260
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x00008068 File Offset: 0x00006268
		public string mSidebarElementTooltipKey { get; set; } = string.Empty;

		// Token: 0x0600096F RID: 2415 RVA: 0x00008071 File Offset: 0x00006271
		public SidebarElement()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00008091 File Offset: 0x00006291
		private void SidebarElement_Loaded(object sender, RoutedEventArgs e)
		{
			this.SetColor(false);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0000809A File Offset: 0x0000629A
		private void MImage_Loaded(object sender, RoutedEventArgs e)
		{
			this.mImage = sender as CustomPictureBox;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x000356A8 File Offset: 0x000338A8
		private void SetColor(bool isPressed = false)
		{
			if (isPressed)
			{
				BlueStacksUIBinding.BindColor(this.mBorder, Control.BorderBrushProperty, "SidebarElementClick");
				BlueStacksUIBinding.BindColor(this.mBorder, Control.BackgroundProperty, "SidebarElementClick");
				BlueStacksUIBinding.BindColor(this, Control.ForegroundProperty, "SidebarElementClick");
				return;
			}
			if (base.IsMouseOver)
			{
				BlueStacksUIBinding.BindColor(this.mBorder, Control.BorderBrushProperty, "SidebarElementHover");
				BlueStacksUIBinding.BindColor(this.mBorder, Control.BackgroundProperty, "SidebarElementHover");
				BlueStacksUIBinding.BindColor(this, Control.ForegroundProperty, "SidebarElementHover");
				return;
			}
			BlueStacksUIBinding.BindColor(this.mBorder, Control.BorderBrushProperty, "SidebarElementNormal");
			BlueStacksUIBinding.BindColor(this.mBorder, Control.BackgroundProperty, "SidebarElementNormal");
			BlueStacksUIBinding.BindColor(this, Control.ForegroundProperty, "SidebarElementNormal");
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00008091 File Offset: 0x00006291
		private void SidebarElement_MouseEnter(object sender, MouseEventArgs e)
		{
			this.SetColor(false);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00008091 File Offset: 0x00006291
		private void SidebarElement_MouseLeave(object sender, MouseEventArgs e)
		{
			this.SetColor(false);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000080A8 File Offset: 0x000062A8
		private void SidebarElement_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			this.SetColor(true);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x000080B1 File Offset: 0x000062B1
		private void SidebarElement_IsEnabledChanged(object _, DependencyPropertyChangedEventArgs e)
		{
			if ((bool)e.NewValue)
			{
				base.Opacity = 1.0;
				return;
			}
			base.Opacity = 0.5;
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00008091 File Offset: 0x00006291
		private void SidebarElement_PreviewMouseUp(object sender, MouseButtonEventArgs e)
		{
			this.SetColor(false);
		}
	}
}
