using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000174 RID: 372
	public partial class CFGReorderWindow : CustomWindow
	{
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x0000B118 File Offset: 0x00009318
		public static CFGReorderWindow Instance
		{
			get
			{
				if (CFGReorderWindow.mInstance == null)
				{
					CFGReorderWindow.mInstance = new CFGReorderWindow();
				}
				return CFGReorderWindow.mInstance;
			}
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0005F328 File Offset: 0x0005D528
		public CFGReorderWindow()
		{
			this.InitializeComponent();
			base.Closing += this.CFGReorderWindow_Closing;
			base.Owner = BlueStacksUIUtils.DictWindows[Strings.CurrentDefaultVmName];
			base.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0005F388 File Offset: 0x0005D588
		private void ClearState()
		{
			this.mCurrentlySelectedCFG = null;
			this.mLoadedCFGDict.Clear();
			this.mLoadedCFGsListView.Items.Clear();
			this.mSchemeTreeMapping.Clear();
			this.ClearIMLists();
			this.mLoadedCFGsListView.Visibility = Visibility.Collapsed;
			this.mSchemesListView.Visibility = Visibility.Collapsed;
			this.mIMActionsTreeView.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0000B130 File Offset: 0x00009330
		private void ClearIMLists()
		{
			this.mSchemesList = new ObservableCollection<IMControlScheme>();
			this.ClearIMActionsTree();
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0000B143 File Offset: 0x00009343
		private void ClearIMActionsTree()
		{
			this.mIMActionsTreeView.Items.Clear();
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0000B155 File Offset: 0x00009355
		private void CFGReorderWindow_Closing(object sender, CancelEventArgs e)
		{
			e.Cancel = true;
			base.Hide();
			this.ClearState();
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0005F3EC File Offset: 0x0005D5EC
		private void LoadCFGButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ClearState();
			List<string> list = new List<string>();
			string text = Path.Combine(RegistryStrings.InputMapperFolder, "UserFiles");
			if (!Directory.Exists(text) || Directory.GetFileSystemEntries(text).Length == 0)
			{
				text = RegistryStrings.InputMapperFolder;
			}
			using (OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "BlueStacks keyboard controls (*.cfg)|*.cfg",
				InitialDirectory = text,
				Multiselect = true,
				RestoreDirectory = true
			})
			{
				if (openFileDialog.ShowDialog() == global::System.Windows.Forms.DialogResult.OK)
				{
					foreach (string text2 in openFileDialog.FileNames)
					{
						if (!this.CheckValidCFGAndLoad(text2))
						{
							list.Add(Path.GetFileNameWithoutExtension(text2));
						}
					}
					if (list.Count > 0)
					{
						global::System.Windows.MessageBox.Show("The following CFG files could not be loaded.\n" + string.Join("\n", list.ToArray()));
					}
					if (this.mLoadedCFGDict.Count > 0)
					{
						this.InitCFGList();
						this.mLoadedCFGsListView.Visibility = Visibility.Visible;
						this.mLoadedCFGsListView.SelectedIndex = 0;
					}
				}
			}
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0005F508 File Offset: 0x0005D708
		private bool CheckValidCFGAndLoad(string filePath)
		{
			bool flag = false;
			try
			{
				IMConfig imconfig = JsonConvert.DeserializeObject<IMConfig>(File.ReadAllText(filePath), Utils.GetSerializerSettings());
				flag = true;
				this.mLoadedCFGDict.Add(filePath, imconfig);
			}
			catch (Exception ex)
			{
				Logger.Error("Failed to read cfg file... filepath: " + filePath + " Err : " + ex.Message);
			}
			return flag;
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0005F568 File Offset: 0x0005D768
		private List<IMAction> GetFinalListOfActions(Dictionary<string, List<IMAction>> dict)
		{
			List<IMAction> list = new List<IMAction>();
			foreach (string text in dict.Keys)
			{
				foreach (IMAction imaction in dict[text])
				{
					imaction.GuidanceCategory = text;
					list.Add(imaction);
				}
			}
			return list;
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0005F608 File Offset: 0x0005D808
		private void SaveCFGButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			foreach (object obj in ((IEnumerable)this.mLoadedCFGsListView.Items))
			{
				global::System.Windows.Controls.ListViewItem listViewItem = (global::System.Windows.Controls.ListViewItem)obj;
				if (listViewItem.Content.ToString().EndsWith("* (modified)", StringComparison.InvariantCulture))
				{
					try
					{
						string text = listViewItem.Tag.ToString();
						IMConfig imconfig = this.mLoadedCFGDict[text];
						List<IMControlScheme> list = new List<IMControlScheme>();
						foreach (IMControlScheme imcontrolScheme in imconfig.ControlSchemes)
						{
							IMControlScheme imcontrolScheme2 = imcontrolScheme.DeepCopy();
							imcontrolScheme2.SetGameControls(this.GetFinalListOfActions(this.mSchemeTreeMapping[imconfig][imcontrolScheme]));
							list.Add(imcontrolScheme2);
						}
						imconfig.ControlSchemes = list;
						JsonSerializerSettings serializerSettings = Utils.GetSerializerSettings();
						serializerSettings.Formatting = Formatting.Indented;
						this.WriteFile(text, JsonConvert.SerializeObject(imconfig, serializerSettings));
						listViewItem.Content = listViewItem.Content.ToString().TrimEnd("* (modified)".ToCharArray());
					}
					catch (Exception ex)
					{
						string text2 = string.Format("Couldn't write to file: {0}, Ex: {1}", listViewItem.Tag.ToString(), ex);
						Logger.Error(text2);
						global::System.Windows.MessageBox.Show(text2);
					}
				}
			}
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0005F7B4 File Offset: 0x0005D9B4
		private void WriteFile(string fullFilePath, string output)
		{
			string text = fullFilePath + ".tmp";
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.WriteAllText(text, output);
			if (File.Exists(fullFilePath))
			{
				File.Delete(fullFilePath);
			}
			File.Move(text, fullFilePath);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0005F7F8 File Offset: 0x0005D9F8
		private T FindVisualParent<T>(DependencyObject child) where T : DependencyObject
		{
			DependencyObject parent = VisualTreeHelper.GetParent(child);
			if (parent == null)
			{
				return default(T);
			}
			T t = parent as T;
			if (t != null)
			{
				return t;
			}
			return this.FindVisualParent<T>(parent);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0005F838 File Offset: 0x0005DA38
		private void MapTreeViewFromDict(Dictionary<string, List<IMAction>> dict)
		{
			foreach (string text in dict.Keys)
			{
				TreeViewItem treeViewItem = new TreeViewItem();
				treeViewItem.Header = text;
				foreach (IMAction imaction in dict[text])
				{
					TreeViewItem treeViewItem2 = new TreeViewItem();
					treeViewItem2.Header = CFGReorderWindow.GetGuidanceFromIMAction(imaction.Guidance.Values);
					treeViewItem2.Tag = imaction;
					treeViewItem.Items.Add(treeViewItem2);
				}
				this.mIMActionsTreeView.Items.Add(treeViewItem);
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0005F91C File Offset: 0x0005DB1C
		private void BuildIMActionsTree()
		{
			if (this.mSchemeTreeMapping.ContainsKey(this.mCurrentlySelectedCFG) && this.mSchemeTreeMapping[this.mCurrentlySelectedCFG].ContainsKey(this.mCurrentlySelectedScheme))
			{
				this.MapTreeViewFromDict(this.mSchemeTreeMapping[this.mCurrentlySelectedCFG][this.mCurrentlySelectedScheme]);
				return;
			}
			foreach (IMControlScheme imcontrolScheme in this.mCurrentlySelectedCFG.ControlSchemes)
			{
				Dictionary<string, List<IMAction>> dictionary = new Dictionary<string, List<IMAction>>();
				foreach (IMAction imaction in imcontrolScheme.GameControls)
				{
					if (!dictionary.ContainsKey(imaction.GuidanceCategory))
					{
						dictionary[imaction.GuidanceCategory] = new List<IMAction>();
					}
					dictionary[imaction.GuidanceCategory].Add(imaction);
				}
				if (!this.mSchemeTreeMapping.ContainsKey(this.mCurrentlySelectedCFG))
				{
					this.mSchemeTreeMapping[this.mCurrentlySelectedCFG] = new Dictionary<IMControlScheme, Dictionary<string, List<IMAction>>>();
				}
				this.mSchemeTreeMapping[this.mCurrentlySelectedCFG][imcontrolScheme] = dictionary;
				if (imcontrolScheme == this.mCurrentlySelectedScheme)
				{
					this.MapTreeViewFromDict(dictionary);
				}
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0005FA90 File Offset: 0x0005DC90
		private static string GetGuidanceFromIMAction(Dictionary<string, string>.ValueCollection valuePairs)
		{
			if (valuePairs.Count == 0)
			{
				return "NO_GUIDANCE";
			}
			string text = "";
			foreach (string text2 in valuePairs)
			{
				text = text + text2 + " / ";
			}
			if (text.Length > 5)
			{
				text = text.Substring(0, text.Length - 3);
			}
			return text;
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x0005FB14 File Offset: 0x0005DD14
		private void InitCFGList()
		{
			foreach (string text in this.mLoadedCFGDict.Keys)
			{
				global::System.Windows.Controls.ListViewItem listViewItem = new global::System.Windows.Controls.ListViewItem();
				listViewItem.Content = Path.GetFileNameWithoutExtension(text);
				listViewItem.Tag = text;
				this.mLoadedCFGsListView.Items.Add(listViewItem);
			}
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0000B16A File Offset: 0x0000936A
		private void GenerateTreeView()
		{
			this.mIMActionsTreeView.PreviewMouseMove += this.TreeView_PreviewMouseMove;
			this.mIMActionsTreeView.ItemContainerStyle = this.GetIMActionsListStyle();
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0005FB90 File Offset: 0x0005DD90
		private void GenerateSchemesListView()
		{
			this.mSchemesListView.DisplayMemberPath = "Name";
			this.mSchemesListView.ItemsSource = this.mSchemesList;
			this.mSchemesListView.PreviewMouseMove += this.ListView_PreviewMouseMove;
			this.mSchemesListView.ItemContainerStyle = this.GetSchemesListStyle();
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x0005FBE8 File Offset: 0x0005DDE8
		private Style GetSchemesListStyle()
		{
			return new Style(typeof(global::System.Windows.Controls.ListViewItem))
			{
				Setters = 
				{
					new Setter(UIElement.AllowDropProperty, true),
					new EventSetter(UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(this.AnyItem_PreviewMouseLeftButtonDown)),
					new EventSetter(UIElement.DropEvent, new global::System.Windows.DragEventHandler(this.SchemeItem_Drop))
				}
			};
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0005FC64 File Offset: 0x0005DE64
		private Style GetIMActionsListStyle()
		{
			return new Style(typeof(TreeViewItem))
			{
				Setters = 
				{
					new Setter(UIElement.AllowDropProperty, true),
					new EventSetter(UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(this.AnyItem_PreviewMouseLeftButtonDown)),
					new EventSetter(UIElement.DropEvent, new global::System.Windows.DragEventHandler(this.IMActionItem_Drop))
				}
			};
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0005FCE0 File Offset: 0x0005DEE0
		private void ListView_PreviewMouseMove(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
			Point position = e.GetPosition(null);
			Vector vector = this._dragStartPoint - position;
			if (e.LeftButton == MouseButtonState.Pressed && (Math.Abs(vector.X) > SystemParameters.MinimumHorizontalDragDistance || Math.Abs(vector.Y) > SystemParameters.MinimumVerticalDragDistance))
			{
				global::System.Windows.Controls.ListViewItem listViewItem = this.FindVisualParent<global::System.Windows.Controls.ListViewItem>((DependencyObject)e.OriginalSource);
				if (listViewItem != null)
				{
					DragDrop.DoDragDrop(listViewItem, listViewItem.DataContext, global::System.Windows.DragDropEffects.Move);
				}
			}
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0005FD54 File Offset: 0x0005DF54
		private void TreeView_PreviewMouseMove(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
			Point position = e.GetPosition(null);
			Vector vector = this._dragStartPoint - position;
			if (e.LeftButton == MouseButtonState.Pressed && (Math.Abs(vector.X) > SystemParameters.MinimumHorizontalDragDistance || Math.Abs(vector.Y) > SystemParameters.MinimumVerticalDragDistance))
			{
				TreeViewItem treeViewItem = this.FindVisualParent<TreeViewItem>((DependencyObject)e.OriginalSource);
				if (treeViewItem != null)
				{
					DragDrop.DoDragDrop(treeViewItem, treeViewItem, global::System.Windows.DragDropEffects.Move);
				}
			}
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0000B194 File Offset: 0x00009394
		private void AnyItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			this._dragStartPoint = e.GetPosition(null);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0005FDC4 File Offset: 0x0005DFC4
		private void SchemeItem_Drop(object sender, global::System.Windows.DragEventArgs e)
		{
			IMControlScheme imcontrolScheme = e.Data.GetData(typeof(IMControlScheme)) as IMControlScheme;
			IMControlScheme imcontrolScheme2 = ((global::System.Windows.Controls.ListViewItem)sender).DataContext as IMControlScheme;
			int num = this.mSchemesListView.Items.IndexOf(imcontrolScheme);
			int num2 = this.mSchemesListView.Items.IndexOf(imcontrolScheme2);
			if (num == -1 || num2 == -1)
			{
				return;
			}
			this.MoveItem(imcontrolScheme, num, num2);
			this.mSchemesListView.Items.Refresh();
			this.MarkCurrentCFGModified();
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0005FE4C File Offset: 0x0005E04C
		private void MarkCurrentCFGModified()
		{
			ListBoxItem listBoxItem = this.mLoadedCFGsListView.SelectedItem as ListBoxItem;
			if (!listBoxItem.Content.ToString().EndsWith("* (modified)", StringComparison.InvariantCulture))
			{
				ListBoxItem listBoxItem2 = listBoxItem;
				object content = listBoxItem2.Content;
				listBoxItem2.Content = ((content != null) ? content.ToString() : null) + "* (modified)";
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0005FEA4 File Offset: 0x0005E0A4
		public static ItemsControl GetSelectedTreeViewItemParent(TreeViewItem item)
		{
			DependencyObject dependencyObject = VisualTreeHelper.GetParent(item);
			while (!(dependencyObject is TreeViewItem) && !(dependencyObject is global::System.Windows.Controls.TreeView))
			{
				dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
			}
			return dependencyObject as ItemsControl;
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0005FED8 File Offset: 0x0005E0D8
		private void IMActionItem_Drop(object sender, global::System.Windows.DragEventArgs e)
		{
			TreeViewItem treeViewItem = e.Data.GetData(typeof(TreeViewItem)) as TreeViewItem;
			TreeViewItem treeViewItem2 = e.Source as TreeViewItem;
			CFGReorderWindow.TreeItemDrop treeItemDrop = new CFGReorderWindow.TreeItemDrop(treeViewItem, treeViewItem2, this.mIMActionsTreeView);
			this.MoveItem2(treeItemDrop);
			this.mIMActionsTreeView.Items.Refresh();
			this.UpdateTreeDictionary();
			this.MarkCurrentCFGModified();
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0005FF3C File Offset: 0x0005E13C
		private void UpdateTreeDictionary()
		{
			Dictionary<string, List<IMAction>> dictionary = new Dictionary<string, List<IMAction>>();
			foreach (object obj in ((IEnumerable)this.mIMActionsTreeView.Items))
			{
				TreeViewItem treeViewItem = (TreeViewItem)obj;
				List<IMAction> list = new List<IMAction>();
				foreach (object obj2 in ((IEnumerable)treeViewItem.Items))
				{
					TreeViewItem treeViewItem2 = (TreeViewItem)obj2;
					list.Add((IMAction)treeViewItem2.Tag);
				}
				dictionary[(string)treeViewItem.Header] = list;
			}
			this.mSchemeTreeMapping[this.mCurrentlySelectedCFG][this.mCurrentlySelectedScheme] = dictionary;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0006002C File Offset: 0x0005E22C
		private void MoveItem2(CFGReorderWindow.TreeItemDrop item)
		{
			if (item.IsTargetCategory != item.IsSourceCategory)
			{
				return;
			}
			if (item.AreSourceAndTargetCategories)
			{
				if (this.mIMActionsTreeView.Items.Count > item.SourceIndex)
				{
					this.mIMActionsTreeView.Items.RemoveAt(item.SourceIndex);
					this.mIMActionsTreeView.Items.Insert(item.TargetIndex, item.Source);
					return;
				}
			}
			else if (item.SourceParent.Items.Count > item.SourceIndex && item.TargetParent.Items.Count > item.TargetIndex)
			{
				item.SourceParent.Items.RemoveAt(item.SourceIndex);
				item.TargetParent.Items.Insert(item.TargetIndex, item.Source);
			}
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00060100 File Offset: 0x0005E300
		private void MoveItem(IMControlScheme source, int sourceIndex, int targetIndex)
		{
			if (sourceIndex < targetIndex)
			{
				this.mSchemesList.Insert(targetIndex + 1, source);
				this.mSchemesList.RemoveAt(sourceIndex);
				return;
			}
			int num = sourceIndex + 1;
			if (this.mSchemesList.Count + 1 > num)
			{
				this.mSchemesList.Insert(targetIndex, source);
				this.mSchemesList.RemoveAt(num);
			}
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0006015C File Offset: 0x0005E35C
		private void LoadedCFGsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (this.mLoadedCFGsListView.SelectedItem == null)
			{
				return;
			}
			this.ClearIMLists();
			this.mCurrentlySelectedCFG = this.mLoadedCFGDict[(string)(this.mLoadedCFGsListView.SelectedItem as global::System.Windows.Controls.ListViewItem).Tag];
			this.mSchemesList = this.mCurrentlySelectedCFG.ControlSchemes;
			this.GenerateSchemesListView();
			this.mIMActionsTreeView.Items.Clear();
			if (this.mSchemesListView.Items.Count > 0)
			{
				this.mSchemesListView.Visibility = Visibility.Visible;
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x000601F0 File Offset: 0x0005E3F0
		private void mSchemesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			int selectedIndex = this.mSchemesListView.SelectedIndex;
			if (selectedIndex == -1)
			{
				return;
			}
			this.mCurrentlySelectedScheme = this.mSchemesList[selectedIndex];
			this.ClearIMActionsTree();
			this.BuildIMActionsTree();
			this.GenerateTreeView();
			if (this.mIMActionsTreeView.Items.Count > 0)
			{
				this.mIMActionsTreeView.Visibility = Visibility.Visible;
			}
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x00060254 File Offset: 0x0005E454
		private void mIMActionsTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
		{
			this.mActionTextBox.IsEnabled = false;
			this.mActionTextBox.ScrollToLine(0);
			try
			{
				IMAction imaction = (IMAction)(this.mIMActionsTreeView.SelectedItem as TreeViewItem).Tag;
				if (imaction != null)
				{
					JsonSerializerSettings serializerSettings = Utils.GetSerializerSettings();
					serializerSettings.Formatting = Formatting.Indented;
					this.mActionTextBox.Text = JsonConvert.SerializeObject(imaction, serializerSettings);
					this.mActionJsonGrid.Visibility = Visibility.Visible;
				}
				else
				{
					this.mActionTextBox.Text = "";
					this.mActionJsonGrid.Visibility = Visibility.Collapsed;
				}
			}
			catch
			{
				this.mActionTextBox.Text = "";
				this.mActionJsonGrid.Visibility = Visibility.Collapsed;
			}
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0000B1A3 File Offset: 0x000093A3
		private void EditButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			global::System.Windows.MessageBox.Show("Not implemented");
			this.mActionTextBox.IsEnabled = true;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0000B1BC File Offset: 0x000093BC
		private void SaveButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			global::System.Windows.MessageBox.Show("Not implemented");
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x000047D2 File Offset: 0x000029D2
		private void mLoadedCFGsListView_Scroll(object sender, global::System.Windows.Controls.Primitives.ScrollEventArgs e)
		{
		}

		// Token: 0x040009E3 RID: 2531
		private IMConfig mCurrentlySelectedCFG;

		// Token: 0x040009E4 RID: 2532
		private IMControlScheme mCurrentlySelectedScheme;

		// Token: 0x040009E5 RID: 2533
		private Dictionary<string, IMConfig> mLoadedCFGDict = new Dictionary<string, IMConfig>();

		// Token: 0x040009E6 RID: 2534
		private IList<IMControlScheme> mSchemesList;

		// Token: 0x040009E7 RID: 2535
		private const string NO_GUIDANCE = "NO_GUIDANCE";

		// Token: 0x040009E8 RID: 2536
		private const string CFG_MODIFIED_SUFFIX = "* (modified)";

		// Token: 0x040009E9 RID: 2537
		private Dictionary<IMConfig, Dictionary<IMControlScheme, Dictionary<string, List<IMAction>>>> mSchemeTreeMapping = new Dictionary<IMConfig, Dictionary<IMControlScheme, Dictionary<string, List<IMAction>>>>();

		// Token: 0x040009EA RID: 2538
		private static CFGReorderWindow mInstance;

		// Token: 0x040009EB RID: 2539
		private Point _dragStartPoint;

		// Token: 0x02000175 RID: 373
		private class TreeItemDrop
		{
			// Token: 0x17000294 RID: 660
			// (get) Token: 0x06000F12 RID: 3858 RVA: 0x0000B1C9 File Offset: 0x000093C9
			// (set) Token: 0x06000F13 RID: 3859 RVA: 0x0000B1D1 File Offset: 0x000093D1
			public TreeViewItem Source { get; set; }

			// Token: 0x17000295 RID: 661
			// (get) Token: 0x06000F14 RID: 3860 RVA: 0x0000B1DA File Offset: 0x000093DA
			// (set) Token: 0x06000F15 RID: 3861 RVA: 0x0000B1E2 File Offset: 0x000093E2
			public TreeViewItem Target { get; set; }

			// Token: 0x17000296 RID: 662
			// (get) Token: 0x06000F16 RID: 3862 RVA: 0x0000B1EB File Offset: 0x000093EB
			// (set) Token: 0x06000F17 RID: 3863 RVA: 0x0000B1F3 File Offset: 0x000093F3
			public bool IsSourceCategory { get; set; }

			// Token: 0x17000297 RID: 663
			// (get) Token: 0x06000F18 RID: 3864 RVA: 0x0000B1FC File Offset: 0x000093FC
			// (set) Token: 0x06000F19 RID: 3865 RVA: 0x0000B204 File Offset: 0x00009404
			public bool IsTargetCategory { get; set; }

			// Token: 0x17000298 RID: 664
			// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0000B20D File Offset: 0x0000940D
			// (set) Token: 0x06000F1B RID: 3867 RVA: 0x0000B215 File Offset: 0x00009415
			public TreeViewItem SourceParent { get; set; }

			// Token: 0x17000299 RID: 665
			// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0000B21E File Offset: 0x0000941E
			// (set) Token: 0x06000F1D RID: 3869 RVA: 0x0000B226 File Offset: 0x00009426
			public TreeViewItem TargetParent { get; set; }

			// Token: 0x1700029A RID: 666
			// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0000B22F File Offset: 0x0000942F
			// (set) Token: 0x06000F1F RID: 3871 RVA: 0x0000B237 File Offset: 0x00009437
			public int SourceIndex { get; set; } = -1;

			// Token: 0x1700029B RID: 667
			// (get) Token: 0x06000F20 RID: 3872 RVA: 0x0000B240 File Offset: 0x00009440
			// (set) Token: 0x06000F21 RID: 3873 RVA: 0x0000B248 File Offset: 0x00009448
			public int TargetIndex { get; set; } = -1;

			// Token: 0x1700029C RID: 668
			// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0000B251 File Offset: 0x00009451
			// (set) Token: 0x06000F23 RID: 3875 RVA: 0x0000B259 File Offset: 0x00009459
			public bool AreSourceAndTargetCategories { get; set; }

			// Token: 0x06000F24 RID: 3876 RVA: 0x000604AC File Offset: 0x0005E6AC
			public TreeItemDrop(TreeViewItem sourceItem, TreeViewItem targetItem, global::System.Windows.Controls.TreeView currentTree)
			{
				this.Source = sourceItem;
				this.Target = targetItem;
				this.SourceParent = CFGReorderWindow.GetSelectedTreeViewItemParent(sourceItem) as TreeViewItem;
				if (this.SourceParent != null)
				{
					this.SourceIndex = this.SourceParent.Items.IndexOf(this.Source);
				}
				else
				{
					this.IsSourceCategory = true;
					this.SourceIndex = currentTree.Items.IndexOf(this.Source);
				}
				this.TargetParent = CFGReorderWindow.GetSelectedTreeViewItemParent(targetItem) as TreeViewItem;
				if (this.TargetParent != null)
				{
					this.TargetIndex = this.TargetParent.Items.IndexOf(this.Target);
				}
				else
				{
					this.IsTargetCategory = true;
					this.TargetIndex = currentTree.Items.IndexOf(this.Target);
				}
				this.AreSourceAndTargetCategories = this.SourceParent == null;
			}
		}
	}
}
