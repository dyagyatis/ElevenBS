using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000078 RID: 120
	public partial class MOBASkillSettingsPopup : CustomPopUp
	{
		// Token: 0x060005C3 RID: 1475 RVA: 0x00005DCA File Offset: 0x00003FCA
		public MOBASkillSettingsPopup(CanvasElement canvasElement)
		{
			this.mCanvasElement = canvasElement;
			this.InitializeComponent();
			CanvasElement canvasElement2 = this.mCanvasElement;
			base.PlacementTarget = ((canvasElement2 != null) ? canvasElement2.mSkillImage : null);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000215B4 File Offset: 0x0001F7B4
		private void MobaSkillsRadioButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			this.mCanvasElement.MOBASkillSettingsMoreInfoPopup.IsOpen = false;
			this.mCanvasElement.MOBAOtherSettingsMoreInfoPopup.IsOpen = false;
			CustomRadioButton customRadioButton = sender as CustomRadioButton;
			customRadioButton.IsChecked = new bool?(true);
			KeymapCanvasWindow.sIsDirty = true;
			string name = customRadioButton.Name;
			string text;
			if (name != null)
			{
				if (name == "mManualSkill")
				{
					this.mCanvasElement.AssignMobaSkill(false, false);
					text = "ManualSkill";
					goto IL_00C4;
				}
				if (name == "mAutoSkill")
				{
					this.mCanvasElement.AssignMobaSkill(true, false);
					text = "AutoSkill";
					goto IL_00C4;
				}
				if (name == "mQuickSkill")
				{
					this.mCanvasElement.AssignMobaSkill(true, true);
					text = "QuickSkill";
					goto IL_00C4;
				}
			}
			this.mCanvasElement.AssignMobaSkill(true, true);
			text = "QuickSkill";
			IL_00C4:
			this.mCanvasElement.SendMOBAStats("moba_skill_changed", text);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00005DF7 File Offset: 0x00003FF7
		private void MOBASkillSettingsPopup_Opened(object sender, EventArgs e)
		{
			this.mCanvasElement.mSkillImage.IsEnabled = false;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00005E0A File Offset: 0x0000400A
		private void MOBASkillSettingsPopup_Closed(object sender, EventArgs e)
		{
			this.mCanvasElement.mSkillImage.IsEnabled = true;
			this.mCanvasElement.MOBAOtherSettingsMoreInfoPopup.IsOpen = false;
			this.mCanvasElement.MOBASkillSettingsMoreInfoPopup.IsOpen = false;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00005E3F File Offset: 0x0000403F
		private void HelpIcon_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mCanvasElement.MOBAOtherSettingsMoreInfoPopup.IsOpen = false;
			this.mCanvasElement.MOBASkillSettingsMoreInfoPopup.IsOpen = true;
			this.mCanvasElement.MOBASkillSettingsMoreInfoPopup.StaysOpen = true;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00005E74 File Offset: 0x00004074
		private void OtherSettingsHelpIcon_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mCanvasElement.MOBASkillSettingsMoreInfoPopup.IsOpen = false;
			this.mCanvasElement.MOBAOtherSettingsMoreInfoPopup.IsOpen = true;
			this.mCanvasElement.MOBAOtherSettingsMoreInfoPopup.StaysOpen = true;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00005EA9 File Offset: 0x000040A9
		private void StopMovementCheckbox_Checked(object sender, RoutedEventArgs e)
		{
			this.SetStopMobaDpadValue(true);
			this.mCanvasElement.SendMOBAStats("stop_moba_dpad_checked", "");
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00021698 File Offset: 0x0001F898
		private void SetStopMobaDpadValue(bool isChecked)
		{
			this.mCanvasElement.MOBASkillSettingsMoreInfoPopup.IsOpen = false;
			this.mCanvasElement.MOBAOtherSettingsMoreInfoPopup.IsOpen = false;
			KMManager.CheckAndCreateNewScheme();
			this.mStopMovementCheckbox.IsChecked = new bool?(isChecked);
			if (this.mCanvasElement.ListActionItem.First<IMAction>().Type == KeyActionType.MOBASkill)
			{
				((MOBASkill)this.mCanvasElement.ListActionItem.First<IMAction>()).StopMOBADpad = isChecked;
			}
			KeymapCanvasWindow.sIsDirty = true;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00005EC7 File Offset: 0x000040C7
		private void StopMovementCheckbox_Unchecked(object sender, RoutedEventArgs e)
		{
			this.SetStopMobaDpadValue(false);
			this.mCanvasElement.SendMOBAStats("stop_moba_dpad_unchecked", "");
		}

		// Token: 0x0400030A RID: 778
		private CanvasElement mCanvasElement;
	}
}
