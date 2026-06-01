using System;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001A1 RID: 417
	public class AppIconPromotionObject
	{
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0000BF7D File Offset: 0x0000A17D
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x0000BF85 File Offset: 0x0000A185
		public string AppPromotionID { get; set; } = string.Empty;

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0000BF8E File Offset: 0x0000A18E
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x0000BF96 File Offset: 0x0000A196
		public GenericAction AppPromotionAction { get; set; } = GenericAction.InstallPlay;

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0000BF9F File Offset: 0x0000A19F
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x0000BFA7 File Offset: 0x0000A1A7
		public string AppPromotionPackage { get; set; } = string.Empty;

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0000BFB0 File Offset: 0x0000A1B0
		// (set) Token: 0x06001097 RID: 4247 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		public string AppPromotionName { get; set; } = string.Empty;

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0000BFC1 File Offset: 0x0000A1C1
		// (set) Token: 0x06001099 RID: 4249 RVA: 0x0000BFC9 File Offset: 0x0000A1C9
		public string AppPromotionActionParam { get; set; } = string.Empty;

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0000BFD2 File Offset: 0x0000A1D2
		// (set) Token: 0x0600109B RID: 4251 RVA: 0x0000BFDA File Offset: 0x0000A1DA
		public string AppPromotionImagePath { get; set; } = string.Empty;
	}
}
