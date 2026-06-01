using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200012A RID: 298
	public partial class SpeedUpBlueStacks : UserControl
	{
		// Token: 0x06000BF9 RID: 3065 RVA: 0x00009A41 File Offset: 0x00007C41
		public SpeedUpBlueStacks()
		{
			this.InitializeComponent();
			this.SetUrl();
			this.SetContent();
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00042AA0 File Offset: 0x00040CA0
		private void SetUrl()
		{
			if (FeatureManager.Instance.IsCustomUIForDMM)
			{
				this.mEnableVt.mHyperLink.NavigateUri = new Uri("http://help.dmm.com/-/detail/=/qid=45997/");
				this.mUpgradeComputer.mHyperLink.NavigateUri = new Uri("http://help.dmm.com/-/detail/=/qid=45997/");
				this.mConfigureAntivirus.mHyperLink.NavigateUri = new Uri("http://help.dmm.com/-/detail/=/qid=45997/");
				this.mDiasbleHyperV.mHyperLink.NavigateUri = new Uri("http://help.dmm.com/-/detail/=/qid=45997/");
				this.mPowerPlan.mHyperLink.NavigateUri = new Uri("http://help.dmm.com/-/detail/=/qid=45997/");
				return;
			}
			string text = WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				WebHelper.GetServerHost(),
				"help_articles"
			})) + "&article=";
			this.mEnableVt.mHyperLink.NavigateUri = new Uri(text + "enable_virtualization");
			this.mUpgradeComputer.mHyperLink.NavigateUri = new Uri(text + "bs3_nougat_min_requirements");
			this.mConfigureAntivirus.mHyperLink.NavigateUri = new Uri(text + "disable_antivirus");
			this.mDiasbleHyperV.mHyperLink.NavigateUri = new Uri(text + "disable_hypervisor");
			this.mPowerPlan.mHyperLink.NavigateUri = new Uri(text + "change_powerplan");
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00042C14 File Offset: 0x00040E14
		private void SetContent()
		{
			BlueStacksUIBinding.Bind(this.mEnableVt.mTitleText, "STRING_ENABLE_VIRT", "");
			BlueStacksUIBinding.Bind(this.mEnableVt.mBodyText, "STRING_ENABLE_VIRT_BODY", "");
			this.mEnableVt.mHyperLink.Inlines.Clear();
			this.mEnableVt.mHyperLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_ENABLE_VIRT_HYPERLINK", ""));
			this.mEnableVt.mImage.ImageName = "virtualization";
			BlueStacksUIBinding.Bind(this.mDiasbleHyperV.mTitleText, "STRING_DISABLE_HYPERV", "");
			BlueStacksUIBinding.Bind(this.mDiasbleHyperV.mBodyText, "STRING_DISABLE_HYPERV_BODY", "");
			this.mDiasbleHyperV.mHyperLink.Inlines.Clear();
			this.mDiasbleHyperV.mHyperLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_DISABLE_HYPERV_HYPERLINK", ""));
			this.mDiasbleHyperV.mImage.ImageName = "hypervisor";
			BlueStacksUIBinding.Bind(this.mConfigureAntivirus.mTitleText, "STRING_CONFIGURE_ANTIVIRUS", "");
			BlueStacksUIBinding.Bind(this.mConfigureAntivirus.mBodyText, "STRING_CONFIGURE_ANTIVIRUS_BODY", "");
			this.mConfigureAntivirus.mHyperLink.Inlines.Clear();
			this.mConfigureAntivirus.mHyperLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_CONFIGURE_ANTIVIRUS_HYPERLINK", ""));
			this.mConfigureAntivirus.mImage.ImageName = "antivirus";
			BlueStacksUIBinding.Bind(this.mPowerPlan.mTitleText, "STRING_POWER_PLAN", "");
			BlueStacksUIBinding.Bind(this.mPowerPlan.mBodyText, "STRING_POWER_PLAN_BODY", "");
			this.mPowerPlan.mHyperLink.Inlines.Clear();
			this.mPowerPlan.mHyperLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_POWER_PLAN_HYPERLINK", ""));
			this.mPowerPlan.mImage.ImageName = "powerplan";
			BlueStacksUIBinding.Bind(this.mUpgradeComputer.mTitleText, "STRING_UPGRADE_SYSTEM", "");
			BlueStacksUIBinding.Bind(this.mUpgradeComputer.mBodyText, "STRING_UPGRADE_SYSTEM_BODY", "");
			this.mUpgradeComputer.mHyperLink.Inlines.Clear();
			this.mUpgradeComputer.mHyperLink.Inlines.Add(LocaleStrings.GetLocalizedString("STRING_UPGRADE_SYSTEM_HYPERLINK", ""));
			this.mUpgradeComputer.mImage.ImageName = "upgrade";
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00009A5B File Offset: 0x00007C5B
		private void CloseBtn_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Logger.Info("Clicked close button speedUpBluestacks");
			BlueStacksUIUtils.CloseContainerWindow(this);
		}
	}
}
