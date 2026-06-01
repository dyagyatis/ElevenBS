using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000044 RID: 68
	public partial class NotificationModeExitPopup : UserControl, IDimOverlayControl
	{
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060003CC RID: 972 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x060003CD RID: 973 RVA: 0x000047D2 File Offset: 0x000029D2
		bool IDimOverlayControl.IsCloseOnOverLayClick
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060003CE RID: 974 RVA: 0x000047D4 File Offset: 0x000029D4
		// (set) Token: 0x060003CF RID: 975 RVA: 0x000047DC File Offset: 0x000029DC
		public bool ShowControlInSeparateWindow { get; set; } = true;

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x000047E5 File Offset: 0x000029E5
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x000047ED File Offset: 0x000029ED
		public bool ShowTransparentWindow { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x000047F6 File Offset: 0x000029F6
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x000047FE File Offset: 0x000029FE
		public MainWindow ParentWindow { get; private set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00004807 File Offset: 0x00002A07
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000480F File Offset: 0x00002A0F
		public string PackageName { get; private set; }

		// Token: 0x060003D6 RID: 982 RVA: 0x00019E60 File Offset: 0x00018060
		public NotificationModeExitPopup(MainWindow window, string packageName)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			this.PackageName = packageName;
			string text;
			if (File.Exists(Path.Combine(RegistryStrings.GadgetDir, packageName) + ".ico"))
			{
				text = Path.Combine(RegistryStrings.GadgetDir, packageName) + ".ico";
			}
			else if (File.Exists(Path.Combine(RegistryStrings.GadgetDir, packageName) + ".png"))
			{
				text = Path.Combine(RegistryStrings.GadgetDir, packageName) + ".png";
			}
			else
			{
				text = Path.Combine(RegistryManager.Instance.ClientInstallDir, "Assets\\BlueStacks.ico");
			}
			this.mIconBorder.Background = new ImageBrush(new BitmapImage(new Uri(text)));
			string text2 = "notification_mode";
			string text3 = "exitpopup_shown";
			MainWindow parentWindow = this.ParentWindow;
			ClientStats.SendMiscellaneousStatsAsync(text2, text3, (parentWindow != null) ? parentWindow.mVmName : null, packageName, "", "");
			BitmapImage bitmapImage = new BitmapImage(new Uri(text));
			CroppedBitmap croppedBitmap = new CroppedBitmap(bitmapImage, new Int32Rect((int)bitmapImage.Width / 10, (int)bitmapImage.Height * 2 / 10, (int)bitmapImage.Width * 8 / 10, (int)bitmapImage.Height * 8 / 10));
			VisualBrush visualBrush = new VisualBrush(new Image
			{
				Source = croppedBitmap,
				Effect = new BlurEffect
				{
					Radius = 24.0,
					KernelType = KernelType.Gaussian
				},
				ClipToBounds = true
			})
			{
				Opacity = 0.4
			};
			this.mBackground.Background = visualBrush;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00004818 File Offset: 0x00002A18
		bool IDimOverlayControl.Close()
		{
			this.Close();
			return true;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00004821 File Offset: 0x00002A21
		bool IDimOverlayControl.Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00019FF0 File Offset: 0x000181F0
		private void Close()
		{
			try
			{
				this.ParentWindow.HideDimOverlay();
				BlueStacksUIUtils.CloseContainerWindow(this);
				base.Visibility = Visibility.Hidden;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while trying to close CloseBluestacksControl from dimoverlay " + ex.ToString());
			}
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000482B File Offset: 0x00002A2B
		private void mClosebtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "exitpopup_closed", this.ParentWindow.mVmName, "", "", "");
			this.Close();
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0001A040 File Offset: 0x00018240
		private void mYesBtn_Click(object sender, RoutedEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this.mYesBtn, Control.BackgroundProperty, "BlueMouseDownBorderBackground");
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "exitpopup_yes", this.ParentWindow.mVmName, "", "", "");
			this.ParentWindow.EngineInstanceRegistry.IsMinimizeSelectedOnReceiveGameNotificationPopup = true;
			RegistryManager.Instance.IsNotificationModeAlwaysOn = true;
			JsonParser jsonParser = new JsonParser(this.ParentWindow.mVmName);
			NotificationManager.Instance.UpdateMuteState(MuteState.NotMuted, jsonParser.GetAppNameFromPackage(this.PackageName));
			this.Close();
			this.ParentWindow.MinimizeWindowHandler();
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0001A0E0 File Offset: 0x000182E0
		private void mCloseBluestacks_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "exitpopup_no", this.ParentWindow.mVmName, "", "", "");
			InstanceRegistry engineInstanceRegistry = this.ParentWindow.EngineInstanceRegistry;
			int notificationModePopupShownCount = engineInstanceRegistry.NotificationModePopupShownCount;
			engineInstanceRegistry.NotificationModePopupShownCount = notificationModePopupShownCount + 1;
			this.ParentWindow.EngineInstanceRegistry.IsMinimizeSelectedOnReceiveGameNotificationPopup = false;
			RegistryManager.Instance.IsNotificationModeAlwaysOn = false;
			this.Close();
			this.ParentWindow.CloseWindowHandler(false);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000485C File Offset: 0x00002A5C
		private void mYesBtn_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this.mYesBtn, Control.BackgroundProperty, "BlueMouseInGridBackGround");
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00004873 File Offset: 0x00002A73
		private void mYesBtn_MouseLeave(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this.mYesBtn, Control.BackgroundProperty, "BlueMouseOutGridBackground");
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0001A160 File Offset: 0x00018360
		private void mPreferenceCheckBox_Checked(object sender, RoutedEventArgs e)
		{
			this.ParentWindow.EngineInstanceRegistry.IsShowMinimizeBlueStacksPopupOnClose = !this.mPreferenceCheckBox.IsChecked.GetValueOrDefault(true);
			ClientStats.SendMiscellaneousStatsAsync("notification_mode", "exit_popup_preference", "Android", "", "", "");
		}
	}
}

