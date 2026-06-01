using System;
using System.Collections.Generic;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000094 RID: 148
	internal class GuidanceCloudInfo
	{
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00006333 File Offset: 0x00004533
		public Dictionary<string, CustomThumbnail> CustomThumbnails { get; } = new Dictionary<string, CustomThumbnail>();

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0000633B File Offset: 0x0000453B
		public Dictionary<GuidanceVideoType, VideoThumbnailInfo> DefaultThumbnails { get; } = new Dictionary<GuidanceVideoType, VideoThumbnailInfo>();

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00006343 File Offset: 0x00004543
		public Dictionary<string, HelpArticle> HelpArticles { get; } = new Dictionary<string, HelpArticle>();

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0000634B File Offset: 0x0000454B
		public List<GameSetting> GameSettings { get; } = new List<GameSetting>();
	}
}
