using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000164 RID: 356
	[Flags]
	public enum RawMouseFlags : ushort
	{
		// Token: 0x04000979 RID: 2425
		MoveRelative = 0,
		// Token: 0x0400097A RID: 2426
		MoveAbsolute = 1,
		// Token: 0x0400097B RID: 2427
		VirtualDesktop = 2,
		// Token: 0x0400097C RID: 2428
		AttributesChanged = 4
	}
}
