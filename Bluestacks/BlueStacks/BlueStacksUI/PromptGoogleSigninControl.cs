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
	// Token: 0x02000109 RID: 265
	public partial class PromptGoogleSigninControl : UserControl
	{
		// Token: 0x06000B04 RID: 2820 RVA: 0x0000903F File Offset: 0x0000723F
		public PromptGoogleSigninControl(MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void CloseBtn_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0003E7BC File Offset: 0x0003C9BC
		private void CloseBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			try
			{
				ClientStats.SendMiscellaneousStatsAsync("GoogleSigninClose", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, null, null, RegistryManager.Instance.InstallID, null, null, null);
				BlueStacksUIUtils.CloseContainerWindow(this);
			}
			catch (Exception ex)
			{
				string text = "Exception in CloseBtn_MouseLeftButtonUp. Exception: ";
				Exception ex2 = ex;
				Logger.Error(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0003E830 File Offset: 0x0003CA30
		private void SigninBtn_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				AppIconModel appIcon = this.ParentWindow.mWelcomeTab.mHomeAppManager.GetAppIcon("com.android.vending");
				if (appIcon != null)
				{
					this.ParentWindow.mTopBar.mAppTabButtons.AddAppTab(appIcon.AppName, appIcon.PackageName, appIcon.ActivityName, appIcon.ImageName, true, true, false);
				}
				ClientStats.SendMiscellaneousStatsAsync("GoogleSigninClick", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, null, null, RegistryManager.Instance.InstallID, null, null, null);
				BlueStacksUIUtils.CloseContainerWindow(this);
			}
			catch (Exception ex)
			{
				string text = "Exception in SigninBtn_Click. Exception: ";
				Exception ex2 = ex;
				Logger.Error(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0003E8F0 File Offset: 0x0003CAF0
		private void SigninLaterBtn_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				ClientStats.SendMiscellaneousStatsAsync("GoogleSigninLater", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, null, null, RegistryManager.Instance.InstallID, null, null, null);
				BlueStacksUIUtils.CloseContainerWindow(this);
			}
			catch (Exception ex)
			{
				string text = "Exception in SigninLaterBtn_Click. Exception: ";
				Exception ex2 = ex;
				Logger.Error(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x040006AE RID: 1710
		private MainWindow ParentWindow;
	}
}


