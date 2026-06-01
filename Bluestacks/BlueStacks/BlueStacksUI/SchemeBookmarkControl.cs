using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000C2 RID: 194
	public partial class SchemeBookmarkControl : UserControl
	{
		// Token: 0x060007B9 RID: 1977 RVA: 0x0002B910 File Offset: 0x00029B10
		public SchemeBookmarkControl(IMControlScheme scheme, MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			this.mSchemeName.Text = ((scheme != null) ? scheme.Name : null);
			if (scheme.Selected)
			{
				this.mCheckbox.ImageName = "radio_selected";
				BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "ContextMenuItemBackgroundSelectedColor");
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00006F99 File Offset: 0x00005199
		private void UserControl_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0002B970 File Offset: 0x00029B70
		private void UserControl_MouseLeave(object sender, MouseEventArgs e)
		{
			if (this.ParentWindow.SelectedConfig.SelectedControlScheme != null && this.mSchemeName.Text != this.ParentWindow.SelectedConfig.SelectedControlScheme.Name)
			{
				BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "ComboBoxBackgroundColor");
				return;
			}
			BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "ContextMenuItemBackgroundSelectedColor");
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0002B9D8 File Offset: 0x00029BD8
		private void UserControl_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			if (this.mCheckbox.ImageName == "radio_unselected")
			{
				foreach (object obj in this.ParentWindow.mSidebar.mBookmarkedSchemesStackPanel.Children)
				{
					SchemeBookmarkControl schemeBookmarkControl = (SchemeBookmarkControl)obj;
					schemeBookmarkControl.mCheckbox.ImageName = "radio_unselected";
					BlueStacksUIBinding.BindColor(schemeBookmarkControl, Control.BackgroundProperty, "ComboBoxBackgroundColor");
				}
				this.mCheckbox.ImageName = "radio_selected";
				BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "SelectedTabBackgroundColor");
				KMManager.SelectSchemeIfPresent(this.ParentWindow, this.mSchemeName.Text, "bookmark", true);
			}
		}

		// Token: 0x0400042A RID: 1066
		private MainWindow ParentWindow;
	}
}
