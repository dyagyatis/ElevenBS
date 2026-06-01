using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using BlueStacks.Common;
using Vanara.PInvoke;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000059 RID: 89
	public partial class DummyTaskbarWindow : CustomWindow
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00004F7A File Offset: 0x0000317A
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00004F82 File Offset: 0x00003182
		public string TaskbarThumbnailPath { get; set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00004F8B File Offset: 0x0000318B
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x00004F93 File Offset: 0x00003193
		public MainWindow ParentWindow { get; set; }

		// Token: 0x06000489 RID: 1161 RVA: 0x00004F9C File Offset: 0x0000319C
		public DummyTaskbarWindow(MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001D014 File Offset: 0x0001B214
		private void DummyTaskbarWindow_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				DummyTaskbarWindow.sThisHandle = new WindowInteropHelper(this).Handle;
				int num = Marshal.SizeOf(1);
				IntPtr intPtr = Marshal.AllocHGlobal(num);
				Marshal.WriteInt32(intPtr, 0, 1);
				HWND hwnd = new HWND(DummyTaskbarWindow.sThisHandle);
				DwmApi.DwmSetWindowAttribute(hwnd, DwmApi.DWMWINDOWATTRIBUTE.DWMWA_FORCE_ICONIC_REPRESENTATION, intPtr, num);
				DwmApi.DwmSetWindowAttribute(hwnd, DwmApi.DWMWINDOWATTRIBUTE.DWMWA_HAS_ICONIC_BITMAP, intPtr, num);
				Marshal.FreeHGlobal(intPtr);
				HwndSource.FromHwnd(DummyTaskbarWindow.sThisHandle).AddHook(new HwndSourceHook(this.WndProc));
			}
			catch (Exception ex)
			{
				Logger.Warning("Exception in setting window porperties for taskbar thumbnail : " + ex.ToString());
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001D0B8 File Offset: 0x0001B2B8
		private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			try
			{
				if (msg == 803)
				{
					object obj = DummyTaskbarWindow.sync;
					lock (obj)
					{
						int num = (lParam.ToInt32() >> 16) & 65535;
						int num2 = lParam.ToInt32() & 65535;
						BitmapImage bitmapImage = new BitmapImage();
						bitmapImage.BeginInit();
						bitmapImage.UriSource = new Uri(this.TaskbarThumbnailPath);
						bitmapImage.DecodePixelWidth = num;
						bitmapImage.DecodePixelHeight = num2;
						bitmapImage.EndInit();
						Bitmap bitmap = ImageUtils.BitmapImage2Bitmap(bitmapImage);
						DwmApi.DwmSetIconicThumbnail(new HWND(DummyTaskbarWindow.sThisHandle), bitmap.GetHbitmap(), DwmApi.DWM_SETICONICPREVIEW_Flags.DWM_SIT_NONE);
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Warning("Exception in setting taskbar thumbnail : " + ex.ToString());
			}
			return IntPtr.Zero;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00004FB1 File Offset: 0x000031B1
		private void DummyTaskbarWindow_Closing(object sender, CancelEventArgs e)
		{
			this.ParentWindow.DummyWindow = null;
		}

		// Token: 0x0400027B RID: 635
		private const int WM_DWMSENDICONICTHUMBNAIL = 803;

		// Token: 0x0400027C RID: 636
		private static readonly object sync = new object();

		// Token: 0x0400027D RID: 637
		private static IntPtr sThisHandle = IntPtr.Zero;
	}
}
