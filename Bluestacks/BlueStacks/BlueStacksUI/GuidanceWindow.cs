using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200013D RID: 317
	public partial class GuidanceWindow : CustomWindow
	{
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0000A138 File Offset: 0x00008338
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x0000A140 File Offset: 0x00008340
		private bool IsVideoTutorialAvailable { get; set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0000A149 File Offset: 0x00008349
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x00047A04 File Offset: 0x00045C04
		public bool IsViewState
		{
			get
			{
				return this.isViewState;
			}
			set
			{
				this.isViewState = value;
				this.mSchemesComboBox.IsEnabled = this.isViewState;
				if (this.isViewState)
				{
					this.mEditKeysGrid.Visibility = Visibility.Collapsed;
					this.mControlsTab.Visibility = Visibility.Visible;
					this.mSchemeTextBlock.Visibility = Visibility.Visible;
					this.mSchemesComboBox.Visibility = Visibility.Visible;
					return;
				}
				this.mEditKeysGrid.Visibility = Visibility.Visible;
				this.mControlsTab.Visibility = Visibility.Collapsed;
				this.mSchemeTextBlock.Visibility = Visibility.Collapsed;
				this.mSchemesComboBox.Visibility = Visibility.Collapsed;
				this.mVideoBorder.Visibility = Visibility.Collapsed;
				this.mReadArticlePanel.Visibility = Visibility.Collapsed;
				this.mHowToPlayGrid.Visibility = Visibility.Collapsed;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0000A151 File Offset: 0x00008351
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x0000A158 File Offset: 0x00008358
		public static bool sIsDirty
		{
			get
			{
				return GuidanceWindow.IsDirty;
			}
			set
			{
				GuidanceWindow.IsDirty = value;
			}
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00047AB8 File Offset: 0x00045CB8
		internal GuidanceWindow(MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			base.Owner = window;
			base.IsShowGLWindow = true;
			this.mIsOnboardingPopupToBeShownOnGuidanceClose = false;
			this.ShowWithParentWindow = true;
			if (window.WindowState != WindowState.Normal)
			{
				window.RestoreWindows(false);
			}
			KMManager.CloseWindows();
			this.ResizeGuidanceWindow();
			this.mGuidanceHasBeenMoved = false;
			this.ResetGuidanceTab();
			this.Init();
			GuidanceWindow.HideOnNextLaunch(false);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0000A160 File Offset: 0x00008360
		internal void Init()
		{
			this.FillProfileComboBox();
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00047B84 File Offset: 0x00045D84
		internal void InitUI()
		{
			GuidanceWindow.IsDirty = false;
			this.mGuidanceData.Clear();
			foreach (IMAction imaction in this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls)
			{
				if (imaction.Type == KeyActionType.Pan)
				{
					this.lstPanTags.Add(this.ParentWindow.SelectedConfig.SelectedControlScheme.Name);
				}
				else if (imaction.Type == KeyActionType.MOBADpad)
				{
					this.lstMOBATags.Add(this.ParentWindow.SelectedConfig.SelectedControlScheme.Name);
				}
				string text = string.Empty;
				if (this.ParentWindow.SelectedConfig.SelectedControlScheme.IsCategoryVisible)
				{
					text = (string.Equals(imaction.GuidanceCategory.Trim(), "MISC", StringComparison.InvariantCulture) ? LocaleStrings.GetLocalizedString("STRING_" + imaction.GuidanceCategory.Trim(), "") : this.ParentWindow.SelectedConfig.GetUIString(imaction.GuidanceCategory.Trim()));
				}
				Dictionary<string, string> dictionary = imaction.Guidance.DeepCopy<Dictionary<string, string>>();
				if (imaction.Type == KeyActionType.Dpad)
				{
					dictionary.Clear();
					foreach (object obj in Enum.GetValues(typeof(DPadControls)))
					{
						DPadControls dpadControls = (DPadControls)obj;
						if (imaction.Guidance.ContainsKey(dpadControls.ToString()))
						{
							dictionary.Add(dpadControls.ToString(), imaction.Guidance[dpadControls.ToString()]);
						}
					}
				}
				foreach (KeyValuePair<string, string> keyValuePair in dictionary)
				{
					string text2 = string.Empty;
					MOBASkill mobaskill = imaction as MOBASkill;
					if (mobaskill != null && keyValuePair.Key.Contains("KeyActivate"))
					{
						text2 = GuidanceWindow.AppendMOBASkillModeInGuidance(mobaskill);
					}
					bool flag = keyValuePair.Key.Contains("Gamepad", StringComparison.InvariantCultureIgnoreCase);
					if (!flag && IMAction.DictPropertyInfo[imaction.Type].ContainsKey(keyValuePair.Key))
					{
						this.mGuidanceData.AddGuidance(false, text, this.ParentWindow.SelectedConfig.GetUIString(imaction.Guidance[keyValuePair.Key]) + text2, imaction[keyValuePair.Key].ToString(), keyValuePair.Key, imaction);
					}
					string text3 = (flag ? keyValuePair.Key : (keyValuePair.Key + "_alt1"));
					if (IMAction.DictPropertyInfo[imaction.Type].ContainsKey(text3))
					{
						this.mGuidanceData.AddGuidance(true, text, this.ParentWindow.SelectedConfig.GetUIString(imaction.Guidance[keyValuePair.Key]) + text2, imaction[text3].ToString(), text3, imaction);
					}
				}
			}
			this.mGamepadIcon.Visibility = ((this.mGuidanceData.GamepadViewGuidance.Count > 0) ? Visibility.Visible : Visibility.Collapsed);
			this.mGuidanceData.SaveOriginalData();
			if (this.mGuidanceData.GamepadViewGuidance.Count > 0 || this.mGuidanceData.KeymapViewGuidance.Count > 0)
			{
				this.mKeyboardIcon.Visibility = Visibility.Visible;
				this.separator.Visibility = Visibility.Visible;
				this.noGameGuidePanel.Visibility = Visibility.Collapsed;
				this.AddVideoElementInUI();
			}
			else
			{
				this.mKeyboardIcon.Visibility = Visibility.Collapsed;
				this.separator.Visibility = Visibility.Collapsed;
				this.noGameGuidePanel.Visibility = Visibility.Visible;
			}
			this.ShowGuidance();
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00047FB0 File Offset: 0x000461B0
		private static string AppendMOBASkillModeInGuidance(MOBASkill mobaSkill)
		{
			string text = string.Empty;
			if (!mobaSkill.AdvancedMode && !mobaSkill.AutocastEnabled)
			{
				text = string.Format(CultureInfo.InvariantCulture, " (" + LocaleStrings.GetLocalizedString("STRING_MANUAL_MODE", "") + ")", new object[0]);
			}
			else if (mobaSkill.AdvancedMode && !mobaSkill.AutocastEnabled)
			{
				text = string.Format(CultureInfo.InvariantCulture, " (" + LocaleStrings.GetLocalizedString("STRING_AUTOCAST", "") + ")", new object[0]);
			}
			else if (mobaSkill.AdvancedMode && mobaSkill.AutocastEnabled)
			{
				text = string.Format(CultureInfo.InvariantCulture, " (" + LocaleStrings.GetLocalizedString("STRING_QUICK_CAST", "") + ")", new object[0]);
			}
			return text;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00048088 File Offset: 0x00046288
		private void ResetGuidanceTab()
		{
			this.mIsGamePadTabSelected = false;
			this.mGamepadIconImage.ImageName = "guidance_gamepad";
			BlueStacksUIBinding.BindColor(this.mGamepadIconSeparator, Panel.BackgroundProperty, "HorizontalSeparator");
			this.mKeyboardIconImage.ImageName = "guidance_controls_hover";
			BlueStacksUIBinding.BindColor(this.mKeyboardIconSeparator, Panel.BackgroundProperty, "SettingsWindowTabMenuItemUnderline");
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00046220 File Offset: 0x00044420
		private int CompareSchemesAlphabetically(IMControlScheme x, IMControlScheme y)
		{
			string text = x.Name.ToLower(CultureInfo.InvariantCulture).Trim();
			string text2 = y.Name.ToLower(CultureInfo.InvariantCulture).Trim();
			if (text.Contains(text2))
			{
				return 1;
			}
			if (text2.Contains(text))
			{
				return -1;
			}
			if (string.CompareOrdinal(text, text2) < 0)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x000480E8 File Offset: 0x000462E8
		internal void OrderingControlSchemes()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			this.ParentWindow.SelectedConfig.ControlSchemes.Sort(new Comparison<IMControlScheme>(this.CompareSchemesAlphabetically));
			foreach (IMControlScheme imcontrolScheme in new List<IMControlScheme>(this.ParentWindow.SelectedConfig.ControlSchemes))
			{
				if (imcontrolScheme.BuiltIn)
				{
					if (imcontrolScheme.IsBookMarked)
					{
						this.ParentWindow.SelectedConfig.ControlSchemes.Remove(imcontrolScheme);
						this.ParentWindow.SelectedConfig.ControlSchemes.Insert(num3, imcontrolScheme);
						num3++;
						num2++;
						num++;
					}
					else
					{
						this.ParentWindow.SelectedConfig.ControlSchemes.Remove(imcontrolScheme);
						this.ParentWindow.SelectedConfig.ControlSchemes.Insert(num2, imcontrolScheme);
						num2++;
						num++;
					}
				}
				else if (imcontrolScheme.IsBookMarked)
				{
					this.ParentWindow.SelectedConfig.ControlSchemes.Remove(imcontrolScheme);
					this.ParentWindow.SelectedConfig.ControlSchemes.Insert(num, imcontrolScheme);
					num++;
				}
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0004823C File Offset: 0x0004643C
		internal void FillProfileComboBox()
		{
			this.OrderingControlSchemes();
			this.mSchemesComboBox.Items.Clear();
			if (this.ParentWindow.SelectedConfig.ControlSchemes != null && this.ParentWindow.SelectedConfig.ControlSchemes.Count > 0)
			{
				bool flag = false;
				foreach (IMControlScheme imcontrolScheme in this.ParentWindow.SelectedConfig.ControlSchemesDict.Values)
				{
					ComboBoxItem comboBoxItem = new ComboBoxItem
					{
						Content = imcontrolScheme.Name
					};
					if (string.Equals(imcontrolScheme.Name, this.ParentWindow.SelectedConfig.SelectedControlScheme.Name, StringComparison.InvariantCulture))
					{
						comboBoxItem.IsSelected = true;
						flag = true;
					}
					comboBoxItem.ToolTip = comboBoxItem.Content;
					this.mSchemesComboBox.Items.Add(comboBoxItem);
				}
				if (!flag)
				{
					((ComboBoxItem)this.mSchemesComboBox.Items[0]).IsSelected = true;
				}
				this.mSchemePanel.Visibility = ((this.ParentWindow.SelectedConfig.ControlSchemesDict.Count == 1) ? Visibility.Collapsed : Visibility.Visible);
				this.InitUI();
			}
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00048388 File Offset: 0x00046588
		private void AddVideoElementInUI()
		{
			foreach (AppInfo appInfo in new JsonParser(Strings.CurrentDefaultVmName).GetAppList().ToList<AppInfo>())
			{
				if (string.Equals(appInfo.Package, KMManager.sPackageName, StringComparison.InvariantCulture))
				{
					this.mIsGuidanceVideoPresent = appInfo.VideoPresent;
				}
			}
			this.UpdateVideoElement(this.mIsGamePadTabSelected);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00048410 File Offset: 0x00046610
		private void UpdateVideoElement(bool isGamepadTabSelected = false)
		{
			if (isGamepadTabSelected)
			{
				KMManager.sVideoMode = GuidanceVideoType.Gamepad;
			}
			else if (this.lstMOBATags.Contains(this.ParentWindow.SelectedConfig.SelectedControlScheme.Name) || this.lstMOBATags.Contains("GlobalValidTag"))
			{
				KMManager.sVideoMode = GuidanceVideoType.Moba;
			}
			else if (this.lstPanTags.Contains(this.ParentWindow.SelectedConfig.SelectedControlScheme.Name) || this.lstPanTags.Contains("GlobalValidTag"))
			{
				KMManager.sVideoMode = GuidanceVideoType.Pan;
			}
			else
			{
				KMManager.sVideoMode = GuidanceVideoType.Default;
			}
			this.UpdateTutorialGrid();
			this.UpdateReadArticleGrid();
			this.GuidanceVisualInfoVisibility();
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x000484B8 File Offset: 0x000466B8
		private void UpdateTutorialGrid()
		{
			string text = "";
			try
			{
				Dictionary<string, CustomThumbnail> customThumbnails = GuidanceCloudInfoManager.Instance.mGuidanceCloudInfo.CustomThumbnails;
				Dictionary<GuidanceVideoType, VideoThumbnailInfo> defaultThumbnails = GuidanceCloudInfoManager.Instance.mGuidanceCloudInfo.DefaultThumbnails;
				if (customThumbnails.ContainsKey(KMManager.sPackageName))
				{
					if (KMManager.sVideoMode == GuidanceVideoType.Gamepad && customThumbnails[KMManager.sPackageName][KMManager.sVideoMode.ToString()] != null)
					{
						text = ((VideoThumbnailInfo)customThumbnails[KMManager.sPackageName][KMManager.sVideoMode.ToString()]).ImagePath;
					}
					else if (customThumbnails[KMManager.sPackageName][GuidanceVideoType.SchemeSpecific.ToString()] != null && ((Dictionary<string, VideoThumbnailInfo>)customThumbnails[KMManager.sPackageName][GuidanceVideoType.SchemeSpecific.ToString()]).ContainsKey(this.ParentWindow.SelectedConfig.SelectedControlScheme.Name))
					{
						string name = this.ParentWindow.SelectedConfig.SelectedControlScheme.Name;
						text = ((Dictionary<string, VideoThumbnailInfo>)customThumbnails[KMManager.sPackageName][GuidanceVideoType.SchemeSpecific.ToString()])[name].ImagePath;
						KMManager.sVideoMode = GuidanceVideoType.SchemeSpecific;
					}
					else if (customThumbnails[KMManager.sPackageName][GuidanceVideoType.Special.ToString()] != null)
					{
						text = ((VideoThumbnailInfo)customThumbnails[KMManager.sPackageName][GuidanceVideoType.Special.ToString()]).ImagePath;
						KMManager.sVideoMode = GuidanceVideoType.Special;
					}
					else if (customThumbnails[KMManager.sPackageName][KMManager.sVideoMode.ToString()] != null)
					{
						text = ((VideoThumbnailInfo)customThumbnails[KMManager.sPackageName][KMManager.sVideoMode.ToString()]).ImagePath;
					}
				}
				else if (defaultThumbnails.ContainsKey(KMManager.sVideoMode))
				{
					text = defaultThumbnails[KMManager.sVideoMode].ImagePath;
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error in evaluating tutorial grid : " + ex.ToString());
			}
			this.mVideoThumbnail.ImageName = text;
			this.IsVideoTutorialAvailable = !string.IsNullOrEmpty(text);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00048720 File Offset: 0x00046920
		private void UpdateReadArticleGrid()
		{
			this.mHelpArticleUrl = null;
			try
			{
				Dictionary<string, HelpArticle> helpArticles = GuidanceCloudInfoManager.Instance.mGuidanceCloudInfo.HelpArticles;
				if (helpArticles.ContainsKey(KMManager.sPackageName) && helpArticles[KMManager.sPackageName][KMManager.sVideoMode.ToString()] != null)
				{
					string name = this.ParentWindow.SelectedConfig.SelectedControlScheme.Name;
					Dictionary<string, HelpArticleInfo> dictionary = (Dictionary<string, HelpArticleInfo>)helpArticles[KMManager.sPackageName][GuidanceVideoType.SchemeSpecific.ToString()];
					if (KMManager.sVideoMode == GuidanceVideoType.SchemeSpecific && dictionary.ContainsKey(name))
					{
						this.mHelpArticleUrl = dictionary[name].HelpArticleUrl;
					}
					else if (KMManager.sVideoMode != GuidanceVideoType.SchemeSpecific)
					{
						this.mHelpArticleUrl = ((HelpArticleInfo)helpArticles[KMManager.sPackageName][KMManager.sVideoMode.ToString()]).HelpArticleUrl;
					}
				}
				else if (helpArticles.ContainsKey("default") && helpArticles["default"][KMManager.sVideoMode.ToString()] != null)
				{
					this.mHelpArticleUrl = ((HelpArticleInfo)helpArticles["default"][KMManager.sVideoMode.ToString()]).HelpArticleUrl;
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error in evaluating read article : " + ex.ToString());
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00009F86 File Offset: 0x00008186
		private void GuidanceWindow_Loaded(object sender, RoutedEventArgs e)
		{
			base.Activate();
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x000488B0 File Offset: 0x00046AB0
		internal void ResizeGuidanceWindow()
		{
			bool flag = false;
			IntereopRect fullscreenMonitorSize = WindowWndProcHandler.GetFullscreenMonitorSize(this.ParentWindow.Handle, true);
			double num = this.ParentWindow.Width * MainWindow.sScalingFactor;
			double num2 = this.ParentWindow.Height * MainWindow.sScalingFactor;
			if (num + (double)this.mSidebarWidth * MainWindow.sScalingFactor + this.ParentWindow.mSidebar.Width * MainWindow.sScalingFactor > (double)fullscreenMonitorSize.Width)
			{
				num = (double)fullscreenMonitorSize.Width - (double)this.mSidebarWidth * MainWindow.sScalingFactor - this.ParentWindow.mSidebar.Width * MainWindow.sScalingFactor;
				num2 = this.ParentWindow.GetHeightFromWidth(num, true, false);
				flag = true;
			}
			if (num2 > (double)fullscreenMonitorSize.Height)
			{
				num2 = (double)fullscreenMonitorSize.Height;
				num = this.ParentWindow.GetWidthFromHeight(num2, true, false);
				flag = true;
			}
			double num3;
			if (this.ParentWindow.Top * MainWindow.sScalingFactor + num2 > (double)(fullscreenMonitorSize.Height + fullscreenMonitorSize.Y))
			{
				num3 = (double)(fullscreenMonitorSize.Y + fullscreenMonitorSize.Height) - num2;
				flag = true;
			}
			else
			{
				num3 = this.ParentWindow.Top * MainWindow.sScalingFactor;
			}
			double num4;
			if (this.ParentWindow.Left * MainWindow.sScalingFactor + num + ((double)this.mSidebarWidth + this.ParentWindow.mSidebar.Width) * MainWindow.sScalingFactor > (double)(fullscreenMonitorSize.Width + fullscreenMonitorSize.X))
			{
				num4 = (double)(fullscreenMonitorSize.X + fullscreenMonitorSize.Width) - num - ((double)this.mSidebarWidth + this.ParentWindow.mSidebar.Width) * MainWindow.sScalingFactor;
				flag = true;
			}
			else
			{
				num4 = this.ParentWindow.Left * MainWindow.sScalingFactor;
			}
			if (flag)
			{
				this.ParentWindow.ChangeHeightWidthTopLeft(num, num2, num3, num4);
			}
			base.Left = ((this.mGuidanceWindowLeft == -1.0) ? (this.ParentWindow.Left + this.ParentWindow.ActualWidth) : this.mGuidanceWindowLeft);
			base.Top = ((this.mGuidanceWindowTop == -1.0) ? this.ParentWindow.Top : this.mGuidanceWindowTop);
			base.Height = this.ParentWindow.ActualHeight;
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0000A168 File Offset: 0x00008368
		internal void DimOverLayVisibility(Visibility visible)
		{
			this.mOverlayGrid.Visibility = visible;
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00048AF0 File Offset: 0x00046CF0
		private void GuidanceWindow_Closing(object sender, CancelEventArgs e)
		{
			if (!this.IsViewState && (GuidanceWindow.sIsDirty || this.DataModificationTracker.HasChanged(this.mGuidanceData)))
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_BLUESTACKS_GAME_CONTROLS", "");
				customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_CANCEL_CONFIG_CHANGES", "");
				customMessageWindow.AddButton(ButtonColors.Red, LocaleStrings.GetLocalizedString("STRING_DISCARD", ""), delegate(object o, EventArgs e)
				{
					KMManager.LoadIMActions(this.ParentWindow, KMManager.sPackageName);
					GuidanceWindow.sIsDirty = false;
				}, null, false, null);
				customMessageWindow.AddButton(ButtonColors.White, LocaleStrings.GetLocalizedString("STRING_CANCEL", ""), delegate(object o, EventArgs evt)
				{
					e.Cancel = true;
				}, null, false, null);
				customMessageWindow.CloseButtonHandle(delegate(object o, EventArgs evt)
				{
					e.Cancel = true;
				}, null);
				this.ParentWindow.ShowDimOverlay(null);
				customMessageWindow.Owner = this.ParentWindow.mDimOverlay;
				customMessageWindow.ShowDialog();
				this.ParentWindow.HideDimOverlay();
			}
			this.mGuidanceWindowLeft = base.Left;
			this.mGuidanceWindowTop = base.Top;
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00048C18 File Offset: 0x00046E18
		private void GuidanceWindow_Closed(object sender, EventArgs e)
		{
			if (!AppConfigurationManager.Instance.CheckIfTrueInAnyVm(this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName, (AppSettings appSettings) => appSettings.IsCloseGuidanceOnboardingCompleted) && this.mIsOnboardingPopupToBeShownOnGuidanceClose)
			{
				Sidebar mSidebar = this.ParentWindow.mSidebar;
				if (mSidebar != null)
				{
					mSidebar.ShowViewGuidancePopup();
				}
				AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName].IsCloseGuidanceOnboardingCompleted = true;
			}
			KMManager.sGuidanceWindow = null;
			this.ParentWindow.mSidebar.UpdateImage("sidebar_gameguide", "sidebar_gameguide");
			this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.mIsAnyOperationPendingForTab = false;
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00048D04 File Offset: 0x00046F04
		private void ProfileComboBox_ProfileChanged(object sender, SelectionChangedEventArgs e)
		{
			if (!this.mSchemesComboBox.IsDropDownOpen)
			{
				return;
			}
			this.mSchemesComboBox.IsDropDownOpen = false;
			if (this.mSchemesComboBox.SelectedItem != null)
			{
				string text = ((ComboBoxItem)this.mSchemesComboBox.SelectedItem).Content.ToString();
				if (this.SelectControlScheme(text))
				{
					this.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_USING_SCHEME", "") + " : " + text);
					KMManager.SendSchemeChangedStats(this.ParentWindow, "game_guide");
					KMManager.ShowShootingModeTooltip(this.ParentWindow, this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName);
				}
			}
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00048DB4 File Offset: 0x00046FB4
		internal bool SelectControlScheme(string schemeSelected)
		{
			if (this.ParentWindow.SelectedConfig.ControlSchemesDict.ContainsKey(schemeSelected))
			{
				if (!this.ParentWindow.SelectedConfig.ControlSchemesDict[schemeSelected].Selected)
				{
					this.ParentWindow.SelectedConfig.SelectedControlScheme.Selected = false;
					this.ParentWindow.SelectedConfig.SelectedControlScheme = this.ParentWindow.SelectedConfig.ControlSchemesDict[schemeSelected];
					this.ParentWindow.SelectedConfig.SelectedControlScheme.Selected = true;
					if (!GuidanceWindow.sIsDirty)
					{
						GuidanceWindow.sIsDirty = true;
						this.SaveGuidanceChanges();
					}
					else
					{
						GuidanceWindow.sIsDirty = false;
					}
					this.mSchemesComboBox.SelectedValue = schemeSelected;
					return true;
				}
				this.InitUI();
			}
			return false;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00048E7C File Offset: 0x0004707C
		private void AddToastPopup(string message)
		{
			try
			{
				if (this.mToastPopup == null)
				{
					this.mToastPopup = new CustomToastPopupControl(this);
				}
				this.mToastPopup.Init(this, message, null, null, HorizontalAlignment.Center, VerticalAlignment.Bottom, null, 12, null, null, false);
				this.mToastPopup.ShowPopup(1.3);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in showing toast popup: " + ex.ToString());
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0004655C File Offset: 0x0004475C
		private void TopBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			try
			{
				base.DragMove();
			}
			catch
			{
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void CustomPictureBox_MouseDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00048F04 File Offset: 0x00047104
		private void CloseButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mIsOnboardingPopupToBeShownOnGuidanceClose = true;
			this.ShowWithParentWindow = false;
			base.Close();
			GuidanceWindow.HideOnNextLaunch(true);
			this.ParentWindow.StaticComponents.mSelectedTabButton.mGuidanceWindowOpen = false;
			if (this.ParentWindow != null)
			{
				this.ParentWindow.Focus();
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0000A176 File Offset: 0x00008376
		internal void RestartConfirmationAcceptedHandler(object sender, EventArgs e)
		{
			Logger.Info("Restarting Game Tab.");
			new Thread((ThreadStart)delegate
			{
				this.ParentWindow.mTopBar.mAppTabButtons.RestartTab(this.ParentWindow.StaticComponents.mSelectedTabButton.PackageName);
			})
			{
				IsBackground = true
			}.Start();
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00048F58 File Offset: 0x00047158
		public static void HideOnNextLaunch(bool updatedFlag)
		{
			List<string> list = new List<string>(RegistryManager.Instance.DisabledGuidancePackages);
			if (updatedFlag)
			{
				list.AddIfNotContain(KMManager.sPackageName);
			}
			else if (list.Contains(KMManager.sPackageName))
			{
				list.Remove(KMManager.sPackageName);
			}
			RegistryManager.Instance.DisabledGuidancePackages = list.ToArray();
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00048FB0 File Offset: 0x000471B0
		internal OnBoardingPopupWindow GuidanceSchemeOnboardingBlurb()
		{
			OnBoardingPopupWindow onBoardingPopupWindow = new OnBoardingPopupWindow(this.ParentWindow, this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName);
			onBoardingPopupWindow.Owner = this.ParentWindow;
			onBoardingPopupWindow.Title = "SelectedGameSchemeBlurb";
			onBoardingPopupWindow.PlacementTarget = this.mSchemesComboBox;
			onBoardingPopupWindow.LeftMargin = 50;
			onBoardingPopupWindow.TopMargin = 4;
			onBoardingPopupWindow.Startevent += delegate
			{
				this.mSchemesComboBox.Highlight = true;
			};
			onBoardingPopupWindow.Endevent += delegate
			{
				this.mSchemesComboBox.Highlight = false;
			};
			onBoardingPopupWindow.IsBlurbRelatedToGuidance = true;
			onBoardingPopupWindow.HeaderContent = LocaleStrings.GetLocalizedString("STRING_SELECTED_MODE", "");
			onBoardingPopupWindow.BodyContent = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_SELECTED_MODE_MESSAGE", ""), new object[] { this.ParentWindow.SelectedConfig.SelectedControlScheme.Name });
			onBoardingPopupWindow.Left = this.mSchemesComboBox.PointToScreen(new Point(0.0, 0.0)).X / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.LeftMargin;
			onBoardingPopupWindow.Top = this.mSchemesComboBox.PointToScreen(new Point(0.0, 0.0)).Y / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.TopMargin;
			return onBoardingPopupWindow;
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00049110 File Offset: 0x00047310
		internal OnBoardingPopupWindow GuidanceOnboardingBlurb()
		{
			if (this.mGuidanceKeysGrid.ActualHeight < 1.0)
			{
				return null;
			}
			OnBoardingPopupWindow onBoardingPopupWindow = new OnBoardingPopupWindow(this.ParentWindow, this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName);
			onBoardingPopupWindow.Owner = this.ParentWindow;
			onBoardingPopupWindow.PlacementTarget = this.mGuidanceKeysGrid;
			onBoardingPopupWindow.Title = "GameControlBlurb";
			onBoardingPopupWindow.LeftMargin = 320;
			onBoardingPopupWindow.TopMargin = (230 - (int)this.mGuidanceKeysGrid.ActualHeight) / 2;
			onBoardingPopupWindow.Startevent += delegate
			{
				this.mGuidanceKeyBorder.BorderThickness = new Thickness(2.0);
			};
			onBoardingPopupWindow.Endevent += delegate
			{
				this.mGuidanceKeyBorder.BorderThickness = new Thickness(0.0);
			};
			onBoardingPopupWindow.IsBlurbRelatedToGuidance = true;
			onBoardingPopupWindow.HeaderContent = LocaleStrings.GetLocalizedString("STRING_GAME_CONTROLS_HEADER", "");
			onBoardingPopupWindow.BodyContent = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_GAME_CONTROLS_MESSAGE", ""), new object[0]);
			onBoardingPopupWindow.PopArrowAlignment = PopupArrowAlignment.Right;
			onBoardingPopupWindow.SetValue(Window.LeftProperty, this.mGuidanceKeysGrid.PointToScreen(new Point(0.0, 0.0)).X / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.LeftMargin);
			onBoardingPopupWindow.SetValue(Window.TopProperty, this.mGuidanceKeysGrid.PointToScreen(new Point(0.0, 0.0)).Y / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.TopMargin);
			return onBoardingPopupWindow;
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000492A0 File Offset: 0x000474A0
		internal OnBoardingPopupWindow GuidanceVideoOnboardingBlurb()
		{
			if (this.mVideoBorder.Visibility != Visibility.Visible && this.mQuickLearnBorder.Visibility != Visibility.Visible)
			{
				return null;
			}
			OnBoardingPopupWindow onBoardingPopupWindow = new OnBoardingPopupWindow(this.ParentWindow, this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName);
			onBoardingPopupWindow.Owner = this.ParentWindow;
			onBoardingPopupWindow.Title = "GuidanceVideoBlurb";
			onBoardingPopupWindow.IsBlurbRelatedToGuidance = true;
			onBoardingPopupWindow.HeaderContent = LocaleStrings.GetLocalizedString("STRING_VIDEO_TUTORIAL_BLURB_HEADER", "");
			onBoardingPopupWindow.BodyContent = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_VIDEO_TUTORIAL_BLURB_MESSAGE", ""), new object[0]);
			onBoardingPopupWindow.PopArrowAlignment = PopupArrowAlignment.Right;
			onBoardingPopupWindow.LeftMargin = 320;
			if (this.mVideoBorder.Visibility == Visibility.Visible)
			{
				onBoardingPopupWindow.PlacementTarget = this.mVideoBorder;
				onBoardingPopupWindow.TopMargin = ((int)this.mVideoBorder.ActualHeight - 80) / 2;
				onBoardingPopupWindow.Startevent += delegate
				{
					this.mVideoBorder.BorderThickness = new Thickness(2.0);
				};
				onBoardingPopupWindow.Endevent += delegate
				{
					this.mVideoBorder.BorderThickness = new Thickness(0.0);
				};
				onBoardingPopupWindow.SetValue(Window.LeftProperty, this.mVideoBorder.PointToScreen(new Point(0.0, 0.0)).X / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.LeftMargin);
				onBoardingPopupWindow.SetValue(Window.TopProperty, this.mVideoBorder.PointToScreen(new Point(0.0, 0.0)).Y / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.TopMargin);
			}
			else
			{
				onBoardingPopupWindow.PlacementTarget = this.mQuickLearnBorder;
				onBoardingPopupWindow.TopMargin = ((int)this.mQuickLearnBorder.ActualHeight + 160) / 2;
				onBoardingPopupWindow.Startevent += delegate
				{
					this.mQuickLearnBorder.BorderThickness = new Thickness(2.0);
				};
				onBoardingPopupWindow.Endevent += delegate
				{
					this.mQuickLearnBorder.BorderThickness = new Thickness(0.0);
				};
				onBoardingPopupWindow.SetValue(Window.LeftProperty, this.mQuickLearnBorder.PointToScreen(new Point(0.0, 0.0)).X / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.LeftMargin);
				onBoardingPopupWindow.SetValue(Window.TopProperty, this.mQuickLearnBorder.PointToScreen(new Point(0.0, 0.0)).Y / MainWindow.sScalingFactor - (double)onBoardingPopupWindow.TopMargin);
			}
			return onBoardingPopupWindow;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0000A19F File Offset: 0x0000839F
		private void ControlsTabMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mControlsGrid.Visibility = Visibility.Visible;
			BlueStacksUIBinding.BindColor(this.mControlsTabTextBlock, TextBlock.ForegroundProperty, "SettingsWindowTabMenuItemLegendForeground");
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0000A1C2 File Offset: 0x000083C2
		private void SettingsTabMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mControlsGrid.Visibility = Visibility.Collapsed;
			BlueStacksUIBinding.BindColor(this.mControlsTabTextBlock, TextBlock.ForegroundProperty, "SettingsWindowForegroundDimColor");
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00049520 File Offset: 0x00047720
		private void CustomPictureBox_MouseUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("guidance-howtoplay", "watchvideo", this.ParentWindow.mVmName, KMManager.sPackageName, "", "");
			using (GuidanceVideoWindow guidanceVideoWindow = new GuidanceVideoWindow(this.ParentWindow))
			{
				guidanceVideoWindow.Owner = this.ParentWindow;
				guidanceVideoWindow.Width = Math.Max(this.ParentWindow.ActualWidth * 0.7, 700.0);
				guidanceVideoWindow.Height = Math.Max(this.ParentWindow.ActualHeight * 0.7, 450.0);
				guidanceVideoWindow.Loaded += this.Window_Loaded;
				guidanceVideoWindow.ShowDialog();
			}
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000495F8 File Offset: 0x000477F8
		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				if (KMManager.sGuidanceWindow != null && !KMManager.sGuidanceWindow.mGuidanceHasBeenMoved)
				{
					CustomWindow customWindow = sender as CustomWindow;
					customWindow.Left = this.ParentWindow.Left + (this.ParentWindow.Width + KMManager.sGuidanceWindow.ActualWidth - customWindow.ActualWidth) / 2.0;
					customWindow.Top = this.ParentWindow.Top + (this.ParentWindow.Height - customWindow.ActualHeight) / 2.0;
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in setting position guidance video window: " + ex.ToString());
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x000496B0 File Offset: 0x000478B0
		private void GamepadIconPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mKeyboardIconImage.ImageName = "guidance_controls";
			BlueStacksUIBinding.BindColor(this.mKeyboardIconSeparator, Panel.BackgroundProperty, "HorizontalSeparator");
			this.mGamepadIconImage.ImageName = "guidance_gamepad_hover";
			BlueStacksUIBinding.BindColor(this.mGamepadIconSeparator, Panel.BackgroundProperty, "SettingsWindowTabMenuItemUnderline");
			this.mIsGamePadTabSelected = true;
			this.ShowGuidance();
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00049714 File Offset: 0x00047914
		private void KeyboardIconPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mGamepadIconImage.ImageName = "guidance_gamepad";
			BlueStacksUIBinding.BindColor(this.mGamepadIconSeparator, Panel.BackgroundProperty, "HorizontalSeparator");
			this.mKeyboardIconImage.ImageName = "guidance_controls_hover";
			BlueStacksUIBinding.BindColor(this.mKeyboardIconSeparator, Panel.BackgroundProperty, "SettingsWindowTabMenuItemUnderline");
			this.mIsGamePadTabSelected = false;
			this.ShowGuidance();
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00049778 File Offset: 0x00047978
		private void ReadMoreLinkMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("guidance-howtoplay", "readarticle", this.ParentWindow.mVmName, KMManager.sPackageName, "", "");
			if (this.mHelpArticleUrl != null)
			{
				Utils.OpenUrl(this.mHelpArticleUrl);
			}
			e.Handled = true;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000497C8 File Offset: 0x000479C8
		private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			try
			{
				if (this.mHeaderGrid.IsMouseOver && !e.OriginalSource.GetType().Equals(typeof(TextBlock)) && !this.mControlsTab.IsMouseOver)
				{
					base.DragMove();
					this.mGuidanceHasBeenMoved = true;
					base.ResizeMode = ResizeMode.CanResizeWithGrip;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00049834 File Offset: 0x00047A34
		internal void GuidanceWindowTabSelected(string mSelectedTab)
		{
			mSelectedTab = (string.IsNullOrEmpty(mSelectedTab) ? ((this.mGuidanceData.GamepadViewGuidance.Count > 0 && this.ParentWindow.IsGamepadConnected) ? "gamepad" : "default") : mSelectedTab);
			if (mSelectedTab == "gamepad")
			{
				if (this.mGamepadIcon.Visibility == Visibility.Visible)
				{
					this.GamepadIconPreviewMouseLeftButtonUp(null, null);
					return;
				}
			}
			else if (this.mKeyboardIcon.Visibility == Visibility.Visible)
			{
				this.KeyboardIconPreviewMouseLeftButtonUp(null, null);
			}
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x000498B4 File Offset: 0x00047AB4
		private void GuidanceWindow_KeyDown(object sender, KeyEventArgs e)
		{
			string text = string.Empty;
			if (e.Key != Key.None)
			{
				if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
				{
					text = IMAPKeys.GetStringForFile(Key.LeftCtrl) + " + ";
				}
				if (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt))
				{
					text = text + IMAPKeys.GetStringForFile(Key.LeftAlt) + " + ";
				}
				if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
				{
					text = text + IMAPKeys.GetStringForFile(Key.LeftShift) + " + ";
				}
				text += IMAPKeys.GetStringForFile(e.Key);
			}
			Logger.Debug("SHORTCUT: KeyPressed.." + text);
			if (this.ParentWindow.mCommonHandler.mShortcutsConfigInstance != null)
			{
				foreach (ShortcutKeys shortcutKeys in this.ParentWindow.mCommonHandler.mShortcutsConfigInstance.Shortcut)
				{
					if (string.Equals(shortcutKeys.ShortcutKey, text, StringComparison.InvariantCulture))
					{
						if (string.Equals(shortcutKeys.ShortcutName, "STRING_TOGGLE_KEYMAP_WINDOW", StringComparison.InvariantCulture))
						{
							this.ParentWindow.mCommonHandler.ToggleGamepadAndKeyboardGuidance("default");
						}
						else if (string.Equals(shortcutKeys.ShortcutName, "STRING_GAMEPAD_CONTROLS", StringComparison.InvariantCulture))
						{
							this.ParentWindow.mCommonHandler.ToggleGamepadAndKeyboardGuidance("gamepad");
						}
					}
				}
			}
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00049A28 File Offset: 0x00047C28
		internal void UpdateSize()
		{
			if (!this.mGuidanceHasBeenMoved)
			{
				base.Left = ((this.mGuidanceWindowLeft == -1.0) ? (this.ParentWindow.Left + this.ParentWindow.ActualWidth) : this.mGuidanceWindowLeft);
				base.Top = ((this.mGuidanceWindowTop == -1.0) ? this.ParentWindow.Top : this.mGuidanceWindowTop);
				base.Height = this.ParentWindow.ActualHeight;
			}
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0000A1E5 File Offset: 0x000083E5
		private void CustomWindow_StateChanged(object sender, EventArgs e)
		{
			base.WindowState = WindowState.Normal;
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00049AB0 File Offset: 0x00047CB0
		private void GuidanceWindow_Activated(object sender, EventArgs e)
		{
			try
			{
				if (RegistryManager.Instance.ShowKeyControlsOverlay && KMManager.dictOverlayWindow.ContainsKey(this.ParentWindow))
				{
					KeymapCanvasWindow keymapCanvasWindow = KMManager.dictOverlayWindow[this.ParentWindow];
					if (keymapCanvasWindow != null)
					{
						keymapCanvasWindow.Show();
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error(string.Format("Exception in GuidanceWindow_Activated {0}", ex));
			}
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00049B1C File Offset: 0x00047D1C
		private void GuidanceWindow_Deactivated(object sender, EventArgs e)
		{
			try
			{
				if (!this.ParentWindow.IsActive && KMManager.dictOverlayWindow.ContainsKey(this.ParentWindow))
				{
					KMManager.dictOverlayWindow[this.ParentWindow].Hide();
				}
			}
			catch (Exception ex)
			{
				Logger.Error(string.Format("Exception in GuidanceWindow_Deactivated {0}", ex));
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00049B84 File Offset: 0x00047D84
		private void GuidanceKeyTextChanged(object sender, TextChangedEventArgs e)
		{
			IEnumerable<GuidanceCategoryEditModel> enumerable = this.mGuidanceData.KeymapEditGuidance.Union(this.mGuidanceData.GamepadEditGuidance);
			enumerable.SelectMany((GuidanceCategoryEditModel cgem) => cgem.GuidanceEditModels).OfType<GuidanceEditTextModel>().ToList<GuidanceEditTextModel>()
				.ForEach(delegate(GuidanceEditTextModel gem)
				{
					gem.TextValidityOption = TextValidityOptions.Success;
				});
			IMapTextBox mapTextBox = sender as IMapTextBox;
			if (mapTextBox != null)
			{
				object dataContext = mapTextBox.DataContext;
				GuidanceEditTextModel guidanceEditTextModel = dataContext as GuidanceEditTextModel;
				if (guidanceEditTextModel != null && !string.Equals(guidanceEditTextModel.OriginalGuidanceKey, guidanceEditTextModel.GuidanceKey, StringComparison.OrdinalIgnoreCase))
				{
					GuidanceWindow.sIsDirty = true;
					ToolTip toolTip = mapTextBox.ToolTip as ToolTip;
					if (toolTip != null)
					{
						toolTip.PlacementTarget = mapTextBox;
					}
					if ((from gem in enumerable.SelectMany((GuidanceCategoryEditModel cgem) => cgem.GuidanceEditModels).OfType<GuidanceEditTextModel>()
						where !string.IsNullOrEmpty(gem.GuidanceKey) && gem.PropertyType == typeof(string) && string.Equals(guidanceEditTextModel.GuidanceKey, gem.GuidanceKey, StringComparison.OrdinalIgnoreCase)
						select gem).Count<GuidanceEditTextModel>() > 1)
					{
						mapTextBox.InputTextValidity = TextValidityOptions.Warning;
						if (toolTip != null)
						{
							toolTip.IsOpen = true;
						}
					}
				}
			}
			this.mSaveBtn.IsEnabled = GuidanceWindow.sIsDirty || this.DataModificationTracker.HasChanged(this.mGuidanceData);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00049CEC File Offset: 0x00047EEC
		private void StepperTextChanged(object sender, TextChangedEventArgs e)
		{
			StepperTextBox stepperTextBox = sender as StepperTextBox;
			if (stepperTextBox != null)
			{
				GuidanceEditDecimalModel guidanceEditDecimalModel = stepperTextBox.DataContext as GuidanceEditDecimalModel;
				if (guidanceEditDecimalModel != null && !string.Equals(guidanceEditDecimalModel.OriginalGuidanceKey, guidanceEditDecimalModel.GuidanceKey, StringComparison.OrdinalIgnoreCase))
				{
					GuidanceWindow.sIsDirty = true;
				}
			}
			this.mSaveBtn.IsEnabled = GuidanceWindow.sIsDirty || this.DataModificationTracker.HasChanged(this.mGuidanceData);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00049D54 File Offset: 0x00047F54
		private void EditBtn_Click(object sender, RoutedEventArgs e)
		{
			this.ShowEditGuidance();
			this.DataModificationTracker.Lock(this.mGuidanceData.DeepCopy<GuidanceData>(), new List<string> { "KeymapViewGuidance", "GamepadViewGuidance", "Item", "TextValidityOption", "GuidanceText", "OriginalGuidanceKey", "IMActionItems", "PropertyType", "ActionType" }, true);
			ClientStats.SendKeyMappingUIStatsAsync("guide_edit", KMManager.sPackageName, "");
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0000A1EE File Offset: 0x000083EE
		private void SaveBtn_Click(object sender, RoutedEventArgs e)
		{
			this.SaveGuidanceChanges();
			this.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_CHANGES_SAVED", ""));
			ClientStats.SendKeyMappingUIStatsAsync("guide_save", KMManager.sPackageName, "");
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00049DFC File Offset: 0x00047FFC
		private void SaveGuidanceChanges()
		{
			Logger.Debug(string.Format("ExtraLog: SaveGuidanceChanges, VmName:{0}, Scheme:{1}, SchemeCount:{2}", this.ParentWindow.mVmName, this.ParentWindow.SelectedConfig.SelectedControlScheme.Name, this.ParentWindow.SelectedConfig.ControlSchemes.Count));
			bool flag = false;
			if (this.ParentWindow.OriginalLoadedConfig.ControlSchemes.Count != this.ParentWindow.SelectedConfig.ControlSchemes.Count)
			{
				flag = true;
			}
			if (GuidanceWindow.sIsDirty || this.DataModificationTracker.HasChanged(this.mGuidanceData))
			{
				GuidanceWindow.sIsDirty = true;
				KMManager.SaveIMActions(this.ParentWindow, true, false);
			}
			if (flag)
			{
				this.FillProfileComboBox();
			}
			else
			{
				this.InitUI();
			}
			this.ShowViewGuidance();
			if (KMManager.dictOverlayWindow.ContainsKey(this.ParentWindow) && KMManager.dictOverlayWindow[this.ParentWindow] != null)
			{
				KMManager.dictOverlayWindow[this.ParentWindow].Init();
				if (RegistryManager.Instance.ShowKeyControlsOverlay)
				{
					KMManager.ShowOverlayWindow(this.ParentWindow, true, false);
				}
			}
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00049F18 File Offset: 0x00048118
		private void DiscardBtn_Click(object sender, RoutedEventArgs e)
		{
			if (GuidanceWindow.sIsDirty || this.DataModificationTracker.HasChanged(this.mGuidanceData))
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				customMessageWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DISCARD_CHANGES", "");
				customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DISCARD_GUIDANCE_CHANGES", "");
				customMessageWindow.AddButton(ButtonColors.Blue, "STRING_DISCARD", delegate(object o, EventArgs e2)
				{
					string schemeName = this.ParentWindow.SelectedConfig.SelectedControlScheme.Name;
					IEnumerable<IMControlScheme> enumerable = this.ParentWindow.OriginalLoadedConfig.ControlSchemes.Where((IMControlScheme scheme_) => string.Equals(scheme_.Name, schemeName, StringComparison.InvariantCultureIgnoreCase));
					if (enumerable.Any<IMControlScheme>())
					{
						this.mGuidanceData.Reset();
						IMControlScheme imcontrolScheme;
						if (enumerable.Count<IMControlScheme>() != 1)
						{
							imcontrolScheme = enumerable.Where((IMControlScheme scheme_) => !scheme_.BuiltIn).First<IMControlScheme>();
						}
						else
						{
							imcontrolScheme = enumerable.First<IMControlScheme>();
						}
						IMControlScheme imcontrolScheme2 = imcontrolScheme;
						if (imcontrolScheme2.BuiltIn)
						{
							this.ParentWindow.SelectedConfig.ControlSchemes.Remove(this.ParentWindow.SelectedConfig.SelectedControlScheme);
							IMControlScheme imcontrolScheme3 = this.ParentWindow.SelectedConfig.ControlSchemes.Where((IMControlScheme scheme) => string.Equals(scheme.Name, schemeName, StringComparison.InvariantCulture)).FirstOrDefault<IMControlScheme>();
							if (imcontrolScheme3 != null)
							{
								imcontrolScheme3.Selected = true;
								this.ParentWindow.SelectedConfig.SelectedControlScheme = imcontrolScheme3;
								this.ParentWindow.SelectedConfig.ControlSchemesDict[imcontrolScheme3.Name] = imcontrolScheme3;
								GuidanceWindow.sIsDirty = true;
							}
						}
						else
						{
							this.ParentWindow.SelectedConfig.ControlSchemes.Remove(this.ParentWindow.SelectedConfig.SelectedControlScheme);
							this.ParentWindow.SelectedConfig.SelectedControlScheme = imcontrolScheme2.DeepCopy();
							this.ParentWindow.SelectedConfig.ControlSchemesDict[schemeName] = this.ParentWindow.SelectedConfig.SelectedControlScheme;
							this.ParentWindow.SelectedConfig.ControlSchemes.Add(this.ParentWindow.SelectedConfig.SelectedControlScheme);
							this.InitUI();
						}
						this.ShowViewGuidance();
					}
				}, null, false, null);
				customMessageWindow.AddButton(ButtonColors.White, "STRING_CANCEL", delegate(object o, EventArgs e2)
				{
				}, null, false, null);
				this.ParentWindow.ShowDimOverlay(null);
				customMessageWindow.Owner = this.ParentWindow.mDimOverlay;
				customMessageWindow.ShowDialog();
				this.ParentWindow.HideDimOverlay();
				return;
			}
			this.ShowViewGuidance();
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0000A21F File Offset: 0x0000841F
		private void ShowGuidance()
		{
			if (this.IsViewState)
			{
				this.ShowViewGuidance();
				return;
			}
			this.ShowEditGuidance();
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0004A000 File Offset: 0x00048200
		private void ShowViewGuidance()
		{
			this.IsViewState = true;
			this.mViewDock.Visibility = Visibility.Visible;
			this.mEditDock.Visibility = Visibility.Collapsed;
			if (this.mGuidanceData.GamepadViewGuidance.Count == 0)
			{
				this.mIsGamePadTabSelected = false;
			}
			ObservableCollection<GuidanceCategoryViewModel> observableCollection = (this.mIsGamePadTabSelected ? this.mGuidanceData.GamepadViewGuidance : this.mGuidanceData.KeymapViewGuidance);
			if (observableCollection != null)
			{
				if (observableCollection.Count == 1)
				{
					this.mGuidanceListBox.DataContext = observableCollection[0].GuidanceViewModels;
					this.mGuidanceListBox.AlternationCount = 2;
				}
				else
				{
					this.mGuidanceListBox.DataContext = observableCollection;
					this.mGuidanceListBox.AlternationCount = 0;
				}
			}
			UIElement uielement = this.mEditBtn;
			Visibility visibility;
			if (this.ParentWindow.SelectedConfig.SelectedControlScheme != null && this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Any<IMAction>())
			{
				if (this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.SelectMany((IMAction action) => action.Guidance).Any<KeyValuePair<string, string>>())
				{
					visibility = Visibility.Visible;
					goto IL_011A;
				}
			}
			visibility = Visibility.Collapsed;
			IL_011A:
			uielement.Visibility = visibility;
			this.mRevertBtn.Visibility = ((this.ParentWindow.SelectedConfig.ControlSchemes.Count((IMControlScheme x) => string.Equals(x.Name, this.ParentWindow.SelectedConfig.SelectedControlScheme.Name, StringComparison.InvariantCulture)) == 2) ? Visibility.Visible : Visibility.Collapsed);
			this.UpdateVideoElement(this.mIsGamePadTabSelected);
			GuidanceWindow.sIsDirty = false;
			this.mSaveBtn.IsEnabled = false;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0004A180 File Offset: 0x00048380
		private void ShowEditGuidance()
		{
			this.IsViewState = false;
			this.mViewDock.Visibility = Visibility.Collapsed;
			this.mEditDock.Visibility = Visibility.Visible;
			ObservableCollection<GuidanceCategoryEditModel> observableCollection = (this.mIsGamePadTabSelected ? this.mGuidanceData.GamepadEditGuidance : this.mGuidanceData.KeymapEditGuidance);
			if (observableCollection != null)
			{
				if (observableCollection.Count == 1)
				{
					this.mGuidanceListBox.DataContext = observableCollection[0].GuidanceEditModels;
					this.mGuidanceListBox.AlternationCount = 2;
					return;
				}
				this.mGuidanceListBox.DataContext = observableCollection;
				this.mGuidanceListBox.AlternationCount = 0;
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0004A218 File Offset: 0x00048418
		private void RevertBtn_Click(object sender, RoutedEventArgs e)
		{
			if (this.ParentWindow.SelectedConfig.SelectedControlScheme.BuiltIn)
			{
				return;
			}
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			customMessageWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_RESET_TO_DEFAULT", "");
			customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_RESET_SCHEME_CHANGES", "");
			customMessageWindow.AddButton(ButtonColors.Red, "STRING_RESET", delegate(object o, EventArgs e)
			{
				Logger.Debug(string.Format("ExtraLog: Revert Clicked, VmName:{0}, Scheme:{1}, SchemeCount:{2}", this.ParentWindow.mVmName, this.ParentWindow.SelectedConfig.SelectedControlScheme.Name, this.ParentWindow.SelectedConfig.ControlSchemes.Count));
				string schemeName = this.ParentWindow.SelectedConfig.SelectedControlScheme.Name;
				bool isBookMarked = this.ParentWindow.SelectedConfig.SelectedControlScheme.IsBookMarked;
				this.ParentWindow.SelectedConfig.ControlSchemes.Remove(this.ParentWindow.SelectedConfig.SelectedControlScheme);
				IMControlScheme imcontrolScheme = this.ParentWindow.SelectedConfig.ControlSchemes.Where((IMControlScheme scheme) => string.Equals(scheme.Name, schemeName, StringComparison.InvariantCulture) && scheme.BuiltIn).FirstOrDefault<IMControlScheme>();
				if (imcontrolScheme != null)
				{
					Logger.Debug(string.Format("ExtraLog: Updating scheme dictionary, VmName:{0}, Scheme:{1}, SchemeCount:{2}", this.ParentWindow.mVmName, this.ParentWindow.SelectedConfig.SelectedControlScheme.Name, this.ParentWindow.SelectedConfig.ControlSchemes.Count));
					imcontrolScheme.Selected = true;
					imcontrolScheme.IsBookMarked = isBookMarked;
					this.ParentWindow.SelectedConfig.SelectedControlScheme = imcontrolScheme;
					this.ParentWindow.SelectedConfig.ControlSchemesDict[imcontrolScheme.Name] = imcontrolScheme;
					GuidanceWindow.sIsDirty = true;
					this.SaveGuidanceChanges();
					ClientStats.SendKeyMappingUIStatsAsync("guide_reset", KMManager.sPackageName, "");
				}
			}, null, false, null);
			customMessageWindow.AddButton(ButtonColors.White, "STRING_CANCEL", delegate(object o, EventArgs e)
			{
			}, null, false, null);
			this.ParentWindow.ShowDimOverlay(null);
			customMessageWindow.Owner = this.ParentWindow.mDimOverlay;
			customMessageWindow.ShowDialog();
			this.ParentWindow.HideDimOverlay();
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0004A2F4 File Offset: 0x000484F4
		public void Highlight()
		{
			SolidColorBrush solidColorBrush = BlueStacksUIBinding.Instance.ColorModel["BlueMouseDownBorderBackground"] as SolidColorBrush;
			if (solidColorBrush != null)
			{
				Border border = new Border
				{
					BorderThickness = new Thickness(base.ActualWidth / 2.0, base.ActualHeight / 2.0, base.ActualWidth / 2.0, base.ActualHeight / 2.0),
					BorderBrush = new RadialGradientBrush(new GradientStopCollection
					{
						new GradientStop
						{
							Color = Colors.Transparent,
							Offset = 0.0
						},
						new GradientStop
						{
							Offset = 1.0,
							Color = Color.FromArgb(solidColorBrush.Color.A, solidColorBrush.Color.R, solidColorBrush.Color.G, solidColorBrush.Color.B)
						}
					})
					{
						RadiusX = 1.0,
						RadiusY = 1.0,
						Opacity = 0.5
					}
				};
				this.mGuidanceMainGrid.Children.Add(border);
				new Thread((ThreadStart)delegate
				{
					Thread.Sleep(500);
					this.Dispatcher.BeginInvoke(new Action(delegate
					{
						this.mGuidanceMainGrid.Children.Remove(border);
					}), new object[0]);
				}).Start();
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0000A236 File Offset: 0x00008436
		private void GuidanceWindow_IsVisibleChanged(object _1, DependencyPropertyChangedEventArgs _2)
		{
			if (base.Visibility == Visibility.Visible)
			{
				this.ParentWindow.mSidebar.UpdateImage("sidebar_gameguide", "sidebar_gameguide_active");
				return;
			}
			this.ParentWindow.mSidebar.UpdateImage("sidebar_gameguide", "sidebar_gameguide");
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0004A470 File Offset: 0x00048670
		private void QuickLearnBorder_MouseUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("guidance-howtoplay", "quicklearn", this.ParentWindow.mVmName, KMManager.sPackageName, "", "");
			PostBootCloudInfo mPostBootCloudInfo = PostBootCloudInfoManager.Instance.mPostBootCloudInfo;
			bool? flag;
			if (mPostBootCloudInfo == null)
			{
				flag = null;
			}
			else
			{
				AppPackageListObject onBoardingAppPackages = mPostBootCloudInfo.OnBoardingInfo.OnBoardingAppPackages;
				flag = ((onBoardingAppPackages != null) ? new bool?(onBoardingAppPackages.IsPackageAvailable(KMManager.sPackageName)) : null);
			}
			bool? flag2 = flag;
			if (flag2.GetValueOrDefault())
			{
				this.ParentWindow.StaticComponents.mSelectedTabButton.OnboardingControl = new GameOnboardingControl(this.ParentWindow, KMManager.sPackageName, "guidancewindow");
				GuidanceWindow sGuidanceWindow = KMManager.sGuidanceWindow;
				if (sGuidanceWindow != null)
				{
					sGuidanceWindow.DimOverLayVisibility(Visibility.Visible);
				}
				this.ParentWindow.ShowDimOverlay(this.ParentWindow.StaticComponents.mSelectedTabButton.OnboardingControl);
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0000A275 File Offset: 0x00008475
		private void HowToPlay_MouseUp(object sender, MouseButtonEventArgs e)
		{
			this.mHowToPlayCollapseExpand.ImageName = (string.Equals(this.mHowToPlayCollapseExpand.ImageName, "outline_settings_collapse", StringComparison.InvariantCultureIgnoreCase) ? "outline_settings_expand" : "outline_settings_collapse");
			this.GuidanceVisualInfoVisibility();
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0004A54C File Offset: 0x0004874C
		private void GuidanceVisualInfoVisibility()
		{
			if (string.Equals(KMManager.sPackageName, "com.supercell.brawlstars", StringComparison.InvariantCultureIgnoreCase))
			{
				this.mHowToPlayGrid.Visibility = Visibility.Visible;
				UIElement uielement = this.mQuickLearnBorder;
				PostBootCloudInfo mPostBootCloudInfo = PostBootCloudInfoManager.Instance.mPostBootCloudInfo;
				bool? flag;
				if (mPostBootCloudInfo == null)
				{
					flag = null;
				}
				else
				{
					AppPackageListObject onBoardingAppPackages = mPostBootCloudInfo.OnBoardingInfo.OnBoardingAppPackages;
					flag = ((onBoardingAppPackages != null) ? new bool?(onBoardingAppPackages.IsPackageAvailable(KMManager.sPackageName)) : null);
				}
				bool? flag2 = flag;
				uielement.Visibility = ((flag2.GetValueOrDefault() && string.Equals(this.mHowToPlayCollapseExpand.ImageName, "outline_settings_collapse", StringComparison.InvariantCultureIgnoreCase)) ? Visibility.Visible : Visibility.Collapsed);
				this.mVideoTutorialBorder.Visibility = ((this.IsVideoTutorialAvailable && string.Equals(this.mHowToPlayCollapseExpand.ImageName, "outline_settings_collapse", StringComparison.InvariantCultureIgnoreCase)) ? Visibility.Visible : Visibility.Collapsed);
				this.mReadArticleBorder.Visibility = ((!string.IsNullOrEmpty(this.mHelpArticleUrl) && string.Equals(this.mHowToPlayCollapseExpand.ImageName, "outline_settings_collapse", StringComparison.InvariantCultureIgnoreCase)) ? Visibility.Visible : Visibility.Collapsed);
				return;
			}
			this.mVideoBorder.Visibility = (this.IsVideoTutorialAvailable ? Visibility.Visible : Visibility.Collapsed);
			this.mReadArticlePanel.Visibility = ((!string.IsNullOrEmpty(this.mHelpArticleUrl)) ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x040007EA RID: 2026
		internal MainWindow ParentWindow;

		// Token: 0x040007EB RID: 2027
		private bool mIsGuidanceVideoPresent;

		// Token: 0x040007EC RID: 2028
		private CustomToastPopupControl mToastPopup;

		// Token: 0x040007ED RID: 2029
		private List<string> lstPanTags = new List<string>();

		// Token: 0x040007EE RID: 2030
		private List<string> lstMOBATags = new List<string>();

		// Token: 0x040007EF RID: 2031
		internal bool mIsGamePadTabSelected;

		// Token: 0x040007F0 RID: 2032
		internal bool mIsOnboardingPopupToBeShownOnGuidanceClose;

		// Token: 0x040007F1 RID: 2033
		private int mSidebarWidth = 220;

		// Token: 0x040007F2 RID: 2034
		internal double mGuidanceWindowLeft = -1.0;

		// Token: 0x040007F3 RID: 2035
		internal double mGuidanceWindowTop = -1.0;

		// Token: 0x040007F4 RID: 2036
		internal bool mGuidanceHasBeenMoved;

		// Token: 0x040007F5 RID: 2037
		internal static bool IsDirty;

		// Token: 0x040007F6 RID: 2038
		private GuidanceData mGuidanceData = new GuidanceData();

		// Token: 0x040007F7 RID: 2039
		private string mHelpArticleUrl;

		// Token: 0x040007F9 RID: 2041
		private bool isViewState = true;

		// Token: 0x040007FA RID: 2042
		private readonly DataModificationTracker DataModificationTracker = new DataModificationTracker();
	}
}

