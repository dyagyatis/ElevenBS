using System;
using System.Collections.ObjectModel;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000061 RID: 97
	[Serializable]
	public class GuidanceCategoryViewModel : ViewModelBase
	{
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00005345 File Offset: 0x00003545
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0000534D File Offset: 0x0000354D
		public ObservableCollection<GuidanceViewModel> GuidanceViewModels
		{
			get
			{
				return this.sGuidanceViewModels;
			}
			set
			{
				base.SetProperty<ObservableCollection<GuidanceViewModel>>(ref this.sGuidanceViewModels, value, null);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0000535E File Offset: 0x0000355E
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x00005366 File Offset: 0x00003566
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

		// Token: 0x04000293 RID: 659
		private ObservableCollection<GuidanceViewModel> sGuidanceViewModels = new ObservableCollection<GuidanceViewModel>();

		// Token: 0x04000294 RID: 660
		private string mCategory;
	}
}
