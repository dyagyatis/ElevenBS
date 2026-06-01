using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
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
	// Token: 0x020000B1 RID: 177
	public partial class AutoCompleteComboBox : UserControl
	{
		// Token: 0x06000717 RID: 1815 RVA: 0x000279E4 File Offset: 0x00025BE4
		public AutoCompleteComboBox()
		{
			this.InitializeComponent();
			this.mAutoComboBox.IsDropDownOpen = false;
			this.mAutoComboBox.Loaded += delegate
			{
				TextBox textBox = this.mAutoComboBox.Template.FindName("PART_EditableTextBox", this.mAutoComboBox) as TextBox;
				if (textBox != null)
				{
					textBox.TextChanged += this.EditTextBox_TextChanged;
				}
			};
			this.mAutoComboBox.DropDownOpened += this.MAutoComboBox_DropDownOpened;
			EventManager.RegisterClassHandler(typeof(TextBox), UIElement.KeyUpEvent, new RoutedEventHandler(this.DeselectText));
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00027A64 File Offset: 0x00025C64
		private void DeselectText(object sender, RoutedEventArgs e)
		{
			TextBox textBox = e.OriginalSource as TextBox;
			if (textBox != null && textBox.Text.Length < 2)
			{
				textBox.SelectionLength = 0;
				textBox.SelectionStart = 1;
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00027A9C File Offset: 0x00025C9C
		private void EditTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			if (Keyboard.IsKeyDown(Key.Down))
			{
				e.Handled = true;
				return;
			}
			TextBox textBox = sender as TextBox;
			this.mAutoComboBox_TextChanged(textBox.Text);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00006A34 File Offset: 0x00004C34
		private void MAutoComboBox_DropDownOpened(object sender, EventArgs e)
		{
			this.mAutoComboBox.SelectedItem = null;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00027AD0 File Offset: 0x00025CD0
		public void AddItems(string key)
		{
			ComboBoxItem comboBoxItem = new ComboBoxItem
			{
				Content = key
			};
			this.mAutoComboBox.Items.Add(comboBoxItem);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00006A42 File Offset: 0x00004C42
		public void AddSuggestions(List<string> listOfSuggestions)
		{
			this.mListData.Clear();
			this.mListData = listOfSuggestions;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00027AFC File Offset: 0x00025CFC
		private void mAutoComboBox_TextChanged(string msg)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(msg))
			{
				this.mAutoComboBox.IsDropDownOpen = false;
			}
			this.mAutoComboBox.Items.Clear();
			foreach (string text in this.mListData)
			{
				if (text.StartsWith(msg, StringComparison.InvariantCultureIgnoreCase))
				{
					this.AddItems(text);
					flag = true;
				}
			}
			if (flag)
			{
				this.mAutoComboBox.IsDropDownOpen = true;
				return;
			}
			this.mAutoComboBox.IsDropDownOpen = false;
		}

		// Token: 0x040003C2 RID: 962
		private List<string> mListData = new List<string>();
	}
}
