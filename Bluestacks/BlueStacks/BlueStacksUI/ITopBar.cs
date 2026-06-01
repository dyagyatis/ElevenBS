using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000137 RID: 311
	internal interface ITopBar
	{
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000C84 RID: 3204
		// (set) Token: 0x06000C85 RID: 3205
		string AppName { get; set; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000C86 RID: 3206
		// (set) Token: 0x06000C87 RID: 3207
		string CharacterName { get; set; }

		// Token: 0x06000C88 RID: 3208
		void ShowSyncPanel(bool show = false);

		// Token: 0x06000C89 RID: 3209
		void HideSyncPanel();
	}
}
