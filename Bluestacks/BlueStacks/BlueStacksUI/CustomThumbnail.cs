using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000091 RID: 145
	public class CustomThumbnail
	{
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00006197 File Offset: 0x00004397
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0000619F File Offset: 0x0000439F
		[JsonProperty(PropertyName = "pan", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public VideoThumbnailInfo Pan { get; set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x000061A8 File Offset: 0x000043A8
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x000061B0 File Offset: 0x000043B0
		[JsonProperty(PropertyName = "moba", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public VideoThumbnailInfo Moba { get; set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x000061B9 File Offset: 0x000043B9
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x000061C1 File Offset: 0x000043C1
		[JsonProperty(PropertyName = "gamepad", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public VideoThumbnailInfo Gamepad { get; set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x000061CA File Offset: 0x000043CA
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x000061D2 File Offset: 0x000043D2
		[JsonProperty(PropertyName = "special", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public VideoThumbnailInfo Special { get; set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x000061DB File Offset: 0x000043DB
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x000061E3 File Offset: 0x000043E3
		[JsonProperty(PropertyName = "package")]
		public string Package { get; set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x000061EC File Offset: 0x000043EC
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x000061F4 File Offset: 0x000043F4
		[JsonProperty(PropertyName = "schemespecific")]
		public Dictionary<string, VideoThumbnailInfo> SchemeSpecific { get; set; } = new Dictionary<string, VideoThumbnailInfo>();

		// Token: 0x170001EC RID: 492
		public object this[string propertyName]
		{
			get
			{
				PropertyInfo property = typeof(CustomThumbnail).GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				if (property == null)
				{
					return null;
				}
				return property.GetValue(this, null);
			}
		}
	}
}
