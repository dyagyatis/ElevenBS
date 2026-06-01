using System;
using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000A0 RID: 160
	public class AppRecommendationSection
	{
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00006677 File Offset: 0x00004877
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0000667F File Offset: 0x0000487F
		[JsonProperty(PropertyName = "section_header")]
		public string AppSuggestionHeader { get; set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00006688 File Offset: 0x00004888
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00006690 File Offset: 0x00004890
		[JsonProperty(PropertyName = "client_show_count", DefaultValueHandling = DefaultValueHandling.Populate)]
		[DefaultValue(3)]
		public int ClientShowCount { get; set; } = 3;

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00006699 File Offset: 0x00004899
		[JsonProperty(PropertyName = "suggested_apps")]
		public List<AppRecommendation> AppSuggestions { get; } = new List<AppRecommendation>();
	}
}
