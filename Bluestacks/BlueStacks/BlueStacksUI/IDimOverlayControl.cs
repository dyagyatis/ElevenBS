using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000136 RID: 310
	internal interface IDimOverlayControl
	{
		// Token: 0x06000C78 RID: 3192
		bool Close();

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000C79 RID: 3193
		// (set) Token: 0x06000C7A RID: 3194
		bool IsCloseOnOverLayClick { get; set; }

		// Token: 0x06000C7B RID: 3195
		bool Show();

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000C7C RID: 3196
		// (set) Token: 0x06000C7D RID: 3197
		bool ShowControlInSeparateWindow { get; set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000C7E RID: 3198
		// (set) Token: 0x06000C7F RID: 3199
		bool ShowTransparentWindow { get; set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000C80 RID: 3200
		// (set) Token: 0x06000C81 RID: 3201
		double Height { get; set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000C82 RID: 3202
		// (set) Token: 0x06000C83 RID: 3203
		double Width { get; set; }
	}
}
