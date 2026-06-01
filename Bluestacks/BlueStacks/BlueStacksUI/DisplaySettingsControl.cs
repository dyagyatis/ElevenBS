using System;
using System.Windows;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000123 RID: 291
	public class DisplaySettingsControl : DisplaySettingsBase
	{
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00009700 File Offset: 0x00007900
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x00009708 File Offset: 0x00007908
		public MainWindow ParentWindow { get; private set; }

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00009711 File Offset: 0x00007911
		public DisplaySettingsControl(MainWindow window)
			: base(window, (window != null) ? window.mVmName : null, "")
		{
			this.ParentWindow = window;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00041FA0 File Offset: 0x000401A0
		protected override void Save(object param)
		{
			if (FeatureManager.Instance.IsCustomUIForDMM)
			{
				base.SaveDisplaySetting();
				BlueStacksUIUtils.CloseContainerWindow(this);
				this.ParentWindow.Close();
				return;
			}
			if (base.IsDirty())
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				customMessageWindow.Owner = this.ParentWindow;
				customMessageWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
				customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_RESTART_BLUESTACKS", "");
				customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_RESTART_BLUESTACKS_MESSAGE", "");
				customMessageWindow.AddButton(ButtonColors.Blue, "STRING_RESTART_NOW", delegate(object o, EventArgs e)
				{
					base.SaveDisplaySetting();
					if (BlueStacksUIUtils.DictWindows.Count == 1)
					{
						App.defaultResolution = new Fraction((long)RegistryManager.Instance.Guest[Strings.CurrentDefaultVmName].GuestWidth, (long)RegistryManager.Instance.Guest[Strings.CurrentDefaultVmName].GuestHeight);
						PromotionManager.ReloadPromotionsAsync();
					}
					BlueStacksUIUtils.CloseContainerWindow(this);
					BlueStacksUIUtils.RestartInstance(base.VmName);
				}, null, false, null);
				customMessageWindow.AddButton(ButtonColors.White, "STRING_DISCARD_CHANGES", delegate(object o, EventArgs e)
				{
					base.DiscardCurrentChangingModel();
				}, null, false, null);
				customMessageWindow.ShowDialog();
			}
		}
	}
}
