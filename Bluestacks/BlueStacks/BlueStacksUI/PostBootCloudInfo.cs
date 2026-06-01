using System;
using System.Collections.Generic;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000042 RID: 66
	public class PostBootCloudInfo
	{
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00004736 File Offset: 0x00002936
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x0000473E File Offset: 0x0000293E
		public NotificationModeInfo GameNotificationAppPackages { get; set; } = new NotificationModeInfo();

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00004747 File Offset: 0x00002947
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x0000474F File Offset: 0x0000294F
		public OnBoardingInfo OnBoardingInfo { get; set; } = new OnBoardingInfo();

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00004758 File Offset: 0x00002958
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x00004760 File Offset: 0x00002960
		public AppSpecificCustomCursorInfo AppSpecificCustomCursorInfo { get; set; } = new AppSpecificCustomCursorInfo();

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00004769 File Offset: 0x00002969
		public List<string> IgnoredActivitiesForTabs { get; } = new List<string>();

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00004771 File Offset: 0x00002971
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00004779 File Offset: 0x00002979
		public GameAwareOnboardingInfo GameAwareOnboardingInfo { get; set; } = new GameAwareOnboardingInfo();
	}
}
