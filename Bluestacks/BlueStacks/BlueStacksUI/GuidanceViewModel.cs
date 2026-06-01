using System;
using System.Collections.ObjectModel;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200006D RID: 109
	[Serializable]
	public class GuidanceViewModel : ViewModelBase
	{
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0000594A File Offset: 0x00003B4A
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00005952 File Offset: 0x00003B52
		public Type PropertyType { get; set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0000595B File Offset: 0x00003B5B
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00005963 File Offset: 0x00003B63
		public ObservableCollection<string> GuidanceTexts
		{
			get
			{
				return this.mGuidanceTexts;
			}
			set
			{
				base.SetProperty<ObservableCollection<string>>(ref this.mGuidanceTexts, value, null);
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00005974 File Offset: 0x00003B74
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x0000597C File Offset: 0x00003B7C
		public ObservableCollection<string> GuidanceKeys
		{
			get
			{
				return this.mGuidanceKeys;
			}
			set
			{
				base.SetProperty<ObservableCollection<string>>(ref this.mGuidanceKeys, value, null);
			}
		}

		// Token: 0x040002BE RID: 702
		private ObservableCollection<string> mGuidanceTexts = new ObservableCollection<string>();

		// Token: 0x040002BF RID: 703
		private ObservableCollection<string> mGuidanceKeys = new ObservableCollection<string>();
	}
}
