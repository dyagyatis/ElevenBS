using System;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001AD RID: 429
	internal class BootBanner
	{
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0000C375 File Offset: 0x0000A575
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x0000C37D File Offset: 0x0000A57D
		[JsonProperty("frequency")]
		public string Frequency { get; set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x0000C386 File Offset: 0x0000A586
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x0000C38E File Offset: 0x0000A58E
		[JsonProperty("click_action_packagename")]
		public string ClickActionPackagename { get; set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0000C397 File Offset: 0x0000A597
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x0000C39F File Offset: 0x0000A59F
		[JsonProperty("click_generic_action")]
		public string ClickGenericAction { get; set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0000C3A8 File Offset: 0x0000A5A8
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x0000C3B0 File Offset: 0x0000A5B0
		[JsonProperty("click_action_value")]
		public string ClickActionValue { get; set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0000C3B9 File Offset: 0x0000A5B9
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x0000C3C1 File Offset: 0x0000A5C1
		[JsonProperty("id")]
		public string Id { get; set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0000C3CA File Offset: 0x0000A5CA
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x0000C3D2 File Offset: 0x0000A5D2
		[JsonProperty("button_text")]
		public string ButtonText { get; set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0000C3DB File Offset: 0x0000A5DB
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x0000C3E3 File Offset: 0x0000A5E3
		[JsonProperty("order")]
		public string Order { get; set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0000C3EC File Offset: 0x0000A5EC
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
		[JsonProperty("image_url")]
		public string ImageUrl { get; set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0000C3FD File Offset: 0x0000A5FD
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x0000C405 File Offset: 0x0000A605
		[JsonProperty("hash_tags")]
		public string HashTags { get; set; }
	}
}
