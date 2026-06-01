using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BlueStacks.Common;
using GalaSoft.MvvmLight.Command;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200006F RID: 111
	public class MinimizeBlueStacksOnCloseViewModel : INotifyPropertyChanged
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000555 RID: 1365 RVA: 0x00020694 File Offset: 0x0001E894
		// (remove) Token: 0x06000556 RID: 1366 RVA: 0x000206CC File Offset: 0x0001E8CC
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x000059BC File Offset: 0x00003BBC
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x000059C4 File Offset: 0x00003BC4
		public MainWindow ParentWindow { get; set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x000059CD File Offset: 0x00003BCD
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x000059D5 File Offset: 0x00003BD5
		public bool IsDoNotShowAgainChkBoxChecked
		{
			get
			{
				return this.mIsDoNotShowAgainChkBoxChecked;
			}
			set
			{
				this.mIsDoNotShowAgainChkBoxChecked = value;
				this.NotifyPropertyChanged("IsDoNotShowAgainChkBoxChecked");
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x000059E9 File Offset: 0x00003BE9
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x000059F1 File Offset: 0x00003BF1
		public bool IsQuitBluestacksChecked
		{
			get
			{
				return this.mIsQuitBluestacksChecked;
			}
			set
			{
				this.mIsQuitBluestacksChecked = value;
				this.NotifyPropertyChanged("IsQuitBluestacksChecked");
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00005A05 File Offset: 0x00003C05
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00005A0D File Offset: 0x00003C0D
		public bool IsMinimizeBlueStacksRadioBtnChecked
		{
			get
			{
				return this.mIsMinimizeBlueStacksRadioBtnChecked;
			}
			set
			{
				this.mIsMinimizeBlueStacksRadioBtnChecked = value;
				this.NotifyPropertyChanged("IsMinimizeBlueStacksRadioBtnChecked");
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00005A21 File Offset: 0x00003C21
		public static Dictionary<string, string> LocaleModel
		{
			get
			{
				return BlueStacksUIBinding.Instance.LocaleModel;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00005A2D File Offset: 0x00003C2D
		public static Dictionary<string, Brush> ColorModel
		{
			get
			{
				return BlueStacksUIBinding.Instance.ColorModel;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00005A39 File Offset: 0x00003C39
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00005A41 File Offset: 0x00003C41
		public ICommand CloseControlCommand { get; set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00005A4A File Offset: 0x00003C4A
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00005A52 File Offset: 0x00003C52
		public ICommand MinimizeCommand { get; set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00005A5B File Offset: 0x00003C5B
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00005A63 File Offset: 0x00003C63
		public ICommand QuitCommand { get; set; }

		// Token: 0x06000567 RID: 1383 RVA: 0x00005A6C File Offset: 0x00003C6C
		private void NotifyPropertyChanged(string propertyName)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00005A88 File Offset: 0x00003C88
		public MinimizeBlueStacksOnCloseViewModel(MainWindow window)
		{
			this.ParentWindow = window;
			this.Init();
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00020704 File Offset: 0x0001E904
		private void Init()
		{
			this.CloseControlCommand = new RelayCommand<UserControl>(new Action<UserControl>(this.Close), false);
			this.MinimizeCommand = new RelayCommand<UserControl>(new Action<UserControl>(this.MinimizeBluestacksHandler), false);
			this.QuitCommand = new RelayCommand(new Action(this.QuitBlueStacks), false);
			if (this.ParentWindow.EngineInstanceRegistry.IsMinimizeSelectedOnReceiveGameNotificationPopup)
			{
				this.IsMinimizeBlueStacksRadioBtnChecked = true;
				return;
			}
			this.IsQuitBluestacksChecked = true;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00005AA4 File Offset: 0x00003CA4
		private void DoNotShowAgainPromptHandler()
		{
			if (this.IsDoNotShowAgainChkBoxChecked)
			{
				this.ParentWindow.EngineInstanceRegistry.IsShowMinimizeBlueStacksPopupOnClose = false;
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002077C File Offset: 0x0001E97C
		private void QuitBlueStacks()
		{
			ClientStats.SendMiscellaneousStatsAsync("minimize_bluestacks_notification", "BlueStacks_exit_popup", this.ParentWindow.mVmName, "", "", "");
			this.ParentWindow.EngineInstanceRegistry.IsMinimizeSelectedOnReceiveGameNotificationPopup = false;
			this.DoNotShowAgainPromptHandler();
			this.ParentWindow.CloseWindowHandler(false);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x000207D8 File Offset: 0x0001E9D8
		private void MinimizeBluestacksHandler(UserControl control)
		{
			ClientStats.SendMiscellaneousStatsAsync("minimize_bluestacks_notification", "BlueStacks_minimize_popup", this.ParentWindow.mVmName, "", "", "");
			this.ParentWindow.EngineInstanceRegistry.IsMinimizeSelectedOnReceiveGameNotificationPopup = true;
			this.DoNotShowAgainPromptHandler();
			this.Close(control);
			this.ParentWindow.MinimizeWindowHandler();
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00020838 File Offset: 0x0001EA38
		private void Close(UserControl control)
		{
			try
			{
				BlueStacksUIUtils.CloseContainerWindow(control);
				this.ParentWindow.HideDimOverlay();
				control.Visibility = Visibility.Hidden;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while trying to close CloseBluestacksControl from dimoverlay " + ex.ToString());
			}
		}

		// Token: 0x040002C3 RID: 707
		private bool mIsDoNotShowAgainChkBoxChecked;

		// Token: 0x040002C4 RID: 708
		private bool mIsQuitBluestacksChecked;

		// Token: 0x040002C5 RID: 709
		private bool mIsMinimizeBlueStacksRadioBtnChecked = true;
	}
}

