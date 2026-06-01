using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000138 RID: 312
	public partial class AdvancedGameControlWindow : CustomWindow
	{
		// Token: 0x06000C8A RID: 3210 RVA: 0x00045700 File Offset: 0x00043900
		internal AdvancedGameControlWindow(MainWindow window)
		{
			this.ParentWindow = window;
			this.InitializeComponent();
			if (KMManager.sIsDeveloperModeOn)
			{
				this.mStatePrimitive.Visibility = Visibility.Visible;
				this.mMouseZoomPrimitive.Visibility = Visibility.Visible;
				this.mScrollPrimitive.Visibility = Visibility.Visible;
			}
			else
			{
				this.mStatePrimitive.Visibility = Visibility.Collapsed;
				this.mMouseZoomPrimitive.Visibility = Visibility.Collapsed;
				this.mScrollPrimitive.Visibility = Visibility.Collapsed;
			}
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				this.mBrowserHelp.Visibility = Visibility.Collapsed;
			}
			base.Width = 0.0;
			base.Height = 0.0;
			BlueStacksUIBinding.Bind(this.mShowHelpHyperlink, "STRING_SCRIPT_GUIDE", "");
			AdvancedSettingsItemPanel advancedSettingsItemPanel = this.mTapPrimitive;
			advancedSettingsItemPanel.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel2 = this.mTapRepeatPrimitive;
			advancedSettingsItemPanel2.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel2.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel3 = this.mDpadPrimitive;
			advancedSettingsItemPanel3.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel3.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel4 = this.mZoomPrimitive;
			advancedSettingsItemPanel4.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel4.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel5 = this.mFreeLookPrimitive;
			advancedSettingsItemPanel5.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel5.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel6 = this.mPanPrimitive;
			advancedSettingsItemPanel6.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel6.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel7 = this.mMOBASkillPrimitive;
			advancedSettingsItemPanel7.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel7.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel8 = this.mSwipePrimitive;
			advancedSettingsItemPanel8.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel8.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel9 = this.mTiltPrimitive;
			advancedSettingsItemPanel9.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel9.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel10 = this.mStatePrimitive;
			advancedSettingsItemPanel10.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel10.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel11 = this.mScriptPrimitive;
			advancedSettingsItemPanel11.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel11.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel12 = this.mMouseZoomPrimitive;
			advancedSettingsItemPanel12.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel12.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel13 = this.mRotatePrimitive;
			advancedSettingsItemPanel13.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel13.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel14 = this.mScrollPrimitive;
			advancedSettingsItemPanel14.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel14.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel15 = this.mEdgeScrollPrimitive;
			advancedSettingsItemPanel15.MouseDragStart = (EventHandler)Delegate.Combine(advancedSettingsItemPanel15.MouseDragStart, new EventHandler(this.AdvancedSettingsItemPanel_MouseDragStart));
			AdvancedSettingsItemPanel advancedSettingsItemPanel16 = this.mTapPrimitive;
			advancedSettingsItemPanel16.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel16.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel17 = this.mTapRepeatPrimitive;
			advancedSettingsItemPanel17.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel17.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel18 = this.mDpadPrimitive;
			advancedSettingsItemPanel18.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel18.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel19 = this.mZoomPrimitive;
			advancedSettingsItemPanel19.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel19.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel20 = this.mFreeLookPrimitive;
			advancedSettingsItemPanel20.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel20.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel21 = this.mPanPrimitive;
			advancedSettingsItemPanel21.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel21.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel22 = this.mMOBASkillPrimitive;
			advancedSettingsItemPanel22.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel22.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel23 = this.mSwipePrimitive;
			advancedSettingsItemPanel23.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel23.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel24 = this.mTiltPrimitive;
			advancedSettingsItemPanel24.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel24.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel25 = this.mStatePrimitive;
			advancedSettingsItemPanel25.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel25.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel26 = this.mScriptPrimitive;
			advancedSettingsItemPanel26.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel26.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel27 = this.mMouseZoomPrimitive;
			advancedSettingsItemPanel27.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel27.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel28 = this.mRotatePrimitive;
			advancedSettingsItemPanel28.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel28.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel29 = this.mScrollPrimitive;
			advancedSettingsItemPanel29.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel29.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
			AdvancedSettingsItemPanel advancedSettingsItemPanel30 = this.mEdgeScrollPrimitive;
			advancedSettingsItemPanel30.Tap = (EventHandler)Delegate.Combine(advancedSettingsItemPanel30.Tap, new EventHandler(this.AdvancedSettingsItemPanel_Tap));
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00009ECD File Offset: 0x000080CD
		private void CloseButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.CloseWindow();
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00009ED5 File Offset: 0x000080D5
		private void CloseWindow()
		{
			KMManager.sIsDeveloperModeOn = false;
			base.Close();
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00045C5C File Offset: 0x00043E5C
		internal void ToggleAGCWindowVisiblity(bool isScriptModeWindow)
		{
			KMManager.sIsInScriptEditingMode = isScriptModeWindow;
			this.mScriptModeDictionary["isInScriptMode"] = isScriptModeWindow.ToString(CultureInfo.InvariantCulture);
			this.BindOrUnbindMouseEvents(isScriptModeWindow);
			if (isScriptModeWindow)
			{
				this.PrimaryGrid.Visibility = Visibility.Collapsed;
				this.KeySequenceScriptGrid.Visibility = Visibility.Visible;
				base.Owner = this.ParentWindow;
				this.PopulateScriptTextBox();
				this.CanvasWindow.Hide();
				this.ParentWindow.Utils.ToggleTopBarSidebarEnabled(false);
			}
			else
			{
				this.PrimaryGrid.Visibility = Visibility.Visible;
				this.KeySequenceScriptGrid.Visibility = Visibility.Collapsed;
				this.CanvasWindow.Show();
				base.Owner = this.CanvasWindow;
				base.Activate();
				this.ParentWindow.Utils.ToggleTopBarSidebarEnabled(true);
			}
			HTTPUtils.SendRequestToEngineAsync("scriptEditingModeEntered", this.mScriptModeDictionary, this.ParentWindow.mVmName, 0, null, false, 1, 0);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00045D44 File Offset: 0x00043F44
		private void BindOrUnbindMouseEvents(bool bind)
		{
			base.MouseEnter -= this.AdvancedGameControlWindow_MouseEnter;
			base.MouseLeave -= this.AdvancedGameControlWindow_MouseLeave;
			if (bind)
			{
				base.MouseEnter += this.AdvancedGameControlWindow_MouseEnter;
				base.MouseLeave += this.AdvancedGameControlWindow_MouseLeave;
			}
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00009EE3 File Offset: 0x000080E3
		private void AdvancedGameControlWindow_MouseLeave(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
			if (this.ParentWindow.IsActive)
			{
				this.ParentWindow.mFrontendHandler.ShowGLWindow();
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x000047D2 File Offset: 0x000029D2
		private void AdvancedGameControlWindow_MouseEnter(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00045D9C File Offset: 0x00043F9C
		private void AdvancedGameControlWindow_Closing(object sender, CancelEventArgs evt)
		{
			if (KeymapCanvasWindow.sIsDirty)
			{
				CustomMessageWindow customMessageWindow = new CustomMessageWindow();
				customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_BLUESTACKS_GAME_CONTROLS", "");
				customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_UNSAVED_CHANGES_CLOSE", "");
				customMessageWindow.AddButton(ButtonColors.Blue, LocaleStrings.GetLocalizedString("STRING_SAVE_CHANGES", ""), delegate(object o, EventArgs e)
				{
					KMManager.SaveIMActions(this.ParentWindow, false, false);
				}, null, false, null);
				customMessageWindow.AddButton(ButtonColors.White, LocaleStrings.GetLocalizedString("STRING_DISCARD", ""), delegate(object o, EventArgs e)
				{
					KMManager.LoadIMActions(this.ParentWindow, KMManager.sPackageName);
					KeymapCanvasWindow.sIsDirty = false;
				}, null, false, null);
				customMessageWindow.CloseButtonHandle(delegate(object o, EventArgs e)
				{
					this.CanvasWindow.mIsClosing = false;
					evt.Cancel = true;
				}, null);
				customMessageWindow.Owner = this.CanvasWindow;
				customMessageWindow.ShowDialog();
			}
			this.CanvasWindow.SidebarWindowLeft = base.Left;
			this.CanvasWindow.SidebarWindowTop = base.Top;
			this.ParentWindow.Activate();
			this.ParentWindow.Utils.ToggleTopBarSidebarEnabled(true);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00045EB0 File Offset: 0x000440B0
		private void AdvancedGameControlWindow_Closed(object sender, EventArgs e)
		{
			this.CanvasWindow.SidebarWindow = null;
			if (KeymapCanvasWindow.sWasMaximized)
			{
				this.ParentWindow.MaximizeWindow();
			}
			else
			{
				this.ParentWindow.ChangeHeightWidthTopLeft(this.CanvasWindow.mParentWindowWidth, this.CanvasWindow.mParentWindowHeight, this.CanvasWindow.mParentWindowTop, this.CanvasWindow.mParentWindowLeft);
			}
			KeymapCanvasWindow.sWasMaximized = false;
			if (this.CanvasWindow.IsLoaded && !this.CanvasWindow.mIsClosing)
			{
				this.CanvasWindow.Close();
			}
			if (RegistryManager.Instance.ShowKeyControlsOverlay)
			{
				KMManager.ShowOverlayWindow(this.ParentWindow, true, true);
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00045F58 File Offset: 0x00044158
		internal void Init(KeymapCanvasWindow window)
		{
			this.CanvasWindow = window;
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				this.mNCTransSlider.Value = RegistryManager.Instance.TranslucentControlsTransparency;
				this.mLastSavedSliderValue = this.mNCTransSlider.Value;
				this.mNCTransparencyLevel.Text = ((int)(this.mNCTransSlider.Value * 100.0)).ToString(CultureInfo.InvariantCulture);
				if (RegistryManager.Instance.TranslucentControlsTransparency == 0.0)
				{
					this.mNCTranslucentControlsSliderButton.ImageName = "sidebar_overlay_inactive";
				}
				this.ParentWindow.mCommonHandler.OverlayStateChangedEvent += this.ParentWindow_OverlayStateChangedEvent;
			}
			else
			{
				this.mNCTransparencySlider.Visibility = Visibility.Collapsed;
			}
			this.FillProfileCombo();
			this.ProfileChanged();
			this.mSaveBtn.IsEnabled = false;
			this.mUndoBtn.IsEnabled = false;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00046044 File Offset: 0x00044244
		internal void InsertXYInScript(double x, double y)
		{
			string text = " " + x.ToString("00.00", CultureInfo.InvariantCulture) + " " + y.ToString("00.00", CultureInfo.InvariantCulture);
			int num = this.mScriptText.SelectionStart + text.Length;
			this.mScriptText.Text = this.mScriptText.Text.Insert(this.mScriptText.SelectionStart, text);
			this.mScriptText.SelectionStart = num;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x000460CC File Offset: 0x000442CC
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

		// Token: 0x06000C96 RID: 3222 RVA: 0x00046220 File Offset: 0x00044420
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

		// Token: 0x06000C97 RID: 3223 RVA: 0x0004627C File Offset: 0x0004447C
		public void FillProfileCombo()
		{
			this.OrderingControlSchemes();
			ComboBoxSchemeControl comboBoxSchemeControl = null;
			this.mSchemeComboBox.Items.Children.Clear();
			if (this.ParentWindow.SelectedConfig.ControlSchemes != null && this.ParentWindow.SelectedConfig.ControlSchemes.Count > 0)
			{
				this.mProfileHeader.Visibility = Visibility.Visible;
				using (Dictionary<string, IMControlScheme>.ValueCollection.Enumerator enumerator = this.ParentWindow.SelectedConfig.ControlSchemesDict.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IMControlScheme item = enumerator.Current;
						ComboBoxSchemeControl comboBoxSchemeControl2 = new ComboBoxSchemeControl(this.CanvasWindow, this.ParentWindow);
						comboBoxSchemeControl2.mSchemeName.Text = item.Name;
						comboBoxSchemeControl2.IsEnabled = true;
						if (item.Selected)
						{
							comboBoxSchemeControl = comboBoxSchemeControl2;
							BlueStacksUIBinding.BindColor(comboBoxSchemeControl2, global::System.Windows.Controls.Control.BackgroundProperty, "ContextMenuItemBackgroundSelectedColor");
						}
						if (item.BuiltIn || this.ParentWindow.SelectedConfig.ControlSchemes.Count((IMControlScheme x) => string.Equals(x.Name, item.Name, StringComparison.InvariantCulture)) == 2)
						{
							comboBoxSchemeControl2.mEditImg.Visibility = Visibility.Hidden;
							comboBoxSchemeControl2.mDeleteImg.Visibility = Visibility.Hidden;
						}
						if (item.IsBookMarked)
						{
							comboBoxSchemeControl2.mBookmarkImg.ImageName = "bookmarked";
						}
						this.mSchemeComboBox.Items.Children.Add(comboBoxSchemeControl2);
					}
				}
				if (comboBoxSchemeControl == null)
				{
					comboBoxSchemeControl = this.mSchemeComboBox.Items.Children[0] as ComboBoxSchemeControl;
					this.ParentWindow.SelectedConfig.ControlSchemesDict[comboBoxSchemeControl.mSchemeName.Text].Selected = true;
				}
				else
				{
					this.mSchemeComboBox.SelectedItem = comboBoxSchemeControl.mSchemeName.Text.ToString(CultureInfo.InvariantCulture);
					this.ParentWindow.SelectedConfig.SelectedControlScheme = this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeComboBox.SelectedItem];
					this.mSchemeComboBox.mName.Text = this.mSchemeComboBox.SelectedItem;
				}
			}
			else
			{
				BlueStacksUIBinding.Bind(this.CanvasWindow.SidebarWindow.mSchemeComboBox.mName, "Custom", "");
			}
			if (this.ParentWindow.OriginalLoadedConfig.ControlSchemes != null && this.ParentWindow.OriginalLoadedConfig.ControlSchemes.Count > 0)
			{
				this.mExport.IsEnabled = true;
			}
			else
			{
				this.mExport.IsEnabled = false;
			}
			this.mRevertBtn.IsEnabled = this.ParentWindow.SelectedConfig.ControlSchemes.Count((IMControlScheme x) => string.Equals(x.Name, this.ParentWindow.SelectedConfig.SelectedControlScheme.Name, StringComparison.InvariantCulture)) == 2;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0004655C File Offset: 0x0004475C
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

		// Token: 0x06000C99 RID: 3225 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void CustomPictureBox_MouseDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00009ECD File Offset: 0x000080CD
		private void UndoButton_Click(object sender, RoutedEventArgs e)
		{
			this.CloseWindow();
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00009F02 File Offset: 0x00008102
		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			KMManager.SaveIMActions(this.ParentWindow, false, false);
			this.mLastSavedSliderValue = this.mNCTransSlider.Value;
			this.FillProfileCombo();
			this.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_CHANGES_SAVED", ""));
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00046584 File Offset: 0x00044784
		internal void AddToastPopup(string message)
		{
			try
			{
				if (this.mToastPopup == null)
				{
					this.mToastPopup = new CustomToastPopupControl(this);
				}
				this.mToastPopup.Init(this, message, null, null, global::System.Windows.HorizontalAlignment.Center, VerticalAlignment.Bottom, null, 12, null, null, false);
				this.mToastPopup.ShowPopup(1.3);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in showing toast popup: " + ex.ToString());
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00009F3D File Offset: 0x0000813D
		private void AdvancedSettingsItemPanel_Tap(object sender, EventArgs e)
		{
			this.AddAdvancedControlToCanvas(sender as AdvancedSettingsItemPanel, true);
			KeymapCanvasWindow.sIsDirty = true;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00009F52 File Offset: 0x00008152
		private void AdvancedSettingsItemPanel_MouseDragStart(object sender, EventArgs e)
		{
			this.AddAdvancedControlToCanvas(sender as AdvancedSettingsItemPanel, false);
			base.Cursor = global::System.Windows.Input.Cursors.Arrow;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0004660C File Offset: 0x0004480C
		private void AddAdvancedControlToCanvas(AdvancedSettingsItemPanel sender, bool isTap = false)
		{
			if (this.ParentWindow.SelectedConfig.ControlSchemes.Count == 0)
			{
				KMManager.AddNewControlSchemeAndSelect(this.ParentWindow, null, false);
			}
			KMManager.CheckAndCreateNewScheme();
			if (!isTap)
			{
				base.Focus();
				base.Cursor = global::System.Windows.Input.Cursors.Hand;
			}
			KeyActionType actionType = sender.ActionType;
			IMAction imaction = Assembly.GetExecutingAssembly().CreateInstance(actionType.ToString()) as IMAction;
			KMManager.GetCanvasElement(this.ParentWindow, imaction, this.mCanvas, false);
			if (isTap)
			{
				List<IMAction> list = KMManager.ClearElement();
				this.CanvasWindow.AddNewCanvasElement(list, true);
				KMManager.ClearElement();
			}
			sender.ReatchedMouseMove();
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00009F6C File Offset: 0x0000816C
		private void mCanvas_PreviewMouseMove(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
			KMManager.RepositionCanvasElement();
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00009F73 File Offset: 0x00008173
		private void mCanvas_MouseUp(object sender, MouseButtonEventArgs e)
		{
			base.Cursor = global::System.Windows.Input.Cursors.Arrow;
			KMManager.ClearElement();
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x000466B0 File Offset: 0x000448B0
		private void mButtonsGrid_Loaded(object sender, RoutedEventArgs e)
		{
			base.MaxWidth = ((this.mButtonsGrid.ActualWidth < 320.0) ? 320.0 : this.mButtonsGrid.ActualWidth);
			base.MinWidth = base.MaxWidth;
			base.Left = ((this.CanvasWindow.SidebarWindowLeft == -1.0) ? (this.ParentWindow.Left + this.ParentWindow.ActualWidth - (double)(this.ParentWindow.EngineInstanceRegistry.IsSidebarVisible ? 60 : 0)) : this.CanvasWindow.SidebarWindowLeft);
			base.Top = ((this.CanvasWindow.SidebarWindowTop == -1.0) ? this.ParentWindow.Top : this.CanvasWindow.SidebarWindowTop);
			base.Height = this.ParentWindow.ActualHeight;
			Screen screen = Screen.FromHandle(new WindowInteropHelper(this).Handle);
			double sScalingFactor = MainWindow.sScalingFactor;
			Rectangle rectangle = new Rectangle((int)((double)screen.WorkingArea.X / sScalingFactor), (int)((double)screen.WorkingArea.Y / sScalingFactor), (int)((double)screen.WorkingArea.Width / sScalingFactor), (int)((double)screen.WorkingArea.Height / sScalingFactor));
			Rectangle rectangle2 = new Rectangle(new global::System.Drawing.Point((int)base.Left, (int)base.Top), new global::System.Drawing.Size((int)base.ActualWidth, (int)base.ActualHeight));
			if (!rectangle.Contains(rectangle2))
			{
				base.Left = (double)rectangle.Width - base.Width;
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00046850 File Offset: 0x00044A50
		public void ProfileChanged()
		{
			if (this.mSchemeComboBox.SelectedItem != null)
			{
				string selectedItem = this.mSchemeComboBox.SelectedItem;
				if (this.ParentWindow.SelectedConfig.ControlSchemesDict.ContainsKey(selectedItem))
				{
					if (!this.ParentWindow.SelectedConfig.ControlSchemesDict[selectedItem].Selected)
					{
						this.ParentWindow.SelectedConfig.SelectedControlScheme.Selected = false;
						foreach (object obj in this.mSchemeComboBox.Items.Children)
						{
							ComboBoxSchemeControl comboBoxSchemeControl = (ComboBoxSchemeControl)obj;
							if (comboBoxSchemeControl.mSchemeName.Text == this.ParentWindow.SelectedConfig.SelectedControlScheme.Name)
							{
								BlueStacksUIBinding.BindColor(comboBoxSchemeControl, global::System.Windows.Controls.Control.BackgroundProperty, "ComboBoxBackgroundColor");
								break;
							}
						}
						this.ParentWindow.SelectedConfig.SelectedControlScheme = this.ParentWindow.SelectedConfig.ControlSchemesDict[selectedItem];
						this.ParentWindow.SelectedConfig.SelectedControlScheme.Selected = true;
						KeymapCanvasWindow.sIsDirty = true;
					}
					this.CanvasWindow.Init();
				}
				this.mRevertBtn.IsEnabled = this.ParentWindow.SelectedConfig.ControlSchemes.Count((IMControlScheme x) => string.Equals(x.Name, this.ParentWindow.SelectedConfig.SelectedControlScheme.Name, StringComparison.InvariantCulture)) == 2;
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00009F86 File Offset: 0x00008186
		private void AdvancedGameControlWindow_Loaded(object sender, RoutedEventArgs e)
		{
			base.Activate();
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x000469D0 File Offset: 0x00044BD0
		private void AdvancedGameControlWindow_KeyDown(object sender, global::System.Windows.Input.KeyEventArgs e)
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
					if (string.Equals(shortcutKeys.ShortcutKey, text, StringComparison.InvariantCulture) && string.Equals(shortcutKeys.ShortcutName, "STRING_CONTROLS_EDITOR", StringComparison.InvariantCulture))
					{
						KMManager.CloseWindows();
					}
				}
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00046B08 File Offset: 0x00044D08
		private void OpenFolder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.UseShellExecute = true;
					if (!Directory.Exists(Path.Combine(RegistryStrings.InputMapperFolder, "UserFiles")))
					{
						process.StartInfo.FileName = RegistryStrings.InputMapperFolder;
					}
					else
					{
						process.StartInfo.FileName = Path.Combine(RegistryStrings.InputMapperFolder, "UserFiles");
					}
					process.Start();
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Some error in Open folder err: " + ex.ToString());
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00046BB4 File Offset: 0x00044DB4
		private void ExportBtn_Click(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("ExportKeymappingClicked", RegistryManager.Instance.UserGuid, KMManager.sPackageName, RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, RegistryManager.Instance.RegisteredEmail, null, null);
			if (this.ParentWindow.OriginalLoadedConfig.ControlSchemes.Count > 0)
			{
				this.mOverlayGrid.Visibility = Visibility.Visible;
				if (this.mExportSchemesWindow == null)
				{
					this.mExportSchemesWindow = new ExportSchemesWindow(this.CanvasWindow, this.ParentWindow)
					{
						Owner = this
					};
					this.mExportSchemesWindow.Init();
					this.mExportSchemesWindow.Show();
					return;
				}
			}
			else
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this, LocaleStrings.GetLocalizedString("STRING_NO_SCHEME_AVAILABLE", ""), 1.3, false);
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00046C90 File Offset: 0x00044E90
		private void ImportBtn_Click(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("ImportKeymappingClicked", RegistryManager.Instance.UserGuid, KMManager.sPackageName, RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, RegistryManager.Instance.Oem, RegistryManager.Instance.RegisteredEmail, null, null);
			this.mOverlayGrid.Visibility = Visibility.Visible;
			using (OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Multiselect = true,
				Filter = "Cfg files (*.cfg)|*.cfg"
			})
			{
				if (openFileDialog.ShowDialog() == global::System.Windows.Forms.DialogResult.OK)
				{
					this.mImportSchemesWindow = new ImportSchemesWindow(this.CanvasWindow, this.ParentWindow)
					{
						Owner = this
					};
					this.mImportSchemesWindow.Init(openFileDialog.FileName);
					this.mImportSchemesWindow.Show();
				}
				else
				{
					this.mOverlayGrid.Visibility = Visibility.Hidden;
					this.mImportSchemesWindow = null;
					base.Focus();
				}
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00009F8F File Offset: 0x0000818F
		private void mCloseScriptButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ToggleAGCWindowVisiblity(false);
			this.PopulateScriptTextBox();
			ClientStats.SendKeyMappingUIStatsAsync("button_clicked", KMManager.sPackageName, "script_close_click");
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00046D80 File Offset: 0x00044F80
		private void PopulateScriptTextBox()
		{
			if (this.mLastScriptActionItem != null)
			{
				IMAction imaction = this.mLastScriptActionItem.First<IMAction>();
				if (imaction.Type == KeyActionType.Script)
				{
					string text = string.Join(Environment.NewLine, (imaction as Script).Commands.ToArray());
					this.mScriptText.Text = text;
					KeymapCanvasWindow.sIsDirty = true;
				}
			}
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00009FB2 File Offset: 0x000081B2
		private void ShowHelpHyperlink_Click(object sender, RoutedEventArgs e)
		{
			BlueStacksUIUtils.OpenUrl(WebHelper.GetUrlWithParams(WebHelper.GetServerHost() + "/help_articles") + "&article=keymapping_script_faq");
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00046DD8 File Offset: 0x00044FD8
		private void mDoneScriptButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.mLastScriptActionItem != null)
			{
				IMAction imaction = this.mLastScriptActionItem.First<IMAction>();
				if (imaction.Type == KeyActionType.Script)
				{
					string[] array = this.mScriptText.Text.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
					if (!this.CheckIfScriptValid(array))
					{
						this.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_INVALID_SCRIPT_COMMANDS", ""));
						return;
					}
					(imaction as Script).Commands.ClearAddRange(array.ToList<string>());
				}
			}
			this.ToggleAGCWindowVisiblity(false);
			ClientStats.SendKeyMappingUIStatsAsync("button_clicked", KMManager.sPackageName, "script_done_click");
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00046E78 File Offset: 0x00045078
		private void NCTranslucentControlsSliderButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.mNCTransSlider.Value == 0.0)
			{
				this.mNCTransSlider.Value = this.mLastSliderValue;
				this.mNCTransparencyLevel.Text = ((int)(this.mNCTransSlider.Value * 100.0)).ToString(CultureInfo.InvariantCulture);
				if (this.mLastSliderValue > 0.0)
				{
					this.mNCTranslucentControlsSliderButton.ImageName = "sidebar_overlay";
				}
				RegistryManager.Instance.ShowKeyControlsOverlay = true;
			}
			else
			{
				this.mNCTranslucentControlsSliderButton.ImageName = "sidebar_overlay_inactive";
				double value = this.mNCTransSlider.Value;
				this.mNCTransSlider.Value = 0.0;
				this.mNCTransparencyLevel.Text = ((int)(this.mNCTransSlider.Value * 100.0)).ToString(CultureInfo.InvariantCulture);
				this.mLastSliderValue = value;
				RegistryManager.Instance.ShowKeyControlsOverlay = false;
			}
			KeymapCanvasWindow.sIsDirty = true;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00046F80 File Offset: 0x00045180
		private void NCTransparencySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			KMManager.ChangeTransparency(this.ParentWindow, this.mNCTransSlider.Value);
			if (this.mNCTransSlider.Value == 0.0)
			{
				this.ParentWindow_OverlayStateChangedEvent(false);
			}
			else
			{
				this.ParentWindow_OverlayStateChangedEvent(true);
			}
			this.mLastSliderValue = this.mNCTransSlider.Value;
			this.mNCTransparencyLevel.Text = ((int)(this.mNCTransSlider.Value * 100.0)).ToString(CultureInfo.InvariantCulture);
			if (this.mNCTransSlider.Value != RegistryManager.Instance.TranslucentControlsTransparency)
			{
				KeymapCanvasWindow.sIsDirty = true;
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00047028 File Offset: 0x00045228
		public void ParentWindow_OverlayStateChangedEvent(bool isEnabled)
		{
			if (isEnabled)
			{
				this.mNCTranslucentControlsSliderButton.ImageName = "sidebar_overlay";
				if (RegistryManager.Instance.TranslucentControlsTransparency == 0.0 && this.mLastSliderValue == 0.0)
				{
					RegistryManager.Instance.TranslucentControlsTransparency = 0.5;
					this.mNCTransSlider.Value = 0.5;
					this.mNCTransparencyLevel.Text = ((int)(this.mNCTransSlider.Value * 100.0)).ToString(CultureInfo.InvariantCulture);
				}
				else if (this.mNCTransSlider.Value == 0.0)
				{
					RegistryManager.Instance.TranslucentControlsTransparency = this.mLastSliderValue;
				}
				else
				{
					RegistryManager.Instance.TranslucentControlsTransparency = this.mNCTransSlider.Value;
				}
				RegistryManager.Instance.ShowKeyControlsOverlay = true;
				return;
			}
			this.mNCTranslucentControlsSliderButton.ImageName = "sidebar_overlay_inactive";
			RegistryManager.Instance.TranslucentControlsTransparency = 0.0;
			double value = this.mNCTransSlider.Value;
			this.mNCTransSlider.Value = 0.0;
			this.mNCTransparencyLevel.Text = "0";
			this.mLastSliderValue = value;
			RegistryManager.Instance.ShowKeyControlsOverlay = false;
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00009FD7 File Offset: 0x000081D7
		private void BrowserHelp_MouseEnter(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
			base.Cursor = global::System.Windows.Input.Cursors.Hand;
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00009FE4 File Offset: 0x000081E4
		private void BrowserHelp_MouseLeave(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
			base.Cursor = global::System.Windows.Input.Cursors.Arrow;
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00009FF1 File Offset: 0x000081F1
		private void Export_IsEnabledChanged(object _1, DependencyPropertyChangedEventArgs _2)
		{
			if (this.mExport.IsEnabled)
			{
				this.mExport.Opacity = 1.0;
				return;
			}
			this.mExport.Opacity = 0.4;
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0000A029 File Offset: 0x00008229
		private void KeySequenceScriptGrid_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			if (this.KeySequenceScriptGrid.Visibility == Visibility.Visible && !this.mScriptText.IsMouseOver)
			{
				this.mAdvancedGameControlBorder.Focus();
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0000A051 File Offset: 0x00008251
		private void BrowserHelp_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			BlueStacksUIUtils.OpenUrl(WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				WebHelper.GetServerHost(),
				"help_articles"
			})) + "&article=advanced_game_control");
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00047178 File Offset: 0x00045378
		private void RevertBtn_Click(object sender, RoutedEventArgs e)
		{
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			customMessageWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_RESET_TO_DEFAULT", "");
			customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_RESET_SCHEME_CHANGES", "");
			customMessageWindow.AddButton(ButtonColors.Red, "STRING_RESET", delegate(object o, EventArgs e)
			{
				string schemeName = this.ParentWindow.SelectedConfig.SelectedControlScheme.Name;
				bool isBookMarked = this.ParentWindow.SelectedConfig.SelectedControlScheme.IsBookMarked;
				this.ParentWindow.SelectedConfig.ControlSchemes.Remove(this.ParentWindow.SelectedConfig.SelectedControlScheme);
				IMControlScheme imcontrolScheme = this.ParentWindow.SelectedConfig.ControlSchemes.Where((IMControlScheme scheme) => string.Equals(scheme.Name, schemeName, StringComparison.InvariantCulture)).FirstOrDefault<IMControlScheme>();
				if (imcontrolScheme != null)
				{
					imcontrolScheme.Selected = true;
					this.ParentWindow.SelectedConfig.SelectedControlScheme = imcontrolScheme;
					this.ParentWindow.SelectedConfig.ControlSchemesDict[imcontrolScheme.Name] = imcontrolScheme;
					imcontrolScheme.IsBookMarked = isBookMarked;
					this.FillProfileCombo();
					this.ProfileChanged();
					this.mSaveBtn.IsEnabled = false;
					this.mUndoBtn.IsEnabled = false;
					KeymapCanvasWindow.sIsDirty = true;
					KMManager.SaveIMActions(this.ParentWindow, false, false);
					ClientStats.SendKeyMappingUIStatsAsync("advancedcontrols_reset", KMManager.sPackageName, "");
				}
			}, null, false, null);
			customMessageWindow.AddButton(ButtonColors.White, "STRING_CANCEL", delegate(object o, EventArgs e)
			{
			}, null, false, null);
			customMessageWindow.Owner = this.ParentWindow.mDimOverlay;
			customMessageWindow.ShowDialog();
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00047228 File Offset: 0x00045428
		private bool CheckIfScriptValid(string[] scriptCmds)
		{
			bool flag = false;
			try
			{
				JObject jobject = new JObject { 
				{
					"Commands",
					JArray.FromObject(scriptCmds.ToList<string>())
				} };
				flag = JObject.Parse((JToken.Parse(HTTPUtils.SendRequestToEngine("validateScriptCommands", new Dictionary<string, string> { 
				{
					"script",
					jobject.ToString(Formatting.None, new JsonConverter[0])
				} }, this.ParentWindow.mVmName, 0, null, false, 1, 0, "")) as JArray)[0].ToString())["success"].ToObject<bool>();
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x040007AC RID: 1964
		private MainWindow ParentWindow;

		// Token: 0x040007AD RID: 1965
		internal KeymapCanvasWindow CanvasWindow;

		// Token: 0x040007AE RID: 1966
		private CustomToastPopupControl mToastPopup;

		// Token: 0x040007AF RID: 1967
		internal ExportSchemesWindow mExportSchemesWindow;

		// Token: 0x040007B0 RID: 1968
		internal ImportSchemesWindow mImportSchemesWindow;

		// Token: 0x040007B1 RID: 1969
		internal double mLastSliderValue;

		// Token: 0x040007B2 RID: 1970
		internal double mLastSavedSliderValue;

		// Token: 0x040007B3 RID: 1971
		internal Dictionary<string, string> mScriptModeDictionary = new Dictionary<string, string>();

		// Token: 0x040007B4 RID: 1972
		internal List<IMAction> mLastScriptActionItem;
	}
}


