using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000E2 RID: 226
	public partial class MacroBookmarksPopup : UserControl
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x000080E0 File Offset: 0x000062E0
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x000080E8 File Offset: 0x000062E8
		private MainWindow ParentWindow { get; set; }

		// Token: 0x0600097C RID: 2428 RVA: 0x000080F1 File Offset: 0x000062F1
		public MacroBookmarksPopup()
		{
			this.InitializeComponent();
			this.InitList();
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000358B8 File Offset: 0x00033AB8
		public void SetParentWindowAndBindEvents(MainWindow window)
		{
			this.ParentWindow = window;
			if (this.ParentWindow != null)
			{
				this.ParentWindow.mCommonHandler.MacroBookmarkChangedEvent += this.ParentWindow_MacroBookmarkChanged;
				this.ParentWindow.mCommonHandler.MacroSettingChangedEvent += this.ParentWindow_MacroSettingChangedEvent;
				this.ParentWindow.mCommonHandler.MacroDeletedEvent += this.ParentWindow_MacroDeletedEvent;
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00035928 File Offset: 0x00033B28
		private void ParentWindow_MacroDeletedEvent(string fileName)
		{
			Grid gridByTag = this.GetGridByTag(fileName);
			if (gridByTag != null)
			{
				this.mMainStackPanel.Children.Remove(gridByTag);
			}
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00035954 File Offset: 0x00033B54
		private void ParentWindow_MacroSettingChangedEvent(MacroRecording record)
		{
			try
			{
				this.mMainStackPanel.Children.Clear();
				this.InitList();
			}
			catch (Exception ex)
			{
				Logger.Error("Couldn't update name: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x000359A8 File Offset: 0x00033BA8
		private void ParentWindow_MacroBookmarkChanged(string fileName, bool wasBookmarked)
		{
			if (wasBookmarked)
			{
				this.mMainStackPanel.Children.Add(this.CreateGrid(fileName));
				return;
			}
			foreach (object obj in this.mMainStackPanel.Children)
			{
				Grid grid = (Grid)obj;
				if ((string)grid.Tag == fileName)
				{
					this.mMainStackPanel.Children.Remove(grid);
					break;
				}
			}
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00035A44 File Offset: 0x00033C44
		private Grid GetGridByTag(string tag)
		{
			foreach (object obj in this.mMainStackPanel.Children)
			{
				Grid grid = (Grid)obj;
				if ((string)grid.Tag == tag)
				{
					return grid;
				}
			}
			return null;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00035AB8 File Offset: 0x00033CB8
		private void InitList()
		{
			foreach (string text in RegistryManager.Instance.BookmarkedScriptList)
			{
				if (!string.IsNullOrEmpty(text))
				{
					Grid grid = this.CreateGrid(text);
					this.mMainStackPanel.Children.Add(grid);
				}
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x000047D2 File Offset: 0x000029D2
		private void MMacroBookmarksPopup_Loaded(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00035B04 File Offset: 0x00033D04
		private Grid CreateGrid(string fileName)
		{
			Grid grid = new Grid();
			grid.MouseEnter += this.GridElement_MouseEnter;
			grid.MouseLeave += this.GridElement_MouseLeave;
			grid.MouseLeftButtonUp += this.GridElement_MouseLeftButtonUp;
			grid.Background = Brushes.Transparent;
			grid.Tag = fileName;
			TextBlock textBlock = new TextBlock
			{
				FontSize = 12.0,
				TextTrimming = TextTrimming.CharacterEllipsis,
				Margin = new Thickness(10.0, 5.0, 10.0, 5.0)
			};
			BlueStacksUIBinding.BindColor(textBlock, TextBlock.ForegroundProperty, "GuidanceTextColorForeground");
			string text = Path.Combine(RegistryStrings.MacroRecordingsFolderPath, fileName);
			if (File.Exists(text))
			{
				try
				{
					MacroRecording macroRecording = JsonConvert.DeserializeObject<MacroRecording>(File.ReadAllText(text), Utils.GetSerializerSettings());
					textBlock.Text = macroRecording.Name;
					textBlock.ToolTip = macroRecording.Name;
					goto IL_00F9;
				}
				catch
				{
					goto IL_00F9;
				}
			}
			textBlock.Text = fileName;
			textBlock.ToolTip = fileName;
			IL_00F9:
			grid.Children.Add(textBlock);
			return grid;
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00035C28 File Offset: 0x00033E28
		private void GridElement_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (this.ParentWindow.mIsMacroRecorderActive)
			{
				return;
			}
			string macroFileName = (string)(sender as Grid).Tag;
			MacroRecording macroRecording = (from MacroRecording macro in MacroGraph.Instance.Vertices
				where string.Equals(macro.Name, macroFileName, StringComparison.InvariantCultureIgnoreCase)
				select macro).FirstOrDefault<MacroRecording>();
			if (macroRecording == null)
			{
				this.mMainStackPanel.Children.Remove(sender as Grid);
				return;
			}
			try
			{
				if (!this.ParentWindow.mIsMacroPlaying)
				{
					this.ParentWindow.mCommonHandler.FullMacroScriptPlayHandler(macroRecording);
					ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_play", "bookmark", macroRecording.RecordingType.ToString(), string.IsNullOrEmpty(macroRecording.MacroId) ? "local" : "community", null, null);
				}
				else
				{
					CustomMessageWindow customMessageWindow = new CustomMessageWindow();
					BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_CANNOT_RUN_MACRO", "");
					BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_STOP_MACRO_SCRIPT", "");
					customMessageWindow.AddButton(ButtonColors.Blue, "STRING_OK", null, null, false, null);
					customMessageWindow.Owner = this.ParentWindow;
					customMessageWindow.ShowDialog();
				}
				if (this.ParentWindow.mSidebar != null)
				{
					this.ParentWindow.mSidebar.mMacroButtonPopup.IsOpen = false;
					this.ParentWindow.mSidebar.ToggleSidebarVisibilityInFullscreen(false);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00007CFA File Offset: 0x00005EFA
		private void GridElement_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00006AAD File Offset: 0x00004CAD
		private void GridElement_MouseLeave(object sender, MouseEventArgs e)
		{
			(sender as Grid).Background = Brushes.Transparent;
		}
	}
}


