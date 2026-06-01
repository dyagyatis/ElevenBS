using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001C1 RID: 449
	internal class MainWindowsStaticComponents
	{
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060011C1 RID: 4545 RVA: 0x0006F680 File Offset: 0x0006D880
		// (remove) Token: 0x060011C2 RID: 4546 RVA: 0x0006F6B8 File Offset: 0x0006D8B8
		internal event EventHandler ShowAllUninstallButtons;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060011C3 RID: 4547 RVA: 0x0006F6F0 File Offset: 0x0006D8F0
		// (remove) Token: 0x060011C4 RID: 4548 RVA: 0x0006F728 File Offset: 0x0006D928
		internal event EventHandler HideAllUninstallButtons;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060011C5 RID: 4549 RVA: 0x0006F760 File Offset: 0x0006D960
		// (remove) Token: 0x060011C6 RID: 4550 RVA: 0x0006F798 File Offset: 0x0006D998
		internal event Action PlayAllGifs;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060011C7 RID: 4551 RVA: 0x0006F7D0 File Offset: 0x0006D9D0
		// (remove) Token: 0x060011C8 RID: 4552 RVA: 0x0006F808 File Offset: 0x0006DA08
		internal event Action PauseAllGifs;

		// Token: 0x060011C9 RID: 4553 RVA: 0x0000CAFB File Offset: 0x0000ACFB
		internal void ShowUninstallButtons(bool isShow)
		{
			this.IsDeleteButtonVisible = isShow;
			if (isShow)
			{
				EventHandler showAllUninstallButtons = this.ShowAllUninstallButtons;
				if (showAllUninstallButtons == null)
				{
					return;
				}
				showAllUninstallButtons(null, new EventArgs());
				return;
			}
			else
			{
				EventHandler hideAllUninstallButtons = this.HideAllUninstallButtons;
				if (hideAllUninstallButtons == null)
				{
					return;
				}
				hideAllUninstallButtons(null, new EventArgs());
				return;
			}
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x0000CB34 File Offset: 0x0000AD34
		internal void PlayPauseGifs(bool isPlay)
		{
			if (isPlay)
			{
				Action playAllGifs = this.PlayAllGifs;
				if (playAllGifs == null)
				{
					return;
				}
				playAllGifs();
				return;
			}
			else
			{
				Action pauseAllGifs = this.PauseAllGifs;
				if (pauseAllGifs == null)
				{
					return;
				}
				pauseAllGifs();
				return;
			}
		}

		// Token: 0x04000BAB RID: 2987
		internal AppTabButton mSelectedTabButton;

		// Token: 0x04000BAC RID: 2988
		internal bool mPreviousSelectedTabWeb;

		// Token: 0x04000BAD RID: 2989
		internal HomeAppTabButton mSelectedHomeAppTabButton;

		// Token: 0x04000BAE RID: 2990
		internal bool IsDeleteButtonVisible;

		// Token: 0x04000BAF RID: 2991
		internal IntPtr mLastMappableWindowHandle = IntPtr.Zero;
	}
}
