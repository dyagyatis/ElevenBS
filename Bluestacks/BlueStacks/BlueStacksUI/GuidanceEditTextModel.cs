using System;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000067 RID: 103
	[Serializable]
	public class GuidanceEditTextModel : GuidanceEditModel
	{
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x000055B9 File Offset: 0x000037B9
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x000055C1 File Offset: 0x000037C1
		public TextValidityOptions TextValidityOption
		{
			get
			{
				return this.mTextValidityOption;
			}
			set
			{
				base.SetProperty<TextValidityOptions>(ref this.mTextValidityOption, value, null);
			}
		}

		// Token: 0x040002AA RID: 682
		private TextValidityOptions mTextValidityOption = TextValidityOptions.Success;
	}
}
