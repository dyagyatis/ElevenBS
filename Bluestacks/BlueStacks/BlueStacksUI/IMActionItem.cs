using System;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000069 RID: 105
	[Serializable]
	public class IMActionItem : ViewModelBase
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x000055E9 File Offset: 0x000037E9
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x000055F1 File Offset: 0x000037F1
		public string ActionItem
		{
			get
			{
				return this.mActionItem;
			}
			set
			{
				base.SetProperty<string>(ref this.mActionItem, value, null);
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00005602 File Offset: 0x00003802
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0000560A File Offset: 0x0000380A
		public IMAction IMAction
		{
			get
			{
				return this.mIMAction;
			}
			set
			{
				base.SetProperty<IMAction>(ref this.mIMAction, value, null);
			}
		}

		// Token: 0x040002AB RID: 683
		private string mActionItem;

		// Token: 0x040002AC RID: 684
		private IMAction mIMAction;
	}
}
