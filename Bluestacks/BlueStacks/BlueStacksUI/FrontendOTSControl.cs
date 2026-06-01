using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000262 RID: 610
	public partial class FrontendOTSControl : UserControl
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600161A RID: 5658 RVA: 0x0000EE55 File Offset: 0x0000D055
		public MainWindow ParentWindow
		{
			get
			{
				if (this.mMainWindow == null)
				{
					this.mMainWindow = Window.GetWindow(this) as MainWindow;
				}
				return this.mMainWindow;
			}
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x0000EE76 File Offset: 0x0000D076
		public FrontendOTSControl()
		{
			this.InitializeComponent();
			this.OneTimeSetupCompletedEventHandle = (EventHandler<EventArgs>)Delegate.Combine(this.OneTimeSetupCompletedEventHandle, new EventHandler<EventArgs>(this.OneTimeSetup_Completed));
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00084F70 File Offset: 0x00083170
		private void UserControl_IsVisibleChanged(object _1, DependencyPropertyChangedEventArgs _2)
		{
			if (base.Visibility == Visibility.Visible)
			{
				BlueStacksUIBinding.Bind(this.mBaseControl.mTitleLabel, "STRING_GOOGLE_LOGIN_MESSAGE");
				this.mBaseControl.Init(this, this.ParentWindow.mFrontendGrid, true, true);
				this.mBaseControl.ShowContent();
				this.ParentWindow.mAppHandler.EventOnOneTimeSetupCompleted = this.OneTimeSetupCompletedEventHandle;
			}
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x0000EEA6 File Offset: 0x0000D0A6
		private void OneTimeSetup_Completed(object sender, EventArgs e)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mBaseControl.HideWindow();
			}), new object[0]);
		}

		// Token: 0x04000D8B RID: 3467
		private MainWindow mMainWindow;

		// Token: 0x04000D8C RID: 3468
		private EventHandler<EventArgs> OneTimeSetupCompletedEventHandle;
	}
}
