using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000165 RID: 357
	[Flags]
	public enum RawMouseButtons : ushort
	{
		// Token: 0x0400097E RID: 2430
		None = 0,
		// Token: 0x0400097F RID: 2431
		LeftDown = 1,
		// Token: 0x04000980 RID: 2432
		LeftUp = 2,
		// Token: 0x04000981 RID: 2433
		RightDown = 4,
		// Token: 0x04000982 RID: 2434
		RightUp = 8,
		// Token: 0x04000983 RID: 2435
		MiddleDown = 16,
		// Token: 0x04000984 RID: 2436
		MiddleUp = 32,
		// Token: 0x04000985 RID: 2437
		Button4Down = 64,
		// Token: 0x04000986 RID: 2438
		Button4Up = 128,
		// Token: 0x04000987 RID: 2439
		Button5Down = 256,
		// Token: 0x04000988 RID: 2440
		Button5Up = 512,
		// Token: 0x04000989 RID: 2441
		MouseWheel = 1024
	}
}
