using System;
using System.IO;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000093 RID: 147
	public class VideoThumbnailInfo
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x000062DC File Offset: 0x000044DC
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x000062E4 File Offset: 0x000044E4
		[JsonProperty(PropertyName = "thumbnail_id")]
		public string ThumbnailId { get; set; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x000062ED File Offset: 0x000044ED
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x000062F5 File Offset: 0x000044F5
		[JsonProperty(PropertyName = "thumbnail_url")]
		public string ThumbnailUrl { get; set; }

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x000062FE File Offset: 0x000044FE
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x00006306 File Offset: 0x00004506
		[JsonProperty(PropertyName = "type", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public GuidanceVideoType ThumbnailType { get; set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0000630F File Offset: 0x0000450F
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x00006317 File Offset: 0x00004517
		public string ImagePath { get; set; } = string.Empty;

		// Token: 0x06000652 RID: 1618 RVA: 0x00024904 File Offset: 0x00022B04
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
