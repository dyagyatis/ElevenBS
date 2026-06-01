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
	// Token: 0x0200012E RID: 302
	public partial class VideoRecordingStatus : UserControl
	{
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x00009B7E File Offset: 0x00007D7E
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x00009B86 File Offset: 0x00007D86
		public DateTime mStartTime { get; set; }

		// Token: 0x06000C31 RID: 3121 RVA: 0x00009B8F File Offset: 0x00007D8F
		public VideoRecordingStatus()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00009BA4 File Offset: 0x00007DA4
		private void StopRecord_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.ResetTimer();
			Action recordingStoppedEvent = this.RecordingStoppedEvent;
			if (recordingStoppedEvent != null)
			{
				recordingStoppedEvent();
			}
			this.ParentWindow.mCommonHandler.StopRecordVideo();
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00009BCD File Offset: 0x00007DCD
		private void BlinkPlayingIcon_Tick(object sender, EventArgs e)
		{
			this.ToggleRecordingIcon();
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x0004447C File Offset: 0x0004267C
		internal void StopTimer()
		{
			DispatcherTimer dispatcherTimer = this.mBlinkPlayingIconTimer;
			if (dispatcherTimer != null && dispatcherTimer.IsEnabled)
			{
				DispatcherTimer dispatcherTimer2 = this.mBlinkPlayingIconTimer;
				if (dispatcherTimer2 != null)
				{
					dispatcherTimer2.Stop();
				}
			}
			DispatcherTimer dispatcherTimer3 = this.mTimer;
			if (dispatcherTimer3 != null && dispatcherTimer3.IsEnabled)
			{
				DispatcherTimer dispatcherTimer4 = this.mTimer;
				if (dispatcherTimer4 == null)
				{
					return;
				}
				dispatcherTimer4.Stop();
			}
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00009BD5 File Offset: 0x00007DD5
		internal void StartTimer()
		{
			this.mBlinkPlayingIconTimer.Start();
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000444D4 File Offset: 0x000426D4
		private void ToggleRecordingIcon()
		{
			if (this.mToggleBlinkImage)
			{
				this.mRecordingImage.ImageName = "sidebar_video_capture";
			}
			else
			{
				this.mRecordingImage.ImageName = "sidebar_video_capture_active";
			}
			if (FeatureManager.Instance.IsCustomUIForNCSoft && this.ParentWindow.mSidebar != null)
			{
				this.ParentWindow.mSidebar.ChangeVideoRecordingImage(this.mRecordingImage.ImageName);
			}
			this.mToggleBlinkImage = !this.mToggleBlinkImage;
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00044550 File Offset: 0x00042750
		internal void Init(MainWindow parentWindow)
		{
			this.ParentWindow = parentWindow;
			if (this.mBlinkPlayingIconTimer == null)
			{
				this.mBlinkPlayingIconTimer = new DispatcherTimer(new TimeSpan(0, 0, 0, 0, 500), DispatcherPriority.Render, new EventHandler(this.BlinkPlayingIcon_Tick), Dispatcher.CurrentDispatcher);
				this.mStartTime = DateTime.Now;
				this.mTimer = new DispatcherTimer(new TimeSpan(0, 0, 0, 0, 50), DispatcherPriority.Render, new EventHandler(this.T_Tick), Dispatcher.CurrentDispatcher);
				this.StartTimer();
			}
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x000445D0 File Offset: 0x000427D0
		private void T_Tick(object sender, EventArgs e)
		{
			TimeSpan timeSpan = DateTime.Now - this.mStartTime;
			string text = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", new object[]
			{
				timeSpan.Minutes,
				timeSpan.Seconds,
				timeSpan.Milliseconds / 10
			});
			this.mTimerDisplay.Text = text;
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x00009BE2 File Offset: 0x00007DE2
		internal void ResetTimer()
		{
			this.StopTimer();
			this.mBlinkPlayingIconTimer = null;
			this.mTimer = null;
		}

		// Token: 0x04000783 RID: 1923
		private MainWindow ParentWindow;

		// Token: 0x04000784 RID: 1924
		private DispatcherTimer mBlinkPlayingIconTimer;

		// Token: 0x04000785 RID: 1925
		private DispatcherTimer mTimer;

		// Token: 0x04000787 RID: 1927
		private bool mToggleBlinkImage = true;

		// Token: 0x04000788 RID: 1928
		internal Action RecordingStoppedEvent;
	}
}
