using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000C1 RID: 193
	public partial class MacroAddedDragControl : UserControl
	{
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00006EBF File Offset: 0x000050BF
		public MergeMacroWindow MergeMacroWindow
		{
			get
			{
				if (this.mMergeMacroWindow == null)
				{
					this.mMergeMacroWindow = Window.GetWindow(this) as MergeMacroWindow;
				}
				return this.mMergeMacroWindow;
			}
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00006EE0 File Offset: 0x000050E0
		public MacroAddedDragControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0002AD90 File Offset: 0x00028F90
		internal void Init()
		{
			this.mListBox.DataContext = this.MergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations;
			this.MergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations.CollectionChanged -= this.Items_CollectionChanged;
			this.MergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations.CollectionChanged += this.Items_CollectionChanged;
			this.Items_CollectionChanged(null, null);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0002AE04 File Offset: 0x00029004
		private void Items_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (this.MergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations.Count > 0)
			{
				this.mNoMergeMacroGrid.Visibility = Visibility.Collapsed;
				this.mListBox.Visibility = Visibility.Visible;
				return;
			}
			this.mNoMergeMacroGrid.Visibility = Visibility.Visible;
			this.mListBox.Visibility = Visibility.Collapsed;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0002AE5C File Offset: 0x0002905C
		private void ListBox_PreviewMouseMove(object sender, MouseEventArgs e)
		{
			Point position = e.GetPosition(null);
			Vector vector = this._dragStartPoint - position;
			if (e.LeftButton == MouseButtonState.Pressed && (Math.Abs(vector.X) > SystemParameters.MinimumHorizontalDragDistance || Math.Abs(vector.Y) > SystemParameters.MinimumVerticalDragDistance))
			{
				ListBoxItem listBoxItem = WpfUtils.FindVisualParent<ListBoxItem>((DependencyObject)e.OriginalSource);
				if (listBoxItem != null)
				{
					DragDrop.DoDragDrop(listBoxItem, listBoxItem.DataContext, DragDropEffects.Move);
				}
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00006EEE File Offset: 0x000050EE
		private void ListBoxItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			this._dragStartPoint = e.GetPosition(null);
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0002AED0 File Offset: 0x000290D0
		private void ListBoxItem_Drop(object sender, DragEventArgs e)
		{
			this.UnsetMarginDuringDrag(null);
			if (sender is ListBoxItem)
			{
				MergedMacroConfiguration mergedMacroConfiguration = e.Data.GetData(typeof(MergedMacroConfiguration)) as MergedMacroConfiguration;
				MergedMacroConfiguration mergedMacroConfiguration2 = ((ListBoxItem)sender).DataContext as MergedMacroConfiguration;
				int num = this.mListBox.Items.IndexOf(mergedMacroConfiguration);
				int num2 = this.mListBox.Items.IndexOf(mergedMacroConfiguration2);
				this.Move(mergedMacroConfiguration, num, num2);
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002AF48 File Offset: 0x00029148
		private void ListBoxItem_DragOver(object sender, DragEventArgs e)
		{
			if (sender is ListBoxItem)
			{
				MergedMacroConfiguration mergedMacroConfiguration = e.Data.GetData(typeof(MergedMacroConfiguration)) as MergedMacroConfiguration;
				ListBoxItem listBoxItem = (ListBoxItem)sender;
				MergedMacroConfiguration mergedMacroConfiguration2 = ((ListBoxItem)sender).DataContext as MergedMacroConfiguration;
				int num = this.mListBox.Items.IndexOf(mergedMacroConfiguration);
				int num2 = this.mListBox.Items.IndexOf(mergedMacroConfiguration2);
				if (num2 < num)
				{
					(listBoxItem.Template.FindName("mMainGrid", listBoxItem) as Grid).Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
				}
				else if (num2 > num)
				{
					(listBoxItem.Template.FindName("mMainGrid", listBoxItem) as Grid).Margin = new Thickness(0.0, -1.0, 0.0, 10.0);
				}
				else
				{
					(listBoxItem.Template.FindName("mMainGrid", listBoxItem) as Grid).Margin = new Thickness(0.0, -1.0, 0.0, 0.0);
				}
				this.UnsetMarginDuringDrag(listBoxItem);
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0002B09C File Offset: 0x0002929C
		private void UnsetMarginDuringDrag(ListBoxItem neglectItem = null)
		{
			foreach (object obj in ((IEnumerable)this.mListBox.Items))
			{
				ListBoxItem listBoxItem = this.mListBox.ItemContainerGenerator.ContainerFromItem(obj) as ListBoxItem;
				if (neglectItem == null || listBoxItem != neglectItem)
				{
					(listBoxItem.Template.FindName("mMainGrid", listBoxItem) as Grid).Margin = new Thickness(0.0, -1.0, 0.0, 0.0);
				}
			}
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0002B150 File Offset: 0x00029350
		private void Move(MergedMacroConfiguration source, int sourceIndex, int targetIndex)
		{
			if (sourceIndex < targetIndex)
			{
				ObservableCollection<MergedMacroConfiguration> observableCollection = this.mListBox.DataContext as ObservableCollection<MergedMacroConfiguration>;
				if (observableCollection != null)
				{
					observableCollection.Insert(targetIndex + 1, source);
					observableCollection.RemoveAt(sourceIndex);
					return;
				}
			}
			else
			{
				ObservableCollection<MergedMacroConfiguration> observableCollection2 = this.mListBox.DataContext as ObservableCollection<MergedMacroConfiguration>;
				if (observableCollection2 != null)
				{
					int num = sourceIndex + 1;
					if (observableCollection2.Count + 1 > num)
					{
						observableCollection2.Insert(targetIndex, source);
						observableCollection2.RemoveAt(num);
					}
				}
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0002B1BC File Offset: 0x000293BC
		private void ListBox_DragOver(object sender, DragEventArgs e)
		{
			ListBox listBox = sender as ListBox;
			ScrollViewer scrollViewer = WpfUtils.FindVisualChild<ScrollViewer>(listBox);
			double num = 15.0;
			double y = e.GetPosition(listBox).Y;
			double num2 = 10.0;
			if (y < num)
			{
				scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - num2);
				return;
			}
			if (y > listBox.ActualHeight - num)
			{
				scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + num2);
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0002B22C File Offset: 0x0002942C
		private void Group_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			CustomPictureBox customPictureBox = sender as CustomPictureBox;
			if (customPictureBox != null)
			{
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "merge_group", null, null, null, null, null);
				MergedMacroConfiguration mergedMacroConfiguration = customPictureBox.DataContext as MergedMacroConfiguration;
				int num = this.mListBox.Items.IndexOf(mergedMacroConfiguration);
				this.Merge(num, num - 1);
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002B294 File Offset: 0x00029494
		private void Merge(int sourceIndex, int targetIndex)
		{
			ObservableCollection<MergedMacroConfiguration> observableCollection = this.mListBox.DataContext as ObservableCollection<MergedMacroConfiguration>;
			if (observableCollection != null)
			{
				foreach (string text in observableCollection[sourceIndex].MacrosToRun)
				{
					observableCollection[targetIndex].MacrosToRun.Add(text);
				}
				observableCollection.RemoveAt(sourceIndex);
				MacroAddedDragControl.SetDefaultPropertiesForMergedMacroConfig(observableCollection[targetIndex]);
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0002B31C File Offset: 0x0002951C
		private void UnGroup_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			CustomPictureBox customPictureBox = sender as CustomPictureBox;
			if (customPictureBox != null)
			{
				MergedMacroConfiguration mergedMacroConfiguration = customPictureBox.DataContext as MergedMacroConfiguration;
				int num = this.mListBox.Items.IndexOf(mergedMacroConfiguration);
				this.UnMerge(mergedMacroConfiguration, num);
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00006EFD File Offset: 0x000050FD
		private static void SetDefaultPropertiesForMergedMacroConfig(MergedMacroConfiguration config)
		{
			config.LoopCount = 1;
			config.LoopInterval = 0;
			config.Acceleration = 1.0;
			config.DelayNextScript = 0;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002B35C File Offset: 0x0002955C
		private void UnMerge(MergedMacroConfiguration source, int sourceIndex)
		{
			ObservableCollection<MergedMacroConfiguration> observableCollection = this.mListBox.DataContext as ObservableCollection<MergedMacroConfiguration>;
			if (observableCollection != null)
			{
				MacroAddedDragControl.SetDefaultPropertiesForMergedMacroConfig(source);
				for (int i = 0; i < source.MacrosToRun.Count; i++)
				{
					string text = source.MacrosToRun[i];
					MergedMacroConfiguration mergedMacroConfiguration = new MergedMacroConfiguration();
					MergeMacroWindow mergeMacroWindow = this.MergeMacroWindow;
					int mAddedMacroTag = mergeMacroWindow.mAddedMacroTag;
					mergeMacroWindow.mAddedMacroTag = mAddedMacroTag + 1;
					mergedMacroConfiguration.Tag = mAddedMacroTag;
					MergedMacroConfiguration mergedMacroConfiguration2 = mergedMacroConfiguration;
					mergedMacroConfiguration2.MacrosToRun.Add(text);
					observableCollection.Insert(sourceIndex + i + 1, mergedMacroConfiguration2);
				}
				observableCollection.RemoveAt(sourceIndex);
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0002B3EC File Offset: 0x000295EC
		private void Remove_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			CustomPictureBox customPictureBox = sender as CustomPictureBox;
			if (customPictureBox != null)
			{
				MergedMacroConfiguration mergedMacroConfiguration = customPictureBox.DataContext as MergedMacroConfiguration;
				int num = this.mListBox.Items.IndexOf(mergedMacroConfiguration);
				(this.mListBox.DataContext as ObservableCollection<MergedMacroConfiguration>).RemoveAt(num);
				this.MergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations.Remove(mergedMacroConfiguration);
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0002B450 File Offset: 0x00029650
		private void Settings_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			CustomPictureBox customPictureBox = sender as CustomPictureBox;
			if (customPictureBox != null)
			{
				ListBoxItem listBoxItem = WpfUtils.FindVisualParent<ListBoxItem>(customPictureBox);
				MergedMacroConfiguration mergedMacroConfiguration = listBoxItem.DataContext as MergedMacroConfiguration;
				mergedMacroConfiguration.IsSettingsVisible = !mergedMacroConfiguration.IsSettingsVisible;
				(listBoxItem.Template.FindName("mMacroSettingsImage", listBoxItem) as CustomPictureBox).ImageName = (mergedMacroConfiguration.IsSettingsVisible ? "outline_settings_collapse" : "outline_settings_expand");
				ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, mergedMacroConfiguration.IsSettingsVisible ? "merge_dropdown_expand" : "merge_dropdown_collapse", null, null, null, null, null);
				foreach (object obj in ((IEnumerable)this.mListBox.Items))
				{
					ListBoxItem listBoxItem2 = this.mListBox.ItemContainerGenerator.ContainerFromItem(obj) as ListBoxItem;
					if (listBoxItem2 != listBoxItem)
					{
						(listBoxItem2.DataContext as MergedMacroConfiguration).IsSettingsVisible = false;
						(listBoxItem2.Template.FindName("mMacroSettingsImage", listBoxItem2) as CustomPictureBox).ImageName = "outline_settings_expand";
					}
				}
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00006F23 File Offset: 0x00005123
		private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			e.Handled = !this.IsTextAllowed(e.Text);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0002B590 File Offset: 0x00029790
		private void NumericTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
		{
			if (e.DataObject.GetDataPresent(typeof(string)))
			{
				string text = (string)e.DataObject.GetData(typeof(string));
				if (!this.IsTextAllowed(text))
				{
					e.CancelCommand();
					return;
				}
			}
			else
			{
				e.CancelCommand();
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00006F3A File Offset: 0x0000513A
		private void NumericTextBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Space)
			{
				e.Handled = true;
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00006F4D File Offset: 0x0000514D
		private bool IsTextAllowed(string text)
		{
			return new Regex("^[0-9]+$").IsMatch(text) && text.IndexOf(' ') == -1;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00006F6E File Offset: 0x0000516E
		private void MacroAddDragControl_Loaded(object sender, RoutedEventArgs e)
		{
			this.mListBox.DataContext = this.MergeMacroWindow.MergedMacroRecording.MergedMacroConfigurations;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0002B5E8 File Offset: 0x000297E8
		private void LoopCountTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			CustomTextBox customTextBox = sender as CustomTextBox;
			customTextBox.InputTextValidity = ((string.IsNullOrEmpty(customTextBox.Text) || customTextBox.Text == "0") ? TextValidityOptions.Error : TextValidityOptions.Success);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00006F8B File Offset: 0x0000518B
		private void MacroName_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			(sender as TextBlock).SetTextblockTooltip();
		}

		// Token: 0x04000425 RID: 1061
		private MergeMacroWindow mMergeMacroWindow;

		// Token: 0x04000426 RID: 1062
		private Point _dragStartPoint;
	}
}


