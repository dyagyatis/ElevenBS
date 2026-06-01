using System;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001A2 RID: 418
	[JsonObject(MemberSerialization.OptIn)]
	public class AppSuggestionPromotion
	{
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0000BFE3 File Offset: 0x0000A1E3
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x0000BFEB File Offset: 0x0000A1EB
		[JsonProperty("app_pkg", NullValueHandling = NullValueHandling.Ignore)]
		public string AppPackage { get; set; } = string.Empty;

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x0000BFFC File Offset: 0x0000A1FC
		[JsonProperty("app_activity", NullValueHandling = NullValueHandling.Ignore)]
		public string AppActivity { get; set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0000C005 File Offset: 0x0000A205
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x0000C00D File Offset: 0x0000A20D
		[JsonProperty("show_red_dot", NullValueHandling = NullValueHandling.Ignore)]
		public bool IsShowRedDot { get; set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0000C016 File Offset: 0x0000A216
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x0000C01E File Offset: 0x0000A21E
		[JsonProperty("app_name", NullValueHandling = NullValueHandling.Ignore)]
		public string AppName { get; set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0000C027 File Offset: 0x0000A227
		// (set) Token: 0x060010A6 RID: 4262 RVA: 0x0000C02F File Offset: 0x0000A22F
		[JsonProperty("app_icon", NullValueHandling = NullValueHandling.Ignore)]
		public string AppIcon { get; set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0000C038 File Offset: 0x0000A238
		// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0000C040 File Offset: 0x0000A240
		[JsonProperty("app_icon_id", NullValueHandling = NullValueHandling.Ignore)]
		public string AppIconId { get; set; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0000C049 File Offset: 0x0000A249
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x0000C051 File Offset: 0x0000A251
		[JsonProperty("tooltip", NullValueHandling = NullValueHandling.Ignore)]
		public string ToolTip { get; set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0000C05A File Offset: 0x0000A25A
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x0000C062 File Offset: 0x0000A262
		[JsonProperty("cross_promotion_pkg", NullValueHandling = NullValueHandling.Ignore)]
		public string CrossPromotionPackage { get; set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0000C06B File Offset: 0x0000A26B
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x0000C073 File Offset: 0x0000A273
		[JsonProperty("location", NullValueHandling = NullValueHandling.Ignore)]
		public string AppLocation { get; set; } = string.Empty;

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0000C07C File Offset: 0x0000A27C
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x0000C084 File Offset: 0x0000A284
		[JsonProperty("is_email_required", NullValueHandling = NullValueHandling.Ignore)]
		public bool IsEmailRequired { get; set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0000C08D File Offset: 0x0000A28D
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x0000C095 File Offset: 0x0000A295
		public SerializableDictionary<string, string> ExtraPayload { get; set; } = new SerializableDictionary<string, string>();

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0000C09E File Offset: 0x0000A29E
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x0000C0A6 File Offset: 0x0000A2A6
		[JsonProperty("is_animation", NullValueHandling = NullValueHandling.Ignore)]
		public bool IsAnimation { get; set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0000C0AF File Offset: 0x0000A2AF
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x0000C0B7 File Offset: 0x0000A2B7
		[JsonProperty("animation_time", NullValueHandling = NullValueHandling.Ignore)]
		public int AnimationTime { get; set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		[JsonProperty("is_icon_border", NullValueHandling = NullValueHandling.Ignore)]
		public bool IsIconBorder { get; set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0000C0D1 File Offset: 0x0000A2D1
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x0000C0D9 File Offset: 0x0000A2D9
		[JsonProperty("icon_border_url", NullValueHandling = NullValueHandling.Ignore)]
		public string IconBorderUrl { get; set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x0000C0E2 File Offset: 0x0000A2E2
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x0000C0EA File Offset: 0x0000A2EA
		[JsonProperty("icon_border_click_url", NullValueHandling = NullValueHandling.Ignore)]
		public string IconBorderClickUrl { get; set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0000C0F3 File Offset: 0x0000A2F3
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x0000C0FB File Offset: 0x0000A2FB
		[JsonProperty("icon_border_id", NullValueHandling = NullValueHandling.Ignore)]
		public string IconBorderId { get; set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0000C104 File Offset: 0x0000A304
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0000C10C File Offset: 0x0000A30C
		[JsonProperty("icon_border_hover_url", NullValueHandling = NullValueHandling.Ignore)]
		public string IconBorderHoverUrl { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0000C115 File Offset: 0x0000A315
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x0000C11D File Offset: 0x0000A31D
		public string AppIconPath { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0000C126 File Offset: 0x0000A326
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x0000C12E File Offset: 0x0000A32E
		[JsonProperty("app_icon_width", NullValueHandling = NullValueHandling.Ignore)]
		public double IconWidth { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0000C137 File Offset: 0x0000A337
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x0000C13F File Offset: 0x0000A33F
		[JsonProperty("app_icon_height", NullValueHandling = NullValueHandling.Ignore)]
		public double IconHeight { get; set; }
	}
}
