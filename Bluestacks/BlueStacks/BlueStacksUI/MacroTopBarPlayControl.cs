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
	// Token: 0x020000C4 RID: 196
	public partial class MacroTopBarPlayControl : UserControl
	{
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x00006FD3 File Offset: 0x000051D3
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x00006FDB File Offset: 0x000051DB
		public DateTime mStartTime { get; set; }

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060007C6 RID: 1990 RVA: 0x0002BC88 File Offset: 0x00029E88
		// (remove) Token: 0x060007C7 RID: 1991 RVA: 0x0002BCC0 File Offset: 0x00029EC0
		internal event MacroTopBarPlayControl.ScriptPlayDelegate ScriptPlayEvent;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060007C8 RID: 1992 RVA: 0x0002BCF8 File Offset: 0x00029EF8
		// (remove) Token: 0x060007C9 RID: 1993 RVA: 0x0002BD30 File Offset: 0x00029F30
		internal event MacroTopBarPlayControl.ScriptStopDelegate ScriptStopEvent;

		// Token: 0x060007CA RID: 1994 RVA: 0x00006FE4 File Offset: 0x000051E4
		public MacroTopBarPlayControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00006FF9 File Offset: 0x000051F9
		internal void OnScriptPlayEvent(string tag)
		{
			MacroTopBarPlayControl.ScriptPlayDelegate scriptPlayEvent = this.ScriptPlayEvent;
			if (scriptPlayEvent == null)
			{
				return;
			}
			scriptPlayEvent(tag);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0000700C File Offset: 0x0000520C
		private void BlinkPlayingIcon_Tick(object sender, EventArgs e)
		{
			this.ToggleRecordingIcon();
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00007014 File Offset: 0x00005214
		internal void StopTimer()
		{
			this.mBlinkPlayingIconTimer.Stop();
			this.mTimer.Stop();
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0000702C File Offset: 0x0000522C
		internal void StartTimer()
		{
			this.mBlinkPlayingIconTimer.Start();
			this.mTimer.Start();
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00007044 File Offset: 0x00005244
		private void ToggleRecordingIcon()
		{
			if (this.mShowPlayingIcon)
			{
				this.RecordingImage.ImageName = "recording_macro_title_play";
				this.mShowPlayingIcon = false;
				return;
			}
			this.RecordingImage.ImageName = "recording_macro";
			this.mShowPlayingIcon = true;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0000707D File Offset: 0x0000527D
		internal void OnScriptStopEvent(string tag)
		{
			MacroTopBarPlayControl.ScriptStopDelegate scriptStopEvent = this.ScriptStopEvent;
			if (scriptStopEvent == null)
			{
				return;
			}
			scriptStopEvent(tag);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0002BD68 File Offset: 0x00029F68
		internal void Init(MainWindow parentWindow, MacroRecording record)
		{
			this.ParentWindow = parentWindow;
			this.mOperationsRecord = record;
			this.mRunningScript.Text = this.mOperationsRecord.Name;
			this.mRunningIterations.Visibility = Visibility.Visible;
			this.mRunningScript.ToolTip = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				LocaleStrings.GetLocalizedString("STRING_PLAYING", ""),
				this.mRunningScript.Text
			});
			if (this.mBlinkPlayingIconTimer == null)
			{
				this.mBlinkPlayingIconTimer = new DispatcherTimer(new TimeSpan(0, 0, 0, 0, 500), DispatcherPriority.Render, new EventHandler(this.BlinkPlayingIcon_Tick), Dispatcher.CurrentDispatcher);
				this.mTimer = new DispatcherTimer(new TimeSpan(0, 0, 0, 0, 50), DispatcherPriority.Render, new EventHandler(this.T_Tick), Dispatcher.CurrentDispatcher);
				this.StartTimer();
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0002BE48 File Offset: 0x0002A048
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

		// Token: 0x060007D3 RID: 2003 RVA: 0x00007090 File Offset: 0x00005290
		internal void IncreaseIteration(int iteration)
		{
			this.mRunningIterations.Text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_RUNNING_X_TIME", ""), new object[] { Strings.AddOrdinal(iteration) });
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x000047D2 File Offset: 0x000029D2
		private void PauseMacro_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000070C5 File Offset: 0x000052C5
		private void PlayMacro_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.OnScriptPlayEvent(this.mOperationsRecord.Name);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x000070D8 File Offset: 0x000052D8
		private void StopMacro_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.StopMacro();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0002BEB8 File Offset: 0x0002A0B8
		public void StopMacro()
		{
			this.StopTimer();
			this.mBlinkPlayingIconTimer = null;
			this.ParentWindow.mCommonHandler.StopMacroScriptHandling();
			MacroTopBarPlayControl.ScriptStopDelegate scriptStopEvent = this.ScriptStopEvent;
			if (scriptStopEvent != null)
			{
				scriptStopEvent(this.mOperationsRecord.Name);
			}
			ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_stop", null, this.mOperationsRecord.RecordingType.ToString(), null, null, null);
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0002BF40 File Offset: 0x0002A140
		internal void UpdateUiForIterationTillTime()
		{
			this.mRunningIterations.Visibility = Visibility.Collapsed;
			this.mTimerDisplay.Visibility = Visibility.Visible;
			this.mRunningScript.ToolTip = string.Format(CultureInfo.InvariantCulture, "{0}-{1}sec", new object[]
			{
				this.mOperationsRecord.Name,
				this.mOperationsRecord.LoopTime
			});
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0002BFA8 File Offset: 0x0002A1A8
		internal void UpdateUiMacroPlaybackForInfiniteTime(int iteration)
		{
			this.mTimerDisplay.Visibility = Visibility.Collapsed;
			this.mRunningIterations.Visibility = Visibility.Visible;
			this.mRunningIterations.Text = string.Format(CultureInfo.InvariantCulture, LocaleStrings.GetLocalizedString("STRING_RUNNING_X_TIME", ""), new object[] { Strings.AddOrdinal(iteration) });
			this.mRunningScript.ToolTip = string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { this.mOperationsRecord.Name });
		}

		// Token: 0x04000432 RID: 1074
		private MainWindow ParentWindow;

		// Token: 0x04000433 RID: 1075
		internal MacroRecording mOperationsRecord;

		// Token: 0x04000434 RID: 1076
		private DispatcherTimer mBlinkPlayingIconTimer;

		// Token: 0x04000435 RID: 1077
		private DispatcherTimer mTimer;

		// Token: 0x04000437 RID: 1079
		private bool mShowPlayingIcon = true;

		// Token: 0x020000C5 RID: 197
		// (Invoke) Token: 0x060007DD RID: 2013
		internal delegate void ScriptPlayDelegate(string tag);

		// Token: 0x020000C6 RID: 198
		// (Invoke) Token: 0x060007E1 RID: 2017
		internal delegate void ScriptStopDelegate(string tag);
	}
}


