using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000170 RID: 368
	public partial class SidebarPopup : UserControl
	{
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x0000B060 File Offset: 0x00009260
		private int NumColumns
		{
			get
			{
				return this.mMainStackPanel.Children.Count;
			}
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0000B072 File Offset: 0x00009272
		public SidebarPopup()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0005D9A0 File Offset: 0x0005BBA0
		public void AddElement(SidebarElement element)
		{
			if (element != null)
			{
				SidebarPopup.RemoveParentIfExists(element);
				if (this.NumColumns == 0)
				{
					this.AddToNewPanel(element);
					return;
				}
				StackPanel stackPanel = this.mMainStackPanel.Children[this.NumColumns - 1] as StackPanel;
				if (stackPanel.Children.Count == 3)
				{
					this.AddToNewPanel(element);
					return;
				}
				stackPanel.Children.Add(element);
			}
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0005DA08 File Offset: 0x0005BC08
		private static void RemoveParentIfExists(SidebarElement element)
		{
			StackPanel stackPanel = element.Parent as StackPanel;
			if (stackPanel != null)
			{
				stackPanel.Children.Remove(element);
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0000B080 File Offset: 0x00009280
		private void AddToNewPanel(SidebarElement element)
		{
			this.CreateStackPanel().Children.Add(element);
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0005DA30 File Offset: 0x0005BC30
		public SidebarElement PopElement()
		{
			StackPanel stackPanel = this.mMainStackPanel.Children[this.NumColumns - 1] as StackPanel;
			SidebarElement sidebarElement = stackPanel.Children[stackPanel.Children.Count - 1] as SidebarElement;
			stackPanel.Children.Remove(sidebarElement);
			if (stackPanel.Children.Count == 0)
			{
				this.mMainStackPanel.Children.Remove(stackPanel);
			}
			return sidebarElement;
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0005DAA4 File Offset: 0x0005BCA4
		private StackPanel CreateStackPanel()
		{
			StackPanel stackPanel = new StackPanel
			{
				Margin = new Thickness(2.0, 0.0, 2.0, 0.0),
				Orientation = Orientation.Vertical
			};
			this.mMainStackPanel.Children.Add(stackPanel);
			return stackPanel;
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x000047D2 File Offset: 0x000029D2
		private void SidebarPopup_Loaded(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0005DB00 File Offset: 0x0005BD00
		internal void InitAllElements(IEnumerable<SidebarElement> listOfHiddenElements)
		{
			foreach (SidebarElement sidebarElement in listOfHiddenElements)
			{
				if (sidebarElement.Visibility == Visibility.Visible)
				{
					sidebarElement.Margin = new Thickness(0.0, 2.0, 0.0, 2.0);
					this.AddElement(sidebarElement);
				}
			}
		}

		// Token: 0x040009B0 RID: 2480
		private const int NumElementsPerRow = 3;
	}
}
