using System;
using System.IO;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000AD RID: 173
	[Serializable]
	public class BootPromotion
	{
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x000068AE File Offset: 0x00004AAE
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x000068B6 File Offset: 0x00004AB6
		public int Order { get; set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x000068BF File Offset: 0x00004ABF
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x000068C7 File Offset: 0x00004AC7
		public SerializableDictionary<string, string> ExtraPayload { get; set; } = new SerializableDictionary<string, string>();

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x000068D0 File Offset: 0x00004AD0
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x000068D8 File Offset: 0x00004AD8
		public string Id { get; set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x000068E1 File Offset: 0x00004AE1
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x000068E9 File Offset: 0x00004AE9
		public string ButtonText { get; set; } = string.Empty;

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x000068F2 File Offset: 0x00004AF2
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x000068FA File Offset: 0x00004AFA
		public string ImagePath { get; set; } = string.Empty;

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00006903 File Offset: 0x00004B03
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0000690B File Offset: 0x00004B0B
		public string ImageUrl { get; set; } = string.Empty;

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x00006914 File Offset: 0x00004B14
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0000691C File Offset: 0x00004B1C
		public string ThemeEnabled { get; set; } = string.Empty;

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x00006925 File Offset: 0x00004B25
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0000692D File Offset: 0x00004B2D
		public string ThemeName { get; set; } = string.Empty;

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x00006936 File Offset: 0x00004B36
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0000693E File Offset: 0x00004B3E
		public string PromoBtnClickStatusText { get; set; } = string.Empty;

		// Token: 0x060006FE RID: 1790 RVA: 0x000270BC File Offset: 0x000252BC
		internal void DeleteFile()
		{
			try
			{
				File.Delete(this.ImagePath);
			}
			catch (Exception ex)
			{
				Logger.Error("Couldn't delete bootpromo file: " + this.ImagePath);
				Logger.Error(ex.ToString());
			}
		}
	}
}
