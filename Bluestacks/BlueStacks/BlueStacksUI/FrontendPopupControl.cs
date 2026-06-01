using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000263 RID: 611
	public partial class FrontendPopupControl : UserControl
	{
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x0000EF0B File Offset: 0x0000D10B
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

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x0000EF2C File Offset: 0x0000D12C
		// (set) Token: 0x06001624 RID: 5668 RVA: 0x0000EF34 File Offset: 0x0000D134
		public PlayStoreAction mAction { get; set; }

		// Token: 0x06001625 RID: 5669 RVA: 0x0000EF3D File Offset: 0x0000D13D
		public FrontendPopupControl()
		{
			this.InitializeComponent();
			this.RequestedAppDisplayed = (EventHandler<EventArgs>)Delegate.Combine(this.RequestedAppDisplayed, new EventHandler<EventArgs>(this.RequestedApp_Displayed));
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00085004 File Offset: 0x00083204
		private void ProcessArgs(string googlePlayStoreArg, bool isWindowForcedTillLoaded)
		{
			this.mGooglePlayStoreArg = googlePlayStoreArg;
			this.mIsWindowForcedTillLoaded = isWindowForcedTillLoaded;
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mBaseControl.Init(this, this.ParentWindow.mFrontendGrid, false, isWindowForcedTillLoaded);
				this.mBaseControl.DimBackground();
				this.ParentWindow.mCommonHandler.SetCustomCursorForApp("com.android.vending");
				if (this.mAction == PlayStoreAction.OpenApp)
				{
					if (this.ParentWindow.mAppHandler.IsAppInstalled(googlePlayStoreArg))
					{
						this.ParentWindow.mAppHandler.SendRunAppRequestAsync(googlePlayStoreArg, "", false);
					}
					else
					{
						AppHandler.EventOnAppDisplayed = this.RequestedAppDisplayed;
						this.ParentWindow.mAppHandler.LaunchPlayRequestAsync(googlePlayStoreArg);
					}
					this.ParentWindow.mAppHandler.SwitchWhenPackageNameRecieved = "com.android.vending";
					return;
				}
				if (this.mAction == PlayStoreAction.SearchApp)
				{
					AppHandler.EventOnAppDisplayed = this.RequestedAppDisplayed;
					this.ParentWindow.mAppHandler.SendSearchPlayRequestAsync(googlePlayStoreArg);
					this.ParentWindow.mAppHandler.SwitchWhenPackageNameRecieved = "com.android.vending";
					return;
				}
				if (this.mAction == PlayStoreAction.CustomActivity)
				{
					AppHandler.EventOnAppDisplayed = this.RequestedAppDisplayed;
					this.ParentWindow.mAppHandler.SwitchWhenPackageNameRecieved = "com.android.vending";
					Dictionary<string, string> dictionary = new Dictionary<string, string> { { "action", googlePlayStoreArg } };
					this.ParentWindow.mAppHandler.StartCustomActivity(dictionary);
				}
			}), new object[0]);
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x0000EF6D File Offset: 0x0000D16D
		internal void Reload()
		{
			if (base.Visibility == Visibility.Visible && !string.IsNullOrEmpty(this.mGooglePlayStoreArg))
			{
				this.ProcessArgs(this.mGooglePlayStoreArg, this.mIsWindowForcedTillLoaded);
			}
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x0000EF96 File Offset: 0x0000D196
		internal void RequestedApp_Displayed(object sender, EventArgs e)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				this.mBaseControl.ShowContent();
			}), new object[0]);
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x00085064 File Offset: 0x00083264
		internal void Init(string args, string appName, PlayStoreAction action, bool isWindowForcedTillLoaded = false)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (!this.ParentWindow.mGuestBootCompleted)
				{
					CustomMessageWindow customMessageWindow = new CustomMessageWindow();
					BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_POST_OTS_SYNCING_BUTTON_MESSAGE", "");
					BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_GUEST_NOT_BOOTED", "");
					customMessageWindow.AddButton(ButtonColors.Blue, "STRING_OK", null, null, false, null);
					customMessageWindow.Owner = this.ParentWindow;
					customMessageWindow.ShowDialog();
					return;
				}
				if (action == PlayStoreAction.OpenApp && this.ParentWindow.mAppHandler.IsAppInstalled(args) && !"com.android.vending".Equals(args, StringComparison.InvariantCultureIgnoreCase))
				{
					AppIconModel appIcon = this.ParentWindow.mWelcomeTab.mHomeAppManager.GetAppIcon(args);
					if (appIcon != null)
					{
						if (appIcon.AppIncompatType != AppIncompatType.None)
						{
							GrmHandler.HandleCompatibility(appIcon.PackageName, this.ParentWindow.mVmName);
							return;
						}
						this.ParentWindow.mTopBar.mAppTabButtons.AddAppTab(appIcon.AppName, appIcon.PackageName, appIcon.ActivityName, appIcon.ImageName, true, true, false);
						return;
					}
				}
				else if (!string.IsNullOrEmpty(args))
				{
					if (!this.ParentWindow.WelcomeTabParentGrid.IsVisible)
					{
						this.ParentWindow.mCommonHandler.HomeButtonHandler(false, false);
					}
					this.mBaseControl.mTitleLabel.Content = appName;
					this.mAction = action;
					this.Visibility = Visibility.Visible;
					this.ParentWindow.ChangeOrientationFromClient(false, false);
					this.ProcessArgs(args, isWindowForcedTillLoaded);
				}
			}), new object[0]);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x0000EFB6 File Offset: 0x0000D1B6
		internal void HideWindow()
		{
			this.mBaseControl.HideWindow();
		}

		// Token: 0x04000D8F RID: 3471
		private MainWindow mMainWindow;

		// Token: 0x04000D91 RID: 3473
		private EventHandler<EventArgs> RequestedAppDisplayed;

		// Token: 0x04000D92 RID: 3474
		private string mGooglePlayStoreArg;

		// Token: 0x04000D93 RID: 3475
		private bool mIsWindowForcedTillLoaded;
	}
}
