using System;
using System.IO;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200009F RID: 159
	public class AppRecommendation
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x000065F3 File Offset: 0x000047F3
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x000065FB File Offset: 0x000047FB
		[JsonProperty(PropertyName = "extra_payload")]
		public SerializableDictionary<string, string> ExtraPayload { get; set; } = new SerializableDictionary<string, string>();

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00006604 File Offset: 0x00004804
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x0000660C File Offset: 0x0000480C
		[JsonProperty(PropertyName = "app_icon_id")]
		public string IconId { get; set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00006615 File Offset: 0x00004815
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0000661D File Offset: 0x0000481D
		[JsonProperty(PropertyName = "app_icon")]
		public string Icon { get; set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00006626 File Offset: 0x00004826
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0000662E File Offset: 0x0000482E
		[JsonProperty(PropertyName = "game_genre")]
		public string GameGenre { get; set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00006637 File Offset: 0x00004837
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0000663F File Offset: 0x0000483F
		[JsonProperty(PropertyName = "app_pkg")]
		public string AppPackage { get; set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00006648 File Offset: 0x00004848
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00006650 File Offset: 0x00004850
		public string ImagePath { get; set; } = string.Empty;

		// Token: 0x060006B2 RID: 1714 RVA: 0x00026148 File Offset: 0x00024348
		internal void DeleteFile()
		{
			try
			{
				File.Delete(this.ImagePath);
			}
			catch (Exception ex)
			{
				Logger.Error("Couldn't delete AppRecommendation file: " + this.ImagePath);
				Logger.Error(ex.ToString());
			}
		}
	}
}
