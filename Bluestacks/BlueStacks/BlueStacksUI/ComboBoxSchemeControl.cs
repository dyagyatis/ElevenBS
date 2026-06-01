using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000157 RID: 343
	public partial class ComboBoxSchemeControl : UserControl
	{
		// Token: 0x06000E38 RID: 3640 RVA: 0x0000ABFE File Offset: 0x00008DFE
		public ComboBoxSchemeControl(KeymapCanvasWindow window, MainWindow mainWindow)
		{
			this.CanvasWindow = window;
			this.ParentWindow = mainWindow;
			this.InitializeComponent();
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00059238 File Offset: 0x00057438
		private void Bookmark_img_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.mSchemeName.IsReadOnly)
			{
				this.HandleNameEdit(this);
			}
			if (this.ParentWindow.SelectedConfig.ControlSchemesDict.ContainsKey(this.mSchemeName.Text))
			{
				IMControlScheme imcontrolScheme = this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeName.Text];
				if (imcontrolScheme.IsBookMarked)
				{
					imcontrolScheme.IsBookMarked = false;
					this.mBookmarkImg.ImageName = "bookmark";
				}
				else
				{
					List<IMControlScheme> controlSchemes = this.ParentWindow.SelectedConfig.ControlSchemes;
					bool flag;
					if (controlSchemes == null)
					{
						flag = false;
					}
					else
					{
						flag = controlSchemes.Count((IMControlScheme scheme) => scheme.IsBookMarked) < 5;
					}
					if (flag)
					{
						imcontrolScheme.IsBookMarked = true;
						this.mBookmarkImg.ImageName = "bookmarked";
					}
					else
					{
						this.CanvasWindow.SidebarWindow.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_BOOKMARK_SCHEMES_WARNING", ""));
					}
				}
				this.CanvasWindow.SidebarWindow.FillProfileCombo();
				KeymapCanvasWindow.sIsDirty = true;
			}
			e.Handled = true;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x00059358 File Offset: 0x00057558
		private void EditImg_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.mEditImg.Visibility = Visibility.Collapsed;
			this.mSaveImg.Visibility = Visibility.Visible;
			this.mOldSchemeName = this.mSchemeName.Text;
			this.mSchemeName.Focusable = true;
			this.mSchemeName.IsReadOnly = false;
			this.mSchemeName.CaretIndex = this.mSchemeName.Text.Length;
			this.mSchemeName.Focus();
			e.Handled = true;
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0000AC1A File Offset: 0x00008E1A
		private void SaveImg_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.HandleNameEdit(this);
			e.Handled = true;
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x000593D4 File Offset: 0x000575D4
		private bool EditedNameIsAllowed(string text, ComboBoxSchemeControl toBeRenamedControl)
		{
			if (string.IsNullOrEmpty(text.Trim()))
			{
				this.ParentWindow.mCommonHandler.AddToastPopup(this.CanvasWindow.SidebarWindow, LocaleStrings.GetLocalizedString("STRING_INVALID_SCHEME_NAME", ""), 1.3, false);
				return false;
			}
			foreach (object obj in this.CanvasWindow.SidebarWindow.mSchemeComboBox.Items.Children)
			{
				ComboBoxSchemeControl comboBoxSchemeControl = (ComboBoxSchemeControl)obj;
				if (comboBoxSchemeControl.mSchemeName.Text.ToLower(CultureInfo.InvariantCulture).Trim() == text.ToLower(CultureInfo.InvariantCulture).Trim() && comboBoxSchemeControl != toBeRenamedControl)
				{
					this.ParentWindow.mCommonHandler.AddToastPopup(this.CanvasWindow.SidebarWindow, LocaleStrings.GetLocalizedString("STRING_INVALID_SCHEME_NAME", ""), 1.3, false);
					return false;
				}
				if (comboBoxSchemeControl.mSchemeName.Text.Trim().IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", new object[]
					{
						LocaleStrings.GetLocalizedString("STRING_SCHEME_INVALID_CHARACTERS", ""),
						Environment.NewLine,
						"\\ / : * ? \" < > |"
					});
					this.ParentWindow.mCommonHandler.AddToastPopup(this.CanvasWindow.SidebarWindow, text2, 3.0, false);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00059584 File Offset: 0x00057784
		private void CopyImg_MouseDown(object sender, MouseButtonEventArgs e)
		{
			bool flag = false;
			foreach (object obj in this.CanvasWindow.SidebarWindow.mSchemeComboBox.Items.Children)
			{
				ComboBoxSchemeControl comboBoxSchemeControl = (ComboBoxSchemeControl)obj;
				if (!comboBoxSchemeControl.mSchemeName.IsReadOnly)
				{
					this.HandleNameEdit(comboBoxSchemeControl);
					flag = true;
					e.Handled = true;
					break;
				}
			}
			if (!flag)
			{
				KMManager.AddNewControlSchemeAndSelect(this.ParentWindow, this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeName.Text], true);
			}
			e.Handled = true;
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x00059644 File Offset: 0x00057844
		private void DeleteImg_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.mSchemeName.IsReadOnly)
			{
				this.HandleNameEdit(this);
			}
			if (!this.ParentWindow.EngineInstanceRegistry.ShowSchemeDeletePopup)
			{
				this.DeleteControlScheme();
				e.Handled = true;
				return;
			}
			this.mDeleteScriptMessageWindow = new CustomMessageWindow();
			this.mDeleteScriptMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DELETE_SCHEME", "");
			this.mDeleteScriptMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_DELETE_SCHEME_CONFIRMATION", "");
			this.mDeleteScriptMessageWindow.CheckBox.Content = LocaleStrings.GetLocalizedString("STRING_DOWNLOAD_GOOGLE_APP_POPUP_STRING_04", "");
			this.mDeleteScriptMessageWindow.CheckBox.Visibility = Visibility.Visible;
			this.mDeleteScriptMessageWindow.CheckBox.IsChecked = new bool?(false);
			this.mDeleteScriptMessageWindow.AddButton(ButtonColors.Blue, LocaleStrings.GetLocalizedString("STRING_DELETE", ""), new EventHandler(this.UpdateSettingsAndDeleteScheme), null, false, null);
			this.mDeleteScriptMessageWindow.AddButton(ButtonColors.White, LocaleStrings.GetLocalizedString("STRING_CANCEL", ""), delegate(object o, EventArgs evt)
			{
				KeymapCanvasWindow.sIsDirty = false;
				GuidanceWindow.sIsDirty = false;
			}, null, false, null);
			this.mDeleteScriptMessageWindow.CloseButtonHandle(delegate(object o, EventArgs evt)
			{
			}, null);
			this.mDeleteScriptMessageWindow.Owner = this.CanvasWindow;
			this.mDeleteScriptMessageWindow.ShowDialog();
			e.Handled = true;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x000597CC File Offset: 0x000579CC
		private void UpdateSettingsAndDeleteScheme(object sender, EventArgs e)
		{
			this.ParentWindow.EngineInstanceRegistry.ShowSchemeDeletePopup = !this.mDeleteScriptMessageWindow.CheckBox.IsChecked.Value;
			this.mDeleteScriptMessageWindow = null;
			this.DeleteControlScheme();
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x00059814 File Offset: 0x00057A14
		private void DeleteControlScheme()
		{
			if (this.ParentWindow.SelectedConfig.ControlSchemesDict.ContainsKey(this.mSchemeName.Text) && !this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeName.Text].BuiltIn)
			{
				if (this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeName.Text].Selected)
				{
					this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeName.Text].Selected = false;
					if (this.ParentWindow.SelectedConfig.ControlSchemes.Count > 1)
					{
						if (this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem == (this.CanvasWindow.SidebarWindow.mSchemeComboBox.Items.Children[0] as ComboBoxSchemeControl).mSchemeName.Text.ToString(CultureInfo.InvariantCulture))
						{
							this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem = (this.CanvasWindow.SidebarWindow.mSchemeComboBox.Items.Children[1] as ComboBoxSchemeControl).mSchemeName.Text.ToString(CultureInfo.InvariantCulture);
						}
						else
						{
							this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem = (this.CanvasWindow.SidebarWindow.mSchemeComboBox.Items.Children[0] as ComboBoxSchemeControl).mSchemeName.Text.ToString(CultureInfo.InvariantCulture);
						}
						this.ParentWindow.SelectedConfig.ControlSchemesDict[this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem].Selected = true;
						this.CanvasWindow.SidebarWindow.mSchemeComboBox.mName.Text = this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem;
						this.ParentWindow.SelectedConfig.SelectedControlScheme = this.ParentWindow.SelectedConfig.ControlSchemesDict[this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem];
						this.CanvasWindow.SidebarWindow.ProfileChanged();
					}
					else
					{
						this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem = null;
						BlueStacksUIBinding.Bind(this.CanvasWindow.SidebarWindow.mSchemeComboBox.mName, "Custom", "");
					}
				}
				this.ParentWindow.SelectedConfig.ControlSchemes.Remove(this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeName.Text]);
				this.ParentWindow.SelectedConfig.ControlSchemesDict.Remove(this.mSchemeName.Text);
				ComboBoxSchemeControl comboBoxSchemeControlFromName = KMManager.GetComboBoxSchemeControlFromName(this.mSchemeName.Text);
				if (comboBoxSchemeControlFromName != null)
				{
					this.CanvasWindow.SidebarWindow.mSchemeComboBox.Items.Children.Remove(comboBoxSchemeControlFromName);
				}
				KeymapCanvasWindow.sIsDirty = true;
				this.CanvasWindow.SidebarWindow.FillProfileCombo();
				if (this.ParentWindow.SelectedConfig.ControlSchemes.Count == 0)
				{
					this.CanvasWindow.ClearWindow();
				}
			}
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x00059B78 File Offset: 0x00057D78
		private void ComboBoxItem_MouseDown(object sender, MouseButtonEventArgs e)
		{
			bool flag = false;
			foreach (object obj in this.CanvasWindow.SidebarWindow.mSchemeComboBox.Items.Children)
			{
				ComboBoxSchemeControl comboBoxSchemeControl = (ComboBoxSchemeControl)obj;
				if (!comboBoxSchemeControl.mSchemeName.IsReadOnly)
				{
					this.HandleNameEdit(comboBoxSchemeControl);
					flag = true;
					e.Handled = true;
					break;
				}
			}
			if (!flag)
			{
				if (this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem == this.mSchemeName.Text)
				{
					this.CanvasWindow.SidebarWindow.mSchemeComboBox.mItems.IsOpen = false;
					return;
				}
				if (this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem != null)
				{
					this.ParentWindow.SelectedConfig.ControlSchemesDict[this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem].Selected = false;
				}
				this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeName.Text].Selected = true;
				this.ParentWindow.SelectedConfig.ControlSchemesDict[this.ParentWindow.SelectedConfig.SelectedControlScheme.Name].Selected = false;
				this.ParentWindow.SelectedConfig.SelectedControlScheme = this.ParentWindow.SelectedConfig.ControlSchemesDict[this.mSchemeName.Text];
				this.CanvasWindow.SidebarWindow.FillProfileCombo();
				this.CanvasWindow.SidebarWindow.ProfileChanged();
				this.CanvasWindow.SidebarWindow.mSchemeComboBox.mItems.IsOpen = false;
				KeymapCanvasWindow.sIsDirty = true;
				KMManager.SendSchemeChangedStats(this.ParentWindow, "controls_editor");
			}
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x00006F99 File Offset: 0x00005199
		private void ComboBoxItem_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x00059D68 File Offset: 0x00057F68
		private void ComboBoxItem_MouseLeave(object sender, MouseEventArgs e)
		{
			if (this.mSchemeName.Text != this.CanvasWindow.SidebarWindow.mSchemeComboBox.SelectedItem)
			{
				BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "ComboBoxBackgroundColor");
				return;
			}
			BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "ContextMenuItemBackgroundSelectedColor");
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0000AC2A File Offset: 0x00008E2A
		private void ComboBoxItem_LostFocus(object sender, RoutedEventArgs e)
		{
			if (this.mSchemeName.Focusable)
			{
				this.HandleNameEdit(this);
			}
			e.Handled = true;
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x00059DC0 File Offset: 0x00057FC0
		private void HandleNameEdit(ComboBoxSchemeControl control)
		{
			control.mEditImg.Visibility = Visibility.Visible;
			control.mSaveImg.Visibility = Visibility.Collapsed;
			if (this.EditedNameIsAllowed(control.mSchemeName.Text, control))
			{
				if (this.ParentWindow.SelectedConfig.ControlSchemesDict.ContainsKey(control.mOldSchemeName))
				{
					IMControlScheme imcontrolScheme = this.ParentWindow.SelectedConfig.ControlSchemesDict[control.mOldSchemeName];
					imcontrolScheme.Name = control.mSchemeName.Text.Trim();
					this.ParentWindow.SelectedConfig.ControlSchemesDict.Remove(control.mOldSchemeName);
					this.ParentWindow.SelectedConfig.ControlSchemesDict.Add(imcontrolScheme.Name, imcontrolScheme);
					this.CanvasWindow.SidebarWindow.FillProfileCombo();
					KeymapCanvasWindow.sIsDirty = true;
				}
			}
			else
			{
				control.mSchemeName.Text = control.mOldSchemeName;
			}
			control.mSchemeName.Focusable = false;
			control.mSchemeName.IsReadOnly = true;
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0000AC47 File Offset: 0x00008E47
		private void MSchemeName_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Return)
			{
				this.HandleNameEdit(this);
			}
		}

		// Token: 0x04000918 RID: 2328
		private KeymapCanvasWindow CanvasWindow;

		// Token: 0x04000919 RID: 2329
		private MainWindow ParentWindow;

		// Token: 0x0400091A RID: 2330
		private CustomMessageWindow mDeleteScriptMessageWindow;

		// Token: 0x0400091B RID: 2331
		internal string mOldSchemeName;
	}
}
