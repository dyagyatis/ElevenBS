using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000C7 RID: 199
	public partial class MacroTopBarRecordControl : UserControl
	{
		// Token: 0x060007E4 RID: 2020 RVA: 0x000070E0 File Offset: 0x000052E0
		public MacroTopBarRecordControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0002C10C File Offset: 0x0002A30C
		internal void Init(MainWindow window)
		{
			this.ParentWindow = window;
			this.mTimer = new DispatcherTimer(new TimeSpan(0, 0, 0, 0, 50), DispatcherPriority.Render, new EventHandler(this.T_Tick), Dispatcher.CurrentDispatcher);
			this.mPlayMacroImg.Visibility = Visibility.Collapsed;
			this.mPauseMacroImg.Visibility = Visibility.Visible;
			this.mBlinkRecordingIconTimer = new DispatcherTimer(new TimeSpan(0, 0, 0, 0, 500), DispatcherPriority.Render, new EventHandler(this.BlinkRecordingIcon_Tick), Dispatcher.CurrentDispatcher);
			if (FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				BlueStacksUIBinding.Bind(this.ParentWindow.mNCTopBar.mMacroRecordingTooltip, "STRING_PAUSE_RECORDING_TOOLTIP", "");
				return;
			}
			BlueStacksUIBinding.Bind(this.ParentWindow.mTopBar.mMacroRecordingTooltip, "STRING_PAUSE_RECORDING_TOOLTIP", "");
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x000070F5 File Offset: 0x000052F5
		private void BlinkRecordingIcon_Tick(object sender, EventArgs e)
		{
			this.ToggleRecordingIcon();
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0002C1D8 File Offset: 0x0002A3D8
		private void PauseMacroRecording_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("pauseRecordingCombo", null);
			this.PauseTimer();
			this.mPauseMacroImg.Visibility = Visibility.Collapsed;
			this.mPlayMacroImg.Visibility = Visibility.Visible;
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_record_pause", null, RecordingTypes.SingleRecording.ToString(), null, null, null);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x000070FD File Offset: 0x000052FD
		private void ResumeMacroRecording_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("startRecordingCombo", null);
			this.ResumeTimer();
			this.mPlayMacroImg.Visibility = Visibility.Collapsed;
			this.mPauseMacroImg.Visibility = Visibility.Visible;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002C250 File Offset: 0x0002A450
		private void StopMacroRecording_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ParentWindow.mCommonHandler.StopMacroRecording();
			this.mBlinkRecordingIconTimer.Stop();
			this.mRecordingImage.ImageName = "recording_macro_title_bar";
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_record_stop", null, RecordingTypes.SingleRecording.ToString(), null, null, null);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00007133 File Offset: 0x00005333
		internal void StopTimer()
		{
			this.mTimer.Stop();
			this.mBlinkRecordingIconTimer.Stop();
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0000714B File Offset: 0x0000534B
		internal void StartTimer()
		{
			this.mTimer.Start();
			this.mStartTime = DateTime.Now;
			this.mBlinkRecordingIconTimer.Start();
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0002C2C0 File Offset: 0x0002A4C0
		private void T_Tick(object sender, EventArgs e)
		{
			TimeSpan timeSpan = DateTime.Now - this.mStartTime;
			string text = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", new object[]
			{
				timeSpan.Minutes,
				timeSpan.Seconds,
				timeSpan.Milliseconds / 10
			});
			this.TimerDisplay.Text = text;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0000716E File Offset: 0x0000536E
		private void ToggleRecordingIcon()
		{
			if (this.mShowRecordingIcon)
			{
				this.mRecordingImage.ImageName = "recording_macro_active";
				this.mShowRecordingIcon = false;
				return;
			}
			this.mRecordingImage.ImageName = "recording_macro";
			this.mShowRecordingIcon = true;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x000071A7 File Offset: 0x000053A7
		internal void PauseTimer()
		{
			this.mTimer.IsEnabled = false;
			this.mTimer.Stop();
			this.mPauseTime = DateTime.Now;
			this.mBlinkRecordingIconTimer.Stop();
			this.mShowRecordingIcon = true;
			this.ToggleRecordingIcon();
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0002C330 File Offset: 0x0002A530
		internal void ResumeTimer()
		{
			TimeSpan timeSpan = DateTime.Now - this.mPauseTime;
			this.mStartTime += timeSpan;
			this.mTimer.IsEnabled = true;
			this.mTimer.Start();
			this.mBlinkRecordingIconTimer.Start();
			this.mShowRecordingIcon = true;
			this.ToggleRecordingIcon();
		}

		// Token: 0x04000442 RID: 1090
		private MainWindow ParentWindow;

		// Token: 0x04000443 RID: 1091
		private DispatcherTimer mTimer;

		// Token: 0x04000444 RID: 1092
		private DispatcherTimer mBlinkRecordingIconTimer;

		// Token: 0x04000445 RID: 1093
		private DateTime mStartTime;

		// Token: 0x04000446 RID: 1094
		private DateTime mPauseTime;

		// Token: 0x04000447 RID: 1095
		private bool mShowRecordingIcon = true;
	}
}


