using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000163 RID: 355
	public partial class SchemeComboBox : UserControl
	{
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x0000AF29 File Offset: 0x00009129
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x0000AF31 File Offset: 0x00009131
		public string mSelectedItem { get; set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x0000AF3A File Offset: 0x0000913A
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x0000AF42 File Offset: 0x00009142
		public string SelectedItem
		{
			get
			{
				return this.mSelectedItem;
			}
			set
			{
				this.mSelectedItem = value;
			}
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x0000AF4B File Offset: 0x0000914B
		public SchemeComboBox()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x0000AF59 File Offset: 0x00009159
		private void OnRequestBringIntoView(object sender, RequestBringIntoViewEventArgs e)
		{
			if (Keyboard.IsKeyDown(Key.Down) || Keyboard.IsKeyDown(Key.Up))
			{
				return;
			}
			e.Handled = true;
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void ComboBoxItem_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x0000AF75 File Offset: 0x00009175
		private void ComboBoxItem_Selected(object sender, RoutedEventArgs e)
		{
			((ComboBoxSchemeControl)sender).mBookmarkImg.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x0000AF88 File Offset: 0x00009188
		private void NewProfile_MouseDown(object sender, MouseButtonEventArgs e)
		{
			KMManager.AddNewControlSchemeAndSelect(BlueStacksUIUtils.LastActivatedWindow, null, true);
			KMManager.CanvasWindow.ClearWindow();
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0000AFA0 File Offset: 0x000091A0
		private void NewProfile_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this.NewProfile, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x0000AFB7 File Offset: 0x000091B7
		private void NewProfile_MouseLeave(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this.NewProfile, Panel.BackgroundProperty, "ComboBoxBackgroundColor");
		}

		// Token: 0x0400096D RID: 2413
		public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(string), typeof(ComboBoxSchemeControl), new UIPropertyMetadata(string.Empty));
	}
}
