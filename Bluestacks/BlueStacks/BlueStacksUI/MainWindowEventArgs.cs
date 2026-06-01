using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200007D RID: 125
	internal class MainWindowEventArgs
	{
		// Token: 0x0200007E RID: 126
		internal class CursorLockChangedEventArgs : EventArgs
		{
			// Token: 0x170001E0 RID: 480
			// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00005F0C File Offset: 0x0000410C
			// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00005F14 File Offset: 0x00004114
			public bool IsLocked { get; set; }
		}

		// Token: 0x0200007F RID: 127
		internal class FullScreenChangedEventArgs : EventArgs
		{
			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00005F25 File Offset: 0x00004125
			// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00005F2D File Offset: 0x0000412D
			public bool IsFullscreen { get; set; }
		}

		// Token: 0x02000080 RID: 128
		internal class FrontendGridVisibilityChangedEventArgs : EventArgs
		{
			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00005F36 File Offset: 0x00004136
			// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00005F3E File Offset: 0x0000413E
			public bool IsVisible { get; set; }
		}

		// Token: 0x02000081 RID: 129
		internal class BrowserOTSCompletedCallbackEventArgs : EventArgs
		{
			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00005F47 File Offset: 0x00004147
			// (set) Token: 0x060005EA RID: 1514 RVA: 0x00005F4F File Offset: 0x0000414F
			internal string CallbackFunction { get; set; }
		}
	}
}
