using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200012F RID: 303
	public class TabChangeEventArgs : EventArgs
	{
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x00009BF8 File Offset: 0x00007DF8
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x00009C00 File Offset: 0x00007E00
		public string AppName { get; set; } = string.Empty;

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x00009C09 File Offset: 0x00007E09
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x00009C11 File Offset: 0x00007E11
		public string PackageName { get; set; } = string.Empty;

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00009C1A File Offset: 0x00007E1A
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00009C22 File Offset: 0x00007E22
		public TabType TabType { get; set; }

		// Token: 0x06000C42 RID: 3138 RVA: 0x00009C2B File Offset: 0x00007E2B
		public TabChangeEventArgs(string appName, string packageName, TabType tabType)
		{
			this.AppName = appName;
			this.PackageName = packageName;
			this.TabType = tabType;
		}
	}
}
