using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Shapes;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200027A RID: 634
	internal class WindowWndProcHandler
	{
		// Token: 0x06001725 RID: 5925 RVA: 0x00089918 File Offset: 0x00087B18
		internal WindowWndProcHandler(MainWindow window)
		{
			this.mWindowInstance = window;
			MainWindow mainWindow = this.mWindowInstance;
			mainWindow.ResizeBegin = (EventHandler)Delegate.Combine(mainWindow.ResizeBegin, new EventHandler(this.mWindowInstance.MainWindow_ResizeBegin));
			MainWindow mainWindow2 = this.mWindowInstance;
			mainWindow2.ResizeEnd = (EventHandler)Delegate.Combine(mainWindow2.ResizeEnd, new EventHandler(this.mWindowInstance.MainWindow_ResizeEnd));
			this.mWindowInstance.SourceInitialized += this.Instance_SourceInitialized;
			WindowWndProcHandler.SetMenuDropDownAlignment();
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x0000FA99 File Offset: 0x0000DC99
		private void Instance_SourceInitialized(object sender, EventArgs e)
		{
			this._hwndSource = (HwndSource)PresentationSource.FromVisual(this.mWindowInstance);
			if (this._hwndSource != null)
			{
				this._hwndSource.AddHook(new HwndSourceHook(this.WndProc));
			}
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x000899B4 File Offset: 0x00087BB4
		internal void AddRawInputHandler()
		{
			try
			{
				if (PromotionObject.Instance != null && PromotionObject.Instance.IsSecurityMetricsEnable)
				{
					RawInput.Initialize(new WindowInteropHelper(this.mWindowInstance).Handle, new RawInput.FastMouseCallback(this.OnRawInputFast));
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x00089A0C File Offset: 0x00087C0C
		internal void ResizeRectangle_MouseMove(object sender, MouseEventArgs e)
		{
			if (!this.IsResizingEnabled)
			{
				return;
			}
			global::System.Windows.Shapes.Rectangle rectangle = sender as global::System.Windows.Shapes.Rectangle;
			if (rectangle == null || rectangle.Name == null)
			{
				return;
			}
			string name = rectangle.Name;
			if (name != null)
			{
				switch (name.Length)
				{
				case 3:
					if (!(name == "top"))
					{
						return;
					}
					break;
				case 4:
					if (!(name == "left"))
					{
						return;
					}
					goto IL_00DE;
				case 5:
					if (!(name == "right"))
					{
						return;
					}
					goto IL_00DE;
				case 6:
					if (!(name == "bottom"))
					{
						return;
					}
					break;
				case 7:
					if (!(name == "topLeft"))
					{
						return;
					}
					goto IL_00EF;
				case 8:
					if (!(name == "topRight"))
					{
						return;
					}
					goto IL_0100;
				case 9:
					return;
				case 10:
					if (!(name == "bottomLeft"))
					{
						return;
					}
					goto IL_0100;
				case 11:
					if (!(name == "bottomRight"))
					{
						return;
					}
					goto IL_00EF;
				default:
					return;
				}
				this.mWindowInstance.Cursor = Cursors.SizeNS;
				return;
				IL_00DE:
				this.mWindowInstance.Cursor = Cursors.SizeWE;
				return;
				IL_00EF:
				this.mWindowInstance.Cursor = Cursors.SizeNWSE;
				return;
				IL_0100:
				this.mWindowInstance.Cursor = Cursors.SizeNESW;
			}
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x00089B2C File Offset: 0x00087D2C
		internal void ResizeRectangle_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.IsResizingEnabled)
			{
				return;
			}
			e.Handled = true;
			global::System.Windows.Shapes.Rectangle rectangle = sender as global::System.Windows.Shapes.Rectangle;
			if (rectangle == null || rectangle.Name == null)
			{
				return;
			}
			string name = rectangle.Name;
			if (name != null)
			{
				switch (name.Length)
				{
				case 3:
					if (name == "top")
					{
						this.mWindowInstance.Cursor = Cursors.SizeNS;
						this.mAdjustingWidth = false;
						this.ResizeWindow(WindowWndProcHandler.ResizeDirection.Top);
						return;
					}
					break;
				case 4:
					if (name == "left")
					{
						this.mWindowInstance.Cursor = Cursors.SizeWE;
						this.mAdjustingWidth = true;
						this.ResizeWindow(WindowWndProcHandler.ResizeDirection.Left);
						return;
					}
					break;
				case 5:
					if (name == "right")
					{
						this.mWindowInstance.Cursor = Cursors.SizeWE;
						this.mAdjustingWidth = true;
						this.ResizeWindow(WindowWndProcHandler.ResizeDirection.Right);
						return;
					}
					break;
				case 6:
					if (name == "bottom")
					{
						this.mWindowInstance.Cursor = Cursors.SizeNS;
						this.mAdjustingWidth = false;
						this.ResizeWindow(WindowWndProcHandler.ResizeDirection.Bottom);
						return;
					}
					break;
				case 7:
					if (name == "topLeft")
					{
						this.mWindowInstance.Cursor = Cursors.SizeNWSE;
						this.ResizeWindow(WindowWndProcHandler.ResizeDirection.TopLeft);
						return;
					}
					break;
				case 8:
					if (name == "topRight")
					{
						this.mWindowInstance.Cursor = Cursors.SizeNESW;
						this.ResizeWindow(WindowWndProcHandler.ResizeDirection.TopRight);
						return;
					}
					break;
				case 10:
					if (name == "bottomLeft")
					{
						this.mWindowInstance.Cursor = Cursors.SizeNESW;
						this.ResizeWindow(WindowWndProcHandler.ResizeDirection.BottomLeft);
						return;
					}
					break;
				case 11:
					if (name == "bottomRight")
					{
						this.mWindowInstance.Cursor = Cursors.SizeNWSE;
						this.ResizeWindow(WindowWndProcHandler.ResizeDirection.BottomRight);
						return;
					}
					break;
				}
			}
			e.Handled = false;
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x00089D2C File Offset: 0x00087F2C
		internal void ResizeWindow(WindowWndProcHandler.ResizeDirection direction)
		{
			this.mWindowInstance.ResizeBegin(this.mWindowInstance, EventArgs.Empty);
			NativeMethods.SendMessage(this._hwndSource.Handle, 274U, (IntPtr)((int)(61440 + direction)), IntPtr.Zero);
			this.mWindowInstance.ResizeEnd(this.mWindowInstance, EventArgs.Empty);
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x00089D98 File Offset: 0x00087F98
		internal global::System.Drawing.Point GetMousePosition()
		{
			NativeMethods.Win32Point win32Point = default(NativeMethods.Win32Point);
			NativeMethods.GetCursorPos(ref win32Point);
			return new global::System.Drawing.Point(win32Point.X, win32Point.Y);
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00089DC8 File Offset: 0x00087FC8
		internal IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			if (msg <= 70)
			{
				if (msg <= 21)
				{
					if (msg != 7)
					{
						if (msg != 21)
						{
						}
					}
					else
					{
						this.HandleSetFocus();
					}
				}
				else if (msg != 26)
				{
					if (msg != 36)
					{
						if (msg == 70)
						{
							return this.HandleWindowPosChanging(hwnd, lParam, ref handled);
						}
					}
					else
					{
						this.WmGetMinMaxInfo(hwnd, lParam);
						handled = true;
					}
				}
			}
			else if (msg <= 274)
			{
				if (msg != 126)
				{
					if (msg != 255)
					{
						if (msg == 274)
						{
							if ((int)wParam == 61696)
							{
								handled = true;
							}
						}
					}
					else
					{
						RawInput.ProcessMessage(lParam);
					}
				}
			}
			else if (msg != 529)
			{
				if (msg == 537 || msg == 794)
				{
					ThreadPool.QueueUserWorkItem(delegate(object state)
					{
						Thread.Sleep(2);
						this.mWindowInstance.Dispatcher.BeginInvoke(new Action(WindowWndProcHandler.SetMenuDropDownAlignment), Array.Empty<object>());
					});
				}
			}
			else
			{
				handled = true;
			}
			return IntPtr.Zero;
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x00089EA0 File Offset: 0x000880A0
		private static void SetMenuDropDownAlignment()
		{
			try
			{
				if (SystemParameters.MenuDropAlignment)
				{
					FieldInfo field = typeof(SystemParameters).GetField("_menuDropAlignment", BindingFlags.Static | BindingFlags.NonPublic);
					if (field != null)
					{
						field.SetValue(null, false);
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("error setting _menuDropAlignment" + ex.ToString());
			}
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00089F0C File Offset: 0x0008810C
		private void WmGetMinMaxInfo(IntPtr hwnd, IntPtr lParam)
		{
			WindowWndProcHandler.MINMAXINFO minmaxinfo = (WindowWndProcHandler.MINMAXINFO)Marshal.PtrToStructure(lParam, typeof(WindowWndProcHandler.MINMAXINFO));
			IntPtr intPtr = NativeMethods.MonitorFromWindow(hwnd, 2);
			if (intPtr != IntPtr.Zero)
			{
				WindowWndProcHandler.MONITORINFOEX monitorinfoex = new WindowWndProcHandler.MONITORINFOEX();
				NativeMethods.GetMonitorInfo(intPtr, monitorinfoex);
				IntereopRect rcWork = monitorinfoex.rcWork;
				IntereopRect rcMonitor = monitorinfoex.rcMonitor;
				WindowWndProcHandler.TaskbarLocation taskbarPosition = WindowWndProcHandler.GetTaskbarPosition();
				if (!this.mWindowInstance.mIsFullScreen)
				{
					minmaxinfo.ptMaxPosition.X = Math.Abs(rcWork.Left - rcMonitor.Left);
					minmaxinfo.ptMaxPosition.Y = Math.Abs(rcWork.Top - rcMonitor.Top);
					minmaxinfo.ptMaxSize.X = Math.Abs(rcWork.Width);
					minmaxinfo.ptMaxSize.Y = Math.Abs(rcWork.Height);
					if (rcWork.Left == rcMonitor.Left && rcWork.Top == rcMonitor.Top && rcWork.Right == rcMonitor.Right && rcWork.Bottom == rcMonitor.Bottom)
					{
						switch (taskbarPosition)
						{
						case WindowWndProcHandler.TaskbarLocation.Left:
							minmaxinfo.ptMaxPosition.X = minmaxinfo.ptMaxPosition.X + 2;
							break;
						case WindowWndProcHandler.TaskbarLocation.Top:
							minmaxinfo.ptMaxPosition.Y = minmaxinfo.ptMaxPosition.Y + 2;
							break;
						case WindowWndProcHandler.TaskbarLocation.Right:
							minmaxinfo.ptMaxSize.X = minmaxinfo.ptMaxSize.X - 2;
							break;
						case WindowWndProcHandler.TaskbarLocation.Bottom:
							minmaxinfo.ptMaxSize.Y = minmaxinfo.ptMaxSize.Y - 2;
							break;
						}
					}
				}
				else
				{
					minmaxinfo.ptMaxPosition.X = 0;
					minmaxinfo.ptMaxPosition.Y = 0;
					minmaxinfo.ptMaxSize.X = Math.Abs(rcMonitor.Width);
					minmaxinfo.ptMaxSize.Y = Math.Abs(rcMonitor.Height);
				}
				minmaxinfo.ptMaxTrackSize.X = minmaxinfo.ptMaxSize.X;
				minmaxinfo.ptMaxTrackSize.Y = minmaxinfo.ptMaxSize.Y;
			}
			Marshal.StructureToPtr<WindowWndProcHandler.MINMAXINFO>(minmaxinfo, lParam, true);
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x0008A120 File Offset: 0x00088320
		internal static IntereopRect GetFullscreenMonitorSize(IntPtr hwnd, bool isWorkAreaRequired = false)
		{
			IntPtr intPtr = NativeMethods.MonitorFromWindow(hwnd, 2);
			if (intPtr == IntPtr.Zero)
			{
				return default(IntereopRect);
			}
			WindowWndProcHandler.MONITORINFOEX monitorinfoex = new WindowWndProcHandler.MONITORINFOEX();
			NativeMethods.GetMonitorInfo(intPtr, monitorinfoex);
			if (!isWorkAreaRequired)
			{
				return monitorinfoex.rcMonitor;
			}
			return monitorinfoex.rcWork;
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x0008A16C File Offset: 0x0008836C
		private static WindowWndProcHandler.TaskbarLocation GetTaskbarPosition()
		{
			WindowWndProcHandler.APPBARDATA appbardata = default(WindowWndProcHandler.APPBARDATA);
			appbardata.cbSize = Marshal.SizeOf<WindowWndProcHandler.APPBARDATA>(appbardata);
			if (NativeMethods.SHAppBarMessage(5, ref appbardata) == IntPtr.Zero)
			{
				return WindowWndProcHandler.TaskbarLocation.None;
			}
			if (appbardata.rc.Left == appbardata.rc.Top && appbardata.rc.Right < appbardata.rc.Bottom)
			{
				return WindowWndProcHandler.TaskbarLocation.Left;
			}
			if (appbardata.rc.Left == appbardata.rc.Top && appbardata.rc.Right > appbardata.rc.Bottom)
			{
				return WindowWndProcHandler.TaskbarLocation.Top;
			}
			if (appbardata.rc.Left > appbardata.rc.Top)
			{
				return WindowWndProcHandler.TaskbarLocation.Right;
			}
			return WindowWndProcHandler.TaskbarLocation.Bottom;
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x0008A224 File Offset: 0x00088424
		private void OnRawInputFast(IntPtr deviceHandle, int dx, int dy, uint flags)
		{
			if (deviceHandle == IntPtr.Zero && SecurityMetrics.SecurityMetricsInstanceList.ContainsKey(this.mWindowInstance.mVmName))
			{
				SecurityMetrics.SecurityMetricsInstanceList[this.mWindowInstance.mVmName].AddSecurityBreach(SecurityBreach.SYNTHETIC_INPUT, string.Empty);
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x0000FAD0 File Offset: 0x0000DCD0
		private void HandleSetFocus()
		{
			ThreadPool.QueueUserWorkItem(delegate
			{
				this.mWindowInstance.Dispatcher.Invoke(delegate
				{
					try
					{
						bool flag = true;
						foreach (object obj in this.mWindowInstance.OwnedWindows)
						{
							Window window = (Window)obj;
							CustomWindow customWindow = window as CustomWindow;
							if (customWindow != null)
							{
								if (!customWindow.IsShowGLWindow && !KMManager.sIsInScriptEditingMode)
								{
									flag = false;
									Logger.Debug("OnFocusChanged window IsShowGLWindow false: " + customWindow.Name);
								}
							}
							else
							{
								Logger.Debug("OnFocusChanged Non Custom window found! " + window.Name);
							}
						}
						if (flag && !this.mWindowInstance.mIsFocusComeFromImap)
						{
							this.mWindowInstance.mFrontendHandler.ShowGLWindow();
						}
						this.mWindowInstance.mIsFocusComeFromImap = false;
					}
					catch
					{
					}
				});
			});
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x0008A278 File Offset: 0x00088478
		private unsafe IntPtr HandleWindowPosChanging(IntPtr hwnd, IntPtr lParam, ref bool handled)
		{
			WindowWndProcHandler.WINDOWPOS* ptr = (WindowWndProcHandler.WINDOWPOS*)(void*)lParam;
			if ((ptr->flags & 2) != 0)
			{
				return IntPtr.Zero;
			}
			HwndSource hwndSource = HwndSource.FromHwnd(hwnd);
			if (((hwndSource != null) ? hwndSource.RootVisual : null) == null)
			{
				return IntPtr.Zero;
			}
			if (this.mWindowInstance.WindowState != WindowState.Normal)
			{
				return IntPtr.Zero;
			}
			bool flag = false;
			if (this.mWindowInstance.MinWidthScaled > ptr->cx)
			{
				ptr->cx = this.mWindowInstance.MinWidthScaled;
				ptr->cy = (int)this.mWindowInstance.GetHeightFromWidth((double)ptr->cx, true, false);
				flag = true;
			}
			else if (this.mWindowInstance.MinHeightScaled > ptr->cy)
			{
				ptr->cy = this.mWindowInstance.MinHeightScaled;
				ptr->cx = (int)this.mWindowInstance.GetWidthFromHeight((double)ptr->cy, true, false);
				flag = true;
			}
			if (ptr->cx > this.mWindowInstance.MaxWidthScaled || ptr->cy > this.mWindowInstance.MaxHeightScaled)
			{
				ptr->cx = this.mWindowInstance.MaxWidthScaled;
				ptr->cy = this.mWindowInstance.MaxHeightScaled;
				flag = true;
			}
			if (!flag)
			{
				if (this.mAdjustingWidth)
				{
					ptr->cy = (int)this.mWindowInstance.GetHeightFromWidth((double)ptr->cx, true, false);
				}
				else
				{
					ptr->cx = (int)this.mWindowInstance.GetWidthFromHeight((double)ptr->cy, true, false);
				}
			}
			handled = true;
			return IntPtr.Zero;
		}

		// Token: 0x04000E46 RID: 3654
		internal bool IsResizingEnabled = true;

		// Token: 0x04000E47 RID: 3655
		internal bool IsMinMaxEnabled = true;

		// Token: 0x04000E48 RID: 3656
		internal bool mAdjustingWidth;

		// Token: 0x04000E49 RID: 3657
		private MainWindow mWindowInstance;

		// Token: 0x04000E4A RID: 3658
		private HwndSource _hwndSource;

		// Token: 0x04000E4B RID: 3659
		internal static bool isLogWndProc;

		// Token: 0x04000E4C RID: 3660
		private const int WM_ACTIVATE = 6;

		// Token: 0x04000E4D RID: 3661
		private const int WM_SETFOCUS = 7;

		// Token: 0x04000E4E RID: 3662
		private const int WM_SYSCOLORCHANGE = 21;

		// Token: 0x04000E4F RID: 3663
		private const int WM_WININICHANGE = 26;

		// Token: 0x04000E50 RID: 3664
		private const int WM_GETMINMAXINFO = 36;

		// Token: 0x04000E51 RID: 3665
		private const int WM_WINDOWPOSCHANGING = 70;

		// Token: 0x04000E52 RID: 3666
		private const int WM_DISPLAYCHANGE = 126;

		// Token: 0x04000E53 RID: 3667
		private const int WM_INPUT = 255;

		// Token: 0x04000E54 RID: 3668
		private const int WM_SYSCOMMAND = 274;

		// Token: 0x04000E55 RID: 3669
		private const int WM_ENTERMENULOOP = 529;

		// Token: 0x04000E56 RID: 3670
		private const int WM_DEVICECHANGE = 537;

		// Token: 0x04000E57 RID: 3671
		private const int WM_THEMECHANGED = 794;

		// Token: 0x04000E58 RID: 3672
		private const int SC_MOUSEMENU = 61584;

		// Token: 0x0200027B RID: 635
		internal enum ResizeDirection
		{
			// Token: 0x04000E5A RID: 3674
			Left = 1,
			// Token: 0x04000E5B RID: 3675
			Right,
			// Token: 0x04000E5C RID: 3676
			Top,
			// Token: 0x04000E5D RID: 3677
			TopLeft,
			// Token: 0x04000E5E RID: 3678
			TopRight,
			// Token: 0x04000E5F RID: 3679
			Bottom,
			// Token: 0x04000E60 RID: 3680
			BottomLeft,
			// Token: 0x04000E61 RID: 3681
			BottomRight
		}

		// Token: 0x0200027C RID: 636
		private struct WINDOWPOS
		{
			// Token: 0x04000E62 RID: 3682
			public IntPtr hwnd;

			// Token: 0x04000E63 RID: 3683
			public IntPtr hwndInsertAfter;

			// Token: 0x04000E64 RID: 3684
			public int x;

			// Token: 0x04000E65 RID: 3685
			public int y;

			// Token: 0x04000E66 RID: 3686
			public int cx;

			// Token: 0x04000E67 RID: 3687
			public int cy;

			// Token: 0x04000E68 RID: 3688
			public int flags;
		}

		// Token: 0x0200027D RID: 637
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class MONITORINFOEX
		{
			// Token: 0x04000E69 RID: 3689
			public int cbSize = Marshal.SizeOf(typeof(WindowWndProcHandler.MONITORINFOEX));

			// Token: 0x04000E6A RID: 3690
			public IntereopRect rcMonitor;

			// Token: 0x04000E6B RID: 3691
			public IntereopRect rcWork;

			// Token: 0x04000E6C RID: 3692
			public int dwFlags;

			// Token: 0x04000E6D RID: 3693
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			public char[] szDevice = new char[32];
		}

		// Token: 0x0200027E RID: 638
		internal struct MINMAXINFO
		{
			// Token: 0x04000E6E RID: 3694
			public WindowWndProcHandler.POINT ptReserved;

			// Token: 0x04000E6F RID: 3695
			public WindowWndProcHandler.POINT ptMaxSize;

			// Token: 0x04000E70 RID: 3696
			public WindowWndProcHandler.POINT ptMaxPosition;

			// Token: 0x04000E71 RID: 3697
			public WindowWndProcHandler.POINT ptMinTrackSize;

			// Token: 0x04000E72 RID: 3698
			public WindowWndProcHandler.POINT ptMaxTrackSize;
		}

		// Token: 0x0200027F RID: 639
		public struct POINT
		{
			// Token: 0x04000E73 RID: 3699
			public int X;

			// Token: 0x04000E74 RID: 3700
			public int Y;
		}

		// Token: 0x02000280 RID: 640
		internal struct APPBARDATA
		{
			// Token: 0x04000E75 RID: 3701
			public int cbSize;

			// Token: 0x04000E76 RID: 3702
			public IntPtr hWnd;

			// Token: 0x04000E77 RID: 3703
			public int uCallbackMessage;

			// Token: 0x04000E78 RID: 3704
			public int uEdge;

			// Token: 0x04000E79 RID: 3705
			public IntPtr lParam;

			// Token: 0x04000E7A RID: 3706
			public WindowWndProcHandler.RECT rc;
		}

		// Token: 0x02000281 RID: 641
		private enum TaskbarLocation
		{
			// Token: 0x04000E7C RID: 3708
			None,
			// Token: 0x04000E7D RID: 3709
			Left,
			// Token: 0x04000E7E RID: 3710
			Top,
			// Token: 0x04000E7F RID: 3711
			Right,
			// Token: 0x04000E80 RID: 3712
			Bottom
		}

		// Token: 0x02000282 RID: 642
		public struct RECT
		{
			// Token: 0x04000E81 RID: 3713
			public int Left;

			// Token: 0x04000E82 RID: 3714
			public int Top;

			// Token: 0x04000E83 RID: 3715
			public int Right;

			// Token: 0x04000E84 RID: 3716
			public int Bottom;
		}
	}
}
