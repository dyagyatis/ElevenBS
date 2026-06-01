using System;
using System.Collections.ObjectModel;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000066 RID: 102
	[Serializable]
	public abstract class GuidanceEditModel : ViewModelBase
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x000054EC File Offset: 0x000036EC
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x000054F4 File Offset: 0x000036F4
		public string GuidanceText
		{
			get
			{
				return this.mGuidanceText;
			}
			set
			{
				base.SetProperty<string>(ref this.mGuidanceText, value, null);
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00005505 File Offset: 0x00003705
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x0000550D File Offset: 0x0000370D
		public bool IsEnabled
		{
			get
			{
				return this.mIsEnabled;
			}
			set
			{
				base.SetProperty<bool>(ref this.mIsEnabled, value, null);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0000551E File Offset: 0x0000371E
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00005526 File Offset: 0x00003726
		public string OriginalGuidanceKey
		{
			get
			{
				return this.mOriginalGuidanceKey;
			}
			set
			{
				this.mOriginalGuidanceKey = value;
				this.GuidanceKey = this.mOriginalGuidanceKey;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000553B File Offset: 0x0000373B
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x00005543 File Offset: 0x00003743
		public string GuidanceKey
		{
			get
			{
				return this.mGuidanceKey;
			}
			set
			{
				base.SetProperty<string>(ref this.mGuidanceKey, value, null);
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00005554 File Offset: 0x00003754
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x0000555C File Offset: 0x0000375C
		public Type PropertyType
		{
			get
			{
				return this.mPropertyType;
			}
			set
			{
				base.SetProperty<Type>(ref this.mPropertyType, value, null);
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0000556D File Offset: 0x0000376D
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00005575 File Offset: 0x00003775
		public KeyActionType ActionType
		{
			get
			{
				return this.mActionType;
			}
			set
			{
				base.SetProperty<KeyActionType>(ref this.mActionType, value, null);
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00005586 File Offset: 0x00003786
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0000558E File Offset: 0x0000378E
		public ObservableCollection<IMActionItem> IMActionItems
		{
			get
			{
				return this.mIMActionItems;
			}
			set
			{
				base.SetProperty<ObservableCollection<IMActionItem>>(ref this.mIMActionItems, value, null);
			}
		}

		// Token: 0x040002A3 RID: 675
		private string mGuidanceText;

		// Token: 0x040002A4 RID: 676
		private bool mIsEnabled = true;

		// Token: 0x040002A5 RID: 677
		private string mOriginalGuidanceKey;

		// Token: 0x040002A6 RID: 678
		private string mGuidanceKey;

		// Token: 0x040002A7 RID: 679
		private Type mPropertyType;

		// Token: 0x040002A8 RID: 680
		private KeyActionType mActionType;

		// Token: 0x040002A9 RID: 681
		private ObservableCollection<IMActionItem> mIMActionItems = new ObservableCollection<IMActionItem>();
	}
}
