using System;
using System.Collections.Generic;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001D9 RID: 473
	internal class BlueStacksUpdateData
	{
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x0000D577 File Offset: 0x0000B777
		// (set) Token: 0x0600129B RID: 4763 RVA: 0x0000D57F File Offset: 0x0000B77F
		public string ClientVersion { get; set; } = "";

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x0000D588 File Offset: 0x0000B788
		// (set) Token: 0x0600129D RID: 4765 RVA: 0x0000D590 File Offset: 0x0000B790
		public string EngineVersion { get; set; } = "";

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x0000D599 File Offset: 0x0000B799
		// (set) Token: 0x0600129F RID: 4767 RVA: 0x0000D5A1 File Offset: 0x0000B7A1
		public bool IsFullInstaller { get; set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060012A0 RID: 4768 RVA: 0x0000D5AA File Offset: 0x0000B7AA
		// (set) Token: 0x060012A1 RID: 4769 RVA: 0x0000D5B2 File Offset: 0x0000B7B2
		public string Md5 { get; set; } = "";

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x0000D5BB File Offset: 0x0000B7BB
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x0000D5C3 File Offset: 0x0000B7C3
		public string UpdateType { get; set; } = "";

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x0000D5CC File Offset: 0x0000B7CC
		// (set) Token: 0x060012A5 RID: 4773 RVA: 0x0000D5D4 File Offset: 0x0000B7D4
		public string DownloadUrl { get; set; } = "";

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x0000D5DD File Offset: 0x0000B7DD
		// (set) Token: 0x060012A7 RID: 4775 RVA: 0x0000D5E5 File Offset: 0x0000B7E5
		public List<string> UpdateDescrption { get; set; } = new List<string>();

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x0000D5EE File Offset: 0x0000B7EE
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x0000D5F6 File Offset: 0x0000B7F6
		public bool IsUpdateAvailble { get; set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x0000D5FF File Offset: 0x0000B7FF
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x0000D607 File Offset: 0x0000B807
		public string UpdateDownloadLocation { get; set; } = "";

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x0000D610 File Offset: 0x0000B810
		// (set) Token: 0x060012AD RID: 4781 RVA: 0x0000D618 File Offset: 0x0000B818
		public string DetailedChangeLogsUrl { get; set; } = "";

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x0000D621 File Offset: 0x0000B821
		// (set) Token: 0x060012AF RID: 4783 RVA: 0x0000D629 File Offset: 0x0000B829
		public bool IsTryAgain { get; set; }
	}
}
