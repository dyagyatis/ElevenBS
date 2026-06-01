using System;
using System.IO;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000A1 RID: 161
	public class SearchRecommendation
	{
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x000066BB File Offset: 0x000048BB
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x000066C3 File Offset: 0x000048C3
		public SerializableDictionary<string, string> ExtraPayload { get; set; } = new SerializableDictionary<string, string>();

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x000066CC File Offset: 0x000048CC
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x000066D4 File Offset: 0x000048D4
		public string IconId { get; set; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x000066DD File Offset: 0x000048DD
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x000066E5 File Offset: 0x000048E5
		public string ImagePath { get; set; } = string.Empty;

		// Token: 0x060006C0 RID: 1728 RVA: 0x00026194 File Offset: 0x00024394
		internal void DeleteFile()
		{
			try
			{
				File.Delete(this.ImagePath);
			}
			catch (Exception ex)
			{
				Logger.Error("Couldn't delete SearchRecommendation file: " + this.ImagePath);
				Logger.Error(ex.ToString());
			}
		}
	}
}
