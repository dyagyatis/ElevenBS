using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000107 RID: 263
	public partial class PostOtsWelcomeWindowControl : UserControl, IDisposable
	{
		// Token: 0x06000AF4 RID: 2804 RVA: 0x00008FB0 File Offset: 0x000071B0
		public PostOtsWelcomeWindowControl(MainWindow ParentWindow)
		{
			this.InitializeComponent();
			this.ParentWindow = ParentWindow;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0003E240 File Offset: 0x0003C440
		private void PostOtsWelcome_Loaded(object sender, RoutedEventArgs e)
		{
			Logger.Info("PostOtsWelcome window loaded");
			this.loginSyncTimer = new Timer(10000.0);
			this.loginSyncTimer.Elapsed += this.OnLoginSyncTimeout;
			this.loginSyncTimer.AutoReset = false;
			if (!string.IsNullOrEmpty(RegistryManager.Instance.Token))
			{
				this.ChangeBasedonTokenReceived("true");
				return;
			}
			this.StartingTimer();
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0003E2B4 File Offset: 0x0003C4B4
		public void ChangeBasedonTokenReceived(string status)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				try
				{
					Logger.Info("In ChangeBasedonTokenReceived");
					this.mLoadingImage.Visibility = Visibility.Collapsed;
					if (status.Equals("true", StringComparison.InvariantCultureIgnoreCase))
					{
						this.mPostOtsImage.ImageName = "success_ots_icon";
						this.mPostOtsWarning.Visibility = Visibility.Collapsed;
						this.mCloseButton.Visibility = Visibility.Collapsed;
						BlueStacksUIBinding.Bind(this.mPostOtsLabel, "STRING_POST_OTS_SUCCESS_MESSAGE");
						BlueStacksUIBinding.Bind(this.mPostOtsButton, "STRING_POST_OTS_SUCCESS_BUTTON_MESSAGE");
						this.mSuccess = new bool?(true);
					}
					else
					{
						this.mPostOtsImage.ImageName = "failure_ots_icon";
						this.mPostOtsWarning.Visibility = Visibility.Visible;
						this.mCloseButton.Visibility = Visibility.Visible;
						BlueStacksUIBinding.Bind(this.mPostOtsLabel, "STRING_POST_OTS_FAILED_MESSAGE");
						BlueStacksUIBinding.Bind(this.mPostOtsButton, "STRING_POST_OTS_FAILED_BUTTON_MESSAGE");
						this.mSuccess = new bool?(false);
					}
					if (this.loginSyncTimer != null)
					{
						this.loginSyncTimer.Stop();
					}
					this.mPostOtsButton.IsEnabled = true;
				}
				catch (Exception ex)
				{
					Logger.Error(string.Concat(new string[]
					{
						" Exception in ChangeBasedOnTokenReceived Status: ",
						status,
						Environment.NewLine,
						"Error: ",
						ex.ToString()
					}));
				}
			}), new object[0]);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00008FC5 File Offset: 0x000071C5
		private void StartingTimer()
		{
			Logger.Info("Starting Timer");
			this.loginSyncTimer.Stop();
			this.loginSyncTimer.Start();
			this.loginSyncTimer.Enabled = true;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0003E2F4 File Offset: 0x0003C4F4
		private void OnLoginSyncTimeout(object source, ElapsedEventArgs e)
		{
			try
			{
				Logger.Error("Login Sync timed out.");
				if (this.mSuccess == null)
				{
					this.ChangeBasedonTokenReceived("false");
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in login sync timer timeout " + ex.ToString());
			}
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0003E350 File Offset: 0x0003C550
		private void mPostOtsButton_Click(object sender, RoutedEventArgs e)
		{
			Logger.Info("mPostOtsButton clicked");
			if (this.mSuccess != null)
			{
				if (this.mSuccess.Value)
				{
					this.loginSyncTimer.Dispose();
					BlueStacksUIUtils.CloseContainerWindow(this);
					return;
				}
				base.Dispatcher.Invoke(new Action(delegate
				{
					this.mPostOtsImage.ImageName = "syncing_ots_icon";
					this.mLoadingImage.Visibility = Visibility.Visible;
					this.mPostOtsWarning.Visibility = Visibility.Collapsed;
					this.mCloseButton.Visibility = Visibility.Collapsed;
					BlueStacksUIBinding.Bind(this.mPostOtsLabel, "STRING_POST_OTS_SYNCING_MESSAGE");
					BlueStacksUIBinding.Bind(this.mPostOtsButton, "STRING_POST_OTS_SYNCING_BUTTON_MESSAGE");
					this.mPostOtsButton.IsEnabled = false;
				}), new object[0]);
				this.SendRetryBluestacksLoginRequest(this.ParentWindow.mVmName);
			}
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0003E3C4 File Offset: 0x0003C5C4
		private void CloseButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			try
			{
				Logger.Info("Clicked postotswelcome window close button");
				this.ParentWindow.CloseWindow();
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in closing bluestacks from postotswelcome window, " + ex.ToString());
			}
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0003E410 File Offset: 0x0003C610
		private void SendRetryBluestacksLoginRequest(string vmName)
		{
			try
			{
				Logger.Info("Sending retry call for token to android, since token is not received successfully");
				this.mSuccess = null;
				this.StartingTimer();
				BlueStacksUIUtils.SendBluestacksLoginRequest(vmName);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in SendRetryBluestacksLoginRequest: " + ex.ToString());
			}
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00008FF3 File Offset: 0x000071F3
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (this.loginSyncTimer != null)
				{
					this.loginSyncTimer.Elapsed -= this.OnLoginSyncTimeout;
					this.loginSyncTimer.Dispose();
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0003E46C File Offset: 0x0003C66C
		~PostOtsWelcomeWindowControl()
		{
			this.Dispose(false);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00009030 File Offset: 0x00007230
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040006A1 RID: 1697
		private bool? mSuccess;

		// Token: 0x040006A2 RID: 1698
		private Timer loginSyncTimer;

		// Token: 0x040006A3 RID: 1699
		private MainWindow ParentWindow;

		// Token: 0x040006A4 RID: 1700
		private bool disposedValue;
	}
}
