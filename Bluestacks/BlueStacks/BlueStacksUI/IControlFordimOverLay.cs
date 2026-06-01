using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000135 RID: 309
	internal interface IControlFordimOverLay
	{
		// Token: 0x06000C74 RID: 3188
		bool Close();

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000C75 RID: 3189
		// (set) Token: 0x06000C76 RID: 3190
		bool IsCloseOnOverLayClick { get; set; }

		// Token: 0x06000C77 RID: 3191
		bool Show();
	}
}
