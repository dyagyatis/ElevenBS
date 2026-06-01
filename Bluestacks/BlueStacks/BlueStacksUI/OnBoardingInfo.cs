using System;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class OnBoardingInfo
	{
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00004705 File Offset: 0x00002905
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0000470D File Offset: 0x0000290D
		public AppPackageListObject OnBoardingAppPackages { get; set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00004716 File Offset: 0x00002916
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0000471E File Offset: 0x0000291E
		[JsonProperty(PropertyName = "skip_button_timer", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public int OnBoardingSkipTimer { get; set; } = 5;
	}
}
