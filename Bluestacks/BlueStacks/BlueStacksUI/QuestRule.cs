using System;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001A0 RID: 416
	[JsonObject(MemberSerialization.OptIn)]
	public class QuestRule
	{
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x0000BEF3 File Offset: 0x0000A0F3
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x0000BEFB File Offset: 0x0000A0FB
		[JsonProperty("rule_id")]
		public string RuleId { get; set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x0000BF04 File Offset: 0x0000A104
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x0000BF0C File Offset: 0x0000A10C
		[JsonProperty("app_pkg", NullValueHandling = NullValueHandling.Ignore)]
		public string AppPackage { get; set; } = string.Empty;

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x0000BF15 File Offset: 0x0000A115
		// (set) Token: 0x06001086 RID: 4230 RVA: 0x0000BF1D File Offset: 0x0000A11D
		[JsonProperty("usage_time", NullValueHandling = NullValueHandling.Ignore)]
		public int AppUsageTime { get; set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0000BF26 File Offset: 0x0000A126
		// (set) Token: 0x06001088 RID: 4232 RVA: 0x0000BF2E File Offset: 0x0000A12E
		[JsonProperty("user_interactions", NullValueHandling = NullValueHandling.Ignore)]
		public int MinUserInteraction { get; set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x0000BF37 File Offset: 0x0000A137
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x0000BF3F File Offset: 0x0000A13F
		[JsonProperty("recurring", NullValueHandling = NullValueHandling.Ignore)]
		public bool IsRecurring { get; set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0000BF48 File Offset: 0x0000A148
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x0000BF50 File Offset: 0x0000A150
		[JsonProperty("num_of_occurances", NullValueHandling = NullValueHandling.Ignore)]
		public int RecurringCount { get; set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0000BF59 File Offset: 0x0000A159
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x0000BF61 File Offset: 0x0000A161
		[JsonProperty("cloud_handler", NullValueHandling = NullValueHandling.Ignore)]
		public string CloudHandler { get; set; }
	}
}
