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
	// Token: 0x020000EA RID: 234
	public partial class MacroOverlay : UserControl, IDimOverlayControl
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x0000835E File Offset: 0x0000655E
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x00008366 File Offset: 0x00006566
		public MainWindow ParentWindow { get; set; }

		// Token: 0x060009BF RID: 2495 RVA: 0x0000836F File Offset: 0x0000656F
		public MacroOverlay()
		{
			this.InitializeComponent();
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0000837D File Offset: 0x0000657D
		public MacroOverlay(MainWindow mainWindow)
		{
			this.ParentWindow = mainWindow;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0000838C File Offset: 0x0000658C
		private void CloseButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.HideOverlay();
			this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("abortReroll", null);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000083AA File Offset: 0x000065AA
		private void HideOverlay()
		{
			this.ParentWindow.HideDimOverlay();
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0003696C File Offset: 0x00034B6C
		internal void ShowPromptAndHideOverlay()
		{
			if (base.Visibility == Visibility.Visible)
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_REROLL_COMPLETED", "");
				BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_REROLL_COMPLETED_SUCCESS", "");
				customMessageWindow.AddButton(ButtonColors.Blue, "STRING_OK", null, null, false, null);
				this.ParentWindow.ShowDimOverlay(null);
				customMessageWindow.Owner = this.ParentWindow.mDimOverlay;
				customMessageWindow.ShowDialog();
				this.ParentWindow.HideDimOverlay();
				this.HideOverlay();
			}
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000078AD File Offset: 0x00005AAD
		bool IDimOverlayControl.Close()
		{
			base.Visibility = Visibility.Hidden;
			return true;
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x000083B7 File Offset: 0x000065B7
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x000083BF File Offset: 0x000065BF
		bool IDimOverlayControl.IsCloseOnOverLayClick
		{
			get
			{
				return this.mIsCloseOnOverLayClick;
			}
			set
			{
				this.mIsCloseOnOverLayClick = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x000083C8 File Offset: 0x000065C8
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x000083D0 File Offset: 0x000065D0
		public bool ShowControlInSeparateWindow { get; set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x000083D9 File Offset: 0x000065D9
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x000083E1 File Offset: 0x000065E1
		public bool ShowTransparentWindow { get; set; }

		// Token: 0x060009CB RID: 2507 RVA: 0x00004821 File Offset: 0x00002A21
		bool IDimOverlayControl.Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}

		// Token: 0x040005AD RID: 1453
		private bool mIsCloseOnOverLayClick;
	}
}
