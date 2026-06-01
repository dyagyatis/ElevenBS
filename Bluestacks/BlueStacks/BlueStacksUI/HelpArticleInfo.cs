using System;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200006E RID: 110
	public class HelpArticleInfo
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x000059AB File Offset: 0x00003BAB
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x000059B3 File Offset: 0x00003BB3
		[JsonProperty(PropertyName = "url")]
		public string HelpArticleUrl { get; set; }
	}
}
