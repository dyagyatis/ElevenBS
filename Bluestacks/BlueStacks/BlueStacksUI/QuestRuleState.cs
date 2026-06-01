using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001A3 RID: 419
	public class QuestRuleState
	{
		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0000C171 File Offset: 0x0000A371
		// (set) Token: 0x060010C9 RID: 4297 RVA: 0x0000C179 File Offset: 0x0000A379
		public long Interaction { get; set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0000C182 File Offset: 0x0000A382
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x0000C18A File Offset: 0x0000A38A
		public long TotalTime { get; set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0000C193 File Offset: 0x0000A393
		// (set) Token: 0x060010CD RID: 4301 RVA: 0x0000C19B File Offset: 0x0000A39B
		public QuestRule QuestRules { get; set; }
	}
}
