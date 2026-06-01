using System;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public class NotificationModeInfo
	{
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x000046D4 File Offset: 0x000028D4
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x000046DC File Offset: 0x000028DC
		public AppPackageListObject NotificationModeAppPackages { get; set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x000046E5 File Offset: 0x000028E5
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x000046ED File Offset: 0x000028ED
		[JsonProperty(PropertyName = "consecutive_session_count_number", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public int ExitPopupCount { get; set; } = 3;
	}
}
