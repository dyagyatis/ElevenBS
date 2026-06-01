using System;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001B8 RID: 440
	public sealed class Opt : GetOpt
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x0000C865 File Offset: 0x0000AA65
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x0000C86D File Offset: 0x0000AA6D
		public string vmname { get; set; } = "Android";

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x0000C876 File Offset: 0x0000AA76
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x0000C87E File Offset: 0x0000AA7E
		public bool h { get; set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x0000C887 File Offset: 0x0000AA87
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x0000C88F File Offset: 0x0000AA8F
		public bool mergeCfg { get; set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x0000C898 File Offset: 0x0000AA98
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
		public bool isForceInstall { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0000C8A9 File Offset: 0x0000AAA9
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x0000C8B1 File Offset: 0x0000AAB1
		public string newPDPath { get; set; } = string.Empty;

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x0000C8BA File Offset: 0x0000AABA
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x0000C8C2 File Offset: 0x0000AAC2
		public bool isUpgradeFromImap13 { get; set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0000C8CB File Offset: 0x0000AACB
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x0000C8D3 File Offset: 0x0000AAD3
		public bool force { get; set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x0000C8DC File Offset: 0x0000AADC
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		public bool launchedFromSysTray { get; set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0000C8ED File Offset: 0x0000AAED
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x0000C8F5 File Offset: 0x0000AAF5
		public string Json
		{
			get
			{
				return this.json;
			}
			set
			{
				this.json = Uri.UnescapeDataString(value);
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0000C903 File Offset: 0x0000AB03
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x0000C90B File Offset: 0x0000AB0B
		public bool hiddenBootMode { get; set; }

		// Token: 0x06001187 RID: 4487 RVA: 0x0000C914 File Offset: 0x0000AB14
		private Opt()
		{
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x0006E268 File Offset: 0x0006C468
		public static Opt Instance
		{
			get
			{
				if (Opt.instance == null)
				{
					object obj = Opt.syncRoot;
					lock (obj)
					{
						if (Opt.instance == null)
						{
							Opt.instance = new Opt();
						}
					}
				}
				return Opt.instance;
			}
		}

		// Token: 0x04000B7B RID: 2939
		private static volatile Opt instance;

		// Token: 0x04000B7C RID: 2940
		private static object syncRoot = new object();

		// Token: 0x04000B85 RID: 2949
		private string json = "";
	}
}
