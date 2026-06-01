using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000092 RID: 146
	public class HelpArticle
	{
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00006231 File Offset: 0x00004431
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x00006239 File Offset: 0x00004439
		[JsonProperty(PropertyName = "gamepad", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public HelpArticleInfo Gamepad { get; set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00006242 File Offset: 0x00004442
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x0000624A File Offset: 0x0000444A
		[JsonProperty(PropertyName = "moba", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public HelpArticleInfo Moba { get; set; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00006253 File Offset: 0x00004453
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x0000625B File Offset: 0x0000445B
		[JsonProperty(PropertyName = "pan", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public HelpArticleInfo Pan { get; set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00006264 File Offset: 0x00004464
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x0000626C File Offset: 0x0000446C
		[JsonProperty(PropertyName = "special", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public HelpArticleInfo Special { get; set; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00006275 File Offset: 0x00004475
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x0000627D File Offset: 0x0000447D
		[JsonProperty(PropertyName = "default", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public HelpArticleInfo Default { get; set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00006286 File Offset: 0x00004486
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x0000628E File Offset: 0x0000448E
		[JsonProperty(PropertyName = "package")]
		public string Package { get; set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00006297 File Offset: 0x00004497
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x0000629F File Offset: 0x0000449F
		[JsonProperty(PropertyName = "schemespecific")]
		public Dictionary<string, HelpArticleInfo> SchemeSpecific { get; set; } = new Dictionary<string, HelpArticleInfo>();

		// Token: 0x170001F4 RID: 500
		public object this[string propertyName]
		{
			get
			{
				PropertyInfo property = typeof(HelpArticle).GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				if (property == null)
				{
					return null;
				}
				return property.GetValue(this, null);
			}
		}
	}
}
