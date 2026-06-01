using System;
using System.Collections.ObjectModel;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000060 RID: 96
	[Serializable]
	public class GuidanceCategoryEditModel : ViewModelBase
	{
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00005300 File Offset: 0x00003500
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00005308 File Offset: 0x00003508
		public ObservableCollection<GuidanceEditModel> GuidanceEditModels
		{
			get
			{
				return this.mGuidanceEditModels;
			}
			set
			{
				base.SetProperty<ObservableCollection<GuidanceEditModel>>(ref this.mGuidanceEditModels, value, null);
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00005319 File Offset: 0x00003519
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00005321 File Offset: 0x00003521
		public string Category
		{
			get
			{
				return this.mCategory;
			}
			set
			{
				base.SetProperty<string>(ref this.mCategory, value, null);
			}
		}

		// Token: 0x04000291 RID: 657
		private ObservableCollection<GuidanceEditModel> mGuidanceEditModels = new ObservableCollection<GuidanceEditModel>();

		// Token: 0x04000292 RID: 658
		private string mCategory;
	}
}
